using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using ESRI.ArcGIS.Carto;
using ESRI.ArcGIS.DataSourcesGDB;
using ESRI.ArcGIS.DataSourcesRaster;
using ESRI.ArcGIS.Geodatabase;
using ESRI.ArcGIS.Geometry;
using FloodProject.Models;
using FloodProject.Utils;
using Path = System.IO.Path;

namespace FloodProject.Services
{
    /// <summary>
    /// Quản lý đường dẫn File Geodatabase kết quả, trích xuất đường dẫn vật lý của lớp trên bản đồ,
    /// đặt tên raster theo quy tắc SRS Bảng 2.15 và thêm/cập nhật lớp raster trên bản đồ (UC13).
    /// </summary>
    public static class WorkspaceHelper
    {
        public const string DefaultResultGdbName = "CuuHoLu_KetQua.gdb";

        private static readonly Dictionary<string, string> SourceShortNames =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { "VungNgapLichSu", "VungNgap" },
                { "GiaoThong", "GiaoThong" },
                { "ThuyHe", "ThuyHe" },
                { "DanCu", "DanCu" },
                { "CoSoHienCo", "CoSoHienCo" },
                { "SuDungDat", "SuDungDat" },
                { "VungCam", "VungCam" },
                { "DEM_30m", "DEM" },
                { "DoDoc_30m", "DoDoc" }
            };

        /// <summary>
        /// Xác định đường dẫn File Geodatabase lưu kết quả raster cho kịch bản.
        /// Ưu tiên: (1) nếu OutputFolder kết thúc bằng .gdb thì dùng trực tiếp;
        /// (2) nếu OutputFolder chứa CuuHoLu_KetQua.gdb thì dùng GDB đó;
        /// (3) nếu OutputFolder là thư mục mặc định "KetQua" và thư mục cha có CuuHoLu_KetQua.gdb thì dùng GDB dự án;
        /// (4) ngược lại tạo/dùng &lt;OutputFolder&gt;\CuuHoLu_KetQua.gdb;
        /// (5) nếu OutputFolder rỗng thì dò ngược từ thư mục ứng dụng tìm CuuHoLu_KetQua.gdb.
        /// </summary>
        public static string ResolveOutputGdbPath(AnalysisEnvironment env)
        {
            string configured = env != null && env.OutputFolder != null
                ? env.OutputFolder.Trim()
                : string.Empty;

            if (!string.IsNullOrEmpty(configured))
            {
                string full;
                try
                {
                    full = Path.GetFullPath(configured.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar));
                }
                catch
                {
                    full = configured;
                }

                if (full.EndsWith(".gdb", StringComparison.OrdinalIgnoreCase))
                {
                    return full;
                }

                string inside = Path.Combine(full, DefaultResultGdbName);
                if (Directory.Exists(inside))
                {
                    return inside;
                }

                string leaf = Path.GetFileName(full);
                if (string.Equals(leaf, "KetQua", StringComparison.OrdinalIgnoreCase))
                {
                    DirectoryInfo parent = Directory.GetParent(full);
                    if (parent != null)
                    {
                        string siblingGdb = Path.Combine(parent.FullName, DefaultResultGdbName);
                        if (Directory.Exists(siblingGdb))
                        {
                            return siblingGdb;
                        }
                    }
                }

                return inside;
            }

            string found = FindExistingResultGdbUpwards(AppDomain.CurrentDomain.BaseDirectory);
            if (!string.IsNullOrEmpty(found))
            {
                return found;
            }

            return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, DefaultResultGdbName);
        }

        private static string FindExistingResultGdbUpwards(string startDir)
        {
            if (string.IsNullOrWhiteSpace(startDir)) return null;

            try
            {
                DirectoryInfo current = new DirectoryInfo(startDir);
                for (int depth = 0; depth < 6 && current != null; depth++)
                {
                    string candidate = Path.Combine(current.FullName, DefaultResultGdbName);
                    if (Directory.Exists(candidate))
                    {
                        return candidate;
                    }
                    current = current.Parent;
                }
            }
            catch
            {
                // bỏ qua lỗi đường dẫn
            }

            return null;
        }

        /// <summary>Trả về tên rút gọn chuẩn theo SRS Bảng 2.15 cho lớp nguồn.</summary>
        public static string GetSourceShortName(string sourceLayer)
        {
            if (string.IsNullOrWhiteSpace(sourceLayer)) return "Nguon";

            string trimmed = sourceLayer.Trim();
            string mapped;
            if (SourceShortNames.TryGetValue(trimmed, out mapped))
            {
                return mapped;
            }

            return SanitizeDatasetName(trimmed, "Nguon");
        }

        /// <summary>Sinh tên dataset raster hợp lệ cho File Geodatabase (chỉ ASCII chữ/số/gạch dưới).</summary>
        public static string SanitizeDatasetName(string raw, string fallback = "Lop")
        {
            if (string.IsNullOrWhiteSpace(raw)) return fallback;

            string decomposed = raw.Trim().Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder(decomposed.Length);
            bool lastUnderscore = false;

            foreach (char ch in decomposed)
            {
                UnicodeCategory cat = CharUnicodeInfo.GetUnicodeCategory(ch);
                if (cat == UnicodeCategory.NonSpacingMark) continue;

                char mapped = ch;
                if (ch == 'đ') mapped = 'd';
                else if (ch == 'Đ') mapped = 'D';

                if ((mapped >= 'a' && mapped <= 'z') ||
                    (mapped >= 'A' && mapped <= 'Z') ||
                    (mapped >= '0' && mapped <= '9'))
                {
                    sb.Append(mapped);
                    lastUnderscore = false;
                }
                else if (!lastUnderscore && sb.Length > 0)
                {
                    sb.Append('_');
                    lastUnderscore = true;
                }
            }

            string cleaned = sb.ToString().Trim('_');
            if (string.IsNullOrEmpty(cleaned))
            {
                return fallback;
            }

            if (char.IsDigit(cleaned[0]))
            {
                cleaned = "L_" + cleaned;
            }

            if (cleaned.Length > 60)
            {
                cleaned = cleaned.Substring(0, 60).TrimEnd('_');
            }

            return cleaned;
        }

        /// <summary>
        /// Lấy đường dẫn vật lý đầy đủ của lớp vector/raster đang nạp trên bản đồ
        /// (hỗ trợ File Geodatabase gồm Feature Dataset, Shapefile, GeoTIFF/Grid).
        /// </summary>
        public static string GetLayerDatasetPath(ILayer layer)
        {
            if (layer == null) return null;

            var featureLayer = layer as IFeatureLayer;
            if (featureLayer != null)
            {
                return GetFeatureLayerPath(featureLayer);
            }

            var rasterLayer = layer as IRasterLayer;
            if (rasterLayer != null)
            {
                return GetRasterLayerPath(rasterLayer);
            }

            return null;
        }

        private static string GetFeatureLayerPath(IFeatureLayer featureLayer)
        {
            try
            {
                IFeatureClass fc = featureLayer.FeatureClass;
                if (fc == null) return null;

                var ds = fc as IDataset;
                if (ds == null) return null;

                string wsPath = ds.Workspace != null ? ds.Workspace.PathName : null;
                string dsName = ds.Name;
                if (string.IsNullOrWhiteSpace(wsPath) || string.IsNullOrWhiteSpace(dsName))
                {
                    return null;
                }

                if (wsPath.EndsWith(".gdb", StringComparison.OrdinalIgnoreCase) ||
                    wsPath.EndsWith(".mdb", StringComparison.OrdinalIgnoreCase))
                {
                    IFeatureDataset fd = fc.FeatureDataset;
                    if (fd != null && !string.IsNullOrWhiteSpace(fd.Name))
                    {
                        return Path.Combine(Path.Combine(wsPath, fd.Name), dsName);
                    }
                    return Path.Combine(wsPath, dsName);
                }

                if (dsName.EndsWith(".shp", StringComparison.OrdinalIgnoreCase))
                {
                    return Path.Combine(wsPath, dsName);
                }

                string shpCandidate = Path.Combine(wsPath, dsName + ".shp");
                if (File.Exists(shpCandidate))
                {
                    return shpCandidate;
                }

                return Path.Combine(wsPath, dsName);
            }
            catch
            {
                return null;
            }
        }

        private static string GetRasterLayerPath(IRasterLayer rasterLayer)
        {
            try
            {
                string filePath = rasterLayer.FilePath;
                if (!string.IsNullOrWhiteSpace(filePath))
                {
                    return filePath.Trim();
                }
            }
            catch
            {
                // fallback qua IDataset
            }

            try
            {
                var ds = rasterLayer as IDataset;
                if (ds != null && ds.Workspace != null && !string.IsNullOrWhiteSpace(ds.Workspace.PathName) && !string.IsNullOrWhiteSpace(ds.Name))
                {
                    return Path.Combine(ds.Workspace.PathName, ds.Name);
                }
            }
            catch
            {
                // bỏ qua
            }

            return null;
        }

        /// <summary>Đọc hệ tọa độ gốc của lớp trên bản đồ.</summary>
        public static ISpatialReference GetLayerSpatialReference(ILayer layer)
        {
            if (layer == null) return null;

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

        /// <summary>Kiểm tra một raster hoặc feature class có tồn tại trong File Geodatabase hay không.</summary>
        public static bool DatasetExistsInFileGdb(string gdbPath, string datasetName, esriDatasetType datasetType = esriDatasetType.esriDTRasterDataset)
        {
            if (string.IsNullOrWhiteSpace(gdbPath) || string.IsNullOrWhiteSpace(datasetName)) return false;
            if (!Directory.Exists(gdbPath)) return false;

            IWorkspaceFactory wsf = null;
            IWorkspace ws = null;
            try
            {
                wsf = new FileGDBWorkspaceFactoryClass();
                ws = wsf.OpenFromFile(gdbPath, 0);
                var ws2 = ws as IWorkspace2;
                if (ws2 != null)
                {
                    return ws2.get_NameExists(datasetType, datasetName);
                }
                return false;
            }
            catch
            {
                return false;
            }
            finally
            {
                ArcComHelper.ReleaseComObject(ws);
                ArcComHelper.ReleaseComObject(wsf);
            }
        }

        /// <summary>
        /// Mở raster kết quả trong File Geodatabase và thêm vào bản đồ (nếu đã có lớp cùng tên trên bản đồ thì thay thế).
        /// </summary>
        public static ILayer AddOrReplaceRasterLayerOnMap(
            IMap map,
            string gdbPath,
            string rasterName,
            string displayName,
            out string errorMessage)
        {
            errorMessage = null;
            if (map == null)
            {
                errorMessage = "Không có tham chiếu bản đồ hiện hành.";
                return null;
            }

            if (string.IsNullOrWhiteSpace(gdbPath) || !Directory.Exists(gdbPath))
            {
                errorMessage = "Không tìm thấy geodatabase kết quả: " + (gdbPath ?? "(trống)");
                return null;
            }

            IWorkspaceFactory wsf = null;
            IWorkspace ws = null;
            IRasterDataset rasterDataset = null;
            try
            {
                wsf = new FileGDBWorkspaceFactoryClass();
                ws = wsf.OpenFromFile(gdbPath, 0);
                var rasterWs = ws as IRasterWorkspaceEx;
                if (rasterWs == null)
                {
                    errorMessage = "Geodatabase kết quả không hỗ trợ đọc raster.";
                    return null;
                }

                rasterDataset = rasterWs.OpenRasterDataset(rasterName);
                if (rasterDataset == null)
                {
                    errorMessage = "Không tìm thấy raster '" + rasterName + "' trong " + gdbPath;
                    return null;
                }

                var rasterLayer = new RasterLayerClass();
                rasterLayer.CreateFromDataset(rasterDataset);
                string finalName = string.IsNullOrWhiteSpace(displayName) ? rasterName : displayName.Trim();
                rasterLayer.Name = finalName;
                rasterLayer.Visible = true;

                RemoveExistingLayerByName(map, finalName);
                map.AddLayer(rasterLayer);

                return rasterLayer;
            }
            catch (Exception ex)
            {
                errorMessage = string.Format("Không thể thêm lớp raster '{0}' lên bản đồ: {1}", rasterName, ex.Message);
                return null;
            }
            finally
            {
                ArcComHelper.ReleaseComObject(rasterDataset);
                ArcComHelper.ReleaseComObject(ws);
                ArcComHelper.ReleaseComObject(wsf);
            }
        }

        /// <summary>Gỡ lớp khỏi bản đồ và giải phóng COM RCW để nhả File GDB lock ngay trong cùng tiến trình.</summary>
        public static void ReleaseAndRemoveMapLayer(IMap map, string targetName)
        {
            bool removed = RemoveExistingLayerByName(map, targetName);
            if (removed)
            {
                GC.Collect();
                GC.WaitForPendingFinalizers();
            }
        }

        private static bool RemoveExistingLayerByName(IMap map, string targetName)
        {
            if (map == null || string.IsNullOrWhiteSpace(targetName)) return false;

            bool removedAny = false;
            try
            {
                for (int i = map.LayerCount - 1; i >= 0; i--)
                {
                    ILayer layer = map.get_Layer(i);
                    if (layer == null) continue;

                    if (layer is ICompositeLayer)
                    {
                        continue;
                    }

                    string name = TocLayerService.GetLayerDisplayName(layer).Trim();
                    if (string.Equals(name, targetName, StringComparison.OrdinalIgnoreCase))
                    {
                        map.DeleteLayer(layer);
                        ArcComHelper.ReleaseComObject(layer);
                        removedAny = true;
                    }
                }
            }
            catch
            {
                // bỏ qua nếu không gỡ được lớp cũ
            }
            return removedAny;
        }
    }
}
