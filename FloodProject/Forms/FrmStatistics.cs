using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using ESRI.ArcGIS.Carto;
using ESRI.ArcGIS.Controls;
using FloodProject.Services;
using FloodProject.Utils;

namespace FloodProject.Forms
{
    /// <summary>
    /// Hộp thoại thống kê trường số theo toàn lớp hoặc tập đang chọn, có hỗ trợ nhóm theo trường thuộc tính (UC06.3 / NT-18).
    /// </summary>
    public partial class FrmStatistics : Form
    {
        private const string NoGroupLabel = "(Không nhóm)";
        private static readonly CultureInfo ViCulture = CultureInfo.GetCultureInfo("vi-VN");
        private static readonly Color SummaryBackColor = Color.FromArgb(238, 245, 252);

        private readonly AxMapControl _mapControl;
        private readonly ToolTip _toolTip = new ToolTip();

        private bool _suppressLayerChange;
        private QueryLayerOption _currentLayerOption;
        private StatisticsResult _lastResult;
        private Font _summaryBoldFont;

        public FrmStatistics()
        {
            InitializeComponent();
        }

        public FrmStatistics(AxMapControl mapControl, IFeatureLayer initialLayer = null)
            : this()
        {
            _mapControl = mapControl;

            InitializeFormState();
            WireEvents();
            RefreshLayerList(initialLayer);
        }

        public void RefreshLayerList(IFeatureLayer preferredLayer = null)
        {
            _suppressLayerChange = true;
            try
            {
                IFeatureLayer keepLayer = preferredLayer ?? (_currentLayerOption != null ? _currentLayerOption.Layer : null);
                List<QueryLayerOption> layers = QueryService.GetQueryableLayers(_mapControl != null ? _mapControl.Map : null);

                this.cboLayer.Items.Clear();
                int selectIdx = -1;
                for (int i = 0; i < layers.Count; i++)
                {
                    this.cboLayer.Items.Add(layers[i]);
                    if (keepLayer != null && ReferenceEquals(layers[i].Layer, keepLayer))
                    {
                        selectIdx = i;
                    }
                }

                if (selectIdx < 0 && layers.Count > 0) selectIdx = 0;
                if (selectIdx >= 0) this.cboLayer.SelectedIndex = selectIdx;
            }
            finally
            {
                _suppressLayerChange = false;
            }

            OnSelectedLayerChanged();
        }

        public void NotifySelectionChanged()
        {
            UpdateSelectionScopeLabel();
        }

        private void InitializeFormState()
        {
            this.FormClosed += (s, e) =>
            {
                if (_summaryBoldFont != null)
                {
                    _summaryBoldFont.Dispose();
                    _summaryBoldFont = null;
                }
                _toolTip.Dispose();
            };

            // Xóa dữ liệu minh họa từ Designer.
            this.cboLayer.Items.Clear();
            this.cboField.Items.Clear();
            this.cboGroup.Items.Clear();
            this.dgvResult.Rows.Clear();

            // Căn phải các cột số liệu để dễ đối chiếu.
            this.dgvResult_Count.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            this.dgvResult_Total.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            this.dgvResult_Avg.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            this.dgvResult_Min.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            this.dgvResult_Max.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            this.dgvResult_StdDev.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            _summaryBoldFont = new Font(this.dgvResult.Font, FontStyle.Bold);

            this.btnExport.Enabled = false;
            _toolTip.SetToolTip(this.btnExport, "Xuất bảng thống kê ra CSV (UTF-8) / Excel (.xlsx)");
            this.dgvResult_StdDev.ToolTipText = "Độ lệch chuẩn tổng thể (σ)";
            this.grpResult.Text = "Kết quả thống kê";
        }

        private void WireEvents()
        {
            this.cboLayer.SelectedIndexChanged += (s, e) =>
            {
                if (!_suppressLayerChange) OnSelectedLayerChanged();
            };

            this.btnStatistics.Click += (s, e) => RunStatistics();
            this.btnExport.Click += (s, e) => ExportStatistics();
            this.btnClose.Click += (s, e) => this.Close();
        }

        private void OnSelectedLayerChanged()
        {
            _currentLayerOption = this.cboLayer.SelectedItem as QueryLayerOption;
            _lastResult = null;
            this.btnExport.Enabled = false;
            this.cboField.Items.Clear();
            this.cboGroup.Items.Clear();
            this.dgvResult.Rows.Clear();
            this.grpResult.Text = "Kết quả thống kê";

            bool hasLayer = _currentLayerOption != null && AttributeTableService.IsValidLayer(_currentLayerOption.Layer);
            if (!hasLayer)
            {
                this.cboGroup.Items.Add(NoGroupLabel);
                this.cboGroup.SelectedIndex = 0;
                this.btnStatistics.Enabled = false;
                this.grpResult.Text = "Kết quả thống kê – " + QueryService.NoQueryableLayerMessage;
                UpdateSelectionScopeLabel();
                return;
            }

            List<QueryFieldOption> allFields = QueryService.GetLayerFields(_currentLayerOption.Layer);
            this.cboGroup.Items.Add(NoGroupLabel);

            foreach (QueryFieldOption field in allFields)
            {
                if (field.IsNumeric && !field.IsOid)
                {
                    this.cboField.Items.Add(field);
                }

                this.cboGroup.Items.Add(field);
            }

            if (this.cboField.Items.Count > 0)
            {
                this.cboField.SelectedIndex = 0;
                this.btnStatistics.Enabled = true;
            }
            else
            {
                this.btnStatistics.Enabled = false;
                this.grpResult.Text = "Kết quả thống kê – " + StatisticsService.NoNumericFieldsMessage;
            }

            this.cboGroup.SelectedIndex = 0;
            this.dgvResult_Group.HeaderText = "Phạm vi";
            UpdateSelectionScopeLabel();
        }

        private void UpdateSelectionScopeLabel()
        {
            if (_currentLayerOption == null || !AttributeTableService.IsValidLayer(_currentLayerOption.Layer))
            {
                this.rdoSelectionSet.Text = "Tập đang chọn";
                this.rdoSelectionSet.Enabled = false;
                this.rdoWholeLayer.Checked = true;
                return;
            }

            int selCount = AttributeTableService.GetSelectedCount(_currentLayerOption.Layer);
            this.rdoSelectionSet.Text = string.Format(ViCulture, "Tập đang chọn ({0:N0})", selCount);
            this.rdoSelectionSet.Enabled = selCount > 0;
            if (selCount == 0 && this.rdoSelectionSet.Checked)
            {
                this.rdoWholeLayer.Checked = true;
            }
        }

        private void RunStatistics()
        {
            if (_currentLayerOption == null || !AttributeTableService.IsValidLayer(_currentLayerOption.Layer))
            {
                MessageHelper.Warn(this, QueryService.NoQueryableLayerMessage, "Thống kê thuộc tính");
                return;
            }

            var numericField = this.cboField.SelectedItem as QueryFieldOption;
            if (numericField == null)
            {
                MessageHelper.Warn(this, StatisticsService.NoNumericFieldsMessage, "Thống kê thuộc tính");
                return;
            }

            var groupField = this.cboGroup.SelectedItem as QueryFieldOption;
            string groupFieldName = groupField != null ? groupField.Name : null;
            bool selectedOnly = this.rdoSelectionSet.Checked;

            Cursor prev = this.Cursor;
            this.Cursor = Cursors.WaitCursor;
            try
            {
                StatisticsResult result;
                string errorMessage;
                if (!StatisticsService.ComputeStatistics(
                        _currentLayerOption.Layer,
                        numericField.Name,
                        groupFieldName,
                        selectedOnly,
                        out result,
                        out errorMessage))
                {
                    MessageHelper.Warn(this, errorMessage, "Thống kê thuộc tính");
                    return;
                }

                PopulateResultGrid(result);
                _lastResult = result;
                this.btnExport.Enabled = this.dgvResult.Rows.Count > 0;
            }
            finally
            {
                this.Cursor = prev;
            }
        }

        private void PopulateResultGrid(StatisticsResult result)
        {
            this.dgvResult.Rows.Clear();
            this.dgvResult_Group.HeaderText = string.IsNullOrEmpty(result.GroupFieldName)
                ? "Phạm vi"
                : "Nhóm (" + result.GroupFieldName + ")";

            for (int i = 0; i < result.Rows.Count; i++)
            {
                StatisticsRow row = result.Rows[i];
                int rowIdx = this.dgvResult.Rows.Add(
                    row.GroupLabel,
                    row.Count.ToString("N0", ViCulture),
                    row.HasNumericValues ? FormatStatNumber(row.Sum) : "—",
                    row.HasNumericValues ? FormatStatNumber(row.Average) : "—",
                    row.HasNumericValues ? FormatStatNumber(row.Min) : "—",
                    row.HasNumericValues ? FormatStatNumber(row.Max) : "—",
                    row.HasNumericValues ? FormatStatNumber(row.StdDev) : "—");

                if (row.IsSummaryRow)
                {
                    DataGridViewRow gridRow = this.dgvResult.Rows[rowIdx];
                    gridRow.DefaultCellStyle.Font = _summaryBoldFont;
                    gridRow.DefaultCellStyle.BackColor = SummaryBackColor;
                }
            }

            string scopeText = result.SelectedOnly ? "tập đang chọn" : "toàn lớp";
            string nullNote = result.TotalNullCount > 0
                ? string.Format(ViCulture, ", {0:N0} giá trị trống/NULL", result.TotalNullCount)
                : string.Empty;

            this.grpResult.Text = string.Format(
                ViCulture,
                "Kết quả thống kê – {0} ({1}, {2:N0} giá trị hợp lệ{3})",
                result.NumericFieldName,
                scopeText,
                result.TotalValidCount,
                nullNote);
        }

        private void ExportStatistics()
        {
            if (this.dgvResult.Rows.Count == 0)
            {
                MessageHelper.Info(this, "Chưa có kết quả thống kê để xuất.", "Xuất bảng thống kê");
                return;
            }

            string layerName = _currentLayerOption != null ? _currentLayerOption.DisplayName : "Lop";
            string fieldName = _lastResult != null ? _lastResult.NumericFieldName : "ThongKe";
            string baseName = "ThongKe_" + layerName + "_" + fieldName;

            TableExportSource source = TableExportSource.FromDataGridView(
                this.dgvResult,
                baseName,
                "ThongKe",
                "Thống kê – " + fieldName);
            FrmExportTable.ShowExportDialog(this, source);
        }

        private static string FormatStatNumber(double value)
        {
            if (!ArcComHelper.IsFinite(value)) return "—";

            double abs = Math.Abs(value);
            if (abs == 0) return "0";
            if (abs >= 1000) return value.ToString("N2", ViCulture);
            if (abs >= 1) return value.ToString("N2", ViCulture);
            if (abs >= 0.01) return value.ToString("N3", ViCulture);
            return value.ToString("G4", ViCulture);
        }
    }
}
