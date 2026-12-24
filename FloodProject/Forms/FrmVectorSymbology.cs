using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using ESRI.ArcGIS.Carto;
using ESRI.ArcGIS.Geometry;
using FloodProject.Services;
using FloodProject.Utils;

namespace FloodProject.Forms
{
    /// <summary>
    /// Hộp thoại thiết lập ký hiệu lớp Vector (UC04.1 / NT-09):
    /// Ký hiệu đơn (Simple), Giá trị duy nhất (Unique Value), và Phân cấp (Class Breaks).
    /// </summary>
    public partial class FrmVectorSymbology : Form
    {
        private readonly IFeatureLayer _featureLayer;
        private readonly esriGeometryType _geometryType;
        private readonly List<FieldOption> _fields = new List<FieldOption>();
        private List<VectorSymbolItem> _currentItems = new List<VectorSymbolItem>();
        private bool _suppressEvents;
        private bool _hasInitialRendererSnapshot;
        private VectorSymbologyState _initialState;

        public FrmVectorSymbology()
        {
            InitializeComponent();
        }

        public FrmVectorSymbology(IFeatureLayer featureLayer)
            : this()
        {
            _featureLayer = featureLayer;
            _geometryType = VectorSymbologyService.GetGeometryType(featureLayer);

            InitializeDialog();
        }

        private void InitializeDialog()
        {
            string layerName = TocLayerService.GetLayerDisplayName(_featureLayer);
            if (!string.IsNullOrWhiteSpace(layerName))
            {
                this.Text = "Ký hiệu lớp vector – " + layerName;
            }

            this.lblHas.Text = VectorSymbologyService.GetSymbolSizeCaption(_geometryType);

            foreach (DataGridViewColumn col in this.dgvSymbol.Columns)
            {
                col.SortMode = DataGridViewColumnSortMode.NotSortable;
            }

            _fields.Clear();
            if (_featureLayer != null && _featureLayer.FeatureClass != null)
            {
                _fields.AddRange(VectorSymbologyService.GetAttributeFields(_featureLayer.FeatureClass));
            }

            _suppressEvents = true;
            try
            {
                this.cboField.Items.Clear();
                foreach (FieldOption field in _fields)
                {
                    this.cboField.Items.Add(field);
                }

                this.numClasses.Minimum = VectorSymbologyService.MinClassCount;
                this.numClasses.Maximum = VectorSymbologyService.MaxClassCount;
                this.cboMethod.SelectedIndex = 0;
                this.cboColorRamp.SelectedIndex = 0;

                _initialState = VectorSymbologyService.ReadCurrentState(_featureLayer);
                _hasInitialRendererSnapshot = _initialState != null && _initialState.ExistingItems.Count > 0;

                ApplyStateToControls(_initialState);
                UpdateControlsEnabledState();
            }
            finally
            {
                _suppressEvents = false;
            }

            WireEvents();
            RefreshPreview(showValidationAlert: false, preserveExistingIfMatching: _hasInitialRendererSnapshot);
        }

        private void WireEvents()
        {
            this.rdoSingle.CheckedChanged += OnSymbologyTypeChanged;
            this.rdoUniqueValue.CheckedChanged += OnSymbologyTypeChanged;
            this.rdoGraduated.CheckedChanged += OnSymbologyTypeChanged;

            this.cboField.SelectedIndexChanged += OnFieldOrOptionChanged;
            this.numClasses.ValueChanged += OnFieldOrOptionChanged;
            this.cboMethod.SelectedIndexChanged += OnFieldOrOptionChanged;
            this.cboColorRamp.SelectedIndexChanged += OnFieldOrOptionChanged;

            this.btnColor.Click += BtnColor_Click;
            this.btnReset.Click += BtnReset_Click;
            this.btnOk.Click += BtnOk_Click;
            this.dgvSymbol.CellDoubleClick += DgvSymbol_CellDoubleClick;
            this.dgvSymbol.CellClick += DgvSymbol_CellClick;
        }

        private void ApplyStateToControls(VectorSymbologyState state)
        {
            if (state == null) return;

            switch (state.Type)
            {
                case VectorSymbologyType.Simple:
                    this.rdoSingle.Checked = true;
                    break;
                case VectorSymbologyType.UniqueValue:
                    this.rdoUniqueValue.Checked = true;
                    break;
                case VectorSymbologyType.ClassBreaks:
                    this.rdoGraduated.Checked = true;
                    break;
            }

            this.btnColor.BackColor = state.SimpleColor;

            decimal sizeVal = (decimal)Math.Max(
                (double)this.numSize.Minimum,
                Math.Min((double)this.numSize.Maximum, state.SymbolSize));
            this.numSize.Value = sizeVal;

            decimal classVal = Math.Max(
                this.numClasses.Minimum,
                Math.Min(this.numClasses.Maximum, state.ClassCount));
            this.numClasses.Value = classVal;

            this.cboMethod.SelectedIndex = Math.Max(0, Math.Min(this.cboMethod.Items.Count - 1, (int)state.Method));
            this.cboColorRamp.SelectedIndex = Math.Max(0, Math.Min(this.cboColorRamp.Items.Count - 1, state.ColorRampIndex));

            SelectFieldByName(state.FieldName);
            if (this.cboField.SelectedIndex < 0 && this.cboField.Items.Count > 0)
            {
                string preferred = VectorSymbologyService.SuggestPreferredField(_fields, state.Type);
                SelectFieldByName(preferred);
            }
        }

        private VectorSymbologyType GetSelectedType()
        {
            if (this.rdoSingle.Checked) return VectorSymbologyType.Simple;
            if (this.rdoGraduated.Checked) return VectorSymbologyType.ClassBreaks;
            return VectorSymbologyType.UniqueValue;
        }

        private FieldOption GetSelectedField()
        {
            return this.cboField.SelectedItem as FieldOption;
        }

        private ClassificationMethod GetSelectedMethod()
        {
            switch (this.cboMethod.SelectedIndex)
            {
                case 1:
                    return ClassificationMethod.Quantile;
                case 2:
                    return ClassificationMethod.NaturalBreaks;
                default:
                    return ClassificationMethod.EqualInterval;
            }
        }

        private void SelectFieldByName(string fieldName)
        {
            if (string.IsNullOrWhiteSpace(fieldName)) return;

            for (int i = 0; i < this.cboField.Items.Count; i++)
            {
                var option = this.cboField.Items[i] as FieldOption;
                if (option != null && string.Equals(option.Name, fieldName, StringComparison.OrdinalIgnoreCase))
                {
                    this.cboField.SelectedIndex = i;
                    return;
                }
            }
        }

        private void UpdateControlsEnabledState()
        {
            VectorSymbologyType type = GetSelectedType();
            bool isSimple = type == VectorSymbologyType.Simple;
            bool isUnique = type == VectorSymbologyType.UniqueValue;
            bool isBreaks = type == VectorSymbologyType.ClassBreaks;
            bool allowSizeForCurrentMode = isSimple
                || _geometryType == esriGeometryType.esriGeometryPoint
                || _geometryType == esriGeometryType.esriGeometryMultipoint
                || _geometryType == esriGeometryType.esriGeometryPolyline
                || _geometryType == esriGeometryType.esriGeometryLine;

            this.cboField.Enabled = (isUnique || isBreaks) && this.cboField.Items.Count > 0;
            this.lbl_cboField.Enabled = isUnique || isBreaks;

            this.numClasses.Enabled = isBreaks;
            this.lbl_numClasses.Enabled = isBreaks;

            this.cboMethod.Enabled = isBreaks;
            this.lbl_cboMethod.Enabled = isBreaks;

            this.cboColorRamp.Enabled = isUnique || isBreaks;
            this.lbl_cboColorRamp.Enabled = isUnique || isBreaks;

            this.btnColor.Enabled = isSimple;
            this.numSize.Enabled = allowSizeForCurrentMode;
            this.lblHas.Enabled = allowSizeForCurrentMode;
        }

        private void OnSymbologyTypeChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            var radio = sender as RadioButton;
            if (radio != null && !radio.Checked) return;

            _hasInitialRendererSnapshot = false;
            VectorSymbologyType type = GetSelectedType();

            _suppressEvents = true;
            try
            {
                UpdateControlsEnabledState();

                // Khi chuyển sang Phân cấp hoặc Giá trị duy nhất, tự chọn trường phù hợp nếu trường đang chọn không khớp.
                if (type == VectorSymbologyType.ClassBreaks)
                {
                    FieldOption current = GetSelectedField();
                    if (current == null || !current.IsNumeric)
                    {
                        string preferred = VectorSymbologyService.SuggestPreferredField(_fields, type);
                        SelectFieldByName(preferred);
                    }
                }
                else if (type == VectorSymbologyType.UniqueValue)
                {
                    if (GetSelectedField() == null)
                    {
                        string preferred = VectorSymbologyService.SuggestPreferredField(_fields, type);
                        SelectFieldByName(preferred);
                    }
                }
            }
            finally
            {
                _suppressEvents = false;
            }

            RefreshPreview(showValidationAlert: type == VectorSymbologyType.ClassBreaks && HasNoNumericFields(), preserveExistingIfMatching: false);
        }

        private bool HasNoNumericFields()
        {
            return _fields.Count > 0 && !_fields.Any(f => f.IsNumeric);
        }

        private void OnFieldOrOptionChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _hasInitialRendererSnapshot = false;

            bool showAlert = ReferenceEquals(sender, this.cboField)
                && GetSelectedType() == VectorSymbologyType.ClassBreaks;
            RefreshPreview(showValidationAlert: showAlert, preserveExistingIfMatching: false);
        }

        private void BtnColor_Click(object sender, EventArgs e)
        {
            using (var dlg = new ColorDialog { FullOpen = true, Color = this.btnColor.BackColor })
            {
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                this.btnColor.BackColor = dlg.Color;
                if (GetSelectedType() == VectorSymbologyType.Simple)
                {
                    RefreshPreview(showValidationAlert: false, preserveExistingIfMatching: false);
                }
            }
        }

        private void DgvSymbol_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Nhấn vào cột Màu chỉ chọn hàng; nháy đúp hoặc nhấn Ctrl+Click để đổi màu từng dòng.
            if (e.RowIndex < 0 || e.ColumnIndex != 0) return;
            if ((Control.ModifierKeys & Keys.Control) == Keys.Control)
            {
                PickRowColor(e.RowIndex);
            }
        }

        private void DgvSymbol_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != 0) return;
            PickRowColor(e.RowIndex);
        }

        private void PickRowColor(int rowIndex)
        {
            if (rowIndex < 0 || rowIndex >= _currentItems.Count) return;

            VectorSymbolItem item = _currentItems[rowIndex];
            using (var dlg = new ColorDialog { FullOpen = true, Color = item.Color })
            {
                if (dlg.ShowDialog(this) != DialogResult.OK) return;

                item.Color = dlg.Color;
                if (GetSelectedType() == VectorSymbologyType.Simple)
                {
                    this.btnColor.BackColor = dlg.Color;
                }

                DataGridViewRow row = this.dgvSymbol.Rows[rowIndex];
                string hex = ColorTranslator.ToHtml(dlg.Color);
                row.Cells[0].Value = hex;
                ApplySwatchStyle(row.Cells[0], dlg.Color);
            }
        }

        private void BtnReset_Click(object sender, EventArgs e)
        {
            _hasInitialRendererSnapshot = false;
            _suppressEvents = true;
            try
            {
                this.rdoSingle.Checked = true;
                this.btnColor.BackColor = Color.FromArgb(46, 117, 182);

                double defaultSize = VectorSymbologyService.GetDefaultSymbolSize(_geometryType);
                this.numSize.Value = (decimal)Math.Max(
                    (double)this.numSize.Minimum,
                    Math.Min((double)this.numSize.Maximum, defaultSize));
                this.numClasses.Value = 4;
                this.cboMethod.SelectedIndex = 0;
                this.cboColorRamp.SelectedIndex = 0;

                UpdateControlsEnabledState();
            }
            finally
            {
                _suppressEvents = false;
            }

            RefreshPreview(showValidationAlert: false, preserveExistingIfMatching: false);
        }

        private void BtnOk_Click(object sender, EventArgs e)
        {
            VectorSymbologyType type = GetSelectedType();
            FieldOption field = GetSelectedField();
            string fieldName = field != null ? field.Name : null;

            if (type == VectorSymbologyType.UniqueValue)
            {
                if (string.IsNullOrWhiteSpace(fieldName))
                {
                    MessageHelper.Warn(this, VectorSymbologyService.MissingFieldError, "Ký hiệu lớp vector");
                    this.cboField.Focus();
                    return;
                }
            }
            else if (type == VectorSymbologyType.ClassBreaks)
            {
                if (string.IsNullOrWhiteSpace(fieldName))
                {
                    MessageHelper.Warn(this, VectorSymbologyService.MissingFieldError, "Ký hiệu lớp vector");
                    this.cboField.Focus();
                    return;
                }

                if (!field.IsNumeric)
                {
                    MessageHelper.Warn(this, VectorSymbologyService.NonNumericFieldError, "Ký hiệu lớp vector");
                    this.cboField.Focus();
                    return;
                }
            }

            if (_currentItems.Count == 0 && !RefreshPreview(showValidationAlert: true, preserveExistingIfMatching: false))
            {
                return;
            }

            string errorMessage;
            bool ok = VectorSymbologyService.ApplyRenderer(
                _featureLayer,
                type,
                fieldName,
                (double)this.numSize.Value,
                this.btnColor.BackColor,
                _currentItems,
                out errorMessage);

            if (!ok)
            {
                MessageHelper.Error(this, errorMessage, "Ký hiệu lớp vector");
                return;
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private bool RefreshPreview(bool showValidationAlert, bool preserveExistingIfMatching)
        {
            _currentItems = new List<VectorSymbolItem>();
            this.dgvSymbol.Rows.Clear();
            this.grpPreview.Text = "Xem trước danh sách ký hiệu";

            if (!VectorSymbologyService.IsValidGeoFeatureLayer(_featureLayer))
            {
                if (showValidationAlert)
                {
                    MessageHelper.Error(this, VectorSymbologyService.InvalidLayerError, "Ký hiệu lớp vector");
                }
                return false;
            }

            VectorSymbologyType type = GetSelectedType();
            if (type == VectorSymbologyType.Simple)
            {
                _currentItems = VectorSymbologyService.BuildSimplePreview(_featureLayer, this.btnColor.BackColor);
                BindPreviewRows(_currentItems);
                return true;
            }

            FieldOption field = GetSelectedField();
            if (field == null)
            {
                if (showValidationAlert)
                {
                    MessageHelper.Warn(this, VectorSymbologyService.MissingFieldError, "Ký hiệu lớp vector");
                }
                return false;
            }

            if (preserveExistingIfMatching
                && type == VectorSymbologyType.ClassBreaks
                && _initialState != null
                && _initialState.Type == VectorSymbologyType.ClassBreaks
                && _initialState.ExistingItems.Count > 0
                && string.Equals(_initialState.FieldName, field.Name, StringComparison.OrdinalIgnoreCase))
            {
                _currentItems = VectorSymbologyService.CountExistingClassBreaks(
                    _featureLayer,
                    field.Name,
                    _initialState.ExistingItems);
                BindPreviewRows(_currentItems);
                return true;
            }

            List<VectorSymbolItem> items;
            string warningMessage;
            string errorMessage;
            bool ok;

            if (type == VectorSymbologyType.UniqueValue)
            {
                ok = VectorSymbologyService.TryBuildUniqueValuePreview(
                    _featureLayer,
                    field.Name,
                    this.cboColorRamp.SelectedIndex,
                    out items,
                    out warningMessage,
                    out errorMessage);
            }
            else
            {
                if (!field.IsNumeric)
                {
                    if (showValidationAlert)
                    {
                        MessageHelper.Warn(this, VectorSymbologyService.NonNumericFieldError, "Ký hiệu lớp vector");
                    }
                    return false;
                }

                ok = VectorSymbologyService.TryBuildClassBreaksPreview(
                    _featureLayer,
                    field.Name,
                    (int)this.numClasses.Value,
                    GetSelectedMethod(),
                    this.cboColorRamp.SelectedIndex,
                    out items,
                    out warningMessage,
                    out errorMessage);
            }

            if (!ok)
            {
                if (showValidationAlert)
                {
                    MessageHelper.Warn(this, errorMessage, "Ký hiệu lớp vector");
                }
                return false;
            }

            if (preserveExistingIfMatching && _initialState != null && _initialState.Type == type)
            {
                items = MergeExistingAppearance(type, items, _initialState.ExistingItems);
            }

            _currentItems = items;
            BindPreviewRows(_currentItems);

            if (!string.IsNullOrEmpty(warningMessage) && !preserveExistingIfMatching)
            {
                this.grpPreview.Text = "Xem trước danh sách ký hiệu – " + warningMessage;
            }
            else
            {
                this.grpPreview.Text = "Xem trước danh sách ký hiệu";
            }

            return true;
        }

        private List<VectorSymbolItem> MergeExistingAppearance(
            VectorSymbologyType type,
            List<VectorSymbolItem> generated,
            List<VectorSymbolItem> existing)
        {
            if (existing == null || existing.Count == 0) return generated;

            if (type == VectorSymbologyType.UniqueValue)
            {
                var lookup = existing
                    .Where(it => it.RawValue != null)
                    .GroupBy(it => it.RawValue, StringComparer.Ordinal)
                    .ToDictionary(g => g.Key, g => g.First(), StringComparer.Ordinal);

                foreach (VectorSymbolItem item in generated)
                {
                    if (item.RawValue == null) continue;
                    VectorSymbolItem prev;
                    if (lookup.TryGetValue(item.RawValue, out prev))
                    {
                        item.Color = prev.Color;
                        if (!string.IsNullOrWhiteSpace(prev.Label))
                        {
                            item.Label = prev.Label;
                        }
                    }
                }
            }
            else if (type == VectorSymbologyType.ClassBreaks && existing.Count == generated.Count)
            {
                for (int i = 0; i < generated.Count; i++)
                {
                    generated[i].Color = existing[i].Color;
                    if (!string.IsNullOrWhiteSpace(existing[i].Label))
                    {
                        generated[i].Label = existing[i].Label;
                    }
                }
            }

            return generated;
        }

        private void BindPreviewRows(IList<VectorSymbolItem> items)
        {
            this.dgvSymbol.Rows.Clear();
            foreach (VectorSymbolItem item in items)
            {
                string hex = ColorTranslator.ToHtml(item.Color);
                string countText = item.FeatureCount.ToString("N0", CultureInfo.InvariantCulture);
                int rowIndex = this.dgvSymbol.Rows.Add(hex, item.DisplayValue, item.Label, countText);
                ApplySwatchStyle(this.dgvSymbol.Rows[rowIndex].Cells[0], item.Color);
            }
        }

        private static void ApplySwatchStyle(DataGridViewCell cell, Color color)
        {
            cell.Style.BackColor = color;
            cell.Style.ForeColor = color;
            cell.Style.SelectionBackColor = color;
            cell.Style.SelectionForeColor = color;
            cell.ToolTipText = "Nháy đúp để đổi màu (" + ColorTranslator.ToHtml(color) + ")";
        }
    }
}
