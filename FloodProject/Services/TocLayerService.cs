using System;
using System.Runtime.InteropServices;
using ESRI.ArcGIS.Carto;
using ESRI.ArcGIS.Controls;

namespace FloodProject.Services
{
    /// <summary>
    /// Cung cấp các thao tác quản lý lớp trên TOC (UC03.2 / NT-08):
    /// nhận diện lớp tại con trỏ chuột, bật/tắt hiển thị, đổi tên, gỡ lớp khỏi bản đồ
    /// (bao gồm lớp con trong Group Layer) và đặt khoảng tỷ lệ hiển thị.
    /// Không bao giờ chỉnh sửa hay xóa dữ liệu nguồn trên đĩa.
    /// </summary>
    public static class TocLayerService
    {
        public const string EmptyNameError = "Tên lớp không được để trống.";
        public const string InvalidScaleRangeError =
            "Tỷ lệ tối thiểu phải lớn hơn hoặc bằng tỷ lệ tối đa (theo mẫu số 1:n). Không lưu thay đổi.";

        public static ILayer HitTestLayer(AxTOCControl tocControl, int x, int y)
        {
            if (tocControl == null) return null;

            esriTOCControlItem itemType = esriTOCControlItem.esriTOCControlItemNone;
            IBasicMap basicMap = null;
            ILayer layer = null;
            object other = null;
            object index = null;

            try
            {
                tocControl.HitTest(x, y, ref itemType, ref basicMap, ref layer, ref other, ref index);
                return itemType == esriTOCControlItem.esriTOCControlItemLayer ? layer : null;
            }
            catch
            {
                return null;
            }
        }

        public static ILayer GetSelectedLayer(AxTOCControl tocControl)
        {
            if (tocControl == null) return null;

            esriTOCControlItem itemType = esriTOCControlItem.esriTOCControlItemNone;
            IBasicMap basicMap = null;
            ILayer layer = null;
            object other = null;
            object index = null;

            try
            {
                tocControl.GetSelectedItem(ref itemType, ref basicMap, ref layer, ref other, ref index);
                return itemType == esriTOCControlItem.esriTOCControlItemLayer ? layer : null;
            }
            catch
            {
                return null;
            }
        }

        public static void TrySelectLayer(AxTOCControl tocControl, ILayer layer)
        {
            if (tocControl == null || layer == null) return;

            try
            {
                tocControl.SelectItem(layer, null);
            }
            catch
            {
                // bỏ qua nếu control không hỗ trợ chọn item hiện tại
            }
        }

        public static bool IsFeatureLayer(ILayer layer)
        {
            return layer is IFeatureLayer;
        }

        public static bool IsRasterLayer(ILayer layer)
        {
            return layer is IRasterLayer;
        }

        public static bool IsGroupLayer(ILayer layer)
        {
            return layer is ICompositeLayer;
        }

        public static bool IsLayerValidSafe(ILayer layer)
        {
            if (layer == null) return false;
            try
            {
                return layer.Valid;
            }
            catch
            {
                return false;
            }
        }

        public static string GetLayerDisplayName(ILayer layer)
        {
            if (layer == null) return string.Empty;
            try
            {
                return layer.Name ?? string.Empty;
            }
            catch
            {
                return string.Empty;
            }
        }

        public static bool GetLayerVisibility(ILayer layer)
        {
            if (layer == null) return false;
            try
            {
                return layer.Visible;
            }
            catch
            {
                return false;
            }
        }

        public static bool ToggleVisibility(ILayer layer, out bool newVisible, out string errorMessage)
        {
            newVisible = false;
            errorMessage = null;

            if (layer == null)
            {
                errorMessage = "Không tìm thấy lớp để thay đổi trạng thái hiển thị.";
                return false;
            }

            try
            {
                newVisible = !layer.Visible;
                layer.Visible = newVisible;
                return true;
            }
            catch (COMException ex)
            {
                errorMessage = "Không thể thay đổi trạng thái hiển thị của lớp.\nChi tiết: " + ex.Message;
                return false;
            }
            catch (Exception ex)
            {
                errorMessage = "Không thể thay đổi trạng thái hiển thị của lớp.\nChi tiết: " + ex.Message;
                return false;
            }
        }

        public static bool RenameLayer(ILayer layer, string newName, out bool changed, out string errorMessage)
        {
            changed = false;
            errorMessage = null;

            if (layer == null)
            {
                errorMessage = "Không tìm thấy lớp để đổi tên.";
                return false;
            }

            string trimmed = (newName ?? string.Empty).Trim();
            if (trimmed.Length == 0)
            {
                errorMessage = EmptyNameError;
                return false;
            }

            try
            {
                string currentName = layer.Name ?? string.Empty;
                if (string.Equals(currentName, trimmed, StringComparison.Ordinal))
                {
                    return true;
                }

                // Chỉ đổi tên hiển thị trong tài liệu bản đồ, không tác động tới dữ liệu nguồn.
                layer.Name = trimmed;
                changed = true;
                return true;
            }
            catch (COMException ex)
            {
                errorMessage = "Không thể đổi tên lớp.\nChi tiết: " + ex.Message;
                return false;
            }
            catch (Exception ex)
            {
                errorMessage = "Không thể đổi tên lớp.\nChi tiết: " + ex.Message;
                return false;
            }
        }

        public static bool RemoveLayer(IMap map, ILayer layer, out string errorMessage)
        {
            errorMessage = null;

            if (map == null || layer == null)
            {
                errorMessage = "Không tìm thấy lớp hoặc bản đồ hiện tại.";
                return false;
            }

            try
            {
                // 1. Trường hợp lớp nằm trực tiếp ở cấp gốc của IMap.
                for (int i = 0; i < map.LayerCount; i++)
                {
                    if (ReferenceEquals(map.get_Layer(i), layer))
                    {
                        map.DeleteLayer(layer);
                        return true;
                    }
                }

                // 2. Trường hợp lớp nằm lồng trong một Group Layer.
                for (int i = 0; i < map.LayerCount; i++)
                {
                    if (TryDeleteFromGroupRecursive(map.get_Layer(i), layer))
                    {
                        return true;
                    }
                }

                // Fallback phòng trường hợp COM wrapper khác tham chiếu.
                map.DeleteLayer(layer);
                return true;
            }
            catch (COMException ex)
            {
                errorMessage = "Không thể gỡ lớp khỏi bản đồ.\nChi tiết: " + ex.Message;
                return false;
            }
            catch (Exception ex)
            {
                errorMessage = "Không thể gỡ lớp khỏi bản đồ.\nChi tiết: " + ex.Message;
                return false;
            }
        }

        public static void GetScaleRange(ILayer layer, out double minScale, out double maxScale)
        {
            minScale = 0;
            maxScale = 0;
            if (layer == null) return;

            try
            {
                minScale = layer.MinimumScale;
                maxScale = layer.MaximumScale;
            }
            catch
            {
                minScale = 0;
                maxScale = 0;
            }
        }

        public static bool SetScaleRange(
            ILayer layer,
            bool showAtAllScales,
            double minScale,
            double maxScale,
            out bool changed,
            out string errorMessage)
        {
            changed = false;
            errorMessage = null;

            if (layer == null)
            {
                errorMessage = "Không tìm thấy lớp để thiết lập tỷ lệ hiển thị.";
                return false;
            }

            double targetMin = 0;
            double targetMax = 0;

            if (!showAtAllScales)
            {
                if (minScale <= 0 || maxScale <= 0 || minScale < maxScale)
                {
                    errorMessage = InvalidScaleRangeError;
                    return false;
                }

                targetMin = Math.Round(minScale);
                targetMax = Math.Round(maxScale);
            }

            try
            {
                double currentMin = layer.MinimumScale;
                double currentMax = layer.MaximumScale;

                if (Math.Abs(currentMin - targetMin) < 0.0001 &&
                    Math.Abs(currentMax - targetMax) < 0.0001)
                {
                    return true;
                }

                // Trong ArcObjects: MinimumScale là tỷ lệ xa nhất (mẫu số lớn),
                // MaximumScale là tỷ lệ gần nhất (mẫu số nhỏ). Giá trị 0 là không giới hạn.
                layer.MinimumScale = targetMin;
                layer.MaximumScale = targetMax;
                changed = true;
                return true;
            }
            catch (COMException ex)
            {
                errorMessage = "Không thể lưu tỷ lệ hiển thị của lớp.\nChi tiết: " + ex.Message;
                return false;
            }
            catch (Exception ex)
            {
                errorMessage = "Không thể lưu tỷ lệ hiển thị của lớp.\nChi tiết: " + ex.Message;
                return false;
            }
        }

        private static bool TryDeleteFromGroupRecursive(ILayer container, ILayer target)
        {
            var composite = container as ICompositeLayer;
            if (composite == null) return false;

            var groupLayer = container as IGroupLayer;
            for (int i = 0; i < composite.Count; i++)
            {
                ILayer child = composite.get_Layer(i);
                if (ReferenceEquals(child, target))
                {
                    if (groupLayer != null)
                    {
                        groupLayer.Delete(child);
                        return true;
                    }
                    return false;
                }

                if (TryDeleteFromGroupRecursive(child, target))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
