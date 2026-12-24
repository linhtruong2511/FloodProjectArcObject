using System;
using System.Windows.Forms;
using ESRI.ArcGIS.Carto;
using FloodProject.Services;
using FloodProject.Utils;

namespace FloodProject.Forms
{
    /// <summary>
    /// Hộp thoại thêm trường thuộc tính mới cho lớp vector (UC05.2 / NT-15).
    /// </summary>
    public partial class FrmAddField : Form
    {
        private readonly IFeatureLayer _featureLayer;
        private readonly bool _isShapefile;

        public string AddedFieldName { get; private set; }

        public FrmAddField()
        {
            InitializeComponent();
            ConfigureControls();
            WireEvents();
        }

        public FrmAddField(IFeatureLayer featureLayer)
            : this()
        {
            _featureLayer = featureLayer;
            _isShapefile = featureLayer != null && FieldManagementService.IsShapefile(featureLayer.FeatureClass);
            // Không cắt cụt tên khi gõ quá giới hạn để người dùng nhận thông báo lỗi rõ ràng khi nhấn Lưu.
            this.txtName.MaxLength = 128;

            UpdateHintLabel();
        }

        private void ConfigureControls()
        {
            this.btnOk.DialogResult = DialogResult.None;
            this.txtName.Text = string.Empty;
            this.txtName.MaxLength = 128;
            this.cboType.SelectedIndex = 3; // Double
            this.numLength.Minimum = FieldManagementService.MinTextFieldLength;
            this.numLength.Maximum = FieldManagementService.MaxTextFieldLength;
            this.numLength.Value = 50;
            this.lblHint.AutoSize = false;
            UpdateLengthControlState();
            UpdateHintLabel();
        }

        private void WireEvents()
        {
            this.cboType.SelectedIndexChanged += (s, e) =>
            {
                UpdateLengthControlState();
                UpdateHintLabel();
            };
            this.btnOk.Click += btnOk_Click;
            this.Shown += (s, e) =>
            {
                this.txtName.Focus();
                this.txtName.SelectAll();
            };
        }

        private bool IsTextTypeSelected()
        {
            string selected = this.cboType.SelectedItem as string;
            return string.Equals(selected, "Text", StringComparison.OrdinalIgnoreCase);
        }

        private void UpdateLengthControlState()
        {
            bool isText = IsTextTypeSelected();
            this.numLength.Enabled = isText;
            this.lbl_numLength.Text = isText ? "Độ dài *" : "Độ dài";
        }

        private void UpdateHintLabel()
        {
            if (_isShapefile)
            {
                this.lblHint.Text = IsTextTypeSelected()
                    ? "Shapefile: tên tối đa 10 ký tự; độ dài Text từ 1–255."
                    : "Shapefile: tên tối đa 10 ký tự. Độ dài chỉ có hiệu lực với Text.";
            }
            else
            {
                this.lblHint.Text = IsTextTypeSelected()
                    ? "Tên tối đa 64 ký tự, không dấu/khoảng trắng; độ dài Text từ 1–255."
                    : "Độ dài chỉ có hiệu lực với kiểu Text.";
            }
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            if (_featureLayer == null)
            {
                MessageHelper.Error(this, FieldManagementService.InvalidLayerError, "Thêm trường thuộc tính");
                return;
            }

            string typeLabel = this.cboType.SelectedItem as string;
            int textLength = (int)this.numLength.Value;

            string addedName;
            string errorMessage;
            if (!FieldManagementService.TryAddField(
                    _featureLayer,
                    this.txtName.Text,
                    typeLabel,
                    textLength,
                    out addedName,
                    out errorMessage))
            {
                MessageHelper.Warn(this, errorMessage, "Thêm trường thuộc tính");
                this.txtName.Focus();
                this.txtName.SelectAll();
                return;
            }

            AddedFieldName = addedName;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
