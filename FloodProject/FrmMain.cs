using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using ESRI.ArcGIS.Carto;
using FloodProject.Forms;
using FloodProject.Services;
using FloodProject.Utils;

namespace FloodProject
{
    /// <summary>Vai trò người dùng (SRS: ACT-01, ACT-02). ACT-02 kế thừa toàn bộ chức năng ACT-01.</summary>
    public enum Role
    {
        ChuyenVienGIS,
        CanBoQuanLy
    }

    /// <summary>
    /// Cửa sổ chính. Giao diện nằm ở FrmMain.Designer.cs (sinh từ tools/uigen),
    /// điều hướng minh họa ở FrmMain.Demo.cs. Tệp này là phần viết tay.
    /// </summary>
    public partial class FrmMain : Form
    {
        private const string AppTitlePrefix = "Hệ thống GIS lựa chọn vị trí trạm cứu hộ lũ lụt";
        private const string MxdFilter = "Tài liệu bản đồ ArcMap (*.mxd)|*.mxd";

        private string _currentMxdPath; // Thư mục mặc định khi người dùng mở dialog
        private bool _isDirty;
        private bool _isLoadingDocument;
        private bool _lastTabWasLayout;
        private IActiveViewEvents_Event _activeViewEvents;
        private MapNavigationService _navigationService;
        private ILayer _contextTocLayer;
        private bool _isSpacePanning;
        private IMessageFilter _spacePanFilter;

        public FrmMain()
        {
            InitializeComponent();
            this.axTOCControl1.SetBuddyControl(this.axMapControl1);
            DemoInit();
            SetRole(Role.CanBoQuanLy);

            _lastTabWasLayout = this.tabMain.SelectedTab == this.tpLayout;
            this.tabMain.SelectedIndexChanged += tabMain_SelectedIndexChanged;
            this.FormClosing += FrmMain_FormClosing;
            InitializeNavigation();
            AttachMapEvents(this.axMapControl1.Map);
            UpdateWindowTitle();
            UpdateDocumentStatus("Sẵn sàng");
        }

        partial void DemoInit();

        public Role CurrentRole { get; private set; }
        public string CurrentMxdPath { get { return _currentMxdPath; } }
        public bool IsDocumentDirty { get { return _isDirty; } }

        /// <summary>Chuyển vai trò: ACT-01 không thấy menu Bài toán / Phân tích / Báo cáo (UC11 – UC17).</summary>
        public void SetRole(Role role)
        {
            CurrentRole = role;
            bool manager = role == Role.CanBoQuanLy;
            this.mnuProblem.Visible = manager;
            this.mnuAnalysis.Visible = manager;
            this.mnuReport.Visible = manager;
            this.mnuRoleGis.Checked = !manager;
            this.mnuRoleManager.Checked = manager;
            this.sdRole.Text = "Vai trò: " + (manager ? "Cán bộ quản lý" : "Chuyên viên GIS");
        }

        /// <summary>Đánh dấu tài liệu bản đồ hiện tại có thay đổi chưa lưu.</summary>
        public void MarkDirty()
        {
            if (_isLoadingDocument || _isDirty) return;
            _isDirty = true;
            UpdateWindowTitle();
        }

        private void AskEndEditing()
        {
            MessageHelper.Ask(this,
                "Còn thay đổi chưa lưu. Bạn có muốn lưu trước khi kết thúc phiên biên tập không?",
                "Kết thúc biên tập", MessageBoxButtons.YesNoCancel);
        }

        // ---- quản lý trạng thái tài liệu bản đồ (UC01 / NT-02) ----
        private void UpdateWindowTitle()
        {
            string docName = string.IsNullOrEmpty(_currentMxdPath)
                ? "Bản đồ mới"
                : Path.GetFileName(_currentMxdPath);
            this.Text = AppTitlePrefix + " – " + docName + (_isDirty ? " *" : "");
        }

        private void UpdateDocumentStatus(string message)
        {
            if (!string.IsNullOrEmpty(message))
            {
                this.slMessage.Text = message;
            }
            this.slCRS.Text = MapDocumentService.GetSpatialReferenceLabel(this.axMapControl1.Map);
        }

        /// <summary>
        /// Đăng ký sự kiện thay đổi nội dung
        /// </summary>
        /// <param name="map"></param>
        private void AttachMapEvents(IMap map)
        {
            DetachMapEvents();
            _activeViewEvents = map as IActiveViewEvents_Event;
            if (_activeViewEvents == null) return;

            _activeViewEvents.ItemAdded += OnMapItemChanged;
            _activeViewEvents.ItemDeleted += OnMapItemChanged;
            _activeViewEvents.ItemReordered += OnMapItemReordered;
            _activeViewEvents.ContentsChanged += OnMapContentsChanged;
        }

        /// <summary>
        /// Hủy đăng ký các sự kiện thay đổi nội dung
        /// </summary>
        private void DetachMapEvents()
        {
            if (_activeViewEvents == null) return;
            try
            {
                _activeViewEvents.ItemAdded -= OnMapItemChanged;
                _activeViewEvents.ItemDeleted -= OnMapItemChanged;
                _activeViewEvents.ItemReordered -= OnMapItemReordered;
                _activeViewEvents.ContentsChanged -= OnMapContentsChanged;
            }
            catch
            {
                // bỏ qua nếu đối tượng COM đã bị giải phóng
            }
            _activeViewEvents = null;
        }

        private void OnMapItemChanged(object item)
        {
            MarkDirty();
            UpdateDocumentStatus(null);
        }

        private void OnMapItemReordered(object item, int toIndex)
        {
            MarkDirty();
        }

        private void OnMapContentsChanged()
        {
            MarkDirty();
        }

        private bool ConfirmSaveIfDirty(string caption)
        {
            if (!_isDirty) return true;

            DialogResult answer = MessageHelper.Ask(
                this,
                "Bản đồ hiện tại có thay đổi chưa lưu. Bạn có muốn lưu không?",
                caption,
                MessageBoxButtons.YesNoCancel);

            if (answer == DialogResult.Cancel) return false;
            if (answer == DialogResult.No) return true;
            return SaveMxd(false);
        }

        /// <summary>UC01.1 – Tạo bản đồ mới.</summary>
        private void AskSaveBeforeNew()
        {
            if (!ConfirmSaveIfDirty("Bản đồ mới")) return;

            _isLoadingDocument = true;
            try
            {
                // Gắn sự kiện mở bản đồ
                DetachMapEvents();

                IMap newMap = MapDocumentService.CreateNewMap();
                IPageLayout newLayout = MapDocumentService.CreateNewPageLayout();

                this.axMapControl1.Map = newMap;
                this.axPageLayoutControl1.PageLayout = newLayout;

                this.tabMain.SelectedTab = this.tpMap;
                _lastTabWasLayout = false;

                this.axTOCControl1.SetBuddyControl(this.axMapControl1);
                if (this.axMapControl1.ActiveView != null)
                {
                    this.axMapControl1.ActiveView.Refresh();
                }
                this.axTOCControl1.Update();

                _currentMxdPath = null;
                _isDirty = false;
                if (_navigationService != null)
                {
                    _navigationService.ClearMode();
                    _navigationService.ResetHistory(captureCurrentExtent: false);
                }
                AttachMapEvents(this.axMapControl1.Map);
                UpdateWindowTitle();
                UpdateDocumentStatus("Đã tạo bản đồ mới");
            }
            catch (Exception ex)
            {
                MessageHelper.Error(this, "Không thể tạo bản đồ mới.\nChi tiết: " + ex.Message, "Bản đồ mới");
            }
            finally
            {
                _isLoadingDocument = false;
            }
        }

        /// <summary>UC01.2 – Mở tài liệu bản đồ (.mxd) có kiểm tra hợp lệ và phát hiện lớp mất nguồn.</summary>
        private void OpenMxdDialog()
        {
            string selectedPath;
            using (var dlg = new OpenFileDialog())
            {
                dlg.Title = "Mở tài liệu bản đồ";
                dlg.Filter = MxdFilter;
                dlg.CheckFileExists = true;
                dlg.Multiselect = false;
                if (!string.IsNullOrEmpty(_currentMxdPath))
                {
                    string dir = Path.GetDirectoryName(_currentMxdPath);
                    if (!string.IsNullOrEmpty(dir) && Directory.Exists(dir))
                    {
                        dlg.InitialDirectory = dir;
                    }
                }

                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                selectedPath = dlg.FileName;
            }

            string validationError;
            if (!MapDocumentService.ValidateMxd(selectedPath, out validationError))
            {
                MessageHelper.Error(this, validationError, "Mở tài liệu bản đồ");
                return;
            }

            if (!ConfirmSaveIfDirty("Mở tài liệu bản đồ")) return;

            Cursor previousCursor = this.Cursor;
            this.Cursor = Cursors.WaitCursor;
            _isLoadingDocument = true;
            try
            {
                MapDocumentOpenResult result = MapDocumentService.Open(selectedPath);
                if (!result.Success)
                {
                    MessageHelper.Error(this, result.ErrorMessage, "Mở tài liệu bản đồ");
                    return;
                }

                DetachMapEvents();

                this.axMapControl1.Map = result.Map;
                this.axPageLayoutControl1.PageLayout = result.PageLayout;

                bool isLayout = this.tabMain.SelectedTab == this.tpLayout;
                _lastTabWasLayout = isLayout;
                if (isLayout)
                {
                    this.axTOCControl1.SetBuddyControl(this.axPageLayoutControl1);
                    if (this.axPageLayoutControl1.ActiveView != null)
                    {
                        this.axPageLayoutControl1.ActiveView.Refresh();
                    }
                }
                else
                {
                    this.axTOCControl1.SetBuddyControl(this.axMapControl1);
                    if (this.axMapControl1.ActiveView != null)
                    {
                        this.axMapControl1.ActiveView.Refresh();
                    }
                }
                this.axTOCControl1.Update();

                _currentMxdPath = result.FilePath;
                _isDirty = false;
                if (_navigationService != null)
                {
                    _navigationService.ResetHistory(captureCurrentExtent: true);
                }
                AttachMapEvents(this.axMapControl1.Map);
                UpdateWindowTitle();

                string fileName = Path.GetFileName(result.FilePath);
                string statusText = result.IsReadOnly
                    ? "Đã mở: " + fileName + " [Chỉ đọc]"
                    : "Đã mở: " + fileName;
                UpdateDocumentStatus(statusText);

                if (result.BrokenLayers.Count > 0)
                {
                    string listText = string.Join("\n• ", result.BrokenLayers);
                    MessageHelper.Warn(
                        this,
                        "Tài liệu đã được mở nhưng có " + result.BrokenLayers.Count +
                        " lớp bị mất liên kết nguồn dữ liệu (được đánh dấu trên TOC):\n\n• " + listText,
                        "Cảnh báo lớp mất nguồn dữ liệu");
                }
            }
            catch (Exception ex)
            {
                MessageHelper.Error(this, "Không thể nạp tài liệu bản đồ.\nChi tiết: " + ex.Message, "Mở tài liệu bản đồ");
            }
            finally
            {
                _isLoadingDocument = false;
                this.Cursor = previousCursor;
            }
        }

        /// <summary>UC01.3 – Lưu và lưu thành tệp khác (.mxd).</summary>
        private bool SaveMxd(bool saveAs)
        {
            string targetPath = _currentMxdPath;
            bool performSaveAs = saveAs || string.IsNullOrEmpty(targetPath);

            if (performSaveAs)
            {
                using (var dlg = new SaveFileDialog())
                {
                    dlg.Title = saveAs ? "Lưu thành" : "Lưu tài liệu bản đồ";
                    dlg.Filter = MxdFilter;
                    dlg.DefaultExt = "mxd";
                    dlg.AddExtension = true;
                    dlg.OverwritePrompt = true;

                    if (!string.IsNullOrEmpty(_currentMxdPath))
                    {
                        string dir = Path.GetDirectoryName(_currentMxdPath);
                        if (!string.IsNullOrEmpty(dir) && Directory.Exists(dir))
                        {
                            dlg.InitialDirectory = dir;
                        }
                        dlg.FileName = Path.GetFileName(_currentMxdPath);
                    }

                    if (dlg.ShowDialog(this) != DialogResult.OK) return false;
                    targetPath = dlg.FileName;
                }
            }

            Cursor previousCursor = this.Cursor;
            this.Cursor = Cursors.WaitCursor;
            _isLoadingDocument = true;
            try
            {
                IMxdContents contents = PrepareMxdContentsForSave();
                MapDocumentSaveResult result = MapDocumentService.Save(
                    targetPath,
                    contents,
                    performSaveAs,
                    defaultRelativePaths: true);

                if (!result.Success)
                {
                    if (result.RequiresSaveAs && !performSaveAs)
                    {
                        this.Cursor = previousCursor;
                        _isLoadingDocument = false;
                        MessageHelper.Warn(this, result.ErrorMessage, "Lưu tài liệu bản đồ");
                        return SaveMxd(true);
                    }

                    MessageHelper.Error(this, result.ErrorMessage, saveAs ? "Lưu thành" : "Lưu tài liệu bản đồ");
                    return false;
                }

                _currentMxdPath = result.FilePath;
                _isDirty = false;
                UpdateWindowTitle();
                UpdateDocumentStatus("Đã lưu: " + Path.GetFileName(result.FilePath));
                return true;
            }
            catch (Exception ex)
            {
                MessageHelper.Error(this, "Không thể lưu tài liệu bản đồ.\nChi tiết: " + ex.Message,
                    saveAs ? "Lưu thành" : "Lưu tài liệu bản đồ");
                return false;
            }
            finally
            {
                _isLoadingDocument = false;
                this.Cursor = previousCursor;
            }
        }

        private IMxdContents PrepareMxdContentsForSave()
        {
            if (this.axPageLayoutControl1.PageLayout != null)
            {
                if (!_lastTabWasLayout && this.axMapControl1.Map != null)
                {
                    MapDocumentService.SyncMapToPageLayout(
                        this.axMapControl1.Map,
                        this.axPageLayoutControl1.PageLayout);
                }
                return this.axPageLayoutControl1.PageLayout as IMxdContents;
            }

            return this.axMapControl1.Map as IMxdContents;
        }

        private void tabMain_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isLoadingDocument) return;

            bool isLayout = this.tabMain.SelectedTab == this.tpLayout;
            if (isLayout == _lastTabWasLayout) return;

            _isLoadingDocument = true;
            try
            {
                if (isLayout)
                {
                    MapDocumentService.SyncMapToPageLayout(
                        this.axMapControl1.Map,
                        this.axPageLayoutControl1.PageLayout);
                    this.axTOCControl1.SetBuddyControl(this.axPageLayoutControl1);
                    if (this.axPageLayoutControl1.ActiveView != null)
                    {
                        this.axPageLayoutControl1.ActiveView.Refresh();
                    }
                }
                else
                {
                    DetachMapEvents();
                    MapDocumentService.SyncPageLayoutToMap(
                        this.axPageLayoutControl1.PageLayout,
                        this.axMapControl1.Map);
                    AttachMapEvents(this.axMapControl1.Map);
                    this.axTOCControl1.SetBuddyControl(this.axMapControl1);
                    if (this.axMapControl1.ActiveView != null)
                    {
                        this.axMapControl1.ActiveView.Refresh();
                    }
                }

                this.axTOCControl1.Update();
                _lastTabWasLayout = isLayout;
            }
            catch
            {
                // giữ nguyên hiển thị hiện tại nếu đồng bộ lỗi
            }
            finally
            {
                _isLoadingDocument = false;
            }
        }

        private void FrmMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing || e.CloseReason == CloseReason.ApplicationExitCall)
            {
                if (!ConfirmSaveIfDirty("Thoát ứng dụng"))
                {
                    e.Cancel = true;
                    return;
                }
            }
            DetachMapEvents();
            if (_spacePanFilter != null)
            {
                Application.RemoveMessageFilter(_spacePanFilter);
                _spacePanFilter = null;
            }
            this.Deactivate -= FrmMain_Deactivate;
            if (_navigationService != null)
            {
                _navigationService.Dispose();
                _navigationService = null;
            }
            this.axMapControl1.OnKeyDown -= axMapControl1_OnKeyDown;
            this.axMapControl1.OnKeyUp -= axMapControl1_OnKeyUp;
        }

        // ---- điều hướng bản đồ (UC02.1 / NT-03) ----
        private void InitializeNavigation()
        {
            _navigationService = new MapNavigationService(this.axMapControl1, this.axTOCControl1);
            _navigationService.ActiveModeChanged += (s, e) => UpdateNavigationModeUI();
            _navigationService.HistoryChanged += (s, e) => UpdateNavigationHistoryUI();

            this.tbZoomIn.Click += (s, e) => ToggleNavigationMode(MapNavigationMode.ZoomIn);
            this.mnuZoomIn.Click += (s, e) => ToggleNavigationMode(MapNavigationMode.ZoomIn);
            this.tbZoomOut.Click += (s, e) => ToggleNavigationMode(MapNavigationMode.ZoomOut);
            this.mnuZoomOut.Click += (s, e) => ToggleNavigationMode(MapNavigationMode.ZoomOut);
            this.tbPan.Click += (s, e) => ToggleNavigationMode(MapNavigationMode.Pan);
            this.mnuPan.Click += (s, e) => ToggleNavigationMode(MapNavigationMode.Pan);

            this.tbFullExtent.Click += (s, e) => HandleFullExtent();
            this.mnuFullExtent.Click += (s, e) => HandleFullExtent();

            this.tbZoomToLayer.Click += (s, e) => HandleZoomToSelectedLayer();
            this.mnuZoomToLayer.Click += (s, e) => HandleZoomToSelectedLayer();
            this.mnuTocZoomTo.Click += (s, e) => HandleZoomToContextLayer();

            this.tbBack.Click += (s, e) => HandleHistoryStep(isBack: true);
            this.mnuBack.Click += (s, e) => HandleHistoryStep(isBack: true);
            this.tbForward.Click += (s, e) => HandleHistoryStep(isBack: false);
            this.mnuForward.Click += (s, e) => HandleHistoryStep(isBack: false);

            this.axMapControl1.OnKeyDown += axMapControl1_OnKeyDown;
            this.axMapControl1.OnKeyUp += axMapControl1_OnKeyUp;
            this.Deactivate += FrmMain_Deactivate;

            _spacePanFilter = new SpacePanMessageFilter(this);
            Application.AddMessageFilter(_spacePanFilter);

            UpdateNavigationModeUI();
            UpdateNavigationHistoryUI();
        }

        private bool EnsureMapViewActiveForNavigation()
        {
            if (this.tabMain.SelectedTab == this.tpMap) return true;

            this.slMessage.Text = "Vui lòng chuyển sang tab Bản đồ để sử dụng chức năng điều hướng.";
            UpdateNavigationModeUI(updateStatusMessage: false);
            return false;
        }

        private void ToggleNavigationMode(MapNavigationMode mode)
        {
            if (_navigationService == null) return;
            if (!EnsureMapViewActiveForNavigation()) return;

            _navigationService.ToggleMode(mode);
        }

        private void HandleFullExtent()
        {
            if (_navigationService == null) return;
            if (!EnsureMapViewActiveForNavigation()) return;

            MapNavigationResult result = _navigationService.ZoomToFullExtent();
            ShowNavigationResult(result, showPopupOnWarning: false);
        }

        private void HandleZoomToSelectedLayer()
        {
            if (_navigationService == null) return;
            if (!EnsureMapViewActiveForNavigation()) return;

            MapNavigationResult result = _navigationService.ZoomToSelectedLayer();
            ShowNavigationResult(result, showPopupOnWarning: true);
        }

        private void HandleZoomToContextLayer()
        {
            if (_navigationService == null) return;
            if (!EnsureMapViewActiveForNavigation()) return;

            MapNavigationResult result = _contextTocLayer != null
                ? _navigationService.ZoomToLayer(_contextTocLayer)
                : _navigationService.ZoomToSelectedLayer();
            ShowNavigationResult(result, showPopupOnWarning: true);
        }

        private void HandleHistoryStep(bool isBack)
        {
            if (_navigationService == null) return;
            if (!EnsureMapViewActiveForNavigation()) return;

            bool moved = isBack ? _navigationService.GoBack() : _navigationService.GoForward();
            if (moved)
            {
                this.slMessage.Text = isBack ? "Đã quay lại phạm vi trước" : "Đã tiến tới phạm vi sau";
            }
        }

        private void ShowNavigationResult(MapNavigationResult result, bool showPopupOnWarning)
        {
            if (result == null) return;

            if (result.Success)
            {
                if (!string.IsNullOrEmpty(result.Message))
                {
                    this.slMessage.Text = result.Message;
                }
                return;
            }

            if (result.IsWarning)
            {
                this.slMessage.Text = result.Message;
                if (showPopupOnWarning)
                {
                    MessageHelper.Info(this, result.Message);
                }
            }
            else
            {
                MessageHelper.Error(this, result.Message, "Điều hướng bản đồ");
            }
        }

        private void UpdateNavigationModeUI(bool updateStatusMessage = true)
        {
            MapNavigationMode mode = _navigationService != null
                ? _navigationService.ActiveMode
                : MapNavigationMode.None;

            bool isZoomIn = mode == MapNavigationMode.ZoomIn;
            bool isZoomOut = mode == MapNavigationMode.ZoomOut;
            bool isPan = mode == MapNavigationMode.Pan;

            this.tbZoomIn.Checked = isZoomIn;
            this.mnuZoomIn.Checked = isZoomIn;
            this.tbZoomOut.Checked = isZoomOut;
            this.mnuZoomOut.Checked = isZoomOut;
            this.tbPan.Checked = isPan;
            this.mnuPan.Checked = isPan;

            if (mode != MapNavigationMode.None)
            {
                this.tbIdentify.Checked = false;
                this.tbSelectFeature.Checked = false;
            }

            if (!updateStatusMessage) return;

            switch (mode)
            {
                case MapNavigationMode.ZoomIn:
                    this.slMessage.Text = "Phóng to: nhấp chuột hoặc kéo khung chữ nhật trên bản đồ (Esc để tắt)";
                    break;
                case MapNavigationMode.ZoomOut:
                    this.slMessage.Text = "Thu nhỏ: nhấp chuột hoặc kéo khung chữ nhật trên bản đồ (Esc để tắt)";
                    break;
                case MapNavigationMode.Pan:
                    this.slMessage.Text = "Dịch chuyển: giữ và kéo chuột trên bản đồ (Esc để tắt)";
                    break;
                default:
                    this.slMessage.Text = "Sẵn sàng";
                    break;
            }
        }

        private void UpdateNavigationHistoryUI()
        {
            bool canBack = _navigationService != null && _navigationService.CanGoBack;
            bool canForward = _navigationService != null && _navigationService.CanGoForward;

            this.tbBack.Enabled = canBack;
            this.mnuBack.Enabled = canBack;
            this.tbForward.Enabled = canForward;
            this.mnuForward.Enabled = canForward;
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape && TryCancelNavigationMode())
            {
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void axMapControl1_OnKeyDown(object sender, ESRI.ArcGIS.Controls.IMapControlEvents2_OnKeyDownEvent e)
        {
            if (e.keyCode == (int)Keys.Escape)
            {
                _isSpacePanning = false;
                TryCancelNavigationMode();
            }
            else if (e.keyCode == (int)Keys.Space)
            {
                BeginSpacePan();
            }
        }

        private void axMapControl1_OnKeyUp(object sender, ESRI.ArcGIS.Controls.IMapControlEvents2_OnKeyUpEvent e)
        {
            if (e.keyCode == (int)Keys.Space)
            {
                EndSpacePan();
            }
        }

        private void FrmMain_Deactivate(object sender, EventArgs e)
        {
            EndSpacePan();
        }

        private void BeginSpacePan()
        {
            if (_isSpacePanning || _navigationService == null) return;
            if (this.tabMain.SelectedTab != this.tpMap) return;
            if (Form.ActiveForm != this) return;
            if (IsTextInputFocused()) return;

            _isSpacePanning = true;
            _navigationService.SetMode(MapNavigationMode.Pan);
        }

        private void EndSpacePan()
        {
            if (!_isSpacePanning) return;
            _isSpacePanning = false;

            if (_navigationService != null && _navigationService.ActiveMode == MapNavigationMode.Pan)
            {
                _navigationService.ClearMode();
            }
        }

        private bool IsTextInputFocused()
        {
            if (this.txtScale.Focused) return true;

            Control current = this.ActiveControl;
            while (current is ContainerControl container && container.ActiveControl != null)
            {
                current = container.ActiveControl;
            }

            if (current is TextBoxBase) return true;
            var combo = current as ComboBox;
            return combo != null && combo.DropDownStyle != ComboBoxStyle.DropDownList;
        }

        private sealed class SpacePanMessageFilter : IMessageFilter
        {
            private const int WM_KEYDOWN = 0x0100;
            private const int WM_KEYUP = 0x0101;
            private const int VK_SPACE = 0x20;

            private readonly FrmMain _owner;

            public SpacePanMessageFilter(FrmMain owner)
            {
                _owner = owner;
            }

            public bool PreFilterMessage(ref Message m)
            {
                if (m.WParam.ToInt32() != VK_SPACE) return false;

                if (m.Msg == WM_KEYDOWN)
                {
                    if (!_owner._isSpacePanning && _owner.IsTextInputFocused()) return false;
                    if (Form.ActiveForm != _owner || _owner.tabMain.SelectedTab != _owner.tpMap) return false;

                    _owner.BeginSpacePan();
                    return true;
                }

                if (m.Msg == WM_KEYUP && _owner._isSpacePanning)
                {
                    _owner.EndSpacePan();
                    return true;
                }

                return false;
            }
        }

        private bool TryCancelNavigationMode()
        {
            _isSpacePanning = false;
            if (_navigationService == null || _navigationService.ActiveMode == MapNavigationMode.None)
            {
                return false;
            }

            _navigationService.ClearMode();
            return true;
        }

        private void axTOCControl1_OnMouseDown(object sender, ESRI.ArcGIS.Controls.ITOCControlEvents_OnMouseDownEvent e)
        {
            if (e.button == 2)
            {
                _contextTocLayer = _navigationService != null
                    ? _navigationService.HitTestLayer(e.x, e.y)
                    : null;
                this.ctxToc.Show(Cursor.Position);
            }
        }
    }
}
