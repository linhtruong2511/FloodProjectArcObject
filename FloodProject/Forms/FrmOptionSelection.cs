using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using ESRI.ArcGIS.Carto;
using ESRI.ArcGIS.Geometry;
using FloodProject.Models;
using FloodProject.Services;
using FloodProject.Utils;

namespace FloodProject.Forms
{
    /// <summary>
    /// Màn hình lựa chọn và xếp hạng phương án vị trí trạm cứu hộ lũ lụt (UC14 / RQ-09, RQ-10).
    /// </summary>
    public partial class FrmOptionSelection : Form
    {
        private static readonly CultureInfo ViCulture = CultureInfo.GetCultureInfo("vi-VN");

        private readonly AnalysisSession _session;
        private readonly IActiveView _activeView;
        private readonly Action _onMapChanged;
        private readonly Action<IGeometry> _flashGeometry;

        private PictureBox _previewBox;
        private RasterGridData _cachedLevelGrid;
        private string _cachedLevelRasterPath;
        private string _cachedGdbPath;
        private List<CandidateOption> _displayedOptions = new List<CandidateOption>();
        private bool _isRunning;
        private bool _suppressSelectionZoom;

        public FrmOptionSelection()
        {
            InitializeComponent();
            EnsurePreviewPictureBox();
            WireEvents();
            ResetEmptyUi();
        }

        public FrmOptionSelection(
            AnalysisSession session,
            IActiveView activeView,
            Action onMapChanged,
            Action<IGeometry> flashGeometry)
            : this()
        {
            _session = session;
            _activeView = activeView;
            _onMapChanged = onMapChanged;
            _flashGeometry = flashGeometry;

            LoadFromScenario();
        }

        public bool IsRunning
        {
            get { return _isRunning; }
        }

        private void EnsurePreviewPictureBox()
        {
            _previewBox = new PictureBox
            {
                Dock = DockStyle.Fill,
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.FromArgb(245, 245, 240),
                Visible = false
            };
            this.picPA.Controls.Add(_previewBox);
            _previewBox.BringToFront();
        }

        private void WireEvents()
        {
            this.rdoLevel.CheckedChanged += (s, e) => UpdateThresholdControlState();
            this.rdoThreshold.CheckedChanged += (s, e) => UpdateThresholdControlState();
            this.btnRun.Click += BtnRun_Click;
            this.btnZoomIn.Click += BtnZoomIn_Click;
            this.btnExtent.Click += BtnExtent_Click;
            this.btnExport.Click += BtnExport_Click;
            this.btnClose.Click += (s, e) => this.Close();

            this.dgvRanking.SelectionChanged += DgvRanking_SelectionChanged;
            this.dgvRanking.CellClick += DgvRanking_CellClick;
            this.FormClosing += FrmOptionSelection_FormClosing;
            this.FormClosed += (s, e) => DisposePreviewImage();
        }

        private void FrmOptionSelection_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_isRunning)
            {
                e.Cancel = true;
                MessageHelper.Info(this, "Đang chạy trích xuất phương án, vui lòng chờ hoàn tất.", "Đang xử lý");
            }
        }

        private void ResetEmptyUi()
        {
            this.dgvRanking.Rows.Clear();
            ClearDetails();
            this.btnZoomIn.Enabled = false;
            this.btnExport.Enabled = false;
            this.btnExtent.Enabled = false;
            this.slResult.Text = "Nhập tham số rồi bấm [Chạy trích xuất].";
            this.slScenarioShort.Text = "—";
            UpdateThresholdControlState();
        }

        public void LoadFromScenario()
        {
            Scenario scenario = _session != null ? _session.CurrentScenario : null;
            if (scenario == null)
            {
                ResetEmptyUi();
                return;
            }

            _cachedGdbPath = WorkspaceHelper.ResolveOutputGdbPath(scenario.Environment);
            this.slScenarioShort.Text = scenario.DisplayTitle;

            // Điều chỉnh giới hạn ngưỡng S theo thang điểm hiện hành của bản đồ thích nghi
            string scaleCode = scenario.Suitability != null ? scenario.Suitability.ScaleCode : "1-5";
            double scaleMax = OverlayService.GetScaleMax(scaleCode);
            decimal decMax = (decimal)scaleMax;
            this.numThreshold.Maximum = decMax;
            this.numThreshold.Minimum = 0m;
            this.numThreshold.Increment = scaleMax <= 1.0 ? 0.05m : 0.10m;

            double defaultThreshold = scaleMax <= 1.0 ? 0.80 : 4.00;
            this.numThreshold.Value = ClampDecimal(defaultThreshold, this.numThreshold.Minimum, this.numThreshold.Maximum);

            // Khởi tạo tham số mặc định từ kịch bản hoặc lần chạy trước
            if (scenario.OptionSelection != null)
            {
                OptionSelectionResult prev = scenario.OptionSelection;
                this.rdoLevel.Checked = prev.UseVerySuitableLevel;
                this.rdoThreshold.Checked = !prev.UseVerySuitableLevel;
                this.numThreshold.Value = ClampDecimal(prev.ScoreThreshold, this.numThreshold.Minimum, this.numThreshold.Maximum);
                this.numArea.Value = ClampDecimal(prev.MinAreaSquareMeters, this.numArea.Minimum, this.numArea.Maximum);
                this.numOptions.Value = ClampDecimal(prev.RequestedCount, this.numOptions.Minimum, this.numOptions.Maximum);
                this.numRadius.Value = ClampDecimal(prev.ServiceRadiusMeters, this.numRadius.Minimum, this.numRadius.Maximum);
            }
            else if (scenario.Parameters != null)
            {
                this.rdoLevel.Checked = true;
                this.numArea.Value = ClampDecimal(
                    scenario.Parameters.MinAreaSquareMeters > 0 ? scenario.Parameters.MinAreaSquareMeters : 5000.0,
                    this.numArea.Minimum,
                    this.numArea.Maximum);
                this.numRadius.Value = ClampDecimal(
                    scenario.Parameters.ServiceRadiusMeters > 0 ? scenario.Parameters.ServiceRadiusMeters : 2000.0,
                    this.numRadius.Minimum,
                    this.numRadius.Maximum);
            }

            UpdateThresholdControlState();
            UpdateHouseholdsColumnHeader((double)this.numRadius.Value);

            if (scenario.OptionSelection != null &&
                scenario.OptionSelection.Options != null &&
                scenario.OptionSelection.Options.Count > 0)
            {
                EnsureLevelGridCache(scenario);
                BindRankingTable(scenario.OptionSelection);
            }
            else
            {
                this.dgvRanking.Rows.Clear();
                _displayedOptions = new List<CandidateOption>();
                ClearDetails();
                this.btnZoomIn.Enabled = false;
                this.btnExport.Enabled = false;
                this.btnExtent.Enabled = false;

                string scorePath, levelPath, err;
                if (OptionSelectionService.HasSuitabilityMap(scenario, _cachedGdbPath, out scorePath, out levelPath, out err))
                {
                    this.slResult.Text = "Sẵn sàng trích xuất vùng ứng viên từ bản đồ thích nghi.";
                }
                else
                {
                    this.slResult.Text = "Chưa có bản đồ thích nghi (UC13).";
                }
            }
        }

        private void UpdateThresholdControlState()
        {
            this.numThreshold.Enabled = this.rdoThreshold.Checked;
        }

        private void UpdateHouseholdsColumnHeader(double radiusMeters)
        {
            this.dgvRanking_Households.HeaderText = string.Format(
                ViCulture,
                "Số hộ / nhà trong {0:N0} m",
                radiusMeters);
        }

        private void BtnRun_Click(object sender, EventArgs e)
        {
            if (_isRunning || _session == null) return;

            Scenario scenario = _session.CurrentScenario;
            if (scenario == null)
            {
                MessageHelper.Warn(this, "Chưa có kịch bản hiện hành.", "Thiếu kịch bản");
                return;
            }

            var parameters = new OptionSelectionParams
            {
                UseVerySuitableLevel = this.rdoLevel.Checked,
                ScoreThreshold = (double)this.numThreshold.Value,
                MinAreaSquareMeters = (double)this.numArea.Value,
                RequestedCount = (int)this.numOptions.Value,
                ServiceRadiusMeters = (double)this.numRadius.Value
            };

            string gdbPath = WorkspaceHelper.ResolveOutputGdbPath(scenario.Environment);
            _cachedGdbPath = gdbPath;

            // Lưu lại tham số dùng gần nhất vào kịch bản
            if (scenario.Parameters != null)
            {
                scenario.Parameters.MinAreaSquareMeters = parameters.MinAreaSquareMeters;
                scenario.Parameters.ServiceRadiusMeters = parameters.ServiceRadiusMeters;
            }

            SetRunningState(true);
            try
            {
                IMap map = _session.Map;
                string baseGdbFallback = FindBaseGdbNearMap(map);

                OptionSelectionRunResult run = OptionSelectionService.RunSelection(
                    scenario,
                    parameters,
                    map,
                    gdbPath,
                    baseGdbFallback,
                    progress =>
                    {
                        this.slResult.Text = progress;
                        Application.DoEvents();
                    });

                if (!run.Success)
                {
                    this.slResult.Text = run.NoRegionsFound
                        ? "Không có vùng nào thỏa mãn điều kiện."
                        : "Trích xuất không thành công.";

                    if (run.NoRegionsFound)
                    {
                        MessageHelper.Warn(this, run.Message, "Không có vùng thỏa mãn");
                    }
                    else
                    {
                        MessageHelper.Error(this, run.Message, "Lỗi trích xuất phương án");
                    }
                    return;
                }

                // Tải lại bộ nhớ đệm lưới mức thích nghi để vẽ ảnh thu nhỏ tức thì
                _cachedLevelGrid = null;
                _cachedLevelRasterPath = null;
                EnsureLevelGridCache(scenario);

                BindRankingTable(run.Result);
                _session.NotifyScenarioModified();
                _onMapChanged?.Invoke();

                if (run.FewerThanRequested)
                {
                    MessageHelper.Info(
                        this,
                        string.Format(
                            ViCulture,
                            "Chỉ tìm thấy {0} vùng thỏa mãn (ít hơn {1} phương án yêu cầu). Hệ thống hiển thị tất cả vùng có được.",
                            run.Result.TotalQualifiedCount,
                            parameters.RequestedCount),
                        "Ít hơn số phương án yêu cầu");
                }

                if (!string.IsNullOrWhiteSpace(run.WarningMessage))
                {
                    MessageHelper.Warn(this, run.WarningMessage, "Lưu ý khi trích xuất phương án");
                }

                // Phóng tới phương án hạng 1 sau khi trích xuất thành công
                if (_displayedOptions.Count > 0)
                {
                    ZoomToOption(_displayedOptions[0]);
                }
            }
            finally
            {
                SetRunningState(false);
            }
        }

        private void BindRankingTable(OptionSelectionResult res)
        {
            _suppressSelectionZoom = true;
            try
            {
                this.dgvRanking.Rows.Clear();
                _displayedOptions = res != null && res.Options != null
                    ? res.Options.OrderBy(o => o.Rank).ToList()
                    : new List<CandidateOption>();

                UpdateHouseholdsColumnHeader(res != null ? res.ServiceRadiusMeters : (double)this.numRadius.Value);

                foreach (CandidateOption opt in _displayedOptions)
                {
                    int rowIdx = this.dgvRanking.Rows.Add(
                        opt.Rank,
                        opt.ShortCode,
                        opt.AreaSquareMeters.ToString("N0", ViCulture),
                        opt.AreaHectares.ToString("0.00", ViCulture),
                        opt.MeanScore.ToString("0.00", ViCulture),
                        opt.DistanceToRoadMeters.ToString("N0", ViCulture),
                        opt.HouseholdsServed.ToString("N0", ViCulture),
                        opt.MeanSlopeDegrees.ToString("0.0", ViCulture));
                    this.dgvRanking.Rows[rowIdx].Tag = opt;
                }

                bool hasRows = this.dgvRanking.Rows.Count > 0;
                this.btnZoomIn.Enabled = hasRows;
                this.btnExport.Enabled = hasRows;
                this.btnExtent.Enabled = hasRows;

                if (hasRows)
                {
                    this.dgvRanking.ClearSelection();
                    this.dgvRanking.Rows[0].Selected = true;
                    ShowOptionDetails(_displayedOptions[0]);

                    int total = res != null ? res.TotalQualifiedCount : _displayedOptions.Count;
                    this.slResult.Text = string.Format(
                        ViCulture,
                        "Đã tạo lớp VungUngVien: {0} vùng sau lọc · hiển thị {1} phương án đầu",
                        total,
                        _displayedOptions.Count);
                }
                else
                {
                    ClearDetails();
                    this.slResult.Text = "Chưa có phương án nào được hiển thị.";
                }
            }
            finally
            {
                _suppressSelectionZoom = false;
            }
        }

        private CandidateOption GetSelectedOption()
        {
            if (this.dgvRanking.SelectedRows.Count == 0) return null;
            return this.dgvRanking.SelectedRows[0].Tag as CandidateOption;
        }

        private void DgvRanking_SelectionChanged(object sender, EventArgs e)
        {
            if (_suppressSelectionZoom) return;
            CandidateOption opt = GetSelectedOption();
            if (opt != null)
            {
                ShowOptionDetails(opt);
            }
            else
            {
                ClearDetails();
            }
        }

        private void DgvRanking_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= this.dgvRanking.Rows.Count) return;
            var opt = this.dgvRanking.Rows[e.RowIndex].Tag as CandidateOption;
            if (opt != null)
            {
                ShowOptionDetails(opt);
                ZoomToOption(opt);
            }
        }

        private void BtnZoomIn_Click(object sender, EventArgs e)
        {
            CandidateOption opt = GetSelectedOption();
            if (opt == null)
            {
                MessageHelper.Info(this, "Vui lòng chọn một phương án trong bảng xếp hạng.", "Phóng tới phương án");
                return;
            }
            ZoomToOption(opt);
        }

        private void ZoomToOption(CandidateOption opt)
        {
            if (opt == null || _session == null || _activeView == null) return;

            IPolygon poly;
            bool ok = OptionSelectionService.SelectAndZoomToOption(
                _session.Map,
                _activeView,
                _cachedGdbPath,
                opt.OptionCode,
                out poly);

            if (ok && poly != null)
            {
                try { _flashGeometry?.Invoke(poly); } catch { }
                ArcComHelper.ReleaseComObject(poly);
            }
        }

        private void BtnExtent_Click(object sender, EventArgs e)
        {
            CandidateOption opt = GetSelectedOption();
            if (opt == null)
            {
                MessageHelper.Info(this, "Vui lòng chọn một phương án trong bảng xếp hạng trước khi xác định phạm vi phục vụ.", "Chọn phương án");
                return;
            }

            string baseGdbFallback = FindBaseGdbNearMap(_session != null ? _session.Map : null);
            using (var form = new FrmServiceArea(
                _session,
                _activeView,
                opt,
                _cachedGdbPath,
                baseGdbFallback,
                _onMapChanged))
            {
                form.ShowDialog(this);
            }
        }

        private void BtnExport_Click(object sender, EventArgs e)
        {
            Scenario scenario = _session != null ? _session.CurrentScenario : null;
            string kb = scenario != null && !string.IsNullOrWhiteSpace(scenario.Code)
                ? WorkspaceHelper.SanitizeDatasetName(scenario.Code, "KB01")
                : "KB01";

            FrmExportTable.ShowExportDialog(
                this,
                TableExportSource.FromDataGridView(
                    this.dgvRanking,
                    "BangXepHang_" + kb,
                    "BangXepHang",
                    "Bảng xếp hạng phương án"));
        }

        private void ShowOptionDetails(CandidateOption opt)
        {
            if (opt == null)
            {
                ClearDetails();
                return;
            }

            Scenario scenario = _session != null ? _session.CurrentScenario : null;
            double radius = scenario != null && scenario.OptionSelection != null
                ? scenario.OptionSelection.ServiceRadiusMeters
                : (double)this.numRadius.Value;

            this.txtCode.Text = opt.OptionCode;
            this.txtAreaShort.Text = string.Format(
                ViCulture,
                "{0:N0} m² ({1:0.00} ha)",
                opt.AreaSquareMeters,
                opt.AreaHectares);
            this.txtScore.Text = opt.MeanScore.ToString("0.00", ViCulture);
            this.txtDistance.Text = string.Format(ViCulture, "{0:N0} m", opt.DistanceToRoadMeters);
            this.txtHouseholds.Text = string.Format(
                ViCulture,
                "{0:N0} nhà (~{1:N0} dân, {2:N0} nhà vùng ngập) / {3:N0} m",
                opt.HouseholdsServed,
                opt.PopulationServed,
                opt.FloodedHouseholdsServed,
                radius);
            this.txtSlope.Text = string.Format(ViCulture, "{0:0.0}°", opt.MeanSlopeDegrees);
            this.txtCenter.Text = string.Format(
                ViCulture,
                "X {0:N0} · Y {1:N0}",
                opt.CentroidX,
                opt.CentroidY);

            RenderPreviewForOption(opt);
        }

        private void ClearDetails()
        {
            this.txtCode.Text = string.Empty;
            this.txtAreaShort.Text = string.Empty;
            this.txtScore.Text = string.Empty;
            this.txtDistance.Text = string.Empty;
            this.txtHouseholds.Text = string.Empty;
            this.txtSlope.Text = string.Empty;
            this.txtCenter.Text = string.Empty;
            DisposePreviewImage();
            if (_previewBox != null) _previewBox.Visible = false;
            this.picPALbl.Text = "Chọn một phương án để xem\r\nvị trí trên bản đồ thích nghi";
            this.picPALbl.Visible = true;
        }

        private void EnsureLevelGridCache(Scenario scenario)
        {
            string scorePath, levelPath, err;
            if (!OptionSelectionService.HasSuitabilityMap(scenario, _cachedGdbPath, out scorePath, out levelPath, out err))
                return;

            if (_cachedLevelGrid != null && string.Equals(_cachedLevelRasterPath, levelPath, StringComparison.OrdinalIgnoreCase))
                return;

            _cachedLevelGrid = StandardizationService.ReadRaster(levelPath, out err);
            _cachedLevelRasterPath = _cachedLevelGrid != null ? levelPath : null;
        }

        private void RenderPreviewForOption(CandidateOption opt)
        {
            DisposePreviewImage();

            if (_cachedLevelGrid == null || string.IsNullOrEmpty(_cachedGdbPath))
            {
                _previewBox.Visible = false;
                this.picPALbl.Text = string.Format("Vị trí phương án {0}\r\ntrên bản đồ thích nghi", opt.ShortCode);
                this.picPALbl.Visible = true;
                return;
            }

            IPolygon poly = OptionSelectionService.GetOptionGeometry(_cachedGdbPath, opt.OptionCode);
            if (poly == null)
            {
                _previewBox.Visible = false;
                this.picPALbl.Text = string.Format("Vị trí phương án {0}\r\ntrên bản đồ thích nghi", opt.ShortCode);
                this.picPALbl.Visible = true;
                return;
            }

            try
            {
                int w = Math.Max(220, this.picPA.ClientSize.Width);
                int h = Math.Max(110, this.picPA.ClientSize.Height);
                Bitmap bmp = OptionSelectionService.RenderOptionPreviewBitmap(_cachedLevelGrid, poly, w, h);
                if (bmp != null)
                {
                    _previewBox.Image = bmp;
                    _previewBox.Visible = true;
                    this.picPALbl.Visible = false;
                }
                else
                {
                    _previewBox.Visible = false;
                    this.picPALbl.Text = string.Format("Vị trí phương án {0}\r\ntrên bản đồ thích nghi", opt.ShortCode);
                    this.picPALbl.Visible = true;
                }
            }
            finally
            {
                ArcComHelper.ReleaseComObject(poly);
            }
        }

        private void DisposePreviewImage()
        {
            if (_previewBox != null && _previewBox.Image != null)
            {
                Image old = _previewBox.Image;
                _previewBox.Image = null;
                old.Dispose();
            }
        }

        private void SetRunningState(bool running)
        {
            _isRunning = running;
            this.btnRun.Enabled = !running;
            this.btnClose.Enabled = !running;
            this.grpParam.Enabled = !running;
            this.Cursor = running ? System.Windows.Forms.Cursors.WaitCursor : System.Windows.Forms.Cursors.Default;
        }

        private static decimal ClampDecimal(double value, decimal min, decimal max)
        {
            decimal d;
            try
            {
                d = Convert.ToDecimal(value);
            }
            catch
            {
                return min;
            }
            if (d < min) return min;
            if (d > max) return max;
            return d;
        }

        private static string FindBaseGdbNearMap(IMap map)
        {
            if (map == null) return null;
            string[] candidates = { "GiaoThong", "DanCu", "VungNgapLichSu", "DEM_30m", "DoDoc_30m" };
            foreach (string name in candidates)
            {
                ILayer layer = AnalysisEnvironmentService.FindLayerByName(map, name);
                string path = WorkspaceHelper.GetLayerDatasetPath(layer);
                if (!string.IsNullOrEmpty(path))
                {
                    int idx = path.IndexOf(".gdb", StringComparison.OrdinalIgnoreCase);
                    if (idx >= 0) return path.Substring(0, idx + 4);
                }
            }
            return null;
        }
    }
}
