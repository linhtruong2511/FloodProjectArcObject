using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using FloodProject.Models;
using FloodProject.Services;
using FloodProject.Utils;

namespace FloodProject.Forms
{
    /// <summary>
    /// Tab 2 của FrmSuitabilityMap – Chuẩn hóa tiêu chí nhân tố (UC13.2 / RQ-05).
    /// Hỗ trợ phân loại lại theo bảng ngưỡng, bảng giá trị rời rạc và chuẩn hóa Min–Max có xét chiều Lợi/Hại.
    /// </summary>
    public partial class UcStandardize : UserControl
    {
        private static readonly CultureInfo ViCulture = CultureInfo.GetCultureInfo("vi-VN");

        private AnalysisSession _session;
        private Action _refreshMapCallback;
        private List<Criterion> _factors = new List<Criterion>();
        private Criterion _selectedCriterion;
        private string _resolvedGdbPath = string.Empty;
        private bool _isLoading;
        private bool _isRunning;

        private PictureBox _pbPreview;
        private Panel _pnlLegend;
        private Label _lblStats;

        public bool IsRunning
        {
            get { return _isRunning; }
        }

        public UcStandardize()
        {
            InitializeComponent();
            InitializePreviewControls();
            ConfigureGrid();
            WireEvents();
        }

        public void BindSession(AnalysisSession session, Action refreshMapCallback = null)
        {
            _session = session ?? AnalysisSession.Instance;
            _refreshMapCallback = refreshMapCallback;
            RefreshView();
        }

        private void InitializePreviewControls()
        {
            _pbPreview = new PictureBox
            {
                Dock = DockStyle.Fill,
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.FromArgb(245, 245, 240),
                Visible = false
            };

            _pnlLegend = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 46,
                BackColor = Color.FromArgb(250, 250, 248),
                Padding = new Padding(6, 4, 6, 4),
                Visible = false
            };

            _lblStats = new Label
            {
                Dock = DockStyle.Top,
                Height = 20,
                Font = new Font("Segoe UI", 8.25F),
                ForeColor = Color.FromArgb(60, 60, 60),
                TextAlign = ContentAlignment.MiddleLeft
            };
            _pnlLegend.Controls.Add(_lblStats);

            var legendBar = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 20,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false
            };
            for (int i = 0; i < 5; i++)
            {
                var swatch = new Panel
                {
                    Width = 14,
                    Height = 12,
                    Margin = new Padding(i == 0 ? 0 : 8, 3, 2, 0),
                    BackColor = StandardizationService.GetPaletteColor(i),
                    BorderStyle = BorderStyle.FixedSingle
                };
                var lbl = new Label
                {
                    AutoSize = true,
                    Name = "lblLegend_" + i,
                    Font = new Font("Segoe UI", 7.75F),
                    ForeColor = Color.FromArgb(70, 70, 70),
                    Margin = new Padding(0, 2, 0, 0),
                    Text = (i + 1).ToString()
                };
                legendBar.Controls.Add(swatch);
                legendBar.Controls.Add(lbl);
            }
            _pnlLegend.Controls.Add(legendBar);

            this.picView.Controls.Add(_pbPreview);
            this.picView.Controls.Add(_pnlLegend);
            _pbPreview.BringToFront();
            this.picViewLbl.BringToFront();
        }

        private void ConfigureGrid()
        {
            this.dgvCriteria.ReadOnly = true;
            foreach (DataGridViewColumn col in this.dgvCriteria.Columns)
            {
                col.SortMode = DataGridViewColumnSortMode.NotSortable;
            }

            foreach (DataGridViewColumn col in this.dgvThreshold.Columns)
            {
                col.SortMode = DataGridViewColumnSortMode.NotSortable;
            }

            this.dgvThreshold.AllowUserToAddRows = false;
            this.dgvThreshold.AllowUserToDeleteRows = false;
            this.dgvThreshold.EditMode = DataGridViewEditMode.EditOnEnter;
        }

        private void WireEvents()
        {
            this.dgvCriteria.SelectionChanged += (s, e) =>
            {
                if (_isLoading || _isRunning) return;
                if (this.dgvCriteria.SelectedRows.Count == 0) return;
                var crit = this.dgvCriteria.SelectedRows[0].Tag as Criterion;
                if (crit != null && crit != _selectedCriterion)
                {
                    SelectCriterion(crit, syncCombo: true, syncGrid: false);
                }
            };

            this.cboCriterion.SelectedIndexChanged += (s, e) =>
            {
                if (_isLoading || _isRunning) return;
                if (this.cboCriterion.SelectedIndex < 0 || this.cboCriterion.SelectedIndex >= _factors.Count) return;
                SelectCriterion(_factors[this.cboCriterion.SelectedIndex], syncCombo: false, syncGrid: true);
            };

            this.cboScaleBar.SelectedIndexChanged += (s, e) =>
            {
                if (_isLoading || _isRunning) return;
                UpdateLegendLabels();
                ClearPreviewPlaceholder("Nhấn \"Xem trước\" để xem kết quả với thang điểm " + GetSelectedScaleLabel() + ".");
            };

            this.btnPreview.Click += (s, e) => PreviewSelected();
            this.btnApply.Click += (s, e) => ApplySelected();
            this.btnAll.Click += (s, e) => ApplyAll();
        }

        public void RefreshView()
        {
            if (_session == null || _isRunning) return;

            Scenario scenario = _session.CurrentScenario;
            AnalysisEnvironment env = scenario.Environment ?? AnalysisEnvironment.CreateDefault();
            _resolvedGdbPath = WorkspaceHelper.ResolveOutputGdbPath(env);

            string previousCode = _selectedCriterion != null ? _selectedCriterion.Code : null;
            _factors = (scenario.Criteria ?? new List<Criterion>())
                .Where(c => c.Type == CriterionType.NhanTo)
                .ToList();

            string weightReason;
            bool weightsReady = SuitabilityMapService.AreWeightsReady(scenario, out weightReason);

            _isLoading = true;
            try
            {
                this.dgvCriteria.Rows.Clear();
                this.cboCriterion.Items.Clear();

                foreach (Criterion c in _factors)
                {
                    string statusText = GetCriterionStatusText(c);
                    int rIdx = this.dgvCriteria.Rows.Add(c.Code, c.Name, statusText);
                    DataGridViewRow row = this.dgvCriteria.Rows[rIdx];
                    row.Tag = c;
                    ApplyRowStatusColor(row, statusText);

                    this.cboCriterion.Items.Add(c.Code + " – " + c.Name);
                }

                // Giữ thang điểm đã dùng nếu các tiêu chí trước đã chuẩn hóa
                string existingScale = _factors
                    .Select(c => c.StandardizedScale)
                    .FirstOrDefault(s => !string.IsNullOrWhiteSpace(s));
                if (!string.IsNullOrEmpty(existingScale))
                {
                    this.cboScaleBar.SelectedIndex = string.Equals(existingScale, "0-1", StringComparison.OrdinalIgnoreCase) ? 1 : 0;
                }
                else if (this.cboScaleBar.SelectedIndex < 0)
                {
                    this.cboScaleBar.SelectedIndex = 0;
                }
            }
            finally
            {
                _isLoading = false;
            }

            if (_factors.Count > 0)
            {
                Criterion toSelect = _factors.FirstOrDefault(c =>
                    !string.IsNullOrEmpty(previousCode) &&
                    string.Equals(c.Code, previousCode, StringComparison.OrdinalIgnoreCase)) ?? _factors[0];
                SelectCriterion(toSelect, syncCombo: true, syncGrid: true);
            }
            else
            {
                _selectedCriterion = null;
                this.txtMethod.Text = string.Empty;
                this.txtDirection.Text = string.Empty;
                this.txtResult.Text = string.Empty;
                this.dgvThreshold.Rows.Clear();
                ClearPreviewPlaceholder("Kịch bản chưa có tiêu chí nhân tố nào.");
            }

            this.btnPreview.Enabled = _factors.Count > 0;
            this.btnApply.Enabled = weightsReady && _factors.Count > 0;
            this.btnAll.Enabled = weightsReady && _factors.Count > 0;
            UpdateLegendLabels();
        }

        private void SelectCriterion(Criterion criterion, bool syncCombo, bool syncGrid)
        {
            _selectedCriterion = criterion;
            if (criterion == null) return;

            _isLoading = true;
            try
            {
                int idx = _factors.IndexOf(criterion);
                if (syncCombo && idx >= 0 && idx < this.cboCriterion.Items.Count)
                {
                    this.cboCriterion.SelectedIndex = idx;
                }

                if (syncGrid)
                {
                    foreach (DataGridViewRow row in this.dgvCriteria.Rows)
                    {
                        bool match = row.Tag == criterion;
                        row.Selected = match;
                        if (match)
                        {
                            this.dgvCriteria.CurrentCell = row.Cells[0];
                        }
                    }
                }

                this.txtMethod.Text = criterion.StandardizationDisplay;
                this.txtDirection.Text = criterion.Direction == ImpactDirection.Loi
                    ? "Lợi (càng cao càng tốt)"
                    : "Hại (càng nhỏ càng tốt)";

                string outName = StandardizationService.GetOutputRasterName(criterion, _session.CurrentScenario);
                this.txtResult.Text = outName;

                PopulateRuleTable(criterion);
            }
            finally
            {
                _isLoading = false;
            }

            ClearPreviewPlaceholder(
                "Nhấn \"Xem trước\" để xem trước lớp " + this.txtResult.Text +
                "\r\n(thang " + GetSelectedScaleLabel() + ")");
        }

        private void PopulateRuleTable(Criterion criterion)
        {
            this.dgvThreshold.Rows.Clear();

            if (criterion.Standardization == StandardizationMethod.MinMax)
            {
                this.grpTable.Text = "Thông tin chuẩn hóa Min–Max";
                this.dgvThreshold_From.HeaderText = "Thông số";
                this.dgvThreshold_To.HeaderText = "Giá trị";
                this.dgvThreshold_Score.HeaderText = "Ghi chú";
                this.dgvThreshold.ReadOnly = true;

                bool isBenefit = criterion.Direction == ImpactDirection.Loi;
                string formula = isBenefit
                    ? "(x − Min) / (Max − Min)"
                    : "(Max − x) / (Max − Min)";

                this.dgvThreshold.Rows.Add("Phương pháp", "Min–Max", "Tuyến tính liên tục");
                this.dgvThreshold.Rows.Add("Chiều tác động", isBenefit ? "Lợi" : "Hại", isBenefit ? "Cao → điểm cao" : "Thấp → điểm cao");
                this.dgvThreshold.Rows.Add("Công thức", formula, "Áp dụng cho ô hợp lệ");
                this.dgvThreshold.Rows.Add("Thang đầu ra", GetSelectedScaleLabel(), "Đổi ở ô Thang điểm");
                this.dgvThreshold.Rows.Add("Lớp đầu vào", string.IsNullOrWhiteSpace(criterion.RasterLayerName) ? criterion.SourceLayer : criterion.RasterLayerName, "Từ UC13.1");
                return;
            }

            if (criterion.Standardization == StandardizationMethod.BangGiaTriRoiRac)
            {
                this.grpTable.Text = "Bảng giá trị rời rạc (chỉnh điểm nếu cần)";
                this.dgvThreshold_From.HeaderText = "Mã";
                this.dgvThreshold_To.HeaderText = "Nhãn";
                this.dgvThreshold_Score.HeaderText = "Điểm";
                this.dgvThreshold.ReadOnly = false;
                this.dgvThreshold_From.ReadOnly = true;
                this.dgvThreshold_To.ReadOnly = true;
                this.dgvThreshold_Score.ReadOnly = false;

                foreach (DiscreteValueMapping m in criterion.DiscreteMappings ?? new List<DiscreteValueMapping>())
                {
                    this.dgvThreshold.Rows.Add(
                        ThresholdRange.FormatNumber(m.Value),
                        m.Label ?? string.Empty,
                        m.Score.ToString(CultureInfo.InvariantCulture));
                }
                return;
            }

            // PhanLoaiLai
            this.grpTable.Text = "Bảng phân loại (chỉnh nếu cần)";
            this.dgvThreshold_From.HeaderText = "Từ";
            this.dgvThreshold_To.HeaderText = "Đến";
            this.dgvThreshold_Score.HeaderText = "Điểm";
            this.dgvThreshold.ReadOnly = false;
            this.dgvThreshold_From.ReadOnly = false;
            this.dgvThreshold_To.ReadOnly = false;
            this.dgvThreshold_Score.ReadOnly = false;

            foreach (ThresholdRange t in criterion.Thresholds ?? new List<ThresholdRange>())
            {
                this.dgvThreshold.Rows.Add(
                    t.FormatFrom(),
                    t.FormatTo(),
                    t.Score.ToString(CultureInfo.InvariantCulture));
            }
        }

        private bool TryCommitTableEditsToCriterion(Criterion criterion, out string errorMessage)
        {
            errorMessage = null;
            if (criterion == null)
            {
                errorMessage = "Chưa chọn tiêu chí.";
                return false;
            }

            if (criterion.Standardization == StandardizationMethod.MinMax)
            {
                return true;
            }

            this.dgvThreshold.EndEdit();

            if (criterion.Standardization == StandardizationMethod.BangGiaTriRoiRac)
            {
                var rows = new List<DiscreteRowInput>();
                for (int i = 0; i < this.dgvThreshold.Rows.Count; i++)
                {
                    DataGridViewRow row = this.dgvThreshold.Rows[i];
                    rows.Add(new DiscreteRowInput
                    {
                        RowIndex = i,
                        ValueText = Convert.ToString(row.Cells[0].Value),
                        LabelText = Convert.ToString(row.Cells[1].Value),
                        ScoreText = Convert.ToString(row.Cells[2].Value)
                    });
                }

                CriteriaValidationResult val = CriteriaValidationService.ValidateDiscreteMappings(rows, CriterionType.NhanTo);
                if (!val.IsValid)
                {
                    errorMessage = val.ErrorMessage;
                    if (val.ErrorRowIndex.HasValue && val.ErrorRowIndex.Value >= 0 && val.ErrorRowIndex.Value < this.dgvThreshold.Rows.Count)
                    {
                        this.dgvThreshold.CurrentCell = this.dgvThreshold.Rows[val.ErrorRowIndex.Value].Cells[2];
                    }
                    return false;
                }

                criterion.DiscreteMappings = val.ParsedDiscreteMappings;
                return true;
            }

            var thresholdRows = new List<ThresholdRowInput>();
            for (int i = 0; i < this.dgvThreshold.Rows.Count; i++)
            {
                DataGridViewRow row = this.dgvThreshold.Rows[i];
                thresholdRows.Add(new ThresholdRowInput
                {
                    RowIndex = i,
                    FromText = Convert.ToString(row.Cells[0].Value),
                    ToText = Convert.ToString(row.Cells[1].Value),
                    ScoreText = Convert.ToString(row.Cells[2].Value)
                });
            }

            CriteriaValidationResult check = CriteriaValidationService.ValidateThresholds(thresholdRows, CriterionType.NhanTo);
            if (!check.IsValid)
            {
                errorMessage = check.ErrorMessage;
                if (check.ErrorRowIndex.HasValue && check.ErrorRowIndex.Value >= 0 && check.ErrorRowIndex.Value < this.dgvThreshold.Rows.Count)
                {
                    this.dgvThreshold.CurrentCell = this.dgvThreshold.Rows[check.ErrorRowIndex.Value].Cells[0];
                }
                return false;
            }

            criterion.Thresholds = check.ParsedThresholds;
            return true;
        }

        private void PreviewSelected()
        {
            if (_isRunning || _selectedCriterion == null || _session == null) return;

            string err;
            if (!TryCommitTableEditsToCriterion(_selectedCriterion, out err))
            {
                MessageHelper.Error(this, err, "Bảng phân loại không hợp lệ (2a)");
                return;
            }

            StandardizationScale scale = GetSelectedScale();
            Cursor prev = this.Cursor;
            this.Cursor = Cursors.WaitCursor;
            try
            {
                StandardizationResult res = StandardizationService.Preview(
                    _selectedCriterion,
                    _session.Map,
                    _resolvedGdbPath,
                    scale);

                if (!res.Success)
                {
                    ClearPreviewPlaceholder(res.Message);
                    if (res.IsConstantRasterError)
                    {
                        MessageHelper.Warn(this, res.Message, "Cảnh báo chuẩn hóa Min–Max (3a)");
                    }
                    else
                    {
                        MessageHelper.Error(this, res.Message, "Không thể xem trước chuẩn hóa");
                    }
                    return;
                }

                ShowPreviewResult(res, _selectedCriterion, scale);
                if (!string.IsNullOrEmpty(res.WarningMessage))
                {
                    MessageHelper.Warn(this, res.WarningMessage, "Cảnh báo xem trước");
                }
            }
            finally
            {
                this.Cursor = prev;
            }
        }

        private void ApplySelected()
        {
            if (_isRunning || _selectedCriterion == null || _session == null) return;

            string weightReason;
            if (!SuitabilityMapService.AreWeightsReady(_session.CurrentScenario, out weightReason))
            {
                MessageHelper.Warn(this, weightReason, "Chưa đủ điều kiện chạy UC13");
                return;
            }

            string err;
            if (!TryCommitTableEditsToCriterion(_selectedCriterion, out err))
            {
                MessageHelper.Error(this, err, "Bảng phân loại không hợp lệ (2a)");
                return;
            }

            StandardizationScale scale = GetSelectedScale();
            _resolvedGdbPath = WorkspaceHelper.ResolveOutputGdbPath(_session.CurrentScenario.Environment);

            _isRunning = true;
            Cursor prev = this.Cursor;
            this.Cursor = Cursors.WaitCursor;
            SetBusyUi(true);
            try
            {
                StandardizationResult res = StandardizationService.ApplyAndSave(
                    _selectedCriterion,
                    _session.CurrentScenario,
                    _session.Map,
                    _resolvedGdbPath,
                    scale,
                    generatePreview: true);

                if (!res.Success)
                {
                    ClearPreviewPlaceholder(res.Message);
                    if (res.IsConstantRasterError)
                    {
                        MessageHelper.Warn(this, res.Message, "Cảnh báo chuẩn hóa Min–Max (3a)");
                    }
                    else
                    {
                        MessageHelper.Error(this, res.Message, "Lỗi chuẩn hóa tiêu chí");
                    }
                    return;
                }

                ShowPreviewResult(res, _selectedCriterion, scale);
                UpdateCriterionRowStatus(_selectedCriterion);

                if (_refreshMapCallback != null)
                {
                    _refreshMapCallback();
                }
                _session.NotifyScenarioModified();

                string msg = string.Format(
                    ViCulture,
                    "Đã chuẩn hóa tiêu chí {0} → {1} (thang {2}, {3:0.0} s).\nLưu tại: {4}",
                    _selectedCriterion.Code,
                    res.OutputRasterName,
                    GetSelectedScaleLabel(),
                    res.ElapsedSeconds,
                    _resolvedGdbPath);

                if (!string.IsNullOrEmpty(res.WarningMessage))
                {
                    msg += "\n\nCảnh báo: " + res.WarningMessage;
                    MessageHelper.Warn(this, msg, "Chuẩn hóa hoàn tất (có cảnh báo)");
                }
                else
                {
                    MessageHelper.Info(this, msg, "Chuẩn hóa tiêu chí hoàn tất");
                }
            }
            finally
            {
                this.Cursor = prev;
                _isRunning = false;
                SetBusyUi(false);
            }
        }

        private void ApplyAll()
        {
            if (_isRunning || _session == null || _factors.Count == 0) return;

            string weightReason;
            if (!SuitabilityMapService.AreWeightsReady(_session.CurrentScenario, out weightReason))
            {
                MessageHelper.Warn(this, weightReason, "Chưa đủ điều kiện chạy UC13");
                return;
            }

            // Lưu lại chỉnh sửa bảng của tiêu chí đang chọn trước khi chạy tất cả
            if (_selectedCriterion != null)
            {
                string err;
                if (!TryCommitTableEditsToCriterion(_selectedCriterion, out err))
                {
                    MessageHelper.Error(this, err, "Bảng phân loại không hợp lệ (2a)");
                    return;
                }
            }

            StandardizationScale scale = GetSelectedScale();
            _resolvedGdbPath = WorkspaceHelper.ResolveOutputGdbPath(_session.CurrentScenario.Environment);

            int okCount = 0;
            var errors = new List<string>();
            var warnings = new List<string>();
            StandardizationResult lastPreviewRes = null;
            Criterion lastPreviewCrit = null;

            _isRunning = true;
            Cursor prev = this.Cursor;
            this.Cursor = Cursors.WaitCursor;
            SetBusyUi(true);
            try
            {
                foreach (Criterion crit in _factors)
                {
                    // Kiểm tra hợp lệ bảng ngưỡng/rời rạc (2a)
                    if (crit.Standardization == StandardizationMethod.PhanLoaiLai)
                    {
                        var rows = (crit.Thresholds ?? new List<ThresholdRange>())
                            .Select((t, i) => new ThresholdRowInput
                            {
                                RowIndex = i,
                                FromText = t.FromValue.ToString(CultureInfo.InvariantCulture),
                                ToText = t.ToValue.HasValue ? t.ToValue.Value.ToString(CultureInfo.InvariantCulture) : "∞",
                                ScoreText = t.Score.ToString(CultureInfo.InvariantCulture)
                            }).ToList();
                        var check = CriteriaValidationService.ValidateThresholds(rows, CriterionType.NhanTo);
                        if (!check.IsValid)
                        {
                            errors.Add(crit.Code + ": " + check.ErrorMessage);
                            continue;
                        }
                    }
                    else if (crit.Standardization == StandardizationMethod.BangGiaTriRoiRac)
                    {
                        var rows = (crit.DiscreteMappings ?? new List<DiscreteValueMapping>())
                            .Select((d, i) => new DiscreteRowInput
                            {
                                RowIndex = i,
                                ValueText = d.Value.ToString(CultureInfo.InvariantCulture),
                                LabelText = d.Label ?? string.Empty,
                                ScoreText = d.Score.ToString(CultureInfo.InvariantCulture)
                            }).ToList();
                        var check = CriteriaValidationService.ValidateDiscreteMappings(rows, CriterionType.NhanTo);
                        if (!check.IsValid)
                        {
                            errors.Add(crit.Code + ": " + check.ErrorMessage);
                            continue;
                        }
                    }

                    bool isSelected = crit == _selectedCriterion;
                    StandardizationResult res = StandardizationService.ApplyAndSave(
                        crit,
                        _session.CurrentScenario,
                        _session.Map,
                        _resolvedGdbPath,
                        scale,
                        generatePreview: isSelected);

                    if (res.Success)
                    {
                        okCount++;
                        if (!string.IsNullOrEmpty(res.WarningMessage))
                        {
                            warnings.Add(crit.Code + ": " + res.WarningMessage);
                        }
                        if (isSelected)
                        {
                            lastPreviewRes = res;
                            lastPreviewCrit = crit;
                        }
                    }
                    else
                    {
                        errors.Add(crit.Code + ": " + res.Message);
                        res.PreviewBitmap?.Dispose();
                    }

                    UpdateCriterionRowStatus(crit);
                    Application.DoEvents();
                }

                if (lastPreviewRes != null && lastPreviewCrit != null)
                {
                    ShowPreviewResult(lastPreviewRes, lastPreviewCrit, scale);
                }

                if (okCount > 0 && _refreshMapCallback != null)
                {
                    _refreshMapCallback();
                }
                _session.NotifyScenarioModified();

                string summary = string.Format(
                    "Đã hoàn tất chuẩn hóa tiêu chí (UC13.2) theo thang {0}.\n• Thành công: {1}/{2}\n• Lỗi/bỏ qua: {3}\n• Cảnh báo: {4}\n\nLưu tại: {5}",
                    GetSelectedScaleLabel(),
                    okCount,
                    _factors.Count,
                    errors.Count,
                    warnings.Count,
                    _resolvedGdbPath);

                if (warnings.Count > 0)
                {
                    summary += "\n\nCảnh báo:\n• " + string.Join("\n• ", warnings);
                }

                if (errors.Count > 0)
                {
                    summary += "\n\nTiêu chí lỗi:\n• " + string.Join("\n• ", errors);
                    MessageHelper.Warn(this, summary, "Chuẩn hóa hoàn tất (có lỗi)");
                }
                else
                {
                    MessageHelper.Info(this, summary, "Chuẩn hóa tất cả hoàn tất");
                }
            }
            finally
            {
                this.Cursor = prev;
                _isRunning = false;
                SetBusyUi(false);
            }
        }

        private void ShowPreviewResult(StandardizationResult res, Criterion crit, StandardizationScale scale)
        {
            if (_pbPreview.Image != null)
            {
                Image old = _pbPreview.Image;
                _pbPreview.Image = null;
                old.Dispose();
            }

            _pbPreview.Image = res.PreviewBitmap;
            _pbPreview.Visible = true;
            _pnlLegend.Visible = true;
            this.picViewLbl.Visible = false;
            _pbPreview.BringToFront();
            _pnlLegend.BringToFront();

            UpdateLegendLabels();
            _lblStats.Text = string.Format(
                ViCulture,
                "{0} | Gốc: [{1:0.##} – {2:0.##}] → Chuẩn hóa: [{3:0.##} – {4:0.##}] | {5:N0} ô hợp lệ | {6:0.00} s",
                crit.Code,
                res.InputMin,
                res.InputMax,
                res.OutputMin,
                res.OutputMax,
                res.ValidCount,
                res.ElapsedSeconds);
        }

        private void ClearPreviewPlaceholder(string message)
        {
            if (_pbPreview.Image != null)
            {
                Image old = _pbPreview.Image;
                _pbPreview.Image = null;
                old.Dispose();
            }
            _pbPreview.Visible = false;
            _pnlLegend.Visible = false;
            this.picViewLbl.Text = message;
            this.picViewLbl.Visible = true;
            this.picViewLbl.BringToFront();
        }

        private void UpdateLegendLabels()
        {
            bool is01 = GetSelectedScale() == StandardizationScale.Scale0To1;
            string[] labels = is01
                ? new[] { "0,0–0,2", "0,2–0,4", "0,4–0,6", "0,6–0,8", "0,8–1,0" }
                : new[] { "1 (Rất thấp)", "2", "3", "4", "5 (Rất cao)" };

            for (int i = 0; i < 5; i++)
            {
                Control[] found = _pnlLegend.Controls.Find("lblLegend_" + i, searchAllChildren: true);
                if (found.Length > 0)
                {
                    found[0].Text = labels[i];
                }
            }
        }

        private string GetCriterionStatusText(Criterion c)
        {
            if (!string.IsNullOrWhiteSpace(c.StandardizedRasterName) &&
                !string.IsNullOrWhiteSpace(_resolvedGdbPath) &&
                WorkspaceHelper.DatasetExistsInFileGdb(_resolvedGdbPath, c.StandardizedRasterName))
            {
                return string.IsNullOrWhiteSpace(c.StandardizedScale)
                    ? "Đã chuẩn hóa"
                    : "Đã chuẩn hóa (" + c.StandardizedScale.Replace("-", "–") + ")";
            }

            string inputPath;
            string err;
            if (!StandardizationService.TryResolveInputRaster(c, _session.Map, _resolvedGdbPath, out inputPath, out err))
            {
                return "Chưa tạo lớp (UC13.1)";
            }

            return "Chưa";
        }

        private void UpdateCriterionRowStatus(Criterion c)
        {
            foreach (DataGridViewRow row in this.dgvCriteria.Rows)
            {
                if (row.Tag == c)
                {
                    string statusText = GetCriterionStatusText(c);
                    row.Cells[this.dgvCriteria_Status.Index].Value = statusText;
                    ApplyRowStatusColor(row, statusText);
                    break;
                }
            }
        }

        private void ApplyRowStatusColor(DataGridViewRow row, string statusText)
        {
            if (statusText.StartsWith("Đã chuẩn hóa", StringComparison.OrdinalIgnoreCase))
            {
                row.Cells[this.dgvCriteria_Status.Index].Style.ForeColor = Color.FromArgb(20, 110, 40);
                row.DefaultCellStyle.BackColor = Color.FromArgb(236, 249, 238);
            }
            else if (statusText.StartsWith("Chưa tạo", StringComparison.OrdinalIgnoreCase))
            {
                row.Cells[this.dgvCriteria_Status.Index].Style.ForeColor = Color.DarkRed;
                row.DefaultCellStyle.BackColor = Color.FromArgb(255, 238, 238);
            }
            else
            {
                row.Cells[this.dgvCriteria_Status.Index].Style.ForeColor = Color.FromArgb(90, 90, 90);
                row.DefaultCellStyle.BackColor = Color.White;
            }
        }

        private StandardizationScale GetSelectedScale()
        {
            return this.cboScaleBar.SelectedIndex == 1
                ? StandardizationScale.Scale0To1
                : StandardizationScale.Scale1To5;
        }

        private string GetSelectedScaleLabel()
        {
            return StandardizationService.GetScaleLabel(GetSelectedScale());
        }

        private void SetBusyUi(bool busy)
        {
            this.btnPreview.Enabled = !busy;
            this.btnApply.Enabled = !busy;
            this.btnAll.Enabled = !busy;
            this.cboCriterion.Enabled = !busy;
            this.cboScaleBar.Enabled = !busy;
            this.dgvCriteria.Enabled = !busy;
            this.dgvThreshold.Enabled = !busy;

            var suitForm = this.FindForm() as FrmSuitabilityMap;
            if (suitForm != null)
            {
                suitForm.SetBusyState(busy);
            }
        }
    }
}
