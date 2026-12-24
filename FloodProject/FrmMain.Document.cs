using System;
using System.IO;
using System.Windows.Forms;
using ESRI.ArcGIS.Carto;
using FloodProject.Services;
using FloodProject.Utils;

namespace FloodProject
{
    /// <summary>
    /// Quản lý tài liệu bản đồ (.mxd), sự kiện thay đổi nội dung bản đồ và đồng bộ tab Bản đồ / Trang in (UC01 / NT-02).
    /// </summary>
    public partial class FrmMain
    {
        private const string MxdFilter = "Tài liệu bản đồ ArcMap (*.mxd)|*.mxd";

        private string _currentMxdPath; // Thư mục mặc định khi người dùng mở dialog
        private bool _isDirty;
        private bool _isLoadingDocument;
        private bool _lastTabWasLayout;
        private IActiveViewEvents_Event _activeViewEvents;

        public string CurrentMxdPath { get { return _currentMxdPath; } }
        public bool IsDocumentDirty { get { return _isDirty; } }

        /// <summary>Đánh dấu tài liệu bản đồ hiện tại có thay đổi chưa lưu.</summary>
        public void MarkDirty()
        {
            if (_isLoadingDocument || _isDirty) return;
            _isDirty = true;
            UpdateWindowTitle();
        }

        private void InitializeDocumentState()
        {
            _lastTabWasLayout = this.tabMain.SelectedTab == this.tpLayout;
            this.tabMain.SelectedIndexChanged += tabMain_SelectedIndexChanged;
            AttachMapEvents(this.axMapControl1.Map);
        }

        private void DisposeDocumentEvents()
        {
            this.tabMain.SelectedIndexChanged -= tabMain_SelectedIndexChanged;
            DetachMapEvents();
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
            if (_isLoadingDocument) return;
            MarkDirty();
            this.slMessage.Text = "Đã thay đổi thứ tự lớp";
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
            if (!ConfirmEndEditingIfActive("Bản đồ mới")) return;
            if (!ConfirmSaveIfDirty("Bản đồ mới")) return;

            _isLoadingDocument = true;
            try
            {
                // Gắn sự kiện mở bản đồ
                CloseAllAttributeTables();
                CloseAllQueryResults();
                ResetEditingForNewMap();
                ResetSurveyForNewMap();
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
                ResetCoordsDisplay();
                UpdateWindowTitle();
                UpdateDocumentStatus("Đã tạo bản đồ mới");
                UpdateScaleDisplay(force: true);
                RefreshQueryFormsLayerList();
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

            if (!ConfirmEndEditingIfActive("Mở tài liệu bản đồ")) return;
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

                CloseAllAttributeTables();
                CloseAllQueryResults();
                ResetEditingForNewMap();
                ResetSurveyForNewMap();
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
                ResetCoordsDisplay();
                UpdateWindowTitle();

                string fileName = Path.GetFileName(result.FilePath);
                string statusText = result.IsReadOnly
                    ? "Đã mở: " + fileName + " [Chỉ đọc]"
                    : "Đã mở: " + fileName;
                UpdateDocumentStatus(statusText);
                UpdateScaleDisplay(force: true);
                RefreshQueryFormsLayerList();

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
                    ClearSurveyModes();
                    ClearEditToolMode();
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
                if (!isLayout)
                {
                    UpdateUnitDisplay();
                    UpdateScaleDisplay(force: true);
                }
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
    }
}
