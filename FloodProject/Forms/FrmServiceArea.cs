using System;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using ESRI.ArcGIS.Carto;
using FloodProject.Models;
using FloodProject.Services;
using FloodProject.Utils;

namespace FloodProject.Forms
{
    /// <summary>
    /// Màn hình xác định phạm vi phục vụ của một phương án trạm cứu hộ (UC16 / RQ-12).
    /// </summary>
    public partial class FrmServiceArea : Form
    {
        private static readonly CultureInfo ViCulture = CultureInfo.GetCultureInfo("vi-VN");

        private readonly AnalysisSession _session;
        private readonly IActiveView _activeView;
        private readonly CandidateOption _option;
        private readonly string _outputGdbPath;
        private readonly string _baseGdbPathFallback;
        private readonly Action _onMapChanged;

        private bool _hasRoadNetwork;
        private string _roadNetworkUnavailableReason = string.Empty;
        private bool _isRunning;

        public FrmServiceArea()
        {
            InitializeComponent();
            WireEvents();
        }

        public FrmServiceArea(
            AnalysisSession session,
            IActiveView activeView,
            CandidateOption option,
            string outputGdbPath,
            string baseGdbPathFallback,
            Action onMapChanged)
            : this()
        {
            _session = session;
            _activeView = activeView;
            _option = option;
            _outputGdbPath = outputGdbPath;
            _baseGdbPathFallback = baseGdbPathFallback;
            _onMapChanged = onMapChanged;

            InitializeState();
        }

        public ServiceAreaResult LatestResult { get; private set; }

        private void WireEvents()
        {
            this.rdoBuffer.CheckedChanged += (s, e) => UpdateMethodWarning();
            this.rdoRoadNetwork.CheckedChanged += (s, e) => UpdateMethodWarning();
            this.btnRun.Click += BtnRun_Click;
            this.btnExport.Click += BtnExport_Click;
            this.btnClose.Click += (s, e) => this.Close();
            this.FormClosing += FrmServiceArea_FormClosing;
        }

        private void FrmServiceArea_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_isRunning)
            {
                e.Cancel = true;
                MessageHelper.Info(this, "Đang tính phạm vi phục vụ, vui lòng chờ hoàn tất.", "Đang xử lý");
            }
        }

        private void InitializeState()
        {
            this.dgvResult.Rows.Clear();
            this.lblWarning.Visible = false;
            this.btnExport.Enabled = false;

            if (_option != null)
            {
                this.lblOption.Text = string.Format(
                    ViCulture,
                    "Phương án đang chọn: {0} (hạng {1}) – {2:N0} m², điểm thích nghi {3:0.00}",
                    _option.OptionCode,
                    _option.Rank,
                    _option.AreaSquareMeters,
                    _option.MeanScore);
                this.dgvResult_Option.HeaderText = "Phương án " + _option.ShortCode;
            }
            else
            {
                this.lblOption.Text = "Chưa có phương án nào được chọn.";
                this.btnRun.Enabled = false;
            }

            Scenario scenario = _session != null ? _session.CurrentScenario : null;
            double defaultRadius = 2000.0;
            if (scenario != null && scenario.OptionSelection != null && scenario.OptionSelection.ServiceRadiusMeters > 0)
            {
                defaultRadius = scenario.OptionSelection.ServiceRadiusMeters;
            }
            else if (scenario != null && scenario.Parameters != null && scenario.Parameters.ServiceRadiusMeters > 0)
            {
                defaultRadius = scenario.Parameters.ServiceRadiusMeters;
            }

            if (defaultRadius > (double)this.numRadius.Maximum) defaultRadius = (double)this.numRadius.Maximum;
            if (defaultRadius < (double)this.numRadius.Minimum) defaultRadius = (double)this.numRadius.Minimum;
            this.numRadius.Value = Convert.ToDecimal(defaultRadius);

            // Kiểm tra sẵn tính khả dụng của Network Analyst / Network Dataset
            bool hasLic, hasNd;
            _hasRoadNetwork = ServiceAreaService.CheckRoadNetworkAvailability(
                _session != null ? _session.Map : null,
                _baseGdbPathFallback,
                out hasLic,
                out hasNd,
                out _roadNetworkUnavailableReason);

            // Hiển thị kết quả cũ nếu phương án này đã từng chạy UC16
            if (scenario != null && _option != null && scenario.ServiceAreas != null)
            {
                ServiceAreaResult existing = scenario.ServiceAreas.FirstOrDefault(sa =>
                    string.Equals(sa.OptionCode, _option.OptionCode, StringComparison.OrdinalIgnoreCase));
                if (existing != null)
                {
                    LatestResult = existing;
                    if (existing.RadiusMeters >= (double)this.numRadius.Minimum && existing.RadiusMeters <= (double)this.numRadius.Maximum)
                    {
                        this.numRadius.Value = Convert.ToDecimal(existing.RadiusMeters);
                    }
                    BindResultTable(existing);
                }
            }

            UpdateMethodWarning();
        }

        private void UpdateMethodWarning()
        {
            if (this.rdoRoadNetwork.Checked && !_hasRoadNetwork)
            {
                this.lblWarning.Text = "⚠ " + _roadNetworkUnavailableReason.Replace("\n", " ");
                this.lblWarning.Visible = true;
            }
            else
            {
                this.lblWarning.Visible = false;
            }
        }

        private void BtnRun_Click(object sender, EventArgs e)
        {
            if (_option == null || _session == null)
            {
                MessageHelper.Warn(this, "Chưa chọn phương án hợp lệ từ bảng xếp hạng (UC14).", "Thiếu phương án");
                return;
            }

            // Luồng thay thế 2a: chọn mạng đường khi không có Network Analyst hoặc Network Dataset
            if (this.rdoRoadNetwork.Checked && !_hasRoadNetwork)
            {
                this.lblWarning.Text = "⚠ " + _roadNetworkUnavailableReason.Replace("\n", " ");
                this.lblWarning.Visible = true;
                MessageHelper.Warn(this, _roadNetworkUnavailableReason, "Không khả dụng mạng đường");
                return;
            }

            // Luồng thay thế 2b: bán kính <= 0
            double radius = (double)this.numRadius.Value;
            if (radius <= 0)
            {
                MessageHelper.Error(this, "Bán kính phục vụ phải là số thực lớn hơn 0 (m).", "Tham số không hợp lệ");
                this.numRadius.Focus();
                return;
            }

            if (this.rdoRoadNetwork.Checked)
            {
                // Chưa có bộ giải ServiceArea mạng đường tùy chỉnh vì dữ liệu chuẩn không kèm Network Dataset
                MessageHelper.Warn(
                    this,
                    "Phương pháp theo mạng đường không ngập hiện chưa có lớp mạng đường (Network Dataset) đã cấu hình.\nVui lòng chọn phương pháp Vùng đệm (Buffer) theo bán kính.",
                    "Không khả dụng mạng đường");
                return;
            }

            SetRunningState(true);
            try
            {
                ServiceAreaRunResult run = ServiceAreaService.RunBufferServiceArea(
                    _session.CurrentScenario,
                    _option,
                    radius,
                    _session.Map,
                    _outputGdbPath,
                    _baseGdbPathFallback,
                    status =>
                    {
                        this.grpResult.Text = "Kết quả – " + status;
                        Application.DoEvents();
                    });

                this.grpResult.Text = "Kết quả và so sánh với cơ sở hiện có (CoSoHienCo)";

                if (!run.Success)
                {
                    MessageHelper.Error(this, run.Message, "Lỗi xác định phạm vi phục vụ");
                    return;
                }

                LatestResult = run.Result;
                BindResultTable(run.Result);
                _session.NotifyScenarioModified();
                _onMapChanged?.Invoke();

                if (_activeView != null)
                {
                    _activeView.Refresh();
                }

                if (!string.IsNullOrWhiteSpace(run.WarningMessage))
                {
                    MessageHelper.Warn(this, run.WarningMessage, "Lưu ý khi xác định phạm vi phục vụ");
                }
            }
            finally
            {
                SetRunningState(false);
            }
        }

        private void BindResultTable(ServiceAreaResult res)
        {
            this.dgvResult.Rows.Clear();
            if (res == null)
            {
                this.btnExport.Enabled = false;
                return;
            }

            string pctText = res.ExistingAreaKm2 > 1e-9
                ? string.Format(ViCulture, " (+{0:0.0}%)", res.AddedAreaPercent)
                : string.Empty;

            this.dgvResult.Rows.Add(
                "Diện tích vùng phục vụ (ha)",
                res.OptionAreaHa.ToString("N1", ViCulture),
                res.ExistingAreaHa.ToString("N1", ViCulture),
                string.Format(ViCulture, "+{0:N1}{1}", res.AddedAreaHa, pctText));

            this.dgvResult.Rows.Add(
                "Diện tích vùng phục vụ (km²)",
                res.OptionAreaKm2.ToString("0.00", ViCulture),
                res.ExistingAreaKm2.ToString("0.00", ViCulture),
                string.Format(ViCulture, "+{0:0.00}{1}", res.AddedAreaKm2, pctText));

            this.dgvResult.Rows.Add(
                "Số nhà dân được ứng cứu",
                res.OptionHouseholds.ToString("N0", ViCulture),
                res.ExistingHouseholds.ToString("N0", ViCulture),
                string.Format(ViCulture, "+{0:N0}", res.AddedHouseholds));

            this.dgvResult.Rows.Add(
                "Dân số được ứng cứu (người)",
                res.OptionPopulation.ToString("N0", ViCulture),
                res.ExistingPopulation.ToString("N0", ViCulture),
                string.Format(ViCulture, "+{0:N0}", res.AddedPopulation));

            this.dgvResult.Rows.Add(
                "Số nhà vùng ngập được ứng cứu",
                res.OptionFloodedHouseholds.ToString("N0", ViCulture),
                res.ExistingFloodedHouseholds.ToString("N0", ViCulture),
                string.Format(ViCulture, "+{0:N0}", res.AddedFloodedHouseholds));

            this.dgvResult.Rows.Add(
                "Phương pháp / bán kính",
                string.Format(ViCulture, "{0} ({1:N0} m)", res.MethodDisplay, res.RadiusMeters),
                string.Format(ViCulture, "Buffer {0:N0} m", res.RadiusMeters),
                "—");

            this.btnExport.Enabled = true;
        }

        private void BtnExport_Click(object sender, EventArgs e)
        {
            if (this.dgvResult.Rows.Count == 0)
            {
                MessageHelper.Info(this, "Chưa có kết quả phạm vi phục vụ để xuất.", "Xuất bảng");
                return;
            }

            string code = _option != null && !string.IsNullOrWhiteSpace(_option.OptionCode)
                ? WorkspaceHelper.SanitizeDatasetName(_option.OptionCode, "PA01")
                : "PA01";

            FrmExportTable.ShowExportDialog(
                this,
                TableExportSource.FromDataGridView(
                    this.dgvResult,
                    "PhamViPhucVu_" + code,
                    "PhamViPhucVu",
                    "Bảng so sánh phạm vi phục vụ – " + code));
        }

        private void SetRunningState(bool running)
        {
            _isRunning = running;
            this.btnRun.Enabled = !running;
            this.btnClose.Enabled = !running;
            this.grpMethod.Enabled = !running;
            this.Cursor = running ? Cursors.WaitCursor : Cursors.Default;
        }
    }
}
