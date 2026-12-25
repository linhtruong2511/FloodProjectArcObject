using System;
using System.IO;
using System.Windows.Forms;
using ESRI.ArcGIS.Carto;
using FloodProject.Services;
using FloodProject.Utils;

namespace FloodProject.Forms
{
    /// <summary>
    /// Hộp thoại xuất bản đồ chuyên đề từ bố cục trang in ra PNG, JPG hoặc PDF (UC10).
    /// </summary>
    public partial class FrmExportMap : Form
    {
        private readonly IPageLayout _pageLayout;
        private readonly string _defaultDirectory;
        private readonly string _defaultBaseFileName;
        private bool _isUpdatingUi;

        public MapExportRunResult LastExportResult { get; private set; }

        public FrmExportMap()
            : this(null, null, null)
        {
        }

        public FrmExportMap(
            IPageLayout pageLayout,
            string defaultDirectory = null,
            string defaultBaseFileName = null)
        {
            _pageLayout = pageLayout;
            _defaultDirectory = ResolveDefaultDirectory(defaultDirectory);
            _defaultBaseFileName = !string.IsNullOrWhiteSpace(defaultBaseFileName)
                ? TableExportService.SanitizeFileName(defaultBaseFileName, "BanDoChuyenDe")
                : "BanDoChuyenDe";

            InitializeComponent();
            InitializeState();
            WireEvents();
        }

        private static string ResolveDefaultDirectory(string preferred)
        {
            if (!string.IsNullOrWhiteSpace(preferred) && Directory.Exists(preferred))
            {
                return preferred;
            }
            string docs = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            return !string.IsNullOrEmpty(docs) && Directory.Exists(docs)
                ? docs
                : AppDomain.CurrentDomain.BaseDirectory;
        }

        private void InitializeState()
        {
            _isUpdatingUi = true;
            try
            {
                this.cboFormat.SelectedIndex = 2; // Mặc định: PDF
                this.numDpi.Value = 300;
                this.txtFile.Text = Path.Combine(
                    _defaultDirectory,
                    _defaultBaseFileName + MapExportService.GetFormatExtension(MapExportFormat.Pdf));
                UpdateDpiState();
            }
            finally
            {
                _isUpdatingUi = false;
            }
        }

        private void WireEvents()
        {
            this.cboFormat.SelectedIndexChanged += CboFormat_SelectedIndexChanged;
            this.btnBrowse.Click += BtnBrowse_Click;
            this.btnOk.Click += BtnOk_Click;
        }

        private MapExportFormat GetSelectedFormat()
        {
            switch (this.cboFormat.SelectedIndex)
            {
                case 0: return MapExportFormat.Png;
                case 1: return MapExportFormat.Jpg;
                default: return MapExportFormat.Pdf;
            }
        }

        private void UpdateDpiState()
        {
            bool isRaster = GetSelectedFormat() != MapExportFormat.Pdf;
            this.numDpi.Enabled = isRaster;
            this.lblHint.Text = isRaster
                ? "Độ phân giải hợp lệ: 72–600 dpi (khuyến nghị 300 dpi cho in ấn)."
                : "Độ phân giải chỉ áp dụng cho PNG / JPG.";
        }

        private void CboFormat_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isUpdatingUi) return;
            MapExportFormat format = GetSelectedFormat();
            string ext = MapExportService.GetFormatExtension(format);

            string current = (this.txtFile.Text ?? string.Empty).Trim();
            if (!string.IsNullOrEmpty(current))
            {
                this.txtFile.Text = Path.ChangeExtension(current, ext);
            }
            else
            {
                this.txtFile.Text = Path.Combine(_defaultDirectory, _defaultBaseFileName + ext);
            }

            UpdateDpiState();
        }

        private void BtnBrowse_Click(object sender, EventArgs e)
        {
            MapExportFormat format = GetSelectedFormat();
            string ext = MapExportService.GetFormatExtension(format);
            string filter;
            switch (format)
            {
                case MapExportFormat.Png:
                    filter = "Ảnh PNG (*.png)|*.png";
                    break;
                case MapExportFormat.Jpg:
                    filter = "Ảnh JPG (*.jpg;*.jpeg)|*.jpg;*.jpeg";
                    break;
                default:
                    filter = "Tài liệu PDF (*.pdf)|*.pdf";
                    break;
            }

            using (var sfd = new SaveFileDialog
            {
                Title = "Chọn tệp lưu bản đồ",
                Filter = filter,
                DefaultExt = ext.TrimStart('.'),
                AddExtension = true,
                OverwritePrompt = true
            })
            {
                string current = (this.txtFile.Text ?? string.Empty).Trim();
                if (!string.IsNullOrEmpty(current))
                {
                    try
                    {
                        string dir = Path.GetDirectoryName(current);
                        if (!string.IsNullOrEmpty(dir) && Directory.Exists(dir))
                        {
                            sfd.InitialDirectory = dir;
                        }
                        sfd.FileName = Path.GetFileName(Path.ChangeExtension(current, ext));
                    }
                    catch
                    {
                        sfd.InitialDirectory = _defaultDirectory;
                        sfd.FileName = _defaultBaseFileName + ext;
                    }
                }
                else
                {
                    sfd.InitialDirectory = _defaultDirectory;
                    sfd.FileName = _defaultBaseFileName + ext;
                }

                if (sfd.ShowDialog(this) == DialogResult.OK)
                {
                    this.txtFile.Text = sfd.FileName;
                }
            }
        }

        private void BtnOk_Click(object sender, EventArgs e)
        {
            MapExportFormat format = GetSelectedFormat();
            string targetPath = (this.txtFile.Text ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(targetPath))
            {
                MessageHelper.Warn(this, "Vui lòng chọn tệp đích để xuất bản đồ.", "Xuất bản đồ");
                this.txtFile.Focus();
                return;
            }

            var options = new MapExportOptions
            {
                Format = format,
                ResolutionDpi = (int)this.numDpi.Value,
                OutputPath = targetPath
            };

            this.btnOk.Enabled = false;
            this.btnCancel.Enabled = false;
            this.btnBrowse.Enabled = false;
            this.Cursor = Cursors.WaitCursor;
            try
            {
                MapExportRunResult res = MapExportService.ExportPageLayout(_pageLayout, options);
                if (!res.Success)
                {
                    // Luồng thay thế 3a: không ghi được tệp -> thông báo lỗi, quay lại bước 3 (giữ dialog mở)
                    MessageHelper.Error(this, res.ErrorMessage, "Lỗi xuất bản đồ");
                    return;
                }

                this.LastExportResult = res;
                using (var dlgRes = FrmExportResult.Create(res))
                {
                    dlgRes.ShowDialog(this);
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            finally
            {
                this.btnOk.Enabled = true;
                this.btnCancel.Enabled = true;
                this.btnBrowse.Enabled = true;
                this.Cursor = Cursors.Default;
            }
        }
    }
}
