using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using ESRI.ArcGIS.Carto;
using ESRI.ArcGIS.Controls;
using ESRI.ArcGIS.Display;
using ESRI.ArcGIS.esriSystem;
using ESRI.ArcGIS.Geometry;

namespace FloodProject.Services
{
    /// <summary>Chế độ công cụ điều hướng đang hoạt động trên bản đồ chính.</summary>
    public enum MapNavigationMode
    {
        None,
        ZoomIn,
        ZoomOut,
        Pan
    }

    /// <summary>Kết quả thực thi một lệnh điều hướng bản đồ.</summary>
    public sealed class MapNavigationResult
    {
        public bool Success { get; set; }
        public bool IsWarning { get; set; }
        public string Message { get; set; }

        public static MapNavigationResult Ok(string message = null)
        {
            return new MapNavigationResult { Success = true, Message = message };
        }

        public static MapNavigationResult Fail(string message, bool isWarning = false)
        {
            return new MapNavigationResult { Success = false, IsWarning = isWarning, Message = message };
        }
    }

    /// <summary>
    /// Quản lý điều hướng bản đồ trên AxMapControl (UC02.1 / NT-03):
    /// Phóng to, thu nhỏ (nhấp và kéo khung chữ nhật), dịch chuyển (Pan),
    /// toàn cảnh (Full Extent), phóng tới lớp đang chọn và lịch sử phạm vi Trước / Sau.
    /// </summary>
    public sealed class MapNavigationService : IDisposable
    {
        public const string SelectLayerPrompt = "Hãy chọn một lớp trên TOC";

        private const double FixedZoomFactor = 0.5;
        private const double DragThresholdPixels = 4.0;
        private const int MaxHistorySize = 50;
        private const double EnvelopeEpsilonRatio = 1e-6;
        private const double DefaultPointExtentSize = 100.0;

        private readonly AxMapControl _mapControl;
        private readonly AxTOCControl _tocControl;
        private readonly List<IEnvelope> _history = new List<IEnvelope>();

        private MapNavigationMode _activeMode = MapNavigationMode.None;
        private int _historyIndex = -1;
        private bool _isNavigatingHistory;
        private bool _isResetting;
        private bool _disposed;

        public MapNavigationService(AxMapControl mapControl, AxTOCControl tocControl)
        {
            if (mapControl == null) throw new ArgumentNullException(nameof(mapControl));
            if (tocControl == null) throw new ArgumentNullException(nameof(tocControl));

            _mapControl = mapControl;
            _tocControl = tocControl;

            _mapControl.OnMouseDown += MapControl_OnMouseDown;
            _mapControl.OnExtentUpdated += MapControl_OnExtentUpdated;
        }

        public event EventHandler ActiveModeChanged;
        public event EventHandler HistoryChanged;

        public MapNavigationMode ActiveMode
        {
            get { return _activeMode; }
        }

        public bool CanGoBack
        {
            get { return _historyIndex > 0; }
        }

        public bool CanGoForward
        {
            get { return _historyIndex >= 0 && _historyIndex < _history.Count - 1; }
        }

        public int HistoryCount
        {
            get { return _history.Count; }
        }

        public void SetMode(MapNavigationMode mode)
        {
            if (_disposed) return;

            _activeMode = mode;

            // Tránh xung đột nếu trước đó có CurrentTool khác của ArcObjects được gắn.
            if (mode != MapNavigationMode.None && _mapControl.CurrentTool != null)
            {
                _mapControl.CurrentTool = null;
            }

            ApplyMousePointer(mode);
            OnActiveModeChanged();
        }

        public void ToggleMode(MapNavigationMode mode)
        {
            if (mode == MapNavigationMode.None)
            {
                ClearMode();
                return;
            }

            SetMode(_activeMode == mode ? MapNavigationMode.None : mode);
        }

        public void ClearMode()
        {
            SetMode(MapNavigationMode.None);
        }

        public MapNavigationResult ZoomInFixed()
        {
            return ZoomAtCenter(FixedZoomFactor, "Đã phóng to bản đồ");
        }

        public MapNavigationResult ZoomOutFixed()
        {
            return ZoomAtCenter(1.0 / FixedZoomFactor, "Đã thu nhỏ bản đồ");
        }

        public MapNavigationResult ZoomToFullExtent()
        {
            if (_disposed) return MapNavigationResult.Fail("Dịch vụ điều hướng đã được đóng.");

            IMap map = _mapControl.Map;
            IActiveView activeView = _mapControl.ActiveView;
            if (map == null || activeView == null || map.LayerCount == 0)
            {
                return MapNavigationResult.Fail("Bản đồ chưa có lớp dữ liệu để hiển thị toàn cảnh.", true);
            }

            try
            {
                IEnvelope fullExtent = CloneEnvelope(_mapControl.FullExtent);
                if (!IsValidExtent(fullExtent))
                {
                    return MapNavigationResult.Fail("Không xác định được phạm vi toàn cảnh hợp lệ của bản đồ.", true);
                }

                ApplyExtent(fullExtent, isHistoryNavigation: false);
                return MapNavigationResult.Ok("Đã hiển thị toàn cảnh bản đồ");
            }
            catch (COMException ex)
            {
                return MapNavigationResult.Fail("Không thể hiển thị toàn cảnh bản đồ.\nChi tiết: " + ex.Message);
            }
        }

        public MapNavigationResult ZoomToSelectedLayer()
        {
            if (_disposed) return MapNavigationResult.Fail("Dịch vụ điều hướng đã được đóng.");

            ILayer selectedLayer = GetSelectedTocLayer();
            if (selectedLayer == null)
            {
                return MapNavigationResult.Fail(SelectLayerPrompt, true);
            }

            return ZoomToLayer(selectedLayer);
        }

        public MapNavigationResult ZoomToLayer(ILayer layer)
        {
            if (_disposed) return MapNavigationResult.Fail("Dịch vụ điều hướng đã được đóng.");

            if (layer == null)
            {
                return MapNavigationResult.Fail(SelectLayerPrompt, true);
            }

            IMap map = _mapControl.Map;
            IActiveView activeView = _mapControl.ActiveView;
            if (map == null || activeView == null)
            {
                return MapNavigationResult.Fail("Bản đồ hiện chưa sẵn sàng.");
            }

            try
            {
                if (!(layer is ICompositeLayer) && !layer.Valid)
                {
                    return MapNavigationResult.Fail(
                        "Lớp \"" + GetLayerDisplayName(layer) + "\" bị mất liên kết nguồn dữ liệu nên không thể phóng tới.",
                        true);
                }

                IEnvelope rawExtent = ResolveLayerExtent(layer);
                if (rawExtent == null || rawExtent.IsEmpty)
                {
                    return MapNavigationResult.Fail(
                        "Lớp \"" + GetLayerDisplayName(layer) + "\" không có phạm vi hiển thị hợp lệ hoặc đang trống dữ liệu.",
                        true);
                }

                IEnvelope targetExtent = ProjectEnvelopeIfNeeded(rawExtent, map.SpatialReference);
                if (targetExtent == null || targetExtent.IsEmpty)
                {
                    return MapNavigationResult.Fail(
                        "Không thể chuyển đổi phạm vi lớp \"" + GetLayerDisplayName(layer) + "\" sang hệ tọa độ bản đồ.",
                        true);
                }

                // Xử lý lớp điểm chỉ có 1 đối tượng (Width == 0 && Height == 0).
                if (targetExtent.Width <= 0 || targetExtent.Height <= 0)
                {
                    targetExtent = ExpandPointExtent(targetExtent, activeView.Extent);
                }

                if (!IsValidExtent(targetExtent))
                {
                    return MapNavigationResult.Fail(
                        "Phạm vi của lớp \"" + GetLayerDisplayName(layer) + "\" không hợp lệ.",
                        true);
                }

                ApplyExtent(targetExtent, isHistoryNavigation: false);
                return MapNavigationResult.Ok("Đã phóng tới lớp: " + GetLayerDisplayName(layer));
            }
            catch (COMException ex)
            {
                return MapNavigationResult.Fail("Không thể phóng tới lớp đang chọn.\nChi tiết: " + ex.Message);
            }
        }

        public bool GoBack()
        {
            if (_disposed || !CanGoBack) return false;

            _historyIndex--;
            IEnvelope target = _history[_historyIndex];
            ApplyExtent(target, isHistoryNavigation: true);
            OnHistoryChanged();
            return true;
        }

        public bool GoForward()
        {
            if (_disposed || !CanGoForward) return false;

            _historyIndex++;
            IEnvelope target = _history[_historyIndex];
            ApplyExtent(target, isHistoryNavigation: true);
            OnHistoryChanged();
            return true;
        }

        public void ResetHistory(bool captureCurrentExtent = true)
        {
            if (_disposed) return;

            _isResetting = true;
            try
            {
                ClearHistoryEntries();

                if (captureCurrentExtent && _mapControl.Map != null && _mapControl.Map.LayerCount > 0)
                {
                    IEnvelope current = CloneEnvelope(_mapControl.Extent);
                    if (IsValidExtent(current))
                    {
                        _history.Add(current);
                        _historyIndex = 0;
                    }
                    else
                    {
                        ReleaseComObject(current);
                    }
                }
            }
            finally
            {
                _isResetting = false;
            }

            OnHistoryChanged();
        }

        /// <summary>Xác định lớp tại tọa độ chuột trên TOC (phục vụ menu chuột phải).</summary>
        public ILayer HitTestLayer(int x, int y)
        {
            if (_disposed) return null;

            esriTOCControlItem itemType = esriTOCControlItem.esriTOCControlItemNone;
            IBasicMap basicMap = null;
            ILayer layer = null;
            object other = null;
            object index = null;

            try
            {
                _tocControl.HitTest(x, y, ref itemType, ref basicMap, ref layer, ref other, ref index);
                return itemType == esriTOCControlItem.esriTOCControlItemLayer ? layer : null;
            }
            catch
            {
                return null;
            }
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;

            try
            {
                _mapControl.OnMouseDown -= MapControl_OnMouseDown;
                _mapControl.OnExtentUpdated -= MapControl_OnExtentUpdated;
                _mapControl.MousePointer = esriControlsMousePointer.esriPointerDefault;
            }
            catch
            {
                // bỏ qua nếu control đã bị hủy
            }

            ClearHistoryEntries();
        }

        private void MapControl_OnMouseDown(object sender, IMapControlEvents2_OnMouseDownEvent e)
        {
            if (_disposed || e.button != 1 || _activeMode == MapNavigationMode.None) return;
            if (_mapControl.Map == null || _mapControl.ActiveView == null) return;

            try
            {
                switch (_activeMode)
                {
                    case MapNavigationMode.Pan:
                        _mapControl.Pan();
                        break;

                    case MapNavigationMode.ZoomIn:
                        HandleZoomInteraction(isZoomIn: true, e.mapX, e.mapY);
                        break;

                    case MapNavigationMode.ZoomOut:
                        HandleZoomInteraction(isZoomIn: false, e.mapX, e.mapY);
                        break;
                }
            }
            catch
            {
                // giữ nguyên phạm vi hiện tại nếu thao tác bị hủy hoặc phát sinh lỗi COM tạm thời
            }
        }

        private void MapControl_OnExtentUpdated(object sender, IMapControlEvents2_OnExtentUpdatedEvent e)
        {
            if (_disposed || _isNavigatingHistory || _isResetting) return;
            if (_mapControl.Map == null || _mapControl.Map.LayerCount == 0) return;

            IEnvelope candidate = e.newEnvelope as IEnvelope;
            if (!IsValidExtent(candidate))
            {
                candidate = _mapControl.Extent;
            }

            RecordExtent(candidate);
        }

        private void HandleZoomInteraction(bool isZoomIn, double clickMapX, double clickMapY)
        {
            IEnvelope currentExtent = CloneEnvelope(_mapControl.Extent);
            if (!IsValidExtent(currentExtent))
            {
                ReleaseComObject(currentExtent);
                return;
            }

            IEnvelope rubberEnv = null;
            IEnvelope targetExtent = null;
            try
            {
                rubberEnv = _mapControl.TrackRectangle();
                if (IsDragGesture(rubberEnv, currentExtent))
                {
                    if (isZoomIn)
                    {
                        targetExtent = CloneEnvelope(rubberEnv);
                    }
                    else
                    {
                        double targetWidth = currentExtent.Width * (currentExtent.Width / rubberEnv.Width);
                        double targetHeight = currentExtent.Height * (currentExtent.Height / rubberEnv.Height);
                        double centerX = (rubberEnv.XMin + rubberEnv.XMax) / 2.0;
                        double centerY = (rubberEnv.YMin + rubberEnv.YMax) / 2.0;

                        targetExtent = new EnvelopeClass();
                        targetExtent.SpatialReference = currentExtent.SpatialReference;
                        targetExtent.PutCoords(
                            centerX - targetWidth / 2.0,
                            centerY - targetHeight / 2.0,
                            centerX + targetWidth / 2.0,
                            centerY + targetHeight / 2.0);
                    }
                }
                else
                {
                    double factor = isZoomIn ? FixedZoomFactor : 1.0 / FixedZoomFactor;
                    targetExtent = CloneEnvelope(currentExtent);
                    targetExtent.Expand(factor, factor, true);

                    IPoint center = new PointClass();
                    center.PutCoords(clickMapX, clickMapY);
                    targetExtent.CenterAt(center);
                    ReleaseComObject(center);
                }

                if (IsValidExtent(targetExtent))
                {
                    ApplyExtent(targetExtent, isHistoryNavigation: false);
                }
            }
            finally
            {
                ReleaseComObject(targetExtent);
                ReleaseComObject(rubberEnv);
                ReleaseComObject(currentExtent);
            }
        }

        private MapNavigationResult ZoomAtCenter(double factor, string successMessage)
        {
            if (_disposed) return MapNavigationResult.Fail("Dịch vụ điều hướng đã được đóng.");

            IEnvelope currentExtent = CloneEnvelope(_mapControl.Extent);
            if (!IsValidExtent(currentExtent))
            {
                ReleaseComObject(currentExtent);
                return MapNavigationResult.Fail("Bản đồ chưa có phạm vi hiển thị hợp lệ.", true);
            }

            try
            {
                currentExtent.Expand(factor, factor, true);
                if (!IsValidExtent(currentExtent))
                {
                    return MapNavigationResult.Fail("Không thể thay đổi tỷ lệ vượt quá giới hạn hợp lệ.", true);
                }

                ApplyExtent(currentExtent, isHistoryNavigation: false);
                return MapNavigationResult.Ok(successMessage);
            }
            catch (COMException ex)
            {
                return MapNavigationResult.Fail("Không thể thay đổi phạm vi hiển thị.\nChi tiết: " + ex.Message);
            }
            finally
            {
                ReleaseComObject(currentExtent);
            }
        }

        private void ApplyExtent(IEnvelope targetExtent, bool isHistoryNavigation)
        {
            if (!IsValidExtent(targetExtent) || _mapControl.ActiveView == null) return;

            IEnvelope cloned = CloneEnvelope(targetExtent);
            if (cloned == null) return;

            bool prevFlag = _isNavigatingHistory;
            if (isHistoryNavigation)
            {
                _isNavigatingHistory = true;
            }

            try
            {
                _mapControl.Extent = cloned;
                _mapControl.ActiveView.Refresh();
            }
            finally
            {
                _isNavigatingHistory = prevFlag;
                ReleaseComObject(cloned);
            }

            if (!isHistoryNavigation)
            {
                RecordExtent(_mapControl.Extent);
            }
        }

        private void RecordExtent(IEnvelope env)
        {
            if (!IsValidExtent(env)) return;

            if (_historyIndex >= 0 && _historyIndex < _history.Count &&
                AreEnvelopesEqual(_history[_historyIndex], env))
            {
                return;
            }

            // Cắt nhánh lịch sử Tiến tới khi người dùng điều hướng sang phạm vi mới.
            if (_historyIndex < _history.Count - 1)
            {
                for (int i = _history.Count - 1; i > _historyIndex; i--)
                {
                    ReleaseComObject(_history[i]);
                    _history.RemoveAt(i);
                }
            }

            IEnvelope copy = CloneEnvelope(env);
            if (!IsValidExtent(copy))
            {
                ReleaseComObject(copy);
                return;
            }

            _history.Add(copy);
            _historyIndex = _history.Count - 1;

            if (_history.Count > MaxHistorySize)
            {
                ReleaseComObject(_history[0]);
                _history.RemoveAt(0);
                _historyIndex--;
            }

            OnHistoryChanged();
        }

        private void ClearHistoryEntries()
        {
            for (int i = 0; i < _history.Count; i++)
            {
                ReleaseComObject(_history[i]);
            }
            _history.Clear();
            _historyIndex = -1;
        }

        private ILayer GetSelectedTocLayer()
        {
            esriTOCControlItem itemType = esriTOCControlItem.esriTOCControlItemNone;
            IBasicMap basicMap = null;
            ILayer layer = null;
            object other = null;
            object index = null;

            try
            {
                _tocControl.GetSelectedItem(ref itemType, ref basicMap, ref layer, ref other, ref index);
                return itemType == esriTOCControlItem.esriTOCControlItemLayer ? layer : null;
            }
            catch
            {
                return null;
            }
        }

        private bool IsDragGesture(IEnvelope rubberEnv, IEnvelope currentExtent)
        {
            if (rubberEnv == null || rubberEnv.IsEmpty) return false;
            if (rubberEnv.Width <= 0 || rubberEnv.Height <= 0) return false;

            IActiveView activeView = _mapControl.ActiveView;
            if (activeView != null && activeView.ScreenDisplay != null &&
                activeView.ScreenDisplay.DisplayTransformation != null)
            {
                tagRECT deviceFrame = activeView.ScreenDisplay.DisplayTransformation.get_DeviceFrame();
                int pixelWidth = Math.Abs(deviceFrame.right - deviceFrame.left);
                int pixelHeight = Math.Abs(deviceFrame.bottom - deviceFrame.top);
                if (pixelWidth > 0 && pixelHeight > 0 && IsValidExtent(currentExtent))
                {
                    double mapWidthPerPixel = currentExtent.Width / pixelWidth;
                    double mapHeightPerPixel = currentExtent.Height / pixelHeight;
                    double dragWidthPx = rubberEnv.Width / mapWidthPerPixel;
                    double dragHeightPx = rubberEnv.Height / mapHeightPerPixel;
                    return dragWidthPx >= DragThresholdPixels && dragHeightPx >= DragThresholdPixels;
                }
            }

            return IsValidExtent(currentExtent) &&
                   rubberEnv.Width >= currentExtent.Width * 0.01 &&
                   rubberEnv.Height >= currentExtent.Height * 0.01;
        }

        private void ApplyMousePointer(MapNavigationMode mode)
        {
            switch (mode)
            {
                case MapNavigationMode.ZoomIn:
                    _mapControl.MousePointer = esriControlsMousePointer.esriPointerZoomIn;
                    break;
                case MapNavigationMode.ZoomOut:
                    _mapControl.MousePointer = esriControlsMousePointer.esriPointerZoomOut;
                    break;
                case MapNavigationMode.Pan:
                    _mapControl.MousePointer = esriControlsMousePointer.esriPointerPan;
                    break;
                default:
                    _mapControl.MousePointer = esriControlsMousePointer.esriPointerDefault;
                    break;
            }
        }

        private static IEnvelope ResolveLayerExtent(ILayer layer)
        {
            if (layer == null) return null;

            IEnvelope direct = null;
            try
            {
                direct = layer.AreaOfInterest;
            }
            catch
            {
                direct = null;
            }

            if (direct != null && !direct.IsEmpty)
            {
                return CloneEnvelope(direct);
            }

            var composite = layer as ICompositeLayer;
            if (composite == null) return null;

            IEnvelope union = null;
            for (int i = 0; i < composite.Count; i++)
            {
                ILayer child = composite.get_Layer(i);
                if (child == null) continue;
                if (!(child is ICompositeLayer) && !child.Valid) continue;

                IEnvelope childEnv = ResolveLayerExtent(child);
                if (childEnv == null || childEnv.IsEmpty)
                {
                    ReleaseComObject(childEnv);
                    continue;
                }

                if (union == null)
                {
                    union = childEnv;
                }
                else
                {
                    union.Union(childEnv);
                    ReleaseComObject(childEnv);
                }
            }

            return union;
        }

        private static IEnvelope ProjectEnvelopeIfNeeded(IEnvelope source, ISpatialReference targetSr)
        {
            IEnvelope copy = CloneEnvelope(source);
            if (copy == null || copy.IsEmpty || targetSr == null) return copy;

            ISpatialReference sourceSr = copy.SpatialReference;
            if (sourceSr == null) return copy;

            bool isSame = false;
            var sourceClone = sourceSr as IClone;
            var targetClone = targetSr as IClone;
            if (sourceClone != null && targetClone != null)
            {
                isSame = sourceClone.IsEqual(targetClone);
            }

            if (!isSame)
            {
                copy.Project(targetSr);
            }

            return copy;
        }

        private static IEnvelope ExpandPointExtent(IEnvelope pointEnv, IEnvelope currentExtent)
        {
            double halfWidth = IsValidExtent(currentExtent) ? currentExtent.Width / 2.0 : DefaultPointExtentSize;
            double halfHeight = IsValidExtent(currentExtent) ? currentExtent.Height / 2.0 : DefaultPointExtentSize;
            double centerX = (pointEnv.XMin + pointEnv.XMax) / 2.0;
            double centerY = (pointEnv.YMin + pointEnv.YMax) / 2.0;

            IEnvelope expanded = new EnvelopeClass();
            expanded.SpatialReference = pointEnv.SpatialReference;
            expanded.PutCoords(
                centerX - halfWidth,
                centerY - halfHeight,
                centerX + halfWidth,
                centerY + halfHeight);
            return expanded;
        }

        private static IEnvelope CloneEnvelope(IEnvelope env)
        {
            if (env == null) return null;
            var cloneable = env as IClone;
            return cloneable != null ? cloneable.Clone() as IEnvelope : null;
        }

        private static bool IsValidExtent(IEnvelope env)
        {
            if (env == null) return false;
            try
            {
                if (env.IsEmpty) return false;
                return IsFinite(env.XMin) && IsFinite(env.YMin) &&
                       IsFinite(env.XMax) && IsFinite(env.YMax) &&
                       env.Width > 0 && env.Height > 0;
            }
            catch
            {
                return false;
            }
        }

        private static bool AreEnvelopesEqual(IEnvelope a, IEnvelope b)
        {
            if (!IsValidExtent(a) || !IsValidExtent(b)) return false;

            double scale = Math.Max(Math.Max(a.Width, a.Height), Math.Max(b.Width, b.Height));
            double tolerance = Math.Max(scale * EnvelopeEpsilonRatio, 1e-9);

            return Math.Abs(a.XMin - b.XMin) <= tolerance &&
                   Math.Abs(a.YMin - b.YMin) <= tolerance &&
                   Math.Abs(a.XMax - b.XMax) <= tolerance &&
                   Math.Abs(a.YMax - b.YMax) <= tolerance;
        }

        private static bool IsFinite(double value)
        {
            return !double.IsNaN(value) && !double.IsInfinity(value);
        }

        private static string GetLayerDisplayName(ILayer layer)
        {
            return string.IsNullOrWhiteSpace(layer.Name) ? "(Lớp không tên)" : layer.Name;
        }

        private void OnActiveModeChanged()
        {
            EventHandler handler = ActiveModeChanged;
            if (handler != null) handler(this, EventArgs.Empty);
        }

        private void OnHistoryChanged()
        {
            EventHandler handler = HistoryChanged;
            if (handler != null) handler(this, EventArgs.Empty);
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
