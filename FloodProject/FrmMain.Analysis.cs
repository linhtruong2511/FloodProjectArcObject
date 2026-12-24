using FloodProject.Forms;
using FloodProject.Models;
using FloodProject.Utils;

namespace FloodProject
{
    /// <summary>
    /// Kết nối các chức năng Phân tích (UC13 – Xây dựng bản đồ thích nghi).
    /// </summary>
    public partial class FrmMain
    {
        private void InitializeAnalysis()
        {
            this.mnuSuitability.Click += (s, e) => OpenSuitabilityMap();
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
