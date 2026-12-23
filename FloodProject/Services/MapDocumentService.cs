using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using ESRI.ArcGIS.Carto;
using ESRI.ArcGIS.esriSystem;
using ESRI.ArcGIS.Geometry;
using Path = System.IO.Path;

namespace FloodProject.Services
{
    public sealed class MapDocumentOpenResult
    {
        public bool Success { get; set; }
        public string FilePath { get; set; }
        public string ErrorMessage { get; set; }
        public IMap Map { get; set; }
        public IPageLayout PageLayout { get; set; }
        public bool IsReadOnly { get; set; }
        public List<string> BrokenLayers { get; set; } = new List<string>();
    }

    public sealed class MapDocumentSaveResult
    {
        public bool Success { get; set; }
        public string FilePath { get; set; }
        public bool RequiresSaveAs { get; set; }
        public string ErrorMessage { get; set; }
    }

    /// <summary>
    /// Quản lý tạo mới, kiểm tra hợp lệ, mở và lưu tài liệu bản đồ (.mxd) qua IMapDocument (UC01 / NT-02).
    /// </summary>
    public static class MapDocumentService
    {
        public const string MxdExtension = ".mxd";

        public static bool ValidateMxd(string path, out string errorMessage)
        {
            errorMessage = null;
            // Kiểm tra mức hệ thống tệp
            if (string.IsNullOrWhiteSpace(path))
            {
                errorMessage = "Đường dẫn tệp tài liệu bản đồ không hợp lệ.";
                return false;
            }

            if (!File.Exists(path))
            {
                errorMessage = "Không tìm thấy tệp tài liệu bản đồ:\n" + path;
                return false;
            }

            if (!string.Equals(Path.GetExtension(path), MxdExtension, StringComparison.OrdinalIgnoreCase))
            {
                errorMessage = "Tệp không đúng định dạng tài liệu bản đồ ArcMap (*.mxd).";
                return false;
            }

            try
            {
                var info = new FileInfo(path);
                if (info.Length == 0)
                {
                    errorMessage = "Tệp tài liệu bản đồ bị rỗng (0 byte) hoặc hỏng.";
                    return false;
                }
            }
            catch (UnauthorizedAccessException)
            {
                errorMessage = "Không có quyền truy cập tệp tài liệu bản đồ:\n" + path;
                return false;
            }
            catch (IOException ex)
            {
                errorMessage = "Không thể đọc thông tin tệp tài liệu bản đồ:\n" + ex.Message;
                return false;
            }
            // Kiểm tra định dạng bằng ArcObjects
            IMapDocument mapDoc = null;
            try
            {
                mapDoc = new MapDocument();

                if (!mapDoc.get_IsPresent(path))
                {
                    errorMessage = "Không tìm thấy tệp tài liệu bản đồ:\n" + path;
                    return false;
                }

                if (!mapDoc.get_IsMapDocument(path))
                {
                    errorMessage = "Tệp không phải tài liệu bản đồ ArcMap (.mxd) hợp lệ hoặc đã bị hỏng.";
                    return false;
                }

                if (mapDoc.get_IsPasswordProtected(path))
                {
                    errorMessage = "Tệp tài liệu bản đồ có đặt mật khẩu bảo vệ và hiện chưa hỗ trợ mở.";
                    return false;
                }

                return true;
            }
            catch (UnauthorizedAccessException)
            {
                errorMessage = "Không có quyền đọc tệp tài liệu bản đồ:\n" + path;
                return false;
            }
            catch (IOException ex)
            {
                errorMessage = "Tệp đang bị khóa hoặc không thể đọc:\n" + ex.Message;
                return false;
            }
            catch (COMException ex)
            {
                errorMessage = "Không thể kiểm tra tệp tài liệu bản đồ (.mxd) — tệp có thể bị hỏng hoặc không tương thích.\nChi tiết: " + ex.Message;
                return false;
            }
            finally
            {
                CloseAndRelease(mapDoc);
            }
        }

        public static MapDocumentOpenResult Open(string path)
        {
            var result = new MapDocumentOpenResult { FilePath = path };

            string validationError;
            if (!ValidateMxd(path, out validationError))
            {
                result.ErrorMessage = validationError;
                return result;
            }

            IMapDocument mapDoc = null;
            try
            {
                mapDoc = new MapDocument();
                mapDoc.Open(path, string.Empty);

                bool isReadOnly = IsFileReadOnly(path) || mapDoc.get_IsReadOnly(path);

                IPageLayout copiedLayout = null;
                // Nếu PageLayout khác null thì copy MapControl từ PageLayout
                if (mapDoc.PageLayout != null)
                {
                    copiedLayout = CopyComObject(mapDoc.PageLayout);
                }

                IMap copiedMap = null;
                // Nếu FocusMap của pagelayout bên trên đã có thì copy focus map đó
                if (copiedLayout is IActiveView layoutView && layoutView.FocusMap != null)
                {
                    copiedMap = CopyComObject(layoutView.FocusMap);
                }
                else if (mapDoc.MapCount > 0)
                {
                    copiedMap = CopyComObject(mapDoc.get_Map(0));
                }
                else
                {
                    copiedMap = CreateNewMap();
                }

                if (copiedLayout == null)
                {
                    copiedLayout = CreateNewPageLayout();
                    SyncMapToPageLayout(copiedMap, copiedLayout);
                }

                result.Map = copiedMap;
                result.PageLayout = copiedLayout;
                result.IsReadOnly = isReadOnly;
                result.BrokenLayers = CollectBrokenLayers(copiedMap);
                result.Success = true;
                return result;
            }
            catch (UnauthorizedAccessException)
            {
                result.ErrorMessage = "Không có quyền mở tệp tài liệu bản đồ:\n" + path;
                return result;
            }
            catch (IOException ex)
            {
                result.ErrorMessage = "Không thể mở tệp do lỗi đọc ghi hoặc tệp đang được sử dụng:\n" + ex.Message;
                return result;
            }
            catch (COMException ex)
            {
                result.ErrorMessage = "Không thể mở tài liệu bản đồ (.mxd). Tệp có thể bị hỏng hoặc được lưu bằng phiên bản ArcMap không tương thích.\nChi tiết: " + ex.Message;
                return result;
            }
            finally
            {
                CloseAndRelease(mapDoc);
            }
        }

        public static MapDocumentSaveResult Save(
            string filePath,
            IMxdContents contents,
            bool isSaveAs,
            bool defaultRelativePaths = true)
        {
            var result = new MapDocumentSaveResult { FilePath = filePath };

            if (contents == null)
            {
                result.ErrorMessage = "Không có nội dung bản đồ để lưu.";
                return result;
            }

            if (string.IsNullOrWhiteSpace(filePath))
            {
                result.RequiresSaveAs = true;
                result.ErrorMessage = "Tài liệu bản đồ chưa có đường dẫn tệp.";
                return result;
            }

            try
            {
                filePath = Path.GetFullPath(filePath);
                if (!string.Equals(Path.GetExtension(filePath), MxdExtension, StringComparison.OrdinalIgnoreCase))
                {
                    filePath += MxdExtension;
                }
                result.FilePath = filePath;

                string directory = Path.GetDirectoryName(filePath);
                if (string.IsNullOrEmpty(directory) || !Directory.Exists(directory))
                {
                    result.ErrorMessage = "Thư mục lưu không tồn tại:\n" + directory;
                    return result;
                }
            }
            catch (Exception ex)
            {
                result.ErrorMessage = "Đường dẫn tệp lưu không hợp lệ:\n" + ex.Message;
                return result;
            }

            bool exists = File.Exists(filePath);
            if (!isSaveAs && exists && IsFileReadOnly(filePath))
            {
                result.RequiresSaveAs = true;
                result.ErrorMessage = "Tệp tài liệu bản đồ hiện đang ở chế độ chỉ đọc. Vui lòng chọn \"Lưu thành…\" để lưu sang tệp khác.";
                return result;
            }

            IMapDocument mapDoc = null;
            try
            {
                mapDoc = new MapDocument();

                if (!isSaveAs && exists)
                {
                    if (mapDoc.get_IsReadOnly(filePath))
                    {
                        result.RequiresSaveAs = true;
                        result.ErrorMessage = "Tệp tài liệu bản đồ hiện đang ở chế độ chỉ đọc. Vui lòng chọn \"Lưu thành…\" để lưu sang tệp khác.";
                        return result;
                    }

                    mapDoc.Open(filePath, string.Empty);
                    bool preserveRelativePaths = mapDoc.UsesRelativePaths;
                    mapDoc.ReplaceContents(contents);
                    mapDoc.Save(preserveRelativePaths, true);
                }
                else
                {
                    if (exists && IsFileReadOnly(filePath))
                    {
                        result.ErrorMessage = "Tệp đích đang ở chế độ chỉ đọc nên không thể ghi đè:\n" + filePath;
                        return result;
                    }

                    mapDoc.New(filePath);
                    mapDoc.ReplaceContents(contents);
                    mapDoc.Save(defaultRelativePaths, true);
                }

                result.Success = true;
                return result;
            }
            catch (UnauthorizedAccessException)
            {
                result.ErrorMessage = "Không có quyền ghi tệp tại vị trí đã chọn:\n" + filePath;
                return result;
            }
            catch (IOException ex)
            {
                result.ErrorMessage = "Không thể lưu tệp (tệp có thể đang bị khóa hoặc ổ đĩa đã đầy):\n" + ex.Message;
                return result;
            }
            catch (COMException ex)
            {
                result.ErrorMessage = "Không thể lưu tài liệu bản đồ (.mxd). Kiểm tra quyền ghi, dung lượng ổ đĩa hoặc xem tệp có đang mở ở ứng dụng khác không.\nChi tiết: " + ex.Message;
                return result;
            }
            finally
            {
                CloseAndRelease(mapDoc);
            }
        }

        public static IMap CreateNewMap()
        {
            return new Map { Name = "Bản đồ" };
        }

        public static IPageLayout CreateNewPageLayout()
        {
            return new PageLayout();
        }

        public static void SyncMapToPageLayout(IMap sourceMap, IPageLayout targetPageLayout)
        {
            if (sourceMap == null || targetPageLayout == null) return;
            var layoutView = targetPageLayout as IActiveView;
            if (layoutView == null || layoutView.FocusMap == null) return;

            OverwriteMap(sourceMap, layoutView.FocusMap);
        }

        public static void SyncPageLayoutToMap(IPageLayout sourcePageLayout, IMap targetMap)
        {
            if (sourcePageLayout == null || targetMap == null) return;
            var layoutView = sourcePageLayout as IActiveView;
            if (layoutView == null || layoutView.FocusMap == null) return;

            OverwriteMap(layoutView.FocusMap, targetMap);
        }

        public static List<string> CollectBrokenLayers(IMap map)
        {
            var broken = new List<string>();
            if (map == null) return broken;

            for (int i = 0; i < map.LayerCount; i++)
            {
                CollectBrokenLayersRecursive(map.get_Layer(i), null, broken);
            }

            return broken;
        }

        public static string GetSpatialReferenceLabel(IMap map)
        {
            if (map == null) return "CRS: Chưa xác định";

            try
            {
                ISpatialReference sr = map.SpatialReference;
                if (sr == null || string.IsNullOrWhiteSpace(sr.Name) ||
                    string.Equals(sr.Name, "Unknown", StringComparison.OrdinalIgnoreCase))
                {
                    return "CRS: Chưa xác định";
                }
                return "CRS: " + sr.Name;
            }
            catch
            {
                return "CRS: Chưa xác định";
            }
        }

        private static void CollectBrokenLayersRecursive(ILayer layer, string groupPrefix, List<string> broken)
        {
            if (layer == null) return;

            string displayName = string.IsNullOrEmpty(groupPrefix)
                ? layer.Name
                : groupPrefix + " / " + layer.Name;

            var composite = layer as ICompositeLayer;
            if (composite != null)
            {
                for (int i = 0; i < composite.Count; i++)
                {
                    CollectBrokenLayersRecursive(composite.get_Layer(i), displayName, broken);
                }
                return;
            }

            try
            {
                if (!layer.Valid)
                {
                    broken.Add(string.IsNullOrWhiteSpace(displayName) ? "(Lớp không tên)" : displayName);
                }
            }
            catch
            {
                broken.Add(string.IsNullOrWhiteSpace(displayName) ? "(Lớp không tên)" : displayName);
            }
        }

        private static bool IsFileReadOnly(string path)
        {
            try
            {
                return (File.GetAttributes(path) & FileAttributes.ReadOnly) == FileAttributes.ReadOnly;
            }
            catch
            {
                return false;
            }
        }

        private static T CopyComObject<T>(T source) where T : class
        {
            if (source == null) return null;

            IObjectCopy objectCopy = null;
            try
            {
                objectCopy = new ObjectCopyClass();
                return objectCopy.Copy(source) as T;
            }
            finally
            {
                ReleaseComObject(objectCopy);
            }
        }

        private static void OverwriteMap(IMap sourceMap, IMap targetMap)
        {
            IObjectCopy objectCopy = null;
            try
            {
                objectCopy = new ObjectCopyClass();
                object copied = objectCopy.Copy(sourceMap);
                object destination = targetMap;
                objectCopy.Overwrite(copied, ref destination);
            }
            finally
            {
                ReleaseComObject(objectCopy);
            }
        }

        private static void CloseAndRelease(IMapDocument mapDoc)
        {
            if (mapDoc == null) return;
            try
            {
                mapDoc.Close();
            }
            catch
            {
                // bỏ qua lỗi khi đóng tài liệu
            }
            finally
            {
                ReleaseComObject(mapDoc);
            }
        }

        private static void ReleaseComObject(object comObj)
        {
            if (comObj != null && Marshal.IsComObject(comObj))
            {
                try
                {
                    Marshal.ReleaseComObject(comObj);
                }
                catch
                {
                    // bỏ qua lỗi giải phóng COM
                }
            }
        }
    }
}
