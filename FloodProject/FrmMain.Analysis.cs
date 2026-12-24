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
