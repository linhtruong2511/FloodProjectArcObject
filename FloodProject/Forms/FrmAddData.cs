using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using FloodProject.Services;
using FloodProject.Utils;

namespace FloodProject.Forms
{
    /// <summary>
    /// Hộp thoại thêm lớp dữ liệu Vector hoặc Raster (UC03.1 / NT-06, NT-07).
    /// </summary>
    public partial class FrmAddData : Form
    {
        private sealed class SourceTypeOption
        {
            public LayerSourceType Value { get; set; }
            public string Label { get; set; }

            public override string ToString()
            {
                return Label;
            }
        }

        private static readonly SourceTypeOption[] VectorOptions =
        {
            new SourceTypeOption { Value = LayerSourceType.Shapefile, Label = "Shapefile (.shp)" },
            new SourceTypeOption { Value = LayerSourceType.FileGdbFeatureClass, Label = "Lớp trong File Geodatabase (.gdb)" }
        };

        private static readonly SourceTypeOption[] RasterOptions =
        {
            new SourceTypeOption { Value = LayerSourceType.GeoTiff, Label = "GeoTIFF (.tif)" },
            new SourceTypeOption { Value = LayerSourceType.FileGdbRasterDataset, Label = "Raster Dataset trong File Geodatabase (.gdb)" }
        };

        private bool _isInitializing;
        private bool _isUpdatingSourceOptions;
        private string _initialDirectory;
        private string _lastInspectedPath;
        private LayerSourceType? _lastInspectedType;

        public List<LayerCandidateInfo> SelectedLayers { get; private set; } = new List<LayerCandidateInfo>();

        public string LastDirectory
        {
            get { return _initialDirectory; }
        }

        public FrmAddData()
            : this(isRaster: false, initialDirectory: null)
        {
        }

        public FrmAddData(bool isRaster, string initialDirectory = null)
        {
            InitializeComponent();
            _initialDirectory = NormalizeDirectory(initialDirectory);
            InitializeBehavior(isRaster);
        }

        public static FrmAddData Create(bool isRaster, string initialDirectory = null)
        {
            return new FrmAddData(isRaster, initialDirectory);
        }

        private void InitializeBehavior(bool isRaster)
        {
            _isInitializing = true;
            try
            {
                // Chỉ đóng form khi dữ liệu hợp lệ và đã chọn ít nhất một lớp.
                this.btnOk.DialogResult = DialogResult.None;

                // Điều chỉnh độ rộng cột để không bị cắt nhãn "Raster (Float32)" và tên CRS.
                this.lvLayers_Name.Width = 175;
                this.lvLayers_Type.Width = 120;
                this.lvLop_CRS.Width = 310;
                this.lvLayers.ShowItemToolTips = true;

                this.rdoVector.Checked = !isRaster;
                this.rdoRaster.Checked = isRaster;
                ApplyKindMode(isRaster, tryReloadGdb: false);

                this.rdoVector.CheckedChanged += DataKind_CheckedChanged;
                this.rdoRaster.CheckedChanged += DataKind_CheckedChanged;
                this.cboSourceType.SelectedIndexChanged += cboSourceType_SelectedIndexChanged;
                this.btnBrowse.Click += btnBrowse_Click;
                this.btnOk.Click += btnOk_Click;
                this.txtSource.KeyDown += txtSource_KeyDown;
                this.lvLayers.ItemCheck += lvLayers_ItemCheck;
            }
            finally
            {
                _isInitializing = false;
            }
        }

        private LayerSourceType CurrentSourceType
        {
            get
            {
                var option = this.cboSourceType.SelectedItem as SourceTypeOption;
                if (option != null)
                {
                    return option.Value;
                }
                return this.rdoRaster.Checked
                    ? LayerSourceType.GeoTiff
                    : LayerSourceType.Shapefile;
            }
        }

        private void DataKind_CheckedChanged(object sender, EventArgs e)
        {
            if (_isInitializing) return;
            var radio = sender as RadioButton;
            if (radio == null || !radio.Checked) return;

            ApplyKindMode(this.rdoRaster.Checked, tryReloadGdb: true);
        }

        private void ApplyKindMode(bool isRaster, bool tryReloadGdb)
        {
            this.Text = isRaster ? "Thêm dữ liệu Raster" : "Thêm dữ liệu Vector";

            bool previousWasGdb = !string.IsNullOrWhiteSpace(this.txtSource.Text) &&
                                  this.txtSource.Text.Trim().EndsWith(".gdb", StringComparison.OrdinalIgnoreCase);

            _isUpdatingSourceOptions = true;
            try
            {
                this.cboSourceType.Items.Clear();
                SourceTypeOption[] options = isRaster ? RasterOptions : VectorOptions;
                foreach (SourceTypeOption option in options)
                {
                    this.cboSourceType.Items.Add(option);
                }
                this.cboSourceType.SelectedIndex = (tryReloadGdb && previousWasGdb) ? 1 : 0;
            }
            finally
            {
                _isUpdatingSourceOptions = false;
            }

            if (tryReloadGdb && previousWasGdb)
            {
                LoadSourceFromPath(this.txtSource.Text.Trim(), showError: false);
            }
            else
            {
                ClearSourceAndLayers(clearPath: tryReloadGdb);
            }
        }

        private void cboSourceType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isInitializing || _isUpdatingSourceOptions) return;

            string currentPath = this.txtSource.Text.Trim();
            bool isGdbSelected = LayerDataService.IsFileGdbSource(CurrentSourceType);
            bool pathIsGdb = currentPath.EndsWith(".gdb", StringComparison.OrdinalIgnoreCase);

            if (!string.IsNullOrEmpty(currentPath) && isGdbSelected && pathIsGdb)
            {
                LoadSourceFromPath(currentPath, showError: false);
                return;
            }

            ClearSourceAndLayers(clearPath: true);
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            LayerSourceType sourceType = CurrentSourceType;

            if (LayerDataService.IsFileGdbSource(sourceType))
            {
                BrowseFileGdb(sourceType);
            }
            else
            {
                BrowseFiles(sourceType);
            }
        }

        private void BrowseFiles(LayerSourceType sourceType)
        {
            using (var dlg = new OpenFileDialog())
            {
                dlg.CheckFileExists = true;
                dlg.Multiselect = true;

                if (sourceType == LayerSourceType.Shapefile)
                {
                    dlg.Title = "Chọn tệp Shapefile (.shp)";
                    dlg.Filter = "Shapefile (*.shp)|*.shp";
                }
                else
                {
                    dlg.Title = "Chọn tệp GeoTIFF (.tif, .tiff)";
                    dlg.Filter = "GeoTIFF (*.tif;*.tiff)|*.tif;*.tiff";
                }

                string initialDir = GetInitialDirectory();
                if (!string.IsNullOrEmpty(initialDir))
                {
                    dlg.InitialDirectory = initialDir;
                }

                if (dlg.ShowDialog(this) != DialogResult.OK || dlg.FileNames.Length == 0)
                {
                    return;
                }

                string firstDir = Path.GetDirectoryName(dlg.FileNames[0]);
                _initialDirectory = NormalizeDirectory(firstDir);

                Cursor previousCursor = this.Cursor;
                this.Cursor = Cursors.WaitCursor;
                try
                {
                    string displayPath = dlg.FileNames.Length == 1
                        ? dlg.FileNames[0]
                        : firstDir;

                    LayerSourceInspectResult inspectResult = LayerDataService.InspectFiles(
                        dlg.FileNames,
                        sourceType,
                        autoCheckAll: true,
                        displaySourcePath: displayPath);

                    ApplyInspectResult(inspectResult, showError: true);
                }
                finally
                {
                    this.Cursor = previousCursor;
                }
            }
        }

        private void BrowseFileGdb(LayerSourceType sourceType)
        {
            using (var dlg = new FolderBrowserDialog())
            {
                dlg.Description = "Chọn thư mục File Geodatabase (.gdb)";
                dlg.ShowNewFolderButton = false;

                string currentPath = this.txtSource.Text.Trim();
                if (Directory.Exists(currentPath))
                {
                    dlg.SelectedPath = currentPath;
                }
                else
                {
                    string initialDir = GetInitialDirectory();
                    if (!string.IsNullOrEmpty(initialDir))
                    {
                        dlg.SelectedPath = initialDir;
                    }
                }

                if (dlg.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                string selectedPath = dlg.SelectedPath;
                _initialDirectory = NormalizeDirectory(
                    selectedPath.EndsWith(".gdb", StringComparison.OrdinalIgnoreCase)
                        ? Path.GetDirectoryName(selectedPath)
                        : selectedPath);

                LoadSourceFromPath(selectedPath, showError: true);
            }
        }

        private void txtSource_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;

            e.Handled = true;
            e.SuppressKeyPress = true;
            LoadSourceFromPath(this.txtSource.Text.Trim(), showError: true);
        }

        private LayerSourceInspectResult LoadSourceFromPath(string path, bool showError)
        {
            LayerSourceType sourceType = CurrentSourceType;

            Cursor previousCursor = this.Cursor;
            this.Cursor = Cursors.WaitCursor;
            try
            {
                LayerSourceInspectResult inspectResult = LayerDataService.InspectSource(path, sourceType);
                ApplyInspectResult(inspectResult, showError);
                if (inspectResult.Success)
                {
                    RememberDirectoryFromPath(path);
                }
                return inspectResult;
            }
            finally
            {
                this.Cursor = previousCursor;
            }
        }

        private void ApplyInspectResult(LayerSourceInspectResult inspectResult, bool showError)
        {
            this.lvLayers.Items.Clear();
            _lastInspectedPath = null;
            _lastInspectedType = null;

            if (inspectResult == null) return;

            if (!inspectResult.Success)
            {
                if (showError && !string.IsNullOrWhiteSpace(inspectResult.ErrorMessage))
                {
                    MessageHelper.Error(this, inspectResult.ErrorMessage, this.Text);
                }
                return;
            }

            this.txtSource.Text = inspectResult.SourcePath;
            _lastInspectedPath = inspectResult.SourcePath;
            _lastInspectedType = inspectResult.SourceType;

            this.lvLayers.BeginUpdate();
            try
            {
                foreach (LayerCandidateInfo candidate in inspectResult.Layers)
                {
                    var item = new ListViewItem(new[]
                    {
                        candidate.Name,
                        candidate.TypeDisplay,
                        candidate.CrsDisplay
                    })
                    {
                        Tag = candidate,
                        Checked = candidate.IsReadable && candidate.DefaultChecked
                    };

                    if (!candidate.IsReadable)
                    {
                        item.ForeColor = Color.Firebrick;
                        item.ToolTipText = candidate.ErrorMessage ?? "Không thể đọc lớp dữ liệu này.";
                    }
                    else if (!string.IsNullOrEmpty(candidate.FeatureDatasetName))
                    {
                        item.ToolTipText = "Feature Dataset: " + candidate.FeatureDatasetName;
                    }

                    this.lvLayers.Items.Add(item);
                }
            }
            finally
            {
                this.lvLayers.EndUpdate();
            }
        }

        private void lvLayers_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            if (e.Index < 0 || e.Index >= this.lvLayers.Items.Count) return;

            var candidate = this.lvLayers.Items[e.Index].Tag as LayerCandidateInfo;
            if (candidate != null && !candidate.IsReadable && e.NewValue == CheckState.Checked)
            {
                e.NewValue = CheckState.Unchecked;
            }
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            string sourcePath = this.txtSource.Text.Trim();
            if (string.IsNullOrEmpty(sourcePath))
            {
                MessageHelper.Warn(this, "Vui lòng chọn nguồn dữ liệu.", this.Text);
                this.txtSource.Focus();
                return;
            }

            LayerSourceType sourceType = CurrentSourceType;
            bool needsInspect = !string.Equals(sourcePath, _lastInspectedPath, StringComparison.OrdinalIgnoreCase) ||
                                _lastInspectedType != sourceType ||
                                this.lvLayers.Items.Count == 0;

            if (needsInspect)
            {
                LayerSourceInspectResult inspectResult = LoadSourceFromPath(sourcePath, showError: true);
                if (inspectResult == null || !inspectResult.Success)
                {
                    return;
                }

                // Nếu nguồn là 1 tệp đơn lẻ (.shp / .tif) hoặc .gdb có 1 lớp duy nhất đã tự động chọn thì tiếp tục thêm luôn.
                if (this.lvLayers.CheckedItems.Count == 0)
                {
                    MessageHelper.Info(this, "Đã nạp danh sách lớp. Vui lòng tích chọn lớp cần thêm rồi nhấn Thêm.", this.Text);
                    return;
                }
            }

            var selected = new List<LayerCandidateInfo>();
            foreach (ListViewItem item in this.lvLayers.CheckedItems)
            {
                var candidate = item.Tag as LayerCandidateInfo;
                if (candidate != null && candidate.IsReadable)
                {
                    selected.Add(candidate);
                }
            }

            if (selected.Count == 0)
            {
                MessageHelper.Warn(this, "Vui lòng chọn ít nhất một lớp dữ liệu để thêm vào bản đồ.", this.Text);
                this.lvLayers.Focus();
                return;
            }

            this.SelectedLayers = selected;
            RememberDirectoryFromPath(sourcePath);
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void ClearSourceAndLayers(bool clearPath)
        {
            if (clearPath)
            {
                this.txtSource.Text = string.Empty;
            }
            this.lvLayers.Items.Clear();
            _lastInspectedPath = null;
            _lastInspectedType = null;
        }

        private string GetInitialDirectory()
        {
            string currentPath = this.txtSource.Text.Trim();
            string candidate = NormalizeDirectory(currentPath);
            if (!string.IsNullOrEmpty(candidate)) return candidate;
            return NormalizeDirectory(_initialDirectory);
        }

        private void RememberDirectoryFromPath(string path)
        {
            string dir = NormalizeDirectory(path);
            if (!string.IsNullOrEmpty(dir))
            {
                _initialDirectory = dir;
            }
        }

        private static string NormalizeDirectory(string path)
        {
            if (string.IsNullOrWhiteSpace(path)) return null;

            try
            {
                string trimmed = path.Trim();
                if (Directory.Exists(trimmed))
                {
                    return trimmed.EndsWith(".gdb", StringComparison.OrdinalIgnoreCase)
                        ? Path.GetDirectoryName(trimmed)
                        : trimmed;
                }

                string parent = Path.GetDirectoryName(trimmed);
                return !string.IsNullOrEmpty(parent) && Directory.Exists(parent) ? parent : null;
            }
            catch
            {
                return null;
            }
        }
    }
}
