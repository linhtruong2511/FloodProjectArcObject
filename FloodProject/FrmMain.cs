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

        public FrmMain()
        {
            InitializeComponent();
            this.axTOCControl1.SetBuddyControl(this.axMapControl1);
            DemoInit();
            SetRole(Role.CanBoQuanLy);

            _lastTabWasLayout = this.tabMain.SelectedTab == this.tpLayout;
            this.tabMain.SelectedIndexChanged += tabMain_SelectedIndexChanged;
            this.FormClosing += FrmMain_FormClosing;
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
        }

        private void axTOCControl1_OnMouseDown(object sender, ESRI.ArcGIS.Controls.ITOCControlEvents_OnMouseDownEvent e)
        {
            if (e.button == 2)
            {
                this.ctxToc.Show(Cursor.Position);
            }
        }
    }
}
