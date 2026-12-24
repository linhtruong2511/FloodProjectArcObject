using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using ESRI.ArcGIS.Carto;
using FloodProject.Services;
using FloodProject.Utils;

namespace FloodProject.Forms
{
    /// <summary>
    /// Hộp thoại ghi nhãn đối tượng cho lớp Vector (UC04.2 / NT-10):
    /// bật/tắt nhãn, chọn trường, phông, cỡ, đậm/nghiêng, màu chữ và xem trước trực tiếp.
    /// </summary>
    public partial class FrmLayerLabels : Form
    {
        private static readonly Color LightPreviewBackground = Color.FromArgb(245, 245, 240);
        private static readonly Color DarkPreviewBackground = Color.FromArgb(55, 65, 81);
        private static readonly Color MutedPreviewForeColor = Color.FromArgb(122, 122, 122);

        private readonly IFeatureLayer _featureLayer;
        private readonly List<FieldOption> _fields = new List<FieldOption>();
        private readonly Dictionary<string, string> _sampleCache =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        private Font _previewFont;
        private bool _suppressEvents;

        public bool LabelsEnabled { get; private set; }

        public FrmLayerLabels()
        {
            InitializeComponent();
        }

        public FrmLayerLabels(IFeatureLayer featureLayer)
            : this()
        {
            _featureLayer = featureLayer;
            InitializeDialog();
        }

        private void InitializeDialog()
        {
            string layerName = TocLayerService.GetLayerDisplayName(_featureLayer);
            if (!string.IsNullOrWhiteSpace(layerName))
            {
                this.Text = "Ghi nhãn đối tượng – " + layerName;
            }

            _fields.Clear();
            if (_featureLayer != null && _featureLayer.FeatureClass != null)
            {
                _fields.AddRange(VectorSymbologyService.GetAttributeFields(_featureLayer.FeatureClass));
            }

            _suppressEvents = true;
            try
            {
                this.cboLabelField.Items.Clear();
                foreach (FieldOption field in _fields)
                {
                    this.cboLabelField.Items.Add(field);
                }

                this.numFontSize.Minimum = (decimal)LayerLabelService.MinFontSize;
                this.numFontSize.Maximum = (decimal)LayerLabelService.MaxFontSize;

                LayerLabelSettings current = LayerLabelService.ReadCurrentLabels(_featureLayer);
                ApplySettingsToControls(current);
                UpdateControlsEnabledState();
            }
            finally
            {
                _suppressEvents = false;
            }

            WireEvents();
            UpdatePreview();
        }

        private void WireEvents()
        {
            this.chkEnableLabels.CheckedChanged += OnSettingChanged;
            this.cboLabelField.SelectedIndexChanged += OnSettingChanged;
            this.cboFont.SelectedIndexChanged += OnSettingChanged;
            this.numFontSize.ValueChanged += OnSettingChanged;
            this.chkBold.CheckedChanged += OnSettingChanged;
            this.chkItalic.CheckedChanged += OnSettingChanged;

            this.btnTextColor.Click += BtnTextColor_Click;
            this.btnOk.Click += BtnOk_Click;
            this.FormClosed += FrmLayerLabels_FormClosed;
        }

        private void ApplySettingsToControls(LayerLabelSettings settings)
        {
            if (settings == null) return;

            this.chkEnableLabels.Checked = settings.Enabled;

            SelectFieldByName(settings.FieldName);
            if (this.cboLabelField.SelectedIndex < 0 && this.cboLabelField.Items.Count > 0)
            {
                string preferred = LayerLabelService.SuggestPreferredLabelField(_fields);
                SelectFieldByName(preferred);
            }

            SelectOrAddFont(settings.FontName);

            decimal clampedSize = (decimal)Math.Max(
                LayerLabelService.MinFontSize,
                Math.Min(LayerLabelService.MaxFontSize, settings.FontSize));
            this.numFontSize.Value = clampedSize;

            this.chkBold.Checked = settings.Bold;
            this.chkItalic.Checked = settings.Italic;
            this.btnTextColor.BackColor = settings.TextColor;
        }

        private void SelectFieldByName(string fieldName)
        {
            if (string.IsNullOrWhiteSpace(fieldName)) return;

            for (int i = 0; i < this.cboLabelField.Items.Count; i++)
            {
                var option = this.cboLabelField.Items[i] as FieldOption;
                if (option != null && string.Equals(option.Name, fieldName, StringComparison.OrdinalIgnoreCase))
                {
                    this.cboLabelField.SelectedIndex = i;
                    return;
                }
            }
        }

        private void SelectOrAddFont(string fontName)
        {
            string target = string.IsNullOrWhiteSpace(fontName)
                ? LayerLabelService.DefaultFontName
                : fontName.Trim();

            for (int i = 0; i < this.cboFont.Items.Count; i++)
            {
                if (string.Equals(Convert.ToString(this.cboFont.Items[i]), target, StringComparison.OrdinalIgnoreCase))
                {
                    this.cboFont.SelectedIndex = i;
                    return;
                }
            }

            int addedIndex = this.cboFont.Items.Add(target);
            this.cboFont.SelectedIndex = addedIndex;
        }

        private FieldOption GetSelectedField()
        {
            return this.cboLabelField.SelectedItem as FieldOption;
        }

        private void UpdateControlsEnabledState()
        {
            this.grpLabel.Enabled = this.chkEnableLabels.Checked;
        }

        private void OnSettingChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            UpdateControlsEnabledState();
            UpdatePreview();
        }

        private void BtnTextColor_Click(object sender, EventArgs e)
        {
            using (var dlg = new ColorDialog { FullOpen = true, Color = this.btnTextColor.BackColor })
            {
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                this.btnTextColor.BackColor = dlg.Color;
                UpdatePreview();
            }
        }

        private void BtnOk_Click(object sender, EventArgs e)
        {
            bool enabled = this.chkEnableLabels.Checked;
            FieldOption field = GetSelectedField();

            if (enabled && (field == null || string.IsNullOrWhiteSpace(field.Name)))
            {
                MessageHelper.Warn(this, LayerLabelService.MissingFieldError, "Ghi nhãn đối tượng");
                this.cboLabelField.Focus();
                return;
            }

            var settings = new LayerLabelSettings
            {
                Enabled = enabled,
                FieldName = field != null ? field.Name : null,
                FontName = Convert.ToString(this.cboFont.SelectedItem) ?? LayerLabelService.DefaultFontName,
                FontSize = (double)this.numFontSize.Value,
                Bold = this.chkBold.Checked,
                Italic = this.chkItalic.Checked,
                TextColor = this.btnTextColor.BackColor
            };

            string errorMessage;
            if (!LayerLabelService.ApplyLabels(_featureLayer, settings, out errorMessage))
            {
                MessageHelper.Error(this, errorMessage, "Ghi nhãn đối tượng");
                return;
            }

            LabelsEnabled = enabled;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void UpdatePreview()
        {
            DisposePreviewFont();

            if (!this.chkEnableLabels.Checked)
            {
                this.picPreview.BackColor = LightPreviewBackground;
                this.picPreviewLbl.ForeColor = MutedPreviewForeColor;
                this.picPreviewLbl.Text = LayerLabelService.DisabledPreviewText;
                _previewFont = new Font("Segoe UI", 9F, FontStyle.Italic);
                this.picPreviewLbl.Font = _previewFont;
                return;
            }

            FieldOption field = GetSelectedField();
            string sampleText = LayerLabelService.NoSampleDataText;
            if (field != null && !string.IsNullOrWhiteSpace(field.Name))
            {
                if (!_sampleCache.TryGetValue(field.Name, out sampleText))
                {
                    sampleText = LayerLabelService.GetSampleLabelText(_featureLayer, field.Name);
                    _sampleCache[field.Name] = sampleText;
                }
            }

            string fontName = Convert.ToString(this.cboFont.SelectedItem) ?? LayerLabelService.DefaultFontName;
            float fontSize = (float)Math.Min((double)this.numFontSize.Value, 48.0);
            FontStyle style = FontStyle.Regular;
            if (this.chkBold.Checked) style |= FontStyle.Bold;
            if (this.chkItalic.Checked) style |= FontStyle.Italic;

            try
            {
                _previewFont = new Font(fontName, fontSize, style);
            }
            catch
            {
                _previewFont = new Font("Segoe UI", fontSize, style);
            }

            Color textColor = this.btnTextColor.BackColor;
            double luminance = (0.299 * textColor.R + 0.587 * textColor.G + 0.114 * textColor.B) / 255.0;
            this.picPreview.BackColor = luminance > 0.85 ? DarkPreviewBackground : LightPreviewBackground;
            this.picPreviewLbl.ForeColor = textColor;
            this.picPreviewLbl.Font = _previewFont;
            this.picPreviewLbl.Text = sampleText;
        }

        private void DisposePreviewFont()
        {
            if (_previewFont != null)
            {
                this.picPreviewLbl.Font = this.Font;
                _previewFont.Dispose();
                _previewFont = null;
            }
        }

        private void FrmLayerLabels_FormClosed(object sender, FormClosedEventArgs e)
        {
            DisposePreviewFont();
        }
    }
}
