using System;
using System.Collections.Generic;
using System.Windows.Forms;
using ESRI.ArcGIS.Carto;
using FloodProject.Models;
using FloodProject.Services;
using FloodProject.Utils;

namespace FloodProject.Forms
{
    /// <summary>
    /// Form thiết lập môi trường phân tích raster dùng chung cho toàn kịch bản (UC11.2 / RQ-02).
    /// </summary>
    public partial class FrmAnalysisEnvironment : Form
    {
        private readonly AnalysisSession _session;
        private readonly IMap _map;
        private bool _isLoading;

        public FrmAnalysisEnvironment()
            : this(AnalysisSession.Instance)
        {
        }

        public FrmAnalysisEnvironment(AnalysisSession session)
        {
            InitializeComponent();
            _session = session ?? AnalysisSession.Instance;
            _map = _session.Map;

            // Giữ hộp thoại mở khi dữ liệu không hợp lệ (2a, 2b)
            this.btnOk.DialogResult = DialogResult.None;

            WireEvents();
            LoadEnvironmentToUi(_session.CurrentScenario.Environment ?? AnalysisEnvironment.CreateDefault());
        }

        private void WireEvents()
        {
            this.cboExtent.SelectedIndexChanged += (s, e) =>
            {
                if (!_isLoading) UpdateGridPreview();
            };
            this.numCellSize.ValueChanged += (s, e) =>
            {
                if (!_isLoading) UpdateGridPreview();
            };
            this.btnBrowse.Click += (s, e) => BrowseOutputFolder();
            this.btnDefault.Click += (s, e) => ResetToDefaults();
            this.btnOk.Click += (s, e) => ApplyEnvironment();
        }

        private void LoadEnvironmentToUi(AnalysisEnvironment env)
        {
            _isLoading = true;
            try
            {
                PopulateExtentLayers(env.ExtentLayer);
                PopulateMaskLayers(env.MaskLayer);
                PopulateSnapRasterLayers(env.SnapRasterLayer);
                PopulateCrsOptions(env);

                decimal cellSize = Convert.ToDecimal(env.CellSizeMeters);
                if (cellSize < this.numCellSize.Minimum) cellSize = this.numCellSize.Minimum;
                if (cellSize > this.numCellSize.Maximum) cellSize = this.numCellSize.Maximum;
                this.numCellSize.Value = cellSize;

                this.txtFolder.Text = env.OutputFolder ?? string.Empty;
            }
            finally
            {
                _isLoading = false;
            }

            UpdateGridPreview();
        }

        private void PopulateExtentLayers(string selectedName)
        {
            this.cboExtent.Items.Clear();
            List<MapLayerOption> layers = AnalysisEnvironmentService.GetExtentCandidateLayers(_map);
            foreach (MapLayerOption opt in layers)
            {
                this.cboExtent.Items.Add(opt);
            }

            if (!string.IsNullOrWhiteSpace(selectedName))
            {
                int idx = FindLayerOptionIndex(this.cboExtent, selectedName);
                if (idx >= 0)
                {
                    this.cboExtent.SelectedIndex = idx;
                    return;
                }

                this.cboExtent.Items.Add(new MapLayerOption
                {
                    Name = selectedName.Trim(),
                    IsMissingFromMap = true
                });
                this.cboExtent.SelectedIndex = this.cboExtent.Items.Count - 1;
                return;
            }

            int defaultIdx = FindLayerOptionIndex(this.cboExtent, "RanhGioiNghienCuu");
            if (defaultIdx >= 0)
            {
                this.cboExtent.SelectedIndex = defaultIdx;
            }
            else if (this.cboExtent.Items.Count > 0)
            {
                this.cboExtent.SelectedIndex = 0;
            }
        }

        private void PopulateMaskLayers(string selectedName)
        {
            this.cboMask.Items.Clear();
            List<MapLayerOption> layers = AnalysisEnvironmentService.GetPolygonLayers(_map);
            foreach (MapLayerOption opt in layers)
            {
                this.cboMask.Items.Add(opt);
            }
            this.cboMask.Items.Add(AnalysisEnvironmentService.NoMaskLabel);

            if (string.IsNullOrWhiteSpace(selectedName) ||
                string.Equals(selectedName, AnalysisEnvironmentService.NoMaskLabel, StringComparison.OrdinalIgnoreCase))
            {
                this.cboMask.SelectedItem = AnalysisEnvironmentService.NoMaskLabel;
                return;
            }

            int idx = FindLayerOptionIndex(this.cboMask, selectedName);
            if (idx >= 0)
            {
                this.cboMask.SelectedIndex = idx;
                return;
            }

            this.cboMask.Items.Insert(0, new MapLayerOption
            {
                Name = selectedName.Trim(),
                IsMissingFromMap = true
            });
            this.cboMask.SelectedIndex = 0;
        }

        private void PopulateSnapRasterLayers(string selectedName)
        {
            this.cboSnapRaster.Items.Clear();
            List<MapLayerOption> layers = AnalysisEnvironmentService.GetRasterLayers(_map);
            foreach (MapLayerOption opt in layers)
            {
                this.cboSnapRaster.Items.Add(opt);
            }
            this.cboSnapRaster.Items.Add(AnalysisEnvironmentService.NoSnapRasterLabel);

            if (string.IsNullOrWhiteSpace(selectedName) ||
                string.Equals(selectedName, AnalysisEnvironmentService.NoSnapRasterLabel, StringComparison.OrdinalIgnoreCase))
            {
                this.cboSnapRaster.SelectedItem = AnalysisEnvironmentService.NoSnapRasterLabel;
                return;
            }

            int idx = FindLayerOptionIndex(this.cboSnapRaster, selectedName);
            if (idx >= 0)
            {
                this.cboSnapRaster.SelectedIndex = idx;
                return;
            }

            this.cboSnapRaster.Items.Insert(0, new MapLayerOption
            {
                Name = selectedName.Trim(),
                IsRaster = true,
                IsMissingFromMap = true
            });
            this.cboSnapRaster.SelectedIndex = 0;
        }

        private void PopulateCrsOptions(AnalysisEnvironment env)
        {
            this.cboCRS.Items.Clear();
            List<CrsOption> options = AnalysisEnvironmentService.BuildCrsOptions(_map, env.ExtentLayer, env);
            foreach (CrsOption opt in options)
            {
                this.cboCRS.Items.Add(opt);
            }

            int selectedIdx = -1;
            if (!string.IsNullOrWhiteSpace(env.CoordinateSystemCode))
            {
                for (int i = 0; i < this.cboCRS.Items.Count; i++)
                {
                    var opt = this.cboCRS.Items[i] as CrsOption;
                    if (opt != null && string.Equals(opt.Code, env.CoordinateSystemCode, StringComparison.OrdinalIgnoreCase))
                    {
                        selectedIdx = i;
                        break;
                    }
                }
            }

            if (selectedIdx < 0 && this.cboCRS.Items.Count > 0)
            {
                selectedIdx = 0;
            }
            this.cboCRS.SelectedIndex = selectedIdx;
        }

        private void UpdateGridPreview()
        {
            string extentLayer = GetSelectedLayerName(this.cboExtent, null);
            double cellSize = Convert.ToDouble(this.numCellSize.Value);

            EnvironmentGridInfo grid = AnalysisEnvironmentService.ComputeGridInfo(_map, extentLayer, cellSize);
            if (!grid.HasExtent)
            {
                this.txtXmin.Text = "—";
                this.txtXmax.Text = "—";
                this.txtYmin.Text = "—";
                this.txtYmax.Text = "—";
                this.txtRowCol.Text = "—";
                this.txtCellCount.Text = "—";
                return;
            }

            this.txtXmin.Text = AnalysisEnvironmentService.FormatCoordinate(grid.XMin);
            this.txtXmax.Text = AnalysisEnvironmentService.FormatCoordinate(grid.XMax);
            this.txtYmin.Text = AnalysisEnvironmentService.FormatCoordinate(grid.YMin);
            this.txtYmax.Text = AnalysisEnvironmentService.FormatCoordinate(grid.YMax);

            if (grid.HasGridDimensions)
            {
                this.txtRowCol.Text = string.Format(
                    "{0} × {1}",
                    AnalysisEnvironmentService.FormatInteger(grid.Rows),
                    AnalysisEnvironmentService.FormatInteger(grid.Columns));
                this.txtCellCount.Text = AnalysisEnvironmentService.FormatInteger(grid.CellCount);
            }
            else
            {
                this.txtRowCol.Text = "—";
                this.txtCellCount.Text = "—";
            }
        }

        private void BrowseOutputFolder()
        {
            using (var dialog = new FolderBrowserDialog())
            {
                dialog.Description = "Chọn thư mục lưu kết quả phân tích (lớp raster, vùng ứng viên, báo cáo)";
                dialog.ShowNewFolderButton = true;
                if (!string.IsNullOrWhiteSpace(this.txtFolder.Text) &&
                    System.IO.Directory.Exists(this.txtFolder.Text.Trim()))
                {
                    dialog.SelectedPath = this.txtFolder.Text.Trim();
                }

                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    this.txtFolder.Text = dialog.SelectedPath;
                }
            }
        }

        private void ResetToDefaults()
        {
            AnalysisEnvironment defaults = AnalysisEnvironment.CreateDefault();
            defaults.OutputFolder = this.txtFolder.Text.Trim();
            LoadEnvironmentToUi(defaults);
        }

        private void ApplyEnvironment()
        {
            var selectedCrs = this.cboCRS.SelectedItem as CrsOption;
            var candidate = new AnalysisEnvironment
            {
                ExtentLayer = GetSelectedLayerName(this.cboExtent, null),
                MaskLayer = GetSelectedLayerName(this.cboMask, AnalysisEnvironmentService.NoMaskLabel),
                SnapRasterLayer = GetSelectedLayerName(this.cboSnapRaster, AnalysisEnvironmentService.NoSnapRasterLabel),
                CellSizeMeters = Convert.ToDouble(this.numCellSize.Value),
                CoordinateSystemCode = selectedCrs != null ? selectedCrs.Code : string.Empty,
                CoordinateSystemName = selectedCrs != null ? selectedCrs.Name : string.Empty,
                OutputFolder = (this.txtFolder.Text ?? string.Empty).Trim()
            };

            EnvironmentValidationResult validation =
                AnalysisEnvironmentService.ValidateEnvironment(candidate, selectedCrs, _map);

            if (!validation.IsValid)
            {
                if (validation.IsWarningOnly)
                {
                    MessageHelper.Warn(this, validation.ErrorMessage, "Cảnh báo hệ tọa độ");
                }
                else
                {
                    MessageHelper.Error(this, validation.ErrorMessage, "Tham số môi trường không hợp lệ");
                }

                FocusInvalidField(validation.ErrorField);
                return;
            }

            Scenario scenario = _session.CurrentScenario;
            scenario.Environment = candidate;
            scenario.MarkNeedsRerunIfComputed();
            _session.NotifyScenarioModified();

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void FocusInvalidField(string field)
        {
            switch (field)
            {
                case "ExtentLayer":
                    this.cboExtent.Focus();
                    break;
                case "CellSize":
                    this.numCellSize.Focus();
                    break;
                case "CRS":
                    this.cboCRS.Focus();
                    break;
                case "OutputFolder":
                    this.txtFolder.Focus();
                    break;
            }
        }

        private static string GetSelectedLayerName(ComboBox combo, string noneLabel)
        {
            if (combo.SelectedItem == null) return string.Empty;

            var opt = combo.SelectedItem as MapLayerOption;
            if (opt != null) return opt.Name;

            string text = combo.SelectedItem.ToString();
            if (!string.IsNullOrEmpty(noneLabel) &&
                string.Equals(text, noneLabel, StringComparison.OrdinalIgnoreCase))
            {
                return string.Empty;
            }

            return text.Trim();
        }

        private static int FindLayerOptionIndex(ComboBox combo, string name)
        {
            for (int i = 0; i < combo.Items.Count; i++)
            {
                var opt = combo.Items[i] as MapLayerOption;
                if (opt != null && string.Equals(opt.Name, name, StringComparison.OrdinalIgnoreCase))
                {
                    return i;
                }
            }
            return -1;
        }
    }
}
