using System;
using System.Windows.Forms;
using ESRI.ArcGIS.Carto;
using FloodProject.Forms;
using FloodProject.Services;

namespace FloodProject
{
    /// <summary>
    /// Quản lý các công cụ khảo sát và đo đạc trên bản đồ (UC08):
    /// Xem thông tin đối tượng (Identify / NT-20), vẽ đồ họa đánh dấu tạm thời (NT-21)
    /// và đo khoảng cách, diện tích (NT-22).
    /// </summary>
    public partial class FrmMain
    {
        private IdentifyService _identifyService;
        private DrawGraphicsService _drawGraphicsService;
        private MeasureService _measureService;

        private FrmIdentify _identifyForm;
        private FrmDrawGraphics _drawGraphicsForm;
        private FrmMeasure _measureForm;

        private void InitializeSurvey()
        {
            _identifyService = new IdentifyService(this.axMapControl1, this.axTOCControl1);
            _identifyService.ActiveChanged += (s, e) => UpdateSurveyModeUI();
            _identifyService.MapClicked += IdentifyService_MapClicked;

            _drawGraphicsService = new DrawGraphicsService(this.axMapControl1);
            _drawGraphicsService.ActiveChanged += (s, e) => UpdateSurveyModeUI();

            _measureService = new MeasureService(this.axMapControl1);
            _measureService.ActiveChanged += (s, e) => UpdateSurveyModeUI();

            this.mnuIdentify.Click += (s, e) => ToggleIdentifyTool();
            this.tbIdentify.Click += (s, e) => ToggleIdentifyTool();

            this.mnuDrawGraphics.Click += (s, e) => OpenDrawGraphicsTool();
            this.tbDrawGraphics.Click += (s, e) => OpenDrawGraphicsTool();

            this.mnuMeasure.Click += (s, e) => OpenMeasureTool();
            this.tbMeasure.Click += (s, e) => OpenMeasureTool();

            UpdateSurveyModeUI(updateStatusMessage: false);
        }

        private void DisposeSurvey()
        {
            CloseFormSafe(ref _identifyForm);
            CloseFormSafe(ref _drawGraphicsForm);
            CloseFormSafe(ref _measureForm);

            if (_measureService != null)
            {
                _measureService.Dispose();
                _measureService = null;
            }
            if (_drawGraphicsService != null)
            {
                _drawGraphicsService.Dispose();
                _drawGraphicsService = null;
            }
            if (_identifyService != null)
            {
                _identifyService.MapClicked -= IdentifyService_MapClicked;
                _identifyService.Dispose();
                _identifyService = null;
            }
        }

        private void ClearSurveyModes()
        {
            if (_identifyService != null && _identifyService.IsActive)
            {
                _identifyService.ClearMode();
            }
            if (_drawGraphicsService != null && _drawGraphicsService.IsActive)
            {
                _drawGraphicsService.ClearMode();
            }
            if (_measureService != null && _measureService.IsActive)
            {
                _measureService.ClearMode();
            }
        }

        private bool TryCancelSurveyMode()
        {
            if (_measureService != null && _measureService.IsSketching)
            {
                _measureService.CancelCurrentSketch();
                this.slMessage.Text = "Đã hủy đường đo hiện tại. Nhấp để đo lại hoặc nhấn Esc để tắt công cụ.";
                return true;
            }

            bool cancelled = false;
            if (_measureService != null && _measureService.IsActive)
            {
                _measureService.ClearMode();
                cancelled = true;
            }
            if (_drawGraphicsService != null && _drawGraphicsService.IsActive)
            {
                _drawGraphicsService.ClearMode();
                cancelled = true;
            }
            if (_identifyService != null && _identifyService.IsActive)
            {
                _identifyService.ClearMode();
                cancelled = true;
            }

            if (cancelled)
            {
                this.slMessage.Text = "Sẵn sàng";
            }
            return cancelled;
        }

        private void ResetSurveyForNewMap()
        {
            ClearSurveyModes();
            if (_identifyForm != null && !_identifyForm.IsDisposed)
            {
                _identifyForm.ClearResults();
            }
            if (_drawGraphicsService != null)
            {
                _drawGraphicsService.ResetForNewMap();
            }
            if (_measureService != null)
            {
                _measureService.ResetForNewMap();
            }
        }

        private void NotifySurveyLayerRemoved(ILayer layer)
        {
            if (_identifyForm != null && !_identifyForm.IsDisposed)
            {
                _identifyForm.NotifyLayerRemoved(layer);
            }
        }

        private void ToggleIdentifyTool()
        {
            if (_identifyService == null) return;
            if (!EnsureMapViewActiveForNavigation())
            {
                UpdateSurveyModeUI(updateStatusMessage: false);
                return;
            }

            bool willActivate = !_identifyService.IsActive;
            if (willActivate)
            {
                DeactivateOtherInteractiveModesForSurvey();
                _identifyService.SetActive(true);
                EnsureIdentifyFormVisible();
            }
            else
            {
                _identifyService.SetActive(false);
            }
        }

        private void OpenDrawGraphicsTool()
        {
            if (_drawGraphicsService == null) return;
            if (!EnsureMapViewActiveForNavigation())
            {
                UpdateSurveyModeUI(updateStatusMessage: false);
                return;
            }

            DeactivateOtherInteractiveModesForSurvey();
            _drawGraphicsService.SetActive(true);

            if (_drawGraphicsForm == null || _drawGraphicsForm.IsDisposed)
            {
                _drawGraphicsForm = new FrmDrawGraphics(_drawGraphicsService);
                _drawGraphicsForm.FormClosed += (s, e) =>
                {
                    _drawGraphicsForm = null;
                    if (_drawGraphicsService != null && _drawGraphicsService.IsActive)
                    {
                        _drawGraphicsService.ClearMode();
                    }
                };
                _drawGraphicsForm.Show(this);
            }
            else
            {
                BringWindowToFront(_drawGraphicsForm);
            }
        }

        private void OpenMeasureTool()
        {
            if (_measureService == null) return;
            if (!EnsureMapViewActiveForNavigation())
            {
                UpdateSurveyModeUI(updateStatusMessage: false);
                return;
            }

            DeactivateOtherInteractiveModesForSurvey();
            _measureService.SetActive(true);

            if (_measureForm == null || _measureForm.IsDisposed)
            {
                _measureForm = new FrmMeasure(_measureService);
                _measureForm.FormClosed += (s, e) =>
                {
                    _measureForm = null;
                    if (_measureService != null)
                    {
                        _measureService.ClearMode();
                        _measureService.ClearMeasurement();
                    }
                };
                _measureForm.Show(this);
            }
            else
            {
                BringWindowToFront(_measureForm);
            }
        }

        private void DeactivateOtherInteractiveModesForSurvey()
        {
            if (_navigationService != null && _navigationService.ActiveMode != MapNavigationMode.None)
            {
                _navigationService.ClearMode();
            }
            if (_selectionService != null && _selectionService.ActiveMode != MapSelectionMode.None)
            {
                _selectionService.ClearMode();
            }
            ClearEditToolMode();
            ClearSurveyModes();
        }

        private void EnsureIdentifyFormVisible()
        {
            if (_identifyForm == null || _identifyForm.IsDisposed)
            {
                _identifyForm = new FrmIdentify(_identifyService);
                _identifyForm.FormClosed += (s, e) =>
                {
                    _identifyForm = null;
                    if (_identifyService != null && _identifyService.IsActive)
                    {
                        _identifyService.ClearMode();
                    }
                };
                _identifyForm.Show(this);
            }
            else if (!_identifyForm.Visible)
            {
                _identifyForm.Show(this);
            }
            else
            {
                BringWindowToFront(_identifyForm);
            }
        }

        private void IdentifyService_MapClicked(object sender, IdentifyClickEventArgs e)
        {
            if (_identifyService == null || e == null) return;

            EnsureIdentifyFormVisible();
            IdentifyScope scope = _identifyForm.SelectedScope;
            IdentifyResult result = _identifyService.IdentifyAt(e.ScreenX, e.ScreenY, e.MapX, e.MapY, scope);
            _identifyForm.ShowIdentifyResult(result);

            if (!string.IsNullOrWhiteSpace(result.StatusMessage))
            {
                this.slMessage.Text = "Identify: " + result.StatusMessage;
            }
        }

        private void UpdateSurveyModeUI(bool updateStatusMessage = true)
        {
            bool isIdentify = _identifyService != null && _identifyService.IsActive;
            bool isDraw = _drawGraphicsService != null && _drawGraphicsService.IsActive;
            bool isMeasure = _measureService != null && _measureService.IsActive;

            this.tbIdentify.Checked = isIdentify;
            this.mnuIdentify.Checked = isIdentify;
            this.tbDrawGraphics.Checked = isDraw;
            this.mnuDrawGraphics.Checked = isDraw;
            this.tbMeasure.Checked = isMeasure;
            this.mnuMeasure.Checked = isMeasure;

            if (!updateStatusMessage) return;

            if (isIdentify)
            {
                this.slMessage.Text = "Xem thông tin đối tượng: nhấp chuột lên bản đồ (Esc để tắt)";
            }
            else if (isDraw)
            {
                this.slMessage.Text = "Vẽ đồ họa tạm thời: nhấp hoặc kéo trên bản đồ để vẽ đánh dấu (Esc để tắt)";
            }
            else if (isMeasure)
            {
                this.slMessage.Text = "Đo đạc: nhấp các điểm trên bản đồ; nhấp đúp để kết thúc (Esc để hủy)";
            }
            else if ((_navigationService == null || _navigationService.ActiveMode == MapNavigationMode.None) &&
                     (_selectionService == null || _selectionService.ActiveMode == MapSelectionMode.None))
            {
                this.slMessage.Text = "Sẵn sàng";
            }
        }
    }
}
