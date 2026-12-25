using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Windows.Forms;
using FloodProject.Services;
using FloodProject.Utils;

namespace FloodProject.Forms
{
    /// <summary>
    /// Hộp thoại thông báo kết quả xuất tệp và cho phép mở thư mục chứa tệp hoặc mở trực tiếp tệp đã tạo (UC07).
    /// </summary>
    public partial class FrmExportResult : Form
    {
        private static readonly CultureInfo ViCulture = CultureInfo.GetCultureInfo("vi-VN");

        public FrmExportResult()
        {
            InitializeComponent();
            WireEvents();
        }

        public static FrmExportResult Create(params string[] files)
        {
            var f = new FrmExportResult();
            f.lstFiles.Items.Clear();
            if (files != null)
            {
                foreach (string file in files)
                {
                    if (!string.IsNullOrWhiteSpace(file))
                    {
                        f.lstFiles.Items.Add(file);
                    }
                }
            }

            if (f.lstFiles.Items.Count > 0)
            {
                f.lstFiles.SelectedIndex = 0;
            }

            f.btnOpenFolder.Enabled = f.lstFiles.Items.Count > 0;
            return f;
        }

        public static FrmExportResult Create(TableExportResult result)
        {
            var f = Create(result != null ? new[] { result.OutputPath } : Array.Empty<string>());
            if (result != null && result.Success)
            {
                string formatName = result.Format == TableExportFormat.CsvUtf8 ? "CSV (UTF-8)" : "Excel (.xlsx)";
                f.lblSuccess.Text = string.Format(
                    ViCulture,
                    "✔ Xuất {0} thành công ({1:N0} dòng, {2:N0} cột):",
                    formatName,
                    result.RowCount,
                    result.ColumnCount);
            }
            return f;
        }

        public static FrmExportResult Create(MapExportRunResult result)
        {
            var f = Create(result != null ? new[] { result.OutputPath } : Array.Empty<string>());
            if (result != null && result.Success)
            {
                string formatName = MapExportService.GetFormatDisplayName(result.Format);
                double kb = result.FileSizeBytes / 1024.0;
                string sizeText = kb >= 1024.0
                    ? string.Format(ViCulture, "{0:N2} MB", kb / 1024.0)
                    : string.Format(ViCulture, "{0:N0} KB", kb);
                f.lblSuccess.Text = result.Format == MapExportFormat.Pdf
                    ? string.Format(ViCulture, "✔ Xuất bản đồ {0} thành công ({1}):", formatName, sizeText)
                    : string.Format(ViCulture, "✔ Xuất bản đồ {0} thành công ({1} dpi, {2}):", formatName, result.ResolutionDpi, sizeText);
            }
            return f;
        }

        private void WireEvents()
        {
            this.btnOpenFolder.Click += (s, e) => OpenSelectedFolder();
            this.btnClose.Click += (s, e) => this.Close();
            this.lstFiles.DoubleClick += (s, e) => OpenSelectedFile();
        }

        private string GetSelectedPath()
        {
            if (this.lstFiles.SelectedItem != null)
            {
                return this.lstFiles.SelectedItem.ToString();
            }
            return this.lstFiles.Items.Count > 0 ? this.lstFiles.Items[0].ToString() : null;
        }

        private void OpenSelectedFolder()
        {
            string selected = GetSelectedPath();
            if (string.IsNullOrWhiteSpace(selected)) return;

            try
            {
                if (File.Exists(selected))
                {
                    Process.Start("explorer.exe", "/select,\"" + selected + "\"");
                    return;
                }

                string dir = Path.GetDirectoryName(selected);
                if (!string.IsNullOrEmpty(dir) && Directory.Exists(dir))
                {
                    Process.Start("explorer.exe", "\"" + dir + "\"");
                    return;
                }

                MessageHelper.Warn(this, "Không tìm thấy thư mục chứa tệp đã xuất.", "Mở thư mục");
            }
            catch (Exception ex)
            {
                MessageHelper.Error(this, "Không thể mở thư mục.\nChi tiết: " + ex.Message, "Mở thư mục");
            }
        }

        private void OpenSelectedFile()
        {
            string selected = GetSelectedPath();
            if (string.IsNullOrWhiteSpace(selected) || !File.Exists(selected)) return;

            try
            {
                Process.Start(new ProcessStartInfo(selected) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageHelper.Error(this, "Không thể mở tệp.\nChi tiết: " + ex.Message, "Mở tệp");
            }
        }
    }
}
