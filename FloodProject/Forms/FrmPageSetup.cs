using System;
using System.Drawing;
using System.Windows.Forms;
using ESRI.ArcGIS.Carto;
using FloodProject.Services;
using FloodProject.Utils;

namespace FloodProject.Forms
{
    /// <summary>
    /// Hộp thoại thiết lập bố cục trang in (tiêu đề, khổ giấy, hướng, chú giải, thước tỷ lệ, mũi tên Bắc) – UC10.
    /// </summary>
    public partial class FrmPageSetup : Form
    {
        private readonly IPageLayout _pageLayout;
        private readonly IMap _map;
        private readonly string _defaultTitle;
        private readonly bool _focusTitleOnLoad;
        private bool _isLoading;
        private Bitmap _previewBitmap;

        public PageLayoutSettings AppliedSettings { get; private set; }

        public FrmPageSetup()
            : this(null, null, null, false)
        {
        }

        public FrmPageSetup(
            IPageLayout pageLayout,
            IMap map,
            string defaultTitle = null,
            bool focusTitleOnLoad = false)
        {
            _pageLayout = pageLayout;
            _map = map;
            _defaultTitle = defaultTitle;
            _focusTitleOnLoad = focusTitleOnLoad;

            InitializeComponent();
            EnsurePreviewPictureBox();
            LoadCurrentSettings();
            WireEvents();
            UpdatePreview();
        }

        private void EnsurePreviewPictureBox()
        {
            // Bố trí lại picPage để hiển thị hình minh họa trực tiếp bên cạnh mô tả ngắn
            this.picPageLbl.Dock = DockStyle.Bottom;
            this.picPageLbl.Height = 22;
            this.picPage.Paint += PicPage_Paint;
        }

        private void LoadCurrentSettings()
        {
            _isLoading = true;
            try
            {
                PageLayoutSettings s = PageLayoutService.ReadCurrentSettings(_pageLayout, _defaultTitle);

                this.txtTitle.Text = s.Title;
                this.numTitleSize.Value = (decimal)Math.Max(8, Math.Min(72, Math.Round(s.TitleFontSize)));

                int paperIdx = this.cboPaperSize.FindStringExact(s.PaperSize);
                this.cboPaperSize.SelectedIndex = paperIdx >= 0 ? paperIdx : 0;
                this.rdoLandscape.Checked = s.IsLandscape;
                this.rdoPortrait.Checked = !s.IsLandscape;

                this.chkLegend.Checked = s.ShowLegend;
                this.chkScaleBar.Checked = s.ShowScaleBar;
                this.cboScale.SelectedIndex = Math.Max(0, Math.Min(2, (int)s.ScaleBarStyle));
                this.cboScale.Enabled = this.chkScaleBar.Checked;

                this.chkNorthArrow.Checked = s.ShowNorthArrow;
                this.cboNorthArrow.SelectedIndex = Math.Max(0, Math.Min(2, s.NorthArrowStyleIndex));
                this.cboNorthArrow.Enabled = this.chkNorthArrow.Checked;
            }
            finally
            {
                _isLoading = false;
            }
        }

        private void WireEvents()
        {
            this.txtTitle.TextChanged += (s, e) => UpdatePreview();
            this.numTitleSize.ValueChanged += (s, e) => UpdatePreview();
            this.cboPaperSize.SelectedIndexChanged += (s, e) => UpdatePreview();
            this.rdoLandscape.CheckedChanged += (s, e) => UpdatePreview();
            this.rdoPortrait.CheckedChanged += (s, e) => UpdatePreview();
            this.chkLegend.CheckedChanged += (s, e) => UpdatePreview();
            this.chkScaleBar.CheckedChanged += (s, e) =>
            {
                this.cboScale.Enabled = this.chkScaleBar.Checked;
                UpdatePreview();
            };
            this.cboScale.SelectedIndexChanged += (s, e) => UpdatePreview();
            this.chkNorthArrow.CheckedChanged += (s, e) =>
            {
                this.cboNorthArrow.Enabled = this.chkNorthArrow.Checked;
                UpdatePreview();
            };
            this.cboNorthArrow.SelectedIndexChanged += (s, e) => UpdatePreview();
            this.btnOk.Click += BtnOk_Click;
            this.Shown += (s, e) =>
            {
                if (_focusTitleOnLoad)
                {
                    this.txtTitle.Focus();
                    this.txtTitle.SelectAll();
                }
            };
        }

        private PageLayoutSettings CollectSettings()
        {
            return new PageLayoutSettings
            {
                Title = (this.txtTitle.Text ?? string.Empty).Trim(),
                TitleFontSize = (double)this.numTitleSize.Value,
                PaperSize = this.cboPaperSize.SelectedItem != null ? this.cboPaperSize.SelectedItem.ToString() : "A4",
                IsLandscape = this.rdoLandscape.Checked,
                ShowLegend = this.chkLegend.Checked,
                ShowScaleBar = this.chkScaleBar.Checked,
                ScaleBarStyle = (ScaleBarStyleOption)Math.Max(0, this.cboScale.SelectedIndex),
                ShowNorthArrow = this.chkNorthArrow.Checked,
                NorthArrowStyleIndex = Math.Max(0, this.cboNorthArrow.SelectedIndex)
            };
        }

        private void UpdatePreview()
        {
            if (_isLoading) return;
            PageLayoutSettings s = CollectSettings();
            this.picPageLbl.Text = PageLayoutService.BuildPreviewSummary(s);

            int drawW = Math.Max(120, this.picPage.ClientSize.Width);
            int drawH = Math.Max(50, this.picPage.ClientSize.Height - this.picPageLbl.Height);
            Bitmap next = PageLayoutService.RenderPreviewBitmap(s, drawW, drawH);
            Bitmap old = _previewBitmap;
            _previewBitmap = next;
            if (old != null) old.Dispose();
            this.picPage.Invalidate();
        }

        private void PicPage_Paint(object sender, PaintEventArgs e)
        {
            if (_previewBitmap != null)
            {
                e.Graphics.DrawImageUnscaled(_previewBitmap, 0, 0);
            }
        }

        private void BtnOk_Click(object sender, EventArgs e)
        {
            PageLayoutSettings settings = CollectSettings();
            string err;
            if (!PageLayoutService.ValidateSettings(settings, out err))
            {
                MessageHelper.Warn(this, err, "Thiết lập trang in");
                this.txtTitle.Focus();
                return;
            }

            if (_pageLayout == null)
            {
                this.AppliedSettings = settings;
                this.DialogResult = DialogResult.OK;
                this.Close();
                return;
            }

            this.Cursor = Cursors.WaitCursor;
            try
            {
                if (!PageLayoutService.ApplyLayout(_pageLayout, _map, settings, out err))
                {
                    MessageHelper.Error(this, err, "Thiết lập trang in");
                    return;
                }

                this.AppliedSettings = settings;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            finally
            {
                this.Cursor = Cursors.Default;
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            if (_previewBitmap != null)
            {
                _previewBitmap.Dispose();
                _previewBitmap = null;
            }
            base.OnFormClosed(e);
        }
    }
}
