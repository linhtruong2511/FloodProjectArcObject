using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using ESRI.ArcGIS.Carto;
using ESRI.ArcGIS.Display;
using ESRI.ArcGIS.esriSystem;
using ESRI.ArcGIS.Geometry;
using FloodProject.Utils;
using stdole;

namespace FloodProject.Services
{
    /// <summary>Kiểu thước tỷ lệ trên bố cục trang in (UC10).</summary>
    public enum ScaleBarStyleOption
    {
        AlternatingScaleBar = 0, // Đường chia khoảng
        ScaleLine = 1,           // Thanh đơn
        ScaleText = 2            // Số tỷ lệ 1:n
    }

    /// <summary>Cấu hình trình bày bố cục trang in bản đồ chuyên đề (UC10).</summary>
    public sealed class PageLayoutSettings
    {
        public string Title { get; set; } = "Bản đồ thích nghi vị trí trạm cứu hộ";
        public double TitleFontSize { get; set; } = 18.0;
        public string PaperSize { get; set; } = "A4";
        public bool IsLandscape { get; set; } = true;
        public bool ShowLegend { get; set; } = true;
        public bool ShowScaleBar { get; set; } = true;
        public ScaleBarStyleOption ScaleBarStyle { get; set; } = ScaleBarStyleOption.AlternatingScaleBar;
        public bool ShowNorthArrow { get; set; } = true;
        public int NorthArrowStyleIndex { get; set; } = 0;

        public string OrientationDisplay
        {
            get { return this.IsLandscape ? "ngang" : "dọc"; }
        }

        public PageLayoutSettings Clone()
        {
            return new PageLayoutSettings
            {
                Title = this.Title,
                TitleFontSize = this.TitleFontSize,
                PaperSize = this.PaperSize,
                IsLandscape = this.IsLandscape,
                ShowLegend = this.ShowLegend,
                ShowScaleBar = this.ShowScaleBar,
                ScaleBarStyle = this.ScaleBarStyle,
                ShowNorthArrow = this.ShowNorthArrow,
                NorthArrowStyleIndex = this.NorthArrowStyleIndex
            };
        }
    }

    /// <summary>
    /// Dịch vụ dựng và cập nhật bố cục trang in trên IPageLayout (UC10 / NT-29).
    /// Mọi thành phần (tiêu đề, chú giải, thước tỷ lệ, mũi tên Bắc, khung viền) đều là phần tử ArcObjects thật
    /// nên có thể di chuyển trên PageLayoutControl và tự động lưu cùng tài liệu .mxd (UC01.3).
    /// </summary>
    public static class PageLayoutService
    {
        public const string ElemTitle = "__Flood_Title";
        public const string ElemBorder = "__Flood_Border";
        public const string ElemLegend = "__Flood_Legend";
        public const string ElemScaleBar = "__Flood_ScaleBar";
        public const string ElemNorthArrow = "__Flood_NorthArrow";
        public const string ElemSubtitle = "__Flood_Subtitle";

        private static readonly CultureInfo ViCulture = CultureInfo.GetCultureInfo("vi-VN");

        /// <summary>Trả về kích thước khổ giấy (cm) theo chuẩn ISO 216.</summary>
        public static void GetPaperDimensionsCm(string paperSize, bool isLandscape, out double widthCm, out double heightCm)
        {
            double shortSide, longSide;
            switch ((paperSize ?? "A4").Trim().ToUpperInvariant())
            {
                case "A2":
                    shortSide = 42.0;
                    longSide = 59.4;
                    break;
                case "A3":
                    shortSide = 29.7;
                    longSide = 42.0;
                    break;
                default: // A4
                    shortSide = 21.0;
                    longSide = 29.7;
                    break;
            }

            if (isLandscape)
            {
                widthCm = longSide;
                heightCm = shortSide;
            }
            else
            {
                widthCm = shortSide;
                heightCm = longSide;
            }
        }

        /// <summary>Đọc lại thiết lập trang in hiện có trên PageLayout (nếu đã dựng trước đó).</summary>
        public static PageLayoutSettings ReadCurrentSettings(IPageLayout pageLayout, string defaultTitle)
        {
            var settings = new PageLayoutSettings
            {
                Title = !string.IsNullOrWhiteSpace(defaultTitle) ? defaultTitle : "Bản đồ thích nghi vị trí trạm cứu hộ"
            };

            if (pageLayout == null) return settings;

            try
            {
                IPage page = pageLayout.Page;
                if (page != null)
                {
                    double w, h;
                    page.QuerySize(out w, out h);
                    // Chuyển về cm gần đúng nếu khác đơn vị
                    double factorToCm = UnitFactorToCm(page.Units);
                    double wCm = w * factorToCm;
                    double hCm = h * factorToCm;
                    settings.IsLandscape = wCm >= hCm;
                    double longCm = Math.Max(wCm, hCm);
                    if (longCm >= 52.0) settings.PaperSize = "A2";
                    else if (longCm >= 35.0) settings.PaperSize = "A3";
                    else settings.PaperSize = "A4";
                }
            }
            catch
            {
                // giữ giá trị mặc định
            }

            var gc = pageLayout as IGraphicsContainer;
            if (gc == null) return settings;

            bool foundAnyCustom = false;
            bool foundLegend = false;
            bool foundScale = false;
            bool foundNorth = false;

            try
            {
                gc.Reset();
                IElement elem;
                while ((elem = gc.Next()) != null)
                {
                    var props = elem as IElementProperties;
                    string name = props != null ? (props.Name ?? string.Empty) : string.Empty;

                    if (string.Equals(name, ElemTitle, StringComparison.OrdinalIgnoreCase))
                    {
                        foundAnyCustom = true;
                        var textElem = elem as ITextElement;
                        if (textElem != null && !string.IsNullOrWhiteSpace(textElem.Text))
                        {
                            settings.Title = textElem.Text.Trim();
                            if (textElem.Symbol != null && textElem.Symbol.Size >= 8 && textElem.Symbol.Size <= 72)
                            {
                                settings.TitleFontSize = textElem.Symbol.Size;
                            }
                        }
                    }
                    else if (string.Equals(name, ElemLegend, StringComparison.OrdinalIgnoreCase))
                    {
                        foundAnyCustom = true;
                        foundLegend = true;
                    }
                    else if (string.Equals(name, ElemScaleBar, StringComparison.OrdinalIgnoreCase))
                    {
                        foundAnyCustom = true;
                        foundScale = true;
                        var msf = elem as IMapSurroundFrame;
                        if (msf != null && msf.MapSurround != null)
                        {
                            if (msf.MapSurround is IScaleLine) settings.ScaleBarStyle = ScaleBarStyleOption.ScaleLine;
                            else if (msf.MapSurround is IScaleText) settings.ScaleBarStyle = ScaleBarStyleOption.ScaleText;
                            else settings.ScaleBarStyle = ScaleBarStyleOption.AlternatingScaleBar;
                        }
                    }
                    else if (string.Equals(name, ElemNorthArrow, StringComparison.OrdinalIgnoreCase))
                    {
                        foundAnyCustom = true;
                        foundNorth = true;
                        var msf = elem as IMapSurroundFrame;
                        var mna = msf != null ? msf.MapSurround as IMarkerNorthArrow : null;
                        if (mna != null && mna.MarkerSymbol is ICharacterMarkerSymbol cms)
                        {
                            if (cms.CharacterIndex == 175) settings.NorthArrowStyleIndex = 1;
                            else if (cms.CharacterIndex == 221) settings.NorthArrowStyleIndex = 2;
                            else settings.NorthArrowStyleIndex = 0;
                        }
                    }
                }
            }
            catch
            {
                // giữ thiết lập mặc định nếu đọc phần tử lỗi
            }

            if (foundAnyCustom)
            {
                settings.ShowLegend = foundLegend;
                settings.ShowScaleBar = foundScale;
                settings.ShowNorthArrow = foundNorth;
            }

            return settings;
        }

        /// <summary>Kiểm tra tính hợp lệ của thiết lập trang in (UC10).</summary>
        public static bool ValidateSettings(PageLayoutSettings settings, out string errorMessage)
        {
            errorMessage = null;
            if (settings == null)
            {
                errorMessage = "Thiếu thiết lập trang in.";
                return false;
            }

            string title = (settings.Title ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(title))
            {
                errorMessage = "Vui lòng nhập tiêu đề bản đồ (không được để trống).";
                return false;
            }

            if (title.Length > 200)
            {
                errorMessage = string.Format(
                    "Tiêu đề bản đồ quá dài ({0} ký tự). Giới hạn tối đa là 200 ký tự.",
                    title.Length);
                return false;
            }

            if (settings.TitleFontSize < 8 || settings.TitleFontSize > 72)
            {
                errorMessage = "Cỡ chữ tiêu đề phải nằm trong khoảng 8 đến 72 pt.";
                return false;
            }

            return true;
        }

        /// <summary>
        /// Áp dụng toàn bộ bố cục trang in (khổ giấy, hướng, tiêu đề, khung bản đồ, chú giải, thước tỷ lệ, mũi tên Bắc)
        /// lên IPageLayout. Các phần tử do hệ thống quản lý cũ sẽ được thay thế gọn gàng.
        /// </summary>
        public static bool ApplyLayout(
            IPageLayout pageLayout,
            IMap map,
            PageLayoutSettings settings,
            out string errorMessage)
        {
            errorMessage = null;
            if (pageLayout == null)
            {
                errorMessage = "Không tìm thấy bố cục trang in (PageLayout).";
                return false;
            }

            if (!ValidateSettings(settings, out errorMessage))
            {
                return false;
            }

            try
            {
                double pageW, pageH;
                GetPaperDimensionsCm(settings.PaperSize, settings.IsLandscape, out pageW, out pageH);

                // 1. Thiết lập khổ giấy và hướng trang (đơn vị cm)
                IPage page = pageLayout.Page;
                page.Units = esriUnits.esriCentimeters;
                page.FormID = MapPageFormId(settings.PaperSize);
                page.Orientation = settings.IsLandscape ? (short)2 : (short)1;
                page.PutCustomSize(pageW, pageH);

                // 2. Xóa các phần tử trang in cũ do ứng dụng tạo (giữ nguyên MapFrame)
                RemoveManagedElements(pageLayout);

                var gc = pageLayout as IGraphicsContainer;
                var av = pageLayout as IActiveView;
                if (gc == null || av == null)
                {
                    errorMessage = "Không thể truy cập GraphicsContainer của trang in.";
                    return false;
                }

                // 3. Lấy hoặc tạo MapFrame chính
                IMapFrame mapFrame = FindPrimaryMapFrame(pageLayout);
                if (mapFrame == null)
                {
                    errorMessage = "Không tìm thấy khung bản đồ (MapFrame) trên trang in.";
                    return false;
                }

                // 4. Tính toán vùng bố trí tỷ lệ theo khổ giấy (cm)
                double margin = Math.Max(1.0, Math.Min(pageW, pageH) * 0.04);
                double titleHeight = Math.Max(1.4, settings.TitleFontSize * 0.065 + 0.6);
                double footerHeight = (settings.ShowScaleBar || settings.ShowNorthArrow) ? 1.8 : 0.4;
                double gap = 0.5;

                double mapLeft = margin;
                double mapBottom = margin + footerHeight;
                double mapTop = pageH - margin - titleHeight - gap;
                double mapRight = pageW - margin;

                IEnvelope legendEnv = null;
                if (settings.ShowLegend)
                {
                    if (settings.IsLandscape)
                    {
                        double legendWidth = Math.Max(4.8, Math.Min(7.5, pageW * 0.23));
                        legendEnv = CreateEnvelope(pageW - margin - legendWidth, mapBottom, pageW - margin, mapTop);
                        mapRight = pageW - margin - legendWidth - gap;
                    }
                    else
                    {
                        double legendHeight = Math.Max(3.6, Math.Min(6.0, pageH * 0.16));
                        legendEnv = CreateEnvelope(margin, mapBottom, pageW - margin, mapBottom + legendHeight);
                        mapBottom = mapBottom + legendHeight + gap;
                    }
                }

                IEnvelope mapEnv = CreateEnvelope(mapLeft, mapBottom, mapRight, mapTop);
                var mapFrameElem = (IElement)mapFrame;
                mapFrameElem.Geometry = mapEnv;
                gc.UpdateElement(mapFrameElem);

                // 5. Khung viền mỏng quanh bản đồ và quanh trang
                AddBorderElement(gc, mapEnv, ElemBorder);

                // 6. Tiêu đề bản đồ ở phía trên (in đậm, căn giữa)
                double titleCenterX = pageW / 2.0;
                double titleCenterY = pageH - margin - (titleHeight * 0.42);
                AddTitleElement(gc, settings.Title.Trim(), settings.TitleFontSize, titleCenterX, titleCenterY);

                // 7. Dòng chú thích nhỏ (hệ tọa độ & ngày xuất) ở góc phải dưới
                string crsText = map != null ? MapDocumentService.GetSpatialReferenceLabel(map) : string.Empty;
                string footerNote = string.IsNullOrWhiteSpace(crsText)
                    ? string.Format("Ngày lập: {0:dd/MM/yyyy}", DateTime.Now)
                    : string.Format("Hệ tọa độ: {0}  |  Ngày lập: {1:dd/MM/yyyy}", crsText, DateTime.Now);
                AddFooterNoteElement(gc, footerNote, mapRight, margin + 0.35);

                // 8. Chú giải (Legend)
                if (settings.ShowLegend && legendEnv != null)
                {
                    AddLegendSurround(pageLayout, gc, mapFrame, legendEnv);
                }

                // 9. Thước tỷ lệ (ScaleBar / ScaleText)
                if (settings.ShowScaleBar)
                {
                    double sbRight = Math.Min(mapRight - (settings.ShowNorthArrow ? 2.4 : 0.0), mapLeft + Math.Min(pageW * 0.38, 11.0));
                    double sbTop = margin + 1.35;
                    IEnvelope sbEnv = CreateEnvelope(mapLeft, margin + 0.2, sbRight, sbTop);
                    AddScaleSurround(pageLayout, gc, mapFrame, sbEnv, settings.ScaleBarStyle);
                }

                // 10. Mũi tên chỉ hướng Bắc (NorthArrow)
                if (settings.ShowNorthArrow)
                {
                    double naSize = Math.Max(1.3, Math.Min(1.9, footerHeight * 0.9));
                    double cx = mapRight - naSize - 0.3;
                    IEnvelope naEnv = CreateEnvelope(cx, mapTop - naSize - 0.3, cx + naSize, mapTop - 0.3);
                    AddNorthArrowSurround(pageLayout, gc, mapFrame, naEnv, settings.NorthArrowStyleIndex);
                }

                av.Extent = CreateEnvelope(0, 0, pageW, pageH);
                av.Refresh();
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = "Không thể cập nhật bố cục trang in:\n" + ex.Message;
                return false;
            }
        }

        /// <summary>Bật/tắt nhanh một thành phần (Chú giải / Thước tỷ lệ / Mũi tên Bắc) giữ nguyên các thành phần khác.</summary>
        public static bool ToggleComponent(
            IPageLayout pageLayout,
            IMap map,
            string defaultTitle,
            string componentName,
            out bool newState,
            out string errorMessage)
        {
            newState = false;
            errorMessage = null;
            PageLayoutSettings settings = ReadCurrentSettings(pageLayout, defaultTitle);

            switch (componentName)
            {
                case ElemLegend:
                    settings.ShowLegend = !settings.ShowLegend;
                    newState = settings.ShowLegend;
                    break;
                case ElemScaleBar:
                    settings.ShowScaleBar = !settings.ShowScaleBar;
                    newState = settings.ShowScaleBar;
                    break;
                case ElemNorthArrow:
                    settings.ShowNorthArrow = !settings.ShowNorthArrow;
                    newState = settings.ShowNorthArrow;
                    break;
                default:
                    errorMessage = "Thành phần trang in không hợp lệ.";
                    return false;
            }

            return ApplyLayout(pageLayout, map, settings, out errorMessage);
        }

        /// <summary>Vẽ ảnh xem trước bố cục trang in (khổ giấy, hướng, tiêu đề, chú giải, thước tỷ lệ, mũi tên Bắc).</summary>
        public static Bitmap RenderPreviewBitmap(PageLayoutSettings settings, int targetW, int targetH)
        {
            int w = Math.Max(120, targetW);
            int h = Math.Max(60, targetH);
            var bmp = new Bitmap(w, h);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
                g.Clear(Color.FromArgb(245, 245, 240));

                double pw, ph;
                GetPaperDimensionsCm(settings.PaperSize, settings.IsLandscape, out pw, out ph);
                double scale = Math.Min((w - 16.0) / pw, (h - 14.0) / ph);
                float sheetW = (float)(pw * scale);
                float sheetH = (float)(ph * scale);
                float sx = (w - sheetW) / 2f;
                float sy = (h - sheetH) / 2f;

                var sheetRect = new RectangleF(sx, sy, sheetW, sheetH);
                g.FillRectangle(new SolidBrush(Color.FromArgb(40, 0, 0, 0)), sx + 3, sy + 3, sheetW, sheetH);
                g.FillRectangle(Brushes.White, sheetRect);
                g.DrawRectangle(Pens.Gray, sx, sy, sheetW, sheetH);

                float pad = Math.Max(4f, (float)(Math.Min(pw, ph) * 0.04 * scale));
                float titleH = Math.Max(10f, sheetH * 0.14f);
                float footerH = (settings.ShowScaleBar || settings.ShowNorthArrow) ? Math.Max(9f, sheetH * 0.14f) : 2f;

                // Tiêu đề
                using (var fTitle = new System.Drawing.Font("Segoe UI", Math.Max(5.5f, Math.Min(8.5f, titleH * 0.62f)), FontStyle.Bold))
                using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap })
                {
                    string t = string.IsNullOrWhiteSpace(settings.Title) ? "(Tiêu đề bản đồ)" : settings.Title.Trim();
                    g.DrawString(t, fTitle, new SolidBrush(Color.FromArgb(31, 78, 121)),
                        new RectangleF(sx + pad, sy + pad * 0.5f, sheetW - pad * 2f, titleH), sf);
                }

                float mapX = sx + pad;
                float mapY = sy + pad * 0.5f + titleH + 2f;
                float mapW = sheetW - pad * 2f;
                float mapH = sheetH - (mapY - sy) - footerH - pad * 0.5f;

                // Chú giải
                if (settings.ShowLegend)
                {
                    if (settings.IsLandscape)
                    {
                        float legW = Math.Max(18f, sheetW * 0.22f);
                        var legRect = new RectangleF(sx + sheetW - pad - legW, mapY, legW, mapH);
                        mapW -= (legW + 3f);
                        DrawLegendSchematic(g, legRect);
                    }
                    else
                    {
                        float legH = Math.Max(14f, mapH * 0.24f);
                        var legRect = new RectangleF(mapX, mapY + mapH - legH, mapW, legH);
                        mapH -= (legH + 3f);
                        DrawLegendSchematic(g, legRect);
                    }
                }

                // Khung bản đồ
                var mapRect = new RectangleF(mapX, mapY, Math.Max(8f, mapW), Math.Max(8f, mapH));
                g.FillRectangle(new SolidBrush(Color.FromArgb(228, 240, 228)), mapRect);
                g.DrawRectangle(new Pen(Color.FromArgb(90, 100, 90)), mapRect.X, mapRect.Y, mapRect.Width, mapRect.Height);

                // Mũi tên Bắc
                if (settings.ShowNorthArrow)
                {
                    float naX = mapRect.Right - 10f;
                    float naY = mapRect.Top + 4f;
                    using (var fNa = new System.Drawing.Font("Segoe UI", 5.5f, FontStyle.Bold))
                    {
                        g.DrawString("N", fNa, Brushes.Black, naX - 1f, naY - 1f);
                        g.DrawLine(Pens.Black, naX + 3f, naY + 6f, naX + 3f, naY + 13f);
                        g.DrawLine(Pens.Black, naX + 3f, naY + 6f, naX + 1f, naY + 9f);
                        g.DrawLine(Pens.Black, naX + 3f, naY + 6f, naX + 5f, naY + 9f);
                    }
                }

                // Thước tỷ lệ
                if (settings.ShowScaleBar)
                {
                    float sbY = sheetRect.Bottom - footerH * 0.6f;
                    float sbW = Math.Min(mapRect.Width * 0.55f, 44f);
                    g.DrawLine(Pens.Black, mapRect.X, sbY, mapRect.X + sbW, sbY);
                    g.DrawLine(Pens.Black, mapRect.X, sbY - 2f, mapRect.X, sbY + 2f);
                    g.DrawLine(Pens.Black, mapRect.X + sbW / 2f, sbY - 2f, mapRect.X + sbW / 2f, sbY + 2f);
                    g.DrawLine(Pens.Black, mapRect.X + sbW, sbY - 2f, mapRect.X + sbW, sbY + 2f);
                    if (settings.ScaleBarStyle == ScaleBarStyleOption.AlternatingScaleBar)
                    {
                        g.FillRectangle(Brushes.Black, mapRect.X, sbY - 2f, sbW / 2f, 2f);
                    }
                }
            }
            return bmp;
        }

        private static void DrawLegendSchematic(Graphics g, RectangleF rect)
        {
            g.FillRectangle(new SolidBrush(Color.FromArgb(250, 250, 250)), rect);
            g.DrawRectangle(Pens.Silver, rect.X, rect.Y, rect.Width, rect.Height);
            float y = rect.Y + 4f;
            Color[] colors =
            {
                Color.FromArgb(26, 152, 80),
                Color.FromArgb(166, 217, 106),
                Color.FromArgb(254, 224, 139),
                Color.FromArgb(215, 48, 39)
            };
            for (int i = 0; i < colors.Length && y + 5f < rect.Bottom; i++)
            {
                g.FillRectangle(new SolidBrush(colors[i]), rect.X + 4f, y, 6f, 4f);
                g.DrawLine(Pens.Gray, rect.X + 12f, y + 2f, Math.Min(rect.Right - 4f, rect.X + 26f), y + 2f);
                y += 6f;
            }
        }

        public static string BuildPreviewSummary(PageLayoutSettings settings)
        {
            var parts = new System.Collections.Generic.List<string> { "tiêu đề", "khung bản đồ" };
            if (settings.ShowLegend) parts.Add("chú giải");
            if (settings.ShowScaleBar) parts.Add("thước tỷ lệ");
            if (settings.ShowNorthArrow) parts.Add("mũi tên Bắc");
            return string.Format("Trang {0} {1}: {2}", settings.PaperSize, settings.OrientationDisplay, string.Join(" · ", parts));
        }

        private static void RemoveManagedElements(IPageLayout pageLayout)
        {
            var gc = pageLayout as IGraphicsContainer;
            if (gc == null) return;

            var toDelete = new System.Collections.Generic.List<IElement>();
            gc.Reset();
            IElement elem;
            while ((elem = gc.Next()) != null)
            {
                if (elem is IMapFrame) continue;
                var props = elem as IElementProperties;
                string name = props != null ? (props.Name ?? string.Empty) : string.Empty;
                if (name.StartsWith("__Flood_", StringComparison.OrdinalIgnoreCase))
                {
                    toDelete.Add(elem);
                }
            }

            foreach (IElement d in toDelete)
            {
                try { gc.DeleteElement(d); } catch { }
            }
        }

        private static IMapFrame FindPrimaryMapFrame(IPageLayout pageLayout)
        {
            var gc = pageLayout as IGraphicsContainer;
            if (gc == null) return null;

            gc.Reset();
            IElement elem;
            while ((elem = gc.Next()) != null)
            {
                var mf = elem as IMapFrame;
                if (mf != null) return mf;
            }
            return null;
        }

        private static void AddTitleElement(IGraphicsContainer gc, string text, double fontSizePt, double centerX, double centerY)
        {
            ITextElement textElem = new TextElementClass
            {
                Text = text,
                ScaleText = false
            };

            var symbol = new TextSymbolClass
            {
                Color = MakeRgb(24, 58, 96),
                Size = fontSizePt,
                HorizontalAlignment = esriTextHorizontalAlignment.esriTHACenter,
                VerticalAlignment = esriTextVerticalAlignment.esriTVACenter,
                Font = CreateOleFont("Segoe UI", (decimal)fontSizePt, bold: true)
            };
            textElem.Symbol = symbol;

            var elem = (IElement)textElem;
            elem.Geometry = new PointClass { X = centerX, Y = centerY };
            SetElementName(elem, ElemTitle);
            gc.AddElement(elem, 0);
        }

        private static void AddFooterNoteElement(IGraphicsContainer gc, string text, double rightX, double baselineY)
        {
            ITextElement textElem = new TextElementClass
            {
                Text = text,
                ScaleText = false
            };

            var symbol = new TextSymbolClass
            {
                Color = MakeRgb(95, 95, 95),
                Size = 8.0,
                HorizontalAlignment = esriTextHorizontalAlignment.esriTHARight,
                VerticalAlignment = esriTextVerticalAlignment.esriTVABottom,
                Font = CreateOleFont("Segoe UI", 8.0m, bold: false)
            };
            textElem.Symbol = symbol;

            var elem = (IElement)textElem;
            elem.Geometry = new PointClass { X = rightX, Y = baselineY };
            SetElementName(elem, ElemSubtitle);
            gc.AddElement(elem, 0);
        }

        private static void AddBorderElement(IGraphicsContainer gc, IEnvelope env, string name)
        {
            var rectElem = new RectangleElementClass();
            var fillSym = new SimpleFillSymbolClass
            {
                Style = esriSimpleFillStyle.esriSFSHollow,
                Outline = new SimpleLineSymbolClass
                {
                    Style = esriSimpleLineStyle.esriSLSSolid,
                    Color = MakeRgb(70, 70, 70),
                    Width = 1.0
                }
            };
            rectElem.Symbol = fillSym;

            var elem = (IElement)rectElem;
            elem.Geometry = env;
            SetElementName(elem, name);
            gc.AddElement(elem, 0);
        }

        private static void AddLegendSurround(IPageLayout pageLayout, IGraphicsContainer gc, IMapFrame mapFrame, IEnvelope env)
        {
            UID uid = new UIDClass { Value = "esriCarto.Legend" };
            IMapSurroundFrame msf = mapFrame.CreateSurroundFrame(uid, null);
            if (msf == null) return;

            var legend = msf.MapSurround as ILegend;
            if (legend != null)
            {
                legend.Title = "Chú giải";
                legend.Format.TitleSymbol = new TextSymbolClass
                {
                    Font = CreateOleFont("Segoe UI", 10m, bold: true),
                    Size = 10,
                    Color = MakeRgb(31, 78, 121)
                };
                legend.AutoAdd = true;
                legend.AutoReorder = true;
                legend.AutoVisibility = true;
                legend.Refresh();
            }

            var frameProps = msf as IFrameProperties;
            if (frameProps != null)
            {
                frameProps.Border = new SymbolBorderClass
                {
                    LineSymbol = new SimpleLineSymbolClass
                    {
                        Color = MakeRgb(150, 150, 150),
                        Width = 0.75
                    },
                    Gap = 3.0
                };
                frameProps.Background = new SymbolBackgroundClass
                {
                    FillSymbol = new SimpleFillSymbolClass
                    {
                        Color = MakeRgb(255, 255, 255),
                        Style = esriSimpleFillStyle.esriSFSSolid
                    }
                };
            }

            var elem = (IElement)msf;
            elem.Geometry = env;
            SetElementName(elem, ElemLegend);
            gc.AddElement(elem, 0);
            elem.Activate(((IActiveView)pageLayout).ScreenDisplay);
        }

        private static void AddScaleSurround(
            IPageLayout pageLayout,
            IGraphicsContainer gc,
            IMapFrame mapFrame,
            IEnvelope env,
            ScaleBarStyleOption style)
        {
            string progId;
            switch (style)
            {
                case ScaleBarStyleOption.ScaleLine:
                    progId = "esriCarto.ScaleLine";
                    break;
                case ScaleBarStyleOption.ScaleText:
                    progId = "esriCarto.ScaleText";
                    break;
                default:
                    progId = "esriCarto.AlternatingScaleBar";
                    break;
            }

            UID uid = new UIDClass { Value = progId };
            IMapSurroundFrame msf = mapFrame.CreateSurroundFrame(uid, null);
            if (msf == null) return;

            if (msf.MapSurround is IScaleBar sb)
            {
                sb.Units = esriUnits.esriKilometers;
                sb.UnitLabel = "km";
                sb.Divisions = 4;
                sb.Subdivisions = 2;
                sb.LabelPosition = esriVertPosEnum.esriBelow;
                sb.UseMapSettings();
                sb.Refresh();
            }
            else if (msf.MapSurround is IScaleText st)
            {
                st.Style = esriScaleTextStyleEnum.esriScaleTextAbsolute;
                st.Refresh();
            }

            var elem = (IElement)msf;
            elem.Geometry = env;
            SetElementName(elem, ElemScaleBar);
            gc.AddElement(elem, 0);
            elem.Activate(((IActiveView)pageLayout).ScreenDisplay);
        }

        private static void AddNorthArrowSurround(
            IPageLayout pageLayout,
            IGraphicsContainer gc,
            IMapFrame mapFrame,
            IEnvelope env,
            int styleIndex)
        {
            UID uid = new UIDClass { Value = "esriCarto.MarkerNorthArrow" };
            IMapSurroundFrame msf = mapFrame.CreateSurroundFrame(uid, null);
            if (msf == null) return;

            var mna = msf.MapSurround as IMarkerNorthArrow;
            if (mna != null)
            {
                int charIdx = 170; // ESRI North style 1
                if (styleIndex == 1) charIdx = 175;
                else if (styleIndex == 2) charIdx = 221;

                var cms = new CharacterMarkerSymbolClass
                {
                    Font = CreateOleFont("ESRI North", 36m, bold: false),
                    CharacterIndex = charIdx,
                    Size = 36,
                    Color = MakeRgb(30, 30, 30)
                };
                mna.MarkerSymbol = cms;
                msf.MapSurround.Refresh();
            }

            var elem = (IElement)msf;
            elem.Geometry = env;
            SetElementName(elem, ElemNorthArrow);
            gc.AddElement(elem, 0);
            elem.Activate(((IActiveView)pageLayout).ScreenDisplay);
        }

        private static void SetElementName(IElement elem, string name)
        {
            if (elem is IElementProperties props)
            {
                props.Name = name;
            }
        }

        private static IEnvelope CreateEnvelope(double xMin, double yMin, double xMax, double yMax)
        {
            IEnvelope env = new EnvelopeClass();
            env.PutCoords(xMin, yMin, xMax, yMax);
            return env;
        }

        private static IRgbColor MakeRgb(int r, int g, int b)
        {
            return new RgbColorClass { Red = r, Green = g, Blue = b };
        }

        private static IFontDisp CreateOleFont(string name, decimal sizePt, bool bold)
        {
            return new StdFontClass
            {
                Name = name,
                Size = sizePt,
                Bold = bold
            } as IFontDisp;
        }

        private static esriPageFormID MapPageFormId(string paperSize)
        {
            switch ((paperSize ?? "A4").Trim().ToUpperInvariant())
            {
                case "A2": return esriPageFormID.esriPageFormA2;
                case "A3": return esriPageFormID.esriPageFormA3;
                default: return esriPageFormID.esriPageFormA4;
            }
        }

        private static double UnitFactorToCm(esriUnits units)
        {
            switch (units)
            {
                case esriUnits.esriInches: return 2.54;
                case esriUnits.esriPoints: return 2.54 / 72.0;
                case esriUnits.esriMillimeters: return 0.1;
                case esriUnits.esriMeters: return 100.0;
                default: return 1.0;
            }
        }
    }
}
