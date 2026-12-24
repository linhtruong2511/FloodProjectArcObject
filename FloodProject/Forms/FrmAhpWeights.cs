using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using FloodProject.Models;
using FloodProject.Services;
using FloodProject.Utils;

namespace FloodProject.Forms
{
    /// <summary>
    /// Form xác định trọng số tiêu chí nhân tố bằng phương pháp AHP (Saaty) hoặc nhập trực tiếp (UC12 / RQ-07).
    /// </summary>
    public partial class FrmAhpWeights : Form
    {
        private static readonly CultureInfo ViCulture = CultureInfo.GetCultureInfo("vi-VN");
        private static readonly Color ReadOnlyBackColor = Color.FromArgb(235, 235, 235);
        private static readonly Color InvalidBackColor = Color.MistyRose;
        private static readonly Color ConsistentBackColor = Color.FromArgb(232, 245, 233);
        private static readonly Color ConsistentForeColor = Color.FromArgb(46, 125, 50);
        private static readonly Color ErrorForeColor = Color.FromArgb(198, 40, 40);
        private static readonly Color NeutralForeColor = Color.FromArgb(102, 102, 102);

        private readonly AnalysisSession _session;
        private readonly Scenario _scenario;
        private readonly List<Criterion> _factors;

        private AhpCalculationResult _lastCalculation;
        private bool _ahpDirty = true;
        private bool _suppressMatrixEvents;
        private bool _suppressDirectEvents;

        public FrmAhpWeights()
            : this(AnalysisSession.Instance)
        {
        }

        public FrmAhpWeights(AnalysisSession session)
        {
            InitializeComponent();

            _session = session ?? AnalysisSession.Instance;
            _scenario = _session.CurrentScenario ?? new Scenario();
            _factors = (_scenario.Criteria ?? new List<Criterion>())
                .Where(c => c.Type == CriterionType.NhanTo)
                .ToList();

            WireEvents();
            InitializeFormState();
        }

        private void WireEvents()
        {
            this.btnReset.Click += (s, e) => ResetCurrentTab();
            this.btnCalculate.Click += (s, e) => CalculateAhp();
            this.btnApply.Click += (s, e) => ApplyWeights();
            this.tabAHP.SelectedIndexChanged += (s, e) => UpdateUiForActiveTab();

            this.dgvMatrix.CurrentCellDirtyStateChanged += DgvMatrix_CurrentCellDirtyStateChanged;
            this.dgvMatrix.CellValueChanged += DgvMatrix_CellValueChanged;
            this.dgvMatrix.DataError += DgvMatrix_DataError;

            this.dgvDirect.CellEndEdit += DgvDirect_CellEndEdit;
            this.dgvDirect.CellValueChanged += DgvDirect_CellValueChanged;
            this.dgvDirect.KeyDown += DgvDirect_KeyDown;
        }

        private void InitializeFormState()
        {
            int n = _factors.Count;
            this.Text = "Xác định trọng số (AHP) – " + _scenario.DisplayTitle;
            this.lbl_txtRI.Text = string.Format("RI (n = {0})", n);
            this.txtRI.Text = AhpService.GetRandomIndex(n).ToString("0.00", ViCulture);

            ClearAhpResultDisplay("Nhấn [Tính] để tính vector trọng số và kiểm tra tỷ số nhất quán CR.");
            this.lblConflict.Visible = false;

            if (n < 2)
            {
                this.grpMatrix.Text = "Ma trận so sánh cặp aij – Cần ít nhất 2 tiêu chí nhân tố";
                ClearAhpResultDisplay("Kịch bản cần có ít nhất 2 tiêu chí nhân tố (UC11) để xác định trọng số.");
                this.lblConclusion.ForeColor = ErrorForeColor;
                this.lblTotal.Text = "Cần ít nhất 2 tiêu chí nhân tố để nhập trọng số.";
                this.lblTotal.ForeColor = ErrorForeColor;

                this.dgvMatrix.Enabled = false;
                this.dgvDirect.Enabled = false;
                this.btnReset.Enabled = false;
                this.btnCalculate.Enabled = false;
                this.btnApply.Enabled = false;
                return;
            }

            BuildMatrixGrid();
            BuildDirectGrid();
            AdjustSplitterForCriteriaCount(n);

            // Phục hồi dữ liệu trọng số đã lưu trong kịch bản nếu bộ mã tiêu chí nhân tố còn khớp.
            bool matchedSavedAhp = AhpService.FactorCodesMatch(_scenario.Ahp, _factors);
            if (matchedSavedAhp &&
                string.Equals(_scenario.Ahp.InputMethod, "TrucTiep", StringComparison.OrdinalIgnoreCase))
            {
                LoadSavedDirectWeights(_scenario.Ahp.Weights);
                this.tabAHP.SelectedTab = this.tpDirect;
            }
            else if (matchedSavedAhp && _scenario.Ahp.PairwiseMatrix != null)
            {
                LoadSavedMatrix(_scenario.Ahp.PairwiseMatrix);
                CalculateAhp(showErrorDialog: false);
            }
            else
            {
                // Mặc định toàn bộ cặp so sánh là 1 (Như nhau).
                ResetMatrixToOnes();
            }

            UpdateDirectValidationLive();
            UpdateUiForActiveTab();
        }

        private void AdjustSplitterForCriteriaCount(int n)
        {
            if (n <= 6) return;
            // Tăng nhẹ chiều cao vùng ma trận khi có >= 7 tiêu chí để hiển thị đủ các dòng mà không bị che.
            int desiredHeight = Math.Min(310, 56 + n * 24);
            this.Load += (s, e) =>
            {
                try
                {
                    if (desiredHeight > this.splitAHP.Panel1MinSize &&
                        this.splitAHP.Height - desiredHeight > this.splitAHP.Panel2MinSize)
                    {
                        this.splitAHP.SplitterDistance = desiredHeight;
                    }
                }
                catch
                {
                    // giữ khoảng chia mặc định của Designer nếu kích thước cửa sổ quá nhỏ
                }
            };
        }

        private void BuildMatrixGrid()
        {
            int n = _factors.Count;
            this.grpMatrix.Text = string.Format("Ma trận so sánh cặp aij – {0} tiêu chí nhân tố", n);

            _suppressMatrixEvents = true;
            try
            {
                this.dgvMatrix.Columns.Clear();
                this.dgvMatrix.Rows.Clear();

                this.dgvMatrix.AutoSizeColumnsMode = n <= 9
                    ? DataGridViewAutoSizeColumnsMode.Fill
                    : DataGridViewAutoSizeColumnsMode.None;

                var labelCol = new DataGridViewTextBoxColumn
                {
                    Name = "dgvMatrix_Criterion",
                    HeaderText = "Tiêu chí",
                    ReadOnly = true,
                    SortMode = DataGridViewColumnSortMode.NotSortable,
                    FillWeight = 210F,
                    Width = 220
                };
                this.dgvMatrix.Columns.Add(labelCol);

                for (int j = 0; j < n; j++)
                {
                    Criterion c = _factors[j];
                    string shortHeader = string.IsNullOrWhiteSpace(c.Code) ? ("TC" + (j + 1)) : c.Code;
                    var col = new DataGridViewTextBoxColumn
                    {
                        Name = "dgvMatrix_C" + j,
                        HeaderText = shortHeader,
                        ToolTipText = FormatCriterionDisplay(c),
                        SortMode = DataGridViewColumnSortMode.NotSortable,
                        FillWeight = 75F,
                        Width = 86
                    };
                    this.dgvMatrix.Columns.Add(col);
                }

                for (int i = 0; i < n; i++)
                {
                    Criterion rowCriterion = _factors[i];
                    int rowIndex = this.dgvMatrix.Rows.Add();
                    DataGridViewRow row = this.dgvMatrix.Rows[rowIndex];
                    row.Height = 24;

                    DataGridViewCell headerCell = row.Cells[0];
                    headerCell.Value = FormatCriterionDisplay(rowCriterion);
                    headerCell.ToolTipText = FormatCriterionDisplay(rowCriterion);
                    headerCell.ReadOnly = true;
                    headerCell.Style.BackColor = ReadOnlyBackColor;
                    headerCell.Style.Font = new Font(this.dgvMatrix.Font, FontStyle.Bold);

                    for (int j = 0; j < n; j++)
                    {
                        if (j > i)
                        {
                            var combo = new DataGridViewComboBoxCell
                            {
                                DisplayStyle = DataGridViewComboBoxDisplayStyle.DropDownButton,
                                ValueType = typeof(string)
                            };
                            combo.Items.AddRange(AhpService.SaatyScaleItems);
                            combo.Value = "1";
                            combo.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                            row.Cells[j + 1] = combo;
                        }
                        else
                        {
                            DataGridViewCell cell = row.Cells[j + 1];
                            cell.Value = "1";
                            cell.ReadOnly = true;
                            cell.Style.BackColor = ReadOnlyBackColor;
                            cell.Style.ForeColor = Color.Gray;
                            cell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                        }
                    }
                }
            }
            finally
            {
                _suppressMatrixEvents = false;
            }
        }

        private void BuildDirectGrid()
        {
            _suppressDirectEvents = true;
            try
            {
                this.dgvDirect.Rows.Clear();
                for (int i = 0; i < _factors.Count; i++)
                {
                    Criterion c = _factors[i];
                    int rowIndex = this.dgvDirect.Rows.Add(FormatCriterionDisplay(c), string.Empty);
                    this.dgvDirect.Rows[rowIndex].Cells[1].Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
            }
            finally
            {
                _suppressDirectEvents = false;
            }
        }

        private void LoadSavedMatrix(double[][] matrix)
        {
            int n = _factors.Count;
            if (matrix == null || matrix.Length != n) return;

            _suppressMatrixEvents = true;
            try
            {
                for (int i = 0; i < n; i++)
                {
                    if (matrix[i] == null || matrix[i].Length != n) continue;
                    for (int j = i + 1; j < n; j++)
                    {
                        string label;
                        if (AhpService.TryFormatSaatyLabel(matrix[i][j], out label))
                        {
                            this.dgvMatrix.Rows[i].Cells[j + 1].Value = label;
                            this.dgvMatrix.Rows[j].Cells[i + 1].Value = AhpService.InverseLabel(label);
                        }
                        else
                        {
                            this.dgvMatrix.Rows[i].Cells[j + 1].Value = null;
                            this.dgvMatrix.Rows[j].Cells[i + 1].Value = string.Empty;
                        }
                    }
                }
            }
            finally
            {
                _suppressMatrixEvents = false;
            }
        }

        private void LoadSavedDirectWeights(IList<double> weights)
        {
            if (weights == null) return;
            _suppressDirectEvents = true;
            try
            {
                int count = Math.Min(_factors.Count, weights.Count);
                for (int i = 0; i < count; i++)
                {
                    this.dgvDirect.Rows[i].Cells[1].Value = weights[i].ToString("0.####", ViCulture);
                }
            }
            finally
            {
                _suppressDirectEvents = false;
            }
        }

        private void DgvMatrix_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (this.dgvMatrix.IsCurrentCellDirty &&
                this.dgvMatrix.CurrentCell is DataGridViewComboBoxCell)
            {
                this.dgvMatrix.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void DgvMatrix_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (_suppressMatrixEvents) return;
            if (e.RowIndex < 0 || e.ColumnIndex <= 0) return;

            int i = e.RowIndex;
            int j = e.ColumnIndex - 1;
            if (j <= i) return;

            DataGridViewCell upperCell = this.dgvMatrix.Rows[i].Cells[j + 1];
            DataGridViewCell lowerCell = this.dgvMatrix.Rows[j].Cells[i + 1];
            string raw = Convert.ToString(upperCell.Value);

            _suppressMatrixEvents = true;
            try
            {
                double val;
                string normalized;
                if (string.IsNullOrWhiteSpace(raw))
                {
                    upperCell.Style.BackColor = SystemColors.Window;
                    upperCell.ErrorText = string.Empty;
                    lowerCell.Value = string.Empty;
                }
                else if (AhpService.TryParseSaatyValue(raw, out val, out normalized))
                {
                    upperCell.Style.BackColor = SystemColors.Window;
                    upperCell.ErrorText = string.Empty;
                    upperCell.ToolTipText = string.Format(
                        "{0} so với {1}: {2}",
                        _factors[i].Code,
                        _factors[j].Code,
                        normalized);
                    lowerCell.Value = AhpService.InverseLabel(normalized);
                }
                else
                {
                    upperCell.Style.BackColor = InvalidBackColor;
                    upperCell.ErrorText = "Giá trị phải thuộc thang Saaty (1/9 – 9).";
                    lowerCell.Value = string.Empty;
                }
            }
            finally
            {
                _suppressMatrixEvents = false;
            }

            MarkAhpDirty();
        }

        private void DgvMatrix_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false;
            if (e.RowIndex >= 0 && e.ColumnIndex > 0)
            {
                DataGridViewCell cell = this.dgvMatrix.Rows[e.RowIndex].Cells[e.ColumnIndex];
                cell.Style.BackColor = InvalidBackColor;
                cell.ErrorText = "Giá trị ngoài thang Saaty (1/9 – 9).";
            }
        }

        private void DgvDirect_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (_suppressDirectEvents || e.RowIndex < 0 || e.ColumnIndex != 1) return;
            UpdateDirectValidationLive();
        }

        private void DgvDirect_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (_suppressDirectEvents || e.RowIndex < 0 || e.ColumnIndex != 1) return;
            UpdateDirectValidationLive();
        }

        private void DgvDirect_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete && this.dgvDirect.CurrentCell != null &&
                this.dgvDirect.CurrentCell.ColumnIndex == 1 &&
                !this.dgvDirect.IsCurrentCellInEditMode)
            {
                this.dgvDirect.CurrentCell.Value = string.Empty;
                e.Handled = true;
            }
        }

        private void ResetCurrentTab()
        {
            if (this.tabAHP.SelectedTab == this.tpDirect)
            {
                _suppressDirectEvents = true;
                try
                {
                    foreach (DataGridViewRow row in this.dgvDirect.Rows)
                    {
                        row.Cells[1].Value = string.Empty;
                        row.Cells[1].Style.BackColor = SystemColors.Window;
                        row.Cells[1].ErrorText = string.Empty;
                    }
                }
                finally
                {
                    _suppressDirectEvents = false;
                }
                UpdateDirectValidationLive();
                return;
            }

            ResetMatrixToOnes();
        }

        private void ResetMatrixToOnes()
        {
            int n = _factors.Count;
            _suppressMatrixEvents = true;
            try
            {
                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j < n; j++)
                    {
                        DataGridViewCell cell = this.dgvMatrix.Rows[i].Cells[j + 1];
                        cell.Value = "1";
                        cell.ErrorText = string.Empty;
                        cell.ToolTipText = string.Empty;
                        cell.Style.BackColor = j > i ? SystemColors.Window : ReadOnlyBackColor;
                    }
                }
            }
            finally
            {
                _suppressMatrixEvents = false;
            }

            ClearAhpResultDisplay("Đã đặt lại ma trận về 1 (Như nhau). Nhấn [Tính] để tính trọng số.");
            this.lblConflict.Visible = false;
            _lastCalculation = null;
            _ahpDirty = true;
            UpdateUiForActiveTab();
        }

        private void MarkAhpDirty()
        {
            _ahpDirty = true;
            _lastCalculation = null;
            this.lblConclusion.Text = "Ma trận vừa thay đổi – nhấn [Tính] để cập nhật kết quả và kiểm tra CR.";
            this.lblConclusion.ForeColor = NeutralForeColor;
            this.txtCR.BackColor = SystemColors.Control;
            this.lblConflict.Visible = false;
            UpdateUiForActiveTab();
        }

        private void ClearAhpResultDisplay(string conclusionText)
        {
            this.dgvWeights.Rows.Clear();
            this.grpWeights.Text = "Vector trọng số wi";
            this.txtLamda.Text = string.Empty;
            this.txtCI.Text = string.Empty;
            this.txtCR.Text = string.Empty;
            this.txtCR.BackColor = SystemColors.Control;
            this.lblConclusion.Text = conclusionText;
            this.lblConclusion.ForeColor = NeutralForeColor;
        }

        private void ClearMatrixHighlights()
        {
            int n = _factors.Count;
            for (int i = 0; i < n; i++)
            {
                for (int j = i + 1; j < n; j++)
                {
                    DataGridViewCell cell = this.dgvMatrix.Rows[i].Cells[j + 1];
                    cell.Style.BackColor = SystemColors.Window;
                    cell.ErrorText = string.Empty;
                }
            }
        }

        private void CalculateAhp(bool showErrorDialog = true)
        {
            this.dgvMatrix.EndEdit();
            ClearMatrixHighlights();

            int n = _factors.Count;
            var matrix = new double[n][];
            var missingPairs = new List<string>();
            var invalidPairs = new List<string>();

            for (int i = 0; i < n; i++)
            {
                matrix[i] = new double[n];
                matrix[i][i] = 1.0;
            }

            for (int i = 0; i < n; i++)
            {
                for (int j = i + 1; j < n; j++)
                {
                    DataGridViewCell cell = this.dgvMatrix.Rows[i].Cells[j + 1];
                    string raw = Convert.ToString(cell.Value);
                    string pairLabel = string.Format("({0}, {1})", _factors[i].Code, _factors[j].Code);

                    // Luồng thay thế 3a: ô chưa nhập.
                    if (string.IsNullOrWhiteSpace(raw))
                    {
                        cell.Style.BackColor = InvalidBackColor;
                        cell.ErrorText = "Chưa nhập giá trị so sánh cặp.";
                        missingPairs.Add(pairLabel);
                        continue;
                    }

                    // Luồng thay thế 2a: giá trị ngoài thang Saaty (1/9 – 9).
                    double val;
                    string normalized;
                    if (!AhpService.TryParseSaatyValue(raw, out val, out normalized))
                    {
                        cell.Style.BackColor = InvalidBackColor;
                        cell.ErrorText = "Giá trị ngoài thang Saaty (1/9 – 9).";
                        invalidPairs.Add(string.Format("{0} = '{1}'", pairLabel, raw));
                        continue;
                    }

                    matrix[i][j] = val;
                    matrix[j][i] = 1.0 / val;
                }
            }

            if (missingPairs.Count > 0 || invalidPairs.Count > 0)
            {
                _lastCalculation = null;
                _ahpDirty = true;
                ClearAhpResultDisplay("Chưa thể tính: vui lòng kiểm tra các ô đánh dấu màu hồng.");
                this.lblConclusion.ForeColor = ErrorForeColor;
                this.lblConflict.Visible = false;
                UpdateUiForActiveTab();

                if (showErrorDialog)
                {
                    var lines = new List<string>();
                    if (missingPairs.Count > 0)
                    {
                        lines.Add("Còn ô chưa nhập giá trị so sánh cặp:\n• " + string.Join(", ", missingPairs));
                    }
                    if (invalidPairs.Count > 0)
                    {
                        lines.Add("Giá trị ngoài thang Saaty (1/9 – 9):\n• " + string.Join("\n• ", invalidPairs));
                    }
                    MessageHelper.Error(this, string.Join("\n\n", lines), "Dữ liệu ma trận chưa hợp lệ");
                }
                return;
            }

            AhpCalculationResult result;
            try
            {
                result = AhpService.Calculate(matrix);
            }
            catch (Exception ex)
            {
                _lastCalculation = null;
                _ahpDirty = true;
                ClearAhpResultDisplay("Lỗi tính toán AHP: " + ex.Message);
                this.lblConclusion.ForeColor = ErrorForeColor;
                UpdateUiForActiveTab();
                if (showErrorDialog)
                {
                    MessageHelper.Error(this, ex.Message, "Lỗi tính toán AHP");
                }
                return;
            }

            _lastCalculation = result;
            _ahpDirty = false;
            RenderAhpResult(result);
            UpdateUiForActiveTab();
        }

        private void RenderAhpResult(AhpCalculationResult result)
        {
            int n = _factors.Count;
            this.dgvWeights.Rows.Clear();

            double weightSum = 0.0;
            for (int i = 0; i < n; i++)
            {
                double w = result.Weights[i];
                weightSum += w;
                this.dgvWeights.Rows.Add(
                    FormatCriterionDisplay(_factors[i]),
                    w.ToString("0.000", ViCulture),
                    (w * 100.0).ToString("0.0", ViCulture) + "%");
            }

            this.grpWeights.Text = string.Format(
                ViCulture,
                "Vector trọng số wi (Σwi = {0:0.000})",
                weightSum);

            this.txtLamda.Text = result.LambdaMax.ToString("0.000", ViCulture);
            this.txtCI.Text = result.CI.ToString("0.000", ViCulture);
            this.lbl_txtRI.Text = string.Format("RI (n = {0})", n);
            this.txtRI.Text = result.RI.ToString("0.00", ViCulture);
            this.txtCR.Text = result.CR.ToString("0.000", ViCulture);

            if (result.IsConsistent)
            {
                this.txtCR.BackColor = ConsistentBackColor;
                this.lblConclusion.ForeColor = ConsistentForeColor;
                this.lblConclusion.Text = n <= 2
                    ? string.Format(ViCulture, "n = {0} → CR = 0,000 < 0,10 → Ma trận nhất quán, được phép Áp dụng.", n)
                    : string.Format(ViCulture, "CR = {0:0.000} < 0,10 → Ma trận nhất quán, được phép Áp dụng.", result.CR);
                this.lblConflict.Visible = false;
            }
            else
            {
                // Luồng thay thế 4a: CR ≥ 0,10 → chặn Áp dụng, chỉ ra cặp mâu thuẫn nhất (KK).
                this.txtCR.BackColor = InvalidBackColor;
                this.lblConclusion.ForeColor = ErrorForeColor;
                this.lblConclusion.Text = string.Format(
                    ViCulture,
                    "CR = {0:0.000} ≥ 0,10 → KHÔNG nhất quán: chặn Áp dụng, cần điều chỉnh.",
                    result.CR);

                AhpConflictPair conflict = result.MostInconsistentPair;
                if (conflict != null && conflict.RowIndex >= 0 && conflict.ColIndex > conflict.RowIndex)
                {
                    Criterion ci = _factors[conflict.RowIndex];
                    Criterion cj = _factors[conflict.ColIndex];

                    DataGridViewCell conflictCell = this.dgvMatrix.Rows[conflict.RowIndex].Cells[conflict.ColIndex + 1];
                    conflictCell.Style.BackColor = InvalidBackColor;
                    conflictCell.ErrorText = string.Format(
                        ViCulture,
                        "Cặp mâu thuẫn nhất (a = {0}, lệch ×{1:0.0} so với tỷ số wi/wj = {2:0.00}).",
                        conflict.MatrixLabel,
                        conflict.DeviationFactor,
                        conflict.WeightRatio);

                    this.lblConflict.Text = string.Format(
                        ViCulture,
                        "Cặp mâu thuẫn nhất (KK): {0} so với {1} (a = {2}, lệch ×{3:0.0} so với tỷ số trọng số). Hãy xem lại cặp này.",
                        ci.Code,
                        cj.Code,
                        conflict.MatrixLabel,
                        conflict.DeviationFactor);
                    this.lblConflict.Visible = true;
                }
                else
                {
                    this.lblConflict.Visible = false;
                }
            }
        }

        private List<string> ReadDirectTexts()
        {
            var texts = new List<string>(this.dgvDirect.Rows.Count);
            foreach (DataGridViewRow row in this.dgvDirect.Rows)
            {
                texts.Add(Convert.ToString(row.Cells[1].Value));
            }
            return texts;
        }

        private bool UpdateDirectValidationLive()
        {
            if (_factors.Count < 2) return false;

            double sum = 0.0;
            bool hasEmpty = false;
            bool hasInvalidCell = false;

            for (int i = 0; i < this.dgvDirect.Rows.Count; i++)
            {
                DataGridViewCell cell = this.dgvDirect.Rows[i].Cells[1];
                string raw = (Convert.ToString(cell.Value) ?? string.Empty).Trim();

                if (string.IsNullOrEmpty(raw))
                {
                    cell.Style.BackColor = SystemColors.Window;
                    cell.ErrorText = string.Empty;
                    hasEmpty = true;
                    continue;
                }

                double w;
                if (!AhpService.TryParseFlexibleDouble(raw, out w) || double.IsNaN(w) || double.IsInfinity(w))
                {
                    cell.Style.BackColor = InvalidBackColor;
                    cell.ErrorText = "Phải nhập số thực hợp lệ trong khoảng 0 – 1.";
                    hasInvalidCell = true;
                    continue;
                }

                if (w < 0.0 || w > 1.0)
                {
                    cell.Style.BackColor = InvalidBackColor;
                    cell.ErrorText = "Giá trị phải nằm trong đoạn [0; 1].";
                    hasInvalidCell = true;
                    continue;
                }

                cell.Style.BackColor = SystemColors.Window;
                cell.ErrorText = string.Empty;
                sum += w;
            }

            if (hasInvalidCell)
            {
                this.lblTotal.Text = "Có ô trọng số không hợp lệ (cần nhập số trong đoạn 0 – 1).";
                this.lblTotal.ForeColor = ErrorForeColor;
                UpdateApplyButtonOnly(false);
                return false;
            }

            if (hasEmpty)
            {
                this.lblTotal.Text = string.Format(
                    ViCulture,
                    "Σ wi = {0:0.####}  (chưa nhập đủ tất cả tiêu chí; yêu cầu Σwi = 1)",
                    sum);
                this.lblTotal.ForeColor = NeutralForeColor;
                UpdateApplyButtonOnly(false);
                return false;
            }

            bool sumOk = Math.Abs(sum - 1.0) <= AhpService.DirectSumTolerance;
            if (sumOk)
            {
                this.lblTotal.Text = string.Format(
                    ViCulture,
                    "Σ wi = {0:0.####}  ✓ (hợp lệ: 0 ≤ wi ≤ 1 và Σwi = 1)",
                    sum);
                this.lblTotal.ForeColor = ConsistentForeColor;
            }
            else
            {
                this.lblTotal.Text = string.Format(
                    ViCulture,
                    "Σ wi = {0:0.####}  ✗ (chưa hợp lệ: Σwi phải bằng 1, sai số ±{1:0.###})",
                    sum,
                    AhpService.DirectSumTolerance);
                this.lblTotal.ForeColor = ErrorForeColor;
            }

            UpdateApplyButtonOnly(sumOk);
            return sumOk;
        }

        private void UpdateUiForActiveTab()
        {
            if (_factors.Count < 2)
            {
                this.btnCalculate.Enabled = false;
                this.btnApply.Enabled = false;
                return;
            }

            bool isDirectTab = this.tabAHP.SelectedTab == this.tpDirect;
            this.pnlScaleBar.Visible = !isDirectTab;
            this.btnCalculate.Enabled = !isDirectTab;

            if (isDirectTab)
            {
                this.btnApply.Enabled = UpdateDirectValidationLive();
            }
            else
            {
                this.btnApply.Enabled = _lastCalculation != null && !_ahpDirty && _lastCalculation.IsConsistent;
            }
        }

        private void UpdateApplyButtonOnly(bool canApplyDirect)
        {
            if (this.tabAHP.SelectedTab == this.tpDirect)
            {
                this.btnApply.Enabled = _factors.Count >= 2 && canApplyDirect;
            }
        }

        private void ApplyWeights()
        {
            if (_factors.Count < 2)
            {
                MessageHelper.Warn(
                    this,
                    "Kịch bản cần có ít nhất 2 tiêu chí nhân tố để áp dụng trọng số.",
                    "Không thể áp dụng");
                return;
            }

            bool hadPreviousAnalysis =
                _scenario.Status == ScenarioStatus.DaCoBanDoThichNghi ||
                _scenario.Status == ScenarioStatus.DaXepHang ||
                _scenario.Status == ScenarioStatus.CanChayLai;

            List<string> factorCodes = _factors.Select(c => c.Code).ToList();
            AhpResult ahpResult;

            if (this.tabAHP.SelectedTab == this.tpDirect)
            {
                this.dgvDirect.EndEdit();

                double[] weights;
                double sum;
                int errorRow;
                string errorMsg;
                if (!AhpService.ValidateDirectWeights(ReadDirectTexts(), out weights, out sum, out errorRow, out errorMsg))
                {
                    if (errorRow >= 0 && errorRow < this.dgvDirect.Rows.Count)
                    {
                        DataGridViewCell cell = this.dgvDirect.Rows[errorRow].Cells[1];
                        cell.Style.BackColor = InvalidBackColor;
                        cell.ErrorText = errorMsg;
                        this.dgvDirect.CurrentCell = cell;
                    }
                    MessageHelper.Error(this, errorMsg, "Trọng số trực tiếp chưa hợp lệ");
                    return;
                }

                ahpResult = AhpService.CreateDirectResult(factorCodes, weights);
            }
            else
            {
                if (_ahpDirty || _lastCalculation == null)
                {
                    MessageHelper.Warn(
                        this,
                        "Vui lòng nhấn [Tính] trước khi áp dụng trọng số.",
                        "Chưa tính trọng số");
                    return;
                }

                if (!_lastCalculation.IsConsistent)
                {
                    MessageHelper.Warn(
                        this,
                        string.Format(
                            ViCulture,
                            "Ma trận chưa nhất quán (CR = {0:0.000} ≥ 0,10).\nVui lòng điều chỉnh các cặp so sánh rồi tính lại.",
                            _lastCalculation.CR),
                        "Ma trận không nhất quán");
                    return;
                }

                ahpResult = AhpService.CreateAhpResult(factorCodes, _lastCalculation);
            }

            _scenario.ApplyWeights(ahpResult);
            _session.NotifyScenarioModified();

            string summary = string.Equals(ahpResult.InputMethod, "TrucTiep", StringComparison.OrdinalIgnoreCase)
                ? string.Format(
                    ViCulture,
                    "Đã áp dụng trọng số nhập trực tiếp cho {0} tiêu chí nhân tố (Σwi = {1:0.###}).",
                    factorCodes.Count,
                    ahpResult.Weights.Sum())
                : string.Format(
                    ViCulture,
                    "Đã áp dụng vector trọng số AHP cho {0} tiêu chí nhân tố (CR = {1:0.000} < 0,10).",
                    factorCodes.Count,
                    ahpResult.CR ?? 0.0);

            if (hadPreviousAnalysis)
            {
                summary += "\n\nCác kết quả phân tích cũ của kịch bản đã được đánh dấu cần chạy lại.";
            }

            MessageHelper.Info(this, summary, "Áp dụng trọng số");

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private static string FormatCriterionDisplay(Criterion c)
        {
            if (c == null) return string.Empty;
            if (string.IsNullOrWhiteSpace(c.Code)) return c.Name ?? string.Empty;
            if (string.IsNullOrWhiteSpace(c.Name)) return c.Code;
            return c.Code + " – " + c.Name;
        }
    }
}
