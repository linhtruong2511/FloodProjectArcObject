using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using ESRI.ArcGIS.Carto;
using ESRI.ArcGIS.DataSourcesFile;
using ESRI.ArcGIS.DataSourcesGDB;
using ESRI.ArcGIS.DataSourcesRaster;
using ESRI.ArcGIS.esriSystem;
using ESRI.ArcGIS.Geodatabase;
using ESRI.ArcGIS.Geometry;
using FloodProject.Utils;
using Path = System.IO.Path;

namespace FloodProject.Services
{
    /// <summary>Kiểu nguồn dữ liệu hỗ trợ trong UC03.1 (NT-06, NT-07).</summary>
    public enum LayerSourceType
    {
        Shapefile = 0,
        FileGdbFeatureClass = 1,
        GeoTiff = 2,
        FileGdbRasterDataset = 3
    }

    /// <summary>Thông tin một lớp dữ liệu được quét từ nguồn để hiển thị trên FrmAddData.</summary>
    public sealed class LayerCandidateInfo
    {
        public string Name { get; set; }
        public string DatasetName { get; set; }
        public string FeatureDatasetName { get; set; }
        public string SourcePath { get; set; }
        public LayerSourceType SourceType { get; set; }
        public bool IsRaster { get; set; }
        public string TypeDisplay { get; set; }
        public string CrsDisplay { get; set; }
        public bool IsReadable { get; set; } = true;
        public string ErrorMessage { get; set; }
        public bool DefaultChecked { get; set; }
    }

    /// <summary>Kết quả kiểm tra và liệt kê các lớp trong một nguồn dữ liệu.</summary>
    public sealed class LayerSourceInspectResult
    {
        public bool Success { get; set; }
        public string SourcePath { get; set; }
        public LayerSourceType SourceType { get; set; }
        public List<LayerCandidateInfo> Layers { get; set; } = new List<LayerCandidateInfo>();
        public string ErrorMessage { get; set; }
    }

    /// <summary>Thông tin một lớp bị lệch hệ tọa độ so với bản đồ hiện tại (NT-12).</summary>
    public sealed class CrsMismatchInfo
    {
        public string LayerName { get; set; }
        public string LayerCrs { get; set; }
        public string MapCrs { get; set; }
    }

    /// <summary>Kết quả thêm danh sách lớp vào bản đồ.</summary>
    public sealed class LayerAddResult
    {
        public List<ILayer> AddedLayers { get; set; } = new List<ILayer>();
        public List<string> AddedNames { get; set; } = new List<string>();
        public List<string> FailedLayers { get; set; } = new List<string>();
        public List<CrsMismatchInfo> CrsMismatches { get; set; } = new List<CrsMismatchInfo>();
        public string MapCrsLabel { get; set; }
        public bool FirstLayerAdded { get; set; }
    }

    /// <summary>
    /// Kiểm tra nguồn dữ liệu, liệt kê lớp vector/raster, thêm lớp vào bản đồ
    /// và phát hiện lệch hệ tọa độ (UC03.1 / NT-06, NT-07, NT-12).
    /// </summary>
    public static class LayerDataService
    {
        public const string UnknownCrsLabel = "Chưa xác định";

        public static bool IsRasterSource(LayerSourceType sourceType)
        {
            return sourceType == LayerSourceType.GeoTiff ||
                   sourceType == LayerSourceType.FileGdbRasterDataset;
        }

        public static bool IsFileGdbSource(LayerSourceType sourceType)
        {
            return sourceType == LayerSourceType.FileGdbFeatureClass ||
                   sourceType == LayerSourceType.FileGdbRasterDataset;
        }

        public static bool ValidateSourcePath(string path, LayerSourceType sourceType, out string errorMessage)
        {
            errorMessage = null;

            if (string.IsNullOrWhiteSpace(path))
            {
                errorMessage = "Vui lòng chọn nguồn dữ liệu.";
                return false;
            }

            string trimmed = path.Trim();
            try
            {
                switch (sourceType)
                {
                    case LayerSourceType.Shapefile:
                        return ValidateShapefileOrFolder(trimmed, out errorMessage);

                    case LayerSourceType.GeoTiff:
                        return ValidateGeoTiffOrFolder(trimmed, out errorMessage);

                    case LayerSourceType.FileGdbFeatureClass:
                    case LayerSourceType.FileGdbRasterDataset:
                        return ValidateFileGdbPath(trimmed, out errorMessage);

                    default:
                        errorMessage = "Kiểu nguồn dữ liệu không được hỗ trợ.";
                        return false;
                }
            }
            catch (UnauthorizedAccessException)
            {
                errorMessage = "Không có quyền truy cập nguồn dữ liệu:\n" + trimmed;
                return false;
            }
            catch (IOException ex)
            {
                errorMessage = "Không thể đọc nguồn dữ liệu:\n" + ex.Message;
                return false;
            }
            catch (Exception ex)
            {
                errorMessage = "Đường dẫn nguồn dữ liệu không hợp lệ:\n" + ex.Message;
                return false;
            }
        }

        public static LayerSourceInspectResult InspectSource(string path, LayerSourceType sourceType)
        {
            var result = new LayerSourceInspectResult
            {
                SourcePath = path != null ? path.Trim() : string.Empty,
                SourceType = sourceType
            };

            string validationError;
            if (!ValidateSourcePath(result.SourcePath, sourceType, out validationError))
            {
                result.ErrorMessage = validationError;
                return result;
            }

            try
            {
                switch (sourceType)
                {
                    case LayerSourceType.Shapefile:
                        if (Directory.Exists(result.SourcePath))
                        {
                            string[] shpFiles = Directory.GetFiles(result.SourcePath, "*.shp", SearchOption.TopDirectoryOnly);
                            System.Array.Sort(shpFiles, StringComparer.OrdinalIgnoreCase);
                            return InspectFiles(shpFiles, sourceType, autoCheckAll: false, displaySourcePath: result.SourcePath);
                        }
                        return InspectFiles(new[] { result.SourcePath }, sourceType, autoCheckAll: true, displaySourcePath: result.SourcePath);

                    case LayerSourceType.GeoTiff:
                        if (Directory.Exists(result.SourcePath))
                        {
                            var tifList = new List<string>();
                            tifList.AddRange(Directory.GetFiles(result.SourcePath, "*.tif", SearchOption.TopDirectoryOnly));
                            tifList.AddRange(Directory.GetFiles(result.SourcePath, "*.tiff", SearchOption.TopDirectoryOnly));
                            tifList.Sort(StringComparer.OrdinalIgnoreCase);
                            return InspectFiles(tifList, sourceType, autoCheckAll: false, displaySourcePath: result.SourcePath);
                        }
                        return InspectFiles(new[] { result.SourcePath }, sourceType, autoCheckAll: true, displaySourcePath: result.SourcePath);

                    case LayerSourceType.FileGdbFeatureClass:
                        return InspectFileGdbFeatureClasses(result.SourcePath);

                    case LayerSourceType.FileGdbRasterDataset:
                        return InspectFileGdbRasterDatasets(result.SourcePath);

                    default:
                        result.ErrorMessage = "Kiểu nguồn dữ liệu không được hỗ trợ.";
                        return result;
                }
            }
            catch (UnauthorizedAccessException)
            {
                result.ErrorMessage = "Không có quyền truy cập nguồn dữ liệu:\n" + result.SourcePath;
                return result;
            }
            catch (IOException ex)
            {
                result.ErrorMessage = "Không thể đọc nguồn dữ liệu:\n" + ex.Message;
                return result;
            }
            catch (COMException ex)
            {
                result.ErrorMessage = "Nguồn dữ liệu không hợp lệ hoặc không đọc được.\nChi tiết: " + ex.Message;
                return result;
            }
            catch (Exception ex)
            {
                result.ErrorMessage = "Không thể đọc nguồn dữ liệu.\nChi tiết: " + ex.Message;
                return result;
            }
        }

        public static LayerSourceInspectResult InspectFiles(
            IEnumerable<string> filePaths,
            LayerSourceType sourceType,
            bool autoCheckAll = true,
            string displaySourcePath = null)
        {
            var result = new LayerSourceInspectResult
            {
                SourceType = sourceType,
                SourcePath = displaySourcePath ?? string.Empty
            };

            if (filePaths == null)
            {
                result.ErrorMessage = "Không có tệp dữ liệu nào được chọn.";
                return result;
            }

            var files = new List<string>();
            foreach (string p in filePaths)
            {
                if (!string.IsNullOrWhiteSpace(p))
                {
                    files.Add(p.Trim());
                }
            }

            if (files.Count == 0)
            {
                result.ErrorMessage = sourceType == LayerSourceType.Shapefile
                    ? "Không tìm thấy tệp Shapefile (.shp) nào trong nguồn đã chọn."
                    : "Không tìm thấy tệp GeoTIFF (.tif / .tiff) nào trong nguồn đã chọn.";
                return result;
            }

            if (string.IsNullOrEmpty(result.SourcePath))
            {
                result.SourcePath = files.Count == 1 ? files[0] : Path.GetDirectoryName(files[0]);
            }

            foreach (string filePath in files)
            {
                LayerCandidateInfo candidate = sourceType == LayerSourceType.Shapefile
                    ? InspectSingleShapefile(filePath)
                    : InspectSingleGeoTiff(filePath);
                candidate.DefaultChecked = candidate.IsReadable && (autoCheckAll || files.Count == 1);
                result.Layers.Add(candidate);
            }

            result.Success = true;
            return result;
        }

        public static LayerAddResult AddLayersToMap(IMap map, IEnumerable<LayerCandidateInfo> candidates)
        {
            var result = new LayerAddResult();
            if (map == null || candidates == null)
            {
                return result;
            }

            bool wasEmpty = map.LayerCount == 0;
            ISpatialReference referenceSr = ResolveMapReferenceSpatialReference(map);
            bool hasReferenceSr = IsKnownSpatialReference(referenceSr);
            result.MapCrsLabel = hasReferenceSr ? FormatSpatialReference(referenceSr) : UnknownCrsLabel;

            foreach (LayerCandidateInfo candidate in candidates)
            {
                if (candidate == null) continue;

                string displayName = string.IsNullOrWhiteSpace(candidate.Name)
                    ? Path.GetFileNameWithoutExtension(candidate.SourcePath)
                    : candidate.Name;

                if (!candidate.IsReadable)
                {
                    string reason = string.IsNullOrWhiteSpace(candidate.ErrorMessage)
                        ? "Không thể đọc dữ liệu lớp này."
                        : candidate.ErrorMessage;
                    result.FailedLayers.Add(displayName + ": " + reason);
                    continue;
                }

                try
                {
                    ISpatialReference layerSr;
                    ILayer layer = CreateLayer(candidate, out layerSr);

                    if (layer == null)
                    {
                        result.FailedLayers.Add(displayName + ": Không thể khởi tạo lớp dữ liệu.");
                        continue;
                    }

                    bool isValid = true;
                    try
                    {
                        isValid = layer.Valid;
                    }
                    catch
                    {
                        isValid = false;
                    }

                    if (!isValid)
                    {
                        result.FailedLayers.Add(displayName + ": Lớp dữ liệu không hợp lệ hoặc mất liên kết nguồn.");
                        continue;
                    }

                    bool layerHasKnownSr = IsKnownSpatialReference(layerSr);

                    if (!hasReferenceSr && map.LayerCount == 0 && layerHasKnownSr)
                    {
                        // Lớp hợp lệ đầu tiên trên bản đồ trống sẽ xác định hệ tọa độ tham chiếu của bản đồ.
                        try
                        {
                            map.SpatialReference = layerSr;
                        }
                        catch
                        {
                            // một số bản đồ có thể từ chối gán CRS, vẫn tiếp tục thêm lớp
                        }

                        referenceSr = layerSr;
                        hasReferenceSr = true;
                        result.MapCrsLabel = FormatSpatialReference(referenceSr);
                    }
                    else if (hasReferenceSr || layerHasKnownSr)
                    {
                        if (!AreSpatialReferencesEqual(layerSr, referenceSr))
                        {
                            result.CrsMismatches.Add(new CrsMismatchInfo
                            {
                                LayerName = layer.Name,
                                LayerCrs = FormatSpatialReference(layerSr),
                                MapCrs = hasReferenceSr ? FormatSpatialReference(referenceSr) : UnknownCrsLabel
                            });
                        }
                    }

                    map.AddLayer(layer);
                    result.AddedLayers.Add(layer);
                    result.AddedNames.Add(layer.Name);
                }
                catch (UnauthorizedAccessException)
                {
                    result.FailedLayers.Add(displayName + ": Không có quyền đọc dữ liệu.");
                }
                catch (IOException ex)
                {
                    result.FailedLayers.Add(displayName + ": Lỗi đọc tệp (" + ex.Message + ").");
                }
                catch (COMException ex)
                {
                    result.FailedLayers.Add(displayName + ": Không đọc được dữ liệu ArcGIS (" + ex.Message + ").");
                }
                catch (Exception ex)
                {
                    result.FailedLayers.Add(displayName + ": " + ex.Message);
                }
            }

            result.FirstLayerAdded = wasEmpty && result.AddedLayers.Count > 0;
            return result;
        }

        public static bool IsKnownSpatialReference(ISpatialReference sr)
        {
            if (sr == null) return false;
            if (sr is IUnknownCoordinateSystem) return false;

            try
            {
                string name = sr.Name;
                if (string.IsNullOrWhiteSpace(name)) return false;
                if (string.Equals(name, "Unknown", StringComparison.OrdinalIgnoreCase)) return false;
                return true;
            }
            catch
            {
                return false;
            }
        }

        public static bool AreSpatialReferencesEqual(ISpatialReference a, ISpatialReference b)
        {
            bool aKnown = IsKnownSpatialReference(a);
            bool bKnown = IsKnownSpatialReference(b);

            if (!aKnown && !bKnown) return true;
            if (aKnown != bKnown) return false;

            try
            {
                int aCode = a.FactoryCode;
                int bCode = b.FactoryCode;
                if (aCode > 0 && bCode > 0)
                {
                    return aCode == bCode;
                }

                var cloneA = a as IClone;
                var cloneB = b as IClone;
                if (cloneA != null && cloneB != null && cloneA.IsEqual(cloneB))
                {
                    return true;
                }

                return string.Equals(a.Name, b.Name, StringComparison.OrdinalIgnoreCase);
            }
            catch
            {
                return false;
            }
        }

        public static string FormatSpatialReference(ISpatialReference sr)
        {
            if (!IsKnownSpatialReference(sr))
            {
                return UnknownCrsLabel;
            }

            try
            {
                string name = sr.Name.Trim();
                int code = sr.FactoryCode;
                if (code > 0)
                {
                    string authority = code >= 100000 ? "WKID" : "EPSG";
                    return string.Format("{0} ({1}:{2})", name, authority, code);
                }
                return name;
            }
            catch
            {
                return UnknownCrsLabel;
            }
        }

        public static string GetGeometryTypeLabel(esriGeometryType shapeType)
        {
            switch (shapeType)
            {
                case esriGeometryType.esriGeometryPoint:
                    return "Point";
                case esriGeometryType.esriGeometryMultipoint:
                    return "Multipoint";
                case esriGeometryType.esriGeometryPolyline:
                case esriGeometryType.esriGeometryLine:
                    return "Polyline";
                case esriGeometryType.esriGeometryPolygon:
                    return "Polygon";
                case esriGeometryType.esriGeometryMultiPatch:
                    return "MultiPatch";
                default:
                    return "Vector";
            }
        }

        public static string GetPixelTypeLabel(rstPixelType pixelType)
        {
            switch (pixelType)
            {
                case rstPixelType.PT_U1:
                    return "Raster (1-bit)";
                case rstPixelType.PT_U2:
                    return "Raster (2-bit)";
                case rstPixelType.PT_U4:
                    return "Raster (4-bit)";
                case rstPixelType.PT_CHAR:
                    return "Raster (Int8)";
                case rstPixelType.PT_UCHAR:
                    return "Raster (UInt8)";
                case rstPixelType.PT_SHORT:
                    return "Raster (Int16)";
                case rstPixelType.PT_USHORT:
                    return "Raster (UInt16)";
                case rstPixelType.PT_LONG:
                    return "Raster (Int32)";
                case rstPixelType.PT_ULONG:
                    return "Raster (UInt32)";
                case rstPixelType.PT_FLOAT:
                    return "Raster (Float32)";
                case rstPixelType.PT_DOUBLE:
                    return "Raster (Float64)";
                case rstPixelType.PT_COMPLEX:
                    return "Raster (Complex32)";
                case rstPixelType.PT_DCOMPLEX:
                    return "Raster (Complex64)";
                default:
                    return "Raster";
            }
        }

        private static bool ValidateShapefileOrFolder(string path, out string errorMessage)
        {
            errorMessage = null;

            if (Directory.Exists(path))
            {
                string[] files = Directory.GetFiles(path, "*.shp", SearchOption.TopDirectoryOnly);
                if (files.Length == 0)
                {
                    errorMessage = "Thư mục đã chọn không chứa tệp Shapefile (.shp) nào:\n" + path;
                    return false;
                }
                return true;
            }

            if (!File.Exists(path))
            {
                errorMessage = "Không tìm thấy tệp Shapefile:\n" + path;
                return false;
            }

            if (!string.Equals(Path.GetExtension(path), ".shp", StringComparison.OrdinalIgnoreCase))
            {
                errorMessage = "Tệp không đúng định dạng Shapefile (*.shp).";
                return false;
            }

            var info = new FileInfo(path);
            if (info.Length == 0)
            {
                errorMessage = "Tệp Shapefile bị rỗng (0 byte) hoặc hỏng.";
                return false;
            }

            string dir = Path.GetDirectoryName(path);
            string baseName = Path.GetFileNameWithoutExtension(path);
            string shxPath = Path.Combine(dir, baseName + ".shx");
            string dbfPath = Path.Combine(dir, baseName + ".dbf");

            var missing = new List<string>();
            if (!File.Exists(shxPath)) missing.Add(".shx");
            if (!File.Exists(dbfPath)) missing.Add(".dbf");
            if (missing.Count > 0)
            {
                errorMessage = "Tệp Shapefile bị thiếu tệp đi kèm bắt buộc (" + string.Join(", ", missing) + "):\n" + path;
                return false;
            }

            return true;
        }

        private static bool ValidateGeoTiffOrFolder(string path, out string errorMessage)
        {
            errorMessage = null;

            if (Directory.Exists(path))
            {
                string[] tif = Directory.GetFiles(path, "*.tif", SearchOption.TopDirectoryOnly);
                string[] tiff = Directory.GetFiles(path, "*.tiff", SearchOption.TopDirectoryOnly);
                if (tif.Length == 0 && tiff.Length == 0)
                {
                    errorMessage = "Thư mục đã chọn không chứa tệp GeoTIFF (.tif / .tiff) nào:\n" + path;
                    return false;
                }
                return true;
            }

            if (!File.Exists(path))
            {
                errorMessage = "Không tìm thấy tệp GeoTIFF:\n" + path;
                return false;
            }

            string ext = Path.GetExtension(path);
            if (!string.Equals(ext, ".tif", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(ext, ".tiff", StringComparison.OrdinalIgnoreCase))
            {
                errorMessage = "Tệp không đúng định dạng GeoTIFF (*.tif, *.tiff).";
                return false;
            }

            var info = new FileInfo(path);
            if (info.Length == 0)
            {
                errorMessage = "Tệp GeoTIFF bị rỗng (0 byte) hoặc hỏng.";
                return false;
            }

            return true;
        }

        private static bool ValidateFileGdbPath(string path, out string errorMessage)
        {
            errorMessage = null;

            if (!Directory.Exists(path))
            {
                errorMessage = "Không tìm thấy thư mục File Geodatabase (.gdb):\n" + path;
                return false;
            }

            IWorkspaceFactory wsFactory = new FileGDBWorkspaceFactory();
            if (!wsFactory.IsWorkspace(path))
            {
                errorMessage = "Thư mục đã chọn không phải File Geodatabase (.gdb) hợp lệ:\n" + path;
                return false;
            }

            return true;
        }

        private static LayerCandidateInfo InspectSingleShapefile(string filePath)
        {
            string name = Path.GetFileNameWithoutExtension(filePath);
            var candidate = new LayerCandidateInfo
            {
                Name = name,
                DatasetName = Path.GetFileName(filePath),
                SourcePath = filePath,
                SourceType = LayerSourceType.Shapefile,
                IsRaster = false,
                TypeDisplay = "Vector",
                CrsDisplay = UnknownCrsLabel
            };

            string error;
            if (!ValidateShapefileOrFolder(filePath, out error))
            {
                candidate.IsReadable = false;
                candidate.ErrorMessage = error;
                candidate.TypeDisplay = "Không đọc được";
                return candidate;
            }

            try
            {
                string folder = Path.GetDirectoryName(filePath);
                IWorkspaceFactory wsFactory = new ShapefileWorkspaceFactory();
                IWorkspace workspace = wsFactory.OpenFromFile(folder, 0);
                var featureWorkspace = workspace as IFeatureWorkspace;
                if (featureWorkspace == null)
                {
                    candidate.IsReadable = false;
                    candidate.ErrorMessage = "Không thể mở không gian làm việc Shapefile.";
                    candidate.TypeDisplay = "Không đọc được";
                    return candidate;
                }

                IFeatureClass fc = featureWorkspace.OpenFeatureClass(candidate.DatasetName);
                candidate.TypeDisplay = GetGeometryTypeLabel(fc.ShapeType);
                candidate.CrsDisplay = FormatSpatialReference((fc as IGeoDataset)?.SpatialReference);
                candidate.IsReadable = true;
            }
            catch (COMException ex)
            {
                candidate.IsReadable = false;
                candidate.ErrorMessage = "Tệp Shapefile không hợp lệ hoặc bị hỏng (" + ex.Message + ").";
                candidate.TypeDisplay = "Không đọc được";
            }
            catch (Exception ex)
            {
                candidate.IsReadable = false;
                candidate.ErrorMessage = ex.Message;
                candidate.TypeDisplay = "Không đọc được";
            }

            return candidate;
        }

        private static LayerCandidateInfo InspectSingleGeoTiff(string filePath)
        {
            string name = Path.GetFileNameWithoutExtension(filePath);
            var candidate = new LayerCandidateInfo
            {
                Name = name,
                DatasetName = Path.GetFileName(filePath),
                SourcePath = filePath,
                SourceType = LayerSourceType.GeoTiff,
                IsRaster = true,
                TypeDisplay = "Raster",
                CrsDisplay = UnknownCrsLabel
            };

            string error;
            if (!ValidateGeoTiffOrFolder(filePath, out error))
            {
                candidate.IsReadable = false;
                candidate.ErrorMessage = error;
                candidate.TypeDisplay = "Không đọc được";
                return candidate;
            }

            try
            {
                string folder = Path.GetDirectoryName(filePath);
                IWorkspaceFactory wsFactory = new RasterWorkspaceFactory();
                IWorkspace workspace = wsFactory.OpenFromFile(folder, 0);
                var rasterWorkspace = workspace as IRasterWorkspace;
                if (rasterWorkspace == null)
                {
                    candidate.IsReadable = false;
                    candidate.ErrorMessage = "Không thể mở không gian làm việc Raster.";
                    candidate.TypeDisplay = "Không đọc được";
                    return candidate;
                }

                IRasterDataset dataset = rasterWorkspace.OpenRasterDataset(candidate.DatasetName);
                FillRasterMetadata(dataset, candidate);
                candidate.IsReadable = true;
            }
            catch (COMException ex)
            {
                candidate.IsReadable = false;
                candidate.ErrorMessage = "Tệp GeoTIFF không hợp lệ hoặc bị hỏng (" + ex.Message + ").";
                candidate.TypeDisplay = "Không đọc được";
            }
            catch (Exception ex)
            {
                candidate.IsReadable = false;
                candidate.ErrorMessage = ex.Message;
                candidate.TypeDisplay = "Không đọc được";
            }

            return candidate;
        }

        private static LayerSourceInspectResult InspectFileGdbFeatureClasses(string gdbPath)
        {
            var result = new LayerSourceInspectResult
            {
                SourcePath = gdbPath,
                SourceType = LayerSourceType.FileGdbFeatureClass
            };

            IWorkspaceFactory wsFactory = new FileGDBWorkspaceFactory();
            IWorkspace workspace = wsFactory.OpenFromFile(gdbPath, 0);
            var featureWorkspace = workspace as IFeatureWorkspace;
            if (featureWorkspace == null)
            {
                result.ErrorMessage = "Không thể mở File Geodatabase như nguồn dữ liệu Vector.";
                return result;
            }

            // 1. Standalone Feature Classes ở cấp gốc
            IEnumDatasetName fcNames = null;
            try
            {
                fcNames = workspace.get_DatasetNames(esriDatasetType.esriDTFeatureClass);
                if (fcNames != null)
                {
                    fcNames.Reset();
                    IDatasetName dsName;
                    while ((dsName = fcNames.Next()) != null)
                    {
                        result.Layers.Add(InspectGdbFeatureClass(featureWorkspace, gdbPath, dsName.Name, null));
                    }
                }
            }
            finally
            {
                ArcComHelper.ReleaseComObject(fcNames);
            }

            // 2. Feature Classes nằm trong Feature Dataset
            IEnumDatasetName fdNames = null;
            try
            {
                fdNames = workspace.get_DatasetNames(esriDatasetType.esriDTFeatureDataset);
                if (fdNames != null)
                {
                    fdNames.Reset();
                    IDatasetName fdName;
                    while ((fdName = fdNames.Next()) != null)
                    {
                        IEnumDatasetName subNames = null;
                        try
                        {
                            subNames = fdName.SubsetNames;
                            if (subNames == null) continue;
                            subNames.Reset();
                            IDatasetName subName;
                            while ((subName = subNames.Next()) != null)
                            {
                                if (subName.Type == esriDatasetType.esriDTFeatureClass)
                                {
                                    result.Layers.Add(InspectGdbFeatureClass(featureWorkspace, gdbPath, subName.Name, fdName.Name));
                                }
                            }
                        }
                        finally
                        {
                            ArcComHelper.ReleaseComObject(subNames);
                        }
                    }
                }
            }
            finally
            {
                ArcComHelper.ReleaseComObject(fdNames);
            }

            result.Layers.Sort((a, b) => string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase));

            if (result.Layers.Count == 0)
            {
                result.ErrorMessage = "File Geodatabase không chứa Feature Class nào:\n" + gdbPath;
                return result;
            }

            if (result.Layers.Count == 1 && result.Layers[0].IsReadable)
            {
                result.Layers[0].DefaultChecked = true;
            }

            result.Success = true;
            return result;
        }

        private static LayerCandidateInfo InspectGdbFeatureClass(
            IFeatureWorkspace featureWorkspace,
            string gdbPath,
            string datasetName,
            string featureDatasetName)
        {
            var candidate = new LayerCandidateInfo
            {
                Name = datasetName,
                DatasetName = datasetName,
                FeatureDatasetName = featureDatasetName,
                SourcePath = gdbPath,
                SourceType = LayerSourceType.FileGdbFeatureClass,
                IsRaster = false,
                TypeDisplay = "Vector",
                CrsDisplay = UnknownCrsLabel
            };

            try
            {
                IFeatureClass fc = featureWorkspace.OpenFeatureClass(datasetName);
                candidate.TypeDisplay = GetGeometryTypeLabel(fc.ShapeType);
                candidate.CrsDisplay = FormatSpatialReference((fc as IGeoDataset)?.SpatialReference);
                candidate.IsReadable = true;
            }
            catch (COMException ex)
            {
                candidate.IsReadable = false;
                candidate.ErrorMessage = "Không thể đọc Feature Class (" + ex.Message + ").";
                candidate.TypeDisplay = "Không đọc được";
            }
            catch (Exception ex)
            {
                candidate.IsReadable = false;
                candidate.ErrorMessage = ex.Message;
                candidate.TypeDisplay = "Không đọc được";
            }

            return candidate;
        }

        private static LayerSourceInspectResult InspectFileGdbRasterDatasets(string gdbPath)
        {
            var result = new LayerSourceInspectResult
            {
                SourcePath = gdbPath,
                SourceType = LayerSourceType.FileGdbRasterDataset
            };

            IWorkspaceFactory wsFactory = new FileGDBWorkspaceFactory();
            IWorkspace workspace = wsFactory.OpenFromFile(gdbPath, 0);
            var rasterWorkspaceEx = workspace as IRasterWorkspaceEx;
            if (rasterWorkspaceEx == null)
            {
                result.ErrorMessage = "Không thể mở File Geodatabase như nguồn dữ liệu Raster.";
                return result;
            }

            IEnumDatasetName rasterNames = null;
            try
            {
                rasterNames = workspace.get_DatasetNames(esriDatasetType.esriDTRasterDataset);
                if (rasterNames != null)
                {
                    rasterNames.Reset();
                    IDatasetName dsName;
                    while ((dsName = rasterNames.Next()) != null)
                    {
                        var candidate = new LayerCandidateInfo
                        {
                            Name = dsName.Name,
                            DatasetName = dsName.Name,
                            SourcePath = gdbPath,
                            SourceType = LayerSourceType.FileGdbRasterDataset,
                            IsRaster = true,
                            TypeDisplay = "Raster",
                            CrsDisplay = UnknownCrsLabel
                        };

                        try
                        {
                            IRasterDataset dataset = rasterWorkspaceEx.OpenRasterDataset(dsName.Name);
                            FillRasterMetadata(dataset, candidate);
                            candidate.IsReadable = true;
                        }
                        catch (COMException ex)
                        {
                            candidate.IsReadable = false;
                            candidate.ErrorMessage = "Không thể đọc Raster Dataset (" + ex.Message + ").";
                            candidate.TypeDisplay = "Không đọc được";
                        }
                        catch (Exception ex)
                        {
                            candidate.IsReadable = false;
                            candidate.ErrorMessage = ex.Message;
                            candidate.TypeDisplay = "Không đọc được";
                        }

                        result.Layers.Add(candidate);
                    }
                }
            }
            finally
            {
                ArcComHelper.ReleaseComObject(rasterNames);
            }

            result.Layers.Sort((a, b) => string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase));

            if (result.Layers.Count == 0)
            {
                result.ErrorMessage = "File Geodatabase không chứa Raster Dataset nào:\n" + gdbPath;
                return result;
            }

            if (result.Layers.Count == 1 && result.Layers[0].IsReadable)
            {
                result.Layers[0].DefaultChecked = true;
            }

            result.Success = true;
            return result;
        }

        private static void FillRasterMetadata(IRasterDataset dataset, LayerCandidateInfo candidate)
        {
            if (dataset == null)
            {
                candidate.IsReadable = false;
                candidate.ErrorMessage = "Không thể mở dữ liệu Raster.";
                return;
            }

            try
            {
                var bandCollection = dataset as IRasterBandCollection;
                if (bandCollection != null && bandCollection.Count > 0)
                {
                    IRasterBand band = bandCollection.Item(0);
                    var props = band as IRasterProps;
                    if (props != null)
                    {
                        candidate.TypeDisplay = GetPixelTypeLabel(props.PixelType);
                        if (IsKnownSpatialReference(props.SpatialReference))
                        {
                            candidate.CrsDisplay = FormatSpatialReference(props.SpatialReference);
                            return;
                        }
                    }
                }
            }
            catch
            {
                // fallback sang IGeoDataset bên dưới
            }

            var geoDataset = dataset as IGeoDataset;
            if (geoDataset != null)
            {
                candidate.CrsDisplay = FormatSpatialReference(geoDataset.SpatialReference);
            }
        }

        private static ILayer CreateLayer(LayerCandidateInfo candidate, out ISpatialReference layerSr)
        {
            layerSr = null;

            switch (candidate.SourceType)
            {
                case LayerSourceType.Shapefile:
                    return CreateShapefileLayer(candidate, out layerSr);

                case LayerSourceType.FileGdbFeatureClass:
                    return CreateFileGdbFeatureLayer(candidate, out layerSr);

                case LayerSourceType.GeoTiff:
                    return CreateGeoTiffLayer(candidate, out layerSr);

                case LayerSourceType.FileGdbRasterDataset:
                    return CreateFileGdbRasterLayer(candidate, out layerSr);

                default:
                    throw new NotSupportedException("Kiểu nguồn dữ liệu không được hỗ trợ.");
            }
        }

        private static ILayer CreateShapefileLayer(LayerCandidateInfo candidate, out ISpatialReference layerSr)
        {
            string error;
            if (!ValidateShapefileOrFolder(candidate.SourcePath, out error))
            {
                throw new InvalidDataException(error);
            }

            string folder = Path.GetDirectoryName(candidate.SourcePath);
            string fileName = string.IsNullOrEmpty(candidate.DatasetName)
                ? Path.GetFileName(candidate.SourcePath)
                : candidate.DatasetName;

            IWorkspaceFactory wsFactory = new ShapefileWorkspaceFactory();
            var featureWorkspace = wsFactory.OpenFromFile(folder, 0) as IFeatureWorkspace;
            if (featureWorkspace == null)
            {
                throw new InvalidOperationException("Không thể mở thư mục Shapefile.");
            }

            IFeatureClass fc = featureWorkspace.OpenFeatureClass(fileName);
            layerSr = (fc as IGeoDataset)?.SpatialReference;

            IFeatureLayer layer = new FeatureLayer();
            layer.FeatureClass = fc;
            layer.Name = string.IsNullOrWhiteSpace(candidate.Name)
                ? Path.GetFileNameWithoutExtension(candidate.SourcePath)
                : candidate.Name;
            return layer;
        }

        private static ILayer CreateFileGdbFeatureLayer(LayerCandidateInfo candidate, out ISpatialReference layerSr)
        {
            string error;
            if (!ValidateFileGdbPath(candidate.SourcePath, out error))
            {
                throw new InvalidDataException(error);
            }

            IWorkspaceFactory wsFactory = new FileGDBWorkspaceFactory();
            var featureWorkspace = wsFactory.OpenFromFile(candidate.SourcePath, 0) as IFeatureWorkspace;
            if (featureWorkspace == null)
            {
                throw new InvalidOperationException("Không thể mở File Geodatabase.");
            }

            IFeatureClass fc = featureWorkspace.OpenFeatureClass(candidate.DatasetName);
            layerSr = (fc as IGeoDataset)?.SpatialReference;

            IFeatureLayer layer = new FeatureLayer();
            layer.FeatureClass = fc;
            layer.Name = string.IsNullOrWhiteSpace(candidate.Name) ? candidate.DatasetName : candidate.Name;
            return layer;
        }

        private static ILayer CreateGeoTiffLayer(LayerCandidateInfo candidate, out ISpatialReference layerSr)
        {
            string error;
            if (!ValidateGeoTiffOrFolder(candidate.SourcePath, out error))
            {
                throw new InvalidDataException(error);
            }

            string folder = Path.GetDirectoryName(candidate.SourcePath);
            string fileName = string.IsNullOrEmpty(candidate.DatasetName)
                ? Path.GetFileName(candidate.SourcePath)
                : candidate.DatasetName;

            IWorkspaceFactory wsFactory = new RasterWorkspaceFactory();
            var rasterWorkspace = wsFactory.OpenFromFile(folder, 0) as IRasterWorkspace;
            if (rasterWorkspace == null)
            {
                throw new InvalidOperationException("Không thể mở thư mục chứa GeoTIFF.");
            }

            IRasterDataset dataset = rasterWorkspace.OpenRasterDataset(fileName);
            layerSr = ExtractRasterSpatialReference(dataset);

            IRasterLayer layer = new RasterLayer();
            layer.CreateFromDataset(dataset);
            layer.Name = string.IsNullOrWhiteSpace(candidate.Name)
                ? Path.GetFileNameWithoutExtension(candidate.SourcePath)
                : candidate.Name;
            return layer;
        }

        private static ILayer CreateFileGdbRasterLayer(LayerCandidateInfo candidate, out ISpatialReference layerSr)
        {
            string error;
            if (!ValidateFileGdbPath(candidate.SourcePath, out error))
            {
                throw new InvalidDataException(error);
            }

            IWorkspaceFactory wsFactory = new FileGDBWorkspaceFactory();
            var rasterWorkspaceEx = wsFactory.OpenFromFile(candidate.SourcePath, 0) as IRasterWorkspaceEx;
            if (rasterWorkspaceEx == null)
            {
                throw new InvalidOperationException("Không thể mở File Geodatabase như nguồn Raster.");
            }

            IRasterDataset dataset = rasterWorkspaceEx.OpenRasterDataset(candidate.DatasetName);
            layerSr = ExtractRasterSpatialReference(dataset);

            IRasterLayer layer = new RasterLayer();
            layer.CreateFromDataset(dataset);
            layer.Name = string.IsNullOrWhiteSpace(candidate.Name) ? candidate.DatasetName : candidate.Name;
            return layer;
        }

        private static ISpatialReference ExtractRasterSpatialReference(IRasterDataset dataset)
        {
            if (dataset == null) return null;

            try
            {
                var bandCollection = dataset as IRasterBandCollection;
                if (bandCollection != null && bandCollection.Count > 0)
                {
                    var props = bandCollection.Item(0) as IRasterProps;
                    if (props != null && IsKnownSpatialReference(props.SpatialReference))
                    {
                        return props.SpatialReference;
                    }
                }
            }
            catch
            {
                // fallback sang IGeoDataset bên dưới
            }

            try
            {
                return (dataset as IGeoDataset)?.SpatialReference;
            }
            catch
            {
                return null;
            }
        }

        private static ISpatialReference ResolveMapReferenceSpatialReference(IMap map)
        {
            try
            {
                if (IsKnownSpatialReference(map.SpatialReference))
                {
                    return map.SpatialReference;
                }
            }
            catch
            {
                // tiếp tục kiểm tra các lớp đang có
            }

            for (int i = 0; i < map.LayerCount; i++)
            {
                ISpatialReference layerSr = ExtractLayerSpatialReference(map.get_Layer(i));
                if (IsKnownSpatialReference(layerSr))
                {
                    return layerSr;
                }
            }

            return null;
        }

        private static ISpatialReference ExtractLayerSpatialReference(ILayer layer)
        {
            if (layer == null) return null;

            var composite = layer as ICompositeLayer;
            if (composite != null)
            {
                for (int i = 0; i < composite.Count; i++)
                {
                    ISpatialReference childSr = ExtractLayerSpatialReference(composite.get_Layer(i));
                    if (IsKnownSpatialReference(childSr))
                    {
                        return childSr;
                    }
                }
                return null;
            }

            try
            {
                return (layer as IGeoDataset)?.SpatialReference;
            }
            catch
            {
                return null;
            }
        }
    }
}
