using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using ESRI.ArcGIS.Carto;
using FloodProject.Services;
using FloodProject.Utils;

namespace FloodProject.Forms
{
    /// <summary>
    /// Hộp thoại thiết lập hiển thị lớp Raster (UC04.3 / NT-11):
    /// Kéo giãn theo dải màu (Stretch), Phân lớp theo khoảng giá trị (Classify)
    /// và điều chỉnh độ trong suốt (0–100%).
    /// </summary>
    public partial class FrmRasterSymbology : Form
    {
        private readonly IRasterLayer _rasterLayer;
        private RasterSampleData _sampleData;
        private List<RasterClassItem> _currentItems = new List<RasterClassItem>();
        private RasterSymbologyState _initialState;
        private bool _hasInitialClassifySnapshot;
        private bool _suppressEvents;

        public FrmRasterSymbology()
        {
            InitializeComponent();
        }

        public FrmRasterSymbology(IRasterLayer rasterLayer)
            : this()
        {
            _rasterLayer = rasterLayer;
            InitializeDialog();
        }

        private void InitializeDialog()
        {
            string layerName = TocLayerService.GetLayerDisplayName(_rasterLayer);
            if (!string.IsNullOrWhiteSpace(layerName))
            {
                this.Text = "Hiển thị lớp raster – " + layerName;
            }

            foreach (DataGridViewColumn col in this.dgvClassify.Columns)
            {
                col.SortMode = DataGridViewColumnSortMode.NotSortable;
            }
            this.dgvClassify_Color.ReadOnly = true;
            this.dgvClassify_From.ReadOnly = true;
            this.dgvClassify_To.ReadOnly = true;

            _suppressEvents = true;
            try
            {
                this.numClasses.Minimum = RasterSymbologyService.MinClassCount;
                this.numClasses.Maximum = RasterSymbologyService.MaxClassCount;
                this.numOpacity.Minimum = RasterSymbologyService.MinTransparency;
                this.numOpacity.Maximum = RasterSymbologyService.MaxTransparency;
                this.trkOpacity.Minimum = RasterSymbologyService.MinTransparency;
                this.trkOpacity.Maximum = RasterSymbologyService.MaxTransparency;

                this.cboColorPalette.SelectedIndex = 0;
                this.cboMethod.SelectedIndex = 0;

                _initialState = RasterSymbologyService.ReadCurrentState(_rasterLayer);
                _hasInitialClassifySnapshot = _initialState != null
                    && _initialState.Type == RasterSymbologyType.Classify
                    && _initialState.ExistingItems.Count > 0;

                ApplyStateToControls(_initialState);
                UpdateControlsEnabledState();
            }
            finally
            {
                _suppressEvents = false;
            }

            string loadError;
            if (!RasterSymbologyService.TryReadSampleData(_rasterLayer, out _sampleData, out loadError))
            {
                MessageHelper.Warn(this, loadError, "Hiển thị lớp raster");
            }

            WireEvents();
            RefreshPreview(preserveExistingIfMatching: _hasInitialClassifySnapshot);
        }

        private void WireEvents()
        {
            this.rdoStretch.CheckedChanged += OnModeChanged;
            this.rdoClassify.CheckedChanged += OnModeChanged;

            this.cboColorPalette.SelectedIndexChanged += OnClassificationOptionChanged;
            this.numClasses.ValueChanged += OnClassificationOptionChanged;
            this.cboMethod.SelectedIndexChanged += OnClassificationOptionChanged;

            this.numOpacity.ValueChanged += NumOpacity_ValueChanged;
            this.trkOpacity.Scroll += TrkOpacity_Scroll;

            this.dgvClassify.CellDoubleClick += DgvClassify_CellDoubleClick;
            this.dgvClassify.CellEndEdit += DgvClassify_CellEndEdit;
            this.btnOk.Click += BtnOk_Click;
        }

        private void ApplyStateToControls(RasterSymbologyState state)
        {
            if (state == null) return;

            if (state.Type == RasterSymbologyType.Stretch)
            {
                this.rdoStretch.Checked = true;
            }
            else
            {
                this.rdoClassify.Checked = true;
            }

            decimal classCount = Math.Max(
                this.numClasses.Minimum,
                Math.Min(this.numClasses.Maximum, state.ClassCount));
            this.numClasses.Value = classCount;

            int opacity = Math.Max(
                RasterSymbologyService.MinTransparency,
                Math.Min(RasterSymbologyService.MaxTransparency, state.Transparency));
            this.numOpacity.Value = opacity;
            this.trkOpacity.Value = opacity;

            this.cboColorPalette.SelectedIndex = Math.Max(
                0, Math.Min(this.cboColorPalette.Items.Count - 1, state.PaletteIndex));
            this.cboMethod.SelectedIndex = Math.Max(
                0, Math.Min(this.cboMethod.Items.Count - 1, (int)state.Method));
        }

        private RasterSymbologyType GetSelectedType()
        {
            return this.rdoStretch.Checked
                ? RasterSymbologyType.Stretch
                : RasterSymbologyType.Classify;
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

        private void UpdateControlsEnabledState()
        {
            bool isClassify = GetSelectedType() == RasterSymbologyType.Classify;

            this.numClasses.Enabled = isClassify;
            this.lbl_numClasses.Enabled = isClassify;
            this.cboMethod.Enabled = isClassify;
            this.lbl_cboMethod.Enabled = isClassify;

            this.dgvClassify_Label.ReadOnly = !isClassify;
        }

        private void OnModeChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            var radio = sender as RadioButton;
            if (radio != null && !radio.Checked) return;

            _hasInitialClassifySnapshot = false;
            UpdateControlsEnabledState();
            RefreshPreview(preserveExistingIfMatching: false);
        }

        private void OnClassificationOptionChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _hasInitialClassifySnapshot = false;
            RefreshPreview(preserveExistingIfMatching: false);
        }

        private void NumOpacity_ValueChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _suppressEvents = true;
            try
            {
                int val = (int)Math.Round(this.numOpacity.Value);
                this.trkOpacity.Value = Math.Max(this.trkOpacity.Minimum, Math.Min(this.trkOpacity.Maximum, val));
            }
            finally
            {
                _suppressEvents = false;
            }
        }

        private void TrkOpacity_Scroll(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _suppressEvents = true;
            try
            {
                this.numOpacity.Value = this.trkOpacity.Value;
            }
            finally
            {
                _suppressEvents = false;
            }
        }

        private void DgvClassify_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (GetSelectedType() != RasterSymbologyType.Classify) return;
            if (e.RowIndex < 0 || e.ColumnIndex != 0 || e.RowIndex >= _currentItems.Count) return;

            RasterClassItem item = _currentItems[e.RowIndex];
            using (var dlg = new ColorDialog { FullOpen = true, Color = item.Color })
            {
                if (dlg.ShowDialog(this) != DialogResult.OK) return;

                item.Color = dlg.Color;
                DataGridViewRow row = this.dgvClassify.Rows[e.RowIndex];
                row.Cells[0].Value = ColorTranslator.ToHtml(dlg.Color);
                ApplySwatchStyle(row.Cells[0], dlg.Color, allowEditHint: true);
            }
        }

        private void DgvClassify_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != 3 || e.RowIndex >= _currentItems.Count) return;

            string newLabel = Convert.ToString(this.dgvClassify.Rows[e.RowIndex].Cells[3].Value);
            if (!string.IsNullOrWhiteSpace(newLabel))
            {
                _currentItems[e.RowIndex].Label = newLabel.Trim();
            }
            else
            {
                RasterClassItem item = _currentItems[e.RowIndex];
                string fallback = RasterSymbologyService.FormatRange(item.FromValue, item.ToValue);
                item.Label = fallback;
                this.dgvClassify.Rows[e.RowIndex].Cells[3].Value = fallback;
            }
        }

        private void BtnOk_Click(object sender, EventArgs e)
        {
            if (!RasterSymbologyService.IsValidRasterLayer(_rasterLayer))
            {
                MessageHelper.Error(this, RasterSymbologyService.InvalidLayerError, "Hiển thị lớp raster");
                return;
            }

            int transparency = (int)Math.Round(this.numOpacity.Value);
            if (transparency < RasterSymbologyService.MinTransparency ||
                transparency > RasterSymbologyService.MaxTransparency)
            {
                MessageHelper.Warn(this, RasterSymbologyService.InvalidTransparencyError, "Hiển thị lớp raster");
                this.numOpacity.Focus();
                return;
            }

            RasterSymbologyType type = GetSelectedType();
            if (type == RasterSymbologyType.Classify && _currentItems.Count == 0)
            {
                MessageHelper.Warn(this, RasterSymbologyService.EmptyClassListError, "Hiển thị lớp raster");
                return;
            }

            string errorMessage;
            if (!RasterSymbologyService.ApplySymbology(
                    _rasterLayer,
                    type,
                    this.cboColorPalette.SelectedIndex,
                    transparency,
                    _sampleData,
                    _currentItems,
                    out errorMessage))
            {
                MessageHelper.Error(this, errorMessage, "Hiển thị lớp raster");
                return;
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void RefreshPreview(bool preserveExistingIfMatching)
        {
            this.dgvClassify.Rows.Clear();
            _currentItems = new List<RasterClassItem>();

            RasterSymbologyType type = GetSelectedType();
            if (type == RasterSymbologyType.Stretch)
            {
                _currentItems = RasterSymbologyService.BuildStretchPreview(
                    _sampleData,
                    this.cboColorPalette.SelectedIndex);
                this.grpPreview.Text = _sampleData != null
                    ? string.Format(
                        "Xem trước dải màu ({0} – {1})",
                        RasterSymbologyService.FormatNumber(_sampleData.MinValue),
                        RasterSymbologyService.FormatNumber(_sampleData.MaxValue))
                    : "Xem trước dải màu";
                BindPreviewRows(_currentItems, allowEditHint: false);
                return;
            }

            if (preserveExistingIfMatching && _initialState != null && _initialState.ExistingItems.Count > 0)
            {
                foreach (RasterClassItem existing in _initialState.ExistingItems)
                {
                    _currentItems.Add(new RasterClassItem
                    {
                        Color = existing.Color,
                        FromValue = existing.FromValue,
                        ToValue = existing.ToValue,
                        Label = existing.Label
                    });
                }
            }
            else if (_sampleData != null)
            {
                _currentItems = RasterSymbologyService.BuildClassifyPreview(
                    _sampleData,
                    this.cboColorPalette.SelectedIndex,
                    (int)this.numClasses.Value,
                    GetSelectedMethod());
            }

            this.grpPreview.Text = (_sampleData != null && _sampleData.IsSampled)
                ? "Xem trước (nháy đúp màu hoặc sửa cột Nhãn; ngưỡng tính từ mẫu ô lưới)"
                : "Xem trước (nháy đúp màu hoặc sửa cột Nhãn)";

            BindPreviewRows(_currentItems, allowEditHint: true);
        }

        private void BindPreviewRows(IList<RasterClassItem> items, bool allowEditHint)
        {
            this.dgvClassify.Rows.Clear();
            foreach (RasterClassItem item in items)
            {
                string hex = ColorTranslator.ToHtml(item.Color);
                string fromText = RasterSymbologyService.FormatNumber(item.FromValue);
                string toText = RasterSymbologyService.FormatNumber(item.ToValue);
                int rowIndex = this.dgvClassify.Rows.Add(hex, fromText, toText, item.Label);
                ApplySwatchStyle(this.dgvClassify.Rows[rowIndex].Cells[0], item.Color, allowEditHint);
            }
        }

        private static void ApplySwatchStyle(DataGridViewCell cell, Color color, bool allowEditHint)
        {
            cell.Style.BackColor = color;
            cell.Style.ForeColor = color;
            cell.Style.SelectionBackColor = color;
            cell.Style.SelectionForeColor = color;
            cell.ToolTipText = allowEditHint
                ? "Nháy đúp để đổi màu (" + ColorTranslator.ToHtml(color) + ")"
                : ColorTranslator.ToHtml(color);
        }
    }
}
