using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using ESRI.ArcGIS.Carto;
using ESRI.ArcGIS.Geodatabase;
using FloodProject.Models;
using FloodProject.Services;
using FloodProject.Utils;

namespace FloodProject.Forms
{
    /// <summary>
    /// Form thêm / sửa một tiêu chí và bảng chuẩn hóa (ngưỡng liên tục hoặc giá trị rời rạc) (UC11.1 / RQ-01).
    /// Danh sách lớp nguồn và giá trị rời rạc chỉ đọc từ các lớp đang nạp trên bản đồ (IMap).
    /// </summary>
    public partial class FrmCriterion : Form
    {
        private readonly IMap _map;
        private readonly IList<Criterion> _existingCriteria;
        private readonly Criterion _editingCriterion;
        private readonly bool _isEditMode;

        private DataGridViewComboBoxColumn _toComboColumn;
        private Panel _pnlDiscreteBar;
        private ComboBox _cboValueField;
        private Button _btnLoadValues;
        private DataGridView _dgvDiscrete;
        private bool _isLoading;

        private static readonly string[] DefaultUpperBoundPresets =
        {
            "∞",
            "100",
            "500",
            "1000",
            "2000",
            "5000"
        };

        public Criterion ResultCriterion { get; private set; }

        public FrmCriterion()
            : this(null, null, null)
        {
        }

        public FrmCriterion(IMap map, IList<Criterion> existingCriteria, Criterion editingCriterion)
        {
            InitializeComponent();
            _map = map;
            _existingCriteria = existingCriteria ?? new List<Criterion>();
            _editingCriterion = editingCriterion;
            _isEditMode = editingCriterion != null;

            ConfigureControls();
            LoadMapLayers();
            PopulateFormData();
            UpdateModeState();
        }

        private void ConfigureControls()
        {
            // Bổ sung phương pháp chuẩn hóa thứ 3: bảng giá trị rời rạc (Mã → Điểm)
            if (this.cboStandardization.Items.Count < 3)
            {
                this.cboStandardization.Items.Add("Phân loại theo bảng giá trị rời rạc (Mã → Điểm)");
            }

            // Chặn tự đóng form khi nhấn Lưu để kiểm tra hợp lệ (luồng thay thế 2a, 2b)
            this.btnOk.DialogResult = DialogResult.None;
            this.btnOk.Click += BtnOk_Click;

            this.btnAddRow.Click += BtnAddRow_Click;
            this.btnRemoveRow.Click += BtnRemoveRow_Click;

            this.rdoFactor.CheckedChanged += (s, e) => UpdateModeState();
            this.rdoConstraint.CheckedChanged += (s, e) => UpdateModeState();
            this.cboStandardization.SelectedIndexChanged += (s, e) =>
            {
                UpdateModeState();
                if (!_isLoading && IsDiscreteMode())
                {
                    PopulateValueFields(null);
                }
            };
            this.cboLayer.SelectedIndexChanged += (s, e) =>
            {
                if (!_isLoading && IsDiscreteMode())
                {
                    PopulateValueFields(null);
                }
            };

            this.dgvThreshold.MultiSelect = false;
            this.dgvThreshold.EditMode = DataGridViewEditMode.EditOnEnter;
            ReplaceUpperBoundColumnWithComboBox();
            CreateDiscreteControls();
        }

        private void ReplaceUpperBoundColumnWithComboBox()
        {
            _toComboColumn = new DataGridViewComboBoxColumn
            {
                Name = "dgvThreshold_To",
                HeaderText = this.dgvThreshold_To.HeaderText,
                FillWeight = this.dgvThreshold_To.FillWeight,
                DisplayStyle = DataGridViewComboBoxDisplayStyle.DropDownButton,
                FlatStyle = FlatStyle.Flat
            };
            _toComboColumn.Items.AddRange(DefaultUpperBoundPresets);

            this.dgvThreshold.Columns.RemoveAt(1);
            this.dgvThreshold.Columns.Insert(1, _toComboColumn);

            this.dgvThreshold.EditingControlShowing += DgvThreshold_EditingControlShowing;
            this.dgvThreshold.CellValidating += DgvThreshold_CellValidating;
            this.dgvThreshold.DataError += (s, e) => { e.ThrowException = false; };
        }

        private void CreateDiscreteControls()
        {
            _pnlDiscreteBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 36,
                Padding = new Padding(6, 5, 6, 4),
                Visible = false
            };

            var lblField = new Label
            {
                AutoSize = true,
                Text = "Trường mã:",
                Location = new Point(6, 9)
            };

            _cboValueField = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                FormattingEnabled = true,
                Location = new Point(78, 6),
                Size = new Size(190, 23)
            };

            _btnLoadValues = new Button
            {
                Text = "Tải giá trị từ lớp",
                Location = new Point(276, 4),
                Size = new Size(130, 27),
                UseVisualStyleBackColor = true
            };
            _btnLoadValues.Click += BtnLoadValues_Click;

            _pnlDiscreteBar.Controls.Add(lblField);
            _pnlDiscreteBar.Controls.Add(_cboValueField);
            _pnlDiscreteBar.Controls.Add(_btnLoadValues);

            _dgvDiscrete = new DataGridView
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = SystemColors.Window,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                EditMode = DataGridViewEditMode.EditOnEnter,
                Visible = false
            };
            _dgvDiscrete.RowTemplate.Height = 23;
            _dgvDiscrete.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "dgvDiscrete_Value",
                HeaderText = "Mã giá trị",
                FillWeight = 60F
            });
            _dgvDiscrete.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "dgvDiscrete_Label",
                HeaderText = "Tên / Nhãn mô tả",
                FillWeight = 160F
            });
            _dgvDiscrete.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "dgvDiscrete_Score",
                HeaderText = "Điểm (1–5)",
                FillWeight = 60F
            });

            // Thứ tự Dock trong grpThreshold:Fill ở đầu (Z-order trong cùng), Top & Bottom ở ngoài
            this.grpThreshold.Controls.Add(_dgvDiscrete);
            this.grpThreshold.Controls.Add(_pnlDiscreteBar);
            _dgvDiscrete.BringToFront();
            this.dgvThreshold.BringToFront();
        }

        private bool IsDiscreteMode()
        {
            return !this.rdoConstraint.Checked && this.cboStandardization.SelectedIndex == 2;
        }

        private void EnsureUpperBoundOption(string value)
        {
            if (_toComboColumn == null || string.IsNullOrEmpty(value)) return;
            if (!_toComboColumn.Items.Contains(value))
            {
                _toComboColumn.Items.Add(value);
            }
        }

        private void DgvThreshold_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (this.dgvThreshold.CurrentCell == null || this.dgvThreshold.CurrentCell.ColumnIndex != 1)
            {
                return;
            }

            var combo = e.Control as ComboBox;
            if (combo != null)
            {
                combo.DropDownStyle = ComboBoxStyle.DropDown;
                combo.AutoCompleteMode = AutoCompleteMode.None;
            }
        }

        private void DgvThreshold_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            if (e.ColumnIndex != 1 || _toComboColumn == null) return;

            string entered = Convert.ToString(e.FormattedValue ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(entered))
            {
                this.dgvThreshold.Rows[e.RowIndex].Cells[1].Value = null;
                return;
            }

            EnsureUpperBoundOption(entered);
            this.dgvThreshold.Rows[e.RowIndex].Cells[1].Value = entered;
        }

        private void LoadMapLayers()
        {
            this.cboLayer.Items.Clear();

            List<MapLayerOption> layers = AnalysisSession.GetMapLayers(_map);
            foreach (MapLayerOption option in layers)
            {
                this.cboLayer.Items.Add(option);
            }

            if (_isEditMode && !string.IsNullOrWhiteSpace(_editingCriterion.SourceLayer))
            {
                int foundIndex = FindLayerOptionIndex(_editingCriterion.SourceLayer);
                if (foundIndex >= 0)
                {
                    this.cboLayer.SelectedIndex = foundIndex;
                }
                else
                {
                    var missing = new MapLayerOption
                    {
                        Name = _editingCriterion.SourceLayer,
                        IsMissingFromMap = true
                    };
                    this.cboLayer.Items.Add(missing);
                    this.cboLayer.SelectedItem = missing;
                }
            }
            else if (this.cboLayer.Items.Count > 0)
            {
                this.cboLayer.SelectedIndex = 0;
            }
        }

        private int FindLayerOptionIndex(string layerName)
        {
            for (int i = 0; i < this.cboLayer.Items.Count; i++)
            {
                var option = this.cboLayer.Items[i] as MapLayerOption;
                if (option != null &&
                    string.Equals(option.Name, layerName, StringComparison.OrdinalIgnoreCase))
                {
                    return i;
                }
            }
            return -1;
        }

        private void PopulateFormData()
        {
            _isLoading = true;
            try
            {
                if (_isEditMode)
                {
                    this.Text = "Sửa tiêu chí – " + _editingCriterion.Code;
                    this.txtCode.Text = _editingCriterion.Code;
                    this.txtName.Text = _editingCriterion.Name;
                    this.txtFilter.Text = _editingCriterion.FilterClause ?? string.Empty;

                    if (_editingCriterion.Type == CriterionType.RangBuoc)
                    {
                        this.rdoConstraint.Checked = true;
                    }
                    else
                    {
                        this.rdoFactor.Checked = true;
                    }

                    // Lưu ý tên biến từ Designer: rdoError = "Lợi (Benefit)", rdoBoth = "Hại (Cost)"
                    if (_editingCriterion.Direction == ImpactDirection.Loi)
                    {
                        this.rdoError.Checked = true;
                    }
                    else
                    {
                        this.rdoBoth.Checked = true;
                    }

                    switch (_editingCriterion.Standardization)
                    {
                        case StandardizationMethod.MinMax:
                            this.cboStandardization.SelectedIndex = 1;
                            break;
                        case StandardizationMethod.BangGiaTriRoiRac:
                            this.cboStandardization.SelectedIndex = 2;
                            break;
                        default:
                            this.cboStandardization.SelectedIndex = 0;
                            break;
                    }

                    this.dgvThreshold.Rows.Clear();
                    if (_editingCriterion.Thresholds != null)
                    {
                        foreach (ThresholdRange range in _editingCriterion.Thresholds)
                        {
                            string toText = range.FormatTo();
                            EnsureUpperBoundOption(toText);
                            this.dgvThreshold.Rows.Add(
                                range.FormatFrom(),
                                toText,
                                range.Score.ToString());
                        }
                    }

                    _dgvDiscrete.Rows.Clear();
                    if (_editingCriterion.DiscreteMappings != null)
                    {
                        foreach (DiscreteValueMapping mapping in _editingCriterion.DiscreteMappings)
                        {
                            _dgvDiscrete.Rows.Add(
                                mapping.FormatValue(),
                                mapping.Label ?? string.Empty,
                                mapping.Score.ToString());
                        }
                    }

                    PopulateValueFields(_editingCriterion.ValueField);
                }
                else
                {
                    this.Text = "Thêm tiêu chí";
                    this.txtCode.Text = string.Empty;
                    this.txtName.Text = string.Empty;
                    this.txtFilter.Text = string.Empty;
                    this.rdoFactor.Checked = true;
                    this.rdoBoth.Checked = true;
                    this.cboStandardization.SelectedIndex = 0;
                    this.dgvThreshold.Rows.Clear();
                    _dgvDiscrete.Rows.Clear();
                    PopulateValueFields(null);
                }
            }
            finally
            {
                _isLoading = false;
            }
        }

        private void PopulateValueFields(string preferredField)
        {
            _cboValueField.Items.Clear();

            var selectedLayer = this.cboLayer.SelectedItem as MapLayerOption;
            ILayer layer = selectedLayer != null && !selectedLayer.IsMissingFromMap
                ? AnalysisEnvironmentService.FindLayerByName(_map, selectedLayer.Name)
                : null;

            var featureLayer = layer as IFeatureLayer;
            if (featureLayer != null)
            {
                try
                {
                    IFeatureClass fc = featureLayer.FeatureClass;
                    if (fc != null && fc.Fields != null)
                    {
                        for (int i = 0; i < fc.Fields.FieldCount; i++)
                        {
                            IField field = fc.Fields.get_Field(i);
                            if (field == null) continue;

                            if (field.Type == esriFieldType.esriFieldTypeSmallInteger ||
                                field.Type == esriFieldType.esriFieldTypeInteger)
                            {
                                if (string.Equals(field.Name, fc.OIDFieldName, StringComparison.OrdinalIgnoreCase))
                                {
                                    continue;
                                }
                                _cboValueField.Items.Add(field.Name);
                            }
                        }
                    }
                }
                catch
                {
                    // giữ nguyên danh sách trường đã đọc được
                }
            }

            if (!string.IsNullOrWhiteSpace(preferredField))
            {
                int idx = FindComboItemIgnoreCase(_cboValueField, preferredField);
                if (idx >= 0)
                {
                    _cboValueField.SelectedIndex = idx;
                    return;
                }

                _cboValueField.Items.Add(preferredField.Trim());
                _cboValueField.SelectedIndex = _cboValueField.Items.Count - 1;
                return;
            }

            int maLoaiIdx = FindComboItemIgnoreCase(_cboValueField, "MaLoaiDat");
            if (maLoaiIdx >= 0)
            {
                _cboValueField.SelectedIndex = maLoaiIdx;
            }
            else if (_cboValueField.Items.Count > 0)
            {
                _cboValueField.SelectedIndex = 0;
            }
        }

        private void BtnLoadValues_Click(object sender, EventArgs e)
        {
            var selectedLayer = this.cboLayer.SelectedItem as MapLayerOption;
            if (selectedLayer == null || selectedLayer.IsMissingFromMap)
            {
                MessageHelper.Warn(this, "Vui lòng chọn một lớp vector hợp lệ đang có trên bản đồ.", "Thiếu lớp nguồn");
                return;
            }

            string codeFieldName = Convert.ToString(_cboValueField.SelectedItem ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(codeFieldName))
            {
                MessageHelper.Warn(this, "Lớp đang chọn chưa có trường mã số nguyên phù hợp để tải giá trị.", "Thiếu trường mã");
                return;
            }

            ILayer layer = AnalysisEnvironmentService.FindLayerByName(_map, selectedLayer.Name);
            var featureLayer = layer as IFeatureLayer;
            if (featureLayer == null || featureLayer.FeatureClass == null)
            {
                MessageHelper.Warn(
                    this,
                    "Chỉ hỗ trợ tải mã giá trị rời rạc từ lớp vector đang có trên bản đồ.",
                    "Không hỗ trợ");
                return;
            }

            // Bảo toàn điểm đã nhập trước đó nếu người dùng tải lại
            var existingScores = new Dictionary<double, string>();
            for (int i = 0; i < _dgvDiscrete.Rows.Count; i++)
            {
                double existingVal;
                if (CriteriaValidationService.TryParseFiniteDouble(
                        Convert.ToString(_dgvDiscrete.Rows[i].Cells[0].Value ?? string.Empty),
                        out existingVal))
                {
                    existingScores[existingVal] = Convert.ToString(_dgvDiscrete.Rows[i].Cells[2].Value ?? "3");
                }
            }

            IFeatureCursor cursor = null;
            var entries = new SortedDictionary<double, string>();
            try
            {
                IFeatureClass fc = featureLayer.FeatureClass;
                int codeIdx = fc.FindField(codeFieldName);
                if (codeIdx < 0)
                {
                    MessageHelper.Error(this, string.Format("Không tìm thấy trường '{0}' trong lớp '{1}'.", codeFieldName, selectedLayer.Name));
                    return;
                }

                // Tìm trường nhãn đi kèm (ví dụ: MaLoaiDat -> LoaiDat)
                int labelIdx = -1;
                ICodedValueDomain labelDomain = null;
                if (codeFieldName.StartsWith("Ma", StringComparison.OrdinalIgnoreCase) && codeFieldName.Length > 2)
                {
                    string candidateLabelField = codeFieldName.Substring(2);
                    int found = fc.FindField(candidateLabelField);
                    if (found >= 0)
                    {
                        labelIdx = found;
                        labelDomain = fc.Fields.get_Field(found).Domain as ICodedValueDomain;
                    }
                }

                var codeDomain = fc.Fields.get_Field(codeIdx).Domain as ICodedValueDomain;
                var filter = new QueryFilter();
                string whereClause = (this.txtFilter.Text ?? string.Empty).Trim();
                if (!string.IsNullOrEmpty(whereClause))
                {
                    filter.WhereClause = whereClause;
                }

                cursor = fc.Search(filter, true);
                IFeature feature;
                while ((feature = cursor.NextFeature()) != null)
                {
                    object rawCode = feature.get_Value(codeIdx);
                    if (rawCode == null || rawCode == DBNull.Value) continue;

                    double numCode;
                    try
                    {
                        numCode = Convert.ToDouble(rawCode, CultureInfo.InvariantCulture);
                    }
                    catch
                    {
                        continue;
                    }

                    if (entries.ContainsKey(numCode)) continue;

                    string label = string.Empty;
                    if (labelIdx >= 0)
                    {
                        object rawLabel = feature.get_Value(labelIdx);
                        if (rawLabel != null && rawLabel != DBNull.Value)
                        {
                            string text = Convert.ToString(rawLabel).Trim();
                            string domainDesc = LookupCodedDomainName(labelDomain, rawLabel);
                            label = !string.IsNullOrEmpty(domainDesc) && !string.Equals(domainDesc, text, StringComparison.OrdinalIgnoreCase)
                                ? string.Format("{0} ({1})", domainDesc, text)
                                : text;
                        }
                    }

                    if (string.IsNullOrEmpty(label) && codeDomain != null)
                    {
                        label = LookupCodedDomainName(codeDomain, rawCode) ?? string.Empty;
                    }

                    entries[numCode] = label;
                }
            }
            catch (Exception ex)
            {
                MessageHelper.Error(
                    this,
                    "Không thể đọc giá trị từ lớp bản đồ:\n" + ex.Message,
                    "Lỗi tải giá trị");
                return;
            }
            finally
            {
                ArcComHelper.ReleaseComObject(cursor);
            }

            if (entries.Count == 0)
            {
                MessageHelper.Info(this, "Không tìm thấy giá trị nào phù hợp trong lớp đã chọn.", "Tải giá trị từ lớp");
                return;
            }

            _dgvDiscrete.Rows.Clear();
            foreach (KeyValuePair<double, string> kv in entries)
            {
                string score = existingScores.ContainsKey(kv.Key) ? existingScores[kv.Key] : "3";
                _dgvDiscrete.Rows.Add(ThresholdRange.FormatNumber(kv.Key), kv.Value, score);
            }

            MessageHelper.Info(
                this,
                string.Format("Đã tải {0} mã giá trị từ lớp '{1}'.\nHãy điều chỉnh cột Điểm (1–5) cho từng loại rồi nhấn Lưu.", entries.Count, selectedLayer.Name),
                "Tải giá trị thành công");
        }

        private static string LookupCodedDomainName(ICodedValueDomain domain, object value)
        {
            if (domain == null || value == null || value == DBNull.Value) return null;
            string target = Convert.ToString(value, CultureInfo.InvariantCulture);
            for (int i = 0; i < domain.CodeCount; i++)
            {
                object codeVal = domain.get_Value(i);
                if (codeVal != null &&
                    string.Equals(Convert.ToString(codeVal, CultureInfo.InvariantCulture), target, StringComparison.OrdinalIgnoreCase))
                {
                    return domain.get_Name(i);
                }
            }
            return null;
        }

        private void UpdateModeState()
        {
            bool isConstraint = this.rdoConstraint.Checked;
            bool isMinMax = !isConstraint && this.cboStandardization.SelectedIndex == 1;
            bool isDiscrete = !isConstraint && this.cboStandardization.SelectedIndex == 2;

            this.lbl_rdoErrorFlow.Enabled = !isConstraint;
            this.rdoErrorFlow.Enabled = !isConstraint;
            this.lbl_cboStandardization.Enabled = !isConstraint;
            this.cboStandardization.Enabled = !isConstraint;

            bool needsContinuous = isConstraint || (!isMinMax && !isDiscrete);

            this.dgvThreshold.Visible = !isDiscrete;
            this.dgvThreshold.Enabled = needsContinuous;

            _pnlDiscreteBar.Visible = isDiscrete;
            _dgvDiscrete.Visible = isDiscrete;
            _dgvDiscrete.Enabled = isDiscrete;

            this.btnAddRow.Enabled = needsContinuous || isDiscrete;
            this.btnRemoveRow.Enabled = needsContinuous || isDiscrete;

            if (isConstraint)
            {
                this.dgvThreshold_Score.HeaderText = "Điểm (0/1)";
                this.grpThreshold.Text =
                    "Bảng ngưỡng (Ràng buộc nhị phân) – khoảng liên tục, không chồng lấn, điểm 0 hoặc 1";
            }
            else if (isMinMax)
            {
                this.dgvThreshold_Score.HeaderText = "Điểm (1–5)";
                this.grpThreshold.Text =
                    "Bảng ngưỡng (không áp dụng cho chuẩn hóa tuyến tính Min–Max)";
            }
            else if (isDiscrete)
            {
                _dgvDiscrete.Columns[2].HeaderText = "Điểm (1–5)";
                this.grpThreshold.Text =
                    "Bảng giá trị rời rạc (Mã → Điểm) – không trùng mã, điểm 1–5";
            }
            else
            {
                this.dgvThreshold_Score.HeaderText = "Điểm (1–5)";
                this.grpThreshold.Text =
                    "Bảng ngưỡng (Reclassify) – khoảng liên tục, không chồng lấn, điểm 1–5";
            }
        }

        private void BtnAddRow_Click(object sender, EventArgs e)
        {
            if (IsDiscreteMode())
            {
                int rowIdx = _dgvDiscrete.Rows.Add(string.Empty, string.Empty, "3");
                _dgvDiscrete.ClearSelection();
                _dgvDiscrete.Rows[rowIdx].Selected = true;
                _dgvDiscrete.CurrentCell = _dgvDiscrete.Rows[rowIdx].Cells[0];
                _dgvDiscrete.BeginEdit(true);
                return;
            }

            string suggestedFrom = "0";
            if (this.dgvThreshold.Rows.Count > 0)
            {
                object lastTo = this.dgvThreshold.Rows[this.dgvThreshold.Rows.Count - 1].Cells[1].Value;
                string lastToText = Convert.ToString(lastTo ?? string.Empty).Trim();
                suggestedFrom = (!string.IsNullOrEmpty(lastToText) && lastToText != "∞")
                    ? lastToText
                    : string.Empty;
            }

            string defaultScore = this.rdoConstraint.Checked ? "1" : "3";
            int newIndex = this.dgvThreshold.Rows.Add(suggestedFrom, null, defaultScore);
            this.dgvThreshold.ClearSelection();
            this.dgvThreshold.Rows[newIndex].Selected = true;
            this.dgvThreshold.CurrentCell = this.dgvThreshold.Rows[newIndex].Cells[1];
            this.dgvThreshold.BeginEdit(true);
        }

        private void BtnRemoveRow_Click(object sender, EventArgs e)
        {
            DataGridView activeGrid = IsDiscreteMode() ? _dgvDiscrete : this.dgvThreshold;
            if (activeGrid.Rows.Count == 0) return;

            int rowIndex = activeGrid.SelectedRows.Count > 0
                ? activeGrid.SelectedRows[0].Index
                : activeGrid.Rows.Count - 1;

            if (rowIndex >= 0 && rowIndex < activeGrid.Rows.Count)
            {
                activeGrid.Rows.RemoveAt(rowIndex);
            }
        }

        private void BtnOk_Click(object sender, EventArgs e)
        {
            if (this.dgvThreshold.IsCurrentCellInEditMode) this.dgvThreshold.EndEdit();
            if (_dgvDiscrete.IsCurrentCellInEditMode) _dgvDiscrete.EndEdit();

            var selectedLayerOption = this.cboLayer.SelectedItem as MapLayerOption;
            string sourceLayerName = selectedLayerOption != null
                ? selectedLayerOption.Name
                : string.Empty;

            bool isConstraint = this.rdoConstraint.Checked;
            StandardizationMethod method = StandardizationMethod.PhanLoaiLai;
            if (!isConstraint)
            {
                if (this.cboStandardization.SelectedIndex == 1) method = StandardizationMethod.MinMax;
                else if (this.cboStandardization.SelectedIndex == 2) method = StandardizationMethod.BangGiaTriRoiRac;
            }

            var candidate = new Criterion
            {
                Code = (this.txtCode.Text ?? string.Empty).Trim(),
                Name = (this.txtName.Text ?? string.Empty).Trim(),
                SourceLayer = sourceLayerName,
                FilterClause = (this.txtFilter.Text ?? string.Empty).Trim(),
                ValueField = method == StandardizationMethod.BangGiaTriRoiRac
                    ? Convert.ToString(_cboValueField.SelectedItem ?? string.Empty).Trim()
                    : string.Empty,
                Type = isConstraint ? CriterionType.RangBuoc : CriterionType.NhanTo,
                Direction = this.rdoError.Checked ? ImpactDirection.Loi : ImpactDirection.Hai,
                Standardization = method
            };

            List<ThresholdRowInput> thresholdRows = ReadThresholdRows();
            List<DiscreteRowInput> discreteRows = ReadDiscreteRows();

            CriteriaValidationResult validation = CriteriaValidationService.ValidateCriterion(
                candidate,
                thresholdRows,
                discreteRows,
                _existingCriteria,
                _isEditMode ? _editingCriterion.Code : null);

            if (!validation.IsValid)
            {
                HighlightValidationError(validation);
                MessageHelper.Warn(this, validation.ErrorMessage, "Dữ liệu không hợp lệ");
                return;
            }

            if (_map != null && selectedLayerOption != null && selectedLayerOption.IsMissingFromMap)
            {
                DialogResult keep = MessageHelper.Ask(
                    this,
                    string.Format(
                        "Lớp nguồn '{0}' hiện không có trên bản đồ.\nBạn vẫn muốn giữ tên lớp nguồn này?",
                        sourceLayerName),
                    "Thiếu lớp nguồn",
                    MessageBoxButtons.YesNo);
                if (keep != DialogResult.Yes)
                {
                    this.cboLayer.Focus();
                    return;
                }
            }

            candidate.Thresholds = validation.ParsedThresholds;
            candidate.DiscreteMappings = validation.ParsedDiscreteMappings;
            this.ResultCriterion = candidate;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private List<ThresholdRowInput> ReadThresholdRows()
        {
            var rows = new List<ThresholdRowInput>();
            for (int i = 0; i < this.dgvThreshold.Rows.Count; i++)
            {
                DataGridViewRow row = this.dgvThreshold.Rows[i];
                if (row.IsNewRow) continue;

                rows.Add(new ThresholdRowInput
                {
                    RowIndex = i,
                    FromText = Convert.ToString(row.Cells[0].Value ?? string.Empty),
                    ToText = Convert.ToString(row.Cells[1].Value ?? string.Empty),
                    ScoreText = Convert.ToString(row.Cells[2].Value ?? string.Empty)
                });
            }
            return rows;
        }

        private List<DiscreteRowInput> ReadDiscreteRows()
        {
            var rows = new List<DiscreteRowInput>();
            for (int i = 0; i < _dgvDiscrete.Rows.Count; i++)
            {
                DataGridViewRow row = _dgvDiscrete.Rows[i];
                if (row.IsNewRow) continue;

                rows.Add(new DiscreteRowInput
                {
                    RowIndex = i,
                    ValueText = Convert.ToString(row.Cells[0].Value ?? string.Empty),
                    LabelText = Convert.ToString(row.Cells[1].Value ?? string.Empty),
                    ScoreText = Convert.ToString(row.Cells[2].Value ?? string.Empty)
                });
            }
            return rows;
        }

        private void HighlightValidationError(CriteriaValidationResult validation)
        {
            switch (validation.ErrorField)
            {
                case "Code":
                    this.txtCode.Focus();
                    this.txtCode.SelectAll();
                    break;
                case "Name":
                    this.txtName.Focus();
                    this.txtName.SelectAll();
                    break;
                case "SourceLayer":
                    this.cboLayer.Focus();
                    break;
                case "ValueField":
                    _cboValueField.Focus();
                    break;
                case "Threshold":
                    if (validation.ErrorRowIndex.HasValue &&
                        validation.ErrorRowIndex.Value >= 0 &&
                        validation.ErrorRowIndex.Value < this.dgvThreshold.Rows.Count)
                    {
                        int idx = validation.ErrorRowIndex.Value;
                        int focusCol = 0;
                        if (validation.ErrorMessage != null && validation.ErrorMessage.Contains("'Đến'"))
                        {
                            focusCol = 1;
                        }
                        else if (validation.ErrorMessage != null && validation.ErrorMessage.Contains("điểm"))
                        {
                            focusCol = 2;
                        }
                        this.dgvThreshold.ClearSelection();
                        this.dgvThreshold.Rows[idx].Selected = true;
                        this.dgvThreshold.CurrentCell = this.dgvThreshold.Rows[idx].Cells[focusCol];
                        this.dgvThreshold.FirstDisplayedScrollingRowIndex = idx;
                    }
                    break;
                case "Discrete":
                    if (validation.ErrorRowIndex.HasValue &&
                        validation.ErrorRowIndex.Value >= 0 &&
                        validation.ErrorRowIndex.Value < _dgvDiscrete.Rows.Count)
                    {
                        int idx = validation.ErrorRowIndex.Value;
                        int focusCol = (validation.ErrorMessage != null && validation.ErrorMessage.Contains("điểm")) ? 2 : 0;
                        _dgvDiscrete.ClearSelection();
                        _dgvDiscrete.Rows[idx].Selected = true;
                        _dgvDiscrete.CurrentCell = _dgvDiscrete.Rows[idx].Cells[focusCol];
                        _dgvDiscrete.FirstDisplayedScrollingRowIndex = idx;
                    }
                    break;
            }
        }

        private static int FindComboItemIgnoreCase(ComboBox combo, string target)
        {
            for (int i = 0; i < combo.Items.Count; i++)
            {
                if (string.Equals(Convert.ToString(combo.Items[i]), target, StringComparison.OrdinalIgnoreCase))
                {
                    return i;
                }
            }
            return -1;
        }
    }
}
