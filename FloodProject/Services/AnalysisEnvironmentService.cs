using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using ESRI.ArcGIS.Carto;
using ESRI.ArcGIS.DataSourcesRaster;
using ESRI.ArcGIS.Geodatabase;
using ESRI.ArcGIS.Geometry;
using FloodProject.Models;
using FloodProject.Utils;
using Path = System.IO.Path;

namespace FloodProject.Services
{
    /// <summary>Một tùy chọn hệ tọa độ cho môi trường phân tích raster (UC11.2).</summary>
    public sealed class CrsOption
    {
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public bool IsProjected { get; set; }

        public override string ToString()
        {
            return this.Name;
        }
    }

    /// <summary>Thông tin lưới phân tích tính toán động từ lớp phạm vi và kích thước ô (UC11.2).</summary>
    public sealed class EnvironmentGridInfo
    {
        public bool HasExtent { get; set; }
        public double XMin { get; set; }
        public double XMax { get; set; }
        public double YMin { get; set; }
        public double YMax { get; set; }
        public int Rows { get; set; }
        public int Columns { get; set; }
        public long CellCount { get; set; }
        public bool HasGridDimensions
        {
            get { return this.HasExtent && this.Rows > 0 && this.Columns > 0; }
        }
    }

    /// <summary>Kết quả kiểm tra hợp lệ của môi trường phân tích raster (UC11.2: 2a, 2b).</summary>
    public sealed class EnvironmentValidationResult
    {
        public bool IsValid { get; set; }
        public bool IsWarningOnly { get; set; }
        public string ErrorField { get; set; }
        public string ErrorMessage { get; set; }

        public static EnvironmentValidationResult Ok()
        {
            return new EnvironmentValidationResult { IsValid = true };
        }

        public static EnvironmentValidationResult Fail(string message, string field, bool isWarning = false)
        {
            return new EnvironmentValidationResult
            {
                IsValid = false,
                IsWarningOnly = isWarning,
                ErrorField = field,
                ErrorMessage = message
            };
        }
    }

    /// <summary>
    /// Hỗ trợ thiết lập và kiểm tra môi trường phân tích raster (UC11.2 / RQ-02).
    /// Toàn bộ thông tin lớp, phạm vi và hệ tọa độ chỉ đọc từ các lớp đang nạp trên bản đồ (IMap).
    /// </summary>
    public static class AnalysisEnvironmentService
    {
        public const string NoMaskLabel = "(Không dùng mặt nạ)";
        public const string NoSnapRasterLabel = "(Không căn lưới)";

        private static readonly CultureInfo ViCulture = CultureInfo.GetCultureInfo("vi-VN");

        public static List<CrsOption> GetStandardCrsOptions()
        {
            return new List<CrsOption>
            {
                new CrsOption
                {
                    Code = "EPSG:3405",
                    Name = "VN-2000 / UTM 48N (EPSG:3405)",
                    IsProjected = true
                },
                new CrsOption
                {
                    Code = "EPSG:3406",
                    Name = "VN-2000 / UTM 49N (EPSG:3406)",
                    IsProjected = true
                },
                new CrsOption
                {
                    Code = "EPSG:32648",
                    Name = "WGS 84 / UTM 48N (EPSG:32648)",
                    IsProjected = true
                },
                new CrsOption
                {
                    Code = "EPSG:32649",
                    Name = "WGS 84 / UTM 49N (EPSG:32649)",
                    IsProjected = true
                },
                new CrsOption
                {
                    Code = "EPSG:4326",
                    Name = "WGS 84 (EPSG:4326) – hệ địa lý, không dùng được",
                    IsProjected = false
                }
            };
        }

        public static List<CrsOption> BuildCrsOptions(IMap map, string extentLayerName, AnalysisEnvironment current)
        {
            List<CrsOption> options = GetStandardCrsOptions();

            ISpatialReference sr = GetMapOrLayerSpatialReference(map, extentLayerName);
            TryAddSpatialReferenceOption(options, sr);

            if (current != null && !string.IsNullOrWhiteSpace(current.CoordinateSystemCode))
            {
                bool exists = false;
                foreach (CrsOption opt in options)
                {
                    if (string.Equals(opt.Code, current.CoordinateSystemCode, StringComparison.OrdinalIgnoreCase))
                    {
                        exists = true;
                        break;
                    }
                }

                if (!exists)
                {
                    string displayName = string.IsNullOrWhiteSpace(current.CoordinateSystemName)
                        ? current.CoordinateSystemCode
                        : current.CoordinateSystemName;
                    bool looksGeographic = displayName.IndexOf("4326", StringComparison.OrdinalIgnoreCase) >= 0 ||
                                           displayName.IndexOf("địa lý", StringComparison.OrdinalIgnoreCase) >= 0;
                    options.Add(new CrsOption
                    {
                        Code = current.CoordinateSystemCode,
                        Name = displayName,
                        IsProjected = !looksGeographic
                    });
                }
            }

            return options;
        }

        public static ILayer FindLayerByName(IMap map, string layerName)
        {
            if (map == null || string.IsNullOrWhiteSpace(layerName)) return null;

            string target = layerName.Trim();
            try
            {
                for (int i = 0; i < map.LayerCount; i++)
                {
                    ILayer found = FindLayerRecursive(map.get_Layer(i), target);
                    if (found != null) return found;
                }
            }
            catch
            {
                // bỏ qua lỗi COM
            }
            return null;
        }

        public static List<MapLayerOption> GetPolygonLayers(IMap map)
        {
            var result = new List<MapLayerOption>();
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            if (map == null) return result;

            try
            {
                for (int i = 0; i < map.LayerCount; i++)
                {
                    CollectTypedLayersRecursive(map.get_Layer(i), includePolygon: true, includeRaster: false, result, seen);
                }
            }
            catch
            {
                // giữ nguyên phần đã đọc được
            }
            return result;
        }

        public static List<MapLayerOption> GetRasterLayers(IMap map)
        {
            var result = new List<MapLayerOption>();
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            if (map == null) return result;

            try
            {
                for (int i = 0; i < map.LayerCount; i++)
                {
                    CollectTypedLayersRecursive(map.get_Layer(i), includePolygon: false, includeRaster: true, result, seen);
                }
            }
            catch
            {
                // giữ nguyên phần đã đọc được
            }
            return result;
        }

        public static List<MapLayerOption> GetExtentCandidateLayers(IMap map)
        {
            var result = new List<MapLayerOption>();
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            if (map == null) return result;

            try
            {
                for (int i = 0; i < map.LayerCount; i++)
                {
                    CollectTypedLayersRecursive(map.get_Layer(i), includePolygon: true, includeRaster: true, result, seen);
                }
            }
            catch
            {
                // giữ nguyên phần đã đọc được
            }
            return result;
        }

        public static IEnvelope GetLayerEnvelope(ILayer layer)
        {
            if (layer == null) return null;

            var featureLayer = layer as IFeatureLayer;
            if (featureLayer != null)
            {
                try
                {
                    var geoDs = featureLayer.FeatureClass as IGeoDataset;
                    if (geoDs != null && geoDs.Extent != null && !geoDs.Extent.IsEmpty)
                    {
                        return geoDs.Extent;
                    }
                }
                catch
                {
                    // fallback sang AreaOfInterest
                }
            }

            var rasterLayer = layer as IRasterLayer;
            if (rasterLayer != null)
            {
                try
                {
                    var props = rasterLayer.Raster as IRasterProps;
                    if (props != null && props.Extent != null && !props.Extent.IsEmpty)
                    {
                        return props.Extent;
                    }
                }
                catch
                {
                    // fallback sang AreaOfInterest
                }
            }

            try
            {
                IEnvelope aoi = layer.AreaOfInterest;
                if (aoi != null && !aoi.IsEmpty) return aoi;
            }
            catch
            {
                // bỏ qua
            }

            return null;
        }

        public static EnvironmentGridInfo ComputeGridInfo(IMap map, string extentLayerName, double cellSizeMeters)
        {
            var info = new EnvironmentGridInfo();
            ILayer layer = FindLayerByName(map, extentLayerName);
            IEnvelope env = GetLayerEnvelope(layer);
            if (env == null || env.IsEmpty) return info;

            if (!ArcComHelper.IsFinite(env.XMin) || !ArcComHelper.IsFinite(env.XMax) ||
                !ArcComHelper.IsFinite(env.YMin) || !ArcComHelper.IsFinite(env.YMax))
            {
                return info;
            }

            info.HasExtent = true;
            info.XMin = env.XMin;
            info.XMax = env.XMax;
            info.YMin = env.YMin;
            info.YMax = env.YMax;

            if (cellSizeMeters > 0 && ArcComHelper.IsFinite(cellSizeMeters))
            {
                double width = env.XMax - env.XMin;
                double height = env.YMax - env.YMin;
                if (width > 0 && height > 0)
                {
                    // Trừ sai số dấu phẩy động rất nhỏ để tránh dư thêm 1 hàng/cột khi kích thước chia hết
                    const double eps = 1e-9;
                    info.Columns = (int)Math.Ceiling((width / cellSizeMeters) - eps);
                    info.Rows = (int)Math.Ceiling((height / cellSizeMeters) - eps);
                    if (info.Columns < 1) info.Columns = 1;
                    if (info.Rows < 1) info.Rows = 1;
                    info.CellCount = (long)info.Rows * (long)info.Columns;
                }
            }

            return info;
        }

        public static string FormatCoordinate(double value)
        {
            return value.ToString("N2", ViCulture);
        }

        public static string FormatInteger(long value)
        {
            return value.ToString("N0", ViCulture);
        }

        public static EnvironmentValidationResult ValidateEnvironment(
            AnalysisEnvironment env,
            CrsOption selectedCrs,
            IMap map)
        {
            if (env == null)
            {
                return EnvironmentValidationResult.Fail("Dữ liệu môi trường phân tích không hợp lệ.", null);
            }

            if (string.IsNullOrWhiteSpace(env.ExtentLayer))
            {
                return EnvironmentValidationResult.Fail("Vui lòng chọn lớp phạm vi (Extent).", "ExtentLayer");
            }

            if (map != null && !AnalysisSession.IsLayerOnMap(map, env.ExtentLayer))
            {
                return EnvironmentValidationResult.Fail(
                    string.Format("Lớp phạm vi '{0}' không có trên bản đồ hiện tại.", env.ExtentLayer),
                    "ExtentLayer");
            }

            if (env.CellSizeMeters <= 0 || !ArcComHelper.IsFinite(env.CellSizeMeters))
            {
                return EnvironmentValidationResult.Fail(
                    "Kích thước ô lưới phải lớn hơn 0 (m).",
                    "CellSize");
            }

            if (selectedCrs == null)
            {
                return EnvironmentValidationResult.Fail("Vui lòng chọn hệ tọa độ phân tích.", "CRS");
            }

            if (!selectedCrs.IsProjected)
            {
                return EnvironmentValidationResult.Fail(
                    string.Format(
                        "Hệ tọa độ '{0}' là hệ địa lý (đơn vị độ), không phù hợp để tính khoảng cách và diện tích.\nVui lòng chọn một hệ tọa độ phẳng (ví dụ VN-2000 / UTM 48N – EPSG:3405).",
                        selectedCrs.Name),
                    "CRS",
                    isWarning: true);
            }

            string folderError;
            if (!ValidateOutputFolderWritable(env.OutputFolder, out folderError))
            {
                return EnvironmentValidationResult.Fail(folderError, "OutputFolder");
            }

            return EnvironmentValidationResult.Ok();
        }

        public static bool ValidateOutputFolderWritable(string folderPath, out string errorMessage)
        {
            errorMessage = null;
            if (string.IsNullOrWhiteSpace(folderPath))
            {
                errorMessage = "Vui lòng chọn thư mục lưu kết quả phân tích.";
                return false;
            }

            string trimmed = folderPath.Trim();
            string fullPath;
            try
            {
                if (trimmed.IndexOfAny(Path.GetInvalidPathChars()) >= 0 || !Path.IsPathRooted(trimmed))
                {
                    errorMessage = "Đường dẫn thư mục kết quả không hợp lệ.";
                    return false;
                }
                fullPath = Path.GetFullPath(trimmed);
            }
            catch (Exception ex)
            {
                errorMessage = "Đường dẫn thư mục kết quả không hợp lệ: " + ex.Message;
                return false;
            }

            string root = Path.GetPathRoot(fullPath);
            if (string.IsNullOrEmpty(root) || !Directory.Exists(root))
            {
                errorMessage = string.Format("Ổ đĩa hoặc đường dẫn gốc '{0}' không tồn tại.", root ?? fullPath);
                return false;
            }

            // Nếu thư mục chưa tồn tại, kiểm tra quyền ghi tại thư mục cha gần nhất đang tồn tại
            string probeDir = fullPath;
            while (!Directory.Exists(probeDir))
            {
                DirectoryInfo parent = Directory.GetParent(probeDir);
                if (parent == null)
                {
                    errorMessage = string.Format("Không thể tạo thư mục kết quả '{0}'.", fullPath);
                    return false;
                }
                probeDir = parent.FullName;
            }

            string probeFile = Path.Combine(probeDir, ".__flood_write_test_" + Guid.NewGuid().ToString("N") + ".tmp");
            try
            {
                using (FileStream fs = File.Create(probeFile, 1, FileOptions.DeleteOnClose))
                {
                    // Kiểm tra quyền ghi mà không để lại tệp tạm
                }
                return true;
            }
            catch (UnauthorizedAccessException)
            {
                errorMessage = string.Format("Không có quyền ghi vào thư mục kết quả:\n{0}", fullPath);
                return false;
            }
            catch (IOException ex)
            {
                errorMessage = string.Format("Thư mục kết quả không thể ghi dữ liệu:\n{0}", ex.Message);
                return false;
            }
            catch (Exception ex)
            {
                errorMessage = string.Format("Không thể kiểm tra quyền ghi thư mục kết quả:\n{0}", ex.Message);
                return false;
            }
        }

        public static ISpatialReference GetMapOrLayerSpatialReference(IMap map, string extentLayerName)
        {
            if (map == null) return null;

            ILayer extentLayer = FindLayerByName(map, extentLayerName);
            if (extentLayer != null)
            {
                ISpatialReference layerSr = ExtractSpatialReference(extentLayer);
                if (LayerDataService.IsKnownSpatialReference(layerSr))
                {
                    return layerSr;
                }
            }

            try
            {
                if (LayerDataService.IsKnownSpatialReference(map.SpatialReference))
                {
                    return map.SpatialReference;
                }
            }
            catch
            {
                // bỏ qua
            }

            return null;
        }

        private static ISpatialReference ExtractSpatialReference(ILayer layer)
        {
            var featureLayer = layer as IFeatureLayer;
            if (featureLayer != null)
            {
                try
                {
                    return (featureLayer.FeatureClass as IGeoDataset)?.SpatialReference;
                }
                catch
                {
                    return null;
                }
            }

            var rasterLayer = layer as IRasterLayer;
            if (rasterLayer != null)
            {
                try
                {
                    var props = rasterLayer.Raster as IRasterProps;
                    if (props != null && LayerDataService.IsKnownSpatialReference(props.SpatialReference))
                    {
                        return props.SpatialReference;
                    }
                }
                catch
                {
                    // fallback bên dưới
                }

                try
                {
                    return (rasterLayer as IGeoDataset)?.SpatialReference;
                }
                catch
                {
                    return null;
                }
            }

            return null;
        }

        private static void TryAddSpatialReferenceOption(List<CrsOption> options, ISpatialReference sr)
        {
            if (!LayerDataService.IsKnownSpatialReference(sr)) return;

            int factoryCode = 0;
            try { factoryCode = sr.FactoryCode; } catch { factoryCode = 0; }
            string code = factoryCode > 0 ? "EPSG:" + factoryCode : string.Empty;

            if (!string.IsNullOrEmpty(code))
            {
                foreach (CrsOption existing in options)
                {
                    if (string.Equals(existing.Code, code, StringComparison.OrdinalIgnoreCase))
                    {
                        return;
                    }
                }
            }

            bool isProjected = sr is IProjectedCoordinateSystem;
            string srName = LayerDataService.FormatSpatialReference(sr);
            if (string.IsNullOrWhiteSpace(srName) || srName == LayerDataService.UnknownCrsLabel) return;

            string display = isProjected
                ? srName
                : srName + " – hệ địa lý, không dùng được";

            foreach (CrsOption existing in options)
            {
                if (string.Equals(existing.Name, display, StringComparison.OrdinalIgnoreCase))
                {
                    return;
                }
            }

            options.Add(new CrsOption
            {
                Code = string.IsNullOrEmpty(code) ? srName : code,
                Name = display,
                IsProjected = isProjected
            });
        }

        private static ILayer FindLayerRecursive(ILayer layer, string targetName)
        {
            if (layer == null) return null;

            var composite = layer as ICompositeLayer;
            if (composite != null)
            {
                try
                {
                    for (int i = 0; i < composite.Count; i++)
                    {
                        ILayer found = FindLayerRecursive(composite.get_Layer(i), targetName);
                        if (found != null) return found;
                    }
                }
                catch
                {
                    // bỏ qua group layer lỗi
                }
                return null;
            }

            if (!(layer is IFeatureLayer) && !(layer is IRasterLayer)) return null;
            if (!TocLayerService.IsLayerValidSafe(layer)) return null;

            string name = TocLayerService.GetLayerDisplayName(layer).Trim();
            if (string.Equals(name, targetName, StringComparison.OrdinalIgnoreCase))
            {
                return layer;
            }
            return null;
        }

        private static void CollectTypedLayersRecursive(
            ILayer layer,
            bool includePolygon,
            bool includeRaster,
            List<MapLayerOption> result,
            HashSet<string> seen)
        {
            if (layer == null) return;

            var composite = layer as ICompositeLayer;
            if (composite != null)
            {
                try
                {
                    for (int i = 0; i < composite.Count; i++)
                    {
                        CollectTypedLayersRecursive(composite.get_Layer(i), includePolygon, includeRaster, result, seen);
                    }
                }
                catch
                {
                    // bỏ qua group layer lỗi
                }
                return;
            }

            bool match = false;
            bool isRaster = false;

            var featureLayer = layer as IFeatureLayer;
            if (featureLayer != null && includePolygon)
            {
                if (!TocLayerService.IsLayerValidSafe(layer)) return;
                try
                {
                    if (featureLayer.FeatureClass != null &&
                        featureLayer.FeatureClass.ShapeType == esriGeometryType.esriGeometryPolygon)
                    {
                        match = true;
                    }
                }
                catch
                {
                    match = false;
                }
            }
            else if (layer is IRasterLayer && includeRaster)
            {
                if (!TocLayerService.IsLayerValidSafe(layer)) return;
                match = true;
                isRaster = true;
            }

            if (!match) return;

            string name = TocLayerService.GetLayerDisplayName(layer).Trim();
            if (string.IsNullOrEmpty(name)) return;
            if (!seen.Add(name)) return;

            result.Add(new MapLayerOption
            {
                Name = name,
                IsRaster = isRaster
            });
        }
    }
}
