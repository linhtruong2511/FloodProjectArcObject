using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using ESRI.ArcGIS.Carto;
using ESRI.ArcGIS.Display;
using ESRI.ArcGIS.Geodatabase;
using FloodProject.Utils;

namespace FloodProject.Services
{
    public sealed class LayerLabelSettings
    {
        public bool Enabled { get; set; }
        public string FieldName { get; set; }
        public string FontName { get; set; } = "Times New Roman";
        public double FontSize { get; set; } = 10.0;
        public bool Bold { get; set; }
        public bool Italic { get; set; }
        public Color TextColor { get; set; } = Color.Black;
    }

    /// <summary>
    /// Cung cấp nghiệp vụ ghi nhãn đối tượng (Labeling) cho lớp Vector (UC04.2 / NT-10):
    /// bật/tắt nhãn, đọc cấu hình nhãn hiện tại, lấy chuỗi mẫu xem trước và áp dụng
    /// ILabelEngineLayerProperties + ITextSymbol bằng ArcObjects.
    /// Chỉ thay đổi hiển thị trong tài liệu bản đồ, không tác động tới dữ liệu nguồn.
    /// </summary>
    public static class LayerLabelService
    {
        public const double MinFontSize = 6.0;
        public const double MaxFontSize = 72.0;
        public const string DefaultFontName = "Times New Roman";
        public const string InvalidLayerError = "Lớp hiện tại không phải là lớp vector hợp lệ.";
        public const string MissingFieldError = "Vui lòng chọn trường nhãn.";
        public const string NoSampleDataText = "(Chưa có dữ liệu nhãn)";
        public const string DisabledPreviewText = "(Nhãn đang tắt)";

        private const int MaxSampleCount = 3;

        public static string SuggestPreferredLabelField(IList<FieldOption> fields)
        {
            if (fields == null || fields.Count == 0) return null;

            string[] keywords =
            {
                "tenxa", "tenduong", "ten", "name", "maphuongan", "phuongan", "ma", "code", "label", "title"
            };

            foreach (string keyword in keywords)
            {
                foreach (FieldOption f in fields)
                {
                    string name = (f.Name ?? string.Empty).ToLowerInvariant();
                    if (name.Contains(keyword))
                    {
                        return f.Name;
                    }
                }
            }

            FieldOption firstText = fields.FirstOrDefault(f => f.FieldType == esriFieldType.esriFieldTypeString);
            return firstText != null ? firstText.Name : fields[0].Name;
        }

        public static LayerLabelSettings ReadCurrentLabels(IFeatureLayer layer)
        {
            var settings = new LayerLabelSettings
            {
                Enabled = false,
                FontName = DefaultFontName,
                FontSize = 10.0,
                Bold = false,
                Italic = false,
                TextColor = Color.Black
            };

            var geoLayer = layer as IGeoFeatureLayer;
            if (geoLayer == null) return settings;

            try
            {
                settings.Enabled = geoLayer.DisplayAnnotation;
            }
            catch
            {
                settings.Enabled = false;
            }

            try
            {
                IAnnotateLayerPropertiesCollection propsCol = geoLayer.AnnotationProperties;
                if (propsCol == null || propsCol.Count == 0) return settings;

                IAnnotateLayerProperties annotProps;
                IElementCollection placed;
                IElementCollection unplaced;
                propsCol.QueryItem(0, out annotProps, out placed, out unplaced);

                var labelProps = annotProps as ILabelEngineLayerProperties;
                if (labelProps == null) return settings;

                settings.FieldName = ExtractFieldName(labelProps.Expression);

                ITextSymbol textSymbol = labelProps.Symbol;
                if (textSymbol != null)
                {
                    if (textSymbol.Size >= MinFontSize && textSymbol.Size <= MaxFontSize)
                    {
                        settings.FontSize = textSymbol.Size;
                    }

                    settings.TextColor = FromIColor(textSymbol.Color, Color.Black);

                    stdole.IFontDisp font = textSymbol.Font;
                    if (font != null)
                    {
                        if (!string.IsNullOrWhiteSpace(font.Name))
                        {
                            settings.FontName = font.Name;
                        }
                        settings.Bold = font.Bold;
                        settings.Italic = font.Italic;
                        double dispSize = Convert.ToDouble(font.Size, CultureInfo.InvariantCulture);
                        if (dispSize >= MinFontSize && dispSize <= MaxFontSize)
                        {
                            settings.FontSize = dispSize;
                        }
                    }
                }
            }
            catch
            {
                // giữ giá trị mặc định nếu không đọc hết thuộc tính nhãn hiện tại
            }

            return settings;
        }

        public static string GetSampleLabelText(IFeatureLayer layer, string fieldName)
        {
            if (!VectorSymbologyService.IsValidGeoFeatureLayer(layer) || string.IsNullOrWhiteSpace(fieldName))
            {
                return NoSampleDataText;
            }

            IFeatureClass fc = layer.FeatureClass;
            int fieldIndex = fc.FindField(fieldName);
            if (fieldIndex < 0)
            {
                return NoSampleDataText;
            }

            var samples = new List<string>(MaxSampleCount);
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            IFeatureCursor cursor = null;
            IQueryFilter filter = null;
            try
            {
                filter = new QueryFilterClass { SubFields = fieldName };
                cursor = fc.Search(filter, true);
                IFeature feature;
                while ((feature = cursor.NextFeature()) != null && samples.Count < MaxSampleCount)
                {
                    object raw = feature.get_Value(fieldIndex);
                    if (raw == null || raw == DBNull.Value) continue;

                    string text = Convert.ToString(raw, CultureInfo.CurrentCulture);
                    if (string.IsNullOrWhiteSpace(text)) continue;

                    text = text.Trim();
                    if (seen.Add(text))
                    {
                        samples.Add(text);
                    }
                }
            }
            catch
            {
                // trả về mẫu đã đọc được nếu gặp lỗi
            }
            finally
            {
                ArcComHelper.ReleaseComObject(cursor);
                ArcComHelper.ReleaseComObject(filter);
            }

            return samples.Count > 0 ? string.Join(" · ", samples) : NoSampleDataText;
        }

        public static bool ApplyLabels(
            IFeatureLayer layer,
            LayerLabelSettings settings,
            out string errorMessage)
        {
            errorMessage = null;

            if (!VectorSymbologyService.IsValidGeoFeatureLayer(layer))
            {
                errorMessage = InvalidLayerError;
                return false;
            }

            if (settings == null)
            {
                errorMessage = "Cấu hình nhãn không hợp lệ.";
                return false;
            }

            var geoLayer = (IGeoFeatureLayer)layer;

            try
            {
                if (!settings.Enabled)
                {
                    // Tắt hiển thị nhãn nhưng giữ nguyên thiết lập trước đó để mở lại không bị mất cấu hình.
                    geoLayer.DisplayAnnotation = false;
                    return true;
                }

                string fieldName = (settings.FieldName ?? string.Empty).Trim();
                if (fieldName.Length == 0)
                {
                    errorMessage = MissingFieldError;
                    return false;
                }

                IFeatureClass fc = layer.FeatureClass;
                if (fc.FindField(fieldName) < 0)
                {
                    errorMessage = "Không tìm thấy trường \"" + fieldName + "\" trong lớp.";
                    return false;
                }

                double fontSize = Math.Max(MinFontSize, Math.Min(MaxFontSize, settings.FontSize));
                string fontName = string.IsNullOrWhiteSpace(settings.FontName) ? DefaultFontName : settings.FontName;

                IAnnotateLayerPropertiesCollection propsCol = geoLayer.AnnotationProperties;
                if (propsCol == null)
                {
                    propsCol = new AnnotateLayerPropertiesCollectionClass();
                    geoLayer.AnnotationProperties = propsCol;
                }

                ILabelEngineLayerProperties labelProps = null;
                if (propsCol.Count > 0)
                {
                    IAnnotateLayerProperties existing;
                    IElementCollection placed;
                    IElementCollection unplaced;
                    propsCol.QueryItem(0, out existing, out placed, out unplaced);
                    labelProps = existing as ILabelEngineLayerProperties;
                }

                bool needAdd = false;
                if (labelProps == null)
                {
                    propsCol.Clear();
                    labelProps = new LabelEngineLayerPropertiesClass();
                    needAdd = true;
                }

                labelProps.IsExpressionSimple = true;
                labelProps.Expression = "[" + fieldName + "]";

                ITextSymbol textSymbol = BuildTextSymbol(fontName, fontSize, settings.Bold, settings.Italic, settings.TextColor);
                labelProps.Symbol = textSymbol;

                var annot = (IAnnotateLayerProperties)labelProps;
                annot.DisplayAnnotation = true;

                if (needAdd)
                {
                    propsCol.Add(annot);
                }

                geoLayer.DisplayAnnotation = true;
                return true;
            }
            catch (COMException ex)
            {
                errorMessage = "Không thể áp dụng nhãn cho lớp.\nChi tiết: " + ex.Message;
                return false;
            }
            catch (Exception ex)
            {
                errorMessage = "Không thể áp dụng nhãn cho lớp.\nChi tiết: " + ex.Message;
                return false;
            }
        }

        private static ITextSymbol BuildTextSymbol(
            string fontName,
            double fontSize,
            bool bold,
            bool italic,
            Color textColor)
        {
            var textSymbol = new TextSymbolClass();

            stdole.IFontDisp font = textSymbol.Font;
            if (font != null)
            {
                font.Name = fontName;
                font.Bold = bold;
                font.Italic = italic;
                font.Size = (decimal)fontSize;
                textSymbol.Font = font;
            }

            textSymbol.Size = fontSize;
            textSymbol.Color = new RgbColorClass
            {
                Red = textColor.R,
                Green = textColor.G,
                Blue = textColor.B,
                UseWindowsDithering = true
            };

            return textSymbol;
        }

        private static string ExtractFieldName(string expression)
        {
            if (string.IsNullOrWhiteSpace(expression)) return null;

            string trimmed = expression.Trim();
            if (trimmed.StartsWith("[", StringComparison.Ordinal) && trimmed.EndsWith("]", StringComparison.Ordinal) && trimmed.Length > 2)
            {
                return trimmed.Substring(1, trimmed.Length - 2).Trim();
            }

            return trimmed;
        }

        private static Color FromIColor(IColor arcColor, Color fallback)
        {
            if (arcColor == null) return fallback;
            try
            {
                if (arcColor is IRgbColor rgb)
                {
                    return Color.FromArgb(
                        ClampByte(rgb.Red),
                        ClampByte(rgb.Green),
                        ClampByte(rgb.Blue));
                }

                return ColorTranslator.FromOle(arcColor.RGB);
            }
            catch
            {
                return fallback;
            }
        }

        private static int ClampByte(int value)
        {
            return value < 0 ? 0 : (value > 255 ? 255 : value);
        }
    }
}
