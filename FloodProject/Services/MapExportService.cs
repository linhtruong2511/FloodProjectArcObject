using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using ESRI.ArcGIS.Carto;
using ESRI.ArcGIS.Display;
using ESRI.ArcGIS.esriSystem;
using ESRI.ArcGIS.Geodatabase;
using ESRI.ArcGIS.Geometry;
using ESRI.ArcGIS.Output;
using FloodProject.Models;
using FloodProject.Utils;
using Path = System.IO.Path;

namespace FloodProject.Services
{
    /// <summary>Định dạng xuất bản đồ chuyên đề (UC10).</summary>
    public enum MapExportFormat
    {
        Png = 0,
        Jpg = 1,
        Pdf = 2
    }

    /// <summary>Tham số xuất bản đồ từ bố cục trang in (UC10).</summary>
    public sealed class MapExportOptions
    {
        public MapExportFormat Format { get; set; } = MapExportFormat.Pdf;
        public int ResolutionDpi { get; set; } = 300;
        public string OutputPath { get; set; } = string.Empty;
    }

    /// <summary>Kết quả xuất bản đồ chuyên đề (UC10).</summary>
    public sealed class MapExportRunResult
    {
        public bool Success { get; set; }
        public string OutputPath { get; set; } = string.Empty;
        public MapExportFormat Format { get; set; }
        public int ResolutionDpi { get; set; }
        public long FileSizeBytes { get; set; }
        public string ErrorMessage { get; set; } = string.Empty;
    }

    /// <summary>
    /// Dịch vụ kết xuất bản đồ chuyên đề ra tệp PDF / PNG / JPG (UC10, được UC17 gọi lại):
    /// hỗ trợ xuất trực tiếp bố cục trang in hiện hành (nếu người dùng đã thiết kế trên tab Trang in)
    /// hoặc tự động dựng trang bản đồ khổ A4 ngang tiếng Việt rõ nét với tiêu đề, chú giải,
    /// thước tỷ lệ, mũi tên chỉ hướng Bắc và bảng thông tin.
    /// </summary>
    public static class MapExportService
    {
        private static readonly CultureInfo ViCulture = CultureInfo.GetCultureInfo("vi-VN");

        // Khổ A4 ngang @ ~200 DPI (2339 x 1654 px) cho bản đồ in sắc nét, dung lượng hợp lý
        private const int PageWidthPx = 2339;
        private const int PageHeightPx = 1654;
        private const double A4LandscapeWidthPt = 841.89;
        private const double A4LandscapeHeightPt = 595.28;

        public static string GetFormatExtension(MapExportFormat format)
        {
            switch (format)
            {
                case MapExportFormat.Png: return ".png";
                case MapExportFormat.Jpg: return ".jpg";
                default: return ".pdf";
            }
        }

        public static string GetFormatDisplayName(MapExportFormat format)
        {
            switch (format)
            {
                case MapExportFormat.Png: return "PNG";
                case MapExportFormat.Jpg: return "JPG";
                default: return "PDF";
            }
        }

        /// <summary>
        /// Xuất bố cục trang in (PageLayout) hiện hành ra PNG, JPG hoặc PDF theo tùy chọn UC10.
        /// Xử lý đầy đủ kiểm tra độ phân giải (72–600 dpi cho PNG/JPG) và lỗi ghi tệp (luồng 3a).
        /// </summary>
        public static MapExportRunResult ExportPageLayout(IPageLayout pageLayout, MapExportOptions options)
        {
            var result = new MapExportRunResult();
            if (options == null)
            {
                result.ErrorMessage = "Thiếu tham số xuất bản đồ.";
                return result;
            }

            result.Format = options.Format;
            result.ResolutionDpi = options.Format == MapExportFormat.Pdf ? 150 : options.ResolutionDpi;

            if (pageLayout == null)
            {
                result.ErrorMessage = "Không có bố cục trang in (PageLayout) để xuất.";
                return result;
            }

            string rawPath = (options.OutputPath ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(rawPath))
            {
                result.ErrorMessage = "Vui lòng chọn đường dẫn tệp đích.";
                return result;
            }

            if (options.Format != MapExportFormat.Pdf &&
                (options.ResolutionDpi < 72 || options.ResolutionDpi > 600))
            {
                result.ErrorMessage = "Độ phân giải (dpi) cho ảnh PNG/JPG phải nằm trong khoảng 72–600.";
                return result;
            }

            string fullPath;
            try
            {
                fullPath = Path.GetFullPath(rawPath);
                string ext = GetFormatExtension(options.Format);
                if (!string.Equals(Path.GetExtension(fullPath), ext, StringComparison.OrdinalIgnoreCase))
                {
                    fullPath = Path.ChangeExtension(fullPath, ext);
                }
                result.OutputPath = fullPath;

                string dir = Path.GetDirectoryName(fullPath);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                {
                    Directory.CreateDirectory(dir);
                }
            }
            catch (Exception ex)
            {
                result.ErrorMessage = "Đường dẫn tệp đích không hợp lệ hoặc không thể tạo thư mục:\n" + ex.Message;
                return result;
            }

            var av = pageLayout as IActiveView;
            if (av == null)
            {
                result.ErrorMessage = "Không lấy được ActiveView của trang in.";
                return result;
            }

            IExport export = null;
            try
            {
                int dpi = options.Format == MapExportFormat.Pdf ? 150 : options.ResolutionDpi;

                switch (options.Format)
                {
                    case MapExportFormat.Png:
                        export = new ExportPNGClass();
                        break;
                    case MapExportFormat.Jpg:
                        var jpg = new ExportJPEGClass();
                        jpg.Quality = 90;
                        export = jpg;
                        break;
                    default:
                        export = new ExportPDFClass();
                        break;
                }

                export.ExportFileName = fullPath;
                export.Resolution = dpi;

                tagRECT bounds = av.ExportFrame;
                double wPx = (bounds.right - bounds.left) * (dpi / 96.0);
                double hPx = (bounds.bottom - bounds.top) * (dpi / 96.0);

                // Tính tỷ lệ xuất chính xác theo kích thước giấy (cm) khi PageLayout có kích thước rõ ràng
                try
                {
                    IPage page = pageLayout.Page;
                    if (page != null)
                    {
                        double pw, ph;
                        page.QuerySize(out pw, out ph);
                        double inchesW = pw * UnitToInchesFactor(page.Units);
                        double inchesH = ph * UnitToInchesFactor(page.Units);
                        if (inchesW > 1.0 && inchesH > 1.0)
                        {
                            wPx = inchesW * dpi;
                            hPx = inchesH * dpi;
                        }
                    }
                }
                catch
                {
                    // fallback về ExportFrame
                }

                tagRECT exportRect;
                exportRect.left = 0;
                exportRect.top = 0;
                exportRect.right = Math.Max(200, (int)Math.Round(wPx));
                exportRect.bottom = Math.Max(200, (int)Math.Round(hPx));

                IEnvelope pixelBounds = new EnvelopeClass();
                pixelBounds.PutCoords(exportRect.left, exportRect.top, exportRect.right, exportRect.bottom);
                export.PixelBounds = pixelBounds;

                int hdc = export.StartExporting();
                av.Output(hdc, dpi, ref exportRect, null, null);
                export.FinishExporting();
                export.Cleanup();

                if (!File.Exists(fullPath) || new FileInfo(fullPath).Length == 0)
                {
                    result.ErrorMessage = "Không ghi được tệp bản đồ ra đĩa (tệp trống).";
                    return result;
                }

                result.Success = true;
                result.FileSizeBytes = new FileInfo(fullPath).Length;
                return result;
            }
            catch (UnauthorizedAccessException)
            {
                try { export?.Cleanup(); } catch { }
                result.ErrorMessage = "Không có quyền ghi tệp tại đường dẫn:\n" + fullPath;
                return result;
            }
            catch (IOException ex)
            {
                try { export?.Cleanup(); } catch { }
                result.ErrorMessage = "Không ghi được tệp (tệp đang mở ở ứng dụng khác hoặc đầy đĩa):\n" + ex.Message;
                return result;
            }
            catch (Exception ex)
            {
                try { export?.Cleanup(); } catch { }
                result.ErrorMessage = "Lỗi xuất bản đồ (" + GetFormatDisplayName(options.Format) + "):\n" + ex.Message;
                return result;
            }
            finally
            {
                ArcComHelper.ReleaseComObject(export);
            }
        }

        private static double UnitToInchesFactor(esriUnits units)
        {
            switch (units)
            {
                case esriUnits.esriCentimeters: return 1.0 / 2.54;
                case esriUnits.esriMillimeters: return 1.0 / 25.4;
                case esriUnits.esriPoints: return 1.0 / 72.0;
                case esriUnits.esriMeters: return 100.0 / 2.54;
                default: return 1.0;
            }
        }

        /// <summary>
        /// Kiểm tra xem PageLayout hiện tại có phần tử trình bày bổ sung ngoài MapFrame mặc định hay không.
        /// </summary>
        public static bool HasCustomLayoutElements(IPageLayout pageLayout)
        {
            if (pageLayout == null) return false;
            var gc = pageLayout as IGraphicsContainer;
            if (gc == null) return false;
            try
            {
                gc.Reset();
                int count = 0;
                IElement elem;
                while ((elem = gc.Next()) != null)
                {
                    if (!(elem is IMapFrame))
                    {
                        count++;
                        if (count >= 1) return true;
                    }
                }
            }
            catch
            {
                return false;
            }
            return false;
        }

        /// <summary>Xuất bố cục trang in (PageLayout) hiện hành ra PDF bằng ArcObjects ExportPDF (UC10).</summary>
        public static bool ExportPageLayoutToPdf(IPageLayout pageLayout, string outputPath, out string errorMessage)
        {
            errorMessage = null;
            if (pageLayout == null)
            {
                errorMessage = "Không có bố cục trang in (PageLayout) để xuất.";
                return false;
            }

            IActiveView av = pageLayout as IActiveView;
            if (av == null)
            {
                errorMessage = "Không lấy được ActiveView của trang in.";
                return false;
            }

            IExport export = null;
            try
            {
                string dir = Path.GetDirectoryName(outputPath);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir)) Directory.CreateDirectory(dir);

                export = new ExportPDFClass();
                export.ExportFileName = outputPath;
                export.Resolution = 150;

                tagRECT bounds = av.ExportFrame;
                tagRECT exportRect;
                exportRect.left = 0;
                exportRect.top = 0;
                exportRect.right = (int)Math.Round((bounds.right - bounds.left) * (export.Resolution / 96.0));
                exportRect.bottom = (int)Math.Round((bounds.bottom - bounds.top) * (export.Resolution / 96.0));
                if (exportRect.right < 100) exportRect.right = PageWidthPx;
                if (exportRect.bottom < 100) exportRect.bottom = PageHeightPx;

                IEnvelope pixelBounds = new EnvelopeClass();
                pixelBounds.PutCoords(exportRect.left, exportRect.top, exportRect.right, exportRect.bottom);
                export.PixelBounds = pixelBounds;

                int hdc = export.StartExporting();
                av.Output(hdc, (int)export.Resolution, ref exportRect, null, null);
                export.FinishExporting();
                export.Cleanup();
                return File.Exists(outputPath) && new FileInfo(outputPath).Length > 0;
            }
            catch (Exception ex)
            {
                try { export?.Cleanup(); } catch { }
                errorMessage = "Lỗi xuất PDF từ trang in: " + ex.Message;
                return false;
            }
            finally
            {
                ArcComHelper.ReleaseComObject(export);
            }
        }

        /// <summary>Xuất bản đồ thích nghi (UC13.4) khổ A4 ngang ra tệp PDF.</summary>
        public static bool ExportSuitabilityMapPdf(
            Scenario scenario,
            string levelRasterPath,
            string outputGdbPath,
            string baseGdbPathFallback,
            IMap map,
            string outputPath,
            out string errorMessage)
        {
            errorMessage = null;
            if (scenario == null || string.IsNullOrWhiteSpace(levelRasterPath))
            {
                errorMessage = "Thiếu đường dẫn bản đồ mức thích nghi.";
                return false;
            }

            try
            {
                string readErr;
                RasterGridData levelGrid = StandardizationService.ReadRaster(levelRasterPath, out readErr);
                if (levelGrid == null)
                {
                    errorMessage = "Không thể đọc raster mức thích nghi: " + readErr;
                    return false;
                }

                string title = "BẢN ĐỒ THÍCH NGHI VỊ TRÍ TRẠM CỨU HỘ LŨ LỤT";
                string subtitle = string.Format(
                    "Kịch bản: {0}  ·  Hệ tọa độ: {1}  ·  Ngày xuất: {2:dd/MM/yyyy HH:mm}",
                    scenario.DisplayTitle,
                    scenario.Environment != null && !string.IsNullOrWhiteSpace(scenario.Environment.CoordinateSystemName)
                        ? scenario.Environment.CoordinateSystemName
                        : "VN-2000 / UTM 48N (EPSG:3405)",
                    DateTime.Now);

                using (Bitmap page = RenderSuitabilityPageBitmap(
                    scenario, levelGrid, outputGdbPath, baseGdbPathFallback, map, title, subtitle))
                {
                    return SaveBitmapAsPdf(page, outputPath, A4LandscapeWidthPt, A4LandscapeHeightPt, out errorMessage);
                }
            }
            catch (Exception ex)
            {
                errorMessage = "Lỗi kết xuất bản đồ thích nghi: " + ex.Message;
                return false;
            }
        }

        /// <summary>Xuất bản đồ chi tiết phương án được chọn (kèm phạm vi phục vụ UC16 nếu có) khổ A4 ngang ra PDF.</summary>
        public static bool ExportSelectedOptionMapPdf(
            Scenario scenario,
            CandidateOption option,
            ServiceAreaResult serviceArea,
            string levelRasterPath,
            string outputGdbPath,
            string baseGdbPathFallback,
            IMap map,
            string outputPath,
            out string errorMessage)
        {
            errorMessage = null;
            if (scenario == null || option == null)
            {
                errorMessage = "Thiếu thông tin kịch bản hoặc phương án để xuất bản đồ.";
                return false;
            }

            try
            {
                string readErr;
                RasterGridData levelGrid = !string.IsNullOrWhiteSpace(levelRasterPath)
                    ? StandardizationService.ReadRaster(levelRasterPath, out readErr)
                    : null;

                IPolygon optionPoly = OptionSelectionService.GetOptionGeometry(outputGdbPath, option.OptionCode);
                if (optionPoly == null || optionPoly.IsEmpty)
                {
                    errorMessage = "Không tìm thấy hình học phương án " + option.OptionCode + " trong lớp VungUngVien.";
                    return false;
                }

                try
                {
                    string title = string.Format("BẢN ĐỒ PHƯƠNG ÁN ĐƯỢC CHỌN – {0} (HẠNG {1})", option.OptionCode, option.Rank);
                    string subtitle = string.Format(
                        "Kịch bản: {0}  ·  Hệ tọa độ: {1}  ·  Ngày xuất: {2:dd/MM/yyyy HH:mm}",
                        scenario.DisplayTitle,
                        scenario.Environment != null && !string.IsNullOrWhiteSpace(scenario.Environment.CoordinateSystemName)
                            ? scenario.Environment.CoordinateSystemName
                            : "VN-2000 / UTM 48N (EPSG:3405)",
                        DateTime.Now);

                    using (Bitmap page = RenderOptionPageBitmap(
                        scenario, option, optionPoly, serviceArea, levelGrid, outputGdbPath, baseGdbPathFallback, map, title, subtitle))
                    {
                        return SaveBitmapAsPdf(page, outputPath, A4LandscapeWidthPt, A4LandscapeHeightPt, out errorMessage);
                    }
                }
                finally
                {
                    ArcComHelper.ReleaseComObject(optionPoly);
                }
            }
            catch (Exception ex)
            {
                errorMessage = "Lỗi kết xuất bản đồ phương án: " + ex.Message;
                return false;
            }
        }

        private static Bitmap RenderSuitabilityPageBitmap(
            Scenario scenario,
            RasterGridData levelGrid,
            string outputGdbPath,
            string baseGdbPathFallback,
            IMap map,
            string title,
            string subtitle)
        {
            var bmp = new Bitmap(PageWidthPx, PageHeightPx);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
                g.Clear(Color.White);

                Rectangle mapRect = new Rectangle(60, 170, 1590, 1410);
                Rectangle sideRect = new Rectangle(1685, 170, 594, 1410);

                DrawHeader(g, title, subtitle);

                IEnvelope ext = levelGrid.Extent;
                double viewMinX, viewMaxX, viewMinY, viewMaxY;
                ComputeAspectExtent(ext.XMin, ext.YMin, ext.XMax, ext.YMax, 1.05, mapRect.Width, mapRect.Height,
                    out viewMinX, out viewMinY, out viewMaxX, out viewMaxY);

                // Vẽ raster 4 mức thích nghi
                DrawLevelRaster(g, levelGrid, mapRect, viewMinX, viewMinY, viewMaxX, viewMaxY);

                // Vẽ lớp phương án ứng viên (nếu có) và cơ sở hiện có
                DrawCandidatesOverlay(g, outputGdbPath, scenario.Code, null, mapRect, viewMinX, viewMinY, viewMaxX, viewMaxY);
                DrawStationsOverlay(g, map, baseGdbPathFallback, mapRect, viewMinX, viewMinY, viewMaxX, viewMaxY);

                DrawMapFrameAndDecorations(g, mapRect, viewMinX, viewMinY, viewMaxX, viewMaxY);

                // Thanh thông tin bên phải
                DrawSuitabilitySidebar(g, sideRect, scenario);
            }
            return bmp;
        }

        private static Bitmap RenderOptionPageBitmap(
            Scenario scenario,
            CandidateOption option,
            IPolygon optionPoly,
            ServiceAreaResult serviceArea,
            RasterGridData levelGrid,
            string outputGdbPath,
            string baseGdbPathFallback,
            IMap map,
            string title,
            string subtitle)
        {
            var bmp = new Bitmap(PageWidthPx, PageHeightPx);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
                g.Clear(Color.White);

                Rectangle mapRect = new Rectangle(60, 170, 1590, 1410);
                Rectangle sideRect = new Rectangle(1685, 170, 594, 1410);

                DrawHeader(g, title, subtitle);

                IEnvelope pe = optionPoly.Envelope;
                double padRadius = serviceArea != null ? serviceArea.RadiusMeters * 1.15 : 1800.0;
                double minX = pe.XMin - padRadius;
                double maxX = pe.XMax + padRadius;
                double minY = pe.YMin - padRadius;
                double maxY = pe.YMax + padRadius;

                double viewMinX, viewMaxX, viewMinY, viewMaxY;
                ComputeAspectExtent(minX, minY, maxX, maxY, 1.05, mapRect.Width, mapRect.Height,
                    out viewMinX, out viewMinY, out viewMaxX, out viewMaxY);

                if (levelGrid != null)
                {
                    DrawLevelRaster(g, levelGrid, mapRect, viewMinX, viewMinY, viewMaxX, viewMaxY);
                }
                else
                {
                    using (var br = new SolidBrush(Color.FromArgb(245, 245, 240)))
                    {
                        g.FillRectangle(br, mapRect);
                    }
                }

                // Lớp nền tham chiếu trong khung nhìn
                DrawPolygonLayerOverlay(g, map, baseGdbPathFallback, "VungNgapLichSu",
                    Color.FromArgb(65, 30, 136, 229), Color.FromArgb(140, 21, 101, 192), 1.0f,
                    mapRect, viewMinX, viewMinY, viewMaxX, viewMaxY);

                DrawPolylineLayerOverlay(g, map, baseGdbPathFallback, "GiaoThong", "TrucChinh = 1 AND BiNgap = 0",
                    Color.FromArgb(215, 70, 70, 70), 1.8f,
                    mapRect, viewMinX, viewMinY, viewMaxX, viewMaxY);

                // Các vùng ứng viên khác & vùng phương án đang chọn
                DrawCandidatesOverlay(g, outputGdbPath, scenario.Code, option.OptionCode, mapRect, viewMinX, viewMinY, viewMaxX, viewMaxY);

                // Phạm vi phục vụ (UC16) nếu có
                if (serviceArea != null)
                {
                    DrawServiceAreaOverlay(g, outputGdbPath, option.OptionCode, mapRect, viewMinX, viewMinY, viewMaxX, viewMaxY);
                }

                // Cơ sở cứu hộ hiện có
                DrawStationsOverlay(g, map, baseGdbPathFallback, mapRect, viewMinX, viewMinY, viewMaxX, viewMaxY);

                // Vẽ nổi bật phương án được chọn
                DrawPolygonHighlighted(g, optionPoly, option.ShortCode, mapRect, viewMinX, viewMinY, viewMaxX, viewMaxY);

                DrawMapFrameAndDecorations(g, mapRect, viewMinX, viewMinY, viewMaxX, viewMaxY);

                DrawOptionSidebar(g, sideRect, scenario, option, serviceArea);
            }
            return bmp;
        }

        private static void DrawHeader(Graphics g, string title, string subtitle)
        {
            using (var headerBg = new SolidBrush(Color.FromArgb(26, 67, 108)))
            {
                g.FillRectangle(headerBg, 0, 0, PageWidthPx, 135);
            }
            using (var accent = new SolidBrush(Color.FromArgb(0, 150, 136)))
            {
                g.FillRectangle(accent, 0, 135, PageWidthPx, 7);
            }
            using (var fTitle = new Font("Segoe UI", 26f, FontStyle.Bold))
            using (var fSub = new Font("Segoe UI", 13.5f, FontStyle.Regular))
            using (var brWhite = new SolidBrush(Color.White))
            using (var brSub = new SolidBrush(Color.FromArgb(220, 232, 245)))
            {
                g.DrawString(title, fTitle, brWhite, 60, 28);
                g.DrawString(subtitle, fSub, brSub, 62, 86);
            }
        }

        private static void DrawSuitabilitySidebar(Graphics g, Rectangle rect, Scenario scenario)
        {
            DrawPanelBox(g, rect);
            int x = rect.X + 24;
            int y = rect.Y + 24;
            int w = rect.Width - 48;

            y = DrawSectionHeader(g, "CHÚ GIẢI MỨC THÍCH NGHI", x, y, w);
            y = DrawLegendSwatch(g, ColorTranslator.FromHtml(OverlayService.ColorVerySuitable), "Mức 4 – Rất phù hợp", x, y);
            y = DrawLegendSwatch(g, ColorTranslator.FromHtml(OverlayService.ColorSuitable), "Mức 3 – Phù hợp", x, y);
            y = DrawLegendSwatch(g, ColorTranslator.FromHtml(OverlayService.ColorLessSuitable), "Mức 2 – Ít phù hợp", x, y);
            y = DrawLegendSwatch(g, ColorTranslator.FromHtml(OverlayService.ColorNotSuitable), "Mức 1 – Không phù hợp", x, y);
            y = DrawLegendOutline(g, Color.FromArgb(0, 90, 230), DashStyle.Solid, "Vùng ứng viên (VungUngVien)", x, y);
            y = DrawLegendMarker(g, Color.FromArgb(211, 47, 47), "Cơ sở cứu hộ hiện có", x, y);

            y += 22;
            y = DrawSectionHeader(g, "THỐNG KÊ DIỆN TÍCH", x, y, w);
            if (scenario.Suitability != null && scenario.Suitability.LevelStats != null && scenario.Suitability.LevelStats.Count > 0)
            {
                using (var fHdr = new Font("Segoe UI", 10.5f, FontStyle.Bold))
                using (var fRow = new Font("Segoe UI", 10.5f, FontStyle.Regular))
                using (var br = new SolidBrush(Color.FromArgb(40, 40, 40)))
                {
                    g.DrawString("Mức", fHdr, br, x, y);
                    g.DrawString("Diện tích (ha)", fHdr, br, x + 210, y);
                    g.DrawString("Tỷ lệ", fHdr, br, x + 410, y);
                    y += 30;
                    foreach (LevelStatistic st in scenario.Suitability.LevelStats.OrderByDescending(s => s.LevelCode))
                    {
                        g.DrawString(st.LevelName, fRow, br, x, y);
                        g.DrawString(st.AreaHectares.ToString("N1", ViCulture), fRow, br, x + 210, y);
                        g.DrawString(st.Percent.ToString("0.0", ViCulture) + "%", fRow, br, x + 410, y);
                        y += 28;
                    }
                }
            }

            y += 22;
            y = DrawSectionHeader(g, "TRỌNG SỐ AHP", x, y, w);
            using (var fRow = new Font("Segoe UI", 10f, FontStyle.Regular))
            using (var fBold = new Font("Segoe UI", 10.5f, FontStyle.Bold))
            using (var br = new SolidBrush(Color.FromArgb(40, 40, 40)))
            {
                if (scenario.Ahp != null && scenario.Ahp.CR.HasValue)
                {
                    string status = scenario.Ahp.CR.Value < 0.10 ? "Nhất quán" : "Cần xem lại";
                    g.DrawString(string.Format(ViCulture, "CR = {0:0.000} ({1})", scenario.Ahp.CR.Value, status), fBold, br, x, y);
                    y += 30;
                }
                else if (scenario.Ahp != null)
                {
                    g.DrawString("Phương pháp: Nhập trọng số trực tiếp", fBold, br, x, y);
                    y += 30;
                }

                foreach (Criterion c in (scenario.Criteria ?? new List<Criterion>()).Where(c => c.Type == CriterionType.NhanTo))
                {
                    string pct = c.Weight.HasValue ? (c.Weight.Value * 100.0).ToString("0.0", ViCulture) + "%" : "—";
                    string line = string.Format("{0}: {1}", c.Code, c.Name);
                    if (line.Length > 34) line = line.Substring(0, 32) + "…";
                    g.DrawString(line, fRow, br, x, y);
                    g.DrawString(pct, fRow, br, x + 420, y);
                    y += 26;
                }
            }

            DrawFooterNote(g, rect);
        }

        private static void DrawOptionSidebar(
            Graphics g,
            Rectangle rect,
            Scenario scenario,
            CandidateOption option,
            ServiceAreaResult serviceArea)
        {
            DrawPanelBox(g, rect);
            int x = rect.X + 24;
            int y = rect.Y + 24;
            int w = rect.Width - 48;

            y = DrawSectionHeader(g, "CHÚ GIẢI BẢN ĐỒ", x, y, w);
            y = DrawLegendOutline(g, Color.FromArgb(0, 90, 230), DashStyle.Solid, "Phương án " + option.ShortCode + " (đang chọn)", x, y);
            y = DrawLegendOutline(g, Color.FromArgb(95, 95, 95), DashStyle.Dash, "Vùng ứng viên khác", x, y);
            if (serviceArea != null)
            {
                y = DrawLegendOutline(g, Color.FromArgb(0, 137, 123), DashStyle.Dash,
                    string.Format(ViCulture, "Phạm vi phục vụ ({0:N0} m)", serviceArea.RadiusMeters), x, y);
            }
            y = DrawLegendSwatch(g, Color.FromArgb(130, 30, 136, 229), "Vùng ngập lịch sử", x, y);
            y = DrawLegendLine(g, Color.FromArgb(70, 70, 70), "Trục giao thông chính không ngập", x, y);
            y = DrawLegendMarker(g, Color.FromArgb(211, 47, 47), "Cơ sở cứu hộ hiện có", x, y);

            y += 18;
            y = DrawSectionHeader(g, "CHỈ TIÊU PHƯƠNG ÁN", x, y, w);
            y = DrawMetricRow(g, "Mã phương án:", option.OptionCode, x, y, w);
            y = DrawMetricRow(g, "Thứ hạng:", "#" + option.Rank, x, y, w);
            y = DrawMetricRow(g, "Diện tích:", string.Format(ViCulture, "{0:N0} m² ({1:0.00} ha)", option.AreaSquareMeters, option.AreaHectares), x, y, w);
            y = DrawMetricRow(g, "Điểm thích nghi TB:", option.MeanScore.ToString("0.000", ViCulture), x, y, w);
            y = DrawMetricRow(g, "KC đường gần nhất:", string.Format(ViCulture, "{0:N1} m", option.DistanceToRoadMeters), x, y, w);
            y = DrawMetricRow(g, "Độ dốc TB:", string.Format(ViCulture, "{0:0.00}°", option.MeanSlopeDegrees), x, y, w);
            y = DrawMetricRow(g, "Số nhà phục vụ:", option.HouseholdsServed.ToString("N0", ViCulture), x, y, w);
            y = DrawMetricRow(g, "Dân số ước tính:", option.PopulationServed.ToString("N0", ViCulture), x, y, w);
            y = DrawMetricRow(g, "Nhà vùng ngập PV:", option.FloodedHouseholdsServed.ToString("N0", ViCulture), x, y, w);
            y = DrawMetricRow(g, "Tâm (X, Y):", string.Format(ViCulture, "{0:N0} ; {1:N0}", option.CentroidX, option.CentroidY), x, y, w);

            if (serviceArea != null)
            {
                y += 18;
                y = DrawSectionHeader(g, "PHẠM VI PHỤC VỤ (UC16)", x, y, w);
                y = DrawMetricRow(g, "Phương pháp:", serviceArea.MethodDisplay, x, y, w);
                y = DrawMetricRow(g, "Bán kính:", string.Format(ViCulture, "{0:N0} m", serviceArea.RadiusMeters), x, y, w);
                y = DrawMetricRow(g, "Diện tích PV:", string.Format(ViCulture, "{0:0.00} km²", serviceArea.OptionAreaKm2), x, y, w);
                y = DrawMetricRow(g, "Tăng thêm:", string.Format(ViCulture, "+{0:0.00} km² (+{1:0.0}%)", serviceArea.AddedAreaKm2, serviceArea.AddedAreaPercent), x, y, w);
                y = DrawMetricRow(g, "Nhà ngập tăng thêm:", "+" + serviceArea.AddedFloodedHouseholds.ToString("N0", ViCulture), x, y, w);
            }

            DrawFooterNote(g, rect);
        }

        private static void DrawPanelBox(Graphics g, Rectangle rect)
        {
            using (var br = new SolidBrush(Color.FromArgb(249, 250, 252)))
            using (var pen = new Pen(Color.FromArgb(205, 212, 222), 2f))
            {
                g.FillRectangle(br, rect);
                g.DrawRectangle(pen, rect);
            }
        }

        private static int DrawSectionHeader(Graphics g, string text, int x, int y, int width)
        {
            using (var f = new Font("Segoe UI", 12f, FontStyle.Bold))
            using (var br = new SolidBrush(Color.FromArgb(26, 67, 108)))
            using (var pen = new Pen(Color.FromArgb(0, 150, 136), 2.5f))
            {
                g.DrawString(text, f, br, x, y);
                g.DrawLine(pen, x, y + 30, x + width, y + 30);
            }
            return y + 42;
        }

        private static int DrawMetricRow(Graphics g, string label, string value, int x, int y, int width)
        {
            using (var fLbl = new Font("Segoe UI", 10.5f, FontStyle.Regular))
            using (var fVal = new Font("Segoe UI", 10.5f, FontStyle.Bold))
            using (var brLbl = new SolidBrush(Color.FromArgb(80, 88, 98)))
            using (var brVal = new SolidBrush(Color.FromArgb(25, 32, 42)))
            using (var sfRight = new StringFormat { Alignment = StringAlignment.Far })
            {
                g.DrawString(label, fLbl, brLbl, x, y);
                g.DrawString(value, fVal, brVal, new RectangleF(x, y, width, 26), sfRight);
            }
            return y + 31;
        }

        private static int DrawLegendSwatch(Graphics g, Color fill, string label, int x, int y)
        {
            using (var br = new SolidBrush(fill))
            using (var pen = new Pen(Color.FromArgb(120, 120, 120), 1f))
            using (var f = new Font("Segoe UI", 10.5f))
            using (var brTxt = new SolidBrush(Color.FromArgb(35, 35, 35)))
            {
                g.FillRectangle(br, x, y + 2, 34, 20);
                g.DrawRectangle(pen, x, y + 2, 34, 20);
                g.DrawString(label, f, brTxt, x + 46, y);
            }
            return y + 30;
        }

        private static int DrawLegendOutline(Graphics g, Color color, DashStyle dash, string label, int x, int y)
        {
            using (var pen = new Pen(color, 2.5f) { DashStyle = dash })
            using (var f = new Font("Segoe UI", 10.5f))
            using (var brTxt = new SolidBrush(Color.FromArgb(35, 35, 35)))
            {
                g.DrawRectangle(pen, x, y + 2, 34, 20);
                g.DrawString(label, f, brTxt, x + 46, y);
            }
            return y + 30;
        }

        private static int DrawLegendLine(Graphics g, Color color, string label, int x, int y)
        {
            using (var pen = new Pen(color, 2.5f))
            using (var f = new Font("Segoe UI", 10.5f))
            using (var brTxt = new SolidBrush(Color.FromArgb(35, 35, 35)))
            {
                g.DrawLine(pen, x, y + 12, x + 34, y + 12);
                g.DrawString(label, f, brTxt, x + 46, y);
            }
            return y + 30;
        }

        private static int DrawLegendMarker(Graphics g, Color color, string label, int x, int y)
        {
            using (var br = new SolidBrush(color))
            using (var pen = new Pen(Color.White, 1.5f))
            using (var f = new Font("Segoe UI", 10.5f))
            using (var brTxt = new SolidBrush(Color.FromArgb(35, 35, 35)))
            {
                g.FillEllipse(br, x + 9, y + 4, 16, 16);
                g.DrawEllipse(pen, x + 9, y + 4, 16, 16);
                g.DrawString(label, f, brTxt, x + 46, y);
            }
            return y + 30;
        }

        private static void DrawFooterNote(Graphics g, Rectangle rect)
        {
            using (var f = new Font("Segoe UI", 9f, FontStyle.Italic))
            using (var br = new SolidBrush(Color.FromArgb(110, 118, 128)))
            {
                g.DrawString(
                    "Nguồn dữ liệu: Copernicus EMSR754, DEM GLO-30,\nOpenStreetMap (© ODbL). Báo cáo hỗ trợ quyết định.",
                    f, br, rect.X + 24, rect.Bottom - 68);
            }
        }

        private static void DrawMapFrameAndDecorations(
            Graphics g,
            Rectangle mapRect,
            double viewMinX, double viewMinY, double viewMaxX, double viewMaxY)
        {
            using (var penBorder = new Pen(Color.FromArgb(35, 45, 58), 2.5f))
            {
                g.DrawRectangle(penBorder, mapRect);
            }

            // Nhãn tọa độ góc khung bản đồ (VN-2000 / UTM 48N)
            using (var f = new Font("Segoe UI", 8.5f))
            using (var br = new SolidBrush(Color.FromArgb(80, 88, 98)))
            {
                g.DrawString(string.Format(ViCulture, "X: {0:N0} m · Y: {1:N0} m", viewMinX, viewMaxY), f, br, mapRect.Left, mapRect.Top - 22);
                g.DrawString(string.Format(ViCulture, "X: {0:N0} m · Y: {1:N0} m", viewMaxX, viewMaxY), f, br, mapRect.Right - 210, mapRect.Top - 22);
                g.DrawString(string.Format(ViCulture, "X: {0:N0} m · Y: {1:N0} m", viewMinX, viewMinY), f, br, mapRect.Left, mapRect.Bottom + 6);
                g.DrawString(string.Format(ViCulture, "X: {0:N0} m · Y: {1:N0} m", viewMaxX, viewMinY), f, br, mapRect.Right - 210, mapRect.Bottom + 6);
            }

            // Mũi tên chỉ hướng Bắc (góc trên phải khung bản đồ)
            int nx = mapRect.Right - 65;
            int ny = mapRect.Top + 78;
            using (var brBg = new SolidBrush(Color.FromArgb(225, 255, 255, 255)))
            using (var penBg = new Pen(Color.FromArgb(140, 140, 140), 1.5f))
            using (var brDark = new SolidBrush(Color.FromArgb(26, 67, 108)))
            using (var fN = new Font("Segoe UI", 16f, FontStyle.Bold))
            {
                g.FillEllipse(brBg, nx - 38, ny - 54, 76, 98);
                g.DrawEllipse(penBg, nx - 38, ny - 54, 76, 98);
                PointF[] arrow =
                {
                    new PointF(nx, ny - 26),
                    new PointF(nx - 14, ny + 26),
                    new PointF(nx, ny + 15),
                    new PointF(nx + 14, ny + 26)
                };
                g.FillPolygon(brDark, arrow);
                g.DrawString("B", fN, brDark, nx - 9, ny - 52);
            }

            // Thước tỷ lệ (góc dưới trái khung bản đồ)
            double mapWidthMeters = viewMaxX - viewMinX;
            double targetBarMeters = mapWidthMeters * 0.22;
            double barMeters = RoundNiceScale(targetBarMeters);
            float barPx = (float)(barMeters / mapWidthMeters * mapRect.Width);
            int sx = mapRect.Left + 28;
            int sy = mapRect.Bottom - 46;

            using (var brBg = new SolidBrush(Color.FromArgb(225, 255, 255, 255)))
            using (var pen = new Pen(Color.FromArgb(30, 30, 30), 2f))
            using (var brDark = new SolidBrush(Color.FromArgb(30, 30, 30)))
            using (var f = new Font("Segoe UI", 10f, FontStyle.Bold))
            {
                g.FillRectangle(brBg, sx - 12, sy - 28, barPx + 30, 56);
                g.DrawRectangle(new Pen(Color.FromArgb(160, 160, 160), 1f), sx - 12, sy - 28, barPx + 30, 56);
                g.FillRectangle(brDark, sx, sy, barPx / 2f, 12);
                g.DrawRectangle(pen, sx, sy, barPx, 12);
                string unitLabel = barMeters >= 1000.0
                    ? string.Format(ViCulture, "{0:0.#} km", barMeters / 1000.0)
                    : string.Format(ViCulture, "{0:0} m", barMeters);
                g.DrawString("0", f, brDark, sx - 3, sy - 22);
                g.DrawString(unitLabel, f, brDark, sx + barPx - 28, sy - 22);
            }
        }

        private static double RoundNiceScale(double value)
        {
            if (value <= 0) return 500;
            double[] steps = { 100, 200, 500, 1000, 2000, 2500, 5000, 10000, 20000 };
            double best = steps[0];
            foreach (double s in steps)
            {
                if (s <= value * 1.25) best = s;
            }
            return best;
        }

        private static void ComputeAspectExtent(
            double minX, double minY, double maxX, double maxY, double padFactor,
            int pxW, int pxH,
            out double vMinX, out double vMinY, out double vMaxX, out double vMaxY)
        {
            double cx = (minX + maxX) * 0.5;
            double cy = (minY + maxY) * 0.5;
            double hw = Math.Max((maxX - minX) * 0.5 * padFactor, 100.0);
            double hh = Math.Max((maxY - minY) * 0.5 * padFactor, 100.0);
            double aspect = (double)pxW / pxH;
            if (hw / hh > aspect) hh = hw / aspect;
            else hw = hh * aspect;
            vMinX = cx - hw;
            vMaxX = cx + hw;
            vMinY = cy - hh;
            vMaxY = cy + hh;
        }

        private static void DrawLevelRaster(
            Graphics g,
            RasterGridData levelGrid,
            Rectangle mapRect,
            double vMinX, double vMinY, double vMaxX, double vMaxY)
        {
            using (var brBg = new SolidBrush(Color.FromArgb(244, 245, 242)))
            {
                g.FillRectangle(brBg, mapRect);
            }

            IEnvelope ext = levelGrid.Extent;
            double cellX = Math.Abs(levelGrid.CellSizeX);
            double cellY = Math.Abs(levelGrid.CellSizeY);
            if (cellX <= 0 || cellY <= 0) return;

            int colStart = Math.Max(0, (int)Math.Floor((vMinX - ext.XMin) / cellX));
            int colEnd = Math.Min(levelGrid.Width - 1, (int)Math.Ceiling((vMaxX - ext.XMin) / cellX));
            int rowStart = Math.Max(0, (int)Math.Floor((ext.YMax - vMaxY) / cellY));
            int rowEnd = Math.Min(levelGrid.Height - 1, (int)Math.Ceiling((ext.YMax - vMinY) / cellY));
            if (colStart > colEnd || rowStart > rowEnd) return;

            int rw = colEnd - colStart + 1;
            int rh = rowEnd - rowStart + 1;

            int[] palette =
            {
                Color.FromArgb(244, 245, 242).ToArgb(),
                ColorTranslator.FromHtml(OverlayService.ColorNotSuitable).ToArgb(),
                ColorTranslator.FromHtml(OverlayService.ColorLessSuitable).ToArgb(),
                ColorTranslator.FromHtml(OverlayService.ColorSuitable).ToArgb(),
                ColorTranslator.FromHtml(OverlayService.ColorVerySuitable).ToArgb()
            };

            using (var rasBmp = new Bitmap(rw, rh, PixelFormat.Format32bppArgb))
            {
                BitmapData data = rasBmp.LockBits(new Rectangle(0, 0, rw, rh), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
                int[] pixels = new int[rw * rh];
                for (int r = 0; r < rh; r++)
                {
                    int gr = rowStart + r;
                    int gridRowOff = gr * levelGrid.Width;
                    int pxRowOff = r * rw;
                    for (int c = 0; c < rw; c++)
                    {
                        int idx = gridRowOff + colStart + c;
                        if (levelGrid.IsNoData[idx])
                        {
                            pixels[pxRowOff + c] = 0;
                        }
                        else
                        {
                            int lvl = (int)Math.Round(levelGrid.Values[idx]);
                            pixels[pxRowOff + c] = (lvl >= 1 && lvl <= 4) ? palette[lvl] : 0;
                        }
                    }
                }
                System.Runtime.InteropServices.Marshal.Copy(pixels, 0, data.Scan0, pixels.Length);
                rasBmp.UnlockBits(data);

                double xLeft = ext.XMin + colStart * cellX;
                double xRight = ext.XMin + (colEnd + 1) * cellX;
                double yTop = ext.YMax - rowStart * cellY;
                double yBottom = ext.YMax - (rowEnd + 1) * cellY;

                float dx = (float)(mapRect.X + (xLeft - vMinX) / (vMaxX - vMinX) * mapRect.Width);
                float dy = (float)(mapRect.Y + (vMaxY - yTop) / (vMaxY - vMinY) * mapRect.Height);
                float dw = (float)((xRight - xLeft) / (vMaxX - vMinX) * mapRect.Width);
                float dh = (float)((yTop - yBottom) / (vMaxY - vMinY) * mapRect.Height);

                GraphicsState st = g.Save();
                g.SetClip(mapRect);
                g.InterpolationMode = InterpolationMode.NearestNeighbor;
                g.PixelOffsetMode = PixelOffsetMode.Half;
                g.DrawImage(rasBmp, dx, dy, dw, dh);
                g.Restore(st);
            }
        }

        private static void DrawPolygonLayerOverlay(
            Graphics g, IMap map, string baseGdbPathFallback, string layerName,
            Color fillColor, Color outlineColor, float outlineWidth,
            Rectangle mapRect, double vMinX, double vMinY, double vMaxX, double vMaxY)
        {
            IFeatureClass fc = OptionSelectionService.OpenFeatureClassByName(map, layerName, baseGdbPathFallback, out bool close);
            if (fc == null) return;
            try
            {
                IEnvelope qEnv = new EnvelopeClass();
                qEnv.PutCoords(vMinX, vMinY, vMaxX, vMaxY);
                var sf = new SpatialFilterClass
                {
                    Geometry = qEnv,
                    SpatialRel = esriSpatialRelEnum.esriSpatialRelIntersects
                };
                using (var br = new SolidBrush(fillColor))
                using (var pen = new Pen(outlineColor, outlineWidth))
                {
                    GraphicsState st = g.Save();
                    g.SetClip(mapRect);
                    IFeatureCursor cur = fc.Search(sf, true);
                    try
                    {
                        IFeature f;
                        while ((f = cur.NextFeature()) != null)
                        {
                            DrawGeometryPolygon(g, f.Shape as IPolygon, br, pen, mapRect, vMinX, vMinY, vMaxX, vMaxY);
                        }
                    }
                    finally
                    {
                        ArcComHelper.ReleaseComObject(cur);
                    }
                    g.Restore(st);
                }
            }
            catch { }
            finally
            {
                if (close) OptionSelectionService.ReleaseWorkspaceOfFeatureClass(fc);
            }
        }

        private static void DrawPolylineLayerOverlay(
            Graphics g, IMap map, string baseGdbPathFallback, string layerName, string whereClause,
            Color color, float width,
            Rectangle mapRect, double vMinX, double vMinY, double vMaxX, double vMaxY)
        {
            IFeatureClass fc = OptionSelectionService.OpenFeatureClassByName(map, layerName, baseGdbPathFallback, out bool close);
            if (fc == null) return;
            try
            {
                IEnvelope qEnv = new EnvelopeClass();
                qEnv.PutCoords(vMinX, vMinY, vMaxX, vMaxY);
                var sf = new SpatialFilterClass
                {
                    Geometry = qEnv,
                    SpatialRel = esriSpatialRelEnum.esriSpatialRelIntersects,
                    WhereClause = whereClause ?? string.Empty
                };
                double sx = mapRect.Width / (vMaxX - vMinX);
                double sy = mapRect.Height / (vMaxY - vMinY);
                using (var pen = new Pen(color, width))
                {
                    GraphicsState st = g.Save();
                    g.SetClip(mapRect);
                    IFeatureCursor cur = fc.Search(sf, true);
                    try
                    {
                        IFeature f;
                        while ((f = cur.NextFeature()) != null)
                        {
                            var gc = f.Shape as IGeometryCollection;
                            if (gc == null) continue;
                            for (int gi = 0; gi < gc.GeometryCount; gi++)
                            {
                                var pts = gc.get_Geometry(gi) as IPointCollection4;
                                if (pts == null || pts.PointCount < 2) continue;
                                int pc = pts.PointCount;
                                var wks = new WKSPoint[pc];
                                pts.QueryWKSPoints(0, pc, out wks[0]);
                                var pf = new PointF[pc];
                                for (int pi = 0; pi < pc; pi++)
                                {
                                    pf[pi] = new PointF(
                                        (float)(mapRect.X + (wks[pi].X - vMinX) * sx),
                                        (float)(mapRect.Y + (vMaxY - wks[pi].Y) * sy));
                                }
                                g.DrawLines(pen, pf);
                            }
                        }
                    }
                    finally
                    {
                        ArcComHelper.ReleaseComObject(cur);
                    }
                    g.Restore(st);
                }
            }
            catch { }
            finally
            {
                if (close) OptionSelectionService.ReleaseWorkspaceOfFeatureClass(fc);
            }
        }

        private static void DrawCandidatesOverlay(
            Graphics g, string outputGdbPath, string scenarioCode, string excludeOptionCode,
            Rectangle mapRect, double vMinX, double vMinY, double vMaxX, double vMaxY)
        {
            if (string.IsNullOrWhiteSpace(outputGdbPath) || !Directory.Exists(outputGdbPath)) return;
            if (!WorkspaceHelper.DatasetExistsInFileGdb(
                outputGdbPath,
                OptionSelectionService.CandidateFeatureClassName,
                esriDatasetType.esriDTFeatureClass)) return;

            IFeatureClass fc = OptionSelectionService.OpenFeatureClassByName(null, OptionSelectionService.CandidateFeatureClassName, outputGdbPath, out bool close);
            if (fc == null) return;
            try
            {
                var qf = new QueryFilterClass
                {
                    WhereClause = "MaKichBan = '" + (scenarioCode ?? string.Empty).Replace("'", "''") + "'"
                };
                int iCode = fc.FindField("MaPhuongAn");
                using (var pen = new Pen(excludeOptionCode == null ? Color.FromArgb(0, 90, 230) : Color.FromArgb(95, 95, 95), excludeOptionCode == null ? 2.8f : 1.8f))
                {
                    if (excludeOptionCode != null) pen.DashStyle = DashStyle.Dash;
                    GraphicsState st = g.Save();
                    g.SetClip(mapRect);
                    IFeatureCursor cur = fc.Search(qf, true);
                    try
                    {
                        IFeature f;
                        while ((f = cur.NextFeature()) != null)
                        {
                            string code = iCode >= 0 ? Convert.ToString(f.get_Value(iCode)) : string.Empty;
                            if (!string.IsNullOrEmpty(excludeOptionCode) &&
                                string.Equals(code, excludeOptionCode, StringComparison.OrdinalIgnoreCase))
                            {
                                continue;
                            }
                            DrawGeometryPolygon(g, f.Shape as IPolygon, null, pen, mapRect, vMinX, vMinY, vMaxX, vMaxY);
                        }
                    }
                    finally
                    {
                        ArcComHelper.ReleaseComObject(cur);
                    }
                    g.Restore(st);
                }
            }
            catch { }
            finally
            {
                if (close) OptionSelectionService.ReleaseWorkspaceOfFeatureClass(fc);
            }
        }

        private static void DrawServiceAreaOverlay(
            Graphics g, string outputGdbPath, string optionCode,
            Rectangle mapRect, double vMinX, double vMinY, double vMaxX, double vMaxY)
        {
            if (string.IsNullOrWhiteSpace(outputGdbPath) || !Directory.Exists(outputGdbPath)) return;
            if (!WorkspaceHelper.DatasetExistsInFileGdb(
                outputGdbPath,
                ServiceAreaService.ServiceAreaFeatureClassName,
                esriDatasetType.esriDTFeatureClass)) return;

            IFeatureClass fc = OptionSelectionService.OpenFeatureClassByName(null, ServiceAreaService.ServiceAreaFeatureClassName, outputGdbPath, out bool close);
            if (fc == null) return;
            try
            {
                var qf = new QueryFilterClass
                {
                    WhereClause = "MaPhuongAn = '" + (optionCode ?? string.Empty).Replace("'", "''") + "'"
                };
                using (var br = new SolidBrush(Color.FromArgb(32, 0, 137, 123)))
                using (var pen = new Pen(Color.FromArgb(0, 137, 123), 3.0f) { DashStyle = DashStyle.Dash })
                {
                    GraphicsState st = g.Save();
                    g.SetClip(mapRect);
                    IFeatureCursor cur = fc.Search(qf, true);
                    try
                    {
                        IFeature f;
                        while ((f = cur.NextFeature()) != null)
                        {
                            DrawGeometryPolygon(g, f.Shape as IPolygon, br, pen, mapRect, vMinX, vMinY, vMaxX, vMaxY);
                        }
                    }
                    finally
                    {
                        ArcComHelper.ReleaseComObject(cur);
                    }
                    g.Restore(st);
                }
            }
            catch { }
            finally
            {
                if (close) OptionSelectionService.ReleaseWorkspaceOfFeatureClass(fc);
            }
        }

        private static void DrawStationsOverlay(
            Graphics g, IMap map, string baseGdbPathFallback,
            Rectangle mapRect, double vMinX, double vMinY, double vMaxX, double vMaxY)
        {
            IFeatureClass fc = OptionSelectionService.OpenFeatureClassByName(map, "CoSoHienCo", baseGdbPathFallback, out bool close);
            if (fc == null) return;
            try
            {
                double sx = mapRect.Width / (vMaxX - vMinX);
                double sy = mapRect.Height / (vMaxY - vMinY);
                using (var br = new SolidBrush(Color.FromArgb(211, 47, 47)))
                using (var pen = new Pen(Color.White, 2f))
                {
                    GraphicsState st = g.Save();
                    g.SetClip(mapRect);
                    IFeatureCursor cur = fc.Search(null, true);
                    try
                    {
                        IFeature f;
                        while ((f = cur.NextFeature()) != null)
                        {
                            var pt = f.Shape as IPoint;
                            if (pt == null || pt.IsEmpty) continue;
                            float px = (float)(mapRect.X + (pt.X - vMinX) * sx);
                            float py = (float)(mapRect.Y + (vMaxY - pt.Y) * sy);
                            g.FillEllipse(br, px - 8, py - 8, 16, 16);
                            g.DrawEllipse(pen, px - 8, py - 8, 16, 16);
                        }
                    }
                    finally
                    {
                        ArcComHelper.ReleaseComObject(cur);
                    }
                    g.Restore(st);
                }
            }
            catch { }
            finally
            {
                if (close) OptionSelectionService.ReleaseWorkspaceOfFeatureClass(fc);
            }
        }

        private static void DrawPolygonHighlighted(
            Graphics g, IPolygon poly, string label,
            Rectangle mapRect, double vMinX, double vMinY, double vMaxX, double vMaxY)
        {
            GraphicsState st = g.Save();
            g.SetClip(mapRect);
            using (var brFill = new SolidBrush(Color.FromArgb(70, 0, 90, 230)))
            using (var penHalo = new Pen(Color.White, 7f))
            using (var penLine = new Pen(Color.FromArgb(0, 90, 230), 3.8f))
            {
                DrawGeometryPolygon(g, poly, null, penHalo, mapRect, vMinX, vMinY, vMaxX, vMaxY);
                DrawGeometryPolygon(g, poly, brFill, penLine, mapRect, vMinX, vMinY, vMaxX, vMaxY);
            }

            if (!string.IsNullOrEmpty(label))
            {
                IEnvelope pe = poly.Envelope;
                double sx = mapRect.Width / (vMaxX - vMinX);
                double sy = mapRect.Height / (vMaxY - vMinY);
                float lx = (float)(mapRect.X + ((pe.XMin + pe.XMax) * 0.5 - vMinX) * sx);
                float ly = (float)(mapRect.Y + (vMaxY - (pe.YMin + pe.YMax) * 0.5) * sy) - 34f;
                using (var f = new Font("Segoe UI", 13f, FontStyle.Bold))
                using (var brBg = new SolidBrush(Color.FromArgb(230, 255, 255, 255)))
                using (var brTxt = new SolidBrush(Color.FromArgb(0, 65, 180)))
                {
                    SizeF sz = g.MeasureString(label, f);
                    g.FillRectangle(brBg, lx - sz.Width * 0.5f - 6, ly - 2, sz.Width + 12, sz.Height + 4);
                    g.DrawString(label, f, brTxt, lx - sz.Width * 0.5f, ly);
                }
            }
            g.Restore(st);
        }

        private static void DrawGeometryPolygon(
            Graphics g, IPolygon poly, Brush fill, Pen pen,
            Rectangle mapRect, double vMinX, double vMinY, double vMaxX, double vMaxY)
        {
            if (poly == null || poly.IsEmpty) return;
            var gc = poly as IGeometryCollection;
            if (gc == null) return;
            double sx = mapRect.Width / (vMaxX - vMinX);
            double sy = mapRect.Height / (vMaxY - vMinY);

            for (int gi = 0; gi < gc.GeometryCount; gi++)
            {
                var pts = gc.get_Geometry(gi) as IPointCollection4;
                if (pts == null || pts.PointCount < 3) continue;
                int pc = pts.PointCount;
                var wks = new WKSPoint[pc];
                pts.QueryWKSPoints(0, pc, out wks[0]);
                var pf = new PointF[pc];
                for (int pi = 0; pi < pc; pi++)
                {
                    pf[pi] = new PointF(
                        (float)(mapRect.X + (wks[pi].X - vMinX) * sx),
                        (float)(mapRect.Y + (vMaxY - wks[pi].Y) * sy));
                }
                if (fill != null) g.FillPolygon(fill, pf);
                if (pen != null) g.DrawPolygon(pen, pf);
            }
        }

        /// <summary>Đóng gói ảnh JPEG chất lượng cao thành tệp PDF 1.4 chuẩn, không phụ thuộc thư viện ngoài.</summary>
        public static bool SaveBitmapAsPdf(
            Bitmap bitmap,
            string outputPath,
            double pageWidthPt,
            double pageHeightPt,
            out string errorMessage)
        {
            errorMessage = null;
            if (bitmap == null)
            {
                errorMessage = "Không có dữ liệu ảnh để xuất PDF.";
                return false;
            }

            string tempPath = outputPath + ".tmp." + Guid.NewGuid().ToString("N");
            try
            {
                string dir = Path.GetDirectoryName(outputPath);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir)) Directory.CreateDirectory(dir);

                byte[] jpegBytes;
                using (var ms = new MemoryStream())
                {
                    ImageCodecInfo jpgCodec = ImageCodecInfo.GetImageEncoders()
                        .FirstOrDefault(c => c.FormatID == ImageFormat.Jpeg.Guid);
                    if (jpgCodec != null)
                    {
                        using (var ep = new EncoderParameters(1))
                        {
                            ep.Param[0] = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, 90L);
                            bitmap.Save(ms, jpgCodec, ep);
                        }
                    }
                    else
                    {
                        bitmap.Save(ms, ImageFormat.Jpeg);
                    }
                    jpegBytes = ms.ToArray();
                }

                string wStr = pageWidthPt.ToString("0.00", CultureInfo.InvariantCulture);
                string hStr = pageHeightPt.ToString("0.00", CultureInfo.InvariantCulture);
                string contentStream = string.Format(CultureInfo.InvariantCulture, "q\n{0} 0 0 {1} 0 0 cm\n/Im0 Do\nQ\n", wStr, hStr);
                byte[] contentBytes = Encoding.ASCII.GetBytes(contentStream);

                using (var fs = new System.IO.FileStream(tempPath, FileMode.Create, FileAccess.Write, FileShare.None))
                {
                    var offsets = new List<long> { 0 };
                    WriteAscii(fs, "%PDF-1.4\n%\xE2\xE3\xCF\xD3\n");

                    // 1: Catalog
                    offsets.Add(fs.Position);
                    WriteAscii(fs, "1 0 obj\n<< /Type /Catalog /Pages 2 0 R >>\nendobj\n");

                    // 2: Pages
                    offsets.Add(fs.Position);
                    WriteAscii(fs, "2 0 obj\n<< /Type /Pages /Kids [3 0 R] /Count 1 >>\nendobj\n");

                    // 3: Page
                    offsets.Add(fs.Position);
                    WriteAscii(fs, string.Format(CultureInfo.InvariantCulture,
                        "3 0 obj\n<< /Type /Page /Parent 2 0 R /Resources << /XObject << /Im0 4 0 R >> >> /MediaBox [0 0 {0} {1}] /Contents 5 0 R >>\nendobj\n",
                        wStr, hStr));

                    // 4: Image XObject (DCTDecode = JPEG)
                    offsets.Add(fs.Position);
                    WriteAscii(fs, string.Format(CultureInfo.InvariantCulture,
                        "4 0 obj\n<< /Type /XObject /Subtype /Image /Width {0} /Height {1} /ColorSpace /DeviceRGB /BitsPerComponent 8 /Filter /DCTDecode /Length {2} >>\nstream\n",
                        bitmap.Width, bitmap.Height, jpegBytes.Length));
                    fs.Write(jpegBytes, 0, jpegBytes.Length);
                    WriteAscii(fs, "\nendstream\nendobj\n");

                    // 5: Content stream
                    offsets.Add(fs.Position);
                    WriteAscii(fs, string.Format(CultureInfo.InvariantCulture,
                        "5 0 obj\n<< /Length {0} >>\nstream\n",
                        contentBytes.Length));
                    fs.Write(contentBytes, 0, contentBytes.Length);
                    WriteAscii(fs, "\nendstream\nendobj\n");

                    long xrefPos = fs.Position;
                    WriteAscii(fs, string.Format(CultureInfo.InvariantCulture, "xref\n0 {0}\n", offsets.Count));
                    WriteAscii(fs, "0000000000 65535 f \n");
                    for (int i = 1; i < offsets.Count; i++)
                    {
                        WriteAscii(fs, string.Format(CultureInfo.InvariantCulture, "{0:D10} 00000 n \n", offsets[i]));
                    }
                    WriteAscii(fs, string.Format(CultureInfo.InvariantCulture,
                        "trailer\n<< /Size {0} /Root 1 0 R >>\nstartxref\n{1}\n%%EOF\n",
                        offsets.Count, xrefPos));
                }

                if (File.Exists(outputPath)) File.Delete(outputPath);
                File.Move(tempPath, outputPath);
                return true;
            }
            catch (Exception ex)
            {
                try { if (File.Exists(tempPath)) File.Delete(tempPath); } catch { }
                errorMessage = "Không thể ghi tệp PDF: " + ex.Message;
                return false;
            }
        }

        private static void WriteAscii(Stream stream, string text)
        {
            byte[] bytes = Encoding.ASCII.GetBytes(text);
            stream.Write(bytes, 0, bytes.Length);
        }
    }
}
