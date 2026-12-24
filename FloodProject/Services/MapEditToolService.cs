using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using ESRI.ArcGIS.Carto;
using ESRI.ArcGIS.Controls;
using ESRI.ArcGIS.Display;
using ESRI.ArcGIS.esriSystem;
using ESRI.ArcGIS.Geodatabase;
using ESRI.ArcGIS.Geometry;
using FloodProject.Utils;

namespace FloodProject.Services
{
    /// <summary>Các công cụ tương tác trên bản đồ trong phiên biên tập (UC09.2, UC09.3, UC09.4).</summary>
    public enum MapEditToolMode
    {
        None = 0,
        CreatePoint,
        CreateLine,
        CreatePolygon,
        SelectFeature,
        MoveFeature,
        EditVertex,
        DrawCutLine
    }

    /// <summary>
    /// Quản lý các công cụ số hóa tạo mới (NT-24), chọn/di chuyển/sửa đỉnh/xóa đối tượng (NT-25)
    /// và vẽ đường cắt tạm thời cho phép toán Cut (NT-26) trên AxMapControl.
    /// </summary>
    public sealed class MapEditToolService : IDisposable
    {
        private const double HitTolerancePixels = 7.0;
        private const double MinMovePixels = 3.0;

        private readonly AxMapControl _mapControl;
        private readonly EditSessionService _session;

        private MapEditToolMode _mode = MapEditToolMode.None;
        private MapEditToolMode _modeBeforeCutLine = MapEditToolMode.None;
        private bool _disposed;

        // Trạng thái vẽ tạo mới / đường cắt (dùng XOR feedback)
        private readonly List<IPoint> _sketchVertices = new List<IPoint>();
        private INewLineFeedback _lineFeedback;
        private INewPolygonFeedback _polygonFeedback;
        private bool _isSketching;

        // Trạng thái kéo di chuyển đối tượng
        private bool _isDraggingMove;
        private int _moveStartScreenX;
        private int _moveStartScreenY;
        private double _moveStartMapX;
        private double _moveStartMapY;
        private INewLineFeedback _moveFeedback;

        // Trạng thái sửa đỉnh
        private IFeatureLayer _vertexLayer;
        private int _vertexOid = -1;
        private IGeometry _vertexGeometry; // lưu theo CRS của lớp
        private int _selectedPartIndex = -1;
        private int _selectedPointIndex = -1;
        private bool _isDraggingVertex;
        private INewLineFeedback _vertexDragFeedback;

        // Menu ngữ cảnh khi nhấp phải lúc sửa đỉnh
        private readonly ContextMenuStrip _vertexMenu;
        private readonly ToolStripMenuItem _mnuAddVertex;
        private readonly ToolStripMenuItem _mnuDeleteVertex;
        private readonly ToolStripMenuItem _mnuFinishVertex;
        private int _ctxPartIndex = -1;
        private int _ctxPointIndex = -1;
        private int _ctxSegmentIndex = -1;
        private double _ctxMapX;
        private double _ctxMapY;

        public MapEditToolService(AxMapControl mapControl, EditSessionService session)
        {
            if (mapControl == null) throw new ArgumentNullException(nameof(mapControl));
            if (session == null) throw new ArgumentNullException(nameof(session));

            _mapControl = mapControl;
            _session = session;

            _vertexMenu = new ContextMenuStrip();
            _mnuAddVertex = new ToolStripMenuItem("Thêm đỉnh tại đây");
            _mnuDeleteVertex = new ToolStripMenuItem("Xóa đỉnh này");
            _mnuFinishVertex = new ToolStripMenuItem("Hoàn tất sửa đỉnh");
            _mnuAddVertex.Click += (s, e) => InsertVertexAtContext();
            _mnuDeleteVertex.Click += (s, e) => DeleteVertexAtContext();
            _mnuFinishVertex.Click += (s, e) => ClearVertexTarget();
            _vertexMenu.Items.AddRange(new ToolStripItem[] { _mnuAddVertex, _mnuDeleteVertex, new ToolStripSeparator(), _mnuFinishVertex });

            _mapControl.OnMouseDown += MapControl_OnMouseDown;
            _mapControl.OnMouseMove += MapControl_OnMouseMove;
            _mapControl.OnMouseUp += MapControl_OnMouseUp;
            _mapControl.OnDoubleClick += MapControl_OnDoubleClick;
            _mapControl.OnAfterScreenDraw += MapControl_OnAfterScreenDraw;
        }

        public event EventHandler ModeChanged;
        public event EventHandler SelectionChanged;
        public event EventHandler<string> StatusMessage;
        public event EventHandler<IPolyline> CutLineCompleted;
        public event EventHandler CutLineCancelled;

        public MapEditToolMode ActiveMode
        {
            get { return _mode; }
        }

        public bool IsSketching
        {
            get { return _isSketching || _isDraggingMove || _isDraggingVertex; }
        }

        public bool HasActiveVertexTarget
        {
            get { return _vertexLayer != null && _vertexOid >= 0 && _vertexGeometry != null && !_vertexGeometry.IsEmpty; }
        }

        public void SetMode(MapEditToolMode mode)
        {
            if (_disposed) return;

            CancelTransientInteractions();

            if (mode == MapEditToolMode.DrawCutLine)
            {
                if (_mode != MapEditToolMode.DrawCutLine)
                {
                    _modeBeforeCutLine = _mode;
                }
            }
            else if (mode != MapEditToolMode.None && !_session.IsEditing)
            {
                RaiseStatus("Vui lòng bắt đầu phiên biên tập trước khi sử dụng công cụ này.");
                return;
            }

            _mode = mode;
            if (_mode != MapEditToolMode.None && _mapControl.CurrentTool != null)
            {
                _mapControl.CurrentTool = null;
            }

            if (_mode == MapEditToolMode.EditVertex)
            {
                SyncVertexTarget(redraw: true);
            }
            else
            {
                ClearVertexTarget(redraw: true);
            }

            ApplyCursor(_mode);
            RaiseModeChanged();
        }

        public void ToggleMode(MapEditToolMode mode)
        {
            if (mode == MapEditToolMode.None)
            {
                ClearMode();
                return;
            }

            SetMode(_mode == mode ? MapEditToolMode.None : mode);
        }

        public void ClearMode()
        {
            if (_mode == MapEditToolMode.None && !IsSketching) return;

            bool wasCutLine = _mode == MapEditToolMode.DrawCutLine;
            CancelTransientInteractions();
            ClearVertexTarget(redraw: true);
            _mode = MapEditToolMode.None;
            ApplyCursor(_mode);
            RaiseModeChanged();

            if (wasCutLine)
            {
                EventHandler cancelled = CutLineCancelled;
                if (cancelled != null) cancelled(this, EventArgs.Empty);
            }
        }

        /// <summary>Xử lý phím Esc: ưu tiên hủy đường vẽ / kéo đang dở, sau đó mới tắt công cụ.</summary>
        public bool TryCancel()
        {
            if (_isSketching || _isDraggingMove || _isDraggingVertex)
            {
                bool wasCutLine = _mode == MapEditToolMode.DrawCutLine;
                CancelTransientInteractions();
                if (wasCutLine)
                {
                    RestoreAfterCutLine(cancelled: true);
                }
                else
                {
                    RaiseStatus("Đã hủy thao tác đang vẽ. Nhấp bản đồ để thao tác lại hoặc nhấn Esc để tắt công cụ.");
                }
                return true;
            }

            if (_mode == MapEditToolMode.DrawCutLine)
            {
                RestoreAfterCutLine(cancelled: true);
                return true;
            }

            if (_mode != MapEditToolMode.None)
            {
                ClearMode();
                RaiseStatus("Sẵn sàng");
                return true;
            }

            return false;
        }

        /// <summary>Đồng bộ lại đối tượng đang sửa đỉnh sau Undo/Redo hoặc khi lựa chọn thay đổi.</summary>
        public void SyncVertexTarget(bool redraw = true)
        {
            if (_mode != MapEditToolMode.EditVertex || !_session.IsEditing)
            {
                ClearVertexTarget(redraw);
                return;
            }

            IFeatureLayer layer;
            int oid;
            if (!TryFindSingleSelectedEditableFeature(out layer, out oid))
            {
                // Nếu đối tượng đang sửa vẫn còn tồn tại và vẫn được chọn, giữ nguyên; ngược lại xóa.
                ClearVertexTarget(redraw);
                RaiseStatus("Sửa đỉnh: chọn đúng 1 đối tượng trên lớp biên tập (hoặc nhấp trực tiếp lên đối tượng).");
                return;
            }

            LoadVertexTarget(layer, oid, redraw);
        }

        /// <summary>Xóa đỉnh đang được chọn (nếu nhấn phím Delete khi sửa đỉnh).</summary>
        public bool TryDeleteSelectedVertex(out string errorMessage)
        {
            errorMessage = null;
            if (_mode != MapEditToolMode.EditVertex || !HasActiveVertexTarget)
            {
                return false;
            }

            if (_selectedPartIndex < 0 || _selectedPointIndex < 0)
            {
                return false;
            }

            return DeleteVertex(_selectedPartIndex, _selectedPointIndex, out errorMessage);
        }

        /// <summary>Thu thập số lượng và danh sách lớp đang có đối tượng được chọn trong phiên biên tập.</summary>
        public Dictionary<IFeatureLayer, List<int>> GetSelectedEditableFeatures(out int totalCount)
        {
            totalCount = 0;
            var map = new Dictionary<IFeatureLayer, List<int>>();
            if (!_session.IsEditing) return map;

            // Ưu tiên lớp đích nếu lớp đích đang có đối tượng được chọn.
            if (_session.TargetLayer != null)
            {
                List<int> targetOids = GetSelectedOids(_session.TargetLayer);
                if (targetOids.Count > 0)
                {
                    map[_session.TargetLayer] = targetOids;
                    totalCount = targetOids.Count;
                    return map;
                }
            }

            // Nếu lớp đích không chọn gì, lấy tất cả đối tượng đang chọn trong các lớp biên tập.
            foreach (IFeatureLayer layer in _session.EditableLayers)
            {
                List<int> oids = GetSelectedOids(layer);
                if (oids.Count > 0)
                {
                    map[layer] = oids;
                    totalCount += oids.Count;
                }
            }

            return map;
        }

        /// <summary>Xóa các đối tượng đang chọn trong phiên biên tập (NT-25).</summary>
        public EditOperationResult DeleteSelectedFeatures(Dictionary<IFeatureLayer, List<int>> targets)
        {
            if (!_session.IsEditing)
            {
                return EditOperationResult.Fail("Vui lòng bắt đầu phiên biên tập trước khi xóa đối tượng.");
            }

            if (targets == null || targets.Count == 0)
            {
                return EditOperationResult.Fail("Chưa có đối tượng nào được chọn để xóa.");
            }

            EditOperationResult result = _session.ExecuteInEditOperation(() =>
            {
                int deleted = 0;
                foreach (KeyValuePair<IFeatureLayer, List<int>> kv in targets)
                {
                    IFeatureClass fc = kv.Key != null ? kv.Key.FeatureClass : null;
                    if (fc == null) continue;

                    foreach (int oid in kv.Value)
                    {
                        IFeature feature = null;
                        try
                        {
                            feature = fc.GetFeature(oid);
                            if (feature != null)
                            {
                                feature.Delete();
                                deleted++;
                            }
                        }
                        finally
                        {
                            ArcComHelper.ReleaseComObject(feature);
                        }
                    }

                    var fs = kv.Key as IFeatureSelection;
                    if (fs != null)
                    {
                        fs.Clear();
                    }
                }

                return EditOperationResult.Ok(string.Format("Đã xóa {0} đối tượng.", deleted), deleted);
            });

            if (result.Success)
            {
                ClearVertexTarget(redraw: true);
                RaiseSelectionChanged();
                RaiseStatus(result.Message);
            }
            return result;
        }

        public void ResetForNewMap()
        {
            CancelTransientInteractions();
            ClearVertexTarget(redraw: false);
            _mode = MapEditToolMode.None;
            ApplyCursor(_mode);
            RaiseModeChanged();
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;

            CancelTransientInteractions();
            ClearVertexTarget(redraw: false);

            _mapControl.OnMouseDown -= MapControl_OnMouseDown;
            _mapControl.OnMouseMove -= MapControl_OnMouseMove;
            _mapControl.OnMouseUp -= MapControl_OnMouseUp;
            _mapControl.OnDoubleClick -= MapControl_OnDoubleClick;
            _mapControl.OnAfterScreenDraw -= MapControl_OnAfterScreenDraw;

            _vertexMenu.Dispose();
        }

        #region Mouse & Draw Events

        private void MapControl_OnMouseDown(object sender, IMapControlEvents2_OnMouseDownEvent e)
        {
            if (_disposed || _mode == MapEditToolMode.None) return;

            if (e.button == 2)
            {
                HandleRightClick(e);
                return;
            }

            if (e.button != 1) return;

            switch (_mode)
            {
                case MapEditToolMode.CreatePoint:
                    HandleCreatePointClick(e.mapX, e.mapY);
                    break;

                case MapEditToolMode.CreateLine:
                case MapEditToolMode.CreatePolygon:
                case MapEditToolMode.DrawCutLine:
                    HandleSketchClick(e.mapX, e.mapY);
                    break;

                case MapEditToolMode.SelectFeature:
                    HandleSelectClick(e.x, e.y, (e.shift & 1) != 0);
                    break;

                case MapEditToolMode.MoveFeature:
                    BeginMoveDrag(e.x, e.y, e.mapX, e.mapY);
                    break;

                case MapEditToolMode.EditVertex:
                    HandleEditVertexMouseDown(e.x, e.y, e.mapX, e.mapY);
                    break;
            }
        }

        private void MapControl_OnMouseMove(object sender, IMapControlEvents2_OnMouseMoveEvent e)
        {
            if (_disposed || _mode == MapEditToolMode.None) return;

            if (_isSketching)
            {
                MoveActiveSketchFeedback(e.mapX, e.mapY);
            }
            else if (_isDraggingMove && _moveFeedback != null)
            {
                MoveFeedbackPoint(_moveFeedback, e.mapX, e.mapY);
            }
            else if (_isDraggingVertex && _vertexDragFeedback != null)
            {
                MoveFeedbackPoint(_vertexDragFeedback, e.mapX, e.mapY);
            }
        }

        private void MapControl_OnMouseUp(object sender, IMapControlEvents2_OnMouseUpEvent e)
        {
            if (_disposed || e.button != 1) return;

            if (_isDraggingMove)
            {
                FinishMoveDrag(e.x, e.y, e.mapX, e.mapY);
            }
            else if (_isDraggingVertex)
            {
                FinishVertexDrag(e.mapX, e.mapY);
            }
        }

        private void MapControl_OnDoubleClick(object sender, IMapControlEvents2_OnDoubleClickEvent e)
        {
            if (_disposed || e.button != 1) return;

            if (_isSketching &&
                (_mode == MapEditToolMode.CreateLine ||
                 _mode == MapEditToolMode.CreatePolygon ||
                 _mode == MapEditToolMode.DrawCutLine))
            {
                AddSketchVertex(e.mapX, e.mapY, updateFeedback: false);
                FinishSketch();
            }
            else if (_mode == MapEditToolMode.EditVertex && HasActiveVertexTarget)
            {
                // Nhấp đúp lên cạnh để thêm đỉnh mới.
                int partIdx, segIdx;
                IPoint hitPt;
                if (TryHitTestEdge(e.x, e.y, out partIdx, out segIdx, out hitPt))
                {
                    string err;
                    if (!InsertVertex(partIdx, segIdx, hitPt, out err) && !string.IsNullOrEmpty(err))
                    {
                        RaiseStatus(err);
                    }
                    ArcComHelper.ReleaseComObject(hitPt);
                }
            }
        }

        private void HandleRightClick(IMapControlEvents2_OnMouseDownEvent e)
        {
            if (_isSketching)
            {
                FinishSketch();
                return;
            }

            if (_mode == MapEditToolMode.EditVertex && HasActiveVertexTarget)
            {
                int partIdx, ptIdx, segIdx = -1;
                IPoint edgeHit = null;
                bool hitVertex = TryHitTestVertex(e.x, e.y, out partIdx, out ptIdx);
                bool hitEdge = !hitVertex && TryHitTestEdge(e.x, e.y, out partIdx, out segIdx, out edgeHit);
                if (hitEdge)
                {
                    _ctxPartIndex = partIdx;
                    _ctxSegmentIndex = segIdx;
                    _ctxPointIndex = -1;
                    _ctxMapX = edgeHit.X;
                    _ctxMapY = edgeHit.Y;
                    ArcComHelper.ReleaseComObject(edgeHit);
                }
                else if (hitVertex)
                {
                    _ctxPartIndex = partIdx;
                    _ctxPointIndex = ptIdx;
                    _ctxSegmentIndex = -1;
                    _selectedPartIndex = partIdx;
                    _selectedPointIndex = ptIdx;
                    RefreshMapOverlays();
                }
                else
                {
                    _ctxPartIndex = -1;
                    _ctxPointIndex = -1;
                    _ctxSegmentIndex = -1;
                }

                _mnuAddVertex.Visible = hitEdge;
                _mnuDeleteVertex.Visible = hitVertex;
                _mnuDeleteVertex.Enabled = hitVertex && CanDeleteVertex(_ctxPartIndex);

                System.Drawing.Point screenPos = _mapControl.PointToScreen(new System.Drawing.Point(e.x, e.y));
                _vertexMenu.Show(screenPos);
            }
        }

        private void MapControl_OnAfterScreenDraw(object sender, IMapControlEvents2_OnAfterScreenDrawEvent e)
        {
            if (_disposed) return;

            // Làm mới XOR feedback nếu đang vẽ / kéo.
            try
            {
                if (_lineFeedback != null) _lineFeedback.Refresh(e.hdc);
                if (_polygonFeedback != null) _polygonFeedback.Refresh(e.hdc);
                if (_moveFeedback != null) _moveFeedback.Refresh(e.hdc);
                if (_vertexDragFeedback != null) _vertexDragFeedback.Refresh(e.hdc);
            }
            catch
            {
                // bỏ qua
            }

            // Vẽ các nút đỉnh khi ở chế độ Sửa đỉnh (không ghi vào IGraphicsContainer).
            if (_mode == MapEditToolMode.EditVertex && HasActiveVertexTarget)
            {
                DrawVertexHandles(e.hdc);
            }
        }

        #endregion

        #region NT-24 Create Features

        private void HandleCreatePointClick(double mapX, double mapY)
        {
            IFeatureLayer target = _session.TargetLayer;
            if (target == null || target.FeatureClass == null)
            {
                RaiseStatus("Vui lòng chọn lớp đích kiểu Point để tạo điểm.");
                return;
            }

            esriGeometryType shapeType = EditSessionService.GetGeometryType(target);
            if (shapeType != esriGeometryType.esriGeometryPoint &&
                shapeType != esriGeometryType.esriGeometryMultipoint)
            {
                RaiseStatus("Lớp đích hiện tại không phải lớp điểm (Point). Hãy chọn lớp đích phù hợp.");
                return;
            }

            IPoint mapPt = CreateMapPoint(mapX, mapY);
            IGeometry geomToStore = mapPt;
            IMultipoint mp = null;
            if (shapeType == esriGeometryType.esriGeometryMultipoint)
            {
                mp = new MultipointClass { SpatialReference = mapPt.SpatialReference };
                object missing = Type.Missing;
                ((IPointCollection)mp).AddPoint(mapPt, ref missing, ref missing);
                geomToStore = mp;
            }

            IGeometry prepared = EditSessionService.PrepareGeometryForFeatureClass(
                geomToStore,
                target.FeatureClass,
                _mapControl.Map != null ? _mapControl.Map.SpatialReference : null);

            ArcComHelper.ReleaseComObject(mapPt);
            ArcComHelper.ReleaseComObject(mp);

            if (prepared == null || prepared.IsEmpty)
            {
                RaiseStatus("Không thể tạo hình học điểm hợp lệ.");
                return;
            }

            EditOperationResult res = _session.ExecuteInEditOperation(() =>
            {
                IFeature feature = null;
                try
                {
                    feature = target.FeatureClass.CreateFeature();
                    feature.Shape = prepared;
                    feature.Store();
                    return EditOperationResult.Ok(
                        string.Format("Đã tạo đối tượng điểm mới (OID = {0}) trên lớp \"{1}\".",
                            feature.OID, TocLayerService.GetLayerDisplayName(target)),
                        1,
                        feature.OID);
                }
                finally
                {
                    ArcComHelper.ReleaseComObject(feature);
                }
            });

            ArcComHelper.ReleaseComObject(prepared);

            if (res.Success)
            {
                SelectSingleFeature(target, res.CreatedOid);
                RaiseStatus(res.Message);
            }
            else
            {
                RaiseStatus(res.Message);
            }
        }

        private void HandleSketchClick(double mapX, double mapY)
        {
            if (_mode != MapEditToolMode.DrawCutLine)
            {
                IFeatureLayer target = _session.TargetLayer;
                if (target == null || target.FeatureClass == null)
                {
                    RaiseStatus("Vui lòng chọn lớp đích hợp lệ trước khi số hóa.");
                    return;
                }

                esriGeometryType shapeType = EditSessionService.GetGeometryType(target);
                if (_mode == MapEditToolMode.CreateLine && shapeType != esriGeometryType.esriGeometryPolyline)
                {
                    RaiseStatus("Lớp đích hiện tại không phải lớp đường (Polyline).");
                    return;
                }
                if (_mode == MapEditToolMode.CreatePolygon && shapeType != esriGeometryType.esriGeometryPolygon)
                {
                    RaiseStatus("Lớp đích hiện tại không phải lớp vùng (Polygon).");
                    return;
                }
            }

            if (!_isSketching)
            {
                StartSketch(mapX, mapY);
            }
            else
            {
                AddSketchVertex(mapX, mapY, updateFeedback: true);
            }
        }

        private void StartSketch(double mapX, double mapY)
        {
            IActiveView activeView = _mapControl.ActiveView;
            if (activeView == null || activeView.ScreenDisplay == null) return;

            ClearSketchVertices();
            IPoint pt = CreateMapPoint(mapX, mapY);
            _sketchVertices.Add(pt);
            _isSketching = true;

            try
            {
                if (_mode == MapEditToolMode.CreatePolygon)
                {
                    _polygonFeedback = new NewPolygonFeedbackClass
                    {
                        Display = activeView.ScreenDisplay,
                        Symbol = CreateXorFeedbackSymbol()
                    };
                    _polygonFeedback.Start(ClonePoint(pt));
                }
                else
                {
                    _lineFeedback = new NewLineFeedbackClass
                    {
                        Display = activeView.ScreenDisplay,
                        Symbol = CreateXorFeedbackSymbol()
                    };
                    _lineFeedback.Start(ClonePoint(pt));
                }
            }
            catch
            {
                StopSketchFeedback();
            }

            RaiseStatus(_mode == MapEditToolMode.DrawCutLine
                ? "Đường cắt: nhấp thêm điểm; nhấp đúp hoặc nhấp phải để hoàn tất (Esc để hủy)."
                : "Nhấp thêm điểm; nhấp đúp hoặc nhấp phải để hoàn tất (Esc để hủy).");
        }

        private void AddSketchVertex(double mapX, double mapY, bool updateFeedback)
        {
            if (_sketchVertices.Count > 0)
            {
                IPoint last = _sketchVertices[_sketchVertices.Count - 1];
                esriUnits units = MapStatusService.GetMapUnits(_mapControl);
                double eps = units == esriUnits.esriDecimalDegrees ? 1e-7 : 1e-4;
                if (Math.Abs(last.X - mapX) <= eps && Math.Abs(last.Y - mapY) <= eps)
                {
                    return;
                }
            }

            IPoint pt = CreateMapPoint(mapX, mapY);
            _sketchVertices.Add(pt);

            if (updateFeedback)
            {
                try
                {
                    if (_lineFeedback != null) _lineFeedback.AddPoint(ClonePoint(pt));
                    if (_polygonFeedback != null) _polygonFeedback.AddPoint(ClonePoint(pt));
                }
                catch
                {
                    // bỏ qua
                }
            }
        }

        private void FinishSketch()
        {
            StopSketchFeedback();
            _isSketching = false;

            if (_mode == MapEditToolMode.DrawCutLine)
            {
                if (_sketchVertices.Count < 2)
                {
                    ClearSketchVertices();
                    RaiseStatus("Đường cắt cần ít nhất 2 điểm.");
                    return;
                }

                IPolyline cutLine = BuildPolylineFromSketch();
                ClearSketchVertices();
                RestoreAfterCutLine(cancelled: false);
                if (cutLine != null && !cutLine.IsEmpty)
                {
                    EventHandler<IPolyline> handler = CutLineCompleted;
                    if (handler != null) handler(this, cutLine);
                }
                return;
            }

            int minPoints = _mode == MapEditToolMode.CreatePolygon ? 3 : 2;
            if (_sketchVertices.Count < minPoints)
            {
                ClearSketchVertices();
                RaiseStatus(_mode == MapEditToolMode.CreatePolygon
                    ? "Cần ít nhất 3 điểm để tạo đối tượng vùng."
                    : "Cần ít nhất 2 điểm để tạo đối tượng đường.");
                return;
            }

            IFeatureLayer target = _session.TargetLayer;
            if (target == null || target.FeatureClass == null)
            {
                ClearSketchVertices();
                return;
            }

            IGeometry raw = _mode == MapEditToolMode.CreatePolygon
                ? (IGeometry)BuildPolygonFromSketch()
                : (IGeometry)BuildPolylineFromSketch();
            ClearSketchVertices();

            if (raw == null || raw.IsEmpty)
            {
                RaiseStatus("Hình học vừa vẽ không hợp lệ hoặc tự giao rỗng.");
                return;
            }

            IGeometry prepared = EditSessionService.PrepareGeometryForFeatureClass(
                raw,
                target.FeatureClass,
                _mapControl.Map != null ? _mapControl.Map.SpatialReference : null);
            ArcComHelper.ReleaseComObject(raw);

            if (prepared == null || prepared.IsEmpty)
            {
                RaiseStatus("Không thể chuẩn hóa hình học để lưu vào lớp đích.");
                return;
            }

            string kindLabel = _mode == MapEditToolMode.CreatePolygon ? "vùng" : "đường";
            EditOperationResult res = _session.ExecuteInEditOperation(() =>
            {
                IFeature feature = null;
                try
                {
                    feature = target.FeatureClass.CreateFeature();
                    feature.Shape = prepared;
                    feature.Store();
                    return EditOperationResult.Ok(
                        string.Format("Đã tạo đối tượng {0} mới (OID = {1}) trên lớp \"{2}\".",
                            kindLabel, feature.OID, TocLayerService.GetLayerDisplayName(target)),
                        1,
                        feature.OID);
                }
                finally
                {
                    ArcComHelper.ReleaseComObject(feature);
                }
            });

            ArcComHelper.ReleaseComObject(prepared);

            if (res.Success)
            {
                SelectSingleFeature(target, res.CreatedOid);
                RaiseStatus(res.Message);
            }
            else
            {
                RaiseStatus(res.Message);
            }
        }

        private void RestoreAfterCutLine(bool cancelled)
        {
            MapEditToolMode next = _modeBeforeCutLine;
            if (next != MapEditToolMode.None && !_session.IsEditing)
            {
                next = MapEditToolMode.None;
            }

            _mode = next;
            _modeBeforeCutLine = MapEditToolMode.None;
            ApplyCursor(_mode);
            RaiseModeChanged();

            if (cancelled)
            {
                EventHandler handler = CutLineCancelled;
                if (handler != null) handler(this, EventArgs.Empty);
            }
        }

        #endregion

        #region NT-25 Select / Move / Edit Vertex

        private void HandleSelectClick(int screenX, int screenY, bool addToSelection)
        {
            IMap map = _mapControl.Map;
            if (map == null || !_session.IsEditing) return;

            IGeometry searchGeom = null;
            try
            {
                bool isPointClick = true;
                // Thử kéo hình chữ nhật trước; nếu quá nhỏ thì xem như nhấp điểm.
                IEnvelope tracked = _mapControl.TrackRectangle();
                if (tracked != null && !tracked.IsEmpty && (tracked.Width > 0 || tracked.Height > 0))
                {
                    searchGeom = tracked;
                    isPointClick = false;
                }
                else
                {
                    ArcComHelper.ReleaseComObject(tracked);
                    searchGeom = BuildToleranceEnvelope(screenX, screenY, HitTolerancePixels);
                }

                if (searchGeom == null || searchGeom.IsEmpty) return;

                if (!addToSelection)
                {
                    map.ClearSelection();
                }

                int hitTotal = 0;
                // Ưu tiên lớp đích khi chọn điểm.
                if (_session.TargetLayer != null)
                {
                    hitTotal += SelectInLayer(_session.TargetLayer, searchGeom, isPointClick, addToSelection);
                }

                if (hitTotal == 0 || !isPointClick)
                {
                    foreach (IFeatureLayer layer in _session.EditableLayers)
                    {
                        if (ReferenceEquals(layer, _session.TargetLayer)) continue;
                        hitTotal += SelectInLayer(layer, searchGeom, isPointClick, addToSelection);
                        if (isPointClick && hitTotal > 0) break;
                    }
                }

                RefreshGeographyAndSelection();
                RaiseSelectionChanged();
                RaiseStatus(hitTotal > 0
                    ? string.Format("Đã chọn {0} đối tượng trong phiên biên tập.", hitTotal)
                    : "Không tìm thấy đối tượng biên tập tại vị trí này.");
            }
            catch (Exception ex)
            {
                RaiseStatus("Không thể chọn đối tượng: " + ex.Message);
            }
            finally
            {
                ArcComHelper.ReleaseComObject(searchGeom);
            }
        }

        private int SelectInLayer(IFeatureLayer layer, IGeometry mapSearchGeom, bool justOne, bool addToSelection)
        {
            if (layer == null || layer.FeatureClass == null || !TocLayerService.IsLayerValidSafe(layer))
            {
                return 0;
            }

            IGeometry layerGeom = null;
            ISpatialFilter filter = null;
            try
            {
                layerGeom = ProjectGeometryToLayer(mapSearchGeom, layer.FeatureClass);
                if (layerGeom == null || layerGeom.IsEmpty) return 0;

                filter = new SpatialFilterClass
                {
                    Geometry = layerGeom,
                    GeometryField = layer.FeatureClass.ShapeFieldName,
                    SpatialRel = esriSpatialRelEnum.esriSpatialRelIntersects
                };

                var fs = layer as IFeatureSelection;
                if (fs == null) return 0;

                if (justOne)
                {
                    IFeatureCursor cursor = null;
                    IFeature first = null;
                    try
                    {
                        cursor = layer.FeatureClass.Search(filter, false);
                        first = cursor.NextFeature();
                        if (first != null)
                        {
                            fs.SelectionSet.Add(first.OID);
                            fs.SelectionChanged();
                            return 1;
                        }
                        return 0;
                    }
                    finally
                    {
                        ArcComHelper.ReleaseComObject(first);
                        ArcComHelper.ReleaseComObject(cursor);
                    }
                }

                int before = fs.SelectionSet != null ? fs.SelectionSet.Count : 0;
                fs.SelectFeatures(
                    filter,
                    addToSelection ? esriSelectionResultEnum.esriSelectionResultAdd : esriSelectionResultEnum.esriSelectionResultNew,
                    false);
                int after = fs.SelectionSet != null ? fs.SelectionSet.Count : 0;
                return Math.Max(0, after - (addToSelection ? before : 0));
            }
            catch
            {
                return 0;
            }
            finally
            {
                ArcComHelper.ReleaseComObject(filter);
                ArcComHelper.ReleaseComObject(layerGeom);
            }
        }

        private void BeginMoveDrag(int screenX, int screenY, double mapX, double mapY)
        {
            int total;
            Dictionary<IFeatureLayer, List<int>> selected = GetSelectedEditableFeatures(out total);
            if (total == 0)
            {
                // Tự động chọn đối tượng ngay dưới con trỏ nếu chưa có đối tượng nào được chọn.
                HandleSelectClick(screenX, screenY, false);
                selected = GetSelectedEditableFeatures(out total);
                if (total == 0)
                {
                    RaiseStatus("Di chuyển: hãy chọn ít nhất 1 đối tượng trên lớp biên tập trước khi kéo.");
                    return;
                }
            }

            IActiveView view = _mapControl.ActiveView;
            if (view == null || view.ScreenDisplay == null) return;

            _isDraggingMove = true;
            _moveStartScreenX = screenX;
            _moveStartScreenY = screenY;
            _moveStartMapX = mapX;
            _moveStartMapY = mapY;

            try
            {
                _moveFeedback = new NewLineFeedbackClass
                {
                    Display = view.ScreenDisplay,
                    Symbol = CreateXorFeedbackSymbol()
                };
                _moveFeedback.Start(CreateMapPoint(mapX, mapY));
            }
            catch
            {
                StopFeedback(ref _moveFeedback);
            }
        }

        private void FinishMoveDrag(int endScreenX, int endScreenY, double endMapX, double endMapY)
        {
            StopFeedback(ref _moveFeedback);
            _isDraggingMove = false;

            double pxDist = Math.Sqrt(
                Math.Pow(endScreenX - _moveStartScreenX, 2) +
                Math.Pow(endScreenY - _moveStartScreenY, 2));
            if (pxDist < MinMovePixels)
            {
                return;
            }

            int total;
            Dictionary<IFeatureLayer, List<int>> targets = GetSelectedEditableFeatures(out total);
            if (total == 0) return;

            IPoint startMapPt = CreateMapPoint(_moveStartMapX, _moveStartMapY);
            IPoint endMapPt = CreateMapPoint(endMapX, endMapY);

            EditOperationResult res = _session.ExecuteInEditOperation(() =>
            {
                int moved = 0;
                foreach (KeyValuePair<IFeatureLayer, List<int>> kv in targets)
                {
                    IFeatureClass fc = kv.Key.FeatureClass;
                    if (fc == null) continue;

                    IPoint p0 = ProjectPointToLayer(startMapPt, fc);
                    IPoint p1 = ProjectPointToLayer(endMapPt, fc);
                    double dx = p1.X - p0.X;
                    double dy = p1.Y - p0.Y;
                    ArcComHelper.ReleaseComObject(p0);
                    ArcComHelper.ReleaseComObject(p1);

                    foreach (int oid in kv.Value)
                    {
                        IFeature feature = null;
                        IGeometry geom = null;
                        try
                        {
                            feature = fc.GetFeature(oid);
                            if (feature == null || feature.Shape == null || feature.Shape.IsEmpty) continue;

                            geom = feature.ShapeCopy;
                            var transform = geom as ITransform2D;
                            if (transform != null)
                            {
                                transform.Move(dx, dy);
                                feature.Shape = geom;
                                feature.Store();
                                moved++;
                            }
                        }
                        finally
                        {
                            ArcComHelper.ReleaseComObject(geom);
                            ArcComHelper.ReleaseComObject(feature);
                        }
                    }
                }

                return EditOperationResult.Ok(string.Format("Đã di chuyển {0} đối tượng.", moved), moved);
            });

            ArcComHelper.ReleaseComObject(startMapPt);
            ArcComHelper.ReleaseComObject(endMapPt);
            RaiseStatus(res.Message);
        }

        private void HandleEditVertexMouseDown(int screenX, int screenY, double mapX, double mapY)
        {
            if (!HasActiveVertexTarget)
            {
                // Cho phép nhấp trực tiếp lên đối tượng để bắt đầu sửa đỉnh.
                HandleSelectClick(screenX, screenY, false);
                SyncVertexTarget(redraw: true);
                return;
            }

            int partIdx, ptIdx;
            if (TryHitTestVertex(screenX, screenY, out partIdx, out ptIdx))
            {
                _selectedPartIndex = partIdx;
                _selectedPointIndex = ptIdx;
                _isDraggingVertex = true;

                IActiveView view = _mapControl.ActiveView;
                if (view != null && view.ScreenDisplay != null)
                {
                    try
                    {
                        _vertexDragFeedback = new NewLineFeedbackClass
                        {
                            Display = view.ScreenDisplay,
                            Symbol = CreateXorFeedbackSymbol()
                        };
                        _vertexDragFeedback.Start(CreateMapPoint(mapX, mapY));
                    }
                    catch
                    {
                        StopFeedback(ref _vertexDragFeedback);
                    }
                }

                RaiseStatus("Kéo để di chuyển đỉnh; nhấp đúp lên cạnh để thêm đỉnh; nhấp phải lên đỉnh để xóa.");
                return;
            }

            // Giữ nguyên đối tượng đang sửa đỉnh nếu nhấp lên cạnh (phục vụ nhấp đúp thêm đỉnh / nhấp phải).
            int edgePart, edgeSeg;
            IPoint edgeHit;
            if (TryHitTestEdge(screenX, screenY, out edgePart, out edgeSeg, out edgeHit))
            {
                ArcComHelper.ReleaseComObject(edgeHit);
                _selectedPartIndex = -1;
                _selectedPointIndex = -1;
                RefreshMapOverlays();
                return;
            }

            // Không trúng đỉnh nào -> thử chọn đối tượng khác nếu nhấp vào.
            int prevOid = _vertexOid;
            IFeatureLayer prevLayer = _vertexLayer;
            HandleSelectClick(screenX, screenY, false);
            SyncVertexTarget(redraw: true);
            if (_vertexOid == prevOid && ReferenceEquals(_vertexLayer, prevLayer))
            {
                _selectedPartIndex = -1;
                _selectedPointIndex = -1;
                RefreshMapOverlays();
            }
        }

        private void FinishVertexDrag(double endMapX, double endMapY)
        {
            StopFeedback(ref _vertexDragFeedback);
            _isDraggingVertex = false;

            if (!HasActiveVertexTarget || _selectedPartIndex < 0 || _selectedPointIndex < 0)
            {
                return;
            }

            IPoint mapPt = CreateMapPoint(endMapX, endMapY);
            IPoint layerPt = ProjectPointToLayer(mapPt, _vertexLayer.FeatureClass);
            ArcComHelper.ReleaseComObject(mapPt);

            string err;
            if (!MoveVertex(_selectedPartIndex, _selectedPointIndex, layerPt, out err) && !string.IsNullOrEmpty(err))
            {
                RaiseStatus(err);
            }
            ArcComHelper.ReleaseComObject(layerPt);
        }

        private bool TryFindSingleSelectedEditableFeature(out IFeatureLayer foundLayer, out int foundOid)
        {
            foundLayer = null;
            foundOid = -1;

            // Ưu tiên lớp đích.
            if (_session.TargetLayer != null)
            {
                List<int> targetOids = GetSelectedOids(_session.TargetLayer);
                if (targetOids.Count == 1)
                {
                    foundLayer = _session.TargetLayer;
                    foundOid = targetOids[0];
                    return true;
                }
            }

            // Quét toàn bộ lớp biên tập.
            int total = 0;
            IFeatureLayer candidate = null;
            int candidateOid = -1;
            foreach (IFeatureLayer layer in _session.EditableLayers)
            {
                List<int> oids = GetSelectedOids(layer);
                if (oids.Count > 0)
                {
                    total += oids.Count;
                    candidate = layer;
                    candidateOid = oids[0];
                }
            }

            if (total == 1 && candidate != null)
            {
                foundLayer = candidate;
                foundOid = candidateOid;
                return true;
            }

            return false;
        }

        private void LoadVertexTarget(IFeatureLayer layer, int oid, bool redraw)
        {
            ClearVertexTarget(redraw: false);
            if (layer == null || layer.FeatureClass == null || oid < 0) return;

            IFeature feature = null;
            try
            {
                feature = layer.FeatureClass.GetFeature(oid);
                if (feature == null || feature.Shape == null || feature.Shape.IsEmpty) return;

                _vertexLayer = layer;
                _vertexOid = oid;
                _vertexGeometry = feature.ShapeCopy;
                _selectedPartIndex = -1;
                _selectedPointIndex = -1;

                RaiseStatus(string.Format(
                    "Sửa đỉnh \"{0}\" (OID = {1}): kéo đỉnh để di chuyển, nhấp đúp cạnh để thêm đỉnh, nhấp phải đỉnh để xóa.",
                    TocLayerService.GetLayerDisplayName(layer),
                    oid));

                if (redraw) RefreshMapOverlays();
            }
            catch
            {
                ClearVertexTarget(redraw: false);
            }
            finally
            {
                ArcComHelper.ReleaseComObject(feature);
            }
        }

        private void ClearVertexTarget(bool redraw = true)
        {
            ArcComHelper.ReleaseComObject(_vertexGeometry);
            _vertexGeometry = null;
            _vertexLayer = null;
            _vertexOid = -1;
            _selectedPartIndex = -1;
            _selectedPointIndex = -1;
            if (redraw) RefreshMapOverlays();
        }

        private bool MoveVertex(int partIdx, int pointIdx, IPoint newLayerPt, out string errorMessage)
        {
            errorMessage = null;
            if (!HasActiveVertexTarget || newLayerPt == null) return false;

            IGeometry updated = ((IClone)_vertexGeometry).Clone() as IGeometry;
            if (updated == null) return false;

            try
            {
                if (updated.GeometryType == esriGeometryType.esriGeometryPoint)
                {
                    var pt = (IPoint)updated;
                    pt.PutCoords(newLayerPt.X, newLayerPt.Y);
                }
                else if (updated is IGeometryCollection gc && partIdx >= 0 && partIdx < gc.GeometryCount)
                {
                    IGeometry part = gc.get_Geometry(partIdx);
                    var pc = part as IPointCollection;
                    if (pc == null || pointIdx < 0 || pointIdx >= pc.PointCount)
                    {
                        ArcComHelper.ReleaseComObject(updated);
                        return false;
                    }

                    bool isPolygon = updated.GeometryType == esriGeometryType.esriGeometryPolygon;
                    IPoint clonedPt = ClonePoint(newLayerPt);
                    pc.UpdatePoint(pointIdx, clonedPt);

                    // Giữ kín vòng đa giác khi kéo đỉnh đầu hoặc đỉnh cuối.
                    if (isPolygon && pc.PointCount >= 2)
                    {
                        if (pointIdx == 0)
                        {
                            pc.UpdatePoint(pc.PointCount - 1, ClonePoint(newLayerPt));
                        }
                        else if (pointIdx == pc.PointCount - 1)
                        {
                            pc.UpdatePoint(0, ClonePoint(newLayerPt));
                        }
                    }

                    var topo = updated as ITopologicalOperator;
                    if (topo != null) topo.Simplify();
                }
                else
                {
                    ArcComHelper.ReleaseComObject(updated);
                    return false;
                }

                return SaveUpdatedVertexGeometry(updated, "Đã di chuyển đỉnh đối tượng.", out errorMessage);
            }
            catch (Exception ex)
            {
                ArcComHelper.ReleaseComObject(updated);
                errorMessage = "Không thể di chuyển đỉnh: " + ex.Message;
                return false;
            }
        }

        private bool InsertVertex(int partIdx, int segmentIdx, IPoint mapInsertPt, out string errorMessage)
        {
            errorMessage = null;
            if (!HasActiveVertexTarget || mapInsertPt == null) return false;

            if (_vertexGeometry.GeometryType == esriGeometryType.esriGeometryPoint)
            {
                errorMessage = "Đối tượng điểm không thể thêm đỉnh.";
                return false;
            }

            IPoint layerPt = ProjectPointToLayer(mapInsertPt, _vertexLayer.FeatureClass);
            IGeometry updated = ((IClone)_vertexGeometry).Clone() as IGeometry;
            try
            {
                var gc = updated as IGeometryCollection;
                if (gc == null || partIdx < 0 || partIdx >= gc.GeometryCount)
                {
                    ArcComHelper.ReleaseComObject(updated);
                    return false;
                }

                var pc = gc.get_Geometry(partIdx) as IPointCollection;
                if (pc == null)
                {
                    ArcComHelper.ReleaseComObject(updated);
                    return false;
                }

                object before = Type.Missing;
                object after = segmentIdx;
                pc.AddPoint(ClonePoint(layerPt), ref before, ref after);

                var topo = updated as ITopologicalOperator;
                if (topo != null) topo.Simplify();

                return SaveUpdatedVertexGeometry(updated, "Đã thêm đỉnh mới trên cạnh.", out errorMessage);
            }
            catch (Exception ex)
            {
                ArcComHelper.ReleaseComObject(updated);
                errorMessage = "Không thể thêm đỉnh: " + ex.Message;
                return false;
            }
            finally
            {
                ArcComHelper.ReleaseComObject(layerPt);
            }
        }

        private bool CanDeleteVertex(int partIdx)
        {
            if (!HasActiveVertexTarget) return false;
            if (_vertexGeometry.GeometryType == esriGeometryType.esriGeometryPoint) return false;

            var gc = _vertexGeometry as IGeometryCollection;
            if (gc == null || partIdx < 0 || partIdx >= gc.GeometryCount) return false;
            var pc = gc.get_Geometry(partIdx) as IPointCollection;
            if (pc == null) return false;

            if (_vertexGeometry.GeometryType == esriGeometryType.esriGeometryPolygon)
            {
                return pc.PointCount > 4; // >= 3 đỉnh phân biệt + đỉnh đóng vòng
            }
            return pc.PointCount > 2;
        }

        private bool DeleteVertex(int partIdx, int pointIdx, out string errorMessage)
        {
            errorMessage = null;
            if (!CanDeleteVertex(partIdx))
            {
                errorMessage = _vertexGeometry != null && _vertexGeometry.GeometryType == esriGeometryType.esriGeometryPolygon
                    ? "Không thể xóa đỉnh: đa giác phải có ít nhất 3 đỉnh."
                    : "Không thể xóa đỉnh: đường phải có ít nhất 2 đỉnh.";
                return false;
            }

            IGeometry updated = ((IClone)_vertexGeometry).Clone() as IGeometry;
            try
            {
                var gc = updated as IGeometryCollection;
                var pc = gc.get_Geometry(partIdx) as IPointCollection;
                bool isPolygon = updated.GeometryType == esriGeometryType.esriGeometryPolygon;

                if (isPolygon && (pointIdx == 0 || pointIdx == pc.PointCount - 1))
                {
                    pc.RemovePoints(0, 1);
                    pc.UpdatePoint(pc.PointCount - 1, ClonePoint(pc.get_Point(0)));
                }
                else
                {
                    pc.RemovePoints(pointIdx, 1);
                }

                var topo = updated as ITopologicalOperator;
                if (topo != null) topo.Simplify();

                bool ok = SaveUpdatedVertexGeometry(updated, "Đã xóa đỉnh khỏi đối tượng.", out errorMessage);
                if (ok)
                {
                    _selectedPartIndex = -1;
                    _selectedPointIndex = -1;
                }
                return ok;
            }
            catch (Exception ex)
            {
                ArcComHelper.ReleaseComObject(updated);
                errorMessage = "Không thể xóa đỉnh: " + ex.Message;
                return false;
            }
        }

        private bool SaveUpdatedVertexGeometry(IGeometry updatedLayerGeom, string successMessage, out string errorMessage)
        {
            errorMessage = null;
            IFeatureLayer layer = _vertexLayer;
            int oid = _vertexOid;

            IGeometry prepared = EditSessionService.PrepareGeometryForFeatureClass(
                updatedLayerGeom,
                layer.FeatureClass,
                layer.FeatureClass is IGeoDataset gd ? gd.SpatialReference : null);
            ArcComHelper.ReleaseComObject(updatedLayerGeom);

            if (prepared == null || prepared.IsEmpty)
            {
                errorMessage = "Hình học sau khi sửa đỉnh không hợp lệ.";
                return false;
            }

            EditOperationResult res = _session.ExecuteInEditOperation(() =>
            {
                IFeature feature = null;
                try
                {
                    feature = layer.FeatureClass.GetFeature(oid);
                    if (feature == null) return EditOperationResult.Fail("Không tìm thấy đối tượng cần cập nhật.");
                    feature.Shape = prepared;
                    feature.Store();
                    return EditOperationResult.Ok(successMessage, 1, oid);
                }
                finally
                {
                    ArcComHelper.ReleaseComObject(feature);
                }
            });

            ArcComHelper.ReleaseComObject(prepared);

            if (!res.Success)
            {
                errorMessage = res.Message;
                return false;
            }

            LoadVertexTarget(layer, oid, redraw: true);
            RaiseStatus(successMessage);
            return true;
        }

        private void InsertVertexAtContext()
        {
            if (_ctxPartIndex < 0 || _ctxSegmentIndex < 0) return;
            IPoint pt = CreateMapPoint(_ctxMapX, _ctxMapY);
            string err;
            if (!InsertVertex(_ctxPartIndex, _ctxSegmentIndex, pt, out err) && !string.IsNullOrEmpty(err))
            {
                RaiseStatus(err);
            }
            ArcComHelper.ReleaseComObject(pt);
        }

        private void DeleteVertexAtContext()
        {
            if (_ctxPartIndex < 0 || _ctxPointIndex < 0) return;
            string err;
            if (!DeleteVertex(_ctxPartIndex, _ctxPointIndex, out err) && !string.IsNullOrEmpty(err))
            {
                RaiseStatus(err);
            }
        }

        private bool TryHitTestVertex(int screenX, int screenY, out int partIndex, out int pointIndex)
        {
            partIndex = -1;
            pointIndex = -1;
            if (!HasActiveVertexTarget || _mapControl.ActiveView == null) return false;

            IDisplayTransformation dt = _mapControl.ActiveView.ScreenDisplay.DisplayTransformation;
            double bestDistSq = HitTolerancePixels * HitTolerancePixels;

            if (_vertexGeometry.GeometryType == esriGeometryType.esriGeometryPoint)
            {
                IPoint mapPt = ProjectPointToMap((IPoint)_vertexGeometry);
                int sx, sy;
                dt.FromMapPoint(mapPt, out sx, out sy);
                ArcComHelper.ReleaseComObject(mapPt);
                double dSq = (sx - screenX) * (sx - screenX) + (sy - screenY) * (sy - screenY);
                if (dSq <= bestDistSq)
                {
                    partIndex = 0;
                    pointIndex = 0;
                    return true;
                }
                return false;
            }

            var gc = _vertexGeometry as IGeometryCollection;
            if (gc == null) return false;
            bool isPolygon = _vertexGeometry.GeometryType == esriGeometryType.esriGeometryPolygon;

            for (int p = 0; p < gc.GeometryCount; p++)
            {
                var pc = gc.get_Geometry(p) as IPointCollection;
                if (pc == null) continue;
                int count = isPolygon ? Math.Max(0, pc.PointCount - 1) : pc.PointCount;

                for (int i = 0; i < count; i++)
                {
                    IPoint mapPt = ProjectPointToMap(pc.get_Point(i));
                    int sx, sy;
                    dt.FromMapPoint(mapPt, out sx, out sy);
                    ArcComHelper.ReleaseComObject(mapPt);

                    double dSq = (sx - screenX) * (sx - screenX) + (sy - screenY) * (sy - screenY);
                    if (dSq <= bestDistSq)
                    {
                        bestDistSq = dSq;
                        partIndex = p;
                        pointIndex = i;
                    }
                }
            }

            return partIndex >= 0 && pointIndex >= 0;
        }

        private bool TryHitTestEdge(int screenX, int screenY, out int partIndex, out int segmentIndex, out IPoint mapHitPoint)
        {
            partIndex = -1;
            segmentIndex = -1;
            mapHitPoint = null;
            if (!HasActiveVertexTarget || _vertexGeometry.GeometryType == esriGeometryType.esriGeometryPoint) return false;

            IActiveView view = _mapControl.ActiveView;
            if (view == null || view.ScreenDisplay == null) return false;

            IGeometry mapGeom = ProjectGeometryToMap(_vertexGeometry);
            var hitTest = mapGeom as IHitTest;
            if (hitTest == null)
            {
                ArcComHelper.ReleaseComObject(mapGeom);
                return false;
            }

            IPoint queryPt = view.ScreenDisplay.DisplayTransformation.ToMapPoint(screenX, screenY);
            double tolerance = PixelsToMapDistance(HitTolerancePixels);
            IPoint outHit = new PointClass();
            double hitDist = 0;
            bool rightSide = false;

            bool hit = hitTest.HitTest(
                queryPt,
                tolerance,
                esriGeometryHitPartType.esriGeometryPartBoundary,
                outHit,
                ref hitDist,
                ref partIndex,
                ref segmentIndex,
                ref rightSide);

            ArcComHelper.ReleaseComObject(queryPt);
            ArcComHelper.ReleaseComObject(mapGeom);

            if (hit && partIndex >= 0 && segmentIndex >= 0)
            {
                mapHitPoint = outHit;
                return true;
            }

            ArcComHelper.ReleaseComObject(outHit);
            return false;
        }

        private void DrawVertexHandles(int hdc)
        {
            if (_mapControl.ActiveView == null || _mapControl.ActiveView.ScreenDisplay == null) return;
            IScreenDisplay display = _mapControl.ActiveView.ScreenDisplay;

            IMarkerSymbol normalSym = new SimpleMarkerSymbolClass
            {
                Style = esriSimpleMarkerStyle.esriSMSSquare,
                Size = 7,
                Color = new RgbColorClass { Red = 255, Green = 255, Blue = 255 },
                Outline = true,
                OutlineColor = new RgbColorClass { Red = 0, Green = 110, Blue = 210 },
                OutlineSize = 1.5
            };
            IMarkerSymbol activeSym = new SimpleMarkerSymbolClass
            {
                Style = esriSimpleMarkerStyle.esriSMSSquare,
                Size = 9,
                Color = new RgbColorClass { Red = 229, Green = 57, Blue = 53 },
                Outline = true,
                OutlineColor = new RgbColorClass { Red = 255, Green = 255, Blue = 255 },
                OutlineSize = 1.5
            };

            bool started = false;
            try
            {
                display.StartDrawing(hdc, (short)esriScreenCache.esriNoScreenCache);
                started = true;

                if (_vertexGeometry.GeometryType == esriGeometryType.esriGeometryPoint)
                {
                    IPoint mapPt = ProjectPointToMap((IPoint)_vertexGeometry);
                    display.SetSymbol((ISymbol)(_selectedPointIndex == 0 ? activeSym : normalSym));
                    display.DrawPoint(mapPt);
                    ArcComHelper.ReleaseComObject(mapPt);
                }
                else if (_vertexGeometry is IGeometryCollection gc)
                {
                    bool isPolygon = _vertexGeometry.GeometryType == esriGeometryType.esriGeometryPolygon;
                    for (int p = 0; p < gc.GeometryCount; p++)
                    {
                        var pc = gc.get_Geometry(p) as IPointCollection;
                        if (pc == null) continue;
                        int count = isPolygon ? Math.Max(0, pc.PointCount - 1) : pc.PointCount;
                        for (int i = 0; i < count; i++)
                        {
                            bool isSel = p == _selectedPartIndex && i == _selectedPointIndex;
                            IPoint mapPt = ProjectPointToMap(pc.get_Point(i));
                            display.SetSymbol((ISymbol)(isSel ? activeSym : normalSym));
                            display.DrawPoint(mapPt);
                            ArcComHelper.ReleaseComObject(mapPt);
                        }
                    }
                }
            }
            catch
            {
                // bỏ qua lỗi vẽ overlay
            }
            finally
            {
                if (started)
                {
                    try { display.FinishDrawing(); } catch { }
                }
                ArcComHelper.ReleaseComObject(normalSym);
                ArcComHelper.ReleaseComObject(activeSym);
            }
        }

        #endregion

        #region Helpers

        private void CancelTransientInteractions()
        {
            StopSketchFeedback();
            StopFeedback(ref _moveFeedback);
            StopFeedback(ref _vertexDragFeedback);
            ClearSketchVertices();
            _isSketching = false;
            _isDraggingMove = false;
            _isDraggingVertex = false;
        }

        private void StopSketchFeedback()
        {
            StopFeedback(ref _lineFeedback);
            if (_polygonFeedback != null)
            {
                try { _polygonFeedback.Stop(); } catch { }
                ArcComHelper.ReleaseComObject(_polygonFeedback);
                _polygonFeedback = null;
            }
        }

        private static void StopFeedback(ref INewLineFeedback feedback)
        {
            if (feedback == null) return;
            try { feedback.Stop(); } catch { }
            ArcComHelper.ReleaseComObject(feedback);
            feedback = null;
        }

        private void MoveActiveSketchFeedback(double mapX, double mapY)
        {
            IPoint pt = CreateMapPoint(mapX, mapY);
            try
            {
                if (_lineFeedback != null) _lineFeedback.MoveTo(pt);
                if (_polygonFeedback != null) _polygonFeedback.MoveTo(pt);
            }
            catch
            {
                // bỏ qua
            }
            finally
            {
                ArcComHelper.ReleaseComObject(pt);
            }
        }

        private void MoveFeedbackPoint(INewLineFeedback feedback, double mapX, double mapY)
        {
            IPoint pt = CreateMapPoint(mapX, mapY);
            try
            {
                feedback.MoveTo(pt);
            }
            catch
            {
                // bỏ qua
            }
            finally
            {
                ArcComHelper.ReleaseComObject(pt);
            }
        }

        private static ISymbol CreateXorFeedbackSymbol()
        {
            var lineSym = new SimpleLineSymbolClass
            {
                Style = esriSimpleLineStyle.esriSLSSolid,
                Width = 1.0,
                Color = new RgbColorClass { Red = 255, Green = 110, Blue = 0 }
            };
            // Bắt buộc đặt ROP2 = esriROPNotXOrPen để MoveTo xóa sạch đường tạm cũ (không để lại vệt).
            var sym = (ISymbol)lineSym;
            sym.ROP2 = esriRasterOpCode.esriROPNotXOrPen;
            return sym;
        }

        private IPolyline BuildPolylineFromSketch()
        {
            if (_sketchVertices.Count < 2) return null;
            var poly = new PolylineClass();
            if (_mapControl.Map != null && _mapControl.Map.SpatialReference != null)
            {
                poly.SpatialReference = _mapControl.Map.SpatialReference;
            }
            var pc = (IPointCollection)poly;
            object missing = Type.Missing;
            for (int i = 0; i < _sketchVertices.Count; i++)
            {
                pc.AddPoint(ClonePoint(_sketchVertices[i]), ref missing, ref missing);
            }
            var topo = (ITopologicalOperator)poly;
            topo.Simplify();
            return poly;
        }

        private IPolygon BuildPolygonFromSketch()
        {
            if (_sketchVertices.Count < 3) return null;
            var poly = new PolygonClass();
            if (_mapControl.Map != null && _mapControl.Map.SpatialReference != null)
            {
                poly.SpatialReference = _mapControl.Map.SpatialReference;
            }
            var pc = (IPointCollection)poly;
            object missing = Type.Missing;
            for (int i = 0; i < _sketchVertices.Count; i++)
            {
                pc.AddPoint(ClonePoint(_sketchVertices[i]), ref missing, ref missing);
            }
            poly.Close();
            var topo = (ITopologicalOperator)poly;
            topo.Simplify();
            return poly;
        }

        private void ClearSketchVertices()
        {
            for (int i = 0; i < _sketchVertices.Count; i++)
            {
                ArcComHelper.ReleaseComObject(_sketchVertices[i]);
            }
            _sketchVertices.Clear();
        }

        private IPoint CreateMapPoint(double x, double y)
        {
            var pt = new PointClass();
            pt.PutCoords(x, y);
            if (_mapControl.Map != null && _mapControl.Map.SpatialReference != null)
            {
                pt.SpatialReference = _mapControl.Map.SpatialReference;
            }
            return pt;
        }

        private static IPoint ClonePoint(IPoint pt)
        {
            return ((IClone)pt).Clone() as IPoint;
        }

        private IEnvelope BuildToleranceEnvelope(int screenX, int screenY, double tolPixels)
        {
            IActiveView view = _mapControl.ActiveView;
            if (view == null || view.ScreenDisplay == null) return null;

            double mapTol = PixelsToMapDistance(tolPixels);
            IPoint pt = view.ScreenDisplay.DisplayTransformation.ToMapPoint(screenX, screenY);
            var env = new EnvelopeClass
            {
                XMin = pt.X - mapTol,
                XMax = pt.X + mapTol,
                YMin = pt.Y - mapTol,
                YMax = pt.Y + mapTol,
                SpatialReference = _mapControl.Map != null ? _mapControl.Map.SpatialReference : null
            };
            ArcComHelper.ReleaseComObject(pt);
            return env;
        }

        private double PixelsToMapDistance(double pixels)
        {
            IActiveView view = _mapControl.ActiveView;
            if (view == null || view.ScreenDisplay == null) return 0;
            IDisplayTransformation dt = view.ScreenDisplay.DisplayTransformation;
            IPoint p1 = dt.ToMapPoint(0, 0);
            IPoint p2 = dt.ToMapPoint((int)Math.Max(1, Math.Round(pixels)), 0);
            double d = Math.Abs(p2.X - p1.X);
            ArcComHelper.ReleaseComObject(p1);
            ArcComHelper.ReleaseComObject(p2);
            return d;
        }

        private IPoint ProjectPointToLayer(IPoint mapPt, IFeatureClass fc)
        {
            IPoint clone = ClonePoint(mapPt);
            ISpatialReference targetSr = EditSessionService.GetFeatureClassSpatialReference(fc);
            if (targetSr != null && clone.SpatialReference != null &&
                !EditSessionService.SpatialReferencesEqual(clone.SpatialReference, targetSr))
            {
                try { clone.Project(targetSr); } catch { }
            }
            return clone;
        }

        private IGeometry ProjectGeometryToLayer(IGeometry mapGeom, IFeatureClass fc)
        {
            IGeometry clone = ((IClone)mapGeom).Clone() as IGeometry;
            ISpatialReference targetSr = EditSessionService.GetFeatureClassSpatialReference(fc);
            if (targetSr != null && clone.SpatialReference != null &&
                !EditSessionService.SpatialReferencesEqual(clone.SpatialReference, targetSr))
            {
                try { clone.Project(targetSr); } catch { }
            }
            return clone;
        }

        private IPoint ProjectPointToMap(IPoint layerPt)
        {
            IPoint clone = ClonePoint(layerPt);
            ISpatialReference mapSr = _mapControl.Map != null ? _mapControl.Map.SpatialReference : null;
            if (mapSr != null && clone.SpatialReference != null &&
                !EditSessionService.SpatialReferencesEqual(clone.SpatialReference, mapSr))
            {
                try { clone.Project(mapSr); } catch { }
            }
            return clone;
        }

        private IGeometry ProjectGeometryToMap(IGeometry layerGeom)
        {
            IGeometry clone = ((IClone)layerGeom).Clone() as IGeometry;
            ISpatialReference mapSr = _mapControl.Map != null ? _mapControl.Map.SpatialReference : null;
            if (mapSr != null && clone.SpatialReference != null &&
                !EditSessionService.SpatialReferencesEqual(clone.SpatialReference, mapSr))
            {
                try { clone.Project(mapSr); } catch { }
            }
            return clone;
        }

        private void SelectSingleFeature(IFeatureLayer layer, int oid)
        {
            if (layer == null || oid < 0) return;
            try
            {
                IMap map = _mapControl.Map;
                if (map != null) map.ClearSelection();
                var fs = layer as IFeatureSelection;
                if (fs != null && fs.SelectionSet != null)
                {
                    fs.SelectionSet.Add(oid);
                    fs.SelectionChanged();
                }
                RefreshGeographyAndSelection();
                RaiseSelectionChanged();
            }
            catch
            {
                // bỏ qua
            }
        }

        private static List<int> GetSelectedOids(IFeatureLayer layer)
        {
            var oids = new List<int>();
            var fs = layer as IFeatureSelection;
            if (fs == null || fs.SelectionSet == null || fs.SelectionSet.Count == 0) return oids;

            IEnumIDs ids = fs.SelectionSet.IDs;
            if (ids == null) return oids;
            ids.Reset();
            int id;
            while ((id = ids.Next()) != -1)
            {
                oids.Add(id);
            }
            return oids;
        }

        private void RefreshGeographyAndSelection()
        {
            try
            {
                IActiveView view = _mapControl.ActiveView;
                if (view != null)
                {
                    view.PartialRefresh(
                        esriViewDrawPhase.esriViewGeography | esriViewDrawPhase.esriViewGeoSelection,
                        null,
                        null);
                }
            }
            catch
            {
                // bỏ qua
            }
        }

        private void RefreshMapOverlays()
        {
            try
            {
                IActiveView view = _mapControl.ActiveView;
                if (view != null)
                {
                    view.PartialRefresh(esriViewDrawPhase.esriViewForeground, null, null);
                }
            }
            catch
            {
                // bỏ qua
            }
        }

        private void ApplyCursor(MapEditToolMode mode)
        {
            try
            {
                switch (mode)
                {
                    case MapEditToolMode.CreatePoint:
                    case MapEditToolMode.CreateLine:
                    case MapEditToolMode.CreatePolygon:
                    case MapEditToolMode.SelectFeature:
                    case MapEditToolMode.EditVertex:
                    case MapEditToolMode.DrawCutLine:
                        _mapControl.MousePointer = esriControlsMousePointer.esriPointerCrosshair;
                        break;
                    case MapEditToolMode.MoveFeature:
                        _mapControl.MousePointer = esriControlsMousePointer.esriPointerSizeAll;
                        break;
                    default:
                        _mapControl.MousePointer = esriControlsMousePointer.esriPointerDefault;
                        break;
                }
            }
            catch
            {
                // bỏ qua
            }
        }

        private void RaiseModeChanged()
        {
            EventHandler handler = ModeChanged;
            if (handler != null) handler(this, EventArgs.Empty);
        }

        private void RaiseSelectionChanged()
        {
            EventHandler handler = SelectionChanged;
            if (handler != null) handler(this, EventArgs.Empty);
        }

        private void RaiseStatus(string message)
        {
            EventHandler<string> handler = StatusMessage;
            if (handler != null) handler(this, message);
        }

        #endregion
    }
}
