using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using ESRI.ArcGIS.Carto;
using ESRI.ArcGIS.Geodatabase;
using FloodProject.Services;
using FloodProject.Utils;

namespace FloodProject.Forms
{
    /// <summary>
    /// Hộp thoại sửa thuộc tính của một đối tượng (UC05.3 / NT-16).
    /// Tự động sinh control theo cấu trúc trường, kiểm tra kiểu dữ liệu, trường bắt buộc,
    /// độ dài chuỗi và miền giá trị (CodedValueDomain / RangeDomain).
    /// </summary>
    public partial class FrmEditAttributes : Form
    {
        private static readonly Color ErrorBackColor = Color.MistyRose;
        private static readonly Color ErrorForeColor = Color.FromArgb(198, 40, 40);
        private static readonly Color ReadOnlyBackColor = SystemColors.Control;

        private readonly IFeatureLayer _featureLayer;
        private readonly AttributeTableMetadata _metadata;
        private readonly int _oid;
        private readonly List<FieldEditor> _editors = new List<FieldEditor>();
        private readonly ToolTip _toolTip = new ToolTip();
        private readonly ErrorProvider _errorProvider = new ErrorProvider();
        private Panel _scrollPanel;
        private bool _isInitializing = true;

        private sealed class FieldEditor
        {
            public AttributeFieldInfo Field { get; set; }
            public Label Label { get; set; }
            public Control Control { get; set; }
            public object InitialRawValue { get; set; }
            public Color NormalBackColor { get; set; }
            public Color NormalForeColor { get; set; }
            public string BaseTooltip { get; set; }
            public string LegacyInvalidHint { get; set; }
        }

        public FrmEditAttributes()
        {
            InitializeComponent();
            this.btnOk.DialogResult = DialogResult.None;
            this.lblError.Visible = false;
            this.lblError.Text = string.Empty;
            this.txtObjectId.TabStop = false;
            _errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;
        }

        public FrmEditAttributes(IFeatureLayer featureLayer, AttributeTableMetadata metadata, int oid)
            : this()
        {
            _featureLayer = featureLayer;
            _metadata = metadata;
            _oid = oid;

            this.Text = string.Format("Sửa thuộc tính đối tượng (OBJECTID = {0})", oid);
            this.lblError.Height = 36;
            this.lblError.Padding = new Padding(10, 4, 10, 4);
            this.lblError.TextAlign = ContentAlignment.MiddleLeft;
            this.btnOk.Click += BtnOk_Click;

            SetupScrollableContainer();
            BuildFieldEditors();
            _isInitializing = false;
        }

        public int UpdatedCellCount { get; private set; }

        public bool LoadSucceeded { get; private set; }

        public string LoadErrorMessage { get; private set; }

        private void SetupScrollableContainer()
        {
            _scrollPanel = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                Padding = new Padding(0, 0, 8, 0)
            };

            this.Controls.Remove(this.fldAttributes);
            this.fldAttributes.Dock = DockStyle.Top;
            this.fldAttributes.AutoSize = true;
            this.fldAttributes.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            this.fldAttributes.Padding = new Padding(10, 8, 22, 8);
            this.fldAttributes.ColumnStyles.Clear();
            this.fldAttributes.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160F));
            this.fldAttributes.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

            _scrollPanel.Controls.Add(this.fldAttributes);
            this.Controls.Add(_scrollPanel);
            this.Controls.SetChildIndex(_scrollPanel, 0);
            this.Controls.SetChildIndex(this.lblError, 1);
            this.Controls.SetChildIndex(this.pnlBtn, 2);
        }

        private void BuildFieldEditors()
        {
            _editors.Clear();
            this.fldAttributes.SuspendLayout();
            this.fldAttributes.Controls.Clear();
            this.fldAttributes.RowStyles.Clear();

            Dictionary<string, object> values;
            string errorMessage;
            if (!AttributeEditService.TryLoadFeatureValues(_featureLayer, _metadata, _oid, out values, out errorMessage))
            {
                LoadSucceeded = false;
                LoadErrorMessage = errorMessage;
                ShowErrorBanner(errorMessage);
                this.btnOk.Enabled = false;
                this.fldAttributes.ResumeLayout();
                return;
            }

            LoadSucceeded = true;
            this.fldAttributes.RowCount = _metadata.Fields.Count;
            int estimatedHeight = 16;
            int tabIndex = 0;

            for (int row = 0; row < _metadata.Fields.Count; row++)
            {
                AttributeFieldInfo field = _metadata.Fields[row];
                object rawValue;
                values.TryGetValue(field.Name, out rawValue);
                if (rawValue == null) rawValue = DBNull.Value;

                string baseTooltip = AttributeEditService.BuildFieldConstraintHint(field);
                string labelText = field.DisplayName + (field.IsRequired ? " *" : string.Empty);

                var label = new Label
                {
                    AutoSize = false,
                    AutoEllipsis = true,
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleLeft,
                    Text = labelText,
                    Margin = new Padding(3, 2, 6, 2)
                };
                _toolTip.SetToolTip(label, baseTooltip);

                string legacyHint = null;
                Control editorCtrl = CreateEditorControl(field, rawValue, ref tabIndex, out legacyHint);
                _toolTip.SetToolTip(editorCtrl, string.IsNullOrEmpty(legacyHint) ? baseTooltip : baseTooltip + "\n" + legacyHint);

                bool isMultiline = editorCtrl is TextBox tb && tb.Multiline;
                int rowHeight = isMultiline ? 68 : 32;
                estimatedHeight += rowHeight;

                this.fldAttributes.RowStyles.Add(new RowStyle(SizeType.Absolute, rowHeight));
                this.fldAttributes.Controls.Add(label, 0, row);
                this.fldAttributes.Controls.Add(editorCtrl, 1, row);

                var editor = new FieldEditor
                {
                    Field = field,
                    Label = label,
                    Control = editorCtrl,
                    InitialRawValue = rawValue,
                    NormalBackColor = editorCtrl.BackColor,
                    NormalForeColor = editorCtrl.ForeColor,
                    BaseTooltip = baseTooltip,
                    LegacyInvalidHint = legacyHint
                };
                _editors.Add(editor);

                if (field.CanEdit)
                {
                    WireClearErrorOnChange(editor);
                }
            }

            this.fldAttributes.ResumeLayout();

            bool hasAnyEditable = _editors.Any(e => e.Field.CanEdit);
            this.btnOk.Enabled = hasAnyEditable;
            if (!hasAnyEditable)
            {
                ShowErrorBanner(AttributeEditService.NoEditableFieldsError);
            }

            int targetClientHeight = Math.Max(220, Math.Min(560, estimatedHeight + this.pnlBtn.Height + 40));
            this.ClientSize = new Size(Math.Max(this.ClientSize.Width, 540), targetClientHeight);
        }

        private Control CreateEditorControl(
            AttributeFieldInfo field,
            object rawValue,
            ref int tabIndex,
            out string legacyInvalidHint)
        {
            legacyInvalidHint = null;

            if (!field.CanEdit)
            {
                var readOnlyBox = new TextBox
                {
                    Anchor = AnchorStyles.Left | AnchorStyles.Right,
                    ReadOnly = true,
                    TabStop = false,
                    BackColor = ReadOnlyBackColor,
                    ForeColor = SystemColors.WindowText,
                    Text = FormatDisplayText(field, rawValue)
                };
                if (field.IsNumeric)
                {
                    readOnlyBox.TextAlign = HorizontalAlignment.Right;
                }
                return readOnlyBox;
            }

            if (field.HasCodedDomain)
            {
                var combo = new ComboBox
                {
                    Anchor = AnchorStyles.Left | AnchorStyles.Right,
                    DropDownStyle = ComboBoxStyle.DropDownList,
                    DisplayMember = "DisplayName",
                    ValueMember = "CodeKey",
                    DataSource = field.CodedValues.ToList(),
                    TabIndex = tabIndex++
                };

                string key = AttributeEditService.ToDomainKey(rawValue);
                int matchIdx = field.CodedValues.FindIndex(opt => string.Equals(opt.CodeKey, key, StringComparison.Ordinal));
                if (matchIdx >= 0)
                {
                    combo.SelectedIndex = matchIdx;
                }
                else
                {
                    combo.SelectedIndex = -1;
                    if (!AttributeEditService.IsNullInput(rawValue))
                    {
                        legacyInvalidHint = "Giá trị hiện tại trong dữ liệu (\""
                            + Convert.ToString(rawValue, CultureInfo.CurrentCulture)
                            + "\") không thuộc danh mục miền giá trị.";
                    }
                }
                return combo;
            }

            if (field.FieldType == esriFieldType.esriFieldTypeDate)
            {
                var picker = new DateTimePicker
                {
                    Anchor = AnchorStyles.Left,
                    Width = 190,
                    Format = DateTimePickerFormat.Custom,
                    ShowCheckBox = true,
                    TabIndex = tabIndex++
                };

                if (rawValue is DateTime dt)
                {
                    bool hasTime = dt.TimeOfDay.Ticks > 0;
                    picker.CustomFormat = hasTime ? "dd/MM/yyyy HH:mm:ss" : "dd/MM/yyyy";
                    DateTime clamped = dt < picker.MinDate ? picker.MinDate : (dt > picker.MaxDate ? picker.MaxDate : dt);
                    picker.Value = clamped;
                    picker.Checked = true;
                }
                else
                {
                    picker.CustomFormat = "dd/MM/yyyy";
                    picker.Value = DateTime.Today;
                    picker.Checked = false;
                }

                return picker;
            }

            bool isMultilineText = field.FieldType == esriFieldType.esriFieldTypeString
                && (field.Length >= 200 || IsNoteLikeField(field.Name));

            var textBox = new TextBox
            {
                Anchor = isMultilineText
                    ? (AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top | AnchorStyles.Bottom)
                    : (AnchorStyles.Left | AnchorStyles.Right),
                Multiline = isMultilineText,
                AcceptsReturn = isMultilineText,
                ScrollBars = isMultilineText ? ScrollBars.Vertical : ScrollBars.None,
                Height = isMultilineText ? 60 : 23,
                Text = FormatEditText(field, rawValue),
                TabIndex = tabIndex++
            };

            if (field.IsNumeric)
            {
                textBox.TextAlign = HorizontalAlignment.Right;
            }

            return textBox;
        }

        private void WireClearErrorOnChange(FieldEditor editor)
        {
            EventHandler clearHandler = (s, e) =>
            {
                if (_isInitializing) return;
                ClearFieldError(editor);
            };

            if (editor.Control is TextBox tb)
            {
                tb.TextChanged += clearHandler;
            }
            else if (editor.Control is ComboBox cbo)
            {
                cbo.SelectedIndexChanged += clearHandler;
            }
            else if (editor.Control is DateTimePicker dtp)
            {
                dtp.ValueChanged += clearHandler;
            }
        }

        private void BtnOk_Click(object sender, EventArgs e)
        {
            HideErrorBanner();

            var changes = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
            var invalidEditors = new List<KeyValuePair<FieldEditor, string>>();

            foreach (FieldEditor editor in _editors)
            {
                if (!editor.Field.CanEdit) continue;

                ClearFieldError(editor);
                object rawInput = ReadControlInput(editor);
                AttributeValidationResult result = AttributeEditService.ValidateValue(editor.Field, rawInput);
                if (!result.IsValid)
                {
                    invalidEditors.Add(new KeyValuePair<FieldEditor, string>(editor, result.ErrorMessage));
                    continue;
                }

                if (!ValuesEqual(editor.Field, editor.InitialRawValue, result.ParsedDbValue))
                {
                    changes[editor.Field.Name] = result.ParsedDbValue;
                }
            }

            if (invalidEditors.Count > 0)
            {
                foreach (KeyValuePair<FieldEditor, string> pair in invalidEditors)
                {
                    ApplyFieldError(pair.Key, pair.Value);
                }

                string banner = invalidEditors.Count == 1
                    ? invalidEditors[0].Value
                    : string.Format("{0} (và {1} trường lỗi khác)", invalidEditors[0].Value, invalidEditors.Count - 1);
                ShowErrorBanner(banner);
                invalidEditors[0].Key.Control.Focus();
                return;
            }

            if (changes.Count == 0)
            {
                this.DialogResult = DialogResult.Cancel;
                this.Close();
                return;
            }

            var changesByOid = new Dictionary<int, Dictionary<string, object>>
            {
                { _oid, changes }
            };

            int updatedFeatures;
            int updatedCells;
            string errorMessage;
            if (!AttributeEditService.TrySaveEdits(
                    _featureLayer,
                    _metadata,
                    changesByOid,
                    out updatedFeatures,
                    out updatedCells,
                    out errorMessage))
            {
                ShowErrorBanner(errorMessage);
                MessageHelper.Error(this, errorMessage, "Sửa thuộc tính");
                return;
            }

            UpdatedCellCount = updatedCells;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private static object ReadControlInput(FieldEditor editor)
        {
            if (editor.Control is ComboBox cbo)
            {
                return cbo.SelectedValue ?? AttributeEditService.NullDomainKey;
            }

            if (editor.Control is DateTimePicker dtp)
            {
                return dtp.Checked ? (object)dtp.Value : DBNull.Value;
            }

            if (editor.Control is TextBox tb)
            {
                return tb.Text;
            }

            return DBNull.Value;
        }

        private void ApplyFieldError(FieldEditor editor, string message)
        {
            editor.Label.ForeColor = ErrorForeColor;
            if (editor.Control is TextBox || editor.Control is ComboBox)
            {
                editor.Control.BackColor = ErrorBackColor;
                editor.Control.ForeColor = ErrorForeColor;
            }
            _errorProvider.SetError(editor.Control, message);
            _toolTip.SetToolTip(editor.Control, message);
        }

        private void ClearFieldError(FieldEditor editor)
        {
            editor.Label.ForeColor = SystemColors.ControlText;
            editor.Control.BackColor = editor.NormalBackColor;
            editor.Control.ForeColor = editor.NormalForeColor;
            _errorProvider.SetError(editor.Control, string.Empty);
            string tip = string.IsNullOrEmpty(editor.LegacyInvalidHint)
                ? editor.BaseTooltip
                : editor.BaseTooltip + "\n" + editor.LegacyInvalidHint;
            _toolTip.SetToolTip(editor.Control, tip);
        }

        private void ShowErrorBanner(string message)
        {
            this.lblError.Text = "⚠ " + (message ?? string.Empty);
            this.lblError.Visible = true;
            _toolTip.SetToolTip(this.lblError, message ?? string.Empty);
        }

        private void HideErrorBanner()
        {
            this.lblError.Visible = false;
            this.lblError.Text = string.Empty;
        }

        private static bool ValuesEqual(AttributeFieldInfo field, object initialRaw, object validatedDb)
        {
            if (field.FieldType == esriFieldType.esriFieldTypeString)
            {
                string s1 = initialRaw == null || initialRaw == DBNull.Value
                    ? string.Empty
                    : (Convert.ToString(initialRaw, CultureInfo.CurrentCulture) ?? string.Empty);
                string s2 = validatedDb == null || validatedDb == DBNull.Value
                    ? string.Empty
                    : (Convert.ToString(validatedDb, CultureInfo.CurrentCulture) ?? string.Empty);
                return string.Equals(s1, s2, StringComparison.Ordinal);
            }

            bool initNull = AttributeEditService.IsNullInput(initialRaw);
            bool nextNull = validatedDb == null || validatedDb == DBNull.Value;
            if (initNull && nextNull) return true;
            if (initNull != nextNull) return false;

            if (field.FieldType == esriFieldType.esriFieldTypeDate && initialRaw is DateTime d1 && validatedDb is DateTime d2)
            {
                return d1 == d2;
            }

            if (field.IsNumeric)
            {
                try
                {
                    double n1 = Convert.ToDouble(initialRaw, CultureInfo.InvariantCulture);
                    double n2 = Convert.ToDouble(validatedDb, CultureInfo.InvariantCulture);
                    if (field.FieldType == esriFieldType.esriFieldTypeSingle)
                    {
                        return Math.Abs((float)n1 - (float)n2) < 1e-6f;
                    }
                    return Math.Abs(n1 - n2) < 1e-10;
                }
                catch
                {
                    return false;
                }
            }

            return string.Equals(
                Convert.ToString(initialRaw, CultureInfo.InvariantCulture),
                Convert.ToString(validatedDb, CultureInfo.InvariantCulture),
                StringComparison.Ordinal);
        }

        private static string FormatDisplayText(AttributeFieldInfo field, object rawValue)
        {
            if (rawValue == null || rawValue == DBNull.Value) return string.Empty;

            if (field.FieldType == esriFieldType.esriFieldTypeDate && rawValue is DateTime dt)
            {
                return dt.TimeOfDay.Ticks > 0
                    ? dt.ToString("dd/MM/yyyy HH:mm:ss", CultureInfo.CurrentCulture)
                    : dt.ToString("dd/MM/yyyy", CultureInfo.CurrentCulture);
            }

            if (field.FieldType == esriFieldType.esriFieldTypeDouble || field.FieldType == esriFieldType.esriFieldTypeSingle)
            {
                try
                {
                    return Convert.ToDouble(rawValue, CultureInfo.InvariantCulture).ToString("0.####", CultureInfo.CurrentCulture);
                }
                catch
                {
                    // fallback
                }
            }

            return Convert.ToString(rawValue, CultureInfo.CurrentCulture) ?? string.Empty;
        }

        private static string FormatEditText(AttributeFieldInfo field, object rawValue)
        {
            if (rawValue == null || rawValue == DBNull.Value) return string.Empty;

            if (field.FieldType == esriFieldType.esriFieldTypeDouble)
            {
                try
                {
                    return Convert.ToDouble(rawValue, CultureInfo.InvariantCulture).ToString("G15", CultureInfo.InvariantCulture);
                }
                catch
                {
                    // fallback
                }
            }
            else if (field.FieldType == esriFieldType.esriFieldTypeSingle)
            {
                try
                {
                    return Convert.ToSingle(rawValue, CultureInfo.InvariantCulture).ToString("G7", CultureInfo.InvariantCulture);
                }
                catch
                {
                    // fallback
                }
            }

            return Convert.ToString(rawValue, CultureInfo.InvariantCulture) ?? string.Empty;
        }

        private static bool IsNoteLikeField(string fieldName)
        {
            if (string.IsNullOrEmpty(fieldName)) return false;
            return fieldName.IndexOf("GhiChu", StringComparison.OrdinalIgnoreCase) >= 0
                || fieldName.IndexOf("Note", StringComparison.OrdinalIgnoreCase) >= 0
                || fieldName.IndexOf("MoTa", StringComparison.OrdinalIgnoreCase) >= 0
                || fieldName.IndexOf("Desc", StringComparison.OrdinalIgnoreCase) >= 0
                || fieldName.IndexOf("DiaChi", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _errorProvider.Dispose();
            _toolTip.Dispose();
            base.OnFormClosed(e);
        }
    }
}
