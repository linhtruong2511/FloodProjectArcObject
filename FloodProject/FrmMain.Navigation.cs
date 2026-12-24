using System;
using System.Windows.Forms;
using ESRI.ArcGIS.Carto;
using ESRI.ArcGIS.Controls;
using FloodProject.Services;
using FloodProject.Utils;

namespace FloodProject
{
    /// <summary>
    /// Gắn sự kiện điều hướng bản đồ, lịch sử phạm vi, Space-Pan và menu chuột phải TOC (UC02.1 / NT-03).
    /// </summary>
    public partial class FrmMain
    {
        private MapNavigationService _navigationService;
        private MapSelectionService _selectionService;
        private bool _isSpacePanning;
        private IMessageFilter _spacePanFilter;

        private void InitializeNavigation()
        {
            _navigationService = new MapNavigationService(this.axMapControl1, this.axTOCControl1);
            _navigationService.ActiveModeChanged += (s, e) => UpdateNavigationModeUI();
            _navigationService.HistoryChanged += (s, e) => UpdateNavigationHistoryUI();

            _selectionService = new MapSelectionService(this.axMapControl1);
            _selectionService.ActiveModeChanged += (s, e) => UpdateSelectionModeUI();
            _selectionService.SelectionChanged += (s, e) =>
            {
                NotifyAttributeTablesSelectionChanged();
                NotifyQueryFormsSelectionChanged();
                NotifyGeometryOpsSelectionChanged();
                if (_editToolService != null && _editToolService.ActiveMode == MapEditToolMode.EditVertex)
                {
                    _editToolService.SyncVertexTarget(redraw: true);
                }
            };

            this.tbZoomIn.Click += (s, e) => ToggleNavigationMode(MapNavigationMode.ZoomIn);
            this.mnuZoomIn.Click += (s, e) => ToggleNavigationMode(MapNavigationMode.ZoomIn);
            this.tbZoomOut.Click += (s, e) => ToggleNavigationMode(MapNavigationMode.ZoomOut);
            this.mnuZoomOut.Click += (s, e) => ToggleNavigationMode(MapNavigationMode.ZoomOut);
            this.tbPan.Click += (s, e) => ToggleNavigationMode(MapNavigationMode.Pan);
            this.mnuPan.Click += (s, e) => ToggleNavigationMode(MapNavigationMode.Pan);

            this.tbSelectPoint.Click += (s, e) => ToggleSelectionMode(MapSelectionMode.Point);
            this.mnuSelectPoint.Click += (s, e) => ToggleSelectionMode(MapSelectionMode.Point);
            this.tbSelectRect.Click += (s, e) => ToggleSelectionMode(MapSelectionMode.Rectangle);
            this.mnuSelectRect.Click += (s, e) => ToggleSelectionMode(MapSelectionMode.Rectangle);
            this.tbSelectPolygon.Click += (s, e) => ToggleSelectionMode(MapSelectionMode.Polygon);
            this.mnuSelectPolygon.Click += (s, e) => ToggleSelectionMode(MapSelectionMode.Polygon);
            this.tbClearSelection.Click += (s, e) => HandleClearMapSelection();
            this.mnuClearSelection.Click += (s, e) => HandleClearMapSelection();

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

        private void DisposeNavigation()
        {
            if (_spacePanFilter != null)
            {
                Application.RemoveMessageFilter(_spacePanFilter);
                _spacePanFilter = null;
            }
            this.Deactivate -= FrmMain_Deactivate;
            if (_selectionService != null)
            {
                _selectionService.Dispose();
                _selectionService = null;
            }
            if (_navigationService != null)
            {
                _navigationService.Dispose();
                _navigationService = null;
            }
            this.axMapControl1.OnKeyDown -= axMapControl1_OnKeyDown;
            this.axMapControl1.OnKeyUp -= axMapControl1_OnKeyUp;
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

            if (_selectionService != null && mode != MapNavigationMode.None)
            {
                _selectionService.ClearMode();
            }
            if (mode != MapNavigationMode.None)
            {
                ClearSurveyModes();
                ClearEditToolMode();
            }

            _navigationService.ToggleMode(mode);
        }

        private void ToggleSelectionMode(MapSelectionMode mode)
        {
            if (_selectionService == null) return;
            if (!EnsureMapViewActiveForNavigation()) return;

            if (_navigationService != null && mode != MapSelectionMode.None)
            {
                _navigationService.ClearMode();
            }
            if (mode != MapSelectionMode.None)
            {
                ClearSurveyModes();
                ClearEditToolMode();
            }

            _selectionService.ToggleMode(mode);
        }

        private void HandleClearMapSelection()
        {
            if (_selectionService == null) return;
            _selectionService.ClearAllSelection();
            this.slMessage.Text = "Đã bỏ chọn tất cả đối tượng trên bản đồ";
        }

        private void UpdateSelectionModeUI()
        {
            MapSelectionMode mode = _selectionService != null
                ? _selectionService.ActiveMode
                : MapSelectionMode.None;

            bool isPoint = mode == MapSelectionMode.Point;
            bool isRect = mode == MapSelectionMode.Rectangle;
            bool isPolygon = mode == MapSelectionMode.Polygon;

            this.tbSelectPoint.Checked = isPoint;
            this.mnuSelectPoint.Checked = isPoint;
            this.tbSelectRect.Checked = isRect;
            this.mnuSelectRect.Checked = isRect;
            this.tbSelectPolygon.Checked = isPolygon;
            this.mnuSelectPolygon.Checked = isPolygon;

            if (mode != MapSelectionMode.None)
            {
                this.tbIdentify.Checked = false;
                this.tbSelectFeature.Checked = false;
            }

            switch (mode)
            {
                case MapSelectionMode.Point:
                    this.slMessage.Text = "Chọn theo điểm: nhấp lên đối tượng (giữ Shift để chọn thêm, Esc để tắt)";
                    break;
                case MapSelectionMode.Rectangle:
                    this.slMessage.Text = "Chọn theo hình chữ nhật: kéo khung trên bản đồ (giữ Shift để chọn thêm, Esc để tắt)";
                    break;
                case MapSelectionMode.Polygon:
                    this.slMessage.Text = "Chọn theo đa giác: vẽ đa giác, nhấp đúp để kết thúc (giữ Shift để chọn thêm, Esc để tắt)";
                    break;
            }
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

        private void axMapControl1_OnKeyDown(object sender, IMapControlEvents2_OnKeyDownEvent e)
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

        private void axMapControl1_OnKeyUp(object sender, IMapControlEvents2_OnKeyUpEvent e)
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
            if (_measureService != null && _measureService.IsSketching) return;
            if (_editToolService != null && _editToolService.IsSketching) return;

            _isSpacePanning = true;
            ClearSurveyModes();
            ClearEditToolMode();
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
            bool cancelled = false;

            if (TryCancelSurveyMode())
            {
                cancelled = true;
            }

            if (TryCancelEditToolMode())
            {
                cancelled = true;
            }

            if (_navigationService != null && _navigationService.ActiveMode != MapNavigationMode.None)
            {
                _navigationService.ClearMode();
                cancelled = true;
            }

            if (_selectionService != null && _selectionService.ActiveMode != MapSelectionMode.None)
            {
                _selectionService.ClearMode();
                this.slMessage.Text = "Sẵn sàng";
                cancelled = true;
            }

            return cancelled;
        }
    }
}
