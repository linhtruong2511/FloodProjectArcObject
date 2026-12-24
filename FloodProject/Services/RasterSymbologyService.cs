using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using ESRI.ArcGIS.Carto;
using ESRI.ArcGIS.DataSourcesRaster;
using ESRI.ArcGIS.Display;
using ESRI.ArcGIS.Geodatabase;
using ESRI.ArcGIS.Geometry;
using FloodProject.Utils;

namespace FloodProject.Services
{
    public enum RasterSymbologyType
    {
        Stretch,
        Classify
    }

    public sealed class RasterClassItem
    {
        public Color Color { get; set; }
        public double FromValue { get; set; }
        public double ToValue { get; set; }
        public string Label { get; set; }
    }

    public sealed class RasterSampleData
    {
        public double MinValue { get; set; }
        public double MaxValue { get; set; }
        public List<double> SortedValues { get; set; } = new List<double>();
        public bool IsSampled { get; set; }
    }

    public sealed class RasterSymbologyState
    {
        public RasterSymbologyType Type { get; set; } = RasterSymbologyType.Stretch;
        public int PaletteIndex { get; set; }
        public int ClassCount { get; set; } = 4;
        public ClassificationMethod Method { get; set; } = ClassificationMethod.EqualInterval;
        public int Transparency { get; set; }
        public List<RasterClassItem> ExistingItems { get; set; } = new List<RasterClassItem>();
    }

    /// <summary>
    /// Cung cấp nghiệp vụ hiển thị lớp Raster (UC04.3 / NT-11):
    /// Kéo giãn theo dải màu (Stretch cho DEM, khoảng cách Euclide),
    /// Phân lớp màu theo khoảng giá trị (Classify cho bản đồ thích nghi),
    /// và điều chỉnh độ trong suốt (0–100%) bằng ArcObjects.
    /// Chỉ thay đổi hiển thị trong tài liệu bản đồ, không tác động tới dữ liệu nguồn.
    /// </summary>
    public static class RasterSymbologyService
    {
        public const int MinClassCount = 2;
        public const int MaxClassCount = 10;
        public const int MinTransparency = 0;
        public const int MaxTransparency = 100;

        public const string InvalidLayerError = "Lớp hiện tại không phải là lớp raster hợp lệ.";
        public const string InvalidTransparencyError = "Độ trong suốt phải nằm trong khoảng 0–100 (%).";
        public const string NoValidPixelDataError = "Không đọc được giá trị hợp lệ từ lớp raster.";
        public const string EmptyClassListError = "Chưa có danh sách khoảng phân lớp hợp lệ để áp dụng.";

        private const int FullReadPixelLimit = 65536;
        private const int SampleGridDim = 12;
        private const int SampleTileSize = 16;

        private static readonly Color[][] ColorPalettes =
        {
            // 0: Xanh lục → Vàng → Đỏ (phù hợp cho bản đồ thích nghi / mức độ ngập)
            new[]
            {
                ColorTranslator.FromHtml("#1A9850"),
                ColorTranslator.FromHtml("#A6D96A"),
                ColorTranslator.FromHtml("#FEE08B"),
                ColorTranslator.FromHtml("#FDAE61"),
                ColorTranslator.FromHtml("#D73027")
            },
            // 1: Địa hình (DEM / độ cao)
            new[]
            {
                ColorTranslator.FromHtml("#2166AC"),
                ColorTranslator.FromHtml("#74ADD1"),
                ColorTranslator.FromHtml("#A6D96A"),
                ColorTranslator.FromHtml("#DFC27D"),
                ColorTranslator.FromHtml("#A6611A"),
                ColorTranslator.FromHtml("#F5F5F5")
            },
            // 2: Xám (thấp = tối, cao = sáng)
            new[]
            {
                ColorTranslator.FromHtml("#252525"),
                ColorTranslator.FromHtml("#636363"),
                ColorTranslator.FromHtml("#969696"),
                ColorTranslator.FromHtml("#CCCCCC"),
                ColorTranslator.FromHtml("#F7F7F7")
            },
            // 3: Cầu vồng
            new[]
            {
                ColorTranslator.FromHtml("#2B83BA"),
                ColorTranslator.FromHtml("#5AB4AC"),
                ColorTranslator.FromHtml("#FFFFBF"),
                ColorTranslator.FromHtml("#FDAE61"),
                ColorTranslator.FromHtml("#D7191C")
            }
        };

        public static bool IsValidRasterLayer(IRasterLayer layer)
        {
            if (layer == null) return false;
            try
            {
                return layer.Valid && layer.Raster != null;
            }
            catch
            {
                return false;
            }
        }

        public static RasterSymbologyState ReadCurrentState(IRasterLayer layer)
        {
            var state = new RasterSymbologyState
            {
                Type = RasterSymbologyType.Stretch,
                PaletteIndex = 0,
                ClassCount = 4,
                Method = ClassificationMethod.EqualInterval,
                Transparency = 0
            };

            if (layer == null) return state;

            try
            {
                if (layer is ILayerEffects effects)
                {
                    int t = effects.Transparency;
                    state.Transparency = Math.Max(MinTransparency, Math.Min(MaxTransparency, t));
                }
            }
            catch
            {
                state.Transparency = 0;
            }

            IRasterRenderer renderer = null;
            try
            {
                renderer = layer.Renderer;
            }
            catch
            {
                return state;
            }

            if (renderer is IRasterClassifyColorRampRenderer classifyRenderer)
            {
                state.Type = RasterSymbologyType.Classify;
                try
                {
                    int count = classifyRenderer.ClassCount;
                    if (count >= MinClassCount && count <= MaxClassCount)
                    {
                        state.ClassCount = count;
                    }

                    for (int i = 0; i < count; i++)
                    {
                        double fromVal = classifyRenderer.get_Break(i);
                        double toVal = classifyRenderer.get_Break(i + 1);
                        Color color = ExtractFillColor(classifyRenderer.get_Symbol(i), Color.Gray);
                        string label = classifyRenderer.get_Label(i);
                        if (string.IsNullOrWhiteSpace(label))
                        {
                            label = FormatRange(fromVal, toVal);
                        }

                        state.ExistingItems.Add(new RasterClassItem
                        {
                            Color = color,
                            FromValue = fromVal,
                            ToValue = toVal,
                            Label = label
                        });
                    }
                }
                catch
                {
                    // giữ trạng thái tối thiểu nếu không đọc hết được break hiện tại
                }
            }
            else if (renderer is IRasterStretchColorRampRenderer)
            {
                state.Type = RasterSymbologyType.Stretch;
            }

            return state;
        }

        public static bool TryReadSampleData(
            IRasterLayer layer,
            out RasterSampleData sampleData,
            out string errorMessage)
        {
            sampleData = null;
            errorMessage = null;

            if (!IsValidRasterLayer(layer))
            {
                errorMessage = InvalidLayerError;
                return false;
            }

            IRaster raster = null;
            try
            {
                raster = layer.Raster;
            }
            catch (Exception ex)
            {
                errorMessage = "Không thể truy cập dữ liệu raster.\nChi tiết: " + ex.Message;
                return false;
            }

            double? statsMin = null;
            double? statsMax = null;
            IRasterBand band0 = GetFirstBand(raster);
            if (band0 != null)
            {
                TryReadBandStatistics(band0, out statsMin, out statsMax);
            }

            var props = raster as IRasterProps ?? band0 as IRasterProps;
            double[] noDataList = props != null ? ExtractNoDataValues(SafeGetNoData(props)) : new double[0];
            var values = new List<double>();
            bool isSampled = false;

            if (props != null)
            {
                try
                {
                    int width = props.Width;
                    int height = props.Height;
                    if (width > 0 && height > 0)
                    {
                        isSampled = (long)width * height > FullReadPixelLimit;
                        ReadRasterValues(raster, width, height, noDataList, isSampled, values);
                    }
                }
                catch
                {
                    // fallback bên dưới nếu không đọc được PixelBlock trực tiếp
                }
            }

            // Nếu mẫu lấy ngẫu nhiên rơi toàn vào vùng NoData, thử tính thống kê trực tiếp từ band.
            if (values.Count == 0 && (!statsMin.HasValue || !statsMax.HasValue) && band0 != null)
            {
                try
                {
                    band0.ComputeStatsAndHist();
                    TryReadBandStatistics(band0, out statsMin, out statsMax);
                }
                catch
                {
                    // bỏ qua nếu raster chỉ đọc hoặc không hỗ trợ ComputeStatsAndHist
                }
            }

            if (values.Count == 0 && (!statsMin.HasValue || !statsMax.HasValue))
            {
                errorMessage = NoValidPixelDataError;
                return false;
            }

            values.Sort();

            double minVal = values.Count > 0 ? values[0] : statsMin.Value;
            double maxVal = values.Count > 0 ? values[values.Count - 1] : statsMax.Value;
            if (statsMin.HasValue && statsMin.Value < minVal) minVal = statsMin.Value;
            if (statsMax.HasValue && statsMax.Value > maxVal) maxVal = statsMax.Value;

            if (values.Count == 0)
            {
                // Chỉ có thống kê Min/Max từ metadata -> sinh lưới điểm đại diện cho khoảng đều.
                values.Add(minVal);
                if (maxVal > minVal) values.Add(maxVal);
            }

            sampleData = new RasterSampleData
            {
                MinValue = minVal,
                MaxValue = maxVal,
                SortedValues = values,
                IsSampled = isSampled
            };
            return true;
        }

        public static List<RasterClassItem> BuildStretchPreview(
            RasterSampleData sampleData,
            int paletteIndex)
        {
            var items = new List<RasterClassItem>();
            Color[] stops = GetPaletteStops(paletteIndex);
            double minVal = sampleData != null ? sampleData.MinValue : 0.0;
            double maxVal = sampleData != null ? sampleData.MaxValue : 1.0;

            int n = stops.Length;
            string[] stageNames = BuildStretchStageLabels(n);
            for (int i = 0; i < n; i++)
            {
                double t0 = (double)i / n;
                double t1 = (double)(i + 1) / n;
                double fromVal = minVal + (maxVal - minVal) * t0;
                double toVal = minVal + (maxVal - minVal) * t1;
                items.Add(new RasterClassItem
                {
                    Color = stops[i],
                    FromValue = fromVal,
                    ToValue = toVal,
                    Label = stageNames[i]
                });
            }

            return items;
        }

        public static List<RasterClassItem> BuildClassifyPreview(
            RasterSampleData sampleData,
            int paletteIndex,
            int classCount,
            ClassificationMethod method)
        {
            var items = new List<RasterClassItem>();
            if (sampleData == null || sampleData.SortedValues.Count == 0)
            {
                return items;
            }

            int requestedClasses = Math.Max(MinClassCount, Math.Min(MaxClassCount, classCount));

            List<double> sorted = sampleData.SortedValues;
            List<double> upperBounds;
            if (sorted.Count == 2 && sampleData.MaxValue > sampleData.MinValue)
            {
                // Trường hợp chỉ có thống kê Min/Max: chia khoảng đều.
                upperBounds = VectorSymbologyService.ComputeUpperBounds(
                    sorted, requestedClasses, ClassificationMethod.EqualInterval);
            }
            else
            {
                upperBounds = VectorSymbologyService.ComputeUpperBounds(sorted, requestedClasses, method);
                if (upperBounds.Count > 0)
                {
                    upperBounds[upperBounds.Count - 1] = Math.Max(upperBounds[upperBounds.Count - 1], sampleData.MaxValue);
                }
            }

            int actualCount = upperBounds.Count;
            Color[] colors = SamplePalette(paletteIndex, actualCount);
            double prev = sampleData.MinValue;
            for (int i = 0; i < actualCount; i++)
            {
                double upper = upperBounds[i];
                items.Add(new RasterClassItem
                {
                    Color = colors[i],
                    FromValue = prev,
                    ToValue = upper,
                    Label = FormatRange(prev, upper)
                });
                prev = upper;
            }

            return items;
        }

        public static bool ApplySymbology(
            IRasterLayer layer,
            RasterSymbologyType type,
            int paletteIndex,
            int transparency,
            RasterSampleData sampleData,
            IList<RasterClassItem> classifyItems,
            out string errorMessage)
        {
            errorMessage = null;

            if (!IsValidRasterLayer(layer))
            {
                errorMessage = InvalidLayerError;
                return false;
            }

            if (transparency < MinTransparency || transparency > MaxTransparency)
            {
                errorMessage = InvalidTransparencyError;
                return false;
            }

            IRaster raster = layer.Raster;
            try
            {
                if (type == RasterSymbologyType.Stretch)
                {
                    var stretchRenderer = new RasterStretchColorRampRendererClass();
                    var rasterRenderer = (IRasterRenderer)stretchRenderer;
                    rasterRenderer.Raster = raster;

                    stretchRenderer.BandIndex = 0;
                    stretchRenderer.ColorRamp = BuildMultiPartColorRamp(paletteIndex);

                    if (stretchRenderer is IRasterStretch2 stretch2)
                    {
                        stretch2.StretchType = esriRasterStretchTypesEnum.esriRasterStretch_MinimumMaximum;
                    }

                    if (sampleData != null)
                    {
                        stretchRenderer.LabelLow = FormatNumber(sampleData.MinValue);
                        stretchRenderer.LabelHigh = FormatNumber(sampleData.MaxValue);
                    }

                    rasterRenderer.Update();
                    layer.Renderer = rasterRenderer;
                }
                else
                {
                    if (classifyItems == null || classifyItems.Count == 0)
                    {
                        errorMessage = EmptyClassListError;
                        return false;
                    }

                    var classifyRenderer = new RasterClassifyColorRampRendererClass();
                    var rasterRenderer = (IRasterRenderer)classifyRenderer;
                    rasterRenderer.Raster = raster;
                    classifyRenderer.ClassCount = classifyItems.Count;

                    // Gọi Update() trước khi gán các ngưỡng / ký hiệu tùy chỉnh để ArcObjects khởi tạo mảng nội bộ.
                    rasterRenderer.Update();

                    classifyRenderer.set_Break(0, classifyItems[0].FromValue);
                    for (int i = 0; i < classifyItems.Count; i++)
                    {
                        RasterClassItem item = classifyItems[i];
                        classifyRenderer.set_Break(i + 1, item.ToValue);
                        classifyRenderer.set_Symbol(i, CreateSolidFillSymbol(item.Color));
                        classifyRenderer.set_Label(
                            i,
                            string.IsNullOrWhiteSpace(item.Label)
                                ? FormatRange(item.FromValue, item.ToValue)
                                : item.Label.Trim());
                    }

                    layer.Renderer = rasterRenderer;
                }

                if (layer is ILayerEffects effects)
                {
                    effects.Transparency = (short)transparency;
                }

                return true;
            }
            catch (COMException ex)
            {
                errorMessage = "Không thể áp dụng kiểu hiển thị cho lớp raster.\nChi tiết: " + ex.Message;
                return false;
            }
            catch (Exception ex)
            {
                errorMessage = "Không thể áp dụng kiểu hiển thị cho lớp raster.\nChi tiết: " + ex.Message;
                return false;
            }
        }

        public static Color[] GetPaletteStops(int paletteIndex)
        {
            int idx = Math.Max(0, Math.Min(ColorPalettes.Length - 1, paletteIndex));
            return (Color[])ColorPalettes[idx].Clone();
        }

        public static Color[] SamplePalette(int paletteIndex, int count)
        {
            if (count <= 0) return new Color[0];
            Color[] stops = GetPaletteStops(paletteIndex);

            var result = new Color[count];
            if (count == 1)
            {
                result[0] = stops[stops.Length / 2];
                return result;
            }

            for (int i = 0; i < count; i++)
            {
                double t = (double)i / (count - 1);
                result[i] = InterpolateStops(stops, t);
            }
            return result;
        }

        public static string FormatNumber(double value)
        {
            if (!ArcComHelper.IsFinite(value)) return "—";
            double abs = Math.Abs(value);
            if (abs >= 1000)
            {
                return Math.Abs(value - Math.Round(value)) < 1e-6
                    ? value.ToString("N0", CultureInfo.InvariantCulture)
                    : value.ToString("N2", CultureInfo.InvariantCulture);
            }
            return value.ToString("0.00", CultureInfo.InvariantCulture);
        }

        public static string FormatRange(double fromVal, double toVal)
        {
            return string.Format("{0} – {1}", FormatNumber(fromVal), FormatNumber(toVal));
        }

        private static IColorRamp BuildMultiPartColorRamp(int paletteIndex)
        {
            Color[] stops = GetPaletteStops(paletteIndex);
            var multiRamp = new MultiPartColorRampClass();
            int segments = stops.Length - 1;
            int partSize = Math.Max(2, (int)Math.Ceiling(256.0 / segments));

            for (int i = 0; i < segments; i++)
            {
                var part = new AlgorithmicColorRampClass
                {
                    Algorithm = esriColorRampAlgorithm.esriCIELabAlgorithm,
                    FromColor = ToRgbColor(stops[i]),
                    ToColor = ToRgbColor(stops[i + 1]),
                    Size = partSize
                };
                bool ok;
                part.CreateRamp(out ok);
                multiRamp.AddRamp(part);
            }

            return multiRamp;
        }

        private static ISymbol CreateSolidFillSymbol(Color color)
        {
            var outline = new SimpleLineSymbolClass
            {
                Style = esriSimpleLineStyle.esriSLSNull,
                Width = 0
            };

            return new SimpleFillSymbolClass
            {
                Style = esriSimpleFillStyle.esriSFSSolid,
                Color = ToRgbColor(color),
                Outline = outline
            };
        }

        private static IRgbColor ToRgbColor(Color color)
        {
            return new RgbColorClass
            {
                Red = color.R,
                Green = color.G,
                Blue = color.B,
                UseWindowsDithering = true
            };
        }

        private static Color ExtractFillColor(ISymbol symbol, Color fallback)
        {
            if (symbol == null) return fallback;
            try
            {
                if (symbol is ISimpleFillSymbol fill && fill.Color != null)
                {
                    if (fill.Color is IRgbColor rgb)
                    {
                        return Color.FromArgb(ClampByte(rgb.Red), ClampByte(rgb.Green), ClampByte(rgb.Blue));
                    }
                    return ColorTranslator.FromOle(fill.Color.RGB);
                }
            }
            catch
            {
                // giữ màu mặc định nếu không đọc được symbol
            }
            return fallback;
        }

        private static Color InterpolateStops(Color[] stops, double t)
        {
            t = Math.Max(0.0, Math.Min(1.0, t));
            double scaled = t * (stops.Length - 1);
            int low = (int)Math.Floor(scaled);
            int high = Math.Min(stops.Length - 1, low + 1);
            double frac = scaled - low;

            int r = (int)Math.Round(stops[low].R + (stops[high].R - stops[low].R) * frac);
            int g = (int)Math.Round(stops[low].G + (stops[high].G - stops[low].G) * frac);
            int b = (int)Math.Round(stops[low].B + (stops[high].B - stops[low].B) * frac);
            return Color.FromArgb(ClampByte(r), ClampByte(g), ClampByte(b));
        }

        private static int ClampByte(int value)
        {
            return value < 0 ? 0 : (value > 255 ? 255 : value);
        }

        private static IRasterBand GetFirstBand(IRaster raster)
        {
            var bands = raster as IRasterBandCollection;
            if (bands == null || bands.Count == 0) return null;
            try
            {
                return bands.Item(0);
            }
            catch
            {
                return null;
            }
        }

        private static void TryReadBandStatistics(IRasterBand band, out double? minVal, out double? maxVal)
        {
            minVal = null;
            maxVal = null;
            if (band == null) return;

            try
            {
                IRasterStatistics stats = band.Statistics;
                if (stats != null && ArcComHelper.IsFinite(stats.Minimum) && ArcComHelper.IsFinite(stats.Maximum))
                {
                    if (stats.Maximum >= stats.Minimum)
                    {
                        minVal = stats.Minimum;
                        maxVal = stats.Maximum;
                    }
                }
            }
            catch
            {
                // bỏ qua nếu band chưa có thống kê sẵn
            }
        }

        private static object SafeGetNoData(IRasterProps props)
        {
            try
            {
                return props.NoDataValue;
            }
            catch
            {
                return null;
            }
        }

        private static double[] ExtractNoDataValues(object raw)
        {
            if (raw == null || raw == DBNull.Value) return new double[0];

            var list = new List<double>();
            var array = raw as Array;
            if (array != null)
            {
                foreach (object item in array)
                {
                    TryAddDouble(item, list);
                }
            }
            else
            {
                TryAddDouble(raw, list);
            }
            return list.ToArray();
        }

        private static void TryAddDouble(object raw, List<double> target)
        {
            if (raw == null || raw == DBNull.Value) return;
            try
            {
                double d = Convert.ToDouble(raw, CultureInfo.InvariantCulture);
                if (ArcComHelper.IsFinite(d)) target.Add(d);
            }
            catch
            {
                // bỏ qua giá trị không chuyển đổi được
            }
        }

        private static bool IsNoData(double value, double[] noDataList)
        {
            for (int i = 0; i < noDataList.Length; i++)
            {
                double nd = noDataList[i];
                double tol = 1e-6 * Math.Max(1.0, Math.Abs(nd));
                if (Math.Abs(value - nd) <= tol) return true;
            }
            return false;
        }

        private static void ReadRasterValues(
            IRaster raster,
            int width,
            int height,
            double[] noDataList,
            bool isSampled,
            List<double> output)
        {
            if (!isSampled)
            {
                ReadTile(raster, 0, 0, width, height, noDataList, output);
                return;
            }

            int tileW = Math.Min(SampleTileSize, width);
            int tileH = Math.Min(SampleTileSize, height);
            int cols = Math.Max(1, Math.Min(SampleGridDim, width / Math.Max(1, tileW)));
            int rows = Math.Max(1, Math.Min(SampleGridDim, height / Math.Max(1, tileH)));

            for (int r = 0; r < rows; r++)
            {
                int y = rows == 1 ? 0 : (int)Math.Round((double)r * (height - tileH) / (rows - 1));
                for (int c = 0; c < cols; c++)
                {
                    int x = cols == 1 ? 0 : (int)Math.Round((double)c * (width - tileW) / (cols - 1));
                    ReadTile(raster, x, y, tileW, tileH, noDataList, output);
                }
            }
        }

        private static void ReadTile(
            IRaster raster,
            int startX,
            int startY,
            int blockWidth,
            int blockHeight,
            double[] noDataList,
            List<double> output)
        {
            IPnt size = null;
            IPnt tlc = null;
            IPixelBlock block = null;
            try
            {
                size = new PntClass();
                size.SetCoords(blockWidth, blockHeight);
                block = raster.CreatePixelBlock(size);

                tlc = new PntClass();
                tlc.SetCoords(startX, startY);
                raster.Read(tlc, block);

                var pb3 = block as IPixelBlock3;
                if (pb3 == null) return;

                int actualW = block.Width;
                int actualH = block.Height;
                for (int y = 0; y < actualH; y++)
                {
                    for (int x = 0; x < actualW; x++)
                    {
                        object raw = pb3.GetVal(0, x, y);
                        if (raw == null || raw == DBNull.Value) continue;

                        double d;
                        try
                        {
                            d = Convert.ToDouble(raw, CultureInfo.InvariantCulture);
                        }
                        catch
                        {
                            continue;
                        }

                        if (!ArcComHelper.IsFinite(d) || IsNoData(d, noDataList)) continue;
                        output.Add(d);
                    }
                }
            }
            finally
            {
                ArcComHelper.ReleaseComObject(block);
                ArcComHelper.ReleaseComObject(tlc);
                ArcComHelper.ReleaseComObject(size);
            }
        }

        private static string[] BuildStretchStageLabels(int count)
        {
            var labels = new string[count];
            for (int i = 0; i < count; i++)
            {
                if (i == 0) labels[i] = "Giá trị thấp";
                else if (i == count - 1) labels[i] = "Giá trị cao";
                else if (count % 2 == 1 && i == count / 2) labels[i] = "Trung bình";
                else labels[i] = "Chuyển tiếp " + (i + 1);
            }
            return labels;
        }
    }
}
