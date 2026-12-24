using System;
using System.Collections.Generic;
using System.Windows.Forms;
using ESRI.ArcGIS.Carto;
using FloodProject.Models;
using FloodProject.Services;
using FloodProject.Utils;

namespace FloodProject.Forms
{
    /// <summary>
    /// Form thêm / sửa một tiêu chí và bảng ngưỡng chuẩn hóa (UC11.1 / RQ-01).
    /// Danh sách lớp nguồn chỉ lấy từ các lớp hiện đang có trên bản đồ (IMap).
    /// </summary>
    public partial class FrmCriterion : Form
    {
        private readonly IMap _map;
        private readonly IList<Criterion> _existingCriteria;
        private readonly Criterion _editingCriterion;
        private readonly bool _isEditMode;

        public Criterion ResultCriterion { get; private set; }

        public FrmCriterion()
            : this(null, null, null)
        {
        }

        public FrmCriterion(IMap map, IList<Criterion> existingCriteria, Criterion editingCriterion)
        {
            InitializeComponent();
            _map = map;
            _existingCriteria = existingCriteria ?? new List<Criterion>();
            _editingCriterion = editingCriterion;
            _isEditMode = editingCriterion != null;

            ConfigureControls();
            LoadMapLayers();
            PopulateFormData();
            UpdateModeState();
        }

        private void ConfigureControls()
        {
            // Chặn tự đóng form khi nhấn Lưu để kiểm tra hợp lệ (luồng thay thế 2a, 2b)
            this.btnOk.DialogResult = DialogResult.None;
            this.btnOk.Click += BtnOk_Click;

            this.btnAddRow.Click += BtnAddRow_Click;
            this.btnRemoveRow.Click += BtnRemoveRow_Click;

            this.rdoFactor.CheckedChanged += (s, e) => UpdateModeState();
            this.rdoConstraint.CheckedChanged += (s, e) => UpdateModeState();
            this.cboStandardization.SelectedIndexChanged += (s, e) => UpdateModeState();

            this.dgvThreshold.MultiSelect = false;
        }

        private void LoadMapLayers()
        {
            this.cboLayer.Items.Clear();

            List<MapLayerOption> layers = AnalysisSession.GetMapLayers(_map);
            foreach (MapLayerOption option in layers)
            {
                this.cboLayer.Items.Add(option);
            }

            if (_isEditMode && !string.IsNullOrWhiteSpace(_editingCriterion.SourceLayer))
            {
                int foundIndex = FindLayerOptionIndex(_editingCriterion.SourceLayer);
                if (foundIndex >= 0)
                {
                    this.cboLayer.SelectedIndex = foundIndex;
                }
                else
                {
                    var missing = new MapLayerOption
                    {
                        Name = _editingCriterion.SourceLayer,
                        IsMissingFromMap = true
                    };
                    this.cboLayer.Items.Add(missing);
                    this.cboLayer.SelectedItem = missing;
                }
            }
            else if (this.cboLayer.Items.Count > 0)
            {
                this.cboLayer.SelectedIndex = 0;
            }
        }

        private int FindLayerOptionIndex(string layerName)
        {
            for (int i = 0; i < this.cboLayer.Items.Count; i++)
            {
                var option = this.cboLayer.Items[i] as MapLayerOption;
                if (option != null &&
                    string.Equals(option.Name, layerName, StringComparison.OrdinalIgnoreCase))
                {
                    return i;
                }
            }
            return -1;
        }

        private void PopulateFormData()
        {
            if (_isEditMode)
            {
                this.Text = "Sửa tiêu chí – " + _editingCriterion.Code;
                this.txtCode.Text = _editingCriterion.Code;
                this.txtName.Text = _editingCriterion.Name;
                this.txtFilter.Text = _editingCriterion.FilterClause ?? string.Empty;

                if (_editingCriterion.Type == CriterionType.RangBuoc)
                {
                    this.rdoConstraint.Checked = true;
                }
                else
                {
                    this.rdoFactor.Checked = true;
                }

                // Lưu ý tên biến từ Designer: rdoError = "Lợi (Benefit)", rdoBoth = "Hại (Cost)"
                if (_editingCriterion.Direction == ImpactDirection.Loi)
                {
                    this.rdoError.Checked = true;
                }
                else
                {
                    this.rdoBoth.Checked = true;
                }

                this.cboStandardization.SelectedIndex =
                    _editingCriterion.Standardization == StandardizationMethod.MinMax ? 1 : 0;

                this.dgvThreshold.Rows.Clear();
                if (_editingCriterion.Thresholds != null)
                {
                    foreach (ThresholdRange range in _editingCriterion.Thresholds)
                    {
                        this.dgvThreshold.Rows.Add(
                            range.FormatFrom(),
                            range.FormatTo(),
                            range.Score.ToString());
                    }
                }
            }
            else
            {
                this.Text = "Thêm tiêu chí";
                this.txtCode.Text = string.Empty;
                this.txtName.Text = string.Empty;
                this.txtFilter.Text = string.Empty;
                this.rdoFactor.Checked = true;
                // Mặc định Hại (Cost) - rdoBoth là "Hại (Cost)"
                this.rdoBoth.Checked = true;
                this.cboStandardization.SelectedIndex = 0;
                this.dgvThreshold.Rows.Clear();
            }
        }

        private void UpdateModeState()
        {
            bool isConstraint = this.rdoConstraint.Checked;
            bool isMinMax = !isConstraint && this.cboStandardization.SelectedIndex == 1;

            this.lbl_rdoErrorFlow.Enabled = !isConstraint;
            this.rdoErrorFlow.Enabled = !isConstraint;
            this.lbl_cboStandardization.Enabled = !isConstraint;
            this.cboStandardization.Enabled = !isConstraint;

            bool needsThreshold = isConstraint || !isMinMax;
            this.dgvThreshold.Enabled = needsThreshold;
            this.btnAddRow.Enabled = needsThreshold;
            this.btnRemoveRow.Enabled = needsThreshold;

            if (isConstraint)
            {
                this.dgvThreshold_Score.HeaderText = "Điểm (0/1)";
                this.grpThreshold.Text =
                    "Bảng ngưỡng (Ràng buộc nhị phân) – khoảng liên tục, không chồng lấn, điểm 0 hoặc 1";
            }
            else if (isMinMax)
            {
                this.dgvThreshold_Score.HeaderText = "Điểm (1–5)";
                this.grpThreshold.Text =
                    "Bảng ngưỡng (không áp dụng cho chuẩn hóa tuyến tính Min–Max)";
            }
            else
            {
                this.dgvThreshold_Score.HeaderText = "Điểm (1–5)";
                this.grpThreshold.Text =
                    "Bảng ngưỡng (Reclassify) – khoảng liên tục, không chồng lấn, điểm 1–5";
            }
        }

        private void BtnAddRow_Click(object sender, EventArgs e)
        {
            string suggestedFrom = "0";
            if (this.dgvThreshold.Rows.Count > 0)
            {
                object lastTo = this.dgvThreshold.Rows[this.dgvThreshold.Rows.Count - 1].Cells[1].Value;
                string lastToText = Convert.ToString(lastTo ?? string.Empty).Trim();
                if (!string.IsNullOrEmpty(lastToText) && lastToText != "∞")
                {
                    suggestedFrom = lastToText;
                }
                else
                {
                    suggestedFrom = string.Empty;
                }
            }

            string defaultScore = this.rdoConstraint.Checked ? "1" : "3";
            int newIndex = this.dgvThreshold.Rows.Add(suggestedFrom, string.Empty, defaultScore);
            this.dgvThreshold.ClearSelection();
            this.dgvThreshold.Rows[newIndex].Selected = true;
            this.dgvThreshold.CurrentCell = this.dgvThreshold.Rows[newIndex].Cells[1];
            this.dgvThreshold.BeginEdit(true);
        }

        private void BtnRemoveRow_Click(object sender, EventArgs e)
        {
            if (this.dgvThreshold.Rows.Count == 0) return;

            int rowIndex = this.dgvThreshold.SelectedRows.Count > 0
                ? this.dgvThreshold.SelectedRows[0].Index
                : this.dgvThreshold.Rows.Count - 1;

            if (rowIndex >= 0 && rowIndex < this.dgvThreshold.Rows.Count)
            {
                this.dgvThreshold.Rows.RemoveAt(rowIndex);
            }
        }

        private void BtnOk_Click(object sender, EventArgs e)
        {
            if (this.dgvThreshold.IsCurrentCellInEditMode)
            {
                this.dgvThreshold.EndEdit();
            }

            var selectedLayerOption = this.cboLayer.SelectedItem as MapLayerOption;
            string sourceLayerName = selectedLayerOption != null
                ? selectedLayerOption.Name
                : string.Empty;

            bool isConstraint = this.rdoConstraint.Checked;
            var candidate = new Criterion
            {
                Code = (this.txtCode.Text ?? string.Empty).Trim(),
                Name = (this.txtName.Text ?? string.Empty).Trim(),
                SourceLayer = sourceLayerName,
                FilterClause = (this.txtFilter.Text ?? string.Empty).Trim(),
                Type = isConstraint ? CriterionType.RangBuoc : CriterionType.NhanTo,
                Direction = this.rdoError.Checked ? ImpactDirection.Loi : ImpactDirection.Hai,
                Standardization = (!isConstraint && this.cboStandardization.SelectedIndex == 1)
                    ? StandardizationMethod.MinMax
                    : StandardizationMethod.PhanLoaiLai
            };

            List<ThresholdRowInput> rawRows = ReadThresholdRows();
            CriteriaValidationResult validation = CriteriaValidationService.ValidateCriterion(
                candidate,
                rawRows,
                _existingCriteria,
                _isEditMode ? _editingCriterion.Code : null);

            if (!validation.IsValid)
            {
                HighlightValidationError(validation);
                MessageHelper.Warn(this, validation.ErrorMessage, "Dữ liệu không hợp lệ");
                return;
            }

            if (_map != null && selectedLayerOption != null && selectedLayerOption.IsMissingFromMap)
            {
                DialogResult keep = MessageHelper.Ask(
                    this,
                    string.Format(
                        "Lớp nguồn '{0}' hiện không có trên bản đồ.\nBạn vẫn muốn giữ tên lớp nguồn này?",
                        sourceLayerName),
                    "Thiếu lớp nguồn",
                    MessageBoxButtons.YesNo);
                if (keep != DialogResult.Yes)
                {
                    this.cboLayer.Focus();
                    return;
                }
            }

            candidate.Thresholds = validation.ParsedThresholds;
            this.ResultCriterion = candidate;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private List<ThresholdRowInput> ReadThresholdRows()
        {
            var rows = new List<ThresholdRowInput>();
            for (int i = 0; i < this.dgvThreshold.Rows.Count; i++)
            {
                DataGridViewRow row = this.dgvThreshold.Rows[i];
                if (row.IsNewRow) continue;

                rows.Add(new ThresholdRowInput
                {
                    RowIndex = i,
                    FromText = Convert.ToString(row.Cells[0].Value ?? string.Empty),
                    ToText = Convert.ToString(row.Cells[1].Value ?? string.Empty),
                    ScoreText = Convert.ToString(row.Cells[2].Value ?? string.Empty)
                });
            }
            return rows;
        }

        private void HighlightValidationError(CriteriaValidationResult validation)
        {
            switch (validation.ErrorField)
            {
                case "Code":
                    this.txtCode.Focus();
                    this.txtCode.SelectAll();
                    break;
                case "Name":
                    this.txtName.Focus();
                    this.txtName.SelectAll();
                    break;
                case "SourceLayer":
                    this.cboLayer.Focus();
                    break;
                case "Threshold":
                    if (validation.ErrorRowIndex.HasValue &&
                        validation.ErrorRowIndex.Value >= 0 &&
                        validation.ErrorRowIndex.Value < this.dgvThreshold.Rows.Count)
                    {
                        int idx = validation.ErrorRowIndex.Value;
                        this.dgvThreshold.ClearSelection();
                        this.dgvThreshold.Rows[idx].Selected = true;
                        this.dgvThreshold.CurrentCell = this.dgvThreshold.Rows[idx].Cells[0];
                        this.dgvThreshold.FirstDisplayedScrollingRowIndex = idx;
                    }
                    break;
            }
        }
    }
}
