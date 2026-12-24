using System;
using System.Globalization;
using System.Windows.Forms;
using ESRI.ArcGIS.Carto;
using ESRI.ArcGIS.Controls;
using FloodProject.Forms;
using FloodProject.Services;
using FloodProject.Utils;

namespace FloodProject
{
    /// <summary>
    /// Quản lý lớp trên TOC (UC03.2 / NT-08), xem thông tin lớp (UC03.3 / NT-12),
    /// thiết lập ký hiệu lớp vector (UC04.1 / NT-09), ghi nhãn đối tượng (UC04.2 / NT-10)
    /// và hiển thị lớp raster (UC04.3 / NT-11):
    /// bật/tắt hiển thị, đổi tên, gỡ lớp khỏi bản đồ, thiết lập tỷ lệ hiển thị,
    /// kéo thả đổi thứ tự lớp, sửa nhãn trực tiếp trên TOC, menu ngữ cảnh chuột phải,
    /// hiển thị thuộc tính chi tiết, cấu hình renderer vector/raster và nhãn lớp vector.
    /// </summary>
    public partial class FrmMain
    {
        private ILayer _contextTocLayer;
        private readonly System.Collections.Generic.List<FrmAttributeTable> _openAttributeTables =
            new System.Collections.Generic.List<FrmAttributeTable>();

        private void InitializeToc()
        {
            // Bật kéo thả đổi thứ tự lớp trực tiếp trên TOC và cho phép đổi tên trực tiếp có kiểm tra hợp lệ.
            this.axTOCControl1.EnableLayerDragDrop = true;
            this.axTOCControl1.LabelEdit = esriTOCControlEdit.esriTOCControlAutomatic;

            // Tự quản lý trạng thái Checked của menu Bật/tắt để luôn khớp với trạng thái thật của lớp.
            this.mnuTocToggleVis.CheckOnClick = false;

            this.mnuTocToggleVis.Click += (s, e) => HandleToggleContextLayerVisibility();
            this.mnuTocRename.Click += (s, e) => HandleRenameContextLayer();
            this.mnuTocRemove.Click += (s, e) => HandleRemoveContextLayer();
            this.mnuTocScale.Click += (s, e) => HandleSetContextLayerScale();
            this.mnuTocSymbologyV.Click += (s, e) => HandleVectorSymbology();
            this.mnuTocLabels.Click += (s, e) => HandleLayerLabels();
            this.mnuTocAttrTable.Click += (s, e) => HandleOpenAttributeTable();
            this.mnuTocSymbologyR.Click += (s, e) => HandleRasterSymbology();
            this.mnuTocPropsV.Click += (s, e) => HandleShowContextLayerInfo();
            this.mnuTocPropsR.Click += (s, e) => HandleShowContextLayerInfo();

            this.axTOCControl1.OnMouseDown += axTOCControl1_OnMouseDown;
            this.axTOCControl1.OnBeginLabelEdit += axTOCControl1_OnBeginLabelEdit;
            this.axTOCControl1.OnEndLabelEdit += axTOCControl1_OnEndLabelEdit;
            this.axTOCControl1.OnKeyDown += axTOCControl1_OnKeyDown;
        }

        private void DisposeToc()
        {
            CloseAllAttributeTables();
            this.axTOCControl1.OnMouseDown -= axTOCControl1_OnMouseDown;
            this.axTOCControl1.OnBeginLabelEdit -= axTOCControl1_OnBeginLabelEdit;
            this.axTOCControl1.OnEndLabelEdit -= axTOCControl1_OnEndLabelEdit;
            this.axTOCControl1.OnKeyDown -= axTOCControl1_OnKeyDown;
            _contextTocLayer = null;
        }

        private IMap GetActiveMap()
        {
            if (_lastTabWasLayout && this.axPageLayoutControl1.PageLayout != null)
            {
                IActiveView layoutView = this.axPageLayoutControl1.ActiveView;
                if (layoutView != null && layoutView.FocusMap != null)
                {
                    return layoutView.FocusMap;
                }
            }

            return this.axMapControl1.Map;
        }

        private IActiveView GetActiveView()
        {
            if (_lastTabWasLayout && this.axPageLayoutControl1.PageLayout != null)
            {
                return this.axPageLayoutControl1.ActiveView;
            }

            return this.axMapControl1.ActiveView;
        }

        private ILayer ResolveContextOrSelectedLayer()
        {
            return _contextTocLayer ?? TocLayerService.GetSelectedLayer(this.axTOCControl1);
        }

        private void ConfigureTocContextMenu(ILayer layer)
        {
            bool isFeature = TocLayerService.IsFeatureLayer(layer);
            bool isRaster = TocLayerService.IsRasterLayer(layer);
            bool isGroup = TocLayerService.IsGroupLayer(layer);
            bool isValid = TocLayerService.IsLayerValidSafe(layer);

            this.mnuTocToggleVis.Checked = TocLayerService.GetLayerVisibility(layer);
            this.mnuTocRename.Enabled = true;
            this.mnuTocRemove.Enabled = true;
            this.mnuTocScale.Enabled = true;
            this.mnuTocZoomTo.Enabled = isGroup || isValid;

            this.mnuTocSymbologyV.Visible = isFeature;
            this.mnuTocSymbologyV.Enabled = isFeature && isValid;
            this.mnuTocLabels.Visible = isFeature;
            this.mnuTocLabels.Enabled = isFeature && isValid;
            this.mnuTocAttrTable.Visible = isFeature;
            this.mnuTocAttrTable.Enabled = isFeature && isValid;
            this.mnuTocSymbologyR.Visible = isRaster;
            this.mnuTocSymbologyR.Enabled = isRaster && isValid;
            this.mnuTocPropsV.Visible = isFeature;
            this.mnuTocPropsR.Visible = isRaster;

            this.toolStripSeparator24.Visible = isFeature || isRaster;
            this.toolStripSeparator25.Visible = isFeature;
            this.toolStripSeparator26.Visible = isFeature || isRaster;
        }

        private void HandleToggleContextLayerVisibility()
        {
            ILayer layer = ResolveContextOrSelectedLayer();
            if (layer == null)
            {
                MessageHelper.Info(this, MapNavigationService.SelectLayerPrompt);
                return;
            }

            bool newVisible;
            string errorMessage;
            if (!TocLayerService.ToggleVisibility(layer, out newVisible, out errorMessage))
            {
                MessageHelper.Error(this, errorMessage, "Bật / tắt lớp");
                return;
            }

            string layerName = TocLayerService.GetLayerDisplayName(layer);
            RefreshAfterTocLayerChange(redrawMap: true, updateStatusDetails: false);
            MarkDirty();
            this.slMessage.Text = (newVisible ? "Đã bật hiển thị lớp: " : "Đã tắt hiển thị lớp: ") + layerName;
        }

        private void HandleRenameContextLayer()
        {
            RenameTocLayer(ResolveContextOrSelectedLayer());
        }

        private void RenameTocLayer(ILayer layer)
        {
            if (layer == null)
            {
                MessageHelper.Info(this, MapNavigationService.SelectLayerPrompt);
                return;
            }

            string currentName = TocLayerService.GetLayerDisplayName(layer);
            using (var dlg = new FrmRenameLayer(currentName))
            {
                if (dlg.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                bool changed;
                string errorMessage;
                if (!TocLayerService.RenameLayer(layer, dlg.NewLayerName, out changed, out errorMessage))
                {
                    MessageHelper.Error(this, errorMessage, "Đổi tên lớp");
                    return;
                }

                if (!changed) return;

                RefreshAttributeTableTitleForLayer(layer);
                RefreshQueryFormsLayerList();
                RefreshEditingTargetLayerNames();
                RefreshAfterTocLayerChange(redrawMap: false, updateStatusDetails: false);
                MarkDirty();
                this.slMessage.Text = "Đã đổi tên lớp thành: " + dlg.NewLayerName;
            }
        }

        private void HandleRemoveContextLayer()
        {
            RemoveTocLayer(ResolveContextOrSelectedLayer());
        }

        private void RemoveTocLayer(ILayer layer)
        {
            if (layer == null)
            {
                MessageHelper.Info(this, MapNavigationService.SelectLayerPrompt);
                return;
            }

            string layerName = TocLayerService.GetLayerDisplayName(layer);
            DialogResult confirm = MessageHelper.Ask(
                this,
                "Gỡ lớp \"" + layerName + "\" khỏi bản đồ? Dữ liệu nguồn sẽ không bị xóa.",
                "Xóa lớp",
                MessageBoxButtons.YesNo);

            if (confirm != DialogResult.Yes)
            {
                return;
            }

            IMap activeMap = GetActiveMap();
            string errorMessage;
            if (!TocLayerService.RemoveLayer(activeMap, layer, out errorMessage))
            {
                MessageHelper.Error(this, errorMessage, "Xóa lớp");
                return;
            }

            CloseAttributeTableForLayer(layer);
            CloseQueryResultsForLayer(layer);
            NotifySurveyLayerRemoved(layer);
            NotifyEditingLayerRemoved(layer);
            RefreshQueryFormsLayerList();

            if (ReferenceEquals(_contextTocLayer, layer))
            {
                _contextTocLayer = null;
            }

            if (activeMap != null && activeMap.LayerCount == 0 && _navigationService != null)
            {
                _navigationService.ResetHistory(captureCurrentExtent: false);
            }

            RefreshAfterTocLayerChange(redrawMap: true, updateStatusDetails: true,
                statusMessage: "Đã gỡ lớp khỏi bản đồ: " + layerName);
            MarkDirty();
        }

        private void HandleSetContextLayerScale()
        {
            ILayer layer = ResolveContextOrSelectedLayer();
            if (layer == null)
            {
                MessageHelper.Info(this, MapNavigationService.SelectLayerPrompt);
                return;
            }

            string layerName = TocLayerService.GetLayerDisplayName(layer);
            double currentMin;
            double currentMax;
            TocLayerService.GetScaleRange(layer, out currentMin, out currentMax);

            using (var dlg = new FrmScaleVisibility(layerName, currentMin, currentMax))
            {
                if (dlg.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                bool changed;
                string errorMessage;
                if (!TocLayerService.SetScaleRange(
                        layer,
                        dlg.ShowAtAllScales,
                        dlg.MinScale,
                        dlg.MaxScale,
                        out changed,
                        out errorMessage))
                {
                    MessageHelper.Error(this, errorMessage, "Tỷ lệ hiển thị của lớp");
                    return;
                }

                if (!changed) return;

                RefreshAfterTocLayerChange(redrawMap: true, updateStatusDetails: false);
                MarkDirty();

                if (dlg.ShowAtAllScales)
                {
                    this.slMessage.Text = "Đã đặt lớp \"" + layerName + "\" hiển thị ở mọi tỷ lệ";
                }
                else
                {
                    string minText = Math.Round(dlg.MinScale).ToString("N0", CultureInfo.InvariantCulture);
                    string maxText = Math.Round(dlg.MaxScale).ToString("N0", CultureInfo.InvariantCulture);
                    this.slMessage.Text = string.Format(
                        "Đã đặt tỷ lệ hiển thị lớp \"{0}\": 1:{1} – 1:{2}",
                        layerName,
                        minText,
                        maxText);
                }
            }
        }

        private void HandleVectorSymbology()
        {
            ILayer layer = ResolveContextOrSelectedLayer();
            if (layer == null)
            {
                MessageHelper.Info(this, MapNavigationService.SelectLayerPrompt);
                return;
            }

            var featureLayer = layer as IFeatureLayer;
            if (!VectorSymbologyService.IsValidGeoFeatureLayer(featureLayer))
            {
                MessageHelper.Warn(this, VectorSymbologyService.InvalidLayerError, "Ký hiệu lớp vector");
                return;
            }

            using (var dlg = new FrmVectorSymbology(featureLayer))
            {
                if (dlg.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }
            }

            string layerName = TocLayerService.GetLayerDisplayName(layer);
            RefreshAfterTocLayerChange(redrawMap: true, updateStatusDetails: false);
            MarkDirty();
            this.slMessage.Text = "Đã cập nhật ký hiệu lớp: " + layerName;
        }

        private void HandleOpenAttributeTable()
        {
            ILayer layer = ResolveContextOrSelectedLayer();
            if (layer == null)
            {
                MessageHelper.Info(this, MapNavigationService.SelectLayerPrompt);
                return;
            }

            var featureLayer = layer as IFeatureLayer;
            if (!AttributeTableService.IsValidLayer(featureLayer))
            {
                MessageHelper.Warn(this, AttributeTableService.InvalidLayerError, "Bảng thuộc tính");
                return;
            }

            for (int i = _openAttributeTables.Count - 1; i >= 0; i--)
            {
                FrmAttributeTable existing = _openAttributeTables[i];
                if (existing == null || existing.IsDisposed)
                {
                    _openAttributeTables.RemoveAt(i);
                    continue;
                }

                if (ReferenceEquals(existing.FeatureLayer, featureLayer))
                {
                    if (existing.WindowState == FormWindowState.Minimized)
                    {
                        existing.WindowState = FormWindowState.Normal;
                    }
                    existing.BringToFront();
                    existing.Activate();
                    existing.SyncSelectionFromMap();
                    return;
                }
            }

            var tableForm = new FrmAttributeTable(featureLayer, this.axMapControl1);
            tableForm.Owner = this;
            tableForm.FormClosed += (s, e) => _openAttributeTables.Remove(tableForm);
            _openAttributeTables.Add(tableForm);
            tableForm.Show(this);

            this.slMessage.Text = "Đã mở bảng thuộc tính lớp: " + TocLayerService.GetLayerDisplayName(layer);
        }

        private void NotifyAttributeTablesSelectionChanged()
        {
            for (int i = _openAttributeTables.Count - 1; i >= 0; i--)
            {
                FrmAttributeTable form = _openAttributeTables[i];
                if (form == null || form.IsDisposed)
                {
                    _openAttributeTables.RemoveAt(i);
                    continue;
                }

                form.SyncSelectionFromMap();
            }
        }

        private void RefreshAttributeTableTitleForLayer(ILayer layer)
        {
            for (int i = _openAttributeTables.Count - 1; i >= 0; i--)
            {
                FrmAttributeTable form = _openAttributeTables[i];
                if (form == null || form.IsDisposed)
                {
                    _openAttributeTables.RemoveAt(i);
                    continue;
                }

                if (ReferenceEquals(form.FeatureLayer, layer))
                {
                    form.RefreshLayerTitle();
                }
            }
        }

        private void CloseAttributeTableForLayer(ILayer layer)
        {
            for (int i = _openAttributeTables.Count - 1; i >= 0; i--)
            {
                FrmAttributeTable form = _openAttributeTables[i];
                if (form == null || form.IsDisposed)
                {
                    _openAttributeTables.RemoveAt(i);
                    continue;
                }

                if (ReferenceEquals(form.FeatureLayer, layer))
                {
                    _openAttributeTables.RemoveAt(i);
                    form.Close();
                }
            }
        }

        private void CloseAllAttributeTables()
        {
            for (int i = _openAttributeTables.Count - 1; i >= 0; i--)
            {
                FrmAttributeTable form = _openAttributeTables[i];
                _openAttributeTables.RemoveAt(i);
                if (form != null && !form.IsDisposed)
                {
                    form.Close();
                }
            }
        }

        private void HandleLayerLabels()
        {
            ILayer layer = ResolveContextOrSelectedLayer();
            if (layer == null)
            {
                MessageHelper.Info(this, MapNavigationService.SelectLayerPrompt);
                return;
            }

            var featureLayer = layer as IFeatureLayer;
            if (!VectorSymbologyService.IsValidGeoFeatureLayer(featureLayer))
            {
                MessageHelper.Warn(this, LayerLabelService.InvalidLayerError, "Ghi nhãn đối tượng");
                return;
            }

            bool labelsEnabled;
            using (var dlg = new FrmLayerLabels(featureLayer))
            {
                if (dlg.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }
                labelsEnabled = dlg.LabelsEnabled;
            }

            string layerName = TocLayerService.GetLayerDisplayName(layer);
            RefreshAfterTocLayerChange(redrawMap: true, updateStatusDetails: false);
            MarkDirty();
            this.slMessage.Text = (labelsEnabled ? "Đã bật nhãn lớp: " : "Đã tắt nhãn lớp: ") + layerName;
        }

        private void HandleRasterSymbology()
        {
            ILayer layer = ResolveContextOrSelectedLayer();
            if (layer == null)
            {
                MessageHelper.Info(this, MapNavigationService.SelectLayerPrompt);
                return;
            }

            var rasterLayer = layer as IRasterLayer;
            if (!RasterSymbologyService.IsValidRasterLayer(rasterLayer))
            {
                MessageHelper.Warn(this, RasterSymbologyService.InvalidLayerError, "Hiển thị lớp raster");
                return;
            }

            using (var dlg = new FrmRasterSymbology(rasterLayer))
            {
                if (dlg.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }
            }

            string layerName = TocLayerService.GetLayerDisplayName(layer);
            RefreshAfterTocLayerChange(redrawMap: true, updateStatusDetails: false);
            MarkDirty();
            this.slMessage.Text = "Đã cập nhật hiển thị lớp raster: " + layerName;
        }

        private void HandleShowContextLayerInfo()
        {
            ILayer layer = ResolveContextOrSelectedLayer();
            if (layer == null)
            {
                MessageHelper.Info(this, MapNavigationService.SelectLayerPrompt);
                return;
            }

            LayerInfoModel info;
            string errorMessage;
            if (!LayerInfoService.TryBuildLayerInfo(layer, GetActiveMap(), out info, out errorMessage))
            {
                MessageHelper.Info(this, errorMessage);
                return;
            }

            using (var dlg = new FrmLayerInfo(info))
            {
                dlg.ShowDialog(this);
            }
        }

        private void RefreshAfterTocLayerChange(bool redrawMap, bool updateStatusDetails, string statusMessage = null)
        {
            try
            {
                IActiveView activeView = GetActiveView();
                if (activeView != null)
                {
                    activeView.ContentsChanged();
                    if (redrawMap)
                    {
                        activeView.Refresh();
                    }
                    else if (_lastTabWasLayout)
                    {
                        activeView.PartialRefresh(esriViewDrawPhase.esriViewGraphics, null, null);
                    }
                }
            }
            catch
            {
                // giữ nguyên hiển thị hiện tại nếu activeView tạm thời không thể làm mới
            }

            try
            {
                this.axTOCControl1.Update();
            }
            catch
            {
                // bỏ qua lỗi làm mới TOC
            }

            if (updateStatusDetails)
            {
                UpdateDocumentStatus(statusMessage);
                UpdateScaleDisplay(force: true);
            }
        }

        private void axTOCControl1_OnMouseDown(object sender, ITOCControlEvents_OnMouseDownEvent e)
        {
            if (e.button != 2) return;

            ILayer layer = TocLayerService.HitTestLayer(this.axTOCControl1, e.x, e.y);
            if (layer == null)
            {
                _contextTocLayer = null;
                return;
            }

            _contextTocLayer = layer;
            TocLayerService.TrySelectLayer(this.axTOCControl1, layer);
            ConfigureTocContextMenu(layer);
            this.ctxToc.Show(Cursor.Position);
        }

        private void axTOCControl1_OnBeginLabelEdit(object sender, ITOCControlEvents_OnBeginLabelEditEvent e)
        {
            // Chỉ cho phép sửa tên trực tiếp trên mục lớp, không cho sửa tiêu đề chú giải hay khung bản đồ.
            e.canEdit = TocLayerService.HitTestLayer(this.axTOCControl1, e.x, e.y) != null;
        }

        private void axTOCControl1_OnEndLabelEdit(object sender, ITOCControlEvents_OnEndLabelEditEvent e)
        {
            ILayer layer = TocLayerService.HitTestLayer(this.axTOCControl1, e.x, e.y)
                ?? TocLayerService.GetSelectedLayer(this.axTOCControl1);
            if (layer == null)
            {
                e.canEdit = false;
                return;
            }

            // Người dùng nhấn Esc hủy sửa nhãn.
            if (e.newLabel == null)
            {
                return;
            }

            string trimmed = e.newLabel.Trim();
            if (trimmed.Length == 0)
            {
                e.canEdit = false;
                this.BeginInvoke((Action)(() =>
                    MessageHelper.Warn(this, TocLayerService.EmptyNameError, "Đổi tên lớp")));
                return;
            }

            string oldName = TocLayerService.GetLayerDisplayName(layer);
            if (string.Equals(oldName, trimmed, StringComparison.Ordinal))
            {
                e.canEdit = false;
                return;
            }

            if (!string.Equals(e.newLabel, trimmed, StringComparison.Ordinal))
            {
                e.canEdit = false;
                this.BeginInvoke((Action)(() =>
                {
                    bool changed;
                    string errorMessage;
                    if (TocLayerService.RenameLayer(layer, trimmed, out changed, out errorMessage) && changed)
                    {
                        RefreshAttributeTableTitleForLayer(layer);
                        RefreshQueryFormsLayerList();
                        RefreshEditingTargetLayerNames();
                        RefreshAfterTocLayerChange(redrawMap: false, updateStatusDetails: false);
                        MarkDirty();
                        this.slMessage.Text = "Đã đổi tên lớp thành: " + trimmed;
                    }
                    else if (!string.IsNullOrEmpty(errorMessage))
                    {
                        MessageHelper.Error(this, errorMessage, "Đổi tên lớp");
                    }
                }));
                return;
            }

            e.canEdit = true;
            this.BeginInvoke((Action)(() =>
            {
                RefreshAttributeTableTitleForLayer(layer);
                RefreshQueryFormsLayerList();
                RefreshEditingTargetLayerNames();
                RefreshAfterTocLayerChange(redrawMap: false, updateStatusDetails: false);
                MarkDirty();
                this.slMessage.Text = "Đã đổi tên lớp thành: " + trimmed;
            }));
        }

        private void axTOCControl1_OnKeyDown(object sender, ITOCControlEvents_OnKeyDownEvent e)
        {
            if (e.keyCode == (int)Keys.Delete)
            {
                ILayer selected = TocLayerService.GetSelectedLayer(this.axTOCControl1);
                if (selected != null)
                {
                    this.BeginInvoke((Action)(() => RemoveTocLayer(selected)));
                }
            }
        }
    }
}
