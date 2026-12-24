using System;
using System.Drawing;
using System.Windows.Forms;
using ESRI.ArcGIS.Carto;
using FloodProject.Models;
using FloodProject.Services;
using FloodProject.Utils;

namespace FloodProject.Forms
{
    /// <summary>
    /// Form quản lý danh mục tiêu chí của kịch bản hiện tại (UC11.1 / RQ-01).
    /// </summary>
    public partial class FrmCriteriaManager : Form
    {
        private readonly AnalysisSession _session;

        public FrmCriteriaManager()
            : this(AnalysisSession.Instance)
        {
        }

        public FrmCriteriaManager(AnalysisSession session)
        {
            InitializeComponent();
            _session = session ?? AnalysisSession.Instance;

            AssignToolbarIcons();
            WireEvents();
            RefreshCriteriaList(null);
        }

        private void AssignToolbarIcons()
        {
            this.tbAdd.Image = AppIcons.Get("GenericAddGreen");
            this.tbEdit.Image = AppIcons.Get("GenericProperties");
            this.tbDelete.Image = AppIcons.Get("GenericDeleteRed");
            this.tbEnvironment.Image = AppIcons.Get("GenericOptions");
            this.tbWeights.Image = AppIcons.Get("GenericCalculator");
            this.tbOpenScenario.Image = AppIcons.Get("GenericOpen");
            this.tbSaveScenario.Image = AppIcons.Get("GenericSave");
        }

        private void WireEvents()
        {
            this.tbAdd.Click += (s, e) => AddCriterion();
            this.tbEdit.Click += (s, e) => EditSelectedCriterion();
            this.tbDelete.Click += (s, e) => DeleteSelectedCriterion();

            // Các nút chuyển tiếp sang UC11.2, UC11.3 và UC12
            this.tbEnvironment.Click += (s, e) =>
            {
                using (var form = new FrmAnalysisEnvironment(_session))
                {
                    form.ShowDialog(this);
                }
                RefreshStatusBar();
            };
            this.tbWeights.Click += (s, e) =>
            {
                if (_session.CurrentScenario.FactorCount < 2)
                {
                    MessageHelper.Warn(
                        this,
                        "Kịch bản hiện tại cần có ít nhất 2 tiêu chí loại nhân tố để xác định trọng số AHP (UC12).",
                        "Chưa đủ tiêu chí nhân tố");
                    return;
                }

                using (var form = new FrmAhpWeights(_session))
                {
                    form.ShowDialog(this);
                }
                RefreshStatusBar();
            };
            this.tbOpenScenario.Click += (s, e) =>
            {
                using (var form = new FrmOpenScenario(_session))
                {
                    if (form.ShowDialog(this) == DialogResult.OK)
                    {
                        RefreshCriteriaList(null);
                    }
                }
            };
            this.tbSaveScenario.Click += (s, e) =>
            {
                using (var form = new FrmSaveScenario(_session))
                {
                    form.ShowDialog(this);
                }
                RefreshStatusBar();
            };

            this.dgvCriteria.SelectionChanged += (s, e) => UpdateActionButtons();
            this.dgvCriteria.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex >= 0) EditSelectedCriterion();
            };

            _session.ScenarioChanged += Session_ScenarioChanged;
            this.FormClosed += (s, e) => _session.ScenarioChanged -= Session_ScenarioChanged;
        }

        private void Session_ScenarioChanged(object sender, EventArgs e)
        {
            if (this.IsDisposed) return;
            RefreshCriteriaList(GetSelectedCriterionCode());
        }

        private void AddCriterion()
        {
            IMap map = _session.Map;
            if (map == null || AnalysisSession.GetMapLayers(map).Count == 0)
            {
                MessageHelper.Warn(
                    this,
                    "Bản đồ hiện chưa có lớp dữ liệu nào.\nVui lòng thêm các lớp nguồn lên bản đồ trước khi khai báo tiêu chí (UC03).",
                    "Chưa có lớp nguồn trên bản đồ");
                return;
            }

            Scenario scenario = _session.CurrentScenario;
            using (var form = new FrmCriterion(map, scenario.Criteria, null))
            {
                if (form.ShowDialog(this) == DialogResult.OK && form.ResultCriterion != null)
                {
                    scenario.AddCriterion(form.ResultCriterion);
                    _session.NotifyScenarioModified();
                    RefreshCriteriaList(form.ResultCriterion.Code);
                }
            }
        }

        private void EditSelectedCriterion()
        {
            Criterion selected = GetSelectedCriterion();
            if (selected == null)
            {
                MessageHelper.Info(this, "Vui lòng chọn một tiêu chí để sửa.", "Sửa tiêu chí");
                return;
            }

            Scenario scenario = _session.CurrentScenario;
            string originalCode = selected.Code;
            using (var form = new FrmCriterion(_session.Map, scenario.Criteria, selected.Clone()))
            {
                if (form.ShowDialog(this) == DialogResult.OK && form.ResultCriterion != null)
                {
                    scenario.UpdateCriterion(originalCode, form.ResultCriterion);
                    _session.NotifyScenarioModified();
                    RefreshCriteriaList(form.ResultCriterion.Code);
                }
            }
        }

        private void DeleteSelectedCriterion()
        {
            Criterion selected = GetSelectedCriterion();
            if (selected == null)
            {
                MessageHelper.Info(this, "Vui lòng chọn một tiêu chí để xóa.", "Xóa tiêu chí");
                return;
            }

            string prompt = selected.Type == CriterionType.NhanTo
                ? string.Format(
                    "Xóa tiêu chí '{0} – {1}' và trọng số liên quan?\nCần tính lại trọng số (UC12) sau khi xóa.",
                    selected.Code,
                    selected.Name)
                : string.Format(
                    "Xóa tiêu chí ràng buộc '{0} – {1}'?",
                    selected.Code,
                    selected.Name);

            DialogResult confirm = MessageHelper.Ask(this, prompt, "Xóa tiêu chí", MessageBoxButtons.YesNo);
            if (confirm != DialogResult.Yes) return;

            if (_session.CurrentScenario.RemoveCriterion(selected.Code))
            {
                _session.NotifyScenarioModified();
                RefreshCriteriaList(null);
            }
        }

        private Criterion GetSelectedCriterion()
        {
            if (this.dgvCriteria.SelectedRows.Count == 0) return null;
            return this.dgvCriteria.SelectedRows[0].Tag as Criterion;
        }

        private string GetSelectedCriterionCode()
        {
            Criterion selected = GetSelectedCriterion();
            return selected != null ? selected.Code : null;
        }

        private void RefreshCriteriaList(string selectCode)
        {
            Scenario scenario = _session.CurrentScenario;
            this.dgvCriteria.Rows.Clear();

            int selectRowIndex = -1;
            foreach (Criterion criterion in scenario.Criteria)
            {
                int rowIndex = this.dgvCriteria.Rows.Add(
                    criterion.Code,
                    criterion.Name,
                    criterion.SourceLayer,
                    criterion.TypeDisplay,
                    criterion.DirectionDisplay,
                    criterion.StandardizationDisplay);

                this.dgvCriteria.Rows[rowIndex].Tag = criterion;

                if (!string.IsNullOrEmpty(selectCode) &&
                    string.Equals(criterion.Code, selectCode, StringComparison.OrdinalIgnoreCase))
                {
                    selectRowIndex = rowIndex;
                }
            }

            if (selectRowIndex >= 0)
            {
                this.dgvCriteria.ClearSelection();
                this.dgvCriteria.Rows[selectRowIndex].Selected = true;
                this.dgvCriteria.CurrentCell = this.dgvCriteria.Rows[selectRowIndex].Cells[0];
            }
            else if (this.dgvCriteria.Rows.Count > 0)
            {
                this.dgvCriteria.ClearSelection();
                this.dgvCriteria.Rows[0].Selected = true;
                this.dgvCriteria.CurrentCell = this.dgvCriteria.Rows[0].Cells[0];
            }

            RefreshStatusBar();
            UpdateActionButtons();
        }

        private void RefreshStatusBar()
        {
            Scenario scenario = _session.CurrentScenario;
            this.Text = "Quản lý bộ tiêu chí – " + scenario.DisplayTitle;
            this.slScenario.Text = "Kịch bản: " + scenario.DisplayTitle;
            this.slCount.Text = string.Format(
                "{0} nhân tố · {1} ràng buộc",
                scenario.FactorCount,
                scenario.ConstraintCount);

            if (scenario.NeedsWeightRecalc)
            {
                this.slNeedCalc.Text = "⚠ Cần tính lại trọng số (UC12)";
                this.slNeedCalc.ForeColor = Color.DarkRed;
                this.slNeedCalc.Visible = true;
            }
            else if (scenario.Status == ScenarioStatus.CanChayLai)
            {
                this.slNeedCalc.Text = "⚠ Cần chạy lại phân tích";
                this.slNeedCalc.ForeColor = Color.DarkOrange;
                this.slNeedCalc.Visible = true;
            }
            else
            {
                this.slNeedCalc.Text = string.Empty;
                this.slNeedCalc.Visible = false;
            }
        }

        private void UpdateActionButtons()
        {
            bool hasSelection = this.dgvCriteria.SelectedRows.Count > 0;
            this.tbEdit.Enabled = hasSelection;
            this.tbDelete.Enabled = hasSelection;
        }
    }
}
