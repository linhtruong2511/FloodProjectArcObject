using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using ESRI.ArcGIS.Carto;
using ESRI.ArcGIS.DataManagementTools;
using ESRI.ArcGIS.Geodatabase;
using ESRI.ArcGIS.Geometry;
using ESRI.ArcGIS.Geoprocessing;
using ESRI.ArcGIS.Geoprocessor;
using FloodProject.Models;
using FloodProject.Utils;
using Path = System.IO.Path;

namespace FloodProject.Services
{
    /// <summary>
    /// Bao lớp Geoprocessor của ArcGIS Engine 10.8:
    /// áp dụng môi trường phân tích dùng chung (Extent, CellSize, Mask, SnapRaster, OutputCRS),
    /// thực thi công cụ, kiểm tra/tạo GDB kết quả, đếm đối tượng và chuyển thông báo lỗi sang tiếng Việt (UC13).
    /// </summary>
    public static class GeoprocessorHelper
    {
        public static Geoprocessor CreateGeoprocessor(string workspaceGdbPath)
        {
            var gp = new Geoprocessor
            {
                OverwriteOutput = true,
                AddOutputsToMap = false
            };

            if (!string.IsNullOrWhiteSpace(workspaceGdbPath) && Directory.Exists(workspaceGdbPath))
            {
                gp.SetEnvironmentValue("workspace", workspaceGdbPath);
                gp.SetEnvironmentValue("scratchWorkspace", workspaceGdbPath);
            }

            return gp;
        }

        /// <summary>Tạo File Geodatabase nếu chưa tồn tại.</summary>
        public static bool EnsureFileGdbExists(string gdbPath, out string errorMessage)
        {
            errorMessage = null;
            if (string.IsNullOrWhiteSpace(gdbPath))
            {
                errorMessage = "Đường dẫn geodatabase kết quả không hợp lệ.";
                return false;
            }

            string fullPath;
            try
            {
                fullPath = Path.GetFullPath(gdbPath.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar));
            }
            catch (Exception ex)
            {
                errorMessage = "Đường dẫn geodatabase kết quả không hợp lệ: " + ex.Message;
                return false;
            }

            if (Directory.Exists(fullPath))
            {
                return true;
            }

            string parent = Path.GetDirectoryName(fullPath);
            string gdbName = Path.GetFileName(fullPath);
            if (string.IsNullOrEmpty(parent) || string.IsNullOrEmpty(gdbName))
            {
                errorMessage = "Không thể xác định thư mục cha của geodatabase: " + fullPath;
                return false;
            }

            try
            {
                if (!Directory.Exists(parent))
                {
                    Directory.CreateDirectory(parent);
                }
            }
            catch (Exception ex)
            {
                errorMessage = "Không thể tạo thư mục lưu kết quả:\n" + ex.Message;
                return false;
            }

            Geoprocessor gp = CreateGeoprocessor(null);
            var tool = new CreateFileGDB
            {
                out_folder_path = parent,
                out_name = gdbName
            };

            return ExecuteTool(gp, tool, out errorMessage);
        }

        /// <summary>
        /// Áp dụng môi trường phân tích raster dùng chung (UC11.2 / RQ-02) vào Geoprocessor
        /// để mọi lớp đầu ra đồng nhất Extent, CellSize, Mask, SnapRaster và hệ tọa độ.
        /// </summary>
        public static bool ApplyEnvironment(
            Geoprocessor gp,
            AnalysisEnvironment env,
            IMap map,
            string outputGdbPath,
            out ISpatialReference targetSpatialReference,
            out string warningOrError)
        {
            targetSpatialReference = null;
            warningOrError = null;

            if (gp == null)
            {
                warningOrError = "Geoprocessor chưa được khởi tạo.";
                return false;
            }

            if (env == null)
            {
                warningOrError = "Chưa có cấu hình môi trường phân tích (UC11.2).";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(outputGdbPath) && Directory.Exists(outputGdbPath))
            {
                gp.SetEnvironmentValue("workspace", outputGdbPath);
                gp.SetEnvironmentValue("scratchWorkspace", outputGdbPath);
            }

            if (env.CellSizeMeters > 0 && ArcComHelper.IsFinite(env.CellSizeMeters))
            {
                gp.SetEnvironmentValue("cellSize", env.CellSizeMeters.ToString(CultureInfo.InvariantCulture));
            }
            else
            {
                warningOrError = "Kích thước ô lưới phải lớn hơn 0 (m).";
                return false;
            }

            // Extent
            if (!string.IsNullOrWhiteSpace(env.ExtentLayer))
            {
                ILayer extentLayer = AnalysisEnvironmentService.FindLayerByName(map, env.ExtentLayer);
                string extentPath = WorkspaceHelper.GetLayerDatasetPath(extentLayer);
                if (!string.IsNullOrEmpty(extentPath))
                {
                    gp.SetEnvironmentValue("extent", extentPath);
                }
                else
                {
                    IEnvelope envBox = AnalysisEnvironmentService.GetLayerEnvelope(extentLayer);
                    if (envBox != null && !envBox.IsEmpty)
                    {
                        string extText = string.Format(
                            CultureInfo.InvariantCulture,
                            "{0} {1} {2} {3}",
                            envBox.XMin,
                            envBox.YMin,
                            envBox.XMax,
                            envBox.YMax);
                        gp.SetEnvironmentValue("extent", extText);
                    }
                    else
                    {
                        warningOrError = string.Format("Không tìm thấy lớp phạm vi (Extent) '{0}' trên bản đồ.", env.ExtentLayer);
                        return false;
                    }
                }
            }

            // Mask
            if (!string.IsNullOrWhiteSpace(env.MaskLayer) &&
                !string.Equals(env.MaskLayer, AnalysisEnvironmentService.NoMaskLabel, StringComparison.OrdinalIgnoreCase))
            {
                ILayer maskLayer = AnalysisEnvironmentService.FindLayerByName(map, env.MaskLayer);
                string maskPath = WorkspaceHelper.GetLayerDatasetPath(maskLayer);
                if (!string.IsNullOrEmpty(maskPath))
                {
                    gp.SetEnvironmentValue("mask", maskPath);
                }
                else
                {
                    warningOrError = string.Format("Lớp mặt nạ (Mask) '{0}' không có trên bản đồ.", env.MaskLayer);
                }
            }
            else
            {
                gp.SetEnvironmentValue("mask", string.Empty);
            }

            // Snap Raster
            if (!string.IsNullOrWhiteSpace(env.SnapRasterLayer) &&
                !string.Equals(env.SnapRasterLayer, AnalysisEnvironmentService.NoSnapRasterLabel, StringComparison.OrdinalIgnoreCase))
            {
                ILayer snapLayer = AnalysisEnvironmentService.FindLayerByName(map, env.SnapRasterLayer);
                string snapPath = WorkspaceHelper.GetLayerDatasetPath(snapLayer);
                if (!string.IsNullOrEmpty(snapPath))
                {
                    gp.SetEnvironmentValue("snapRaster", snapPath);
                }
                else if (string.IsNullOrEmpty(warningOrError))
                {
                    warningOrError = string.Format("Lớp căn lưới (Snap Raster) '{0}' không có trên bản đồ.", env.SnapRasterLayer);
                }
            }
            else
            {
                gp.SetEnvironmentValue("snapRaster", string.Empty);
            }

            // Output Coordinate System
            targetSpatialReference = CreateSpatialReferenceFromCode(env.CoordinateSystemCode);
            if (targetSpatialReference == null)
            {
                targetSpatialReference = AnalysisEnvironmentService.GetMapOrLayerSpatialReference(map, env.ExtentLayer);
            }

            if (targetSpatialReference != null)
            {
                SetOutputCoordinateSystem(gp, targetSpatialReference);
            }

            return true;
        }

        private static void SetOutputCoordinateSystem(Geoprocessor gp, ISpatialReference sr)
        {
            if (gp == null || sr == null) return;

            // ArcGIS 10.8 Geoprocessor.SetEnvironmentValue("outputCoordinateSystem", ...) yêu cầu chuỗi WKT (ESRI PRJ)
            // hoặc mã WKID/EPSG — truyền trực tiếp đối tượng COM ISpatialReference sẽ gây E_FAIL.
            string wkt = null;
            try
            {
                var gen = sr as IESRISpatialReferenceGEN;
                if (gen != null)
                {
                    int bytes;
                    gen.ExportToESRISpatialReference(out wkt, out bytes);
                }
            }
            catch
            {
                wkt = null;
            }

            if (!string.IsNullOrWhiteSpace(wkt))
            {
                try
                {
                    gp.SetEnvironmentValue("outputCoordinateSystem", wkt);
                    return;
                }
                catch
                {
                    // fallback sang WKID
                }
            }

            int factoryCode = 0;
            try { factoryCode = sr.FactoryCode; } catch { factoryCode = 0; }
            if (factoryCode > 0)
            {
                try
                {
                    gp.SetEnvironmentValue("outputCoordinateSystem", factoryCode.ToString(CultureInfo.InvariantCulture));
                }
                catch
                {
                    // bỏ qua nếu GP không chấp nhận chuỗi WKID
                }
            }
        }

        public static bool ExecuteTool(Geoprocessor gp, IGPProcess tool, out string errorMessage)
        {
            errorMessage = null;
            if (gp == null || tool == null)
            {
                errorMessage = "Thiếu đối tượng Geoprocessor hoặc công cụ cần chạy.";
                return false;
            }

            try
            {
                gp.Execute(tool, null);
                return true;
            }
            catch (Exception ex)
            {
                string rawMessages = CollectMessages(gp);
                errorMessage = TranslateGpError(rawMessages, ex.Message);
                return false;
            }
        }

        public static void TryDeleteDataset(Geoprocessor gp, string datasetOrLayerPath)
        {
            if (gp == null || string.IsNullOrWhiteSpace(datasetOrLayerPath)) return;
            try
            {
                var del = new Delete { in_data = datasetOrLayerPath };
                gp.Execute(del, null);
            }
            catch
            {
                // bỏ qua lỗi dọn dẹp tạm
            }
        }

        /// <summary>
        /// Xóa sạch raster đích cùng mọi bảng phụ/bảng mồ côi (ghost table, fras_ras_*, fras_aux_*, ...)
        /// trong File Geodatabase để tránh lỗi ERROR 999999 "The table already exists" khi ghi đè.
        /// </summary>
        public static void DeleteRasterAndOrphans(Geoprocessor gp, string gdbPath, string datasetName)
        {
            if (gp == null || string.IsNullOrWhiteSpace(gdbPath) || string.IsNullOrWhiteSpace(datasetName)) return;

            string[] prefixes = { "", "fras_ras_", "fras_aux_", "fras_bnd_", "fras_blk_", "VAT_" };
            foreach (string prefix in prefixes)
            {
                string fullPath = Path.Combine(gdbPath, prefix + datasetName);
                TryDeleteDataset(gp, fullPath);
            }
        }

        public static long GetFeatureCountSafe(Geoprocessor gp, string layerOrPath, IFeatureClass directFeatureClass = null)
        {
            if (directFeatureClass != null)
            {
                try
                {
                    return directFeatureClass.FeatureCount(null);
                }
                catch
                {
                    // fallback sang GetCount
                }
            }

            if (gp == null || string.IsNullOrWhiteSpace(layerOrPath)) return -1;

            try
            {
                var getCount = new GetCount { in_rows = layerOrPath };
                IGeoProcessorResult res = (IGeoProcessorResult)gp.Execute(getCount, null);
                if (res != null && res.ReturnValue != null)
                {
                    long count;
                    if (long.TryParse(res.ReturnValue.ToString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out count))
                    {
                        return count;
                    }
                }
            }
            catch
            {
                return -1;
            }

            return -1;
        }

        public static ISpatialReference CreateSpatialReferenceFromCode(string crsCode)
        {
            if (string.IsNullOrWhiteSpace(crsCode)) return null;

            string trimmed = crsCode.Trim();
            int wkid = 0;
            if (trimmed.StartsWith("EPSG:", StringComparison.OrdinalIgnoreCase))
            {
                int.TryParse(trimmed.Substring(5).Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out wkid);
            }
            else
            {
                int.TryParse(trimmed, NumberStyles.Integer, CultureInfo.InvariantCulture, out wkid);
            }

            if (wkid <= 0) return null;

            try
            {
                ISpatialReferenceFactory3 srf = new SpatialReferenceEnvironmentClass();
                try
                {
                    return srf.CreateProjectedCoordinateSystem(wkid);
                }
                catch
                {
                    try
                    {
                        return srf.CreateGeographicCoordinateSystem(wkid);
                    }
                    catch
                    {
                        return null;
                    }
                }
            }
            catch
            {
                return null;
            }
        }

        public static bool AreSpatialReferencesEquivalent(ISpatialReference a, ISpatialReference b)
        {
            if (!LayerDataService.IsKnownSpatialReference(a) || !LayerDataService.IsKnownSpatialReference(b))
            {
                // Không xác định được CRS gốc -> không tự ý kết luận lệch nhưng caller có thể ghi chú nếu cần
                return true;
            }

            int codeA = 0, codeB = 0;
            try { codeA = a.FactoryCode; } catch { codeA = 0; }
            try { codeB = b.FactoryCode; } catch { codeB = 0; }

            if (codeA > 0 && codeB > 0)
            {
                return codeA == codeB;
            }

            bool projA = a is IProjectedCoordinateSystem;
            bool projB = b is IProjectedCoordinateSystem;
            if (projA != projB) return false;

            string nameA = string.Empty, nameB = string.Empty;
            try { nameA = a.Name ?? string.Empty; } catch { }
            try { nameB = b.Name ?? string.Empty; } catch { }
            return string.Equals(nameA.Trim(), nameB.Trim(), StringComparison.OrdinalIgnoreCase);
        }

        public static string CollectMessages(Geoprocessor gp)
        {
            if (gp == null) return string.Empty;
            var sb = new StringBuilder();
            try
            {
                for (int i = 0; i < gp.MessageCount; i++)
                {
                    string msg = gp.GetMessage(i);
                    if (!string.IsNullOrWhiteSpace(msg))
                    {
                        if (sb.Length > 0) sb.Append(" | ");
                        sb.Append(msg.Trim());
                    }
                }
            }
            catch
            {
                // bỏ qua
            }
            return sb.ToString();
        }

        public static string TranslateGpError(string rawMessages, string fallbackExceptionMessage)
        {
            string combined = !string.IsNullOrWhiteSpace(rawMessages) ? rawMessages : (fallbackExceptionMessage ?? "Lỗi không xác định.");

            if (combined.IndexOf("000824", StringComparison.OrdinalIgnoreCase) >= 0 ||
                combined.IndexOf("not licensed", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return "Chưa có giấy phép Spatial Analyst để chạy công cụ phân tích raster (NT-01).";
            }

            if (combined.IndexOf("000358", StringComparison.OrdinalIgnoreCase) >= 0 ||
                combined.IndexOf("Invalid expression", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return "Biểu thức lọc (WhereClause) không hợp lệ: " + TrimGpDetail(combined);
            }

            if (combined.IndexOf("000732", StringComparison.OrdinalIgnoreCase) >= 0 ||
                combined.IndexOf("does not exist", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return "Lớp dữ liệu đầu vào không tồn tại hoặc không đọc được: " + TrimGpDetail(combined);
            }

            if (combined.IndexOf("000728", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return "Trường giá trị không tồn tại trong lớp nguồn: " + TrimGpDetail(combined);
            }

            if (combined.IndexOf("000865", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return "Không tìm thấy dữ liệu đầu vào để chạy công cụ: " + TrimGpDetail(combined);
            }

            if (combined.IndexOf("table already exists", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return "Trong GDB kết quả còn bảng raster cũ/bảng mồ côi trùng tên (đã thử dọn tự động; hãy chạy lại hoặc nén/dọn GDB): " + TrimGpDetail(combined);
            }

            if (combined.IndexOf("000258", StringComparison.OrdinalIgnoreCase) >= 0 ||
                combined.IndexOf("already exists", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return "Lớp đầu ra đã tồn tại và không thể ghi đè: " + TrimGpDetail(combined);
            }

            if (combined.IndexOf("010092", StringComparison.OrdinalIgnoreCase) >= 0 ||
                combined.IndexOf("010005", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return "Lỗi tính toán raster Spatial Analyst (kiểm tra phạm vi/mặt nạ/hệ tọa độ): " + TrimGpDetail(combined);
            }

            if (combined.IndexOf("000464", StringComparison.OrdinalIgnoreCase) >= 0 ||
                combined.IndexOf("schema lock", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return "Không thể ghi đè lớp kết quả vì đang bị khóa (schema lock). Vui lòng thử lại hoặc đóng tiến trình đang dùng GDB kết quả.";
            }

            return TrimGpDetail(combined);
        }

        private static string TrimGpDetail(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return string.Empty;
            string cleaned = text.Replace("\r\n", " ").Replace("\n", " ").Trim();
            if (cleaned.Length > 260)
            {
                return cleaned.Substring(0, 260) + "…";
            }
            return cleaned;
        }
    }
}
