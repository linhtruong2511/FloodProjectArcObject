using System;
using System.IO;
using System.Windows.Forms;
using ESRI.ArcGIS.Geometry;
using FloodProject.Forms;
using FloodProject.Services;
using FloodProject.Utils;
using Path = System.IO.Path;

namespace FloodProject
{
    /// <summary>
    /// Quản lý thêm lớp dữ liệu Vector / Raster và cảnh báo hệ tọa độ (UC03.1 / NT-06, NT-07, NT-12).
    /// </summary>
    public partial class FrmMain
    {
        private string _lastDataDirectory;
        private bool _suppressCrsWarning;

        private void InitializeLayers()
        {
            this.mnuAddVector.Click += (s, e) => OpenAddDataDialog(isRaster: false);
            this.tbAddVector.Click += (s, e) => OpenAddDataDialog(isRaster: false);
            this.mnuAddRaster.Click += (s, e) => OpenAddDataDialog(isRaster: true);
            this.tbAddRaster.Click += (s, e) => OpenAddDataDialog(isRaster: true);
        }

        private void OpenAddDataDialog(bool isRaster)
        {
            string initialDir = _lastDataDirectory;
            if (string.IsNullOrEmpty(initialDir) && !string.IsNullOrEmpty(_currentMxdPath))
            {
                string mxdDir = Path.GetDirectoryName(_currentMxdPath);
                if (!string.IsNullOrEmpty(mxdDir) && Directory.Exists(mxdDir))
                {
                    initialDir = mxdDir;
                }
            }

            LayerAddResult addResult = null;
            using (var dlg = FrmAddData.Create(isRaster, initialDir))
            {
                if (dlg.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                if (!string.IsNullOrEmpty(dlg.LastDirectory))
                {
                    _lastDataDirectory = dlg.LastDirectory;
                }

                if (dlg.SelectedLayers == null || dlg.SelectedLayers.Count == 0)
                {
                    return;
                }

                Cursor previousCursor = this.Cursor;
                this.Cursor = Cursors.WaitCursor;
                try
                {
                    addResult = LayerDataService.AddLayersToMap(this.axMapControl1.Map, dlg.SelectedLayers);

                    if (addResult.AddedLayers.Count > 0)
                    {
                        if (addResult.FirstLayerAdded)
                        {
                            TryZoomToInitialFullExtent();
                            if (_navigationService != null)
                            {
                                _navigationService.ResetHistory(captureCurrentExtent: true);
                            }
                        }

                        if (_lastTabWasLayout && this.axPageLayoutControl1.PageLayout != null)
                        {
                            MapDocumentService.SyncMapToPageLayout(
                                this.axMapControl1.Map,
                                this.axPageLayoutControl1.PageLayout);
                            if (this.axPageLayoutControl1.ActiveView != null)
                            {
                                this.axPageLayoutControl1.ActiveView.Refresh();
                            }
                        }
                        else if (this.axMapControl1.ActiveView != null)
                        {
                            this.axMapControl1.ActiveView.Refresh();
                        }

                        this.axTOCControl1.Update();
                        MarkDirty();

                        string statusMsg = addResult.AddedLayers.Count == 1
                            ? "Đã thêm lớp: " + addResult.AddedNames[0]
                            : "Đã thêm " + addResult.AddedLayers.Count + " lớp dữ liệu";
                        UpdateDocumentStatus(statusMsg);
                        UpdateScaleDisplay(force: true);
                        RefreshQueryFormsLayerList();
                    }
                }
                catch (Exception ex)
                {
                    MessageHelper.Error(
                        this,
                        "Không thể thêm lớp dữ liệu vào bản đồ.\nChi tiết: " + ex.Message,
                        isRaster ? "Thêm dữ liệu Raster" : "Thêm dữ liệu Vector");
                    return;
                }
                finally
                {
                    this.Cursor = previousCursor;
                }
            }

            if (addResult == null) return;

            if (addResult.FailedLayers.Count > 0)
            {
                string failedList = string.Join("\n• ", addResult.FailedLayers);
                string caption = isRaster ? "Thêm dữ liệu Raster" : "Thêm dữ liệu Vector";
                string prefix = addResult.AddedLayers.Count > 0
                    ? "Đã thêm " + addResult.AddedLayers.Count + " lớp, nhưng không thể thêm các lớp sau:\n\n• "
                    : "Không thể thêm lớp dữ liệu:\n\n• ";
                MessageHelper.Error(this, prefix + failedList, caption);
            }

            if (addResult.CrsMismatches.Count > 0 && !_suppressCrsWarning)
            {
                using (var warningForm = new FrmCrsWarning(addResult.CrsMismatches))
                {
                    warningForm.ShowDialog(this);
                    if (warningForm.DontRemindInSession)
                    {
                        _suppressCrsWarning = true;
                    }
                }
            }
        }

        private void TryZoomToInitialFullExtent()
        {
            try
            {
                IEnvelope fullExtent = this.axMapControl1.FullExtent;
                if (fullExtent == null || fullExtent.IsEmpty) return;

                if (!ArcComHelper.IsFinite(fullExtent.Width) || !ArcComHelper.IsFinite(fullExtent.Height))
                {
                    return;
                }

                if (fullExtent.Width <= 0 && fullExtent.Height <= 0)
                {
                    return;
                }

                this.axMapControl1.Extent = fullExtent;
            }
            catch
            {
                // giữ nguyên phạm vi hiện tại nếu không tính được toàn cảnh ban đầu
            }
        }
    }
}
