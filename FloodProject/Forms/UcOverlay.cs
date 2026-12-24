using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using ESRI.ArcGIS.Carto;
using FloodProject.Models;
using FloodProject.Services;
using FloodProject.Utils;

namespace FloodProject.Forms
{
    /// <summary>
    /// Tab 4 của FrmSuitabilityMap – Chồng xếp có trọng số &amp; lập bản đồ thích nghi (UC13.4 / RQ-08).
    /// </summary>
    public partial class UcOverlay : UserControl
    {
        private static readonly CultureInfo ViCulture = CultureInfo.GetCultureInfo("vi-VN");

        private AnalysisSession _session;
        private Action _refreshMapCallback;
        private OverlayInputCheckResult _lastCheck;
        private string _resolvedGdbPath = string.Empty;
        private bool _isRunning;

        public bool IsRunning
        {
            get { return _isRunning; }
        }

        public UcOverlay()
        {
            InitializeComponent();
            ConfigureGridsAndChart();
            WireEvents();
        }

        public void BindSession(AnalysisSession session, Action refreshMapCallback = null)
        {
            _session = session ?? AnalysisSession.Instance;
            _refreshMapCallback = refreshMapCallback;
            RefreshView();
        }

        private void ConfigureGridsAndChart()
        {
            foreach (DataGridViewColumn col in this.dgvThresholdS.Columns)
            {
                col.SortMode = DataGridViewColumnSortMode.NotSortable;
            }
            this.dgvThresholdS_Color.ReadOnly = true;
            this.dgvThresholdS_Level.ReadOnly = true;
            this.dgvThresholdS_From.ReadOnly = false;
            this.dgvThresholdS_To.ReadOnly = false;
            this.dgvThresholdS.EditMode = DataGridViewEditMode.EditOnEnter;

            foreach (DataGridViewColumn col in this.dgvArea.Columns)
            {
                col.SortMode = DataGridViewColumnSortMode.NotSortable;
                col.ReadOnly = true;
            }
            this.dgvArea_Area.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            this.dgvArea_Pct.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            // Đồng bộ biên khi người dùng sửa ngưỡng phân mức S
            this.dgvThresholdS.CellEndEdit += DgvThresholdS_CellEndEdit;

            if (this.chtArea.ChartAreas.Count > 0)
            {
                ChartArea ca = this.chtArea.ChartAreas[0];
                ca.AxisX.MajorGrid.Enabled = false;
                ca.AxisY.MajorGrid.LineColor = Color.FromArgb(230, 230, 230);
                ca.AxisY.Title = "Diện tích (ha)";
                ca.AxisX.LabelStyle.Font = new Font("Segoe UI", 8.5F);
            }
            if (this.chtArea.Legends.Count > 0)
            {
                this.chtArea.Legends[0].Enabled = false;
            }
        }

        private void WireEvents()
        {
            this.btnRun.Click += (s, e) => RunOverlay();
            this.btnSymbology.Click += (s, e) => OpenRasterSymbology();
            this.btnViewMap.Click += (s, e) => ViewOnMainMap();
        }

        public void RefreshView()
        {
            if (_session == null || _isRunning) return;

            Scenario scenario = _session.CurrentScenario;
            AnalysisEnvironment env = scenario.Environment ?? AnalysisEnvironment.CreateDefault();
            _resolvedGdbPath = WorkspaceHelper.ResolveOutputGdbPath(env);

            _lastCheck = OverlayService.ValidateInputs(scenario, _session.Map, _resolvedGdbPath);

            ApplyCheckLabel(this.lblK1, _lastCheck.AllStandardizedReady, _lastCheck.StandardizedMessage);
            ApplyCheckLabel(this.lblK2, _lastCheck.ConstraintReady, _lastCheck.ConstraintMessage);
            ApplyCheckLabel(this.lblK3, _lastCheck.WeightsReady, _lastCheck.WeightsMessage);

            // Hiển thị vector trọng số hiện tại
            List<Criterion> factors = (scenario.Criteria ?? new List<Criterion>())
                .Where(c => c.Type == CriterionType.NhanTo)
                .ToList();
            this.txtW.Text = factors.Any(f => f.Weight.HasValue)
                ? string.Join(" · ", factors.Select(f => string.Format(ViCulture, "{0}: {1:0.000}", f.Code, f.Weight ?? 0.0)))
                : "Chưa áp dụng trọng số";

            // Điền bảng ngưỡng phân mức S (ưu tiên giá trị đã lưu ở Suitability, ngược lại chia mặc định theo thang điểm)
            double[] thresholds = (scenario.Suitability != null &&
                                   scenario.Suitability.LevelThresholds != null &&
                                   scenario.Suitability.LevelThresholds.Count == 3 &&
                                   string.Equals(scenario.Suitability.ScaleCode, _lastCheck.CommonScaleCode, StringComparison.OrdinalIgnoreCase))
                ? scenario.Suitability.LevelThresholds.ToArray()
                : OverlayService.GetDefaultThresholds(_lastCheck.CommonScaleCode);
            double scaleMax = OverlayService.GetScaleMax(_lastCheck.CommonScaleCode);
            PopulateThresholdGrid(thresholds, scaleMax);

            // Nếu kịch bản đã có kết quả thống kê diện tích thì hiển thị lại
            if (scenario.Suitability != null && scenario.Suitability.LevelStats != null && scenario.Suitability.LevelStats.Count > 0)
            {
                PopulateAreaStatsAndChart(scenario.Suitability.LevelStats);
            }
            else
            {
                this.dgvArea.Rows.Clear();
                if (this.chtArea.Series.Count > 0) this.chtArea.Series[0].Points.Clear();
            }

            bool hasLevelLayer = FindSuitabilityLevelLayer(scenario) != null;
            this.btnRun.Enabled = _lastCheck.IsReadyToRun;
            this.btnSymbology.Enabled = hasLevelLayer;
            this.btnViewMap.Enabled = hasLevelLayer;
        }

        private void ApplyCheckLabel(Label label, bool ok, string message)
        {
            label.Text = (ok ? "✔ " : "✖ ") + message;
            label.ForeColor = ok ? Color.FromArgb(46, 125, 50) : Color.DarkRed;
        }

        private void PopulateThresholdGrid(double[] t, double scaleMax)
        {
            this.dgvThresholdS.Rows.Clear();
            AddThresholdRow(4, t[2], scaleMax);
            AddThresholdRow(3, t[1], t[2]);
            AddThresholdRow(2, t[0], t[1]);
            AddThresholdRow(1, 0.0, t[0]);

            // Khóa biên dưới của mức 1 (0,00) và biên trên của mức 4 (scaleMax)
            this.dgvThresholdS.Rows[0].Cells[this.dgvThresholdS_To.Index].ReadOnly = true;
            this.dgvThresholdS.Rows[3].Cells[this.dgvThresholdS_From.Index].ReadOnly = true;
        }

        private void AddThresholdRow(int levelCode, double fromVal, double toVal)
        {
            string hex = OverlayService.GetLevelColorHex(levelCode);
            int idx = this.dgvThresholdS.Rows.Add(
                string.Empty,
                OverlayService.GetLevelName(levelCode),
                fromVal.ToString("0.00", ViCulture),
                toVal.ToString("0.00", ViCulture));
            DataGridViewCell colorCell = this.dgvThresholdS.Rows[idx].Cells[this.dgvThresholdS_Color.Index];
            Color c = ColorTranslator.FromHtml(hex);
            colorCell.Style.BackColor = c;
            colorCell.Style.SelectionBackColor = c;
        }

        private void DgvThresholdS_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || this.dgvThresholdS.Rows.Count != 4) return;
            double parsed;
            if (!TryParseFlexible(Convert.ToString(this.dgvThresholdS.Rows[e.RowIndex].Cells[e.ColumnIndex].Value), out parsed))
            {
                return;
            }
            string formatted = parsed.ToString("0.00", ViCulture);
            this.dgvThresholdS.Rows[e.RowIndex].Cells[e.ColumnIndex].Value = formatted;

            // Tự đồng bộ ranh giới liền kề giữa các dòng (dòng trên = mức cao, dòng dưới = mức thấp)
            if (e.ColumnIndex == this.dgvThresholdS_From.Index && e.RowIndex < 3)
            {
                this.dgvThresholdS.Rows[e.RowIndex + 1].Cells[this.dgvThresholdS_To.Index].Value = formatted;
            }
            else if (e.ColumnIndex == this.dgvThresholdS_To.Index && e.RowIndex > 0)
            {
                this.dgvThresholdS.Rows[e.RowIndex - 1].Cells[this.dgvThresholdS_From.Index].Value = formatted;
            }
        }

        private bool TryReadThresholds(out double[] thresholds, out string errorMessage)
        {
            thresholds = null;
            errorMessage = null;
            this.dgvThresholdS.EndEdit();

            if (this.dgvThresholdS.Rows.Count != 4)
            {
                errorMessage = "Bảng ngưỡng phân mức S phải gồm đủ 4 mức.";
                return false;
            }

            double t1, t2, t3;
            if (!TryParseFlexible(Convert.ToString(this.dgvThresholdS.Rows[2].Cells[this.dgvThresholdS_From.Index].Value), out t1) ||
                !TryParseFlexible(Convert.ToString(this.dgvThresholdS.Rows[1].Cells[this.dgvThresholdS_From.Index].Value), out t2) ||
                !TryParseFlexible(Convert.ToString(this.dgvThresholdS.Rows[0].Cells[this.dgvThresholdS_From.Index].Value), out t3))
            {
                errorMessage = "Giá trị ngưỡng phân mức S phải là số hợp lệ.";
                return false;
            }

            double scaleMax = OverlayService.GetScaleMax(_lastCheck != null ? _lastCheck.CommonScaleCode : "1-5");
            if (t1 <= 0 || !(t1 < t2 && t2 < t3) || t3 >= scaleMax)
            {
                errorMessage = string.Format(
                    ViCulture,
                    "Ba ngưỡng phân mức phải thỏa mãn: 0 < {0:0.00} < {1:0.00} < {2:0.00} < {3:0.00}.",
                    t1, t2, t3, scaleMax);
                return false;
            }

            thresholds = new[] { t1, t2, t3 };
            return true;
        }

        private void RunOverlay()
        {
            if (_isRunning || _session == null) return;

            Scenario scenario = _session.CurrentScenario;
            _resolvedGdbPath = WorkspaceHelper.ResolveOutputGdbPath(scenario.Environment);
            _lastCheck = OverlayService.ValidateInputs(scenario, _session.Map, _resolvedGdbPath);

            if (!_lastCheck.IsReadyToRun)
            {
                RefreshView();
                string msg = !_lastCheck.WeightsReady
                    ? _lastCheck.WeightsMessage
                    : (!_lastCheck.AllStandardizedReady ? _lastCheck.StandardizedMessage : _lastCheck.ConstraintMessage);
                MessageHelper.Warn(this, msg, "Chưa đủ điều kiện chồng xếp");
                return;
            }

            double[] thresholds;
            string tErr;
            if (!TryReadThresholds(out thresholds, out tErr))
            {
                MessageHelper.Error(this, tErr, "Ngưỡng phân mức S không hợp lệ");
                return;
            }

            _isRunning = true;
            SetBusyUi(true);
            System.Windows.Forms.Cursor prev = this.Cursor;
            this.Cursor = Cursors.WaitCursor;
            try
            {
                OverlayRunResult res = OverlayService.RunOverlay(
                    scenario,
                    _lastCheck,
                    thresholds,
                    _session.Map,
                    _resolvedGdbPath);

                if (!res.Success)
                {
                    MessageHelper.Error(this, res.Message, "Lỗi chồng xếp bản đồ thích nghi");
                    return;
                }

                PopulateAreaStatsAndChart(res.Suitability.LevelStats);
                this.btnSymbology.Enabled = res.LevelLayerOnMap != null;
                this.btnViewMap.Enabled = res.LevelLayerOnMap != null;

                if (_refreshMapCallback != null)
                {
                    _refreshMapCallback();
                }
                _session.NotifyScenarioModified();

                string summary = string.Format(
                    ViCulture,
                    "Đã hoàn tất chồng xếp bản đồ thích nghi ({0:0.0} s).\n• Lớp chỉ số S: {1} (miền [{2:0.00} – {3:0.00}])\n• Lớp phân 4 mức: {4}\n• Lưu tại: {5}",
                    res.ElapsedSeconds,
                    res.Suitability.ScoreRasterName,
                    res.Suitability.ScoreMin,
                    res.Suitability.ScoreMax,
                    res.Suitability.LevelRasterName,
                    _resolvedGdbPath);

                if (!string.IsNullOrEmpty(res.WarningMessage))
                {
                    summary += "\n\nGhi chú: " + res.WarningMessage;
                    MessageHelper.Info(this, summary, "Bản đồ thích nghi hoàn tất (có ghi chú)");
                }
                else
                {
                    MessageHelper.Info(this, summary, "Bản đồ thích nghi hoàn tất");
                }
            }
            finally
            {
                this.Cursor = prev;
                _isRunning = false;
                SetBusyUi(false);
            }
        }

        private void PopulateAreaStatsAndChart(List<LevelStatistic> stats)
        {
            this.dgvArea.Rows.Clear();
            if (this.chtArea.Series.Count > 0) this.chtArea.Series[0].Points.Clear();

            double totalHa = 0.0;
            foreach (LevelStatistic st in stats)
            {
                totalHa += st.AreaHectares;
                int rIdx = this.dgvArea.Rows.Add(
                    string.Empty,
                    st.LevelName,
                    st.AreaHectares.ToString("N1", ViCulture),
                    st.Percent.ToString("0.0", ViCulture) + " %");

                Color c = ColorTranslator.FromHtml(string.IsNullOrWhiteSpace(st.ColorHex)
                    ? OverlayService.GetLevelColorHex(st.LevelCode)
                    : st.ColorHex);
                DataGridViewCell swatch = this.dgvArea.Rows[rIdx].Cells[this.dgvArea_Color.Index];
                swatch.Style.BackColor = c;
                swatch.Style.SelectionBackColor = c;

                if (this.chtArea.Series.Count > 0)
                {
                    int pIdx = this.chtArea.Series[0].Points.AddXY(st.LevelName, Math.Round(st.AreaHectares, 1));
                    DataPoint dp = this.chtArea.Series[0].Points[pIdx];
                    dp.Color = c;
                    dp.Label = st.Percent.ToString("0.0", ViCulture) + "%";
                }
            }

            int sumIdx = this.dgvArea.Rows.Add(
                string.Empty,
                "Tổng",
                totalHa.ToString("N1", ViCulture),
                "100,0 %");
            this.dgvArea.Rows[sumIdx].DefaultCellStyle.Font = new Font(this.dgvArea.Font, FontStyle.Bold);
        }

        private void OpenRasterSymbology()
        {
            if (_session == null || _isRunning) return;
            IRasterLayer layer = FindSuitabilityLevelLayer(_session.CurrentScenario);
            if (layer == null)
            {
                MessageHelper.Warn(this, "Chưa có lớp bản đồ thích nghi trên bản đồ. Vui lòng nhấn \"Chạy\" trước.", "Chưa có lớp thích nghi");
                return;
            }

            using (var dlg = new FrmRasterSymbology(layer))
            {
                dlg.ShowDialog(this.FindForm());
            }

            if (_refreshMapCallback != null)
            {
                _refreshMapCallback();
            }
        }

        private void ViewOnMainMap()
        {
            if (_session == null || _isRunning) return;
            IRasterLayer layer = FindSuitabilityLevelLayer(_session.CurrentScenario);
            if (layer != null)
            {
                try
                {
                    layer.Visible = true;
                    _session.Map.MoveLayer(layer, 0);
                }
                catch
                {
                    // bỏ qua nếu không đổi được thứ tự lớp
                }
            }

            if (_refreshMapCallback != null)
            {
                _refreshMapCallback();
            }

            Form parent = this.FindForm();
            if (parent != null)
            {
                parent.Close();
            }
        }

        private IRasterLayer FindSuitabilityLevelLayer(Scenario scenario)
        {
            if (_session == null || _session.Map == null || scenario == null) return null;
            string name = (scenario.Suitability != null && !string.IsNullOrWhiteSpace(scenario.Suitability.LevelRasterName))
                ? scenario.Suitability.LevelRasterName
                : OverlayService.GetLevelRasterName(scenario);
            return AnalysisEnvironmentService.FindLayerByName(_session.Map, name) as IRasterLayer;
        }

        private static bool TryParseFlexible(string text, out double value)
        {
            value = 0.0;
            if (string.IsNullOrWhiteSpace(text)) return false;
            string trimmed = text.Trim().Replace(',', '.');
            return double.TryParse(trimmed, NumberStyles.Float, CultureInfo.InvariantCulture, out value);
        }

        private void SetBusyUi(bool busy)
        {
            this.btnRun.Enabled = !busy;
            this.btnSymbology.Enabled = !busy;
            this.btnViewMap.Enabled = !busy;
            this.dgvThresholdS.Enabled = !busy;

            var suitForm = this.FindForm() as FrmSuitabilityMap;
            if (suitForm != null)
            {
                suitForm.SetBusyState(busy);
            }
        }
    }
}
