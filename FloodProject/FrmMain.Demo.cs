using System;
using System.Drawing;
using System.Windows.Forms;
using FloodProject.Forms;
using FloodProject.Utils;

namespace FloodProject
{
    // Dữ liệu mẫu + điều hướng giữa các form: CHỈ để minh họa giao diện. Xóa tệp này khi cài đặt chức năng thật.
    partial class FrmMain
    {
        partial void DemoInit()
        {
            this.mnuNew.Click += (s, e) => AskSaveBeforeNew();
            this.tbNew.Click += (s, e) => AskSaveBeforeNew();
            this.mnuOpen.Click += (s, e) => OpenMxdDialog();
            this.tbOpen.Click += (s, e) => OpenMxdDialog();
            this.mnuSave.Click += (s, e) => SaveMxd(false);
            this.tbSave.Click += (s, e) => SaveMxd(false);
            this.mnuSaveAs.Click += (s, e) => SaveMxd(true);
            this.mnuExit.Click += (s, e) => Close();
            this.mnuOverview.Click += (s, e) => FormHub.ShowTool<FrmOverviewMap>(this);
            this.tbOverview.Click += (s, e) => FormHub.ShowTool<FrmOverviewMap>(this);
            this.mnuTocRename.Click += (s, e) => FormHub.ShowDialogOf<FrmRenameLayer>(this);
            this.mnuTocRemove.Click += (s, e) => MessageHelper.Ask(this, "Gỡ lớp khỏi bản đồ? Dữ liệu nguồn sẽ không bị xóa.", "Xóa lớp", MessageBoxButtons.YesNo);
            this.mnuTocScale.Click += (s, e) => FormHub.ShowDialogOf<FrmScaleVisibility>(this);
            this.mnuTocPropsV.Click += (s, e) => FormHub.ShowDialogForm(FrmLayerInfo.Create(false), this);
            this.mnuTocPropsR.Click += (s, e) => FormHub.ShowDialogForm(FrmLayerInfo.Create(true), this);
            this.mnuTocSymbologyV.Click += (s, e) => FormHub.ShowDialogOf<FrmVectorSymbology>(this);
            this.mnuTocSymbologyR.Click += (s, e) => FormHub.ShowDialogOf<FrmRasterSymbology>(this);
            this.mnuTocLabels.Click += (s, e) => FormHub.ShowDialogOf<FrmLayerLabels>(this);
            this.mnuTocAttrTable.Click += (s, e) => FormHub.ShowWindow<FrmAttributeTable>(this);
            this.mnuQueryAttr.Click += (s, e) => FormHub.ShowTool<FrmAttributeQuery>(this);
            this.mnuQuerySpatial.Click += (s, e) => FormHub.ShowForm(FrmSpatialQuery.Create(false), this);
            this.mnuQueryCombined.Click += (s, e) => FormHub.ShowForm(FrmSpatialQuery.Create(true), this);
            this.mnuStatistics.Click += (s, e) => FormHub.ShowTool<FrmStatistics>(this);
            this.mnuIdentify.Click += (s, e) => FormHub.ShowTool<FrmIdentify>(this);
            this.tbIdentify.Click += (s, e) => FormHub.ShowTool<FrmIdentify>(this);
            this.mnuDrawGraphics.Click += (s, e) => FormHub.ShowTool<FrmDrawGraphics>(this);
            this.tbDrawGraphics.Click += (s, e) => FormHub.ShowTool<FrmDrawGraphics>(this);
            this.mnuMeasure.Click += (s, e) => FormHub.ShowTool<FrmMeasure>(this);
            this.tbMeasure.Click += (s, e) => FormHub.ShowTool<FrmMeasure>(this);
            this.mnuStartEdit.Click += (s, e) => FormHub.ShowDialogOf<FrmStartEditing>(this);
            this.tbStartEdit.Click += (s, e) => FormHub.ShowDialogOf<FrmStartEditing>(this);
            this.mnuEndEdit.Click += (s, e) => AskEndEditing();
            this.tbEndEdit.Click += (s, e) => AskEndEditing();
            this.mnuStopEditNoSave.Click += (s, e) => MessageHelper.Ask(this, "Hủy phiên biên tập? Mọi thay đổi chưa lưu sẽ bị bỏ.", "Hủy phiên biên tập", MessageBoxButtons.YesNo);
            this.tbCancelEdit.Click += (s, e) => MessageHelper.Ask(this, "Hủy phiên biên tập? Mọi thay đổi chưa lưu sẽ bị bỏ.", "Hủy phiên biên tập", MessageBoxButtons.YesNo);
            this.tbDeleteFeature.Click += (s, e) => MessageHelper.Ask(this, "Bạn có chắc muốn xóa đối tượng đã chọn không?", "Xóa đối tượng", MessageBoxButtons.YesNo);
            this.tbCreatePoint.Click += (s, e) => FormHub.ShowDialogForm(FrmEditAttributes.Create(true), this);
            this.tbCreateLine.Click += (s, e) => FormHub.ShowDialogForm(FrmEditAttributes.Create(true), this);
            this.tbCreatePolygon.Click += (s, e) => FormHub.ShowDialogForm(FrmEditAttributes.Create(true), this);
            this.mnuGeometryOps.Click += (s, e) => FormHub.ShowDialogOf<FrmGeometryOperations>(this);
            this.tbGeometryOps.Click += (s, e) => FormHub.ShowDialogOf<FrmGeometryOperations>(this);
            this.mnuTabMap.Click += (s, e) => this.tabMain.SelectedTab = this.tpMap;
            this.mnuTabLayout.Click += (s, e) => this.tabMain.SelectedTab = this.tpLayout;
            this.tbPageSetup.Click += (s, e) => FormHub.ShowDialogOf<FrmPageSetup>(this);
            this.tbTitle.Click += (s, e) => FormHub.ShowDialogOf<FrmPageSetup>(this);
            this.tbLegend.Click += (s, e) => FormHub.ShowDialogOf<FrmPageSetup>(this);
            this.tbScaleBar.Click += (s, e) => FormHub.ShowDialogOf<FrmPageSetup>(this);
            this.tbNorthArrow.Click += (s, e) => FormHub.ShowDialogOf<FrmPageSetup>(this);
            this.tbExportMap.Click += (s, e) => FormHub.ShowDialogOf<FrmExportMap>(this);
            this.mnuCriteriaMgr.Click += (s, e) => FormHub.ShowDialogOf<FrmCriteriaManager>(this);
            this.mnuEnvironment.Click += (s, e) => FormHub.ShowDialogOf<FrmAnalysisEnvironment>(this);
            this.mnuOpenScenario.Click += (s, e) => FormHub.ShowDialogOf<FrmOpenScenario>(this);
            this.mnuSaveScenario.Click += (s, e) => FormHub.ShowDialogOf<FrmSaveScenario>(this);
            this.mnuWeights.Click += (s, e) => FormHub.ShowDialogOf<FrmAhpWeights>(this);
            this.mnuSuitability.Click += (s, e) => FormHub.ShowDialogOf<FrmSuitabilityMap>(this);
            this.mnuSelectOption.Click += (s, e) => FormHub.ShowTool<FrmOptionSelection>(this);
            this.mnuCompareScenarios.Click += (s, e) => FormHub.ShowDialogForm(FrmCompareScenarios.Create(0), this);
            this.mnuSensitivity.Click += (s, e) => FormHub.ShowDialogForm(FrmCompareScenarios.Create(1), this);
            this.mnuExportReport.Click += (s, e) => FormHub.ShowDialogOf<FrmExportReport>(this);
            this.mnuAbout.Click += (s, e) => MessageHelper.Info(this, "Hệ thống GIS hỗ trợ lựa chọn vị trí trạm cứu hộ lũ lụt\nPhiên bản giao diện 1.0 (chưa cài đặt chức năng)");
            this.tbNew.Image = AppIcons.Get("MapNew");
            this.tbOpen.Image = AppIcons.Get("MapOpen");
            this.tbSave.Image = AppIcons.Get("GenericSave");
            this.tbZoomIn.Image = AppIcons.Get("ZoomInTool");
            this.tbZoomOut.Image = AppIcons.Get("ZoomOutTool");
            this.tbPan.Image = AppIcons.Get("PanTool");
            this.tbFullExtent.Image = AppIcons.Get("ZoomFullExtent");
            this.tbZoomToLayer.Image = AppIcons.Get("SelectionZoomToSelected");
            this.tbBack.Image = AppIcons.Get("LayoutZoomPreviousExtent");
            this.tbForward.Image = AppIcons.Get("LayoutZoomNextExtent");
            this.tbIdentify.Image = AppIcons.Get("IdentifyTool");
            this.tbMeasure.Image = AppIcons.Get("MeasureTool");
            this.tbDrawGraphics.Image = AppIcons.Get("ElementPolygon");
            this.tbSelect.Image = AppIcons.Get("SelectionSelectTool");
            this.tbAddData.Image = AppIcons.Get("AddContent");
            this.tbOverview.Image = AppIcons.Get("GenericExtent");
            this.tbStartEdit.Image = AppIcons.Get("EditingStartEditing");
            this.tbSaveEdit.Image = AppIcons.Get("EditingSaveEdits");
            this.tbEndEdit.Image = AppIcons.Get("EditingStopEditing");
            this.tbCancelEdit.Image = AppIcons.Get("GenericDeleteBlack");
            this.tbUndo.Image = AppIcons.Get("EditUndo");
            this.tbRedo.Image = AppIcons.Get("EditRedo");
            this.tbCreatePoint.Image = AppIcons.Get("EditingPointTool");
            this.tbCreateLine.Image = AppIcons.Get("EditingLineTool");
            this.tbCreatePolygon.Image = AppIcons.Get("EditingPolygonTool");
            this.tbSelectFeature.Image = AppIcons.Get("EditingEditTool");
            this.tbMove.Image = AppIcons.Get("LocationMoveTo");
            this.tbEditVertex.Image = AppIcons.Get("EditingEditVertices");
            this.tbDeleteFeature.Image = AppIcons.Get("GenericDeleteRed");
            this.tbGeometryOps.Image = AppIcons.Get("EditingBuffer");
            this.tbPageSetup.Image = AppIcons.Get("PageAndPrintSetup");
            this.tbTitle.Image = AppIcons.Get("Title");
            this.tbLegend.Image = AppIcons.Get("Legend");
            this.tbScaleBar.Image = AppIcons.Get("ScaleBar");
            this.tbNorthArrow.Image = AppIcons.Get("NorthArrow");
            this.tbExportMap.Image = AppIcons.Get("LayerExportToFile");
            this.cboTargetLayer.SelectedIndex = 0;
            this.axTOCControl1.OnMouseDown += this.axTOCControl1_OnMouseDown;
            this.mnuRoleGis.Click += (s, e) => SetRole(Role.ChuyenVienGIS);
            this.mnuRoleManager.Click += (s, e) => SetRole(Role.CanBoQuanLy);
        }
    }
}
