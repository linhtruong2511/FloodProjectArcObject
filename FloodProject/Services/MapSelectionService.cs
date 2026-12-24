using System;
using System.Runtime.InteropServices;
using ESRI.ArcGIS.Carto;
using ESRI.ArcGIS.Controls;
using ESRI.ArcGIS.Geodatabase;
using ESRI.ArcGIS.Geometry;
using FloodProject.Utils;

namespace FloodProject.Services
{
    /// <summary>Chế độ chọn đối tượng tương tác trên bản đồ (UC05.1 / NT-14).</summary>
    public enum MapSelectionMode
    {
        None,
        Point,
        Rectangle,
        Polygon
    }

    /// <summary>
    /// Quản lý thao tác chọn đối tượng trên AxMapControl (theo điểm, hình chữ nhật, đa giác, bỏ chọn)
    /// và phát sự kiện đồng bộ ngược về các cửa sổ bảng thuộc tính đang mở (UC05.1 / NT-14).
    /// </summary>
    public sealed class MapSelectionService : IDisposable
    {
        private const double PointTolerancePixels = 5.0;

        private readonly AxMapControl _mapControl;
        private MapSelectionMode _activeMode = MapSelectionMode.None;
        private bool _disposed;

        public MapSelectionService(AxMapControl mapControl)
        {
            if (mapControl == null) throw new ArgumentNullException(nameof(mapControl));
            _mapControl = mapControl;

            _mapControl.OnMouseDown += MapControl_OnMouseDown;
            _mapControl.OnSelectionChanged += MapControl_OnSelectionChanged;
        }

        public event EventHandler ActiveModeChanged;
        public event EventHandler SelectionChanged;

        public MapSelectionMode ActiveMode
        {
            get { return _activeMode; }
        }

        public void SetMode(MapSelectionMode mode)
        {
            if (_disposed) return;

            _activeMode = mode;

            if (mode != MapSelectionMode.None && _mapControl.CurrentTool != null)
            {
                _mapControl.CurrentTool = null;
            }

            ApplyMousePointer(mode);
            OnActiveModeChanged();
        }

        public void ToggleMode(MapSelectionMode mode)
        {
            if (mode == MapSelectionMode.None)
            {
                ClearMode();
                return;
            }

            SetMode(_activeMode == mode ? MapSelectionMode.None : mode);
        }

        public void ClearMode()
        {
            if (_activeMode == MapSelectionMode.None) return;
            SetMode(MapSelectionMode.None);
        }

        public void ClearAllSelection()
        {
            if (_disposed) return;

            try
            {
                IMap map = _mapControl.Map;
                if (map == null) return;

                map.ClearSelection();
                AttributeTableService.RefreshGeoSelection(_mapControl.ActiveView);
                OnSelectionChanged();
            }
            catch
            {
                // bỏ qua nếu không thể bỏ chọn trên bản đồ hiện tại
            }
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;

            _mapControl.OnMouseDown -= MapControl_OnMouseDown;
            _mapControl.OnSelectionChanged -= MapControl_OnSelectionChanged;
        }

        private void ApplyMousePointer(MapSelectionMode mode)
        {
            try
            {
                switch (mode)
                {
                    case MapSelectionMode.Point:
                    case MapSelectionMode.Rectangle:
                    case MapSelectionMode.Polygon:
                        _mapControl.MousePointer = esriControlsMousePointer.esriPointerCrosshair;
                        break;
                    default:
                        _mapControl.MousePointer = esriControlsMousePointer.esriPointerDefault;
                        break;
                }
            }
            catch
            {
                // bỏ qua nếu control chưa sẵn sàng đổi con trỏ
            }
        }

        private void MapControl_OnMouseDown(object sender, IMapControlEvents2_OnMouseDownEvent e)
        {
            if (_disposed || e.button != 1 || _activeMode == MapSelectionMode.None) return;

            IMap map = _mapControl.Map;
            IActiveView activeView = _mapControl.ActiveView;
            if (map == null || activeView == null) return;

            bool addToSelection = (e.shift & 1) != 0;
            IGeometry searchGeometry = null;
            ISelectionEnvironment selEnv = null;

            try
            {
                bool justOne = false;
                switch (_activeMode)
                {
                    case MapSelectionMode.Point:
                        searchGeometry = BuildPointSearchEnvelope(e.x, e.y, PointTolerancePixels);
                        justOne = true;
                        break;
                    case MapSelectionMode.Rectangle:
                        searchGeometry = _mapControl.TrackRectangle();
                        break;
                    case MapSelectionMode.Polygon:
                        searchGeometry = _mapControl.TrackPolygon();
                        break;
                }

                if (searchGeometry == null || searchGeometry.IsEmpty) return;

                selEnv = new SelectionEnvironmentClass
                {
                    CombinationMethod = addToSelection
                        ? esriSelectionResultEnum.esriSelectionResultAdd
                        : esriSelectionResultEnum.esriSelectionResultNew,
                    PointSelectionMethod = esriSpatialRelEnum.esriSpatialRelIntersects,
                    LinearSelectionMethod = esriSpatialRelEnum.esriSpatialRelIntersects,
                    AreaSelectionMethod = esriSpatialRelEnum.esriSpatialRelIntersects
                };

                map.SelectByShape(searchGeometry, selEnv, justOne);
                AttributeTableService.RefreshGeoSelection(activeView);
                OnSelectionChanged();
            }
            catch (COMException)
            {
                // bỏ qua lỗi thao tác chọn nếu geometry không hợp lệ (ví dụ đa giác tự cắt quá nhỏ)
            }
            catch (Exception)
            {
                // giữ nguyên trạng thái chọn hiện tại
            }
            finally
            {
                ArcComHelper.ReleaseComObject(selEnv);
                ArcComHelper.ReleaseComObject(searchGeometry);
            }
        }

        private void MapControl_OnSelectionChanged(object sender, EventArgs e)
        {
            if (_disposed) return;
            OnSelectionChanged();
        }

        private IEnvelope BuildPointSearchEnvelope(int screenX, int screenY, double tolerancePixels)
        {
            IActiveView activeView = _mapControl.ActiveView;
            if (activeView == null || activeView.ScreenDisplay == null) return null;

            var dt = activeView.ScreenDisplay.DisplayTransformation;
            if (dt == null) return null;

            int left = (int)Math.Round(screenX - tolerancePixels);
            int right = (int)Math.Round(screenX + tolerancePixels);
            int top = (int)Math.Round(screenY - tolerancePixels);
            int bottom = (int)Math.Round(screenY + tolerancePixels);

            IPoint p1 = dt.ToMapPoint(left, top);
            IPoint p2 = dt.ToMapPoint(right, bottom);

            var env = new EnvelopeClass();
            env.PutCoords(
                Math.Min(p1.X, p2.X),
                Math.Min(p1.Y, p2.Y),
                Math.Max(p1.X, p2.X),
                Math.Max(p1.Y, p2.Y));

            ArcComHelper.ReleaseComObject(p1);
            ArcComHelper.ReleaseComObject(p2);
            return env;
        }

        private void OnActiveModeChanged()
        {
            EventHandler handler = ActiveModeChanged;
            if (handler != null) handler(this, EventArgs.Empty);
        }

        private void OnSelectionChanged()
        {
            EventHandler handler = SelectionChanged;
            if (handler != null) handler(this, EventArgs.Empty);
        }
    }
}
