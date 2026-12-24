using System;
using System.Collections.Generic;
using System.Globalization;
using ESRI.ArcGIS.Carto;
using ESRI.ArcGIS.Controls;
using ESRI.ArcGIS.Display;
using ESRI.ArcGIS.esriSystem;
using ESRI.ArcGIS.Geometry;
using FloodProject.Utils;

namespace FloodProject.Services
{
    /// <summary>Chế độ công cụ đo trên bản đồ (NT-22).</summary>
    public enum MeasureMode
    {
        Distance = 0,
        Area = 1
    }

    /// <summary>Đơn vị đo chiều dài (NT-22).</summary>
    public enum MeasureLengthUnit
    {
        Meters = 0,
        Kilometers = 1
    }

    /// <summary>Đơn vị đo diện tích (NT-22).</summary>
    public enum MeasureAreaUnit
    {
        SquareMeters = 0,
        Hectares = 1
    }

    /// <summary>Kết quả đo thô (tính theo mét / mét vuông hoặc đơn vị bản đồ nếu chưa rõ hệ tọa độ).</summary>
    public sealed class MeasureSnapshot
    {
        public MeasureMode Mode { get; set; }
        public int VertexCount { get; set; }
        public bool IsFinished { get; set; }
        public bool IsUnknownUnits { get; set; }
        public double LastSegmentMeters { get; set; }
        public double TotalLengthMeters { get; set; }
        public double AreaSquareMeters { get; set; }
        public string StatusMessage { get; set; }
    }

    /// <summary>
    /// Quản lý thao tác đo khoảng cách / chiều dài tuyến và đo diện tích trên AxMapControl (UC08 / NT-22).
    /// Hỗ trợ tính toán phẳng cho hệ tọa độ chiếu và tính toán trắc địa (Haversine / cầu) cho hệ tọa độ địa lý (độ).
    /// </summary>
    public sealed class MeasureService : IDisposable
    {
        private const double EarthRadiusMeters = 6371008.8;
        private const double DegToRad = Math.PI / 180.0;

        private readonly AxMapControl _mapControl;
        private readonly List<IPoint> _vertices = new List<IPoint>();
        private readonly List<IElement> _graphicElements = new List<IElement>();

        private INewLineFeedback _lineFeedback;
        private INewPolygonFeedback _polygonFeedback;
        private MeasureMode _mode = MeasureMode.Distance;
        private bool _isActive;
        private bool _isSketching;
        private bool _isFinished;
        private bool _disposed;

        private double _lastSegmentMeters;
        private double _totalLengthMeters;
        private double _areaSquareMeters;
        private bool _lastUnitsUnknown;

        public MeasureService(AxMapControl mapControl)
        {
            if (mapControl == null) throw new ArgumentNullException(nameof(mapControl));
            _mapControl = mapControl;

            _mapControl.OnMouseDown += MapControl_OnMouseDown;
            _mapControl.OnMouseMove += MapControl_OnMouseMove;
            _mapControl.OnDoubleClick += MapControl_OnDoubleClick;
            _mapControl.OnAfterScreenDraw += MapControl_OnAfterScreenDraw;
        }

        public event EventHandler ActiveChanged;
        public event EventHandler<MeasureSnapshot> MeasurementUpdated;

        public bool IsActive
        {
            get { return _isActive; }
        }

        public bool IsSketching
        {
            get { return _isSketching; }
        }

        public MeasureMode Mode
        {
            get { return _mode; }
        }

        public void SetActive(bool active)
        {
            if (_disposed || _isActive == active) return;

            _isActive = active;
            if (active)
            {
                if (_mapControl.CurrentTool != null)
                {
                    _mapControl.CurrentTool = null;
                }
                ApplyCursor(true);
            }
            else
            {
                StopFeedback();
                ApplyCursor(false);
            }

            EventHandler handler = ActiveChanged;
            if (handler != null) handler(this, EventArgs.Empty);
        }

        public void ClearMode()
        {
            SetActive(false);
        }

        public void SetMode(MeasureMode mode)
        {
            if (_disposed) return;
            if (_mode == mode) return;

            _mode = mode;
            ClearMeasurement();
        }

        public void CancelCurrentSketch()
        {
            if (_disposed) return;

            if (_isSketching)
            {
                ClearMeasurement();
            }
        }

        public void ClearMeasurement()
        {
            StopFeedback();
            ClearVertices();
            RemoveTrackedGraphics();

            _isSketching = false;
            _isFinished = false;
            _lastSegmentMeters = 0;
            _totalLengthMeters = 0;
            _areaSquareMeters = 0;
            _lastUnitsUnknown = MapStatusService.GetMapUnits(_mapControl) == esriUnits.esriUnknownUnits;

            RefreshGraphics();
            RaiseUpdated("Nhấp các điểm trên bản đồ; nhấp đúp để kết thúc.");
        }

        /// <summary>Gọi khi bản đồ bị thay thế/tạo mới để tránh giữ tham chiếu element cũ.</summary>
        public void ResetForNewMap()
        {
            StopFeedback();
            ClearVertices();
            ReleaseGraphicListOnly();

            _isSketching = false;
            _isFinished = false;
            _lastSegmentMeters = 0;
            _totalLengthMeters = 0;
            _areaSquareMeters = 0;
            _lastUnitsUnknown = MapStatusService.GetMapUnits(_mapControl) == esriUnits.esriUnknownUnits;

            RaiseUpdated("Nhấp các điểm trên bản đồ; nhấp đúp để kết thúc.");
        }

        public MeasureSnapshot GetCurrentSnapshot()
        {
            return new MeasureSnapshot
            {
                Mode = _mode,
                VertexCount = _vertices.Count,
                IsFinished = _isFinished,
                IsUnknownUnits = _lastUnitsUnknown,
                LastSegmentMeters = _lastSegmentMeters,
                TotalLengthMeters = _totalLengthMeters,
                AreaSquareMeters = _areaSquareMeters
            };
        }

        public static string FormatLength(double metersOrRaw, MeasureLengthUnit unit, bool isUnknownUnits)
        {
            var vi = CultureInfo.GetCultureInfo("vi-VN");
            if (!ArcComHelper.IsFinite(metersOrRaw)) return "—";

            if (isUnknownUnits)
            {
                return metersOrRaw.ToString("#,##0.##", vi) + " đv";
            }

            if (unit == MeasureLengthUnit.Kilometers)
            {
                return (metersOrRaw / 1000.0).ToString("#,##0.###", vi) + " km";
            }

            return metersOrRaw.ToString("#,##0.##", vi) + " m";
        }

        public static string FormatArea(double sqMetersOrRaw, MeasureAreaUnit unit, bool isUnknownUnits)
        {
            var vi = CultureInfo.GetCultureInfo("vi-VN");
            if (!ArcComHelper.IsFinite(sqMetersOrRaw)) return "—";

            if (isUnknownUnits)
            {
                return sqMetersOrRaw.ToString("#,##0.##", vi) + " đv²";
            }

            if (unit == MeasureAreaUnit.Hectares)
            {
                return (sqMetersOrRaw / 10000.0).ToString("#,##0.###", vi) + " ha";
            }

            return sqMetersOrRaw.ToString("#,##0.##", vi) + " m²";
        }

        /// <summary>Tính chiều dài (m) của một đoạn giữa hai điểm theo đơn vị bản đồ.</summary>
        public static double ComputeSegmentMeters(IPoint p1, IPoint p2, esriUnits units, out bool isUnknownUnits)
        {
            isUnknownUnits = false;
            if (p1 == null || p2 == null) return 0;

            if (units == esriUnits.esriDecimalDegrees)
            {
                return HaversineDistanceMeters(p1.Y, p1.X, p2.Y, p2.X);
            }

            double dx = p2.X - p1.X;
            double dy = p2.Y - p1.Y;
            double raw = Math.Sqrt(dx * dx + dy * dy);

            double factor;
            if (TryGetFactorToMeters(units, out factor))
            {
                return raw * factor;
            }

            isUnknownUnits = true;
            return raw;
        }

        /// <summary>Tính diện tích (m²) của danh sách đỉnh đa giác theo đơn vị bản đồ.</summary>
        public static double ComputePolygonAreaSqMeters(IList<IPoint> points, esriUnits units, out bool isUnknownUnits)
        {
            isUnknownUnits = false;
            if (points == null || points.Count < 3) return 0;

            if (units == esriUnits.esriDecimalDegrees)
            {
                return SphericalPolygonAreaSqMeters(points);
            }

            // Shoelace formula cho tọa độ phẳng.
            double sum = 0;
            for (int i = 0; i < points.Count; i++)
            {
                IPoint a = points[i];
                IPoint b = points[(i + 1) % points.Count];
                sum += a.X * b.Y - b.X * a.Y;
            }
            double rawArea = Math.Abs(sum) * 0.5;

            double factor;
            if (TryGetFactorToMeters(units, out factor))
            {
                return rawArea * factor * factor;
            }

            isUnknownUnits = true;
            return rawArea;
        }

        /// <summary>Tính tổng chiều dài (m) của một đường Polyline theo đơn vị bản đồ.</summary>
        public static double ComputePolylineLengthMeters(IPolyline polyline, esriUnits units, out bool isUnknownUnits)
        {
            isUnknownUnits = false;
            if (polyline == null || polyline.IsEmpty) return 0;

            if (units == esriUnits.esriDecimalDegrees)
            {
                double total = 0;
                var col = polyline as IGeometryCollection;
                if (col == null) return 0;

                for (int i = 0; i < col.GeometryCount; i++)
                {
                    var path = col.get_Geometry(i) as IPointCollection;
                    if (path == null || path.PointCount < 2) continue;
                    for (int j = 0; j < path.PointCount - 1; j++)
                    {
                        IPoint a = path.get_Point(j);
                        IPoint b = path.get_Point(j + 1);
                        total += HaversineDistanceMeters(a.Y, a.X, b.Y, b.X);
                        ArcComHelper.ReleaseComObject(a);
                        ArcComHelper.ReleaseComObject(b);
                    }
                }
                return total;
            }

            double factor;
            if (TryGetFactorToMeters(units, out factor))
            {
                return polyline.Length * factor;
            }

            isUnknownUnits = true;
            return polyline.Length;
        }

        /// <summary>Tính diện tích (m²) của một Polygon theo đơn vị bản đồ.</summary>
        public static double ComputePolygonAreaSqMeters(IPolygon polygon, esriUnits units, out bool isUnknownUnits)
        {
            isUnknownUnits = false;
            if (polygon == null || polygon.IsEmpty) return 0;

            if (units == esriUnits.esriDecimalDegrees)
            {
                double totalArea = 0;
                var col = polygon as IGeometryCollection;
                if (col == null) return 0;

                for (int i = 0; i < col.GeometryCount; i++)
                {
                    var ring = col.get_Geometry(i) as IRing;
                    var pc = ring as IPointCollection;
                    if (ring == null || pc == null || pc.PointCount < 3) continue;

                    var pts = new List<IPoint>(pc.PointCount);
                    try
                    {
                        for (int j = 0; j < pc.PointCount; j++)
                        {
                            pts.Add(pc.get_Point(j));
                        }
                        double ringArea = SphericalPolygonAreaSqMeters(pts);
                        totalArea += ring.IsExterior ? ringArea : -ringArea;
                    }
                    finally
                    {
                        for (int j = 0; j < pts.Count; j++)
                        {
                            ArcComHelper.ReleaseComObject(pts[j]);
                        }
                    }
                }
                return Math.Abs(totalArea);
            }

            var area = polygon as IArea;
            double rawArea = area != null ? Math.Abs(area.Area) : 0;

            double factor;
            if (TryGetFactorToMeters(units, out factor))
            {
                return rawArea * factor * factor;
            }

            isUnknownUnits = true;
            return rawArea;
        }

        public static bool TryGetFactorToMeters(esriUnits units, out double factorToMeters)
        {
            switch (units)
            {
                case esriUnits.esriMeters:
                    factorToMeters = 1.0;
                    return true;
                case esriUnits.esriKilometers:
                    factorToMeters = 1000.0;
                    return true;
                case esriUnits.esriCentimeters:
                    factorToMeters = 0.01;
                    return true;
                case esriUnits.esriMillimeters:
                    factorToMeters = 0.001;
                    return true;
                case esriUnits.esriDecimeters:
                    factorToMeters = 0.1;
                    return true;
                case esriUnits.esriFeet:
                    factorToMeters = 0.3048;
                    return true;
                case esriUnits.esriYards:
                    factorToMeters = 0.9144;
                    return true;
                case esriUnits.esriMiles:
                    factorToMeters = 1609.344;
                    return true;
                case esriUnits.esriInches:
                    factorToMeters = 0.0254;
                    return true;
                case esriUnits.esriNauticalMiles:
                    factorToMeters = 1852.0;
                    return true;
                default:
                    factorToMeters = 1.0;
                    return false;
            }
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            _isActive = false;

            try
            {
                _mapControl.OnMouseDown -= MapControl_OnMouseDown;
                _mapControl.OnMouseMove -= MapControl_OnMouseMove;
                _mapControl.OnDoubleClick -= MapControl_OnDoubleClick;
                _mapControl.OnAfterScreenDraw -= MapControl_OnAfterScreenDraw;
                StopFeedback();
                ClearVertices();
                RemoveTrackedGraphics();
                ApplyCursor(false);
            }
            catch
            {
                // bỏ qua nếu control đã bị hủy
            }
        }

        private void MapControl_OnMouseDown(object sender, IMapControlEvents2_OnMouseDownEvent e)
        {
            if (_disposed || !_isActive) return;

            if (e.button == 2)
            {
                if (_isSketching)
                {
                    FinishSketch();
                }
                return;
            }

            if (e.button != 1) return;
            if (_mapControl.Map == null || _mapControl.ActiveView == null) return;

            if (!_isSketching)
            {
                ClearMeasurement();
                StartSketch(e.mapX, e.mapY);
            }
            else
            {
                AddVertex(e.mapX, e.mapY, updateFeedback: true);
            }
        }

        private void MapControl_OnMouseMove(object sender, IMapControlEvents2_OnMouseMoveEvent e)
        {
            if (_disposed || !_isActive || !_isSketching) return;

            IPoint pt = CreateMapPoint(e.mapX, e.mapY);
            try
            {
                if (_mode == MeasureMode.Distance && _lineFeedback != null)
                {
                    _lineFeedback.MoveTo(pt);
                }
                else if (_mode == MeasureMode.Area && _polygonFeedback != null)
                {
                    _polygonFeedback.MoveTo(pt);
                }

                UpdateLivePreviewMeasurements(pt);
            }
            catch
            {
                // bỏ qua lỗi vẽ XOR tạm thời
            }
            finally
            {
                ArcComHelper.ReleaseComObject(pt);
            }
        }

        private void MapControl_OnDoubleClick(object sender, IMapControlEvents2_OnDoubleClickEvent e)
        {
            if (_disposed || !_isActive || !_isSketching) return;

            AddVertex(e.mapX, e.mapY, updateFeedback: false);
            FinishSketch();
        }

        private void MapControl_OnAfterScreenDraw(object sender, IMapControlEvents2_OnAfterScreenDrawEvent e)
        {
            if (_disposed || !_isActive || !_isSketching) return;

            try
            {
                if (_lineFeedback != null)
                {
                    _lineFeedback.Refresh(e.hdc);
                }
                if (_polygonFeedback != null)
                {
                    _polygonFeedback.Refresh(e.hdc);
                }
            }
            catch
            {
                // bỏ qua
            }
        }

        private void StartSketch(double mapX, double mapY)
        {
            IActiveView activeView = _mapControl.ActiveView;
            if (activeView == null || activeView.ScreenDisplay == null) return;

            IPoint pt = CreateMapPoint(mapX, mapY);
            _vertices.Add(pt);
            _isSketching = true;
            _isFinished = false;

            // Vẽ đánh dấu đỉnh đầu tiên TRƯỚC khi khởi tạo XOR feedback để tránh PartialRefresh làm lệch XOR.
            RedrawCommittedGraphics(includeFinalPolygon: false);

            try
            {
                if (_mode == MeasureMode.Distance)
                {
                    _lineFeedback = new NewLineFeedbackClass
                    {
                        Display = activeView.ScreenDisplay,
                        Symbol = CreateMeasureFeedbackSymbol()
                    };
                    _lineFeedback.Start(ClonePoint(pt));
                }
                else
                {
                    _polygonFeedback = new NewPolygonFeedbackClass
                    {
                        Display = activeView.ScreenDisplay,
                        Symbol = CreateMeasureFeedbackSymbol()
                    };
                    _polygonFeedback.Start(ClonePoint(pt));
                }
            }
            catch
            {
                StopFeedback();
            }

            RecalculateFromVertices(includeClosingEdge: false);
            RaiseUpdated("Nhấp thêm điểm; nhấp đúp hoặc nhấp phải để kết thúc.");
        }

        private void AddVertex(double mapX, double mapY, bool updateFeedback)
        {
            if (_vertices.Count > 0)
            {
                IPoint last = _vertices[_vertices.Count - 1];
                esriUnits units = MapStatusService.GetMapUnits(_mapControl);
                double eps = units == esriUnits.esriDecimalDegrees ? 1e-7 : 1e-4;
                if (Math.Abs(last.X - mapX) <= eps && Math.Abs(last.Y - mapY) <= eps)
                {
                    return;
                }
            }

            IPoint pt = CreateMapPoint(mapX, mapY);
            _vertices.Add(pt);

            if (updateFeedback)
            {
                try
                {
                    if (_mode == MeasureMode.Distance && _lineFeedback != null)
                    {
                        _lineFeedback.AddPoint(ClonePoint(pt));
                    }
                    else if (_mode == MeasureMode.Area && _polygonFeedback != null)
                    {
                        _polygonFeedback.AddPoint(ClonePoint(pt));
                    }
                }
                catch
                {
                    // bỏ qua
                }
            }

            RecalculateFromVertices(includeClosingEdge: _mode == MeasureMode.Area && _vertices.Count >= 3);
            RaiseUpdated("Nhấp thêm điểm; nhấp đúp hoặc nhấp phải để kết thúc.");
        }

        private void FinishSketch()
        {
            StopFeedback();
            _isSketching = false;

            int minPoints = _mode == MeasureMode.Area ? 3 : 2;
            if (_vertices.Count < minPoints)
            {
                ClearMeasurement();
                RaiseUpdated(_mode == MeasureMode.Area
                    ? "Cần ít nhất 3 điểm để đo diện tích."
                    : "Cần ít nhất 2 điểm để đo khoảng cách.");
                return;
            }

            _isFinished = true;
            RedrawCommittedGraphics(includeFinalPolygon: _mode == MeasureMode.Area);
            RecalculateFromVertices(includeClosingEdge: _mode == MeasureMode.Area);
            RaiseUpdated("Đã hoàn tất phép đo. Nhấp bản đồ để đo mới hoặc nhấn Xóa kết quả.");
        }

        private void UpdateLivePreviewMeasurements(IPoint cursorPoint)
        {
            if (_vertices.Count == 0 || cursorPoint == null) return;

            esriUnits units = MapStatusService.GetMapUnits(_mapControl);
            bool unknown;
            double lastSeg = ComputeSegmentMeters(_vertices[_vertices.Count - 1], cursorPoint, units, out unknown);

            double total = 0;
            for (int i = 0; i < _vertices.Count - 1; i++)
            {
                total += ComputeSegmentMeters(_vertices[i], _vertices[i + 1], units, out unknown);
            }
            total += lastSeg;

            double area = 0;
            if (_mode == MeasureMode.Area && _vertices.Count >= 2)
            {
                var temp = new List<IPoint>(_vertices.Count + 1);
                temp.AddRange(_vertices);
                temp.Add(cursorPoint);
                area = ComputePolygonAreaSqMeters(temp, units, out unknown);
                total += ComputeSegmentMeters(cursorPoint, _vertices[0], units, out unknown);
            }

            _lastUnitsUnknown = unknown;
            _lastSegmentMeters = lastSeg;
            _totalLengthMeters = total;
            _areaSquareMeters = area;

            RaiseUpdated(null);
        }

        private void RecalculateFromVertices(bool includeClosingEdge)
        {
            esriUnits units = MapStatusService.GetMapUnits(_mapControl);
            bool unknown = units == esriUnits.esriUnknownUnits;
            double lastSeg = 0;
            double total = 0;
            double area = 0;

            if (_vertices.Count >= 2)
            {
                for (int i = 0; i < _vertices.Count - 1; i++)
                {
                    double seg = ComputeSegmentMeters(_vertices[i], _vertices[i + 1], units, out unknown);
                    total += seg;
                    lastSeg = seg;
                }

                if (includeClosingEdge && _vertices.Count >= 3)
                {
                    double closingSeg = ComputeSegmentMeters(_vertices[_vertices.Count - 1], _vertices[0], units, out unknown);
                    total += closingSeg;
                    lastSeg = closingSeg;
                    area = ComputePolygonAreaSqMeters(_vertices, units, out unknown);
                }
            }

            _lastUnitsUnknown = unknown;
            _lastSegmentMeters = lastSeg;
            _totalLengthMeters = total;
            _areaSquareMeters = area;
        }

        private void RedrawCommittedGraphics(bool includeFinalPolygon)
        {
            RemoveTrackedGraphics();

            IActiveView activeView = _mapControl.ActiveView;
            var container = activeView as IGraphicsContainer;
            if (container == null || _vertices.Count == 0) return;

            object missing = Type.Missing;
            try
            {
                if (includeFinalPolygon && _vertices.Count >= 3)
                {
                    var polygon = new PolygonClass();
                    if (_mapControl.Map != null && _mapControl.Map.SpatialReference != null)
                    {
                        polygon.SpatialReference = _mapControl.Map.SpatialReference;
                    }
                    var pc = (IPointCollection)polygon;
                    for (int i = 0; i < _vertices.Count; i++)
                    {
                        pc.AddPoint(ClonePoint(_vertices[i]), ref missing, ref missing);
                    }
                    polygon.Close();

                    var fillElem = new PolygonElementClass
                    {
                        Geometry = polygon,
                        Symbol = CreateMeasureFillSymbol()
                    };
                    container.AddElement(fillElem, 0);
                    _graphicElements.Add(fillElem);
                }
                else if (_vertices.Count >= 2)
                {
                    var polyline = new PolylineClass();
                    if (_mapControl.Map != null && _mapControl.Map.SpatialReference != null)
                    {
                        polyline.SpatialReference = _mapControl.Map.SpatialReference;
                    }
                    var pc = (IPointCollection)polyline;
                    for (int i = 0; i < _vertices.Count; i++)
                    {
                        pc.AddPoint(ClonePoint(_vertices[i]), ref missing, ref missing);
                    }

                    var lineElem = new LineElementClass
                    {
                        Geometry = polyline,
                        Symbol = CreateMeasureLineSymbol()
                    };
                    container.AddElement(lineElem, 0);
                    _graphicElements.Add(lineElem);
                }

                // Vẽ đánh dấu tại từng đỉnh.
                IMarkerSymbol marker = CreateVertexMarkerSymbol();
                for (int i = 0; i < _vertices.Count; i++)
                {
                    var markerElem = new MarkerElementClass
                    {
                        Geometry = ClonePoint(_vertices[i]),
                        Symbol = marker
                    };
                    container.AddElement(markerElem, 0);
                    _graphicElements.Add(markerElem);
                }
            }
            catch
            {
                // bỏ qua lỗi vẽ đồ họa tạm thời
            }

            RefreshGraphics();
        }

        private void RemoveTrackedGraphics()
        {
            if (_graphicElements.Count == 0) return;

            var container = _mapControl.ActiveView as IGraphicsContainer;
            for (int i = 0; i < _graphicElements.Count; i++)
            {
                IElement el = _graphicElements[i];
                if (container != null && el != null)
                {
                    try { container.DeleteElement(el); } catch { }
                }
                ArcComHelper.ReleaseComObject(el);
            }
            _graphicElements.Clear();
        }

        private void ReleaseGraphicListOnly()
        {
            for (int i = 0; i < _graphicElements.Count; i++)
            {
                ArcComHelper.ReleaseComObject(_graphicElements[i]);
            }
            _graphicElements.Clear();
        }

        private void RefreshGraphics()
        {
            try
            {
                IActiveView view = _mapControl.ActiveView;
                if (view != null)
                {
                    view.PartialRefresh(esriViewDrawPhase.esriViewGraphics, null, null);
                }
            }
            catch
            {
                // bỏ qua
            }
        }

        private void StopFeedback()
        {
            if (_lineFeedback != null)
            {
                try { _lineFeedback.Stop(); } catch { }
                ArcComHelper.ReleaseComObject(_lineFeedback);
                _lineFeedback = null;
            }
            if (_polygonFeedback != null)
            {
                try { _polygonFeedback.Stop(); } catch { }
                ArcComHelper.ReleaseComObject(_polygonFeedback);
                _polygonFeedback = null;
            }
        }

        private void ClearVertices()
        {
            for (int i = 0; i < _vertices.Count; i++)
            {
                ArcComHelper.ReleaseComObject(_vertices[i]);
            }
            _vertices.Clear();
        }

        private void ApplyCursor(bool active)
        {
            try
            {
                _mapControl.MousePointer = active
                    ? esriControlsMousePointer.esriPointerCrosshair
                    : esriControlsMousePointer.esriPointerDefault;
            }
            catch
            {
                // bỏ qua
            }
        }

        private IPoint CreateMapPoint(double mapX, double mapY)
        {
            IPoint pt = new PointClass();
            pt.PutCoords(mapX, mapY);
            if (_mapControl.Map != null && _mapControl.Map.SpatialReference != null)
            {
                pt.SpatialReference = _mapControl.Map.SpatialReference;
            }
            return pt;
        }

        private static IPoint ClonePoint(IPoint src)
        {
            var pt = new PointClass();
            pt.PutCoords(src.X, src.Y);
            if (src.SpatialReference != null)
            {
                pt.SpatialReference = src.SpatialReference;
            }
            return pt;
        }

        private static ISymbol CreateMeasureFeedbackSymbol()
        {
            // Bắt buộc dùng ROP2 = esriROPNotXOrPen để INewLineFeedback / INewPolygonFeedback
            // tự xóa nét vẽ cũ khi di chuyển chuột, không để lại các tia thừa trên bản đồ.
            var lineSymbol = new SimpleLineSymbolClass
            {
                Style = esriSimpleLineStyle.esriSLSSolid,
                Width = 1.0,
                Color = new RgbColorClass { Red = 255, Green = 109, Blue = 0 }
            };
            var symbol = (ISymbol)lineSymbol;
            symbol.ROP2 = esriRasterOpCode.esriROPNotXOrPen;
            return symbol;
        }

        private static ILineSymbol CreateMeasureLineSymbol()
        {
            return new SimpleLineSymbolClass
            {
                Style = esriSimpleLineStyle.esriSLSSolid,
                Width = 2.2,
                Color = new RgbColorClass { Red = 255, Green = 109, Blue = 0 }
            };
        }

        private static IFillSymbol CreateMeasureFillSymbol()
        {
            return new SimpleFillSymbolClass
            {
                Style = esriSimpleFillStyle.esriSFSForwardDiagonal,
                Color = new RgbColorClass { Red = 255, Green = 145, Blue = 0 },
                Outline = new SimpleLineSymbolClass
                {
                    Style = esriSimpleLineStyle.esriSLSSolid,
                    Width = 2.2,
                    Color = new RgbColorClass { Red = 230, Green = 81, Blue = 0 }
                }
            };
        }

        private static IMarkerSymbol CreateVertexMarkerSymbol()
        {
            return new SimpleMarkerSymbolClass
            {
                Style = esriSimpleMarkerStyle.esriSMSCircle,
                Size = 6,
                Color = new RgbColorClass { Red = 255, Green = 255, Blue = 255 },
                Outline = true,
                OutlineColor = new RgbColorClass { Red = 230, Green = 81, Blue = 0 },
                OutlineSize = 1.5
            };
        }

        private static double HaversineDistanceMeters(double lat1Deg, double lon1Deg, double lat2Deg, double lon2Deg)
        {
            double dLat = (lat2Deg - lat1Deg) * DegToRad;
            double dLon = (lon2Deg - lon1Deg) * DegToRad;
            double lat1 = lat1Deg * DegToRad;
            double lat2 = lat2Deg * DegToRad;

            double sinHalfLat = Math.Sin(dLat * 0.5);
            double sinHalfLon = Math.Sin(dLon * 0.5);
            double h = sinHalfLat * sinHalfLat + Math.Cos(lat1) * Math.Cos(lat2) * sinHalfLon * sinHalfLon;
            if (h > 1.0) h = 1.0;
            if (h < 0.0) h = 0.0;
            double c = 2.0 * Math.Atan2(Math.Sqrt(h), Math.Sqrt(1.0 - h));
            return EarthRadiusMeters * c;
        }

        private static double SphericalPolygonAreaSqMeters(IList<IPoint> points)
        {
            int n = points.Count;
            if (n < 3) return 0;

            double sum = 0;
            for (int i = 0; i < n; i++)
            {
                IPoint p1 = points[i];
                IPoint p2 = points[(i + 1) % n];
                double lon1 = p1.X * DegToRad;
                double lat1 = p1.Y * DegToRad;
                double lon2 = p2.X * DegToRad;
                double lat2 = p2.Y * DegToRad;

                sum += (lon2 - lon1) * (2.0 + Math.Sin(lat1) + Math.Sin(lat2));
            }
            return Math.Abs(sum * EarthRadiusMeters * EarthRadiusMeters * 0.5);
        }

        private void RaiseUpdated(string statusMessage)
        {
            EventHandler<MeasureSnapshot> handler = MeasurementUpdated;
            if (handler == null) return;

            MeasureSnapshot snap = GetCurrentSnapshot();
            snap.StatusMessage = statusMessage;
            handler(this, snap);
        }
    }
}
