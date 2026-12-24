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
    /// Hộp thoại truy vấn theo thuộc tính (UC06.1 / NT-17).
    /// Đồng thời hỗ trợ chế độ Trình tạo biểu thức (Expression Builder) khi mở từ truy vấn kết hợp (NT-28).
    /// </summary>
    public partial class FrmAttributeQuery : Form
    {
        private static readonly Color SuccessColor = Color.FromArgb(46, 125, 50);
        private static readonly Color ErrorColor = Color.FromArgb(198, 40, 40);
        private static readonly Color InfoColor = Color.FromArgb(66, 66, 66);

        private readonly AxMapControl _mapControl;
        private readonly bool _builderOnly;
        private readonly IFeatureLayer _lockedLayer;
        private readonly Action<QueryExecutionResult> _onSelectionUpdated;
        private readonly Action<IFeatureLayer, List<int>, string> _onShowResults;
        private readonly ToolTip _toolTip = new ToolTip();

        private bool _suppressLayerChange;
        private QueryLayerOption _currentLayerOption;
        private QueryFieldOption _currentFieldOption;
        private QueryExecutionResult _lastResult;

        public FrmAttributeQuery()
        {
            InitializeComponent();
        }

        public FrmAttributeQuery(
            AxMapControl mapControl,
            IFeatureLayer initialLayer = null,
            Action<QueryExecutionResult> onSelectionUpdated = null,
            Action<IFeatureLayer, List<int>, string> onShowResults = null)
            : this()
        {
            _mapControl = mapControl;
            _builderOnly = false;
            _onSelectionUpdated = onSelectionUpdated;
            _onShowResults = onShowResults;

            InitializeFormState();
            WireEvents();
            RefreshLayerList(initialLayer);
        }

        private FrmAttributeQuery(
            AxMapControl mapControl,
            IFeatureLayer lockedLayer,
            string initialExpression)
            : this()
        {
            _mapControl = mapControl;
            _builderOnly = true;
            _lockedLayer = lockedLayer;

            InitializeFormState();
            WireEvents();

            this.Text = "Trình tạo biểu thức thuộc tính";
            this.cboMode.Enabled = false;
            this.lbl_cboMode.Enabled = false;
            this.btnResults.Visible = false;
            this.btnExport.Visible = false;
            this.btnApply.Text = "Đồng ý";

            RefreshLayerList(lockedLayer);
            this.cboLayer.Enabled = false;
            this.txtExpression.Text = initialExpression ?? string.Empty;
            this.txtExpression.SelectionStart = this.txtExpression.Text.Length;
            SetResultStatus("Nhập biểu thức điều kiện WHERE và nhấn \"Kiểm tra\" hoặc \"Đồng ý\".", InfoColor);
        }

        /// <summary>Mở hộp thoại ở chế độ trình tạo biểu thức (không áp dụng tập chọn trực tiếp lên bản đồ).</summary>
        public static FrmAttributeQuery CreateExpressionBuilder(
            AxMapControl mapControl,
            IFeatureLayer targetLayer,
            string initialExpression)
        {
            return new FrmAttributeQuery(mapControl, targetLayer, initialExpression);
        }

        public string Expression
        {
            get { return (this.txtExpression.Text ?? string.Empty).Trim(); }
        }

        public void RefreshLayerList(IFeatureLayer preferredLayer = null)
        {
            _suppressLayerChange = true;
            try
            {
                IFeatureLayer keepLayer = preferredLayer ?? (_currentLayerOption != null ? _currentLayerOption.Layer : null);
                if (_builderOnly && _lockedLayer != null)
                {
                    keepLayer = _lockedLayer;
                }

                this.cboLayer.Items.Clear();
                List<QueryLayerOption> layers = _builderOnly && _lockedLayer != null
                    ? BuildSingleLayerList(_lockedLayer)
                    : QueryService.GetQueryableLayers(_mapControl != null ? _mapControl.Map : null);

                int selectIndex = -1;
                for (int i = 0; i < layers.Count; i++)
                {
                    this.cboLayer.Items.Add(layers[i]);
                    if (keepLayer != null && ReferenceEquals(layers[i].Layer, keepLayer))
                    {
                        selectIndex = i;
                    }
                }

                if (selectIndex < 0 && layers.Count > 0)
                {
                    selectIndex = 0;
                }

                if (selectIndex >= 0)
                {
                    this.cboLayer.SelectedIndex = selectIndex;
                }
            }
            finally
            {
                _suppressLayerChange = false;
            }

            OnSelectedLayerChanged();
        }

        public void NotifySelectionChanged()
        {
            if (_builderOnly || _currentLayerOption == null || _currentLayerOption.Layer == null) return;
            UpdateLayerSelectionStatus();
        }

        private void InitializeFormState()
        {
            this.FormClosed += (s, e) => _toolTip.Dispose();

            // Xóa dữ liệu minh họa từ Designer.
            this.cboLayer.Items.Clear();
            this.lstFields.Items.Clear();
            this.lstValues.Items.Clear();
            this.txtExpression.Clear();
            this.cboMode.SelectedIndex = 0;

            this.btnExport.Enabled = false;
            _toolTip.SetToolTip(this.btnExport, "Xuất kết quả truy vấn ra CSV (UTF-8) / Excel (.xlsx)");
            _toolTip.SetToolTip(this.btnValidate, "Kiểm tra cú pháp biểu thức SQL");
            _toolTip.SetToolTip(this.btnDelete, "Xóa trắng biểu thức WHERE");
            _toolTip.SetToolTip(this.lstFields, "Nhấp đúp để chèn tên trường vào biểu thức");
            _toolTip.SetToolTip(this.lstValues, "Nhấp đúp để chèn giá trị vào biểu thức");

            SetResultStatus("Sẵn sàng.", InfoColor);
        }

        private void WireEvents()
        {
            this.cboLayer.SelectedIndexChanged += (s, e) =>
            {
                if (!_suppressLayerChange) OnSelectedLayerChanged();
            };

            this.lstFields.SelectedIndexChanged += (s, e) => OnSelectedFieldChanged();
            this.lstFields.DoubleClick += (s, e) => InsertSelectedField();

            this.btnGetValues.Click += (s, e) => LoadUniqueValues();
            this.lstValues.DoubleClick += (s, e) => InsertSelectedValue();

            this.btnOpEq.Click += (s, e) => InsertOperator(" = ");
            this.btnOpNe.Click += (s, e) => InsertOperator(" <> ");
            this.btnOpGt.Click += (s, e) => InsertOperator(" > ");
            this.btnOpGe.Click += (s, e) => InsertOperator(" >= ");
            this.btnOpLt.Click += (s, e) => InsertOperator(" < ");
            this.btnOpLe.Click += (s, e) => InsertOperator(" <= ");
            this.btnOpLike.Click += (s, e) => InsertOperator(" LIKE ");
            this.btnOpAnd.Click += (s, e) => InsertOperator(" AND ");
            this.btnOpOr.Click += (s, e) => InsertOperator(" OR ");
            this.btnOpNot.Click += (s, e) => InsertOperator("NOT ");
            this.btnOpIn.Click += (s, e) => InsertInOperator();
            this.btnOpNull.Click += (s, e) => InsertOperator(" IS NULL");

            this.btnValidate.Click += (s, e) => ValidateExpression();
            this.btnDelete.Click += (s, e) => ClearExpression();
            this.btnApply.Click += (s, e) => ApplyOrConfirm();
            this.btnResults.Click += (s, e) => OpenQueryResults();
            this.btnExport.Click += (s, e) => ExportSelectedResults();
            this.btnClose.Click += (s, e) => this.Close();
        }

        private static List<QueryLayerOption> BuildSingleLayerList(IFeatureLayer layer)
        {
            var list = new List<QueryLayerOption>();
            if (!AttributeTableService.IsValidLayer(layer)) return list;

            IFeatureClass fc = layer.FeatureClass;
            list.Add(new QueryLayerOption
            {
                Layer = layer,
                DisplayName = TocLayerService.GetLayerDisplayName(layer),
                HasOid = fc.HasOID,
                OidFieldName = fc.HasOID ? fc.OIDFieldName : null
            });
            return list;
        }

        private void OnSelectedLayerChanged()
        {
            _currentLayerOption = this.cboLayer.SelectedItem as QueryLayerOption;
            _currentFieldOption = null;
            _lastResult = null;

            this.lstFields.Items.Clear();
            this.lstValues.Items.Clear();

            bool hasLayer = _currentLayerOption != null && AttributeTableService.IsValidLayer(_currentLayerOption.Layer);
            this.btnValidate.Enabled = hasLayer;
            this.btnApply.Enabled = hasLayer;
            this.btnGetValues.Enabled = false;
            this.btnResults.Enabled = hasLayer && !_builderOnly;
            this.btnExport.Enabled = hasLayer && !_builderOnly;

            if (!hasLayer)
            {
                this.grpExpression.Text = "SELECT * FROM (chưa có lớp) WHERE";
                SetResultStatus(QueryService.NoQueryableLayerMessage, ErrorColor);
                return;
            }

            string layerName = TocLayerService.GetLayerDisplayName(_currentLayerOption.Layer);
            this.grpExpression.Text = "SELECT * FROM " + layerName + " WHERE";

            List<QueryFieldOption> fields = QueryService.GetLayerFields(_currentLayerOption.Layer);
            foreach (QueryFieldOption f in fields)
            {
                this.lstFields.Items.Add(f);
            }

            if (fields.Count > 0)
            {
                this.lstFields.SelectedIndex = 0;
            }

            if (!_builderOnly)
            {
                UpdateLayerSelectionStatus();
            }
        }

        private void OnSelectedFieldChanged()
        {
            _currentFieldOption = this.lstFields.SelectedItem as QueryFieldOption;
            this.lstValues.Items.Clear();
            this.btnGetValues.Enabled = _currentFieldOption != null && _currentLayerOption != null;
        }

        private void LoadUniqueValues()
        {
            if (_currentLayerOption == null || _currentFieldOption == null)
            {
                MessageHelper.Info(this, "Vui lòng chọn trường để lấy giá trị duy nhất.", "Truy vấn theo thuộc tính");
                return;
            }

            System.Windows.Forms.Cursor prev = this.Cursor;
            this.Cursor = Cursors.WaitCursor;
            try
            {
                List<UniqueValueItem> items;
                bool truncated;
                string errorMessage;
                if (!QueryService.GetUniqueValues(
                        _currentLayerOption.Layer,
                        _currentFieldOption.Name,
                        QueryService.DefaultMaxUniqueValues,
                        out items,
                        out truncated,
                        out errorMessage))
                {
                    MessageHelper.Error(this, errorMessage, "Lấy giá trị duy nhất");
                    return;
                }

                this.lstValues.BeginUpdate();
                this.lstValues.Items.Clear();
                foreach (UniqueValueItem item in items)
                {
                    this.lstValues.Items.Add(item);
                }
                this.lstValues.EndUpdate();

                if (truncated)
                {
                    SetResultStatus(
                        string.Format(
                            CultureInfo.GetCultureInfo("vi-VN"),
                            "Hiển thị {0:N0} giá trị duy nhất đầu tiên của trường {1}.",
                            QueryService.DefaultMaxUniqueValues,
                            _currentFieldOption.Name),
                        InfoColor);
                }
                else
                {
                    SetResultStatus(
                        string.Format(
                            CultureInfo.GetCultureInfo("vi-VN"),
                            "Đã tải {0:N0} giá trị duy nhất của trường {1}.",
                            items.Count,
                            _currentFieldOption.Name),
                        InfoColor);
                }
            }
            finally
            {
                this.Cursor = prev;
            }
        }

        private void InsertSelectedField()
        {
            var field = this.lstFields.SelectedItem as QueryFieldOption;
            if (field == null || _currentLayerOption == null) return;

            string identifier = QueryService.FormatFieldIdentifier(_currentLayerOption.Layer, field.Name);
            InsertTextAtCaret(identifier);
        }

        private void InsertSelectedValue()
        {
            var item = this.lstValues.SelectedItem as UniqueValueItem;
            if (item == null || _currentLayerOption == null) return;

            string literal = QueryService.FormatSqlLiteral(_currentLayerOption.Layer, _currentFieldOption, item);
            InsertTextAtCaret(literal);
        }

        private void InsertOperator(string opText)
        {
            InsertTextAtCaret(opText);
        }

        private void InsertInOperator()
        {
            int start = this.txtExpression.SelectionStart;
            int length = this.txtExpression.SelectionLength;
            string current = this.txtExpression.Text ?? string.Empty;

            const string token = " IN ()";
            this.txtExpression.Text = current.Remove(start, length).Insert(start, token);
            this.txtExpression.SelectionStart = start + token.Length - 1;
            this.txtExpression.SelectionLength = 0;
            this.txtExpression.Focus();
        }

        private void InsertTextAtCaret(string snippet)
        {
            if (string.IsNullOrEmpty(snippet)) return;

            int start = this.txtExpression.SelectionStart;
            int length = this.txtExpression.SelectionLength;
            string current = this.txtExpression.Text ?? string.Empty;

            // Thêm khoảng trắng nhẹ phía trước nếu cần cho dễ đọc
            string insertText = snippet;
            if (start > 0 && !char.IsWhiteSpace(current[start - 1]) && current[start - 1] != '(' && !char.IsWhiteSpace(snippet[0]))
            {
                insertText = " " + insertText;
            }

            this.txtExpression.Text = current.Remove(start, length).Insert(start, insertText);
            this.txtExpression.SelectionStart = start + insertText.Length;
            this.txtExpression.SelectionLength = 0;
            this.txtExpression.Focus();
        }

        private void ClearExpression()
        {
            this.txtExpression.Clear();
            this.txtExpression.Focus();
            SetResultStatus("Đã xóa biểu thức.", InfoColor);
        }

        private bool ValidateExpression(bool showSuccessPopup = true)
        {
            if (_currentLayerOption == null)
            {
                MessageHelper.Warn(this, QueryService.NoQueryableLayerMessage, "Kiểm tra biểu thức");
                return false;
            }

            string expr = Expression;
            if (_builderOnly && expr.Length == 0)
            {
                SetResultStatus("Biểu thức đang trống (không lọc thêm điều kiện thuộc tính).", InfoColor);
                if (showSuccessPopup)
                {
                    MessageHelper.Info(this, "Biểu thức đang trống.", "Kiểm tra biểu thức");
                }
                return true;
            }

            System.Windows.Forms.Cursor prev = this.Cursor;
            this.Cursor = Cursors.WaitCursor;
            try
            {
                int matchedCount;
                string errorMessage;
                if (!QueryService.ValidateWhereClause(_currentLayerOption.Layer, expr, out matchedCount, out errorMessage))
                {
                    SetResultStatus("Biểu thức không hợp lệ.", ErrorColor);
                    MessageHelper.Error(this, errorMessage, "Kiểm tra biểu thức");
                    return false;
                }

                var vi = CultureInfo.GetCultureInfo("vi-VN");
                string msg = string.Format(vi, "Biểu thức hợp lệ. Khớp {0:N0} đối tượng.", matchedCount);
                SetResultStatus(msg, SuccessColor);
                if (showSuccessPopup)
                {
                    MessageHelper.Info(this, msg, "Kiểm tra biểu thức");
                }
                return true;
            }
            finally
            {
                this.Cursor = prev;
            }
        }

        private void ApplyOrConfirm()
        {
            if (_builderOnly)
            {
                if (Expression.Length > 0 && !ValidateExpression(showSuccessPopup: false))
                {
                    return;
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
                return;
            }

            if (_currentLayerOption == null)
            {
                MessageHelper.Warn(this, QueryService.NoQueryableLayerMessage, "Truy vấn theo thuộc tính");
                return;
            }

            System.Windows.Forms.Cursor prev = this.Cursor;
            this.Cursor = Cursors.WaitCursor;
            try
            {
                esriSelectionResultEnum mode = QueryService.MapSelectionMode(this.cboMode.SelectedIndex);
                IActiveView activeView = _mapControl != null ? _mapControl.ActiveView : null;

                QueryExecutionResult result;
                string errorMessage;
                if (!QueryService.ExecuteAttributeQuery(
                        _currentLayerOption.Layer,
                        Expression,
                        mode,
                        activeView,
                        out result,
                        out errorMessage))
                {
                    SetResultStatus("Truy vấn thất bại.", ErrorColor);
                    MessageHelper.Error(this, errorMessage, "Truy vấn theo thuộc tính");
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
            if (_currentLayerOption == null || _currentLayerOption.Layer == null)
            {
                MessageHelper.Info(this, QueryService.NoQueryableLayerMessage, "Bảng kết quả");
                return;
            }

            List<int> oids = AttributeTableService.GetSelectedOids(_currentLayerOption.Layer);
            if (oids.Count == 0)
            {
                MessageHelper.Info(
                    this,
                    "Lớp \"" + _currentLayerOption.DisplayName + "\" chưa có đối tượng nào đang được chọn.",
                    "Bảng kết quả");
                return;
            }

            string desc = _lastResult != null && ReferenceEquals(_lastResult.TargetLayer, _currentLayerOption.Layer)
                ? _lastResult.Description
                : "Tập đang chọn";

            if (_onShowResults != null)
            {
                _onShowResults(_currentLayerOption.Layer, oids, desc);
                return;
            }

            using (var dlg = new FrmQueryResult(_currentLayerOption.Layer, _mapControl, oids, desc))
            {
                dlg.ShowDialog(this);
            }
        }

        private void ExportSelectedResults()
        {
            if (_currentLayerOption == null || !AttributeTableService.IsValidLayer(_currentLayerOption.Layer))
            {
                MessageHelper.Info(this, QueryService.NoQueryableLayerMessage, "Xuất kết quả");
                return;
            }

            List<int> oids = AttributeTableService.GetSelectedOids(_currentLayerOption.Layer);
            if (oids.Count == 0)
            {
                MessageHelper.Info(
                    this,
                    "Lớp \"" + _currentLayerOption.DisplayName + "\" chưa có đối tượng nào đang được chọn.",
                    "Xuất kết quả");
                return;
            }

            string desc = _lastResult != null && ReferenceEquals(_lastResult.TargetLayer, _currentLayerOption.Layer)
                ? _lastResult.Description
                : "Tập đang chọn";

            TableExportSource source = TableExportSource.FromQueryResult(_currentLayerOption.Layer, oids, desc);
            FrmExportTable.ShowExportDialog(this, source);
        }

        private void UpdateLayerSelectionStatus()
        {
            if (_currentLayerOption == null || !AttributeTableService.IsValidLayer(_currentLayerOption.Layer))
            {
                return;
            }

            int selected = AttributeTableService.GetSelectedCount(_currentLayerOption.Layer);
            int total = 0;
            try
            {
                total = _currentLayerOption.Layer.FeatureClass.FeatureCount(null);
            }
            catch
            {
                total = 0;
            }

            var vi = CultureInfo.GetCultureInfo("vi-VN");
            SetResultStatus(
                string.Format(vi, "Đang chọn {0:N0} / {1:N0} đối tượng", selected, total),
                selected > 0 ? SuccessColor : InfoColor);
        }

        private void SetResultStatus(string text, Color color)
        {
            this.lblResult.Text = text ?? string.Empty;
            this.lblResult.ForeColor = color;
        }
    }
}
