using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using FloodProject.Models;
using FloodProject.Services;
using FloodProject.Utils;

namespace FloodProject.Forms
{
    /// <summary>
    /// Trình hướng dẫn xây dựng bản đồ thích nghi gồm 4 tab (UC13):
    /// Tab 1 (UC13.1) đã triển khai thật; các tab 2–4 sẽ triển khai ở các bước tiếp theo.
    /// </summary>
    public partial class FrmSuitabilityMap : Form
    {
        private static readonly CultureInfo ViCulture = CultureInfo.GetCultureInfo("vi-VN");

        private readonly AnalysisSession _session;
        private readonly Action _refreshMapCallback;

        public FrmSuitabilityMap()
            : this(AnalysisSession.Instance, null)
        {
        }

        public FrmSuitabilityMap(AnalysisSession session, Action refreshMapCallback = null)
        {
            InitializeComponent();
            _session = session ?? AnalysisSession.Instance;
            _refreshMapCallback = refreshMapCallback;

            this.btnWeights.Click += (s, e) => OpenWeightsDialog();
            this.FormClosing += FrmSuitabilityMap_FormClosing;
            _session.ScenarioChanged += Session_ScenarioChanged;
            this.FormClosed += (s, e) => _session.ScenarioChanged -= Session_ScenarioChanged;

            this.ucCreateCriterionLayer.BindSession(_session, _refreshMapCallback);
            this.ucStandardize.BindSession(_session, _refreshMapCallback);
            this.ucConstraints.BindSession(_session, _refreshMapCallback);
            this.ucOverlay.BindSession(_session, _refreshMapCallback);
            this.tabSteps.SelectedIndexChanged += (s, e) =>
            {
                if (this.tabSteps.SelectedTab == this.tpStandard && !this.ucStandardize.IsRunning)
                {
                    this.ucStandardize.RefreshView();
                }
                else if (this.tabSteps.SelectedTab == this.tpConstraints && !this.ucConstraints.IsRunning)
                {
                    this.ucConstraints.RefreshView();
                }
                else if (this.tabSteps.SelectedTab == this.tpOverlay && !this.ucOverlay.IsRunning)
                {
                    this.ucOverlay.RefreshView();
                }
            };
            RefreshScenarioHeader();
        }

        public static FrmSuitabilityMap Create(int tab)
        {
            var f = new FrmSuitabilityMap();
            if (tab >= 0 && tab < f.tabSteps.TabCount)
            {
                f.tabSteps.SelectedIndex = tab;
            }
            return f;
        }

        internal void SetBusyState(bool isBusy)
        {
            this.btnWeights.Enabled = !isBusy;
            this.btnClose.Enabled = !isBusy;
        }

        private void Session_ScenarioChanged(object sender, EventArgs e)
        {
            if (this.IsDisposed) return;
            RefreshScenarioHeader();
            if (!this.ucCreateCriterionLayer.IsRunning && !this.ucStandardize.IsRunning && !this.ucConstraints.IsRunning && !this.ucOverlay.IsRunning)
            {
                this.ucCreateCriterionLayer.RefreshView();
                this.ucStandardize.RefreshView();
                this.ucConstraints.RefreshView();
                this.ucOverlay.RefreshView();
            }
        }

        private void RefreshScenarioHeader()
        {
            Scenario scenario = _session.CurrentScenario;
            AnalysisEnvironment env = scenario.Environment ?? AnalysisEnvironment.CreateDefault();

            bool isWeightWarning;
            string weightText = ScenarioService.FormatWeightSummary(scenario, out isWeightWarning);

            this.lblScenario.Text = string.Format(
                ViCulture,
                "Kịch bản: {0}   ·   Môi trường: {1}, {2:0.#} m, {3}   ·   Trọng số: {4}",
                scenario.DisplayTitle,
                string.IsNullOrWhiteSpace(env.ExtentLayer) ? "—" : env.ExtentLayer,
                env.CellSizeMeters,
                string.IsNullOrWhiteSpace(env.CoordinateSystemCode) ? "—" : env.CoordinateSystemCode,
                weightText);

            string reason;
            bool ready = SuitabilityMapService.AreWeightsReady(scenario, out reason);
            this.lblScenario.ForeColor = (ready && !isWeightWarning)
                ? Color.FromArgb(31, 78, 121)
                : Color.DarkRed;
        }

        private void OpenWeightsDialog()
        {
            if (this.ucCreateCriterionLayer.IsRunning || this.ucStandardize.IsRunning || this.ucConstraints.IsRunning || this.ucOverlay.IsRunning) return;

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

            RefreshScenarioHeader();
            this.ucCreateCriterionLayer.RefreshView();
            this.ucStandardize.RefreshView();
            this.ucConstraints.RefreshView();
            this.ucOverlay.RefreshView();
        }

        private void FrmSuitabilityMap_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (this.ucOverlay.IsRunning)
            {
                MessageHelper.Warn(this, "Đang chạy chồng xếp bản đồ thích nghi. Vui lòng chờ hoàn tất trước khi đóng.", "Đang xử lý");
                e.Cancel = true;
                return;
            }
            if (this.ucConstraints.IsRunning)
            {
                MessageHelper.Warn(this, "Đang tạo lớp ràng buộc tổng hợp. Vui lòng chờ hoàn tất trước khi đóng.", "Đang xử lý");
                e.Cancel = true;
                return;
            }
            if (this.ucStandardize.IsRunning)
            {
                MessageHelper.Warn(this, "Đang chạy chuẩn hóa tiêu chí. Vui lòng chờ hoàn tất trước khi đóng.", "Đang xử lý");
                e.Cancel = true;
                return;
            }
            if (this.ucCreateCriterionLayer.IsRunning)
            {
                bool stop = MessageHelper.Ask(
                    this,
                    "Đang chạy tạo lớp tiêu chí. Bạn có muốn dừng sau bước hiện tại không?",
                    "Đang xử lý",
                    MessageBoxButtons.YesNo) == DialogResult.Yes;
                if (stop)
                {
                    this.ucCreateCriterionLayer.RequestCancel();
                }
                e.Cancel = true;
            }
        }
    }
}
