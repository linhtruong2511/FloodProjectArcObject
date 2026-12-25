using System;
using System.IO;
using System.Windows.Forms;
using ESRI.ArcGIS.Carto;
using FloodProject.Forms;
using FloodProject.Models;
using FloodProject.Services;
using FloodProject.Utils;

namespace FloodProject
{
    /// <summary>
    /// Kết nối chức năng trình bày và xuất bản đồ chuyên đề (UC10 – Tab Trang in).
    /// Khả dụng cho cả Chuyên viên GIS (ACT-01) và Cán bộ quản lý (ACT-02).
    /// </summary>
    public partial class FrmMain
    {
        private void InitializeLayout()
        {
            this.mnuTabMap.Click += (s, e) => this.tabMain.SelectedTab = this.tpMap;
            this.mnuTabLayout.Click += (s, e) => this.tabMain.SelectedTab = this.tpLayout;

            this.tbPageSetup.Click += (s, e) => OpenPageSetup(focusTitle: false);
            this.tbTitle.Click += (s, e) => OpenPageSetup(focusTitle: true);
            this.tbLegend.Click += (s, e) => ToggleLayoutComponent(PageLayoutService.ElemLegend, "chú giải (Legend)");
            this.tbScaleBar.Click += (s, e) => ToggleLayoutComponent(PageLayoutService.ElemScaleBar, "thước tỷ lệ (ScaleBar)");
            this.tbNorthArrow.Click += (s, e) => ToggleLayoutComponent(PageLayoutService.ElemNorthArrow, "mũi tên Bắc (NorthArrow)");
            this.tbExportMap.Click += (s, e) => OpenExportMapDialog();
        }

        private string GetDefaultLayoutTitle()
        {
            Scenario sc = AnalysisSession.Instance.CurrentScenario;
            if (sc != null && !string.IsNullOrWhiteSpace(sc.Code) &&
                ((sc.Criteria != null && sc.Criteria.Count > 0) || sc.Suitability != null))
            {
                return "Bản đồ thích nghi vị trí trạm cứu hộ – " + sc.Code;
            }

            if (!string.IsNullOrEmpty(_currentMxdPath))
            {
                return "Bản đồ chuyên đề – " + Path.GetFileNameWithoutExtension(_currentMxdPath);
            }

            return "Bản đồ thích nghi vị trí trạm cứu hộ lũ lụt";
        }

        private void EnsureMapSyncedToLayout()
        {
            if (this.axPageLayoutControl1.PageLayout != null && this.axMapControl1.Map != null && !_lastTabWasLayout)
            {
                MapDocumentService.SyncMapToPageLayout(
                    this.axMapControl1.Map,
                    this.axPageLayoutControl1.PageLayout);
            }
        }

        private void OpenPageSetup(bool focusTitle)
        {
            if (this.axPageLayoutControl1.PageLayout == null)
            {
                MessageHelper.Warn(this, "Chưa khởi tạo bố cục trang in.", "Thiết lập trang in");
                return;
            }

            EnsureMapSyncedToLayout();

            using (var dlg = new FrmPageSetup(
                this.axPageLayoutControl1.PageLayout,
                this.axMapControl1.Map,
                GetDefaultLayoutTitle(),
                focusTitle))
            {
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    if (this.axPageLayoutControl1.ActiveView != null)
                    {
                        this.axPageLayoutControl1.ActiveView.Refresh();
                    }
                    MarkDirty();
                    this.slMessage.Text = "Đã cập nhật bố cục trang in.";
                }
            }
        }

        private void ToggleLayoutComponent(string componentName, string displayLabel)
        {
            if (this.axPageLayoutControl1.PageLayout == null)
            {
                MessageHelper.Warn(this, "Chưa khởi tạo bố cục trang in.", "Trang in");
                return;
            }

            EnsureMapSyncedToLayout();

            // Nếu trang in chưa có bố cục do ứng dụng dựng thì mở FrmPageSetup để người dùng xác nhận bố cục đầy đủ
            if (!MapExportService.HasCustomLayoutElements(this.axPageLayoutControl1.PageLayout))
            {
                OpenPageSetup(focusTitle: false);
                return;
            }

            bool newState;
            string err;
            if (!PageLayoutService.ToggleComponent(
                this.axPageLayoutControl1.PageLayout,
                this.axMapControl1.Map,
                GetDefaultLayoutTitle(),
                componentName,
                out newState,
                out err))
            {
                MessageHelper.Error(this, err, "Trang in");
                return;
            }

            if (this.axPageLayoutControl1.ActiveView != null)
            {
                this.axPageLayoutControl1.ActiveView.Refresh();
            }
            MarkDirty();
            this.slMessage.Text = (newState ? "Đã hiện " : "Đã ẩn ") + displayLabel + " trên trang in.";
        }

        private void OpenExportMapDialog()
        {
            if (this.axPageLayoutControl1.PageLayout == null)
            {
                MessageHelper.Warn(this, "Chưa khởi tạo bố cục trang in để xuất bản đồ.", "Xuất bản đồ");
                return;
            }

            EnsureMapSyncedToLayout();

            Scenario sc = AnalysisSession.Instance.CurrentScenario;
            string defaultDir = null;
            if (!string.IsNullOrEmpty(_currentMxdPath))
            {
                defaultDir = Path.GetDirectoryName(_currentMxdPath);
            }
            else if (sc != null && sc.Environment != null && !string.IsNullOrWhiteSpace(sc.Environment.OutputFolder))
            {
                defaultDir = sc.Environment.OutputFolder;
            }

            string defaultName = sc != null && !string.IsNullOrWhiteSpace(sc.Code) &&
                                 ((sc.Criteria != null && sc.Criteria.Count > 0) || sc.Suitability != null)
                ? "BanDoThichNghi_" + sc.Code
                : (!string.IsNullOrEmpty(_currentMxdPath)
                    ? Path.GetFileNameWithoutExtension(_currentMxdPath)
                    : "BanDoChuyenDe");

            using (var dlg = new FrmExportMap(
                this.axPageLayoutControl1.PageLayout,
                defaultDir,
                defaultName))
            {
                if (dlg.ShowDialog(this) == DialogResult.OK && dlg.LastExportResult != null)
                {
                    this.slMessage.Text = "Đã xuất bản đồ: " + Path.GetFileName(dlg.LastExportResult.OutputPath);
                }
            }
        }
    }
}
