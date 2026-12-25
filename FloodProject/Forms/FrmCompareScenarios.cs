using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using ESRI.ArcGIS.Carto;
using FloodProject.Models;
using FloodProject.Services;
using FloodProject.Utils;

namespace FloodProject.Forms
{
    /// <summary>
    /// So sánh kịch bản (UC15.1) và phân tích độ nhạy (UC15.2).
    /// </summary>
    public partial class FrmCompareScenarios : Form
    {
        private static readonly CultureInfo ViCulture = CultureInfo.GetCultureInfo("vi-VN");
        private static readonly Color[] SeriesPalette =
        {
            Color.FromArgb(68, 114, 196),
            Color.FromArgb(237, 125, 49),
            Color.FromArgb(165, 165, 165),
            Color.FromArgb(255, 192, 0),
            Color.FromArgb(91, 155, 213),
            Color.FromArgb(112, 173, 71),
            Color.FromArgb(158, 72, 14),
            Color.FromArgb(153, 115, 0)
        };

        private readonly AnalysisSession _session;
        private readonly string _baseGdbFallback;
        private readonly Action _onLayersChanged;
        private readonly List<string> _extraScenarioPaths = new List<string>();
        private readonly List<ScenarioComparisonItem> _scenarioItems = new List<ScenarioComparisonItem>();

        private Button _btnAddScenario;
        private Button _btnRefreshScenarios;
        private Label _lblCompareStatus;
        private ContextMenuStrip _exportMenu;
        private ContextMenuStrip _exportSensMenu;
        private ScenarioComparisonResult _lastComparison;
        private SensitivityAnalysisResult _lastSensitivity;
        private bool _isBusy;

        private sealed class CriterionComboItem
        {
            public string Code { get; set; }
            public string Display { get; set; }
            public override string ToString() { return this.Display; }
        }

        public FrmCompareScenarios()
            : this(AnalysisSession.Instance, null, null, 0)
        {
        }

        public FrmCompareScenarios(
            AnalysisSession session,
            string baseGdbFallback,
            Action onLayersChanged,
            int initialTab = 0)
        {
            _session = session ?? AnalysisSession.Instance;
            _baseGdbFallback = baseGdbFallback;
            _onLayersChanged = onLayersChanged;

            InitializeComponent();
            EnhanceToolbarControls();
            ClearInitialSampleData();
            WireEvents();

            if (initialTab >= 0 && initialTab < this.tabCompare.TabCount)
            {
                this.tabCompare.SelectedIndex = initialTab;
            }

            LoadScenarioList();
            LoadSensitivityCriteria();
        }

        private void EnhanceToolbarControls()
        {
            this.flwRun.Padding = new Padding(4, 4, 4, 0);
            this.btnCompare.Margin = new Padding(0, 0, 6, 0);

            _btnAddScenario = new Button
            {
                Text = "Thêm tệp…",
                Size = new Size(92, 28),
                Margin = new Padding(0, 0, 6, 0),
                UseVisualStyleBackColor = true
            };
            _btnRefreshScenarios = new Button
            {
                Text = "Làm mới",
                Size = new Size(80, 28),
                Margin = new Padding(0, 0, 10, 0),
                UseVisualStyleBackColor = true
            };
            _lblCompareStatus = new Label
            {
                AutoSize = true,
                ForeColor = Color.FromArgb(64, 64, 64),
                Margin = new Padding(4, 7, 0, 0),
                Text = string.Empty
            };

            this.flwRun.Controls.Add(_btnAddScenario);
            this.flwRun.Controls.Add(_btnRefreshScenarios);
            this.flwRun.Controls.Add(_lblCompareStatus);

            _exportMenu = new ContextMenuStrip();
            _exportMenu.Items.Add("Xuất bảng diện tích từng mức thích nghi…", null, (s, e) => ExportCompareAreaTable());
            _exportMenu.Items.Add("Xuất bảng thứ hạng phương án…", null, (s, e) => ExportCompareRankTable());

            _exportSensMenu = new ContextMenuStrip();
            _exportSensMenu.Items.Add("Xuất bảng trọng số sau biến thiên…", null, (s, e) => ExportSensitivityWeightsTable());
            _exportSensMenu.Items.Add("Xuất bảng thay đổi thứ hạng…", null, (s, e) => ExportSensitivityRanksTable());
        }

        private void ClearInitialSampleData()
        {
            this.lvScenarios.Items.Clear();
            this.dgvArea.Rows.Clear();
            this.dgvArea.Columns.Clear();
            this.chtCompare.Series.Clear();
            this.dgvRank.Rows.Clear();
            this.dgvRank.Columns.Clear();

            this.dgvWeights.Rows.Clear();
            this.dgvRankSens.Rows.Clear();
            this.cboCriterion.Items.Clear();
            this.lblConclusion.Text = "Chưa chạy phân tích độ nhạy.";
            this.lblNote.Text = "Chọn tiêu chí chính và các mức biến thiên rồi nhấn [Chạy]. Kịch bản gốc sẽ không thay đổi.";
        }

        private void WireEvents()
        {
            this.btnCompare.Click += BtnCompare_Click;
            _btnAddScenario.Click += BtnAddScenario_Click;
            _btnRefreshScenarios.Click += (s, e) => LoadScenarioList();
            this.btnRunSensitivity.Click += BtnRunSensitivity_Click;
            this.tabCompare.SelectedIndexChanged += (s, e) =>
            {
                if (this.tabCompare.SelectedTab == this.tpSensitivity)
                {
                    LoadSensitivityCriteria();
                }
            };
            this.btnExport.Click += BtnExport_Click;
            this.btnClose.Click += (s, e) => this.Close();
        }

        private void LoadSensitivityCriteria()
        {
            string prevCode = (this.cboCriterion.SelectedItem as CriterionComboItem)?.Code;
            Scenario current = _session != null ? _session.CurrentScenario : null;
            List<Criterion> factors = (current != null && current.Criteria != null)
                ? current.Criteria.Where(c => c.Type == CriterionType.NhanTo).ToList()
                : new List<Criterion>();

            this.cboCriterion.Items.Clear();
            int selectIdx = -1;
            for (int i = 0; i < factors.Count; i++)
            {
                Criterion f = factors[i];
                this.cboCriterion.Items.Add(new CriterionComboItem
                {
                    Code = f.Code,
                    Display = f.Code + " " + f.Name
                });
                if (!string.IsNullOrEmpty(prevCode) &&
                    string.Equals(f.Code, prevCode, StringComparison.OrdinalIgnoreCase))
                {
                    selectIdx = i;
                }
            }

            if (this.cboCriterion.Items.Count > 0)
            {
                this.cboCriterion.SelectedIndex = selectIdx >= 0 ? selectIdx : 0;
            }
        }

        private void LoadScenarioList()
        {
            var previouslyCheckedPaths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var previouslyCheckedCodes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (ListViewItem lvi in this.lvScenarios.Items)
            {
                if (!lvi.Checked) continue;
                var prev = lvi.Tag as ScenarioComparisonItem;
                if (prev == null) continue;
                if (!string.IsNullOrEmpty(prev.FilePath)) previouslyCheckedPaths.Add(prev.FilePath);
                else if (!string.IsNullOrEmpty(prev.Code)) previouslyCheckedCodes.Add(prev.Code);
            }

            IMap map = _session != null ? _session.Map : null;
            List<ScenarioComparisonItem> discovered = ScenarioComparisonService.DiscoverScenarios(
                _session, map, _extraScenarioPaths);

            _scenarioItems.Clear();
            _scenarioItems.AddRange(discovered);

            this.lvScenarios.BeginUpdate();
            this.lvScenarios.Items.Clear();
            foreach (ScenarioComparisonItem item in _scenarioItems)
            {
                var lvi = new ListViewItem(new[]
                {
                    item.DisplayName,
                    item.Code,
                    item.SuitabilityStatusText,
                    item.RankingStatusText
                })
                {
                    Tag = item,
                    ToolTipText = string.IsNullOrEmpty(item.FilePath)
                        ? "Kịch bản hiện hành (chưa lưu ra tệp)"
                        : item.FilePath
                };

                bool keepChecked =
                    (!string.IsNullOrEmpty(item.FilePath) && previouslyCheckedPaths.Contains(item.FilePath)) ||
                    (string.IsNullOrEmpty(item.FilePath) && !string.IsNullOrEmpty(item.Code) && previouslyCheckedCodes.Contains(item.Code));

                if (keepChecked || (previouslyCheckedPaths.Count == 0 && previouslyCheckedCodes.Count == 0 &&
                                    string.IsNullOrEmpty(item.LoadError) && item.HasValidWeights))
                {
                    lvi.Checked = true;
                }

                if (!string.IsNullOrEmpty(item.LoadError))
                {
                    lvi.ForeColor = Color.Firebrick;
                }
                else if (!item.HasValidWeights && (!item.HasSuitability || !item.HasRanking))
                {
                    lvi.ForeColor = Color.DarkOrange;
                }
                else if (item.HasSuitability && item.HasRanking)
                {
                    lvi.ForeColor = Color.FromArgb(26, 120, 60);
                }

                this.lvScenarios.Items.Add(lvi);
            }
            this.lvScenarios.EndUpdate();

            _lblCompareStatus.Text = string.Format("Tìm thấy {0} kịch bản.", _scenarioItems.Count);
        }

        private void BtnAddScenario_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog
            {
                Title = "Chọn tệp kịch bản cần so sánh",
                Filter = "Tệp kịch bản (*.json;*.xml)|*.json;*.xml|JSON (*.json)|*.json|XML (*.xml)|*.xml|Tất cả (*.*)|*.*",
                Multiselect = true
            })
            {
                if (ofd.ShowDialog(this) != DialogResult.OK) return;

                foreach (string file in ofd.FileNames)
                {
                    if (!_extraScenarioPaths.Any(p => string.Equals(p, file, StringComparison.OrdinalIgnoreCase)))
                    {
                        _extraScenarioPaths.Add(file);
                    }
                }

                LoadScenarioList();

                // Tự động tick các tệp vừa thêm
                var addedSet = new HashSet<string>(
                    ofd.FileNames.Select(Path.GetFullPath),
                    StringComparer.OrdinalIgnoreCase);
                foreach (ListViewItem lvi in this.lvScenarios.Items)
                {
                    var item = lvi.Tag as ScenarioComparisonItem;
                    if (item != null && !string.IsNullOrEmpty(item.FilePath) && addedSet.Contains(item.FilePath))
                    {
                        lvi.Checked = true;
                    }
                }
            }
        }

        private void BtnCompare_Click(object sender, EventArgs e)
        {
            if (_isBusy) return;

            var selected = new List<ScenarioComparisonItem>();
            foreach (ListViewItem lvi in this.lvScenarios.CheckedItems)
            {
                var item = lvi.Tag as ScenarioComparisonItem;
                if (item != null) selected.Add(item);
            }

            // Luồng thay thế 1b: chọn ít hơn 2 kịch bản
            if (selected.Count < 2)
            {
                MessageHelper.Warn(
                    this,
                    "Vui lòng chọn ít nhất 2 kịch bản để so sánh.",
                    "Chưa đủ kịch bản");
                return;
            }

            // Thông báo trước nếu có kịch bản cần chạy tự động UC13/UC14
            var needRun = selected.Where(s => !s.HasSuitability || !s.HasRanking).ToList();
            if (needRun.Count > 0)
            {
                var missingWeight = needRun.Where(s => !s.HasValidWeights).ToList();
                if (missingWeight.Count > 0)
                {
                    string listText = string.Join("\n• ", missingWeight.Select(m => m.DisplayName + ": " + m.WeightError));
                    MessageHelper.Warn(
                        this,
                        "Một số kịch bản được chọn chưa có kết quả và cũng chưa có trọng số hợp lệ (UC12):\n• " +
                        listText +
                        "\n\nVui lòng mở các kịch bản này để áp dụng trọng số trước khi so sánh.",
                        "Thiếu trọng số");
                    return;
                }

                string names = string.Join("\n• ", needRun.Select(n => n.DisplayName + " (" + n.RankingStatusText + ")"));
                if (MessageHelper.Ask(
                    this,
                    "Các kịch bản sau chưa có đầy đủ kết quả:\n• " + names +
                    "\n\nHệ thống sẽ tự động chạy UC13 và UC14 cho các kịch bản này trước khi so sánh. Quá trình có thể mất vài phút. Tiếp tục?",
                    "Tự động chạy phân tích",
                    MessageBoxButtons.YesNo) != DialogResult.Yes)
                {
                    return;
                }
            }

            SetBusyState(true);
            try
            {
                IMap map = _session != null ? _session.Map : null;
                ScenarioComparisonResult result = ScenarioComparisonService.CompareScenarios(
                    selected,
                    map,
                    _baseGdbFallback,
                    msg =>
                    {
                        _lblCompareStatus.Text = msg;
                        Application.DoEvents();
                    });

                RefreshListViewStatuses();

                if (!result.Success)
                {
                    _lblCompareStatus.Text = "So sánh thất bại.";
                    MessageHelper.Error(this, result.ErrorMessage, "Lỗi so sánh kịch bản");
                    return;
                }

                _lastComparison = result;
                RenderComparisonResult(result);

                if (needRun.Count > 0)
                {
                    _onLayersChanged?.Invoke();
                }

                _lblCompareStatus.Text = string.Format(
                    "Đã so sánh {0} kịch bản ({1:HH:mm:ss}).",
                    result.Scenarios.Count,
                    result.ComputedAt);

                if (result.Warnings.Count > 0)
                {
                    MessageHelper.Warn(
                        this,
                        "So sánh hoàn tất với một số lưu ý:\n• " + string.Join("\n• ", result.Warnings),
                        "Lưu ý");
                }
            }
            finally
            {
                SetBusyState(false);
            }
        }

        private void RefreshListViewStatuses()
        {
            foreach (ListViewItem lvi in this.lvScenarios.Items)
            {
                var item = lvi.Tag as ScenarioComparisonItem;
                if (item == null) continue;
                lvi.SubItems[0].Text = item.DisplayName;
                lvi.SubItems[1].Text = item.Code;
                lvi.SubItems[2].Text = item.SuitabilityStatusText;
                lvi.SubItems[3].Text = item.RankingStatusText;
                if (item.HasSuitability && item.HasRanking)
                {
                    lvi.ForeColor = Color.FromArgb(26, 120, 60);
                }
            }
        }

        private void RenderComparisonResult(ScenarioComparisonResult result)
        {
            // 1. Bảng diện tích từng mức thích nghi (ha)
            this.dgvArea.Rows.Clear();
            this.dgvArea.Columns.Clear();

            var colLevel = new DataGridViewTextBoxColumn
            {
                Name = "colLevel",
                HeaderText = "Mức thích nghi",
                FillWeight = 115f
            };
            this.dgvArea.Columns.Add(colLevel);

            for (int i = 0; i < result.Scenarios.Count; i++)
            {
                var col = new DataGridViewTextBoxColumn
                {
                    Name = "colSc_" + i,
                    HeaderText = result.Scenarios[i].ShortHeader,
                    FillWeight = 90f,
                    DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight }
                };
                this.dgvArea.Columns.Add(col);
            }

            foreach (AreaComparisonRow row in result.AreaRows)
            {
                var cells = new object[result.Scenarios.Count + 1];
                cells[0] = row.LevelName;
                for (int i = 0; i < result.Scenarios.Count; i++)
                {
                    cells[i + 1] = ScenarioComparisonService.FormatAreaHa(row.AreaHectares[i]);
                }
                int idx = this.dgvArea.Rows.Add(cells);
                try
                {
                    Color c = ColorTranslator.FromHtml(row.ColorHex);
                    this.dgvArea.Rows[idx].Cells[0].Style.BackColor = ControlPaint.Light(c, 0.65f);
                }
                catch
                {
                    // bỏ qua lỗi mã màu
                }
            }

            // 2. Biểu đồ cột diện tích từng mức thích nghi
            this.chtCompare.Series.Clear();
            if (this.chtCompare.ChartAreas.Count > 0)
            {
                ChartArea area = this.chtCompare.ChartAreas[0];
                area.AxisX.Interval = 1;
                area.AxisX.MajorGrid.Enabled = false;
                area.AxisY.Title = "Diện tích (ha)";
                area.AxisY.LabelStyle.Format = "N0";
                area.RecalculateAxesScale();
            }

            for (int si = 0; si < result.Scenarios.Count; si++)
            {
                var series = new Series(result.Scenarios[si].ShortHeader)
                {
                    ChartType = SeriesChartType.Column,
                    ChartArea = this.chtCompare.ChartAreas[0].Name,
                    Legend = this.chtCompare.Legends[0].Name,
                    Color = SeriesPalette[si % SeriesPalette.Length],
                    IsValueShownAsLabel = false
                };
                series.ToolTip = "#SERIESNAME – #VALX: #VAL{N1} ha";

                foreach (AreaComparisonRow row in result.AreaRows)
                {
                    series.Points.AddXY(row.LevelName, Math.Round(row.AreaHectares[si], 1));
                }

                this.chtCompare.Series.Add(series);
            }

            // 3. Bảng thứ hạng phương án giữa các kịch bản
            this.dgvRank.Rows.Clear();
            this.dgvRank.Columns.Clear();

            this.dgvRank.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colOpt",
                HeaderText = "Phương án",
                FillWeight = 85f
            });

            for (int i = 0; i < result.Scenarios.Count; i++)
            {
                string code = !string.IsNullOrWhiteSpace(result.Scenarios[i].Code)
                    ? result.Scenarios[i].Code
                    : ("KB" + (i + 1));
                this.dgvRank.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = "colRank_" + i,
                    HeaderText = code,
                    FillWeight = 50f,
                    DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
                });
            }

            this.dgvRank.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colChange",
                HeaderText = "Biến động",
                FillWeight = 125f
            });

            foreach (RankComparisonRow row in result.RankRows)
            {
                var cells = new object[result.Scenarios.Count + 2];
                cells[0] = row.OptionLabel;
                for (int i = 0; i < result.Scenarios.Count; i++)
                {
                    cells[i + 1] = row.Ranks[i].HasValue ? (object)row.Ranks[i].Value : "—";
                }
                cells[result.Scenarios.Count + 1] = row.ChangeSummary;

                int rIdx = this.dgvRank.Rows.Add(cells);
                DataGridViewRow gridRow = this.dgvRank.Rows[rIdx];

                for (int i = 0; i < result.Scenarios.Count; i++)
                {
                    if (!string.IsNullOrEmpty(row.OptionCodes[i]))
                    {
                        gridRow.Cells[i + 1].ToolTipText = string.Format(
                            ViCulture,
                            "{0} | Điểm TB: {1:0.00} | Diện tích: {2:N2} ha",
                            row.OptionCodes[i],
                            row.MeanScores[i],
                            row.AreaHectares[i]);
                    }
                }

                if (row.HasRankChange)
                {
                    gridRow.Cells[result.Scenarios.Count + 1].Style.BackColor = Color.FromArgb(255, 244, 214);
                }
            }
        }

        private void BtnRunSensitivity_Click(object sender, EventArgs e)
        {
            if (_isBusy) return;

            var selectedCriterion = this.cboCriterion.SelectedItem as CriterionComboItem;
            if (selectedCriterion == null)
            {
                MessageHelper.Warn(
                    this,
                    "Kịch bản hiện tại chưa có tiêu chí nhân tố nào để phân tích độ nhạy.",
                    "Thiếu tiêu chí");
                return;
            }

            var levels = new List<ScenarioComparisonService.VariationLevelDef>();
            if (this.chkM20.Checked) levels.Add(ScenarioComparisonService.StandardVariationLevels[0]);
            if (this.chkM10.Checked) levels.Add(ScenarioComparisonService.StandardVariationLevels[1]);
            if (this.chkP10.Checked) levels.Add(ScenarioComparisonService.StandardVariationLevels[2]);
            if (this.chkP20.Checked) levels.Add(ScenarioComparisonService.StandardVariationLevels[3]);

            if (levels.Count == 0)
            {
                MessageHelper.Warn(
                    this,
                    "Vui lòng chọn ít nhất một mức biến thiên (−20 %, −10 %, +10 %, +20 %).",
                    "Thiếu mức biến thiên");
                return;
            }

            Scenario current = _session != null ? _session.CurrentScenario : null;
            IMap map = _session != null ? _session.Map : null;

            SetBusyState(true);
            try
            {
                this.lblNote.Text = "Đang chạy phân tích độ nhạy…";
                Application.DoEvents();

                SensitivityAnalysisResult res = ScenarioComparisonService.RunSensitivityAnalysis(
                    current,
                    selectedCriterion.Code,
                    levels,
                    map,
                    msg =>
                    {
                        this.lblNote.Text = msg;
                        Application.DoEvents();
                    });

                if (!res.Success)
                {
                    this.lblNote.Text = res.ErrorMessage;
                    MessageHelper.Warn(this, res.ErrorMessage, "Không thể phân tích độ nhạy");
                    return;
                }

                _lastSensitivity = res;
                RenderSensitivityResult(res);
            }
            finally
            {
                SetBusyState(false);
            }
        }

        private void RenderSensitivityResult(SensitivityAnalysisResult res)
        {
            var levelByKey = res.Levels.ToDictionary(l => l.LevelKey, StringComparer.OrdinalIgnoreCase);
            string[] keys = { "M20", "M10", "P10", "P20" };

            // 1. Bảng trọng số sau biến thiên (đã chuẩn hóa lại, Σ = 1)
            this.dgvWeights.Rows.Clear();
            Font boldFont = new Font(this.dgvWeights.Font, FontStyle.Bold);
            for (int i = 0; i < res.FactorCodes.Count; i++)
            {
                string code = res.FactorCodes[i];
                string name = i < res.FactorNames.Count ? res.FactorNames[i] : string.Empty;
                var cells = new object[6];
                cells[0] = code + " " + name;
                cells[1] = ScenarioComparisonService.FormatWeight(res.BaseWeights[i]);

                for (int k = 0; k < keys.Length; k++)
                {
                    SensitivityLevelResult lvl;
                    if (!levelByKey.TryGetValue(keys[k], out lvl))
                    {
                        cells[k + 2] = "—";
                    }
                    else if (lvl.IsSkipped)
                    {
                        cells[k + 2] = "Bỏ";
                    }
                    else
                    {
                        cells[k + 2] = ScenarioComparisonService.FormatWeight(lvl.AdjustedWeights[i]);
                    }
                }

                int rowIdx = this.dgvWeights.Rows.Add(cells);
                DataGridViewRow row = this.dgvWeights.Rows[rowIdx];
                bool isPrimary = string.Equals(code, res.PrimaryCriterionCode, StringComparison.OrdinalIgnoreCase);
                if (isPrimary)
                {
                    row.DefaultCellStyle.Font = boldFont;
                    row.DefaultCellStyle.BackColor = Color.FromArgb(234, 242, 250);
                }

                for (int k = 0; k < keys.Length; k++)
                {
                    row.Cells[k + 2].Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                    SensitivityLevelResult lvl;
                    if (levelByKey.TryGetValue(keys[k], out lvl) && lvl.IsSkipped)
                    {
                        row.Cells[k + 2].Style.BackColor = Color.Gainsboro;
                        row.Cells[k + 2].ToolTipText = lvl.Note;
                    }
                }
                row.Cells[1].Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            }

            // 2. Bảng thay đổi thứ hạng phương án
            this.dgvRankSens.Rows.Clear();
            foreach (CandidateOption baseOpt in res.BaseOptions)
            {
                var cells = new object[6];
                cells[0] = baseOpt.ShortCode;
                cells[1] = baseOpt.Rank;

                for (int k = 0; k < keys.Length; k++)
                {
                    SensitivityLevelResult lvl;
                    if (!levelByKey.TryGetValue(keys[k], out lvl))
                    {
                        cells[k + 2] = "—";
                    }
                    else if (lvl.IsSkipped)
                    {
                        cells[k + 2] = "Bỏ";
                    }
                    else
                    {
                        int? newRank;
                        cells[k + 2] = (lvl.NewRanks.TryGetValue(baseOpt.ShortCode, out newRank) && newRank.HasValue)
                            ? (object)newRank.Value
                            : "—";
                    }
                }

                int rowIdx = this.dgvRankSens.Rows.Add(cells);
                DataGridViewRow row = this.dgvRankSens.Rows[rowIdx];
                row.Cells[1].Style.Alignment = DataGridViewContentAlignment.MiddleCenter;

                for (int k = 0; k < keys.Length; k++)
                {
                    DataGridViewCell cell = row.Cells[k + 2];
                    cell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;

                    SensitivityLevelResult lvl;
                    if (!levelByKey.TryGetValue(keys[k], out lvl))
                    {
                        continue;
                    }

                    if (lvl.IsSkipped)
                    {
                        cell.Style.BackColor = Color.Gainsboro;
                        cell.ToolTipText = lvl.Note;
                        continue;
                    }

                    int? newRank;
                    bool hasRank = lvl.NewRanks.TryGetValue(baseOpt.ShortCode, out newRank) && newRank.HasValue;
                    if (!hasRank)
                    {
                        cell.Style.BackColor = baseOpt.Rank == 1 ? Color.MistyRose : Color.Gainsboro;
                        cell.ToolTipText = "Phương án không còn đạt điều kiện ở mức " + lvl.LevelLabel;
                    }
                    else if (baseOpt.Rank == 1 && newRank.Value != 1)
                    {
                        cell.Style.BackColor = Color.MistyRose;
                        cell.ToolTipText = string.Format("Mất hạng 1 ở mức {0} (xuống hạng {1})", lvl.LevelLabel, newRank.Value);
                    }
                    else if (newRank.Value != baseOpt.Rank)
                    {
                        cell.Style.BackColor = Color.FromArgb(255, 244, 214);
                        cell.ToolTipText = string.Format("Thay đổi từ hạng {0} sang hạng {1}", baseOpt.Rank, newRank.Value);
                    }
                }
            }

            // 3. Kết luận và ghi chú
            this.lblConclusion.Text = res.ConclusionText;
            this.lblNote.Text = res.NoteText;
        }

        private void BtnExport_Click(object sender, EventArgs e)
        {
            if (this.tabCompare.SelectedTab == this.tpCompare)
            {
                if (_lastComparison == null || !_lastComparison.Success)
                {
                    MessageHelper.Info(this, "Vui lòng nhấn [So sánh] trước khi xuất bảng.", "Chưa có dữ liệu");
                    return;
                }
                _exportMenu.Show(this.btnExport, new Point(0, this.btnExport.Height));
            }
            else
            {
                if (_lastSensitivity == null || !_lastSensitivity.Success)
                {
                    MessageHelper.Info(this, "Vui lòng nhấn [Chạy] phân tích độ nhạy trước khi xuất bảng.", "Chưa có dữ liệu");
                    return;
                }
                _exportSensMenu.Show(this.btnExport, new Point(0, this.btnExport.Height));
            }
        }

        private void ExportSensitivityWeightsTable()
        {
            if (_lastSensitivity == null || !_lastSensitivity.Success) return;
            DataTable dt = ScenarioComparisonService.BuildSensitivityWeightsExportTable(_lastSensitivity);
            TableExportSource src = TableExportSource.FromDataTable(
                dt,
                "DoNhay_TrongSo_" + _lastSensitivity.PrimaryCriterionCode,
                "TrongSoDoNhay",
                "Trọng số sau biến thiên (" + _lastSensitivity.PrimaryCriterionCode + ")");
            FrmExportTable.ShowExportDialog(this, src);
        }

        private void ExportSensitivityRanksTable()
        {
            if (_lastSensitivity == null || !_lastSensitivity.Success) return;
            DataTable dt = ScenarioComparisonService.BuildSensitivityRanksExportTable(_lastSensitivity);
            TableExportSource src = TableExportSource.FromDataTable(
                dt,
                "DoNhay_ThuHang_" + _lastSensitivity.PrimaryCriterionCode,
                "ThuHangDoNhay",
                "Thay đổi thứ hạng phương án (" + _lastSensitivity.PrimaryCriterionCode + ")");
            FrmExportTable.ShowExportDialog(this, src);
        }

        private void ExportCompareAreaTable()
        {
            if (_lastComparison == null || !_lastComparison.Success) return;
            DataTable dt = ScenarioComparisonService.BuildAreaExportTable(_lastComparison);
            TableExportSource src = TableExportSource.FromDataTable(
                dt,
                "SoSanh_DienTichThichNghi",
                "DienTichThichNghi",
                "So sánh diện tích từng mức thích nghi (ha)");
            FrmExportTable.ShowExportDialog(this, src);
        }

        private void ExportCompareRankTable()
        {
            if (_lastComparison == null || !_lastComparison.Success) return;
            DataTable dt = ScenarioComparisonService.BuildRankExportTable(_lastComparison);
            TableExportSource src = TableExportSource.FromDataTable(
                dt,
                "SoSanh_ThuHangPhuongAn",
                "ThuHangPhuongAn",
                "So sánh thứ hạng phương án giữa các kịch bản");
            FrmExportTable.ShowExportDialog(this, src);
        }

        private void SetBusyState(bool busy)
        {
            _isBusy = busy;
            this.btnCompare.Enabled = !busy;
            this.btnRunSensitivity.Enabled = !busy;
            this.cboCriterion.Enabled = !busy;
            this.chkM20.Enabled = !busy;
            this.chkM10.Enabled = !busy;
            this.chkP10.Enabled = !busy;
            this.chkP20.Enabled = !busy;
            _btnAddScenario.Enabled = !busy;
            _btnRefreshScenarios.Enabled = !busy;
            this.btnExport.Enabled = !busy;
            this.btnClose.Enabled = !busy;
            this.lvScenarios.Enabled = !busy;
            this.Cursor = busy ? Cursors.WaitCursor : Cursors.Default;
        }
    }
}
