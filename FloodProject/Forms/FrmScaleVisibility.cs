using System;
using System.Windows.Forms;
using FloodProject.Services;
using FloodProject.Utils;

namespace FloodProject.Forms
{
    /// <summary>
    /// Hộp thoại thiết lập khoảng tỷ lệ hiển thị của lớp trên bản đồ (UC03.2 / NT-08).
    /// </summary>
    public partial class FrmScaleVisibility : Form
    {
        public bool ShowAtAllScales { get; private set; }
        public double MinScale { get; private set; }
        public double MaxScale { get; private set; }

        public FrmScaleVisibility()
        {
            InitializeComponent();
            this.numMin.ThousandsSeparator = true;
            this.numMax.ThousandsSeparator = true;
            this.btnOk.DialogResult = DialogResult.None;
            this.btnOk.Click += btnOk_Click;
            this.rdoAllScales.CheckedChanged += ScaleMode_CheckedChanged;
            this.rdoRange.CheckedChanged += ScaleMode_CheckedChanged;
            UpdateScaleInputsState();
        }

        public FrmScaleVisibility(string layerName, double currentMinScale, double currentMaxScale)
            : this()
        {
            if (!string.IsNullOrWhiteSpace(layerName))
            {
                this.Text = "Tỷ lệ hiển thị của lớp – " + layerName;
            }

            if (currentMinScale <= 0 && currentMaxScale <= 0)
            {
                this.rdoAllScales.Checked = true;
            }
            else
            {
                this.rdoRange.Checked = true;
                this.numMin.Value = currentMinScale > 0
                    ? ClampToControl(currentMinScale, this.numMin)
                    : this.numMin.Maximum;
                this.numMax.Value = currentMaxScale > 0
                    ? ClampToControl(currentMaxScale, this.numMax)
                    : this.numMax.Minimum;
            }

            UpdateScaleInputsState();
        }

        private void ScaleMode_CheckedChanged(object sender, EventArgs e)
        {
            UpdateScaleInputsState();
        }

        private void UpdateScaleInputsState()
        {
            bool useRange = this.rdoRange.Checked;
            this.lbl_numMin.Enabled = useRange;
            this.numMin.Enabled = useRange;
            this.lbl_numMax.Enabled = useRange;
            this.numMax.Enabled = useRange;
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            if (this.rdoAllScales.Checked)
            {
                ShowAtAllScales = true;
                MinScale = 0;
                MaxScale = 0;
                this.DialogResult = DialogResult.OK;
                this.Close();
                return;
            }

            decimal minVal = this.numMin.Value;
            decimal maxVal = this.numMax.Value;
            if (minVal < maxVal)
            {
                MessageHelper.Error(
                    this,
                    TocLayerService.InvalidScaleRangeError,
                    "Tỷ lệ hiển thị của lớp");
                this.numMin.Focus();
                return;
            }

            ShowAtAllScales = false;
            MinScale = (double)minVal;
            MaxScale = (double)maxVal;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private static decimal ClampToControl(double value, NumericUpDown control)
        {
            if (double.IsNaN(value) || double.IsInfinity(value))
            {
                return control.Minimum;
            }

            double rounded = Math.Round(value);
            if (rounded < (double)control.Minimum) return control.Minimum;
            if (rounded > (double)control.Maximum) return control.Maximum;
            return (decimal)rounded;
        }
    }
}
