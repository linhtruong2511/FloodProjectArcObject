using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using ESRI.ArcGIS.Carto;
using ESRI.ArcGIS.Controls;
using FloodProject.Services;
using FloodProject.Utils;

namespace FloodProject.Forms
{
    /// <summary>
    /// Cửa sổ xem bảng thuộc tính theo trang (NT-13) và liên kết hai chiều Bảng – Bản đồ (NT-14)
    /// cho lớp vector (UC05.1). Các chức năng quản lý trường (UC05.2), chỉnh sửa (UC05.3) và xuất bảng (UC07)
    /// sẽ được kích hoạt ở các bước tiếp theo.
    /// </summary>
    public partial class FrmAttributeTable : Form
    {
        private readonly IFeatureLayer _featureLayer;
        private readonly AxMapControl _mapControl;
        private readonly List<int> _allOids = new List<int>();
        private readonly HashSet<int> _selectedOidSet = new HashSet<int>();
        private readonly List<int> _selectedOidsSorted = new List<int>();
        private readonly Timer _selectionSyncTimer;

        private AttributeTableMetadata _metadata;
        private Label _lblEmptyOverlay;
        private int _pageSize = 1000;
        private int _currentPageIndex;
        private int _totalPages = 1;
        private bool _isLoadingPage;
        private bool _isSyncingSelection;
        private bool _suppressPageEvents;
        private bool _isClosed;

        public FrmAttributeTable()
        {
            InitializeComponent();
            _selectionSyncTimer = new Timer { Interval = 120 };
            _selectionSyncTimer.Tick += SelectionSyncTimer_Tick;
        }

        public FrmAttributeTable(IFeatureLayer featureLayer, AxMapControl mapControl)
            : this()
        {
            _featureLayer = featureLayer;
            _mapControl = mapControl;

            InitializeToolbarIcons();
            InitializeEmptyOverlay();
            ConfigureGridAndControls();
            WireEvents();
            LoadLayerData();
        }

        public IFeatureLayer FeatureLayer
        {
            get { return _featureLayer; }
        }

        public void RefreshLayerTitle()
        {
            if (_featureLayer == null || _metadata == null) return;
            _metadata.LayerName = TocLayerService.GetLayerDisplayName(_featureLayer);
            this.Text = "Bảng thuộc tính – " + _metadata.LayerName;
            UpdateLayerSummaryLabel();
        }

        /// <summary>Đồng bộ trạng thái chọn từ bản đồ vào bảng thuộc tính (NT-14).</summary>
        public void SyncSelectionFromMap()
        {
            if (_isClosed || _isSyncingSelection || _metadata == null || _featureLayer == null) return;

            _isSyncingSelection = true;
            try
            {
                List<int> latestOids = AttributeTableService.GetSelectedOids(_featureLayer);
                bool selectionChanged = !latestOids.SequenceEqual(_selectedOidsSorted);

                if (!selectionChanged)
                {
                    return;
                }

                _selectedOidSet.Clear();
                _selectedOidsSorted.Clear();
                for (int i = 0; i < latestOids.Count; i++)
                {
                    if (_selectedOidSet.Add(latestOids[i]))
                    {
                        _selectedOidsSorted.Add(latestOids[i]);
                    }
                }

                UpdateSelectedStatusLabel();

                if (this.chkSelectedOnly.Checked)
                {
                    int targetPage = Math.Min(_currentPageIndex, Math.Max(0, GetTotalPagesForCurrentSource() - 1));
                    LoadPage(targetPage, syncGridSelection: true);
                    return;
                }

                // Nếu đối tượng được chọn nằm ngoài trang hiện tại, tự chuyển đến trang chứa đối tượng đầu tiên.
                if (_metadata.HasOid && _selectedOidsSorted.Count > 0)
                {
                    bool anyOnCurrentPage = HasAnySelectedOidOnCurrentGrid();
                    if (!anyOnCurrentPage)
                    {
                        int firstOid = _selectedOidsSorted[0];
                        int globalIdx = _allOids.BinarySearch(firstOid);
                        if (globalIdx >= 0)
                        {
                            int targetPage = globalIdx / _pageSize;
                            if (targetPage != _currentPageIndex)
                            {
                                LoadPage(targetPage, syncGridSelection: true);
                                return;
                            }
                        }
                    }
                }

                ApplySelectionToCurrentGrid(scrollToFirst: true);
            }
            finally
            {
                _isSyncingSelection = false;
            }
        }

        private void InitializeToolbarIcons()
        {
            this.tbSelectAll.Image = AppIcons.Get("SelectionSelectAll");
            this.tbClearSelection.Image = AppIcons.Get("SelectionClearSelected");
            this.tbZoomIn.Image = AppIcons.Get("SelectionZoomToSelected");
            this.tbAddField.Image = AppIcons.Get("GenericAddGreen");
            this.tbDeleteField.Image = AppIcons.Get("GenericDeleteRed");
            this.tbCalcGeometry.Image = AppIcons.Get("GenericCalculator");
            this.tbEditForm.Image = AppIcons.Get("AttributesWindow");
            this.tbSave.Image = AppIcons.Get("EditingSaveEdits");
            this.tbCancel.Image = AppIcons.Get("EditUndo");
            this.tbExport.Image = AppIcons.Get("ExcelXLSFile");
        }

        private void InitializeEmptyOverlay()
        {
            _lblEmptyOverlay = new Label
            {
                AutoSize = false,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 10F, FontStyle.Italic),
                ForeColor = SystemColors.GrayText,
                BackColor = SystemColors.Window,
                Visible = false
            };

            this.dgvTable.Controls.Add(_lblEmptyOverlay);
        }

        private void ConfigureGridAndControls()
        {
            // Trong UC05.1 bảng chỉ đọc; chỉnh sửa thuộc tính và quản lý trường thuộc UC05.2 / UC05.3.
            this.dgvTable.ReadOnly = true;
            this.dgvTable.MultiSelect = true;
            this.dgvTable.AutoGenerateColumns = false;
            this.dgvTable.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            this.dgvTable.Columns.Clear();
            this.dgvTable.DataSource = null;

            this.tbAddField.Enabled = false;
            this.tbAddField.ToolTipText = "Thêm trường thuộc tính mới (UC05.2)";
            this.tbDeleteField.Enabled = false;
            this.tbDeleteField.ToolTipText = "Xóa trường đang chọn (UC05.2)";
            this.tbCalcGeometry.Enabled = false;
            this.tbCalcGeometry.ToolTipText = "Tính hình học (UC05.2)";
            this.tbEditForm.Enabled = false;
            this.tbEditForm.ToolTipText = "Sửa thuộc tính trên Form (UC05.3)";
            this.tbSave.Enabled = false;
            this.tbSave.ToolTipText = "Lưu thay đổi thuộc tính (UC05.3)";
            this.tbCancel.Enabled = false;
            this.tbCancel.ToolTipText = "Hủy thay đổi thuộc tính (UC05.3)";
            this.tbExport.Enabled = false;
            this.tbExport.ToolTipText = "Xuất bảng ra CSV / Excel (UC07)";

            this.slStatus.Text = "Chỉ xem (UC05.1)";
            this.cboPageSize.SelectedIndex = 1; // 1000 bản ghi / trang
            _pageSize = 1000;
        }

        private void WireEvents()
        {
            this.btnFirst.Click += (s, e) => GoToPage(0);
            this.btnPrev.Click += (s, e) => GoToPage(_currentPageIndex - 1);
            this.btnNext.Click += (s, e) => GoToPage(_currentPageIndex + 1);
            this.btnLast.Click += (s, e) => GoToPage(_totalPages - 1);

            this.numPage.ValueChanged += (s, e) =>
            {
                if (_suppressPageEvents) return;
                GoToPage((int)this.numPage.Value - 1);
            };

            this.cboPageSize.SelectedIndexChanged += (s, e) =>
            {
                if (_suppressPageEvents) return;
                int parsed;
                if (int.TryParse(this.cboPageSize.SelectedItem as string, out parsed) && parsed > 0 && parsed != _pageSize)
                {
                    _pageSize = parsed;
                    GoToPage(0);
                }
            };

            this.chkSelectedOnly.CheckedChanged += (s, e) =>
            {
                if (_suppressPageEvents) return;
                GoToPage(0);
            };

            this.tbSelectAll.Click += (s, e) => HandleSelectAll();
            this.tbClearSelection.Click += (s, e) => HandleClearSelection();
            this.tbZoomIn.Click += (s, e) => HandleZoomToSelected();

            this.dgvTable.SelectionChanged += DgvTable_SelectionChanged;
            this.dgvTable.DataError += (s, e) => { e.ThrowException = false; };
        }

        private void LoadLayerData()
        {
            string errorMessage;
            if (!AttributeTableService.TryGetMetadata(_featureLayer, out _metadata, out errorMessage))
            {
                MessageHelper.Error(this, errorMessage, "Bảng thuộc tính");
                this.slRecordCount.Text = errorMessage;
                ShowEmptyOverlay(errorMessage);
                UpdatePagingControls(0);
                UpdateActionButtonsState(0);
                return;
            }

            this.Text = "Bảng thuộc tính – " + _metadata.LayerName;
            BuildGridColumns(_metadata);

            if (_metadata.HasOid)
            {
                List<int> oids;
                if (!AttributeTableService.LoadAllOids(_featureLayer.FeatureClass, _metadata.OidFieldName, out oids, out errorMessage))
                {
                    MessageHelper.Error(this, errorMessage, "Bảng thuộc tính");
                    this.slRecordCount.Text = errorMessage;
                    ShowEmptyOverlay(errorMessage);
                    UpdatePagingControls(0);
                    UpdateActionButtonsState(0);
                    return;
                }

                _allOids.Clear();
                _allOids.AddRange(oids);
                _metadata.TotalCount = _allOids.Count;
            }

            ReadSelectionFromMap();
            UpdateLayerSummaryLabel();
            UpdateSelectedStatusLabel();
            UpdateActionButtonsState(_metadata.TotalCount);

            LoadPage(0, syncGridSelection: true);
        }

        private void BuildGridColumns(AttributeTableMetadata metadata)
        {
            this.dgvTable.Columns.Clear();
            foreach (AttributeFieldInfo field in metadata.Fields)
            {
                var col = new DataGridViewTextBoxColumn
                {
                    Name = field.Name,
                    DataPropertyName = field.Name,
                    HeaderText = field.DisplayName,
                    ToolTipText = field.Name + " (" + field.TypeLabel + ")",
                    ReadOnly = true,
                    SortMode = DataGridViewColumnSortMode.NotSortable,
                    Width = ComputeInitialColumnWidth(field)
                };

                if (field.IsNumeric)
                {
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    if (field.ColumnType == typeof(double) || field.ColumnType == typeof(float))
                    {
                        col.DefaultCellStyle.Format = "0.####";
                    }
                }
                else if (field.ColumnType == typeof(DateTime))
                {
                    col.DefaultCellStyle.Format = "dd/MM/yyyy";
                }

                this.dgvTable.Columns.Add(col);
            }
        }

        private static int ComputeInitialColumnWidth(AttributeFieldInfo field)
        {
            if (field.IsOid) return 80;
            int headerEstimate = Math.Max(field.DisplayName.Length * 9 + 24, 95);
            if (field.ColumnType == typeof(string)) return Math.Min(Math.Max(headerEstimate, 130), 220);
            if (field.ColumnType == typeof(DateTime)) return Math.Max(headerEstimate, 105);
            return Math.Min(Math.Max(headerEstimate, 100), 180);
        }

        private IList<int> GetCurrentSourceOids()
        {
            if (!_metadata.HasOid) return null;
            return this.chkSelectedOnly.Checked ? (IList<int>)_selectedOidsSorted : _allOids;
        }

        private int GetCurrentSourceCount()
        {
            if (_metadata == null) return 0;
            if (!_metadata.HasOid)
            {
                return this.chkSelectedOnly.Checked ? 0 : _metadata.TotalCount;
            }
            return this.chkSelectedOnly.Checked ? _selectedOidsSorted.Count : _allOids.Count;
        }

        private int GetTotalPagesForCurrentSource()
        {
            int count = GetCurrentSourceCount();
            if (count <= 0 || _pageSize <= 0) return 1;
            return (int)Math.Ceiling((double)count / _pageSize);
        }

        private void GoToPage(int targetPageIndex)
        {
            if (_metadata == null) return;
            int maxIndex = Math.Max(0, GetTotalPagesForCurrentSource() - 1);
            int clamped = Math.Max(0, Math.Min(targetPageIndex, maxIndex));
            LoadPage(clamped, syncGridSelection: true);
        }

        private void LoadPage(int pageIndex, bool syncGridSelection)
        {
            if (_metadata == null || _featureLayer == null) return;

            int sourceCount = GetCurrentSourceCount();
            _totalPages = Math.Max(1, sourceCount > 0 ? (int)Math.Ceiling((double)sourceCount / _pageSize) : 1);
            _currentPageIndex = Math.Max(0, Math.Min(pageIndex, _totalPages - 1));

            _isLoadingPage = true;
            _isSyncingSelection = true;
            Cursor previousCursor = this.Cursor;
            this.Cursor = Cursors.WaitCursor;

            try
            {
                DataTable pageTable;
                string errorMessage;
                if (!AttributeTableService.LoadPage(
                        _featureLayer.FeatureClass,
                        _metadata,
                        GetCurrentSourceOids(),
                        _currentPageIndex,
                        _pageSize,
                        out pageTable,
                        out errorMessage))
                {
                    MessageHelper.Error(this, errorMessage, "Bảng thuộc tính");
                    this.dgvTable.DataSource = null;
                    ShowEmptyOverlay(errorMessage);
                    UpdatePagingControls(0);
                    return;
                }

                this.dgvTable.DataSource = pageTable;
                this.dgvTable.ClearSelection();

                if (sourceCount == 0)
                {
                    string message = this.chkSelectedOnly.Checked
                        ? AttributeTableService.NoSelectedRecordsMessage
                        : AttributeTableService.EmptyLayerMessage;
                    ShowEmptyOverlay(message);
                    this.slRecordCount.Text = message;
                }
                else
                {
                    HideEmptyOverlay();
                    int from = _currentPageIndex * _pageSize + 1;
                    int to = Math.Min(from + pageTable.Rows.Count - 1, sourceCount);
                    this.slRecordCount.Text = string.Format(
                        "Hiển thị {0}–{1} / {2} bản ghi{3}",
                        AttributeTableService.FormatCount(from),
                        AttributeTableService.FormatCount(to),
                        AttributeTableService.FormatCount(sourceCount),
                        this.chkSelectedOnly.Checked ? " (đang chọn)" : string.Empty);
                }

                UpdatePagingControls(sourceCount);
                UpdateActionButtonsState(_metadata.TotalCount);

                if (syncGridSelection && pageTable.Rows.Count > 0)
                {
                    ApplySelectionToCurrentGrid(scrollToFirst: true);
                }
            }
            finally
            {
                this.Cursor = previousCursor;
                _isSyncingSelection = false;
                _isLoadingPage = false;
            }
        }

        private void UpdatePagingControls(int sourceCount)
        {
            _suppressPageEvents = true;
            try
            {
                bool hasRows = sourceCount > 0;
                this.numPage.Minimum = 1;
                this.numPage.Maximum = _totalPages;
                this.numPage.Value = Math.Max(1, Math.Min(_currentPageIndex + 1, _totalPages));
                this.numPage.Enabled = hasRows && _totalPages > 1;
                this.lblTotal.Text = "/ " + AttributeTableService.FormatCount(_totalPages);

                this.btnFirst.Enabled = hasRows && _currentPageIndex > 0;
                this.btnPrev.Enabled = hasRows && _currentPageIndex > 0;
                this.btnNext.Enabled = hasRows && _currentPageIndex < _totalPages - 1;
                this.btnLast.Enabled = hasRows && _currentPageIndex < _totalPages - 1;
            }
            finally
            {
                _suppressPageEvents = false;
            }
        }

        private void UpdateActionButtonsState(int totalCount)
        {
            bool hasFeatures = totalCount > 0 && _metadata != null && _metadata.HasOid;
            this.tbSelectAll.Enabled = hasFeatures;
            this.tbClearSelection.Enabled = hasFeatures && _selectedOidSet.Count > 0;
            this.tbZoomIn.Enabled = hasFeatures && _selectedOidSet.Count > 0;
            this.chkSelectedOnly.Enabled = _metadata != null && _metadata.HasOid;
        }

        private void UpdateLayerSummaryLabel()
        {
            if (_metadata == null) return;
            this.lblLayer.Text = string.Format(
                "Lớp: {0} ({1}) – {2} bản ghi",
                _metadata.LayerName,
                _metadata.GeometryTypeLabel,
                AttributeTableService.FormatCount(_metadata.TotalCount));
        }

        private void UpdateSelectedStatusLabel()
        {
            this.slSelected.Text = AttributeTableService.FormatCount(_selectedOidSet.Count) + " đã chọn";
            if (_metadata != null)
            {
                UpdateActionButtonsState(_metadata.TotalCount);
            }
        }

        private void ReadSelectionFromMap()
        {
            _selectedOidSet.Clear();
            _selectedOidsSorted.Clear();

            List<int> oids = AttributeTableService.GetSelectedOids(_featureLayer);
            for (int i = 0; i < oids.Count; i++)
            {
                if (_selectedOidSet.Add(oids[i]))
                {
                    _selectedOidsSorted.Add(oids[i]);
                }
            }
        }

        private bool HasAnySelectedOidOnCurrentGrid()
        {
            if (_metadata == null || !_metadata.HasOid || _selectedOidSet.Count == 0) return false;
            foreach (DataGridViewRow row in this.dgvTable.Rows)
            {
                int oid;
                if (TryGetRowOid(row, out oid) && _selectedOidSet.Contains(oid))
                {
                    return true;
                }
            }
            return false;
        }

        private void ApplySelectionToCurrentGrid(bool scrollToFirst)
        {
            if (_metadata == null || !_metadata.HasOid) return;

            this.dgvTable.ClearSelection();
            if (_selectedOidSet.Count == 0) return;

            int firstSelectedRowIndex = -1;
            foreach (DataGridViewRow row in this.dgvTable.Rows)
            {
                int oid;
                if (TryGetRowOid(row, out oid) && _selectedOidSet.Contains(oid))
                {
                    row.Selected = true;
                    if (firstSelectedRowIndex < 0)
                    {
                        firstSelectedRowIndex = row.Index;
                    }
                }
            }

            if (scrollToFirst && firstSelectedRowIndex >= 0 && firstSelectedRowIndex < this.dgvTable.Rows.Count)
            {
                try
                {
                    this.dgvTable.FirstDisplayedScrollingRowIndex = firstSelectedRowIndex;
                }
                catch
                {
                    // bỏ qua nếu lưới chưa hoàn tất layout
                }
            }
        }

        private List<int> GetSelectedOidsFromGrid()
        {
            var oids = new List<int>();
            if (_metadata == null || !_metadata.HasOid) return oids;

            foreach (DataGridViewRow row in this.dgvTable.SelectedRows)
            {
                int oid;
                if (TryGetRowOid(row, out oid))
                {
                    oids.Add(oid);
                }
            }

            oids.Sort();
            return oids;
        }

        private bool TryGetRowOid(DataGridViewRow row, out int oid)
        {
            oid = -1;
            if (row == null || _metadata == null || !_metadata.HasOid) return false;

            AttributeFieldInfo oidField = _metadata.Fields.FirstOrDefault(f => f.IsOid);
            if (oidField == null || !this.dgvTable.Columns.Contains(oidField.Name)) return false;

            object value = row.Cells[oidField.Name].Value;
            if (value == null || value == DBNull.Value) return false;

            if (value is int intVal)
            {
                oid = intVal;
                return true;
            }

            return int.TryParse(value.ToString(), out oid);
        }

        private void DgvTable_SelectionChanged(object sender, EventArgs e)
        {
            if (_isClosed || _isLoadingPage || _isSyncingSelection || _metadata == null || !_metadata.HasOid)
            {
                return;
            }

            // Gom thao tác kéo chọn / Shift+Click để chỉ đồng bộ chọn lên bản đồ một lần.
            _selectionSyncTimer.Stop();
            _selectionSyncTimer.Start();
        }

        private void SelectionSyncTimer_Tick(object sender, EventArgs e)
        {
            _selectionSyncTimer.Stop();
            if (_isClosed || _isLoadingPage || _isSyncingSelection || _metadata == null || !_metadata.HasOid)
            {
                return;
            }

            List<int> gridOids = GetSelectedOidsFromGrid();
            _isSyncingSelection = true;
            try
            {
                if (!this.chkSelectedOnly.Checked)
                {
                    _selectedOidSet.Clear();
                    _selectedOidsSorted.Clear();
                    foreach (int oid in gridOids)
                    {
                        if (_selectedOidSet.Add(oid))
                        {
                            _selectedOidsSorted.Add(oid);
                        }
                    }

                    IActiveView activeView = _mapControl != null ? _mapControl.ActiveView : null;
                    AttributeTableService.SetSelectionByOids(_featureLayer, gridOids, activeView);
                    UpdateSelectedStatusLabel();
                }
            }
            finally
            {
                _isSyncingSelection = false;
            }
        }

        private void HandleSelectAll()
        {
            if (_metadata == null || !_metadata.HasOid || _featureLayer == null) return;

            _selectionSyncTimer.Stop();
            _isSyncingSelection = true;
            try
            {
                IActiveView activeView = _mapControl != null ? _mapControl.ActiveView : null;
                AttributeTableService.SelectAll(_featureLayer, activeView);
                ReadSelectionFromMap();
                UpdateSelectedStatusLabel();

                if (this.chkSelectedOnly.Checked)
                {
                    LoadPage(0, syncGridSelection: true);
                }
                else
                {
                    this.dgvTable.SelectAll();
                }
            }
            finally
            {
                _isSyncingSelection = false;
            }
        }

        private void HandleClearSelection()
        {
            if (_metadata == null || _featureLayer == null) return;

            _selectionSyncTimer.Stop();
            _isSyncingSelection = true;
            try
            {
                IActiveView activeView = _mapControl != null ? _mapControl.ActiveView : null;
                AttributeTableService.ClearSelection(_featureLayer, activeView);
                _selectedOidSet.Clear();
                _selectedOidsSorted.Clear();
                UpdateSelectedStatusLabel();

                if (this.chkSelectedOnly.Checked)
                {
                    LoadPage(0, syncGridSelection: false);
                }
                else
                {
                    this.dgvTable.ClearSelection();
                }
            }
            finally
            {
                _isSyncingSelection = false;
            }
        }

        private void HandleZoomToSelected()
        {
            if (_metadata == null || !_metadata.HasOid || _featureLayer == null) return;

            List<int> targetOids = GetSelectedOidsFromGrid();
            if (targetOids.Count == 0)
            {
                targetOids = _selectedOidsSorted;
            }

            if (targetOids.Count == 0)
            {
                MessageHelper.Info(this, AttributeTableService.NoSelectionPrompt, "Phóng tới đối tượng");
                return;
            }

            AttributeTableService.ZoomAndFlashOids(_featureLayer, targetOids, _mapControl, flash: true);
        }

        private void ShowEmptyOverlay(string message)
        {
            if (_lblEmptyOverlay == null) return;
            _lblEmptyOverlay.Text = message ?? string.Empty;
            _lblEmptyOverlay.Visible = true;
            _lblEmptyOverlay.BringToFront();
        }

        private void HideEmptyOverlay()
        {
            if (_lblEmptyOverlay == null) return;
            _lblEmptyOverlay.Visible = false;
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _isClosed = true;
            _selectionSyncTimer.Stop();
            _selectionSyncTimer.Dispose();
            base.OnFormClosed(e);
        }
    }
}
