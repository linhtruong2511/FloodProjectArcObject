using System;
using System.IO;
using System.Windows.Forms;
using FloodProject.Services;
using FloodProject.Utils;

namespace FloodProject.Forms
{
    /// <summary>
    /// Hộp thoại chọn phạm vi, định dạng (CSV UTF-8 / Excel .xlsx) và đường dẫn tệp đích để xuất bảng dữ liệu (UC07).
    /// </summary>
    public partial class FrmExportTable : Form
    {
        private readonly TableExportSource _source;
        private string _lastDirectory;

        public FrmExportTable()
        {
            InitializeComponent();
            InitializeFormState();
            WireEvents();
        }

        public FrmExportTable(TableExportSource source)
            : this()
        {
            _source = source;
            ApplySourceToUi();
        }

        /// <summary>Đường dẫn tệp vừa xuất thành công (nếu có).</summary>
        public string LastExportedPath { get; private set; }

        /// <summary>Kết quả chi tiết lần xuất gần nhất.</summary>
        public TableExportResult LastExportResult { get; private set; }

        /// <summary>Mở hộp thoại xuất cho một nguồn dữ liệu và hiển thị kết quả nếu thành công.</summary>
        public static bool ShowExportDialog(IWin32Window owner, TableExportSource source)
        {
            if (source == null)
            {
                MessageHelper.Warn(owner, "Không có dữ liệu để xuất.", "Xuất bảng");
                return false;
            }

            if (source.TotalCount == 0)
            {
                MessageHelper.Info(owner, "Bảng dữ liệu hiện đang trống, không có bản ghi nào để xuất.", "Xuất bảng");
                return false;
            }

            using (var dlg = new FrmExportTable(source))
            {
                return dlg.ShowDialog(owner) == DialogResult.OK;
            }
        }

        private void InitializeFormState()
        {
            _lastDirectory = GetDefaultExportDirectory();

            this.cboFormat.SelectedIndex = 1; // Mặc định: Excel (.xlsx)
            this.txtOutputFile.Text = Path.Combine(_lastDirectory, "BangDuLieu.xlsx");

            this.rdoAll.Text = "Toàn bộ (0 bản ghi)";
            this.rdoSelected.Text = "Bản ghi đang chọn (0)";
            this.rdoSelected.Enabled = false;
            this.rdoAll.Checked = true;
        }

        private void WireEvents()
        {
            this.cboFormat.SelectedIndexChanged += CboFormat_SelectedIndexChanged;
            this.btnBrowse.Click += BtnBrowse_Click;
            this.btnSave.Click += BtnSave_Click;
            this.btnCancelBtn.Click += (s, e) => this.Close();
        }

        private void ApplySourceToUi()
        {
            if (_source == null)
            {
                this.btnSave.Enabled = false;
                return;
            }

            if (!string.IsNullOrWhiteSpace(_source.Title))
            {
                this.Text = "Xuất bảng – " + _source.Title;
            }

            this.rdoAll.Text = _source.AllScopeLabel ?? "Toàn bộ";
            this.rdoSelected.Text = _source.SelectedScopeLabel ?? "Bản ghi đang chọn";
            this.rdoSelected.Enabled = _source.CanExportSelected;

            if (_source.CanExportSelected && _source.DefaultSelectedOnly)
            {
                this.rdoSelected.Checked = true;
            }
            else
            {
                this.rdoAll.Checked = true;
            }

            TableExportFormat format = GetSelectedFormat();
            string fileName = _source.DefaultBaseFileName + TableExportService.GetExtension(format);
            this.txtOutputFile.Text = Path.Combine(_lastDirectory, fileName);
            this.btnSave.Enabled = _source.TotalCount > 0;
        }

        private TableExportFormat GetSelectedFormat()
        {
            return this.cboFormat.SelectedIndex == 0
                ? TableExportFormat.CsvUtf8
                : TableExportFormat.ExcelXlsx;
        }

        private void CboFormat_SelectedIndexChanged(object sender, EventArgs e)
        {
            TableExportFormat format = GetSelectedFormat();
            string current = (this.txtOutputFile.Text ?? string.Empty).Trim();
            if (current.Length == 0)
            {
                string baseName = _source != null ? _source.DefaultBaseFileName : "BangDuLieu";
                this.txtOutputFile.Text = Path.Combine(_lastDirectory, baseName + TableExportService.GetExtension(format));
                return;
            }

            this.txtOutputFile.Text = TableExportService.EnsureExtension(current, format);
        }

        private void BtnBrowse_Click(object sender, EventArgs e)
        {
            TableExportFormat format = GetSelectedFormat();
            string currentPath = (this.txtOutputFile.Text ?? string.Empty).Trim();
            string initialDir = _lastDirectory;
            string initialFile = (_source != null ? _source.DefaultBaseFileName : "BangDuLieu")
                + TableExportService.GetExtension(format);

            if (currentPath.Length > 0)
            {
                try
                {
                    string dir = Path.GetDirectoryName(currentPath);
                    if (!string.IsNullOrEmpty(dir) && Directory.Exists(dir))
                    {
                        initialDir = dir;
                    }
                    string name = Path.GetFileName(currentPath);
                    if (!string.IsNullOrEmpty(name))
                    {
                        initialFile = TableExportService.EnsureExtension(name, format);
                    }
                }
                catch
                {
                    // giữ giá trị mặc định nếu đường dẫn đang nhập dở
                }
            }

            using (var sfd = new SaveFileDialog())
            {
                sfd.Title = format == TableExportFormat.CsvUtf8
                    ? "Lưu tệp CSV (UTF-8)"
                    : "Lưu tệp Excel (.xlsx)";
                sfd.Filter = TableExportService.GetFileDialogFilter(format);
                sfd.DefaultExt = TableExportService.GetExtension(format).TrimStart('.');
                sfd.AddExtension = true;
                sfd.OverwritePrompt = false; // tự hỏi xác nhận nhất quán ở bước nhấn Lưu
                sfd.InitialDirectory = initialDir;
                sfd.FileName = initialFile;

                if (sfd.ShowDialog(this) == DialogResult.OK)
                {
                    string chosen = TableExportService.EnsureExtension(sfd.FileName, format);
                    this.txtOutputFile.Text = chosen;
                    try
                    {
                        string chosenDir = Path.GetDirectoryName(chosen);
                        if (!string.IsNullOrEmpty(chosenDir))
                        {
                            _lastDirectory = chosenDir;
                        }
                    }
                    catch
                    {
                        // bỏ qua
                    }
                }
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (_source == null)
            {
                MessageHelper.Warn(this, "Không có nguồn dữ liệu để xuất.", "Xuất bảng");
                return;
            }

            bool selectedOnly = this.rdoSelected.Enabled && this.rdoSelected.Checked;
            if (selectedOnly && _source.SelectedCount == 0)
            {
                MessageHelper.Warn(this, "Không có bản ghi nào đang được chọn để xuất.", "Xuất bảng");
                return;
            }

            TableExportFormat format = GetSelectedFormat();
            string rawPath = (this.txtOutputFile.Text ?? string.Empty).Trim();
            if (rawPath.Length == 0)
            {
                MessageHelper.Warn(this, "Vui lòng chọn đường dẫn tệp đích.", "Xuất bảng");
                this.txtOutputFile.Focus();
                return;
            }

            // Nếu người dùng chỉ gõ tên tệp không có thư mục, lưu vào thư mục mặc định.
            if (!Path.IsPathRooted(rawPath))
            {
                rawPath = Path.Combine(_lastDirectory, rawPath);
            }

            string finalPath = TableExportService.EnsureExtension(rawPath, format);
            this.txtOutputFile.Text = finalPath;

            if (File.Exists(finalPath))
            {
                DialogResult overwrite = MessageHelper.Ask(
                    this,
                    "Tệp \"" + Path.GetFileName(finalPath) + "\" đã tồn tại.\nBạn có muốn ghi đè không?",
                    "Xác nhận ghi đè",
                    MessageBoxButtons.YesNo);
                if (overwrite != DialogResult.Yes)
                {
                    return;
                }
            }

            Cursor prev = this.Cursor;
            this.Cursor = Cursors.WaitCursor;
            this.btnSave.Enabled = false;
            this.btnBrowse.Enabled = false;
            this.cboFormat.Enabled = false;
            try
            {
                TableExportResult exportResult;
                bool ok = TableExportService.Export(_source, format, finalPath, selectedOnly, out exportResult);
                LastExportResult = exportResult;

                if (!ok)
                {
                    MessageHelper.Error(this, exportResult.ErrorMessage, "Xuất bảng thất bại");
                    return;
                }

                LastExportedPath = exportResult.OutputPath;
                try
                {
                    string dir = Path.GetDirectoryName(exportResult.OutputPath);
                    if (!string.IsNullOrEmpty(dir)) _lastDirectory = dir;
                }
                catch
                {
                    // bỏ qua
                }

                using (var resultDlg = FrmExportResult.Create(exportResult))
                {
                    resultDlg.ShowDialog(this);
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            finally
            {
                this.Cursor = prev;
                if (!this.IsDisposed)
                {
                    this.btnSave.Enabled = _source != null && _source.TotalCount > 0;
                    this.btnBrowse.Enabled = true;
                    this.cboFormat.Enabled = true;
                }
            }
        }

        private static string GetDefaultExportDirectory()
        {
            string docs = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            if (!string.IsNullOrEmpty(docs) && Directory.Exists(docs))
            {
                return docs;
            }
            return Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
        }
    }
}
