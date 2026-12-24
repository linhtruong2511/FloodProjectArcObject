using System;
using System.Collections.Generic;
using System.Windows.Forms;
using ESRI.ArcGIS.Carto;
using ESRI.ArcGIS.Geometry;
using FloodProject.Services;
using FloodProject.Utils;

namespace FloodProject.Forms
{
    /// <summary>
    /// Hộp thoại tự động tính diện tích (m², ha) hoặc chiều dài (m) từ hình học
    /// vào trường số đã chọn (UC05.2 / NT-15).
    /// </summary>
    public partial class FrmCalculateGeometry : Form
    {
        private sealed class NumericFieldItem
        {
            public AttributeFieldInfo Field { get; set; }

            public override string ToString()
            {
                if (Field == null) return string.Empty;
                if (string.Equals(Field.DisplayName, Field.Name, StringComparison.OrdinalIgnoreCase))
                {
                    return Field.Name;
                }
                return Field.DisplayName + " (" + Field.Name + ")";
            }
        }

        private readonly IFeatureLayer _featureLayer;
        private readonly IMap _map;
        private readonly List<int> _selectedOids = new List<int>();
        private bool _isAreaLayer;
        private bool _isLengthLayer;

        public string TargetFieldName { get; private set; }
        public GeometryCalcKind CalcKind { get; private set; }
        public int UpdatedCount { get; private set; }
        public int SkippedCount { get; private set; }
        public string SummaryMessage { get; private set; }

        public FrmCalculateGeometry()
        {
            InitializeComponent();
            this.btnOk.DialogResult = DialogResult.None;
            this.btnOk.Click += btnOk_Click;
        }

        public FrmCalculateGeometry(IFeatureLayer featureLayer, IMap map)
            : this()
        {
            _featureLayer = featureLayer;
            _map = map;
            InitializeForLayer();
        }

        private void InitializeForLayer()
        {
            this.cboNumericField.Items.Clear();

            if (!AttributeTableService.IsValidLayer(_featureLayer) || _featureLayer.FeatureClass == null)
            {
                this.btnOk.Enabled = false;
                return;
            }

            esriGeometryType shapeType = _featureLayer.FeatureClass.ShapeType;
            _isAreaLayer = FieldManagementService.IsAreaGeometry(shapeType);
            _isLengthLayer = FieldManagementService.IsLengthGeometry(shapeType);

            this.rdoM2.Enabled = _isAreaLayer;
            this.rdoHa.Enabled = _isAreaLayer;
            this.rdoLength.Enabled = _isLengthLayer;

            if (_isAreaLayer)
            {
                this.rdoHa.Checked = true;
            }
            else if (_isLengthLayer)
            {
                this.rdoLength.Checked = true;
            }

            List<AttributeFieldInfo> numericFields = FieldManagementService.GetEditableNumericFields(_featureLayer);
            int preferredIndex = 0;
            for (int i = 0; i < numericFields.Count; i++)
            {
                AttributeFieldInfo info = numericFields[i];
                this.cboNumericField.Items.Add(new NumericFieldItem { Field = info });
                if (_isAreaLayer && (info.Name.IndexOf("DienTich", StringComparison.OrdinalIgnoreCase) >= 0
                    || info.Name.IndexOf("Area", StringComparison.OrdinalIgnoreCase) >= 0))
                {
                    preferredIndex = i;
                }
                else if (_isLengthLayer && (info.Name.IndexOf("ChieuDai", StringComparison.OrdinalIgnoreCase) >= 0
                    || info.Name.IndexOf("Length", StringComparison.OrdinalIgnoreCase) >= 0
                    || info.Name.IndexOf("Len", StringComparison.OrdinalIgnoreCase) >= 0))
                {
                    preferredIndex = i;
                }
            }

            if (this.cboNumericField.Items.Count > 0)
            {
                this.cboNumericField.SelectedIndex = preferredIndex;
            }

            _selectedOids.Clear();
            _selectedOids.AddRange(AttributeTableService.GetSelectedOids(_featureLayer));

            this.chkSelectedOnly.Text = string.Format(
                "Chỉ tính cho các đối tượng đang chọn ({0})",
                AttributeTableService.FormatCount(_selectedOids.Count));
            this.chkSelectedOnly.Checked = false;
            this.chkSelectedOnly.Enabled = _selectedOids.Count > 0;

            this.btnOk.Enabled = (_isAreaLayer || _isLengthLayer) && this.cboNumericField.Items.Count > 0;
        }

        private GeometryCalcKind GetSelectedCalcKind()
        {
            if (this.rdoLength.Checked) return GeometryCalcKind.LengthMeters;
            if (this.rdoM2.Checked) return GeometryCalcKind.AreaSquareMeters;
            return GeometryCalcKind.AreaHectares;
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            var selectedItem = this.cboNumericField.SelectedItem as NumericFieldItem;
            if (selectedItem == null || selectedItem.Field == null)
            {
                MessageHelper.Warn(this, FieldManagementService.NoEditableNumericFieldError, "Tính diện tích / chiều dài");
                return;
            }

            string fieldName = selectedItem.Field.Name;
            GeometryCalcKind kind = GetSelectedCalcKind();
            bool selectedOnly = this.chkSelectedOnly.Enabled && this.chkSelectedOnly.Checked;

            Cursor previousCursor = this.Cursor;
            this.Cursor = Cursors.WaitCursor;
            this.btnOk.Enabled = false;
            this.btnCancel.Enabled = false;

            try
            {
                int updatedCount;
                int skippedCount;
                string errorMessage;
                if (!FieldManagementService.TryCalculateGeometry(
                        _featureLayer,
                        fieldName,
                        kind,
                        selectedOnly,
                        _selectedOids,
                        _map,
                        out updatedCount,
                        out skippedCount,
                        out errorMessage))
                {
                    MessageHelper.Error(this, errorMessage, "Tính diện tích / chiều dài");
                    return;
                }

                TargetFieldName = fieldName;
                CalcKind = kind;
                UpdatedCount = updatedCount;
                SkippedCount = skippedCount;

                string label = FieldManagementService.GetGeometryCalcLabel(kind);
                if (skippedCount > 0)
                {
                    SummaryMessage = string.Format(
                        "Đã tính {0} vào trường \"{1}\" cho {2} đối tượng (bỏ qua {3} đối tượng rỗng hoặc tràn số).",
                        label,
                        fieldName,
                        AttributeTableService.FormatCount(updatedCount),
                        AttributeTableService.FormatCount(skippedCount));
                }
                else
                {
                    SummaryMessage = string.Format(
                        "Đã tính {0} vào trường \"{1}\" cho {2} đối tượng.",
                        label,
                        fieldName,
                        AttributeTableService.FormatCount(updatedCount));
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            finally
            {
                this.Cursor = previousCursor;
                if (!this.IsDisposed)
                {
                    this.btnOk.Enabled = true;
                    this.btnCancel.Enabled = true;
                }
            }
        }
    }
}
