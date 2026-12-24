using System;
using System.Collections.Generic;
using System.Windows.Forms;
using ESRI.ArcGIS.Carto;
using ESRI.ArcGIS.Geometry;
using FloodProject.Forms;
using FloodProject.Services;
using FloodProject.Utils;

namespace FloodProject
{
    /// <summary>
    /// Điều phối các chức năng biên tập dữ liệu không gian (UC09):
    /// quản lý phiên biên tập (NT-23), tạo đối tượng mới (NT-24), chỉnh sửa hình học và xóa đối tượng (NT-25),
    /// thực hiện phép toán hình học Buffer/Intersect/Union/Difference/Cut (NT-26).
    /// </summary>
    public partial class FrmMain
    {
        private sealed class TargetLayerComboItem
        {
            public IFeatureLayer Layer { get; set; }
            public string Label { get; set; }

            public override string ToString()
            {
                return Label ?? string.Empty;
            }
        }

        private EditSessionService _editSessionService;
        private MapEditToolService _editToolService;
        private FrmGeometryOperations _geometryOpsForm;
        private bool _updatingTargetLayerCombo;

        private void InitializeEditing()
        {
            _editSessionService = new EditSessionService(this.axMapControl1);
            _editSessionService.StateChanged += (s, e) => OnEditSessionStateChanged();

            _editToolService = new MapEditToolService(this.axMapControl1, _editSessionService);
            _editToolService.ModeChanged += (s, e) => UpdateEditToolsUI();
            _editToolService.SelectionChanged += (s, e) =>
            {
                NotifyAttributeTablesSelectionChanged();
                NotifyQueryFormsSelectionChanged();
                NotifyGeometryOpsSelectionChanged();
            };
            _editToolService.StatusMessage += (s, msg) =>
            {
                if (!string.IsNullOrEmpty(msg))
                {
                    this.slMessage.Text = msg;
                }
            };
            _editToolService.CutLineCompleted += EditToolService_CutLineCompleted;
            _editToolService.CutLineCancelled += EditToolService_CutLineCancelled;

            // Menu & Toolbar quản lý phiên biên tập (NT-23)
            this.mnuStartEdit.Click += (s, e) => HandleStartEditing();
            this.tbStartEdit.Click += (s, e) => HandleStartEditing();
            this.mnuSaveEdit.Click += (s, e) => HandleSaveEdits();
            this.tbSaveEdit.Click += (s, e) => HandleSaveEdits();
            this.mnuEndEdit.Click += (s, e) => HandleEndEditing();
            this.tbEndEdit.Click += (s, e) => HandleEndEditing();
            this.mnuStopEditNoSave.Click += (s, e) => HandleCancelEditing();
            this.tbCancelEdit.Click += (s, e) => HandleCancelEditing();
            this.mnuUndo.Click += (s, e) => HandleUndoEdit();
            this.tbUndo.Click += (s, e) => HandleUndoEdit();
            this.mnuRedo.Click += (s, e) => HandleRedoEdit();
            this.tbRedo.Click += (s, e) => HandleRedoEdit();

            this.cboTargetLayer.SelectedIndexChanged += CboTargetLayer_SelectedIndexChanged;

            // Toolbar tạo mới (NT-24)
            this.tbCreatePoint.Click += (s, e) => ToggleEditTool(MapEditToolMode.CreatePoint);
            this.tbCreateLine.Click += (s, e) => ToggleEditTool(MapEditToolMode.CreateLine);
            this.tbCreatePolygon.Click += (s, e) => ToggleEditTool(MapEditToolMode.CreatePolygon);

            // Toolbar chỉnh sửa & xóa (NT-25)
            this.tbSelectFeature.Click += (s, e) => ToggleEditTool(MapEditToolMode.SelectFeature);
            this.tbMove.Click += (s, e) => ToggleEditTool(MapEditToolMode.MoveFeature);
            this.tbEditVertex.Click += (s, e) => ToggleEditTool(MapEditToolMode.EditVertex);
            this.tbDeleteFeature.Click += (s, e) => HandleDeleteSelectedFeatures();

            // Phép toán hình học (NT-26)
            this.mnuGeometryOps.Click += (s, e) => OpenGeometryOperationsForm();
            this.tbGeometryOps.Click += (s, e) => OpenGeometryOperationsForm();

            // Xóa dữ liệu mẫu trong Designer của cboTargetLayer.
            this.cboTargetLayer.Items.Clear();

            UpdateEditSessionUI();
            UpdateEditToolsUI();
        }

        private void DisposeEditing()
        {
            CloseFormSafe(ref _geometryOpsForm);

            if (_editToolService != null)
            {
                _editToolService.CutLineCompleted -= EditToolService_CutLineCompleted;
                _editToolService.CutLineCancelled -= EditToolService_CutLineCancelled;
                _editToolService.Dispose();
                _editToolService = null;
            }

            if (_editSessionService != null)
            {
                _editSessionService.Dispose();
                _editSessionService = null;
            }
        }

        private void ClearEditToolMode()
        {
            if (_editToolService != null && _editToolService.ActiveMode != MapEditToolMode.None)
            {
                _editToolService.ClearMode();
            }
        }

        private bool TryCancelEditToolMode()
        {
            return _editToolService != null && _editToolService.TryCancel();
        }

        private bool TryHandleEditDeleteKey()
        {
            if (_editSessionService == null || !_editSessionService.IsEditing || _editToolService == null)
            {
                return false;
            }

            if (IsTextInputFocused()) return false;

            if (_editToolService.ActiveMode == MapEditToolMode.EditVertex && _editToolService.HasActiveVertexTarget)
            {
                string err;
                if (_editToolService.TryDeleteSelectedVertex(out err))
                {
                    return true;
                }
                if (!string.IsNullOrEmpty(err))
                {
                    this.slMessage.Text = err;
                    return true;
                }
            }

            if (_editToolService.ActiveMode != MapEditToolMode.None)
            {
                int total;
                _editToolService.GetSelectedEditableFeatures(out total);
                if (total > 0)
                {
                    HandleDeleteSelectedFeatures();
                    return true;
                }
            }

            return false;
        }

        /// <summary>Hỏi lưu hoặc hủy phiên biên tập nếu đang mở (trước khi tạo mới/mở MXD hoặc thoát ứng dụng).</summary>
        private bool ConfirmEndEditingIfActive(string caption)
        {
            if (_editSessionService == null || !_editSessionService.IsEditing) return true;

            bool hasEdits = _editSessionService.HasEdits;
            if (!hasEdits)
            {
                string ignore;
                _editSessionService.StopSession(false, out ignore);
                ClearEditToolMode();
                return true;
            }

            DialogResult answer = MessageHelper.Ask(
                this,
                "Phiên biên tập hiện tại có thay đổi chưa lưu.\nBạn có muốn lưu thay đổi trước khi tiếp tục không?",
                caption,
                MessageBoxButtons.YesNoCancel);

            if (answer == DialogResult.Cancel) return false;

            ClearEditToolMode();
            string err;
            if (!_editSessionService.StopSession(answer == DialogResult.Yes, out err))
            {
                MessageHelper.Error(this, err, caption);
                return false;
            }

            return true;
        }

        private void ResetEditingForNewMap()
        {
            ClearEditToolMode();
            if (_editSessionService != null)
            {
                _editSessionService.ResetForNewMap();
            }
            if (_geometryOpsForm != null && !_geometryOpsForm.IsDisposed)
            {
                _geometryOpsForm.RefreshLayerOptions(preserveSelection: false);
            }
        }

        private void NotifyEditingLayerRemoved(ILayer layer)
        {
            if (_editSessionService != null)
            {
                _editSessionService.NotifyLayerRemoved(layer);
            }
            if (_editToolService != null && _editToolService.ActiveMode == MapEditToolMode.EditVertex)
            {
                _editToolService.SyncVertexTarget(redraw: true);
            }
            NotifyGeometryOpsSelectionChanged();
        }

        private void RefreshEditingTargetLayerNames()
        {
            if (_editSessionService != null && _editSessionService.IsEditing)
            {
                PopulateTargetLayerCombo();
            }
            NotifyGeometryOpsSelectionChanged();
        }

        private void NotifyGeometryOpsSelectionChanged()
        {
            if (_geometryOpsForm != null && !_geometryOpsForm.IsDisposed)
            {
                _geometryOpsForm.RefreshLayerOptions(preserveSelection: true);
            }
        }

        private void OnEditSessionStateChanged()
        {
            UpdateEditSessionUI();
            UpdateEditToolsUI();

            if (_editToolService != null && _editToolService.ActiveMode == MapEditToolMode.EditVertex)
            {
                _editToolService.SyncVertexTarget(redraw: true);
            }
        }

        private void HandleStartEditing()
        {
            if (_editSessionService == null) return;
            if (_editSessionService.IsEditing)
            {
                MessageHelper.Info(this, "Đang có phiên biên tập hoạt động trên: " + _editSessionService.ActiveWorkspacePath, "Biên tập dữ liệu");
                return;
            }

            List<EditWorkspaceOption> workspaces = EditSessionService.GetAvailableWorkspaces(this.axMapControl1.Map);
            if (workspaces.Count == 0)
            {
                MessageHelper.Info(this, "Bản đồ hiện chưa có lớp vector nào để bắt đầu biên tập.", "Bắt đầu biên tập");
                return;
            }

            using (var dlg = new FrmStartEditing(workspaces))
            {
                if (dlg.ShowDialog(this) != DialogResult.OK) return;

                string errorMessage;
                if (!_editSessionService.StartSession(dlg.SelectedWorkspace, dlg.SelectedLayers, out errorMessage))
                {
                    MessageHelper.Error(this, errorMessage, "Bắt đầu biên tập");
                    return;
                }
            }

            this.slMessage.Text = string.Format(
                "Đang biên tập {0} lớp tại: {1}",
                _editSessionService.EditableLayers.Count,
                _editSessionService.ActiveWorkspacePath);
        }

        private void HandleSaveEdits()
        {
            if (_editSessionService == null || !_editSessionService.IsEditing) return;

            bool hadChanges;
            string errorMessage;
            if (!_editSessionService.SaveEdits(out hadChanges, out errorMessage))
            {
                MessageHelper.Error(this, errorMessage, "Lưu biên tập");
                return;
            }

            if (hadChanges)
            {
                this.slMessage.Text = "Đã lưu các thay đổi biên tập.";
            }
            else
            {
                this.slMessage.Text = "Không có thay đổi nào cần lưu trong phiên biên tập.";
            }
        }

        private void HandleEndEditing()
        {
            if (_editSessionService == null || !_editSessionService.IsEditing) return;

            bool save = false;
            if (_editSessionService.HasEdits)
            {
                DialogResult answer = MessageHelper.Ask(
                    this,
                    "Còn thay đổi chưa lưu. Bạn có muốn lưu trước khi kết thúc phiên biên tập không?",
                    "Kết thúc biên tập",
                    MessageBoxButtons.YesNoCancel);

                if (answer == DialogResult.Cancel) return;
                save = answer == DialogResult.Yes;
            }

            ClearEditToolMode();
            string errorMessage;
            if (!_editSessionService.StopSession(save, out errorMessage))
            {
                MessageHelper.Error(this, errorMessage, "Kết thúc biên tập");
                return;
            }

            this.slMessage.Text = save
                ? "Đã lưu và kết thúc phiên biên tập."
                : "Đã kết thúc phiên biên tập.";
        }

        private void HandleCancelEditing()
        {
            if (_editSessionService == null || !_editSessionService.IsEditing) return;

            if (_editSessionService.HasEdits)
            {
                DialogResult answer = MessageHelper.Ask(
                    this,
                    "Hủy phiên biên tập? Mọi thay đổi chưa lưu sẽ bị bỏ.",
                    "Hủy phiên biên tập",
                    MessageBoxButtons.YesNo);
                if (answer != DialogResult.Yes) return;
            }

            ClearEditToolMode();
            string errorMessage;
            if (!_editSessionService.StopSession(false, out errorMessage))
            {
                MessageHelper.Error(this, errorMessage, "Hủy phiên biên tập");
                return;
            }

            this.slMessage.Text = "Đã hủy phiên biên tập và bỏ các thay đổi chưa lưu.";
        }

        private void HandleUndoEdit()
        {
            if (_editSessionService == null || !_editSessionService.IsEditing) return;

            string errorMessage;
            if (!_editSessionService.Undo(out errorMessage))
            {
                this.slMessage.Text = errorMessage;
                return;
            }

            this.slMessage.Text = "Đã hoàn tác thao tác biên tập (Undo).";
        }

        private void HandleRedoEdit()
        {
            if (_editSessionService == null || !_editSessionService.IsEditing) return;

            string errorMessage;
            if (!_editSessionService.Redo(out errorMessage))
            {
                this.slMessage.Text = errorMessage;
                return;
            }

            this.slMessage.Text = "Đã làm lại thao tác biên tập (Redo).";
        }

        private void CboTargetLayer_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_updatingTargetLayerCombo || _editSessionService == null) return;

            var item = this.cboTargetLayer.SelectedItem as TargetLayerComboItem;
            _editSessionService.SetTargetLayer(item != null ? item.Layer : null);
            if (_editToolService != null && _editToolService.ActiveMode == MapEditToolMode.EditVertex)
            {
                _editToolService.SyncVertexTarget(redraw: true);
            }
        }

        private void ToggleEditTool(MapEditToolMode mode)
        {
            if (_editSessionService == null || !_editSessionService.IsEditing)
            {
                UpdateEditToolsUI();
                this.slMessage.Text = "Vui lòng bắt đầu phiên biên tập trước.";
                return;
            }

            if (!EnsureMapViewActiveForNavigation())
            {
                UpdateEditToolsUI();
                return;
            }

            bool willActivate = _editToolService.ActiveMode != mode;
            if (willActivate)
            {
                if (_navigationService != null && _navigationService.ActiveMode != MapNavigationMode.None)
                {
                    _navigationService.ClearMode();
                }
                if (_selectionService != null && _selectionService.ActiveMode != MapSelectionMode.None)
                {
                    _selectionService.ClearMode();
                }
                ClearSurveyModes();
            }

            _editToolService.ToggleMode(mode);
        }

        private void HandleDeleteSelectedFeatures()
        {
            if (_editSessionService == null || !_editSessionService.IsEditing || _editToolService == null)
            {
                return;
            }

            int total;
            Dictionary<IFeatureLayer, List<int>> targets = _editToolService.GetSelectedEditableFeatures(out total);
            if (total == 0)
            {
                MessageHelper.Info(this, "Vui lòng chọn ít nhất một đối tượng trên lớp đang biên tập để xóa.", "Xóa đối tượng");
                return;
            }

            string prompt = total == 1
                ? "Bạn có chắc muốn xóa đối tượng đã chọn không?"
                : string.Format("Bạn có chắc muốn xóa {0} đối tượng đã chọn không?", total);
            if (MessageHelper.Ask(this, prompt, "Xóa đối tượng", MessageBoxButtons.YesNo) != DialogResult.Yes)
            {
                return;
            }

            EditOperationResult res = _editToolService.DeleteSelectedFeatures(targets);
            if (!res.Success)
            {
                MessageHelper.Error(this, res.Message, "Xóa đối tượng");
            }
        }

        private void OpenGeometryOperationsForm()
        {
            if (_geometryOpsForm != null && !_geometryOpsForm.IsDisposed)
            {
                _geometryOpsForm.RefreshLayerOptions(preserveSelection: true);
                BringWindowToFront(_geometryOpsForm);
                return;
            }

            if (!EnsureHasQueryableLayer("Phép toán hình học")) return;

            _geometryOpsForm = new FrmGeometryOperations(
                this.axMapControl1,
                _drawGraphicsService,
                _editSessionService,
                BeginDrawCutLineForGeometryOps,
                OnGeometryOpsLayerAdded,
                msg => this.slMessage.Text = msg);
            _geometryOpsForm.FormClosed += (s, e) => _geometryOpsForm = null;
            _geometryOpsForm.Show(this);
        }

        private void BeginDrawCutLineForGeometryOps()
        {
            if (_editToolService == null) return;
            if (!EnsureMapViewActiveForNavigation()) return;

            if (_navigationService != null && _navigationService.ActiveMode != MapNavigationMode.None)
            {
                _navigationService.ClearMode();
            }
            if (_selectionService != null && _selectionService.ActiveMode != MapSelectionMode.None)
            {
                _selectionService.ClearMode();
            }
            ClearSurveyModes();

            _editToolService.SetMode(MapEditToolMode.DrawCutLine);
            this.Activate();
        }

        private void EditToolService_CutLineCompleted(object sender, IPolyline cutLine)
        {
            if (_geometryOpsForm != null && !_geometryOpsForm.IsDisposed)
            {
                _geometryOpsForm.SetCutLine(cutLine);
            }
            else
            {
                ArcComHelper.ReleaseComObject(cutLine);
            }
        }

        private void EditToolService_CutLineCancelled(object sender, EventArgs e)
        {
            if (_geometryOpsForm != null && !_geometryOpsForm.IsDisposed)
            {
                _geometryOpsForm.NotifyCutLineCancelled();
            }
        }

        private void OnGeometryOpsLayerAdded()
        {
            RefreshAfterTocLayerChange(redrawMap: true, updateStatusDetails: false);
            RefreshQueryFormsLayerList();
            MarkDirty();
        }

        private void PopulateTargetLayerCombo()
        {
            _updatingTargetLayerCombo = true;
            try
            {
                this.cboTargetLayer.Items.Clear();
                if (_editSessionService == null || !_editSessionService.IsEditing) return;

                int selectedIdx = -1;
                for (int i = 0; i < _editSessionService.EditableLayers.Count; i++)
                {
                    IFeatureLayer layer = _editSessionService.EditableLayers[i];
                    var item = new TargetLayerComboItem
                    {
                        Layer = layer,
                        Label = TocLayerService.GetLayerDisplayName(layer)
                    };
                    this.cboTargetLayer.Items.Add(item);
                    if (ReferenceEquals(layer, _editSessionService.TargetLayer))
                    {
                        selectedIdx = i;
                    }
                }

                if (selectedIdx >= 0)
                {
                    this.cboTargetLayer.SelectedIndex = selectedIdx;
                }
                else if (this.cboTargetLayer.Items.Count > 0)
                {
                    this.cboTargetLayer.SelectedIndex = 0;
                }
            }
            finally
            {
                _updatingTargetLayerCombo = false;
            }
        }

        private void UpdateEditSessionUI()
        {
            bool editing = _editSessionService != null && _editSessionService.IsEditing;
            bool canUndo = editing && _editSessionService.CanUndo;
            bool canRedo = editing && _editSessionService.CanRedo;

            this.mnuStartEdit.Enabled = !editing;
            this.tbStartEdit.Enabled = !editing;

            this.mnuSaveEdit.Enabled = editing;
            this.tbSaveEdit.Enabled = editing;
            this.mnuEndEdit.Enabled = editing;
            this.tbEndEdit.Enabled = editing;
            this.mnuStopEditNoSave.Enabled = editing;
            this.tbCancelEdit.Enabled = editing;

            this.mnuUndo.Enabled = canUndo;
            this.tbUndo.Enabled = canUndo;
            this.mnuRedo.Enabled = canRedo;
            this.tbRedo.Enabled = canRedo;

            this.cboTargetLayer.Enabled = editing;
            PopulateTargetLayerCombo();

            esriGeometryType targetType = editing && _editSessionService.TargetLayer != null
                ? EditSessionService.GetGeometryType(_editSessionService.TargetLayer)
                : esriGeometryType.esriGeometryNull;

            this.tbCreatePoint.Enabled = editing &&
                (targetType == esriGeometryType.esriGeometryPoint || targetType == esriGeometryType.esriGeometryMultipoint);
            this.tbCreateLine.Enabled = editing && targetType == esriGeometryType.esriGeometryPolyline;
            this.tbCreatePolygon.Enabled = editing && targetType == esriGeometryType.esriGeometryPolygon;

            this.tbSelectFeature.Enabled = editing;
            this.tbMove.Enabled = editing;
            this.tbEditVertex.Enabled = editing;
            this.tbDeleteFeature.Enabled = editing;
        }

        private void UpdateEditToolsUI()
        {
            MapEditToolMode mode = _editToolService != null ? _editToolService.ActiveMode : MapEditToolMode.None;

            this.tbCreatePoint.Checked = mode == MapEditToolMode.CreatePoint;
            this.tbCreateLine.Checked = mode == MapEditToolMode.CreateLine;
            this.tbCreatePolygon.Checked = mode == MapEditToolMode.CreatePolygon;
            this.tbSelectFeature.Checked = mode == MapEditToolMode.SelectFeature;
            this.tbMove.Checked = mode == MapEditToolMode.MoveFeature;
            this.tbEditVertex.Checked = mode == MapEditToolMode.EditVertex;

            switch (mode)
            {
                case MapEditToolMode.CreatePoint:
                    this.slMessage.Text = "Tạo điểm: nhấp lên bản đồ để thêm đối tượng điểm mới (Esc để tắt)";
                    break;
                case MapEditToolMode.CreateLine:
                    this.slMessage.Text = "Tạo đường: nhấp các điểm; nhấp đúp hoặc nhấp phải để hoàn tất (Esc để hủy)";
                    break;
                case MapEditToolMode.CreatePolygon:
                    this.slMessage.Text = "Tạo vùng: nhấp các đỉnh; nhấp đúp hoặc nhấp phải để hoàn tất (Esc để hủy)";
                    break;
                case MapEditToolMode.SelectFeature:
                    this.slMessage.Text = "Chọn đối tượng biên tập: nhấp hoặc kéo khung (giữ Shift để chọn thêm, Esc để tắt)";
                    break;
                case MapEditToolMode.MoveFeature:
                    this.slMessage.Text = "Di chuyển đối tượng: kéo thả trên bản đồ để dịch chuyển đối tượng đang chọn (Esc để tắt)";
                    break;
                case MapEditToolMode.EditVertex:
                    this.slMessage.Text = "Sửa đỉnh: kéo đỉnh để di chuyển, nhấp đúp cạnh để thêm đỉnh, nhấp phải đỉnh để xóa (Esc để tắt)";
                    break;
                case MapEditToolMode.DrawCutLine:
                    this.slMessage.Text = "Vẽ đường cắt: nhấp các điểm trên bản đồ; nhấp đúp hoặc nhấp phải để kết thúc (Esc để hủy)";
                    break;
            }
        }
    }
}
