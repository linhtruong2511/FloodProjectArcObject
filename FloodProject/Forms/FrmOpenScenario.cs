using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using FloodProject.Models;
using FloodProject.Services;
using FloodProject.Utils;

namespace FloodProject.Forms
{
    /// <summary>
    /// Form mở và kiểm tra tệp kịch bản JSON/XML trước khi nạp vào phiên làm việc (UC11.3 / RQ-01).
    /// Đối chiếu lớp nguồn trực tiếp trên bản đồ đang mở, không đọc từ file geodatabase.
    /// </summary>
    public partial class FrmOpenScenario : Form
    {
        private readonly AnalysisSession _session;
        private ScenarioLoadResult _lastLoadResult;

        public FrmOpenScenario()
            : this(AnalysisSession.Instance)
        {
        }

        public FrmOpenScenario(AnalysisSession session)
        {
            InitializeComponent();
            _session = session ?? AnalysisSession.Instance;

            this.btnOk.DialogResult = DialogResult.None;
            ClearPreview();
            this.txtFile.Text = string.Empty;

            WireEvents();
        }

        private void WireEvents()
        {
            this.btnBrowse.Click += (s, e) => BrowseAndPreview();
            this.txtFile.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    LoadPreview(this.txtFile.Text);
                }
            };
            this.btnOk.Click += (s, e) => ConfirmOpen();
        }

        private void BrowseAndPreview()
        {
            using (var dialog = new OpenFileDialog())
            {
                dialog.Title = "Chọn tệp kịch bản";
                dialog.Filter = "Tệp kịch bản (*.json;*.xml)|*.json;*.xml|JSON (*.json)|*.json|XML (*.xml)|*.xml";
                dialog.CheckFileExists = true;

                string current = (this.txtFile.Text ?? string.Empty).Trim();
                if (!string.IsNullOrEmpty(current))
                {
                    try
                    {
                        string dir = Path.GetDirectoryName(current);
                        if (!string.IsNullOrEmpty(dir) && Directory.Exists(dir))
                        {
                            dialog.InitialDirectory = dir;
                        }
                    }
                    catch
                    {
                        // bỏ qua
                    }
                }

                if (dialog.ShowDialog(this) != DialogResult.OK) return;

                this.txtFile.Text = dialog.FileName;
                LoadPreview(dialog.FileName);
            }
        }

        private void LoadPreview(string filePath)
        {
            ClearPreview();
            if (string.IsNullOrWhiteSpace(filePath)) return;

            ScenarioLoadResult result = ScenarioService.Load(filePath, _session.Map);
            _lastLoadResult = result;

            if (result.ParsedSuccessfully && result.Scenario != null)
            {
                Scenario sc = result.Scenario;
                this.txtName.Text = sc.DisplayTitle;
                this.txtCode.Text = sc.Code ?? string.Empty;
                this.txtCriteriaCount.Text = string.Format(
                    "{0} nhân tố + {1} ràng buộc",
                    sc.FactorCount,
                    sc.ConstraintCount);

                bool isCrWarning;
                this.txtCR.Text = ScenarioService.FormatCrShort(sc, out isCrWarning);
                this.txtCR.ForeColor = isCrWarning ? Color.DarkRed : SystemColors.WindowText;
            }

            foreach (ScenarioIssue issue in result.Issues)
            {
                int rowIndex = this.dgvError.Rows.Add(issue.Code, issue.Layer, issue.Message);
                this.dgvError.Rows[rowIndex].DefaultCellStyle.BackColor = issue.IsWarning
                    ? Color.FromArgb(255, 250, 220)
                    : Color.FromArgb(255, 232, 232);
            }

            int blockingCount = result.Issues.Count(i => !i.IsWarning);
            if (!result.ParsedSuccessfully)
            {
                this.btnOk.Enabled = false;
                MessageHelper.Error(
                    this,
                    string.IsNullOrWhiteSpace(result.ErrorMessage)
                        ? "Tệp kịch bản sai cấu trúc hoặc không đọc được."
                        : result.ErrorMessage,
                    "Không thể mở kịch bản");
                return;
            }

            if (blockingCount > 0)
            {
                this.btnOk.Enabled = false;
                MessageHelper.Warn(
                    this,
                    string.Format(
                        "Phát hiện {0} lỗi trong kịch bản (thiếu lớp nguồn trên bản đồ hoặc tiêu chí không hợp lệ).\nVui lòng kiểm tra danh sách lỗi bên dưới trước khi mở.",
                        blockingCount),
                    "Kịch bản có tiêu chí lỗi");
                return;
            }

            this.btnOk.Enabled = true;
            if (result.Issues.Count > 0)
            {
                MessageHelper.Info(
                    this,
                    "Kịch bản hợp lệ về tiêu chí, nhưng một số lớp môi trường chưa có trên bản đồ.\nBạn có thể mở và cập nhật lại trong Môi trường phân tích (UC11.2).",
                    "Cảnh báo lớp môi trường");
            }
        }

        private void ConfirmOpen()
        {
            // Nếu người dùng gõ đường dẫn mới mà chưa nhấn Enter, thử nạp trước
            string typedPath = (this.txtFile.Text ?? string.Empty).Trim();
            if (_lastLoadResult == null ||
                !string.Equals(_lastLoadResult.FilePath, typedPath, StringComparison.OrdinalIgnoreCase))
            {
                LoadPreview(typedPath);
                if (_lastLoadResult == null || _lastLoadResult.HasBlockingErrors)
                {
                    return;
                }
            }

            if (_lastLoadResult == null || _lastLoadResult.HasBlockingErrors || _lastLoadResult.Scenario == null)
            {
                MessageHelper.Error(
                    this,
                    "Vui lòng chọn tệp kịch bản hợp lệ trước khi mở.",
                    "Không thể mở kịch bản");
                return;
            }

            Scenario scenario = _lastLoadResult.Scenario;
            _session.SetScenario(scenario, _lastLoadResult.FilePath);

            if (scenario.Ahp != null && scenario.Ahp.CR.HasValue && scenario.Ahp.CR.Value >= 0.10)
            {
                MessageHelper.Warn(
                    this,
                    string.Format(
                        "Kịch bản '{0}' đã được mở nhưng đang được đánh dấu 'chưa nhất quán' (CR = {1:0.000} ≥ 0,10).\nVui lòng tính lại trọng số (UC12) trước khi xây dựng bản đồ thích nghi (UC13).",
                        scenario.DisplayTitle,
                        scenario.Ahp.CR.Value),
                    "Kịch bản chưa nhất quán");
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void ClearPreview()
        {
            _lastLoadResult = null;
            this.txtName.Text = string.Empty;
            this.txtCode.Text = string.Empty;
            this.txtCriteriaCount.Text = string.Empty;
            this.txtCR.Text = string.Empty;
            this.txtCR.ForeColor = SystemColors.WindowText;
            this.dgvError.Rows.Clear();
            this.btnOk.Enabled = false;
        }
    }
}
