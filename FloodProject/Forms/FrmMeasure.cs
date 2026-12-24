using System;
using System.Windows.Forms;
using FloodProject.Services;

namespace FloodProject.Forms
{
    /// <summary>
    /// Cửa sổ đo khoảng cách / chiều dài tuyến và đo diện tích trên bản đồ (UC08 / NT-22).
    /// </summary>
    public partial class FrmMeasure : Form
    {
        private MeasureService _service;
        private MeasureSnapshot _lastSnapshot;

        public FrmMeasure()
        {
            InitializeComponent();
            InitializeUi();
        }

        public FrmMeasure(MeasureService service)
        {
            InitializeComponent();
            _service = service;
            InitializeUi();
        }

        private void InitializeUi()
        {
            // Xóa số liệu mẫu có sẵn trong Designer.
            ClearResultBoxes();

            if (_service != null)
            {
                if (_service.Mode == MeasureMode.Area)
                {
                    this.rdoArea.Checked = true;
                }
                else
                {
                    this.rdoDistance.Checked = true;
                }

                _service.MeasurementUpdated += Service_MeasurementUpdated;
                _lastSnapshot = _service.GetCurrentSnapshot();
                RenderSnapshot(_lastSnapshot);
            }

            this.rdoDistance.CheckedChanged += ModeRadio_CheckedChanged;
            this.rdoArea.CheckedChanged += ModeRadio_CheckedChanged;
            this.cboLengthUnit.SelectedIndexChanged += UnitCombo_SelectedIndexChanged;
            this.cboAreaUnit.SelectedIndexChanged += UnitCombo_SelectedIndexChanged;
            this.btnDelete.Click += BtnDelete_Click;
            this.btnClose.Click += (s, e) => this.Close();
            this.FormClosed += FrmMeasure_FormClosed;

            UpdateAreaUnitEnabled();
        }

        private MeasureLengthUnit SelectedLengthUnit
        {
            get
            {
                return this.cboLengthUnit.SelectedIndex == 0
                    ? MeasureLengthUnit.Meters
                    : MeasureLengthUnit.Kilometers;
            }
        }

        private MeasureAreaUnit SelectedAreaUnit
        {
            get
            {
                return this.cboAreaUnit.SelectedIndex == 0
                    ? MeasureAreaUnit.SquareMeters
                    : MeasureAreaUnit.Hectares;
            }
        }

        private void ModeRadio_CheckedChanged(object sender, EventArgs e)
        {
            var radio = sender as RadioButton;
            if (radio == null || !radio.Checked) return;

            UpdateAreaUnitEnabled();
            if (_service != null)
            {
                _service.SetMode(this.rdoArea.Checked ? MeasureMode.Area : MeasureMode.Distance);
            }
        }

        private void UnitCombo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_lastSnapshot != null)
            {
                RenderSnapshot(_lastSnapshot);
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (_service != null)
            {
                _service.ClearMeasurement();
            }
            else
            {
                ClearResultBoxes();
            }
        }

        private void Service_MeasurementUpdated(object sender, MeasureSnapshot snapshot)
        {
            if (this.IsDisposed) return;
            _lastSnapshot = snapshot;
            RenderSnapshot(snapshot);
        }

        private void RenderSnapshot(MeasureSnapshot snapshot)
        {
            if (snapshot == null)
            {
                ClearResultBoxes();
                return;
            }

            if (!string.IsNullOrWhiteSpace(snapshot.StatusMessage))
            {
                this.lblGuide.Text = snapshot.StatusMessage;
            }

            if (snapshot.VertexCount < 2 && snapshot.TotalLengthMeters <= 0)
            {
                ClearResultBoxes();
                return;
            }

            MeasureLengthUnit lenUnit = SelectedLengthUnit;
            MeasureAreaUnit areaUnit = SelectedAreaUnit;

            this.txtLastSegment.Text = MeasureService.FormatLength(
                snapshot.LastSegmentMeters,
                lenUnit,
                snapshot.IsUnknownUnits);
            this.txtTotalLength.Text = MeasureService.FormatLength(
                snapshot.TotalLengthMeters,
                lenUnit,
                snapshot.IsUnknownUnits);

            if (snapshot.Mode == MeasureMode.Area && snapshot.VertexCount >= 3)
            {
                this.txtArea.Text = MeasureService.FormatArea(
                    snapshot.AreaSquareMeters,
                    areaUnit,
                    snapshot.IsUnknownUnits);
            }
            else
            {
                this.txtArea.Text = "—";
            }
        }

        private void ClearResultBoxes()
        {
            this.txtLastSegment.Text = string.Empty;
            this.txtTotalLength.Text = string.Empty;
            this.txtArea.Text = string.Empty;
        }

        private void UpdateAreaUnitEnabled()
        {
            bool isArea = this.rdoArea.Checked;
            this.cboAreaUnit.Enabled = isArea;
            this.lbl_cboAreaUnit.Enabled = isArea;
        }

        private void FrmMeasure_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (_service != null)
            {
                _service.MeasurementUpdated -= Service_MeasurementUpdated;
            }
        }
    }
}
