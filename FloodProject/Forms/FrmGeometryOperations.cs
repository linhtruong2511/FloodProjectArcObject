using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
using ESRI.ArcGIS.Carto;
using ESRI.ArcGIS.Controls;
using ESRI.ArcGIS.Geometry;
using FloodProject.Services;
using FloodProject.Utils;

namespace FloodProject.Forms
{
    public partial class FrmGeometryOperations : Form
    {
        private sealed class SameLayerPlaceholder
        {
            public override string ToString()
            {
                return "(dùng các đối tượng đang chọn trên lớp A)";
            }
        }

        private readonly AxMapControl _mapControl;
        private readonly DrawGraphicsService _drawGraphicsService;
        private readonly EditSessionService _editSessionService;
        private readonly Action _onRequestDrawCutLine;
        private readonly Action _onLayerAdded;
        private readonly Action<string> _onStatusMessage;

        private IPolyline _cutLine;
        private bool _updatingUi;
        private bool _userEditedOutputName;

        public FrmGeometryOperations()
        {
            InitializeComponent();
        }

        public FrmGeometryOperations(
            AxMapControl mapControl,
            DrawGraphicsService drawGraphicsService,
            EditSessionService editSessionService,
            Action onRequestDrawCutLine,
            Action onLayerAdded,
            Action<string> onStatusMessage)
        {
            InitializeComponent();

            _mapControl = mapControl;
            _drawGraphicsService = drawGraphicsService;
            _editSessionService = editSessionService;
            _onRequestDrawCutLine = onRequestDrawCutLine;
            _onLayerAdded = onLayerAdded;
            _onStatusMessage = onStatusMessage;

            InitializeBehavior();
        }

        private void InitializeBehavior()
        {
            this.cboOperation.SelectedIndex = 0;
            this.txtClipLine.Text = "(chưa vẽ)";
            this.rdoNewLayer.Checked = true;

            this.cboOperation.SelectedIndexChanged += (s, e) =>
            {
                UpdateOperationControls();
                UpdateDefaultOutputName(force: false);
            };
            this.cboA.SelectedIndexChanged += (s, e) =>
            {
                UpdateSelectionHint();
                UpdateDefaultOutputName(force: false);
            };
            this.cboB.SelectedIndexChanged += (s, e) => UpdateSelectionHint();
            this.rdoGraphics.CheckedChanged += (s, e) => UpdateSaveModeControls();
            this.rdoNewLayer.CheckedChanged += (s, e) => UpdateSaveModeControls();
            this.numBuffer.ValueChanged += (s, e) => UpdateDefaultOutputName(force: false);
            this.txtNewLayer.TextChanged += (s, e) =>
            {
                if (!_updatingUi) _userEditedOutputName = true;
            };

            this.btnDrawClipLine.Click += BtnDrawClipLine_Click;
            this.btnOk.Click += BtnOk_Click;
            this.btnCancel.Click += (s, e) => this.Close();
            this.FormClosed += (s, e) => ReleaseCutLine();

            RefreshLayerOptions(preserveSelection: false);
            UpdateOperationControls();
            UpdateSaveModeControls();
            UpdateDefaultOutputName(force: true);
        }

        public void RefreshLayerOptions(bool preserveSelection = true)
        {
            if (_mapControl == null || _mapControl.Map == null) return;

            IFeatureLayer prevA = preserveSelection ? (this.cboA.SelectedItem as GeometryLayerOption)?.Layer : null;
            IFeatureLayer prevB = preserveSelection ? (this.cboB.SelectedItem as GeometryLayerOption)?.Layer : null;

            List<GeometryLayerOption> options = GeometryOperationService.GetLayerOptions(_mapControl.Map);

            _updatingUi = true;
            try
            {
                this.cboA.Items.Clear();
                this.cboB.Items.Clear();

                this.cboB.Items.Add(new SameLayerPlaceholder());

                int idxA = -1;
                int idxB = 0;
                int firstSelectedIdx = -1;

                for (int i = 0; i < options.Count; i++)
                {
                    GeometryLayerOption opt = options[i];
                    this.cboA.Items.Add(opt);
                    this.cboB.Items.Add(opt);

                    if (firstSelectedIdx < 0 && opt.SelectedCount > 0)
                    {
                        firstSelectedIdx = i;
                    }
                    if (prevA != null && ReferenceEquals(opt.Layer, prevA))
                    {
                        idxA = i;
                    }
                    if (prevB != null && ReferenceEquals(opt.Layer, prevB))
                    {
                        idxB = i + 1;
                    }
                }

                if (idxA < 0)
                {
                    idxA = firstSelectedIdx >= 0 ? firstSelectedIdx : (this.cboA.Items.Count > 0 ? 0 : -1);
                }

                if (idxA >= 0 && idxA < this.cboA.Items.Count)
                {
                    this.cboA.SelectedIndex = idxA;
                }
                if (idxB >= 0 && idxB < this.cboB.Items.Count)
                {
                    this.cboB.SelectedIndex = idxB;
                }
            }
            finally
            {
                _updatingUi = false;
            }

            UpdateSelectionHint();
            UpdateDefaultOutputName(force: false);
        }

        public void SetCutLine(IPolyline cutLine)
        {
            ReleaseCutLine();
            _cutLine = cutLine;

            if (_cutLine != null && !_cutLine.IsEmpty)
            {
                var pc = _cutLine as IPointCollection;
                int vertexCount = pc != null ? pc.PointCount : 2;
                this.txtClipLine.Text = string.Format("Đã vẽ ({0} đỉnh)", vertexCount);
            }
            else
            {
                this.txtClipLine.Text = "(chưa vẽ)";
            }

            if (this.WindowState == FormWindowState.Minimized)
            {
                this.WindowState = FormWindowState.Normal;
            }
            this.BringToFront();
            this.Activate();
        }

        public void NotifyCutLineCancelled()
        {
            if (this.WindowState == FormWindowState.Minimized)
            {
                this.WindowState = FormWindowState.Normal;
            }
            this.BringToFront();
        }

        private GeometryOperationType CurrentOperation
        {
            get
            {
                int idx = this.cboOperation.SelectedIndex;
                if (idx < 0 || idx > 4) return GeometryOperationType.Buffer;
                return (GeometryOperationType)idx;
            }
        }

        private void UpdateOperationControls()
        {
            GeometryOperationType op = CurrentOperation;
            bool needB = op == GeometryOperationType.Intersect ||
                         op == GeometryOperationType.Union ||
                         op == GeometryOperationType.Difference;
            bool isBuffer = op == GeometryOperationType.Buffer;
            bool isCut = op == GeometryOperationType.Cut;

            this.cboB.Enabled = needB;
            this.lbl_cboB.Enabled = needB;

            this.numBuffer.Enabled = isBuffer;
            this.lbl_numBuffer.Enabled = isBuffer;

            this.txtClipLine.Enabled = isCut;
            this.btnDrawClipLine.Enabled = isCut;
            this.lbl_txtClipLineFlow.Enabled = isCut;

            UpdateSelectionHint();
        }

        private void UpdateSaveModeControls()
        {
            bool saveNewLayer = this.rdoNewLayer.Checked;
            this.txtNewLayer.Enabled = saveNewLayer;
            this.lbl_txtNewLayer.Enabled = saveNewLayer;
        }

        private void UpdateSelectionHint()
        {
            var optA = this.cboA.SelectedItem as GeometryLayerOption;
            var optB = this.cboB.SelectedItem as GeometryLayerOption;
            int countA = optA != null ? optA.SelectedCount : 0;
            int countB = optB != null ? optB.SelectedCount : 0;

            GeometryOperationType op = CurrentOperation;
            switch (op)
            {
                case GeometryOperationType.Buffer:
                    this.lblSelectedCount.Text = countA > 0
                        ? string.Format("Lớp A đang chọn {0} đối tượng. Kết quả Buffer tạo vùng đệm theo khoảng cách (mét).", countA)
                        : "Chưa chọn đối tượng nào ở lớp A. Hãy chọn ít nhất 1 đối tượng trên bản đồ.";
                    break;

                case GeometryOperationType.Cut:
                    this.lblSelectedCount.Text = countA > 0
                        ? string.Format("Lớp A đang chọn {0} đối tượng. Nhấn \"Vẽ đường cắt\" để vẽ tuyến cắt trên bản đồ.", countA)
                        : "Chưa chọn đối tượng đường/vùng nào ở lớp A để cắt.";
                    break;

                default:
                    if (optB != null && (optA == null || !ReferenceEquals(optA.Layer, optB.Layer)))
                    {
                        this.lblSelectedCount.Text = string.Format(
                            "Đang chọn: A = {0}, B = {1} ({2} thực hiện trên hai tập đối tượng).",
                            countA, countB, op);
                    }
                    else
                    {
                        this.lblSelectedCount.Text = string.Format(
                            "Đang chọn {0} đối tượng trên lớp A ({1} cần ít nhất 2 đối tượng).",
                            countA, op);
                    }
                    break;
            }
        }

        private void UpdateDefaultOutputName(bool force)
        {
            if (_userEditedOutputName && !force) return;

            var optA = this.cboA.SelectedItem as GeometryLayerOption;
            string layerPart = optA != null ? GeometryOperationService.SanitizeLayerName(optA.DisplayName, true) : "KetQua";
            if (string.IsNullOrEmpty(layerPart)) layerPart = "KetQua";

            string suffix;
            switch (CurrentOperation)
            {
                case GeometryOperationType.Buffer:
                    suffix = string.Format("Buffer_{0:0}m", this.numBuffer.Value);
                    break;
                case GeometryOperationType.Intersect:
                    suffix = "Intersect";
                    break;
                case GeometryOperationType.Union:
                    suffix = "Union";
                    break;
                case GeometryOperationType.Difference:
                    suffix = "Difference";
                    break;
                case GeometryOperationType.Cut:
                    suffix = "Cut";
                    break;
                default:
                    suffix = "Result";
                    break;
            }

            _updatingUi = true;
            try
            {
                this.txtNewLayer.Text = string.Format("{0}_{1}", layerPart, suffix);
            }
            finally
            {
                _updatingUi = false;
            }
        }

        private void BtnDrawClipLine_Click(object sender, EventArgs e)
        {
            if (_onRequestDrawCutLine == null) return;
            _onRequestDrawCutLine();
        }

        private void BtnOk_Click(object sender, EventArgs e)
        {
            var optA = this.cboA.SelectedItem as GeometryLayerOption;
            if (optA == null || optA.Layer == null)
            {
                MessageHelper.Warn(this, "Vui lòng chọn lớp đối tượng A.", "Phép toán hình học");
                return;
            }

            GeometryOperationType op = CurrentOperation;
            var optB = (op == GeometryOperationType.Intersect ||
                        op == GeometryOperationType.Union ||
                        op == GeometryOperationType.Difference)
                ? this.cboB.SelectedItem as GeometryLayerOption
                : null;

            double bufferMeters = (double)this.numBuffer.Value;
            if (op == GeometryOperationType.Buffer && bufferMeters <= 0)
            {
                MessageHelper.Warn(this, "Khoảng cách đệm (Buffer) phải lớn hơn 0.", "Phép toán hình học");
                return;
            }

            if (op == GeometryOperationType.Cut && (_cutLine == null || _cutLine.IsEmpty))
            {
                MessageHelper.Warn(this, "Vui lòng nhấn \"Vẽ đường cắt\" để vẽ đường cắt trên bản đồ trước.", "Phép toán hình học");
                return;
            }

            bool saveToNewLayer = this.rdoNewLayer.Checked;
            string rawNewName = this.txtNewLayer.Text.Trim();
            if (saveToNewLayer && string.IsNullOrEmpty(rawNewName))
            {
                MessageHelper.Warn(this, "Vui lòng nhập tên lớp mới.", "Phép toán hình học");
                this.txtNewLayer.Focus();
                return;
            }

            Cursor prev = this.Cursor;
            this.Cursor = Cursors.WaitCursor;
            GeometryOperationResult opResult = null;
            try
            {
                opResult = GeometryOperationService.Execute(
                    op,
                    optA.Layer,
                    optB != null ? optB.Layer : null,
                    bufferMeters,
                    _cutLine,
                    _mapControl != null && _mapControl.Map != null ? _mapControl.Map.SpatialReference : null);

                if (!opResult.Success)
                {
                    MessageHelper.Warn(this, opResult.ErrorMessage, "Phép toán hình học");
                    return;
                }

                if (!saveToNewLayer)
                {
                    string labelPrefix = string.Format("{0} ({1})", op, optA.DisplayName);
                    int drawn = GeometryOperationService.DrawResultAsGraphics(
                        _drawGraphicsService,
                        op,
                        opResult,
                        labelPrefix);

                    string msg = opResult.SummaryMessage +
                                 string.Format(" Đã hiển thị {0} đồ họa tạm thời trên bản đồ.", drawn);
                    RaiseStatus(msg);
                    MessageHelper.Info(this, msg, "Phép toán hình học");
                    return;
                }

                string containerPath;
                bool isFileGdb;
                bool isEditing = _editSessionService != null && _editSessionService.IsEditing;
                if (!GeometryOperationService.TryGetDefaultOutputLocation(optA.Layer, isEditing, out containerPath, out isFileGdb))
                {
                    using (var sfd = new SaveFileDialog())
                    {
                        sfd.Title = "Chọn nơi lưu lớp kết quả (Shapefile)";
                        sfd.Filter = "Shapefile (*.shp)|*.shp";
                        sfd.DefaultExt = "shp";
                        sfd.AddExtension = true;
                        sfd.FileName = GeometryOperationService.SanitizeLayerName(rawNewName, true) + ".shp";
                        if (sfd.ShowDialog(this) != DialogResult.OK)
                        {
                            return;
                        }

                        containerPath = System.IO.Path.GetDirectoryName(sfd.FileName);
                        rawNewName = System.IO.Path.GetFileNameWithoutExtension(sfd.FileName);
                        isFileGdb = false;
                    }
                }

                IFeatureLayer createdLayer;
                string saveError;
                if (!GeometryOperationService.SaveResultToNewLayer(
                        containerPath,
                        isFileGdb,
                        rawNewName,
                        op,
                        optA.DisplayName,
                        opResult,
                        _mapControl != null ? _mapControl.Map : null,
                        out createdLayer,
                        out saveError))
                {
                    MessageHelper.Error(this, saveError, "Phép toán hình học");
                    return;
                }

                if (_onLayerAdded != null) _onLayerAdded();

                string doneMsg = string.Format(
                    "{0}\nĐã lưu lớp mới \"{1}\" và thêm vào bản đồ.",
                    opResult.SummaryMessage,
                    createdLayer != null ? createdLayer.Name : rawNewName);
                RaiseStatus(doneMsg.Replace('\n', ' '));
                MessageHelper.Info(this, doneMsg, "Phép toán hình học");
                RefreshLayerOptions(preserveSelection: true);
            }
            finally
            {
                if (opResult != null) opResult.ReleaseGeometries();
                this.Cursor = prev;
            }
        }

        private void RaiseStatus(string message)
        {
            if (_onStatusMessage != null && !string.IsNullOrEmpty(message))
            {
                _onStatusMessage(message);
            }
        }

        private void ReleaseCutLine()
        {
            if (_cutLine != null)
            {
                ArcComHelper.ReleaseComObject(_cutLine);
                _cutLine = null;
            }
        }
    }
}
