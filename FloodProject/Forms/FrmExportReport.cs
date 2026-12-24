using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using ESRI.ArcGIS.Carto;
using FloodProject.Models;
using FloodProject.Services;
using FloodProject.Utils;

namespace FloodProject.Forms
{
    /// <summary>
    /// Màn hình xuất hồ sơ báo cáo quyết định (UC17 / RQ-13, include UC07 và UC10).
    /// </summary>
    public partial class FrmExportReport : Form
    {
        private static readonly CultureInfo ViCulture = CultureInfo.GetCultureInfo("vi-VN");

        private readonly AnalysisSession _session;
        private readonly IPageLayout _pageLayout;
        private readonly string _outputGdbPath;
        private readonly string _baseGdbPathFallback;

        private List<CandidateOption> _options = new List<CandidateOption>();
        private List<ReportComponentItem> _components = new List<ReportComponentItem>();
        private bool _isExporting;
        private bool _suppressOptionChanged;

        public FrmExportReport()
        {
            InitializeComponent();
            WireEvents();
        }

        public FrmExportReport(
            AnalysisSession session,
            IPageLayout pageLayout,
            string outputGdbPath,
            string baseGdbPathFallback)
            : this()
        {
            _session = session;
            _pageLayout = pageLayout;
            _outputGdbPath = outputGdbPath;
            _baseGdbPathFallback = baseGdbPathFallback;

            InitializeState();
        }

        private void WireEvents()
        {
            this.cboOption.SelectedIndexChanged += (s, e) =>
            {
                if (!_suppressOptionChanged) RefreshComponentsGrid();
            };
            this.btnBrowse.Click += BtnBrowse_Click;
            this.btnSelectAll.Click += (s, e) => SetAllChecks(true);
            this.btnClearSelection.Click += (s, e) => SetAllChecks(false);
            this.btnExport.Click += BtnExport_Click;
            this.btnClose.Click += (s, e) => this.Close();
            this.dgvComponents.CurrentCellDirtyStateChanged += (s, e) =>
            {
                if (this.dgvComponents.IsCurrentCellDirty)
                {
                    this.dgvComponents.CommitEdit(DataGridViewDataErrorContexts.Commit);
                }
            };
            this.FormClosing += FrmExportReport_FormClosing;
        }

        private void FrmExportReport_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_isExporting)
            {
                e.Cancel = true;
                MessageHelper.Info(this, "Đang xuất báo cáo, vui lòng chờ hoàn tất.", "Đang xử lý");
            }
        }

        private void InitializeState()
        {
            Scenario scenario = _session != null ? _session.CurrentScenario : null;

            // Thư mục lưu mặc định
            string defaultFolder = @"D:\CuuHoLu\BaoCao";
            if (scenario != null && scenario.Environment != null && !string.IsNullOrWhiteSpace(scenario.Environment.OutputFolder))
            {
                defaultFolder = Path.Combine(scenario.Environment.OutputFolder, "BaoCao");
            }
            else if (!string.IsNullOrWhiteSpace(_outputGdbPath))
            {
                string parent = Path.GetDirectoryName(_outputGdbPath);
                if (!string.IsNullOrEmpty(parent))
                {
                    defaultFolder = Path.Combine(parent, "BaoCao");
                }
            }
            this.txtFolder.Text = defaultFolder;

            // Danh sách phương án từ UC14
            _suppressOptionChanged = true;
            try
            {
                this.cboOption.Items.Clear();
                _options = scenario != null && scenario.OptionSelection != null && scenario.OptionSelection.Options != null
                    ? scenario.OptionSelection.Options.OrderBy(o => o.Rank).ToList()
                    : new List<CandidateOption>();

                int selectedIdx = 0;
                for (int i = 0; i < _options.Count; i++)
                {
                    CandidateOption opt = _options[i];
                    this.cboOption.Items.Add(string.Format(
                        ViCulture,
                        "{0} – hạng {1} ({2:0.00})",
                        opt.OptionCode,
                        opt.Rank,
                        opt.MeanScore));
                    if (opt.IsSelected) selectedIdx = i;
                }

                if (this.cboOption.Items.Count > 0)
                {
                    this.cboOption.SelectedIndex = selectedIdx;
                }
            }
            finally
            {
                _suppressOptionChanged = false;
            }

            this.prgExport.Value = 0;
            this.prgExport.Minimum = 0;
            RefreshComponentsGrid();
        }

        private CandidateOption GetSelectedOption()
        {
            int idx = this.cboOption.SelectedIndex;
            if (idx < 0 || idx >= _options.Count) return null;
            return _options[idx];
        }

        private void RefreshComponentsGrid()
        {
            Scenario scenario = _session != null ? _session.CurrentScenario : null;
            CandidateOption opt = GetSelectedOption();

            _components = ReportExportService.BuildComponentList(
                scenario, opt, _outputGdbPath, _baseGdbPathFallback);

            this.dgvComponents.Rows.Clear();
            foreach (ReportComponentItem item in _components)
            {
                int rowIdx = this.dgvComponents.Rows.Add(
                    item.DefaultChecked,
                    item.Title,
                    item.FormatDisplay,
                    item.FileName,
                    item.StatusText);

                DataGridViewRow row = this.dgvComponents.Rows[rowIdx];
                row.Tag = item;
                if (!item.IsAvailable)
                {
                    row.DefaultCellStyle.ForeColor = Color.Firebrick;
                    row.Cells[0].ReadOnly = true;
                }
            }
        }

        private void SetAllChecks(bool check)
        {
            foreach (DataGridViewRow row in this.dgvComponents.Rows)
            {
                var item = row.Tag as ReportComponentItem;
                if (item == null || !item.IsAvailable)
                {
                    row.Cells[0].Value = false;
                    continue;
                }
                row.Cells[0].Value = check;
            }
        }

        private void BtnBrowse_Click(object sender, EventArgs e)
        {
            using (var dlg = new FolderBrowserDialog())
            {
                dlg.Description = "Chọn thư mục lưu hồ sơ báo cáo quyết định";
                dlg.ShowNewFolderButton = true;
                if (Directory.Exists(this.txtFolder.Text))
                {
                    dlg.SelectedPath = this.txtFolder.Text;
                }
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    this.txtFolder.Text = dlg.SelectedPath;
                }
            }
        }

        private void BtnExport_Click(object sender, EventArgs e)
        {
            Scenario scenario = _session != null ? _session.CurrentScenario : null;
            if (scenario == null)
            {
                MessageHelper.Warn(this, "Chưa có kịch bản hiện hành để xuất báo cáo.", "Thiếu kịch bản");
                return;
            }

            string folder = (this.txtFolder.Text ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(folder))
            {
                MessageHelper.Warn(this, "Vui lòng chọn thư mục lưu báo cáo.", "Thiếu thư mục lưu");
                this.txtFolder.Focus();
                return;
            }

            var selectedRows = new List<DataGridViewRow>();
            var missingSelected = new List<string>();

            foreach (DataGridViewRow row in this.dgvComponents.Rows)
            {
                bool isChecked = row.Cells[0].Value is bool b && b;
                if (!isChecked) continue;
                var item = row.Tag as ReportComponentItem;
                if (item == null) continue;
                if (!item.IsAvailable)
                {
                    missingSelected.Add(item.Title + " (" + item.StatusText + ")");
                }
                else
                {
                    selectedRows.Add(row);
                }
            }

            // Luồng thay thế 2a: thông báo thành phần thiếu
            if (missingSelected.Count > 0)
            {
                MessageHelper.Warn(
                    this,
                    "Một số thành phần được chọn chưa có dữ liệu:\n• " +
                    string.Join("\n• ", missingSelected) +
                    "\n\nVui lòng chạy use case tương ứng hoặc bỏ chọn các thành phần này.",
                    "Thiếu dữ liệu báo cáo");
                return;
            }

            if (selectedRows.Count == 0)
            {
                MessageHelper.Warn(this, "Vui lòng chọn ít nhất 1 thành phần báo cáo để xuất.", "Chưa chọn thành phần");
                return;
            }

            try
            {
                Directory.CreateDirectory(folder);
            }
            catch (Exception ex)
            {
                MessageHelper.Error(this, "Không thể tạo hoặc ghi vào thư mục lưu.\nChi tiết: " + ex.Message, "Lỗi thư mục lưu");
                return;
            }

            CandidateOption selectedOption = GetSelectedOption();
            var createdFiles = new List<string>();
            var failedMessages = new List<string>();

            SetExportingState(true, selectedRows.Count);
            try
            {
                int done = 0;
                foreach (DataGridViewRow row in selectedRows)
                {
                    var item = (ReportComponentItem)row.Tag;
                    row.Cells[4].Value = "Đang xuất…";
                    row.DefaultCellStyle.ForeColor = Color.FromArgb(31, 78, 121);
                    Application.DoEvents();

                    string createdPath, err;
                    bool ok = ReportExportService.ExportComponent(
                        item,
                        scenario,
                        selectedOption,
                        folder,
                        _outputGdbPath,
                        _baseGdbPathFallback,
                        _session.Map,
                        _pageLayout,
                        out createdPath,
                        out err);

                    if (ok)
                    {
                        createdFiles.Add(createdPath);
                        row.Cells[4].Value = "✔ Hoàn tất";
                        row.DefaultCellStyle.ForeColor = Color.DarkGreen;
                    }
                    else
                    {
                        // Luồng thay thế 3a: giữ các tệp đã xuất thành công, báo lỗi tệp thất bại
                        failedMessages.Add(item.FileName + ": " + err);
                        row.Cells[4].Value = "Lỗi: " + err;
                        row.DefaultCellStyle.ForeColor = Color.Firebrick;
                    }

                    done++;
                    this.prgExport.Value = done;
                    Application.DoEvents();
                }

                if (failedMessages.Count > 0)
                {
                    MessageHelper.Warn(
                        this,
                        string.Format(
                            "Đã xuất thành công {0} tệp, nhưng có {1} tệp bị lỗi (các tệp thành công vẫn được giữ nguyên):\n• {2}",
                            createdFiles.Count,
                            failedMessages.Count,
                            string.Join("\n• ", failedMessages)),
                        "Xuất báo cáo có lỗi");
                }

                if (createdFiles.Count > 0)
                {
                    using (var resultDlg = FrmExportResult.Create(createdFiles.ToArray()))
                    {
                        resultDlg.ShowDialog(this);
                    }
                }
            }
            finally
            {
                SetExportingState(false, selectedRows.Count);
            }
        }

        private void SetExportingState(bool exporting, int maxSteps)
        {
            _isExporting = exporting;
            this.btnExport.Enabled = !exporting;
            this.btnClose.Enabled = !exporting;
            this.btnSelectAll.Enabled = !exporting;
            this.btnClearSelection.Enabled = !exporting;
            this.grpTarget.Enabled = !exporting;
            this.dgvComponents.Enabled = !exporting;
            this.prgExport.Maximum = Math.Max(1, maxSteps);
            if (exporting) this.prgExport.Value = 0;
            this.Cursor = exporting ? Cursors.WaitCursor : Cursors.Default;
        }
    }
}
