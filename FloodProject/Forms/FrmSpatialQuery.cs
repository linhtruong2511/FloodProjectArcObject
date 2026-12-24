using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using ESRI.ArcGIS.Carto;
using ESRI.ArcGIS.Controls;
using ESRI.ArcGIS.Geodatabase;
using FloodProject.Services;
using FloodProject.Utils;

namespace FloodProject.Forms
{
    /// <summary>
    /// Hộp thoại truy vấn theo quan hệ không gian (UC06.2 / NT-27)
    /// và truy vấn kết hợp thuộc tính + không gian (UC06.2 / NT-28).
    /// </summary>
    public partial class FrmSpatialQuery : Form
    {
        private static readonly Color SuccessColor = Color.FromArgb(46, 125, 50);
        private static readonly Color ErrorColor = Color.FromArgb(198, 40, 40);
        private static readonly Color InfoColor = Color.FromArgb(66, 66, 66);

        private readonly AxMapControl _mapControl;
        private readonly bool _isCombined;
        private readonly Action<QueryExecutionResult> _onSelectionUpdated;
        private readonly Action<IFeatureLayer, List<int>, string> _onShowResults;
        private readonly ToolTip _toolTip = new ToolTip();

        private CheckBox _chkUseSelectedSource;
        private Button _btnResults;
        private bool _suppressLayerChange;
        private QueryLayerOption _targetLayerOption;
        private QueryLayerOption _sourceLayerOption;
        private QueryExecutionResult _lastResult;

        public FrmSpatialQuery()
        {
            InitializeComponent();
        }

        public FrmSpatialQuery(
            bool isCombined,
            AxMapControl mapControl,
            IFeatureLayer initialTargetLayer = null,
            Action<QueryExecutionResult> onSelectionUpdated = null,
            Action<IFeatureLayer, List<int>, string> onShowResults = null)
            : this()
        {
            _isCombined = isCombined;
            _mapControl = mapControl;
            _onSelectionUpdated = onSelectionUpdated;
            _onShowResults = onShowResults;

            InitializeFormLayoutAndState();
            WireEvents();
            RefreshLayerList(initialTargetLayer);
        }

        public static FrmSpatialQuery Create(
            bool isCombined,
            AxMapControl mapControl,
            IFeatureLayer initialTargetLayer = null,
            Action<QueryExecutionResult> onSelectionUpdated = null,
            Action<IFeatureLayer, List<int>, string> onShowResults = null)
        {
            return new FrmSpatialQuery(
                isCombined,
                mapControl,
                initialTargetLayer,
                onSelectionUpdated,
                onShowResults);
        }

        public bool IsCombinedMode
        {
            get { return _isCombined; }
        }

        public void RefreshLayerList(IFeatureLayer preferredTarget = null)
        {
            _suppressLayerChange = true;
            try
            {
                IFeatureLayer keepTarget = preferredTarget ?? (_targetLayerOption != null ? _targetLayerOption.Layer : null);
                IFeatureLayer keepSource = _sourceLayerOption != null ? _sourceLayerOption.Layer : null;

                List<QueryLayerOption> layers = QueryService.GetQueryableLayers(_mapControl != null ? _mapControl.Map : null);

                this.cboTarget.Items.Clear();
                this.cboSource.Items.Clear();

                int targetIdx = -1;
                int sourceIdx = -1;

                for (int i = 0; i < layers.Count; i++)
                {
                    this.cboTarget.Items.Add(layers[i]);
                    this.cboSource.Items.Add(layers[i]);

                    if (keepTarget != null && ReferenceEquals(layers[i].Layer, keepTarget))
                    {
                        targetIdx = i;
                    }
                    if (keepSource != null && ReferenceEquals(layers[i].Layer, keepSource))
                    {
                        sourceIdx = i;
                    }
                }

                if (targetIdx < 0 && layers.Count > 0) targetIdx = 0;
                if (sourceIdx < 0 && layers.Count > 0) sourceIdx = layers.Count > 1 && targetIdx == 0 ? 1 : 0;

                if (targetIdx >= 0) this.cboTarget.SelectedIndex = targetIdx;
                if (sourceIdx >= 0) this.cboSource.SelectedIndex = sourceIdx;
            }
            finally
            {
                _suppressLayerChange = false;
            }

            OnTargetOrSourceChanged();
        }

        public void NotifySelectionChanged()
        {
            UpdateSourceSelectionOption();
        }

        private void InitializeFormLayoutAndState()
        {
            this.FormClosed += (s, e) => _toolTip.Dispose();

            this.Text = _isCombined
                ? "Truy vấn kết hợp (thuộc tính + vị trí)"
                : "Truy vấn theo vị trí";

            // Xóa dữ liệu minh họa từ Designer.
            this.cboTarget.Items.Clear();
            this.cboSource.Items.Clear();
            this.txtExpression.Clear();
            this.cboRelation.SelectedIndex = 0; // Mặc định: Giao nhau
            this.cboMode.SelectedIndex = 0;     // Mặc định: Chọn mới

            // Thêm tùy chọn dùng tập đang chọn của lớp nguồn ngay dưới bảng chọn tham số không gian.
            this._chkUseSelectedSource = new CheckBox
            {
                Text = "Chỉ dùng đối tượng đang chọn của lớp nguồn",
                AutoSize = true,
                Dock = DockStyle.Bottom,
                Padding = new Padding(12, 2, 8, 4),
                Enabled = false,
                Checked = false
            };
            this.grpLocation.Controls.Add(this._chkUseSelectedSource);
            this.grpLocation.Height += 24;
            this.ClientSize = new Size(this.ClientSize.Width, this.ClientSize.Height + 24);

            // Thêm nút "Bảng kết quả…" bên cạnh nút Xuất kết quả.
            this._btnResults = new Button
            {
                Size = new Size(116, 28),
                Text = "Bảng kết quả…",
                UseVisualStyleBackColor = true,
                TabIndex = 0
            };
            this.pnlBtnL.Controls.Clear();
            this.pnlBtnL.Size = new Size(270, 27);
            this.pnlBtnL.Controls.Add(this._btnResults);
            this.pnlBtnL.Controls.Add(this.btnExport);

            this.btnExport.Enabled = false;
            _toolTip.SetToolTip(this.btnExport, "Xuất kết quả truy vấn ra CSV (UTF-8) / Excel (.xlsx)");
            _toolTip.SetToolTip(this._btnResults, "Xem bảng thuộc tính của các đối tượng đang chọn ở lớp đích");

            if (!_isCombined)
            {
                int attrHeight = this.grpAttributes.Height;
                this.grpAttributes.Visible = false;
                this.ClientSize = new Size(this.ClientSize.Width, this.ClientSize.Height - attrHeight);
            }

            UpdateDistanceEnabled();
            SetResultStatus("Sẵn sàng.", InfoColor);
        }

        private void WireEvents()
        {
            this.cboTarget.SelectedIndexChanged += (s, e) =>
            {
                if (!_suppressLayerChange) OnTargetOrSourceChanged();
            };

            this.cboSource.SelectedIndexChanged += (s, e) =>
            {
                if (!_suppressLayerChange) OnTargetOrSourceChanged();
            };

            this.cboRelation.SelectedIndexChanged += (s, e) => UpdateDistanceEnabled();
            this.btnBuildExpression.Click += (s, e) => OpenExpressionBuilder();
            this.btnApply.Click += (s, e) => ExecuteQuery();
            this._btnResults.Click += (s, e) => OpenQueryResults();
            this.btnExport.Click += (s, e) => ExportSelectedResults();
            this.btnClose.Click += (s, e) => this.Close();
        }

        private void OnTargetOrSourceChanged()
        {
            _targetLayerOption = this.cboTarget.SelectedItem as QueryLayerOption;
            _sourceLayerOption = this.cboSource.SelectedItem as QueryLayerOption;
            _lastResult = null;

            bool hasBoth = _targetLayerOption != null
                && _sourceLayerOption != null
                && AttributeTableService.IsValidLayer(_targetLayerOption.Layer)
                && AttributeTableService.IsValidLayer(_sourceLayerOption.Layer);

            this.btnApply.Enabled = hasBoth;
            this.btnBuildExpression.Enabled = _targetLayerOption != null && AttributeTableService.IsValidLayer(_targetLayerOption.Layer);
            this._btnResults.Enabled = _targetLayerOption != null && AttributeTableService.IsValidLayer(_targetLayerOption.Layer);
            this.btnExport.Enabled = _targetLayerOption != null && AttributeTableService.IsValidLayer(_targetLayerOption.Layer);

            UpdateSourceSelectionOption();

            if (!hasBoth)
            {
                SetResultStatus(QueryService.NoQueryableLayerMessage, ErrorColor);
            }
            else if (string.IsNullOrWhiteSpace(this.lblResult.Text) || this.lblResult.Text == QueryService.NoQueryableLayerMessage)
            {
                SetResultStatus("Sẵn sàng.", InfoColor);
            }
        }

        private void UpdateSourceSelectionOption()
        {
            if (_chkUseSelectedSource == null) return;

            if (_sourceLayerOption == null || !AttributeTableService.IsValidLayer(_sourceLayerOption.Layer))
            {
                _chkUseSelectedSource.Text = "Chỉ dùng đối tượng đang chọn của lớp nguồn";
                _chkUseSelectedSource.Checked = false;
                _chkUseSelectedSource.Enabled = false;
                return;
            }

            int selCount = AttributeTableService.GetSelectedCount(_sourceLayerOption.Layer);
            if (selCount > 0)
            {
                bool wasDisabled = !_chkUseSelectedSource.Enabled;
                _chkUseSelectedSource.Text = string.Format(
                    CultureInfo.GetCultureInfo("vi-VN"),
                    "Chỉ dùng đối tượng đang chọn của lớp nguồn ({0:N0})",
                    selCount);
                _chkUseSelectedSource.Enabled = true;
                if (wasDisabled)
                {
                    _chkUseSelectedSource.Checked = true;
                }
            }
            else
            {
                _chkUseSelectedSource.Text = "Chỉ dùng đối tượng đang chọn của lớp nguồn (0)";
                _chkUseSelectedSource.Checked = false;
                _chkUseSelectedSource.Enabled = false;
            }
        }

        private void UpdateDistanceEnabled()
        {
            bool isDistance = QueryService.MapSpatialRelation(this.cboRelation.SelectedIndex) == SpatialQueryRelation.WithinDistance;
            this.lbl_numD.Enabled = isDistance;
            this.numD.Enabled = isDistance;
        }

        private void OpenExpressionBuilder()
        {
            if (_targetLayerOption == null || !AttributeTableService.IsValidLayer(_targetLayerOption.Layer))
            {
                MessageHelper.Warn(this, QueryService.MissingTargetLayerError, "Trình tạo biểu thức");
                return;
            }

            using (var builder = FrmAttributeQuery.CreateExpressionBuilder(
                       _mapControl,
                       _targetLayerOption.Layer,
                       this.txtExpression.Text))
            {
                if (builder.ShowDialog(this) == DialogResult.OK)
                {
                    this.txtExpression.Text = builder.Expression;
                }
            }
        }

        private void ExecuteQuery()
        {
            if (_targetLayerOption == null || _sourceLayerOption == null)
            {
                MessageHelper.Warn(this, QueryService.NoQueryableLayerMessage, this.Text);
                return;
            }

            SpatialQueryRelation relation = QueryService.MapSpatialRelation(this.cboRelation.SelectedIndex);
            double distanceMeters = (double)this.numD.Value;
            bool useSelectedSource = _chkUseSelectedSource.Enabled && _chkUseSelectedSource.Checked;
            string whereClause = _isCombined ? this.txtExpression.Text : string.Empty;
            esriSelectionResultEnum mode = QueryService.MapSelectionMode(this.cboMode.SelectedIndex);
            IActiveView activeView = _mapControl != null ? _mapControl.ActiveView : null;

            System.Windows.Forms.Cursor prev = this.Cursor;
            this.Cursor = Cursors.WaitCursor;
            try
            {
                QueryExecutionResult result;
                string errorMessage;
                if (!QueryService.ExecuteSpatialQuery(
                        _targetLayerOption.Layer,
                        _sourceLayerOption.Layer,
                        relation,
                        distanceMeters,
                        useSelectedSource,
                        whereClause,
                        mode,
                        activeView,
                        out result,
                        out errorMessage))
                {
                    SetResultStatus("Truy vấn thất bại.", ErrorColor);
                    MessageHelper.Error(this, errorMessage, this.Text);
                    return;
                }

                _lastResult = result;
                SetResultStatus(
                    result.SummaryText,
                    result.SelectedCount > 0 ? SuccessColor : InfoColor);

                if (_onSelectionUpdated != null)
                {
                    _onSelectionUpdated(result);
                }
            }
            finally
            {
                this.Cursor = prev;
            }
        }

        private void OpenQueryResults()
        {
            if (_targetLayerOption == null || _targetLayerOption.Layer == null)
            {
                MessageHelper.Info(this, QueryService.MissingTargetLayerError, "Bảng kết quả");
                return;
            }

            List<int> oids = AttributeTableService.GetSelectedOids(_targetLayerOption.Layer);
            if (oids.Count == 0)
            {
                MessageHelper.Info(
                    this,
                    "Lớp \"" + _targetLayerOption.DisplayName + "\" chưa có đối tượng nào đang được chọn.",
                    "Bảng kết quả");
                return;
            }

            string desc = _lastResult != null && ReferenceEquals(_lastResult.TargetLayer, _targetLayerOption.Layer)
                ? _lastResult.Description
                : "Tập đang chọn";

            if (_onShowResults != null)
            {
                _onShowResults(_targetLayerOption.Layer, oids, desc);
                return;
            }

            using (var dlg = new FrmQueryResult(_targetLayerOption.Layer, _mapControl, oids, desc))
            {
                dlg.ShowDialog(this);
            }
        }

        private void ExportSelectedResults()
        {
            if (_targetLayerOption == null || !AttributeTableService.IsValidLayer(_targetLayerOption.Layer))
            {
                MessageHelper.Info(this, QueryService.MissingTargetLayerError, "Xuất kết quả");
                return;
            }

            List<int> oids = AttributeTableService.GetSelectedOids(_targetLayerOption.Layer);
            if (oids.Count == 0)
            {
                MessageHelper.Info(
                    this,
                    "Lớp \"" + _targetLayerOption.DisplayName + "\" chưa có đối tượng nào đang được chọn.",
                    "Xuất kết quả");
                return;
            }

            string desc = _lastResult != null && ReferenceEquals(_lastResult.TargetLayer, _targetLayerOption.Layer)
                ? _lastResult.Description
                : "Tập đang chọn";

            TableExportSource source = TableExportSource.FromQueryResult(_targetLayerOption.Layer, oids, desc);
            FrmExportTable.ShowExportDialog(this, source);
        }

        private void SetResultStatus(string text, Color color)
        {
            this.lblResult.Text = text ?? string.Empty;
            this.lblResult.ForeColor = color;
        }
    }
}
