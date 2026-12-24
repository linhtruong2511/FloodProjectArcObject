using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using FloodProject.Models;
using FloodProject.Services;
using FloodProject.Utils;

namespace FloodProject.Forms
{
    /// <summary>
    /// Form lưu kịch bản phân tích ra tệp JSON hoặc XML (UC11.3 / RQ-01).
    /// </summary>
    public partial class FrmSaveScenario : Form
    {
        private readonly AnalysisSession _session;
        private readonly Scenario _scenario;
        private bool _updatingExtension;

        public FrmSaveScenario()
            : this(AnalysisSession.Instance)
        {
        }

        public FrmSaveScenario(AnalysisSession session)
        {
            InitializeComponent();
            _session = session ?? AnalysisSession.Instance;
            _scenario = _session.CurrentScenario ?? new Scenario();

            // Giữ form mở khi kiểm tra dữ liệu nhập bị lỗi
            this.btnOk.DialogResult = DialogResult.None;

            WireEvents();
            LoadScenarioToUi();
        }

        private void WireEvents()
        {
            this.rdoJson.CheckedChanged += (s, e) => OnFormatChanged();
            this.rdoXml.CheckedChanged += (s, e) => OnFormatChanged();
            this.btnBrowse.Click += (s, e) => BrowseSavePath();
            this.btnOk.Click += (s, e) => SaveScenario();
        }

        private void LoadScenarioToUi()
        {
            this.txtCode.Text = _scenario.Code ?? "KB01";
            this.txtName.Text = _scenario.Name ?? "Cơ sở";

            string currentPath = _session.CurrentScenarioPath;
            bool isXml = !string.IsNullOrWhiteSpace(currentPath) &&
                         string.Equals(Path.GetExtension(currentPath), ".xml", StringComparison.OrdinalIgnoreCase);

            _updatingExtension = true;
            try
            {
                this.rdoJson.Checked = !isXml;
                this.rdoXml.Checked = isXml;
            }
            finally
            {
                _updatingExtension = false;
            }

            if (!string.IsNullOrWhiteSpace(currentPath))
            {
                this.txtFile.Text = currentPath;
            }
            else
            {
                string defaultFolder = ResolveDefaultScenarioFolder();
                string fileName = SanitizeFileName(_scenario.Code) + (isXml ? ".xml" : ".json");
                this.txtFile.Text = Path.Combine(defaultFolder, fileName);
            }

            this.txtCriteriaCount.Text = string.Format(
                "{0} nhân tố + {1} ràng buộc",
                _scenario.FactorCount,
                _scenario.ConstraintCount);

            AnalysisEnvironment env = _scenario.Environment ?? AnalysisEnvironment.CreateDefault();
            this.txtEnv.Text = string.Format(
                "{0} · {1:0.#} m · {2}",
                string.IsNullOrWhiteSpace(env.ExtentLayer) ? "—" : env.ExtentLayer,
                env.CellSizeMeters,
                string.IsNullOrWhiteSpace(env.CoordinateSystemCode) ? "—" : env.CoordinateSystemCode);

            bool isWarning;
            this.txtCR.Text = ScenarioService.FormatWeightSummary(_scenario, out isWarning);
            this.txtCR.ForeColor = isWarning ? Color.DarkRed : SystemColors.WindowText;
        }

        private string ResolveDefaultScenarioFolder()
        {
            AnalysisEnvironment env = _scenario.Environment;
            if (env != null && !string.IsNullOrWhiteSpace(env.OutputFolder))
            {
                try
                {
                    DirectoryInfo parent = Directory.GetParent(env.OutputFolder.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar));
                    if (parent != null && Directory.Exists(parent.FullName))
                    {
                        return Path.Combine(parent.FullName, "KichBan");
                    }
                }
                catch
                {
                    // fallback bên dưới
                }
            }

            string docs = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            return Path.Combine(docs, "CuuHoLu", "KichBan");
        }

        private void OnFormatChanged()
        {
            if (_updatingExtension) return;

            string current = (this.txtFile.Text ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(current)) return;

            string desiredExt = this.rdoXml.Checked ? ".xml" : ".json";
            try
            {
                this.txtFile.Text = Path.ChangeExtension(current, desiredExt);
            }
            catch
            {
                // giữ nguyên nếu người dùng đang nhập dở đường dẫn không hợp lệ
            }
        }

        private void BrowseSavePath()
        {
            bool isXml = this.rdoXml.Checked;
            using (var dialog = new SaveFileDialog())
            {
                dialog.Title = "Chọn nơi lưu tệp kịch bản";
                dialog.Filter = isXml
                    ? "Tệp kịch bản XML (*.xml)|*.xml|Tệp kịch bản JSON (*.json)|*.json"
                    : "Tệp kịch bản JSON (*.json)|*.json|Tệp kịch bản XML (*.xml)|*.xml";
                dialog.DefaultExt = isXml ? "xml" : "json";
                dialog.AddExtension = true;
                dialog.OverwritePrompt = false; // tự hỏi xác nhận bằng MessageHelper tiếng Việt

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
                        dialog.FileName = Path.GetFileName(current);
                    }
                    catch
                    {
                        dialog.FileName = SanitizeFileName(this.txtCode.Text) + (isXml ? ".xml" : ".json");
                    }
                }
                else
                {
                    dialog.FileName = SanitizeFileName(this.txtCode.Text) + (isXml ? ".xml" : ".json");
                }

                if (dialog.ShowDialog(this) != DialogResult.OK) return;

                string chosenExt = Path.GetExtension(dialog.FileName).ToLowerInvariant();
                _updatingExtension = true;
                try
                {
                    if (chosenExt == ".xml")
                    {
                        this.rdoXml.Checked = true;
                    }
                    else if (chosenExt == ".json")
                    {
                        this.rdoJson.Checked = true;
                    }
                }
                finally
                {
                    _updatingExtension = false;
                }

                this.txtFile.Text = dialog.FileName;
            }
        }

        private void SaveScenario()
        {
            string name = (this.txtName.Text ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(name))
            {
                MessageHelper.Error(this, "Vui lòng nhập tên kịch bản.", "Thiếu thông tin");
                this.txtName.Focus();
                return;
            }

            string code = (this.txtCode.Text ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(code))
            {
                MessageHelper.Error(this, "Vui lòng nhập mã kịch bản.", "Thiếu thông tin");
                this.txtCode.Focus();
                return;
            }

            if (code.IndexOf(' ') >= 0 || code.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
            {
                MessageHelper.Error(
                    this,
                    "Mã kịch bản không được chứa khoảng trắng hoặc ký tự đặc biệt của tên tệp.",
                    "Mã kịch bản không hợp lệ");
                this.txtCode.Focus();
                return;
            }

            string filePath = (this.txtFile.Text ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(filePath))
            {
                MessageHelper.Error(this, "Vui lòng chọn nơi lưu tệp kịch bản.", "Thiếu thông tin");
                this.txtFile.Focus();
                return;
            }

            string desiredExt = this.rdoXml.Checked ? ".xml" : ".json";
            try
            {
                if (filePath.IndexOfAny(Path.GetInvalidPathChars()) >= 0 || !Path.IsPathRooted(filePath))
                {
                    MessageHelper.Error(this, "Đường dẫn tệp lưu không hợp lệ.", "Đường dẫn không hợp lệ");
                    this.txtFile.Focus();
                    return;
                }

                string ext = Path.GetExtension(filePath).ToLowerInvariant();
                if (ext != ".json" && ext != ".xml")
                {
                    filePath = Path.ChangeExtension(filePath, desiredExt);
                    this.txtFile.Text = filePath;
                }
                else if (ext != desiredExt)
                {
                    filePath = Path.ChangeExtension(filePath, desiredExt);
                    this.txtFile.Text = filePath;
                }
            }
            catch (Exception ex)
            {
                MessageHelper.Error(this, "Đường dẫn tệp lưu không hợp lệ: " + ex.Message, "Lỗi đường dẫn");
                this.txtFile.Focus();
                return;
            }

            // Luồng thay thế 1a (UC11.3): Kịch bản có trọng số với CR >= 0,10 vẫn cho lưu nhưng gắn cờ "chưa nhất quán"
            if (_scenario.Ahp != null && _scenario.Ahp.CR.HasValue && _scenario.Ahp.CR.Value >= 0.10)
            {
                DialogResult warnConfirm = MessageHelper.Ask(
                    this,
                    string.Format(
                        "Kịch bản hiện có CR = {0:0.000} ≥ 0,10 (chưa nhất quán).\nTệp vẫn sẽ được lưu kèm đánh dấu 'chưa nhất quán' và không thể dùng để xây dựng bản đồ thích nghi (UC13).\n\nBạn có muốn tiếp tục lưu?",
                        _scenario.Ahp.CR.Value),
                    "Cảnh báo độ nhất quán AHP",
                    MessageBoxButtons.YesNo);
                if (warnConfirm != DialogResult.Yes) return;
            }

            if (File.Exists(filePath))
            {
                DialogResult overwrite = MessageHelper.Ask(
                    this,
                    string.Format("Tệp '{0}' đã tồn tại.\nBạn có muốn ghi đè không?", Path.GetFileName(filePath)),
                    "Xác nhận ghi đè",
                    MessageBoxButtons.YesNo);
                if (overwrite != DialogResult.Yes) return;
            }

            string previousCode = _scenario.Code;
            string previousName = _scenario.Name;
            _scenario.Code = code;
            _scenario.Name = name;

            try
            {
                ScenarioService.Save(_scenario, filePath);
            }
            catch (Exception ex)
            {
                _scenario.Code = previousCode;
                _scenario.Name = previousName;
                MessageHelper.Error(
                    this,
                    "Không thể lưu tệp kịch bản:\n" + ex.Message,
                    "Lỗi lưu kịch bản");
                return;
            }

            _session.CurrentScenarioPath = filePath;
            _session.NotifyScenarioModified();

            MessageHelper.Info(
                this,
                "Đã lưu kịch bản thành công:\n" + filePath,
                "Lưu kịch bản");

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private static string SanitizeFileName(string value)
        {
            string trimmed = (value ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(trimmed)) return "KB01";
            foreach (char invalid in Path.GetInvalidFileNameChars())
            {
                trimmed = trimmed.Replace(invalid, '_');
            }
            return trimmed.Replace(' ', '_');
        }
    }
}
