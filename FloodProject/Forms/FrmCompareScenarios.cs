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
        private ScenarioComparisonResult _lastComparison;
        private bool _isBusy;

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
            this.lblConclusion.Text = "Chưa chạy phân tích độ nhạy.";
            this.lblNote.Text = string.Empty;
        }

        private void WireEvents()
        {
            this.btnCompare.Click += BtnCompare_Click;
            _btnAddScenario.Click += BtnAddScenario_Click;
            _btnRefreshScenarios.Click += (s, e) => LoadScenarioList();
            this.btnExport.Click += BtnExport_Click;
            this.btnClose.Click += (s, e) => this.Close();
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
                MessageHelper.Info(this, "Chưa có dữ liệu phân tích độ nhạy để xuất.", "Chưa có dữ liệu");
            }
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
            _btnAddScenario.Enabled = !busy;
            _btnRefreshScenarios.Enabled = !busy;
            this.btnExport.Enabled = !busy;
            this.btnClose.Enabled = !busy;
            this.lvScenarios.Enabled = !busy;
            this.Cursor = busy ? Cursors.WaitCursor : Cursors.Default;
        }
    }
}
