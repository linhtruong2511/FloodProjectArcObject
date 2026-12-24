using System.Windows.Forms;
using FloodProject.Forms;
using FloodProject.Models;
using FloodProject.Utils;

namespace FloodProject
{
    /// <summary>
    /// Kết nối các chức năng Thiết lập bài toán (UC11):
    /// UC11.1 (Quản lý danh mục tiêu chí), UC11.2 (Môi trường phân tích), UC11.3 (Mở/Lưu kịch bản).
    /// </summary>
    public partial class FrmMain
    {
        private void InitializeProblem()
        {
            this.mnuCriteriaMgr.Click += (s, e) => OpenCriteriaManager();
            this.mnuEnvironment.Click += (s, e) => OpenAnalysisEnvironment();
            this.mnuOpenScenario.Click += (s, e) => OpenScenarioDialog();
            this.mnuSaveScenario.Click += (s, e) => SaveScenarioDialog();
        }

        private bool EnsureProblemManagerAccess()
        {
            if (this.CurrentRole != Role.CanBoQuanLy)
            {
                MessageHelper.Warn(
                    this,
                    "Chức năng này chỉ dành cho vai trò Cán bộ quản lý (ACT-02).",
                    "Không có quyền truy cập");
                return false;
            }

            AnalysisSession.Instance.AttachMap(this.axMapControl1.Map);
            return true;
        }

        private void OpenCriteriaManager()
        {
            if (!EnsureProblemManagerAccess()) return;

            using (var form = new FrmCriteriaManager(AnalysisSession.Instance))
            {
                form.ShowDialog(this);
            }

            UpdateProblemStatusBar();
        }

        private void OpenAnalysisEnvironment()
        {
            if (!EnsureProblemManagerAccess()) return;

            using (var form = new FrmAnalysisEnvironment(AnalysisSession.Instance))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    AnalysisEnvironment env = AnalysisSession.Instance.CurrentScenario.Environment;
                    UpdateDocumentStatus(string.Format(
                        "Đã cập nhật môi trường phân tích: {0} · {1:0.#} m · {2}",
                        env.ExtentLayer,
                        env.CellSizeMeters,
                        env.CoordinateSystemCode));
                }
            }
        }

        private void OpenScenarioDialog()
        {
            if (!EnsureProblemManagerAccess()) return;

            using (var form = new FrmOpenScenario(AnalysisSession.Instance))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    UpdateProblemStatusBar();
                }
            }
        }

        private void SaveScenarioDialog()
        {
            if (!EnsureProblemManagerAccess()) return;

            using (var form = new FrmSaveScenario(AnalysisSession.Instance))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    UpdateProblemStatusBar();
                }
            }
        }

        private void UpdateProblemStatusBar()
        {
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
