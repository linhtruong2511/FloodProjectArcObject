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
    /// Tab 3 của FrmSuitabilityMap – Tạo lớp ràng buộc tổng hợp C_total = Π cj (UC13.3 / RQ-06).
    /// </summary>
    public partial class UcConstraints : UserControl
    {
        private static readonly CultureInfo ViCulture = CultureInfo.GetCultureInfo("vi-VN");

        private AnalysisSession _session;
        private Action _refreshMapCallback;
        private List<ConstraintPlanItem> _planItems = new List<ConstraintPlanItem>();
        private string _resolvedGdbPath = string.Empty;
        private bool _isLoading;
        private bool _isRunning;
        private PictureBox _pbPreview;

        public bool IsRunning
        {
            get { return _isRunning; }
        }

        public UcConstraints()
        {
            InitializeComponent();
            InitializePreviewBox();
            ConfigureGrid();
            WireEvents();
            this.lblWarning.Visible = false;
            this.txtConsidered.Text = "—";
            this.txtExcluded.Text = "—";
        }

        public void BindSession(AnalysisSession session, Action refreshMapCallback = null)
        {
            _session = session ?? AnalysisSession.Instance;
            _refreshMapCallback = refreshMapCallback;
            RefreshView();
        }

        private void InitializePreviewBox()
        {
            _pbPreview = new PictureBox
            {
                Dock = DockStyle.Fill,
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.FromArgb(245, 245, 240),
                Visible = false
            };
            this.picCtotal.Controls.Add(_pbPreview);
            _pbPreview.BringToFront();
            this.picCtotalLbl.BringToFront();
        }

        private void ConfigureGrid()
        {
            this.dgvConstraints.ReadOnly = false;
            foreach (DataGridViewColumn col in this.dgvConstraints.Columns)
            {
                col.ReadOnly = !string.Equals(col.Name, this.dgvConstraints_Create.Name, StringComparison.Ordinal);
                col.SortMode = DataGridViewColumnSortMode.NotSortable;
            }
            this.dgvConstraints.EditMode = DataGridViewEditMode.EditOnEnter;
        }

        private void WireEvents()
        {
            this.dgvConstraints.CurrentCellDirtyStateChanged += (s, e) =>
            {
                if (this.dgvConstraints.IsCurrentCellDirty)
                {
                    this.dgvConstraints.CommitEdit(DataGridViewDataErrorContexts.Commit);
                }
            };

            this.numCorridor.ValueChanged += (s, e) =>
            {
                if (!_isLoading && !_isRunning) UpdateConditionLabels();
            };
            this.numSlope.ValueChanged += (s, e) =>
            {
                if (!_isLoading && !_isRunning) UpdateConditionLabels();
            };

            this.btnCreate.Click += (s, e) => RunCreateConstraints();
        }

        public void RefreshView()
        {
            if (_session == null || _isRunning) return;

            Scenario scenario = _session.CurrentScenario;
            AnalysisEnvironment env = scenario.Environment ?? AnalysisEnvironment.CreateDefault();
            _resolvedGdbPath = WorkspaceHelper.ResolveOutputGdbPath(env);

            _isLoading = true;
            try
            {
                decimal corridor = Convert.ToDecimal(ConstraintService.ReadDefaultCorridorMeters(scenario));
                if (corridor < this.numCorridor.Minimum) corridor = this.numCorridor.Minimum;
                if (corridor > this.numCorridor.Maximum) corridor = this.numCorridor.Maximum;
                this.numCorridor.Value = corridor;

                decimal slope = Convert.ToDecimal(ConstraintService.ReadDefaultMaxSlopeDegrees(scenario));
                if (slope < this.numSlope.Minimum) slope = this.numSlope.Minimum;
                if (slope > this.numSlope.Maximum) slope = this.numSlope.Maximum;
                this.numSlope.Value = slope;

                _planItems = ConstraintService.PlanConstraints(
                    scenario,
                    _session.Map,
                    _resolvedGdbPath,
                    (double)this.numCorridor.Value,
                    (double)this.numSlope.Value);

                this.dgvConstraints.Rows.Clear();
                foreach (ConstraintPlanItem item in _planItems)
                {
                    int rIdx = this.dgvConstraints.Rows.Add(
                        item.DefaultSelected,
                        item.Criterion.Code,
                        item.Criterion.Name,
                        item.Criterion.SourceLayer,
                        item.ConditionDisplay,
                        item.InitialStatus);

                    DataGridViewRow row = this.dgvConstraints.Rows[rIdx];
                    row.Tag = item;
                    ApplyRowStyle(row, item.HasInputError, item.AlreadyExists);
                }

                bool hasCorridor = ConstraintService.FindCorridorCriterion(scenario) != null;
                bool hasSlope = ConstraintService.FindSlopeCriterion(scenario) != null;
                this.numCorridor.Enabled = hasCorridor;
                this.numSlope.Enabled = hasSlope;

                string compositeName = ConstraintService.GetCompositeRasterName(scenario);
                string[] codes = _planItems.Select(p => p.Criterion.Code).ToArray();
                this.txtFormula.Text = codes.Length > 0
                    ? compositeName + " = " + string.Join(" × ", codes) + " (0 = loại trừ, 1 = được xét)"
                    : "Chưa có tiêu chí ràng buộc nào trong kịch bản.";
            }
            finally
            {
                _isLoading = false;
            }

            string weightReason;
            bool weightsReady = SuitabilityMapService.AreWeightsReady(scenario, out weightReason);
            this.btnCreate.Enabled = weightsReady && _planItems.Any(p => !p.HasInputError);
        }

        private void UpdateConditionLabels()
        {
            double corridor = (double)this.numCorridor.Value;
            double slope = (double)this.numSlope.Value;

            foreach (DataGridViewRow row in this.dgvConstraints.Rows)
            {
                var item = row.Tag as ConstraintPlanItem;
                if (item == null) continue;
                item.ConditionDisplay = ConstraintService.FormatCondition(item.Criterion, item.Kind, corridor, slope);
                row.Cells[this.dgvConstraints_Condition.Index].Value = item.ConditionDisplay;
            }
        }

        private void RunCreateConstraints()
        {
            if (_isRunning || _session == null) return;

            Scenario scenario = _session.CurrentScenario;
            string weightReason;
            if (!SuitabilityMapService.AreWeightsReady(scenario, out weightReason))
            {
                MessageHelper.Warn(this, weightReason, "Chưa đủ điều kiện chạy UC13");
                return;
            }

            var selected = new List<ConstraintPlanItem>();
            foreach (DataGridViewRow row in this.dgvConstraints.Rows)
            {
                var item = row.Tag as ConstraintPlanItem;
                if (item == null) continue;
                bool isChecked = Convert.ToBoolean(row.Cells[this.dgvConstraints_Create.Index].Value ?? false);
                if (isChecked) selected.Add(item);
            }

            if (selected.Count == 0)
            {
                MessageHelper.Warn(this, "Vui lòng chọn ít nhất một tiêu chí ràng buộc.", "Chưa chọn ràng buộc");
                return;
            }

            double corridor = (double)this.numCorridor.Value;
            double slope = (double)this.numSlope.Value;
            _resolvedGdbPath = WorkspaceHelper.ResolveOutputGdbPath(scenario.Environment);

            _isRunning = true;
            SetBusyUi(true);
            Cursor prev = this.Cursor;
            this.Cursor = Cursors.WaitCursor;
            try
            {
                CompositeConstraintResult res = ConstraintService.CreateCompositeConstraints(
                    scenario,
                    selected,
                    _session.Map,
                    _resolvedGdbPath,
                    corridor,
                    slope);

                // Cập nhật trạng thái từng dòng ràng buộc
                foreach (SingleConstraintResult sr in res.IndividualResults)
                {
                    foreach (DataGridViewRow row in this.dgvConstraints.Rows)
                    {
                        if (row.Tag == sr.PlanItem)
                        {
                            row.Cells[this.dgvConstraints_Status.Index].Value = sr.Success
                                ? "Đã tạo"
                                : "Lỗi – bỏ qua";
                            ApplyRowStyle(row, !sr.Success, sr.Success);
                            break;
                        }
                    }
                }

                if (!res.Success)
                {
                    this.lblWarning.Visible = false;
                    MessageHelper.Error(this, res.Message, "Lỗi tạo ràng buộc (UC13.3)");
                    return;
                }

                this.txtFormula.Text = res.FormulaText;
                this.txtConsidered.Text = string.Format(
                    ViCulture,
                    "{0:N0} ô  ({1:0.0} %  ·  {2:N1} ha)",
                    res.ConsideredCount,
                    res.ConsideredPercent,
                    res.ConsideredHectares);
                this.txtExcluded.Text = string.Format(
                    ViCulture,
                    "{0:N0} ô  ({1:0.0} %  ·  {2:N1} ha)",
                    res.ExcludedCount,
                    res.ExcludedPercent,
                    res.ExcludedHectares);

                ShowPreview(res.PreviewBitmap);
                this.lblWarning.Visible = res.IsAllZeroWarning;

                if (_refreshMapCallback != null)
                {
                    _refreshMapCallback();
                }
                _session.NotifyScenarioModified();

                if (res.IsAllZeroWarning)
                {
                    MessageHelper.Warn(
                        this,
                        "Lớp ràng buộc tổng hợp C_total toàn giá trị 0 (không còn ô đất nào được xét).\nVui lòng xem lại ngưỡng hành lang sông hoặc độ dốc tối đa.",
                        "Cảnh báo ràng buộc (2a)");
                }
                else
                {
                    string summary = string.Format(
                        ViCulture,
                        "Đã tạo lớp ràng buộc tổng hợp {0} ({1:0.0} s).\n• Được xét (=1): {2:N0} ô ({3:0.0} % – {4:N1} ha)\n• Loại trừ (=0): {5:N0} ô ({6:0.0} % – {7:N1} ha)\n\nLưu tại: {8}",
                        res.OutputRasterName,
                        res.ElapsedSeconds,
                        res.ConsideredCount,
                        res.ConsideredPercent,
                        res.ConsideredHectares,
                        res.ExcludedCount,
                        res.ExcludedPercent,
                        res.ExcludedHectares,
                        _resolvedGdbPath);

                    if (res.Errors.Count > 0)
                    {
                        summary += "\n\nLưu ý:\n• " + string.Join("\n• ", res.Errors);
                        MessageHelper.Warn(this, summary, "Tạo ràng buộc hoàn tất (có lỗi)");
                    }
                    else
                    {
                        MessageHelper.Info(this, summary, "Tạo ràng buộc hoàn tất");
                    }
                }
            }
            finally
            {
                this.Cursor = prev;
                _isRunning = false;
                SetBusyUi(false);
            }
        }

        private void ShowPreview(Bitmap bmp)
        {
            if (_pbPreview.Image != null)
            {
                Image old = _pbPreview.Image;
                _pbPreview.Image = null;
                old.Dispose();
            }
            _pbPreview.Image = bmp;
            _pbPreview.Visible = bmp != null;
            this.picCtotalLbl.Visible = bmp == null;
            if (bmp != null) _pbPreview.BringToFront();
        }

        private void ApplyRowStyle(DataGridViewRow row, bool hasError, bool isDone)
        {
            if (hasError)
            {
                row.Cells[this.dgvConstraints_Create.Index].ReadOnly = true;
                row.DefaultCellStyle.BackColor = Color.FromArgb(255, 232, 232);
                row.Cells[this.dgvConstraints_Status.Index].Style.ForeColor = Color.DarkRed;
            }
            else if (isDone)
            {
                row.Cells[this.dgvConstraints_Create.Index].ReadOnly = false;
                row.DefaultCellStyle.BackColor = Color.FromArgb(236, 249, 238);
                row.Cells[this.dgvConstraints_Status.Index].Style.ForeColor = Color.FromArgb(20, 110, 40);
            }
            else
            {
                row.Cells[this.dgvConstraints_Create.Index].ReadOnly = false;
                row.DefaultCellStyle.BackColor = Color.White;
                row.Cells[this.dgvConstraints_Status.Index].Style.ForeColor = Color.FromArgb(80, 80, 80);
            }
        }

        private void SetBusyUi(bool busy)
        {
            this.btnCreate.Enabled = !busy;
            this.dgvConstraints.Enabled = !busy;
            this.numCorridor.Enabled = !busy && ConstraintService.FindCorridorCriterion(_session?.CurrentScenario) != null;
            this.numSlope.Enabled = !busy && ConstraintService.FindSlopeCriterion(_session?.CurrentScenario) != null;

            var suitForm = this.FindForm() as FrmSuitabilityMap;
            if (suitForm != null)
            {
                suitForm.SetBusyState(busy);
            }
        }
    }
}
