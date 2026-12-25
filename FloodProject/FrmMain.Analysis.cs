using FloodProject.Forms;
using FloodProject.Models;
using FloodProject.Services;
using FloodProject.Utils;

namespace FloodProject
{
    /// <summary>
    /// Kết nối các chức năng Phân tích (UC13 – Xây dựng bản đồ thích nghi, UC14 – Lựa chọn và xếp hạng phương án).
    /// </summary>
    public partial class FrmMain
    {
        private FrmOptionSelection _optionSelectionForm;

        private void InitializeAnalysis()
        {
            this.mnuSuitability.Click += (s, e) => OpenSuitabilityMap();
            this.mnuSelectOption.Click += (s, e) => OpenOptionSelection();
            this.mnuCompareScenarios.Click += (s, e) => OpenCompareScenarios(0);
            this.mnuSensitivity.Click += (s, e) => OpenCompareScenarios(1);
            this.mnuExportReport.Click += (s, e) => OpenExportReport();
        }

        private void OpenSuitabilityMap()
        {
            if (!EnsureProblemManagerAccess()) return;

            Scenario scenario = AnalysisSession.Instance.CurrentScenario;
            if (scenario.Criteria == null || scenario.Criteria.Count == 0)
            {
                MessageHelper.Warn(
                    this,
                    "Kịch bản hiện tại chưa có tiêu chí nào.\nVui lòng mở kịch bản hoặc khai báo tiêu chí ở mục Bài toán → Quản lý tiêu chí (UC11.1).",
                    "Chưa có tiêu chí");
                return;
            }

            using (var form = new FrmSuitabilityMap(AnalysisSession.Instance, RefreshAfterAnalysisLayersChanged))
            {
                form.ShowDialog(this);
            }

            UpdateProblemStatusBar();
            if (_optionSelectionForm != null && !_optionSelectionForm.IsDisposed)
            {
                _optionSelectionForm.LoadFromScenario();
            }
        }

        private void OpenOptionSelection()
        {
            if (!EnsureProblemManagerAccess()) return;

            Scenario scenario = AnalysisSession.Instance.CurrentScenario;
            string gdbPath = WorkspaceHelper.ResolveOutputGdbPath(scenario.Environment);
            string scorePath, levelPath, err;
            if (!OptionSelectionService.HasSuitabilityMap(scenario, gdbPath, out scorePath, out levelPath, out err))
            {
                MessageHelper.Warn(this, err, "Chưa có bản đồ thích nghi");
                return;
            }

            if (_optionSelectionForm != null && !_optionSelectionForm.IsDisposed)
            {
                _optionSelectionForm.LoadFromScenario();
                _optionSelectionForm.BringToFront();
                _optionSelectionForm.Focus();
                return;
            }

            _optionSelectionForm = new FrmOptionSelection(
                AnalysisSession.Instance,
                this.axMapControl1.ActiveView,
                () =>
                {
                    RefreshAfterAnalysisLayersChanged();
                    UpdateProblemStatusBar();
                },
                geom =>
                {
                    try
                    {
                        if (geom != null && this.axMapControl1 != null)
                        {
                            this.axMapControl1.FlashShape(geom, 2, 180, null);
                        }
                    }
                    catch
                    {
                        // bỏ qua lỗi flash nếu không hỗ trợ
                    }
                });
            _optionSelectionForm.FormClosed += (s, e) =>
            {
                _optionSelectionForm = null;
                UpdateProblemStatusBar();
            };
            _optionSelectionForm.Show(this);
        }

        private void OpenCompareScenarios(int initialTab)
        {
            if (!EnsureProblemManagerAccess()) return;

            using (var form = new FrmCompareScenarios(
                AnalysisSession.Instance,
                FindBaseGdbNearMainMap(),
                () =>
                {
                    RefreshAfterAnalysisLayersChanged();
                    UpdateProblemStatusBar();
                },
                initialTab))
            {
                form.ShowDialog(this);
            }

            UpdateProblemStatusBar();
            if (_optionSelectionForm != null && !_optionSelectionForm.IsDisposed)
            {
                _optionSelectionForm.LoadFromScenario();
            }
        }

        private void OpenExportReport()
        {
            if (!EnsureProblemManagerAccess()) return;

            Scenario scenario = AnalysisSession.Instance.CurrentScenario;
            string outputGdbPath = WorkspaceHelper.ResolveOutputGdbPath(scenario.Environment);
            string baseGdbFallback = FindBaseGdbNearMainMap();

            bool hasWeights = scenario.Ahp != null && scenario.Ahp.Weights != null && scenario.Ahp.Weights.Count > 0;
            string scorePath, levelPath, mapErr;
            bool hasSuitability = OptionSelectionService.HasSuitabilityMap(scenario, outputGdbPath, out scorePath, out levelPath, out mapErr);
            bool hasRanking = scenario.OptionSelection != null && scenario.OptionSelection.Options != null && scenario.OptionSelection.Options.Count > 0;

            if (!hasWeights || !hasSuitability || !hasRanking)
            {
                var missing = new System.Collections.Generic.List<string>();
                if (!hasWeights) missing.Add("Trọng số tiêu chí (UC12)");
                if (!hasSuitability) missing.Add("Bản đồ thích nghi (UC13)");
                if (!hasRanking) missing.Add("Bảng xếp hạng phương án (UC14)");

                MessageHelper.Warn(
                    this,
                    "Kịch bản hiện tại còn thiếu kết quả bắt buộc để xuất báo cáo quyết định:\n• " +
                    string.Join("\n• ", missing) +
                    "\n\nVui lòng chạy các bước còn thiếu trước khi xuất báo cáo.",
                    "Chưa đủ dữ liệu báo cáo");
                return;
            }

            using (var form = new FrmExportReport(
                AnalysisSession.Instance,
                this.axPageLayoutControl1 != null ? this.axPageLayoutControl1.PageLayout : null,
                outputGdbPath,
                baseGdbFallback))
            {
                form.ShowDialog(this);
            }
        }

        private string FindBaseGdbNearMainMap()
        {
            ESRI.ArcGIS.Carto.IMap map = this.axMapControl1 != null ? this.axMapControl1.Map : null;
            if (map == null) return null;
            string[] candidates = { "GiaoThong", "DanCu", "VungNgapLichSu", "CoSoHienCo", "DEM_30m", "DoDoc_30m" };
            foreach (string name in candidates)
            {
                ESRI.ArcGIS.Carto.ILayer layer = AnalysisEnvironmentService.FindLayerByName(map, name);
                string path = WorkspaceHelper.GetLayerDatasetPath(layer);
                if (!string.IsNullOrEmpty(path))
                {
                    int idx = path.IndexOf(".gdb", System.StringComparison.OrdinalIgnoreCase);
                    if (idx >= 0) return path.Substring(0, idx + 4);
                }
            }
            return null;
        }

        private void RefreshAfterAnalysisLayersChanged()
        {
            if (_lastTabWasLayout && this.axPageLayoutControl1.PageLayout != null)
            {
                Services.MapDocumentService.SyncMapToPageLayout(
                    this.axMapControl1.Map,
                    this.axPageLayoutControl1.PageLayout);
                if (this.axPageLayoutControl1.ActiveView != null)
                {
                    this.axPageLayoutControl1.ActiveView.Refresh();
                }
            }
            else if (this.axMapControl1.ActiveView != null)
            {
                this.axMapControl1.ActiveView.Refresh();
            }

            this.axTOCControl1.Update();
            MarkDirty();
            RefreshQueryFormsLayerList();
        }
    }
}
