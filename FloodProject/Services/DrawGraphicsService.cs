using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Runtime.InteropServices;
using ESRI.ArcGIS.Carto;
using ESRI.ArcGIS.Controls;
using ESRI.ArcGIS.Display;
using ESRI.ArcGIS.esriSystem;
using ESRI.ArcGIS.Geometry;
using FloodProject.Utils;

namespace FloodProject.Services
{
    /// <summary>Kiểu hình đồ họa đánh dấu tạm thời (NT-21).</summary>
    public enum GraphicShapeKind
    {
        Point = 0,
        Line = 1,
        Polygon = 2,
        Rectangle = 3,
        Circle = 4
    }

    /// <summary>Một phần tử đồ họa tạm thời đã vẽ trên bản đồ.</summary>
    public sealed class GraphicEntry
    {
        public int Id { get; set; }
        public GraphicShapeKind Kind { get; set; }
        public string Label { get; set; }
        public IElement Element { get; set; }

        public override string ToString()
        {
            return Label ?? string.Empty;
        }
    }

    /// <summary>
    /// Quản lý vẽ, hiển thị, nhấp nháy và xóa đồ họa đánh dấu tạm thời trên IGraphicsContainer (UC08 / NT-21).
    /// Không tác động đến bất kỳ lớp dữ liệu vector gốc nào.
    /// </summary>
    public sealed class DrawGraphicsService : IDisposable
    {
        private readonly AxMapControl _mapControl;
        private readonly List<GraphicEntry> _entries = new List<GraphicEntry>();

        private GraphicShapeKind _shapeKind = GraphicShapeKind.Polygon;
        private Color _drawColor = Color.FromArgb(229, 57, 53);
        private double _lineWidth = 2.0;
        private int _nextId = 1;
        private bool _isActive;
        private bool _disposed;

        public DrawGraphicsService(AxMapControl mapControl)
        {
            if (mapControl == null) throw new ArgumentNullException(nameof(mapControl));
            _mapControl = mapControl;
            _mapControl.OnMouseDown += MapControl_OnMouseDown;
        }

        public event EventHandler ActiveChanged;
        public event EventHandler<GraphicEntry> GraphicAdded;
        public event EventHandler GraphicsChanged;

        public bool IsActive
        {
            get { return _isActive; }
        }

        public GraphicShapeKind ShapeKind
        {
            get { return _shapeKind; }
            set { _shapeKind = value; }
        }

        public Color DrawColor
        {
            get { return _drawColor; }
            set { _drawColor = value; }
        }

        public double LineWidth
        {
            get { return _lineWidth; }
            set { _lineWidth = Math.Max(1.0, Math.Min(20.0, value)); }
        }

        public IReadOnlyList<GraphicEntry> Entries
        {
            get { return _entries; }
        }

        public void SetActive(bool active)
        {
            if (_disposed || _isActive == active) return;

            _isActive = active;
            if (active && _mapControl.CurrentTool != null)
            {
                _mapControl.CurrentTool = null;
            }

            ApplyCursor(active);
            EventHandler handler = ActiveChanged;
            if (handler != null) handler(this, EventArgs.Empty);
        }

        public void ClearMode()
        {
            SetActive(false);
        }

        public bool DeleteEntry(GraphicEntry entry)
        {
            if (_disposed || entry == null) return false;

            int index = _entries.IndexOf(entry);
            if (index < 0) return false;

            var container = _mapControl.ActiveView as IGraphicsContainer;
            if (container != null && entry.Element != null)
            {
                try { container.DeleteElement(entry.Element); } catch { }
            }
            ArcComHelper.ReleaseComObject(entry.Element);
            entry.Element = null;

            _entries.RemoveAt(index);
            RefreshGraphics();
            RaiseGraphicsChanged();
            return true;
        }

        public void ClearAll()
        {
            if (_disposed || _entries.Count == 0) return;

            var container = _mapControl.ActiveView as IGraphicsContainer;
            for (int i = 0; i < _entries.Count; i++)
            {
                IElement el = _entries[i].Element;
                if (container != null && el != null)
                {
                    try { container.DeleteElement(el); } catch { }
                }
                ArcComHelper.ReleaseComObject(el);
                _entries[i].Element = null;
            }
            _entries.Clear();
            _nextId = 1;

            RefreshGraphics();
            RaiseGraphicsChanged();
        }

        /// <summary>Gọi khi tạo mới hoặc mở bản đồ khác để giải phóng danh sách theo dõi cũ.</summary>
        public void ResetForNewMap()
        {
            for (int i = 0; i < _entries.Count; i++)
            {
                ArcComHelper.ReleaseComObject(_entries[i].Element);
                _entries[i].Element = null;
            }
            _entries.Clear();
            _nextId = 1;
            RaiseGraphicsChanged();
        }

        /// <summary>Thêm một hình học bất kỳ (ví dụ kết quả phép toán hình học NT-26) vào danh sách đồ họa tạm thời.</summary>
        public GraphicEntry AddExternalGeometry(IGeometry geometry, string label, Color color, double lineWidth = 2.0)
        {
            if (_disposed || geometry == null || geometry.IsEmpty) return null;

            IActiveView activeView = _mapControl.ActiveView;
            var container = activeView != null ? activeView.GraphicsContainer : null;
            if (container == null) return null;

            Color prevColor = _drawColor;
            double prevWidth = _lineWidth;
            _drawColor = color;
            _lineWidth = Math.Max(1.0, Math.Min(20.0, lineWidth));

            try
            {
                IGeometry clone = ((IClone)geometry).Clone() as IGeometry;
                if (clone == null || clone.IsEmpty) return null;

                IElement element;
                GraphicShapeKind kind;

                switch (clone.GeometryType)
                {
                    case esriGeometryType.esriGeometryPoint:
                    case esriGeometryType.esriGeometryMultipoint:
                        if (clone.GeometryType == esriGeometryType.esriGeometryPoint)
                        {
                            element = new MarkerElementClass { Symbol = CreateMarkerSymbol(), Geometry = clone };
                        }
                        else
                        {
                            element = new GroupElementClass();
                            var pc = clone as IPointCollection;
                            if (pc != null)
                            {
                                var group = (IGroupElement)element;
                                for (int i = 0; i < pc.PointCount; i++)
                                {
                                    group.AddElement(new MarkerElementClass
                                    {
                                        Symbol = CreateMarkerSymbol(),
                                        Geometry = ((IClone)pc.get_Point(i)).Clone() as IGeometry
                                    });
                                }
                            }
                        }
                        kind = GraphicShapeKind.Point;
                        break;

                    case esriGeometryType.esriGeometryPolyline:
                    case esriGeometryType.esriGeometryLine:
                        element = new LineElementClass { Symbol = CreateLineSymbol(), Geometry = clone };
                        kind = GraphicShapeKind.Line;
                        break;

                    default:
                        element = new PolygonElementClass { Symbol = CreateFillSymbol(), Geometry = clone };
                        kind = GraphicShapeKind.Polygon;
                        break;
                }

                container.AddElement(element, 0);
                int id = _nextId++;
                string finalLabel = string.IsNullOrWhiteSpace(label)
                    ? string.Format("{0}. Đồ họa kết quả", id)
                    : string.Format("{0}. {1}", id, label.Trim());

                var entry = new GraphicEntry
                {
                    Id = id,
                    Kind = kind,
                    Label = finalLabel,
                    Element = element
                };
                _entries.Add(entry);
                RefreshGraphics();
                RaiseGraphicsChanged();
                EventHandler<GraphicEntry> added = GraphicAdded;
                if (added != null) added(this, entry);
                return entry;
            }
            catch
            {
                return null;
            }
            finally
            {
                _drawColor = prevColor;
                _lineWidth = prevWidth;
            }
        }

        public void FlashEntry(GraphicEntry entry)
        {
            if (_disposed || entry == null || entry.Element == null) return;

            IGeometry geom = null;
            object symbol = null;
            try
            {
                geom = entry.Element.Geometry;
                if (geom == null || geom.IsEmpty) return;

                symbol = CreateFlashSymbol(geom.GeometryType);
                _mapControl.FlashShape(geom, 2, 120, symbol);
            }
            catch
            {
                // bỏ qua nếu thiết bị đồ họa tạm thời không vẽ được flash
            }
            finally
            {
                ArcComHelper.ReleaseComObject(symbol);
            }
        }

        public void ZoomToEntry(GraphicEntry entry)
        {
            if (_disposed || entry == null || entry.Element == null) return;

            try
            {
                IGeometry geom = entry.Element.Geometry;
                if (geom == null || geom.IsEmpty) return;

                IEnvelope env = geom.Envelope;
                if (env == null || env.IsEmpty) return;

                if (geom.GeometryType == esriGeometryType.esriGeometryPoint || env.Width <= 0 || env.Height <= 0)
                {
                    IEnvelope current = _mapControl.Extent;
                    if (current != null && !current.IsEmpty && geom is IPoint pt)
                    {
                        var cloned = ((IClone)current).Clone() as IEnvelope;
                        cloned.CenterAt(pt);
                        _mapControl.Extent = cloned;
                        _mapControl.ActiveView.Refresh();
                        ArcComHelper.ReleaseComObject(cloned);
                    }
                }
                else
                {
                    var expanded = ((IClone)env).Clone() as IEnvelope;
                    expanded.Expand(1.4, 1.4, true);
                    _mapControl.Extent = expanded;
                    _mapControl.ActiveView.Refresh();
                    ArcComHelper.ReleaseComObject(expanded);
                }

                FlashEntry(entry);
            }
            catch
            {
                // bỏ qua lỗi phóng tới đồ họa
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
                ApplyCursor(false);
            }
            catch
            {
                // bỏ qua
            }

            // Không xóa đồ họa đã vẽ trên bản đồ khi đóng dịch vụ để người dùng vẫn quan sát được;
            // chỉ giải phóng danh sách tham chiếu RCW cục bộ khi đóng form chính.
            for (int i = 0; i < _entries.Count; i++)
            {
                ArcComHelper.ReleaseComObject(_entries[i].Element);
                _entries[i].Element = null;
            }
            _entries.Clear();
        }

        private void MapControl_OnMouseDown(object sender, IMapControlEvents2_OnMouseDownEvent e)
        {
            if (_disposed || !_isActive || e.button != 1) return;

            IActiveView activeView = _mapControl.ActiveView;
            var container = activeView as IGraphicsContainer;
            if (activeView == null || container == null) return;

            try
            {
                GraphicEntry entry = null;
                switch (_shapeKind)
                {
                    case GraphicShapeKind.Point:
                        entry = AddPointGraphic(container, e.mapX, e.mapY);
                        break;
                    case GraphicShapeKind.Line:
                        entry = AddLineGraphic(container);
                        break;
                    case GraphicShapeKind.Polygon:
                        entry = AddPolygonGraphic(container);
                        break;
                    case GraphicShapeKind.Rectangle:
                        entry = AddRectangleGraphic(container);
                        break;
                    case GraphicShapeKind.Circle:
                        entry = AddCircleGraphic(container);
                        break;
                }

                if (entry != null)
                {
                    _entries.Add(entry);
                    RefreshGraphics();

                    EventHandler<GraphicEntry> added = GraphicAdded;
                    if (added != null) added(this, entry);
                    RaiseGraphicsChanged();
                }
            }
            catch (COMException)
            {
                // bỏ qua nếu người dùng hủy kéo chuột hoặc geometry không hợp lệ
            }
            catch (Exception)
            {
                // giữ nguyên các đồ họa hiện có
            }
        }

        private GraphicEntry AddPointGraphic(IGraphicsContainer container, double mapX, double mapY)
        {
            var pt = new PointClass();
            pt.PutCoords(mapX, mapY);
            if (_mapControl.Map != null && _mapControl.Map.SpatialReference != null)
            {
                pt.SpatialReference = _mapControl.Map.SpatialReference;
            }

            var element = new MarkerElementClass
            {
                Geometry = pt,
                Symbol = CreateMarkerSymbol()
            };
            container.AddElement(element, 0);

            int id = _nextId++;
            esriUnits units = MapStatusService.GetMapUnits(_mapControl);
            string fmt = units == esriUnits.esriDecimalDegrees ? "F5" : "F1";
            string label = string.Format(
                CultureInfo.InvariantCulture,
                "{0}. Điểm ({1} ; {2})",
                id,
                mapX.ToString(fmt, CultureInfo.InvariantCulture),
                mapY.ToString(fmt, CultureInfo.InvariantCulture));

            return new GraphicEntry
            {
                Id = id,
                Kind = GraphicShapeKind.Point,
                Label = label,
                Element = element
            };
        }

        private GraphicEntry AddLineGraphic(IGraphicsContainer container)
        {
            IGeometry geom = _mapControl.TrackLine();
            var polyline = geom as IPolyline;
            if (polyline == null || polyline.IsEmpty)
            {
                ArcComHelper.ReleaseComObject(geom);
                return null;
            }

            var element = new LineElementClass
            {
                Geometry = polyline,
                Symbol = CreateLineSymbol()
            };
            container.AddElement(element, 0);

            int id = _nextId++;
            esriUnits units = MapStatusService.GetMapUnits(_mapControl);
            bool unknown;
            double meters = MeasureService.ComputePolylineLengthMeters(polyline, units, out unknown);
            string lenText = !unknown && meters >= 1000
                ? MeasureService.FormatLength(meters, MeasureLengthUnit.Kilometers, false)
                : MeasureService.FormatLength(meters, MeasureLengthUnit.Meters, unknown);

            return new GraphicEntry
            {
                Id = id,
                Kind = GraphicShapeKind.Line,
                Label = string.Format("{0}. Đường – {1}", id, lenText),
                Element = element
            };
        }

        private GraphicEntry AddPolygonGraphic(IGraphicsContainer container)
        {
            IGeometry geom = _mapControl.TrackPolygon();
            var polygon = geom as IPolygon;
            if (polygon == null || polygon.IsEmpty)
            {
                ArcComHelper.ReleaseComObject(geom);
                return null;
            }

            var element = new PolygonElementClass
            {
                Geometry = polygon,
                Symbol = CreateFillSymbol()
            };
            container.AddElement(element, 0);

            int id = _nextId++;
            int vertexCount = 0;
            var pc = polygon as IPointCollection;
            if (pc != null && pc.PointCount > 0)
            {
                // Polygon kín có đỉnh cuối trùng đỉnh đầu.
                vertexCount = Math.Max(3, pc.PointCount - 1);
            }

            return new GraphicEntry
            {
                Id = id,
                Kind = GraphicShapeKind.Polygon,
                Label = string.Format("{0}. Vùng – {1} đỉnh", id, vertexCount),
                Element = element
            };
        }

        private GraphicEntry AddRectangleGraphic(IGraphicsContainer container)
        {
            IEnvelope env = _mapControl.TrackRectangle();
            if (env == null || env.IsEmpty || env.Width <= 0 || env.Height <= 0)
            {
                ArcComHelper.ReleaseComObject(env);
                return null;
            }

            var polygon = new PolygonClass();
            if (_mapControl.Map != null && _mapControl.Map.SpatialReference != null)
            {
                polygon.SpatialReference = _mapControl.Map.SpatialReference;
            }
            ((ISegmentCollection)polygon).SetRectangle(env);
            ArcComHelper.ReleaseComObject(env);

            var element = new PolygonElementClass
            {
                Geometry = polygon,
                Symbol = CreateFillSymbol()
            };
            container.AddElement(element, 0);

            int id = _nextId++;
            esriUnits units = MapStatusService.GetMapUnits(_mapControl);
            bool unknown;
            double area = MeasureService.ComputePolygonAreaSqMeters(polygon, units, out unknown);
            string areaText = !unknown && area >= 10000
                ? MeasureService.FormatArea(area, MeasureAreaUnit.Hectares, false)
                : MeasureService.FormatArea(area, MeasureAreaUnit.SquareMeters, unknown);

            return new GraphicEntry
            {
                Id = id,
                Kind = GraphicShapeKind.Rectangle,
                Label = string.Format("{0}. Hình chữ nhật – {1}", id, areaText),
                Element = element
            };
        }

        private GraphicEntry AddCircleGraphic(IGraphicsContainer container)
        {
            IGeometry geom = _mapControl.TrackCircle();
            var polygon = geom as IPolygon;
            if (polygon == null || polygon.IsEmpty)
            {
                ArcComHelper.ReleaseComObject(geom);
                return null;
            }

            var element = new PolygonElementClass
            {
                Geometry = polygon,
                Symbol = CreateFillSymbol()
            };
            container.AddElement(element, 0);

            int id = _nextId++;
            esriUnits units = MapStatusService.GetMapUnits(_mapControl);
            string radiusText = FormatCircleRadius(polygon, units);

            return new GraphicEntry
            {
                Id = id,
                Kind = GraphicShapeKind.Circle,
                Label = string.Format("{0}. Hình tròn – bán kính {1}", id, radiusText),
                Element = element
            };
        }

        private static string FormatCircleRadius(IPolygon circle, esriUnits units)
        {
            IEnvelope env = circle.Envelope;
            if (env == null || env.IsEmpty) return "—";

            double centerX = (env.XMin + env.XMax) * 0.5;
            double centerY = (env.YMin + env.YMax) * 0.5;
            var center = new PointClass();
            center.PutCoords(centerX, centerY);
            var edge = new PointClass();
            edge.PutCoords(env.XMax, centerY);

            bool unknown;
            double radiusMeters = MeasureService.ComputeSegmentMeters(center, edge, units, out unknown);
            ArcComHelper.ReleaseComObject(center);
            ArcComHelper.ReleaseComObject(edge);

            if (!unknown && radiusMeters >= 1000)
            {
                return MeasureService.FormatLength(radiusMeters, MeasureLengthUnit.Kilometers, false);
            }
            return MeasureService.FormatLength(radiusMeters, MeasureLengthUnit.Meters, unknown);
        }

        private IRgbColor ToRgbColor(Color color)
        {
            return new RgbColorClass
            {
                Red = color.R,
                Green = color.G,
                Blue = color.B
            };
        }

        private IMarkerSymbol CreateMarkerSymbol()
        {
            double size = Math.Max(6.0, Math.Min(28.0, _lineWidth * 2.5 + 4.0));
            return new SimpleMarkerSymbolClass
            {
                Style = esriSimpleMarkerStyle.esriSMSCircle,
                Size = size,
                Color = ToRgbColor(_drawColor),
                Outline = true,
                OutlineColor = new RgbColorClass { Red = 255, Green = 255, Blue = 255 },
                OutlineSize = 1.5
            };
        }

        private ILineSymbol CreateLineSymbol()
        {
            return new SimpleLineSymbolClass
            {
                Style = esriSimpleLineStyle.esriSLSSolid,
                Width = _lineWidth,
                Color = ToRgbColor(_drawColor)
            };
        }

        private IFillSymbol CreateFillSymbol()
        {
            return new SimpleFillSymbolClass
            {
                Style = esriSimpleFillStyle.esriSFSForwardDiagonal,
                Color = ToRgbColor(_drawColor),
                Outline = new SimpleLineSymbolClass
                {
                    Style = esriSimpleLineStyle.esriSLSSolid,
                    Width = _lineWidth,
                    Color = ToRgbColor(_drawColor)
                }
            };
        }

        private static object CreateFlashSymbol(esriGeometryType geometryType)
        {
            IRgbColor flashColor = new RgbColorClass { Red = 0, Green = 210, Blue = 255 };
            switch (geometryType)
            {
                case esriGeometryType.esriGeometryPoint:
                case esriGeometryType.esriGeometryMultipoint:
                    return new SimpleMarkerSymbolClass
                    {
                        Style = esriSimpleMarkerStyle.esriSMSCircle,
                        Size = 12,
                        Color = flashColor,
                        Outline = true,
                        OutlineColor = new RgbColorClass { Red = 0, Green = 90, Blue = 160 },
                        OutlineSize = 2
                    };
                case esriGeometryType.esriGeometryPolyline:
                case esriGeometryType.esriGeometryLine:
                    return new SimpleLineSymbolClass
                    {
                        Style = esriSimpleLineStyle.esriSLSSolid,
                        Width = 5,
                        Color = flashColor
                    };
                default:
                    return new SimpleFillSymbolClass
                    {
                        Style = esriSimpleFillStyle.esriSFSSolid,
                        Color = flashColor,
                        Outline = new SimpleLineSymbolClass
                        {
                            Style = esriSimpleLineStyle.esriSLSSolid,
                            Width = 3,
                            Color = new RgbColorClass { Red = 0, Green = 90, Blue = 160 }
                        }
                    };
            }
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

        private void RaiseGraphicsChanged()
        {
            EventHandler handler = GraphicsChanged;
            if (handler != null) handler(this, EventArgs.Empty);
        }
    }
}
