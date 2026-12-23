using System;
using System.Windows.Forms;
using ESRI.ArcGIS.Controls;
using ESRI.ArcGIS.esriSystem;
using FloodProject.Services;
using FloodProject.Utils;

namespace FloodProject
{
    /// <summary>
    /// Hiển thị tọa độ con trỏ, đơn vị bản đồ và đặt tỷ lệ bản đồ 1:n trên StatusStrip (UC02.2 / NT-04).
    /// </summary>
    public partial class FrmMain
    {
        private esriUnits _currentMapUnits = esriUnits.esriUnknownUnits;
        private bool _isUpdatingScaleText;
        private bool _isValidatingScale;
        private double _lastKnownScale;

        private void InitializeStatusDisplay()
        {
            ResetCoordsDisplay();
            this.txtScale.ToolTipText = "Nhập số nguyên dương n trong tỷ lệ 1:n rồi nhấn Enter (ví dụ: 25000)";

            this.axMapControl1.OnMouseMove += axMapControl1_OnMouseMove;
            this.axMapControl1.OnExtentUpdated += axMapControl1_OnExtentUpdated;
            this.axMapControl1.OnMapReplaced += axMapControl1_OnMapReplaced;
            this.txtScale.KeyDown += txtScale_KeyDown;
            this.txtScale.Leave += txtScale_Leave;

            UpdateUnitDisplay();
            UpdateScaleDisplay(force: true);
        }

        private void DisposeStatusDisplay()
        {
            this.axMapControl1.OnMouseMove -= axMapControl1_OnMouseMove;
            this.axMapControl1.OnExtentUpdated -= axMapControl1_OnExtentUpdated;
            this.axMapControl1.OnMapReplaced -= axMapControl1_OnMapReplaced;
            this.txtScale.KeyDown -= txtScale_KeyDown;
            this.txtScale.Leave -= txtScale_Leave;
        }

        private void ResetCoordsDisplay()
        {
            this.slCoords.Text = MapStatusService.EmptyCoordsText;
        }

        private void axMapControl1_OnMouseMove(object sender, IMapControlEvents2_OnMouseMoveEvent e)
        {
            if (this.tabMain.SelectedTab != this.tpMap) return;
            this.slCoords.Text = MapStatusService.FormatCoordinates(e.mapX, e.mapY, _currentMapUnits);
        }

        private void axMapControl1_OnExtentUpdated(object sender, IMapControlEvents2_OnExtentUpdatedEvent e)
        {
            if (_isLoadingDocument) return;
            UpdateScaleDisplay(force: false);
        }

        private void axMapControl1_OnMapReplaced(object sender, IMapControlEvents2_OnMapReplacedEvent e)
        {
            UpdateUnitDisplay();
            UpdateScaleDisplay(force: true);
        }

        private void txtScale_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                ApplyScaleFromInput();
            }
            else if (e.KeyCode == Keys.Escape)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                RestoreScaleText();
                this.axMapControl1.Focus();
            }
        }

        private void txtScale_Leave(object sender, EventArgs e)
        {
            if (_isUpdatingScaleText || _isValidatingScale) return;
            RestoreScaleText();
        }

        private void UpdateUnitDisplay()
        {
            _currentMapUnits = MapStatusService.GetMapUnits(this.axMapControl1);
            this.slUnit.Text = MapStatusService.FormatUnitLabel(_currentMapUnits);
        }

        private void UpdateScaleDisplay(bool force)
        {
            if (_isValidatingScale) return;
            if (!force && this.txtScale.Focused) return;

            double scale = MapStatusService.ReadCurrentScale(this.axMapControl1);
            if (MapStatusService.IsValidScale(scale))
            {
                _lastKnownScale = scale;
                SetScaleText(MapStatusService.FormatScale(scale));
            }
            else
            {
                _lastKnownScale = 0;
                if (force || this.axMapControl1.Map == null || this.axMapControl1.Map.LayerCount == 0)
                {
                    SetScaleText(string.Empty);
                }
            }
        }

        private void ApplyScaleFromInput()
        {
            if (_isValidatingScale) return;

            _isValidatingScale = true;
            try
            {
                int newScale;
                if (!MapStatusService.TryParsePositiveScale(this.txtScale.Text, out newScale))
                {
                    MessageHelper.Error(
                        this,
                        "Tỷ lệ bản đồ phải là số nguyên dương (ví dụ: 25000).",
                        "Đặt tỷ lệ bản đồ");
                    RestoreScaleAndFocus();
                    return;
                }

                if (this.tabMain.SelectedTab != this.tpMap)
                {
                    this.slMessage.Text = "Vui lòng chuyển sang tab Bản đồ để đặt tỷ lệ.";
                    RestoreScaleText();
                    return;
                }

                MapScaleResult result = MapStatusService.ApplyScale(
                    this.axMapControl1,
                    newScale,
                    _currentMapUnits);

                if (result.Success)
                {
                    _lastKnownScale = result.AppliedScale;
                    SetScaleText(MapStatusService.FormatScale(result.AppliedScale));
                    this.slMessage.Text = result.Message;
                    this.axMapControl1.Focus();
                    return;
                }

                if (result.IsWarning)
                {
                    MessageHelper.Warn(this, result.Message, "Đặt tỷ lệ bản đồ");
                }
                else
                {
                    MessageHelper.Error(this, result.Message, "Đặt tỷ lệ bản đồ");
                }

                if (result.FocusScaleInput)
                {
                    RestoreScaleAndFocus();
                }
                else
                {
                    RestoreScaleText();
                }
            }
            finally
            {
                _isValidatingScale = false;
            }
        }

        private void SetScaleText(string text)
        {
            _isUpdatingScaleText = true;
            try
            {
                this.txtScale.Text = text ?? string.Empty;
            }
            finally
            {
                _isUpdatingScaleText = false;
            }
        }

        private void RestoreScaleText()
        {
            SetScaleText(MapStatusService.IsValidScale(_lastKnownScale)
                ? MapStatusService.FormatScale(_lastKnownScale)
                : string.Empty);
        }

        private void RestoreScaleAndFocus()
        {
            RestoreScaleText();
            this.txtScale.Focus();
            this.txtScale.SelectAll();
        }
    }
}
