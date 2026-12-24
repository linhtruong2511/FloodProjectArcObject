using System.Windows.Forms;
using FloodProject.Forms;
using FloodProject.Models;
using FloodProject.Services;
using FloodProject.Utils;

namespace FloodProject
{
    /// <summary>
    /// Kết nối các chức năng Thiết lập bài toán (UC11).
    /// Hiện đã triển khai UC11.1 (Quản lý danh mục tiêu chí).
    /// </summary>
    public partial class FrmMain
    {
        private void InitializeProblem()
        {
            this.mnuCriteriaMgr.Click += (s, e) => OpenCriteriaManager();
        }

        private void OpenCriteriaManager()
        {
            if (this.CurrentRole != Role.CanBoQuanLy)
            {
                MessageHelper.Warn(
                    this,
                    "Chức năng này chỉ dành cho vai trò Cán bộ quản lý (ACT-02).",
                    "Không có quyền truy cập");
                return;
            }

            AnalysisSession.Instance.AttachMap(this.axMapControl1.Map);
            using (var form = new FrmCriteriaManager(AnalysisSession.Instance))
            {
                form.ShowDialog(this);
            }

            Scenario scenario = AnalysisSession.Instance.CurrentScenario;
            string statusText = string.Format(
                "Kịch bản {0}: {1} nhân tố, {2} ràng buộc",
                scenario.DisplayTitle,
                scenario.FactorCount,
                scenario.ConstraintCount);
            if (scenario.NeedsWeightRecalc)
            {
                statusText += " – Cần tính lại trọng số (UC12)";
            }
            UpdateDocumentStatus(statusText);
        }
    }
}
