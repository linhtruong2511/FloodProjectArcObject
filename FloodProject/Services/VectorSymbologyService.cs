using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using ESRI.ArcGIS.Carto;
using ESRI.ArcGIS.Display;
using ESRI.ArcGIS.Geodatabase;
using ESRI.ArcGIS.Geometry;
using FloodProject.Utils;

namespace FloodProject.Services
{
    public enum VectorSymbologyType
    {
        Simple,
        UniqueValue,
        ClassBreaks
    }

    public enum ClassificationMethod
    {
        EqualInterval,
        Quantile,
        NaturalBreaks
    }

    public sealed class FieldOption
    {
        public string Name { get; set; }
        public string AliasName { get; set; }
        public esriFieldType FieldType { get; set; }
        public bool IsNumeric { get; set; }

        public override string ToString()
        {
            return Name ?? string.Empty;
        }
    }

    public sealed class VectorSymbolItem
    {
        public Color Color { get; set; }
        /// <summary>Khóa chuỗi dùng cho UniqueValueRenderer.AddValue (null nếu là nhóm Mặc định/Khác).</summary>
        public string RawValue { get; set; }
        public bool IsDefaultGroup { get; set; }
        public bool IsNullGroup { get; set; }
        public string DisplayValue { get; set; }
        public string Label { get; set; }
        public int FeatureCount { get; set; }
        public double MinValue { get; set; }
        public double MaxValue { get; set; }
    }

    public sealed class VectorSymbologyState
    {
        public VectorSymbologyType Type { get; set; }
        public string FieldName { get; set; }
        public int ClassCount { get; set; } = 4;
        public ClassificationMethod Method { get; set; } = ClassificationMethod.EqualInterval;
        public int ColorRampIndex { get; set; }
        public Color SimpleColor { get; set; } = Color.FromArgb(46, 117, 182);
        public double SymbolSize { get; set; } = 2;
        public List<VectorSymbolItem> ExistingItems { get; set; } = new List<VectorSymbolItem>();
    }

    /// <summary>
    /// Cung cấp nghiệp vụ thiết lập ký hiệu lớp Vector (UC04.1 / NT-09):
    /// Ký hiệu đơn (Simple), Giá trị duy nhất (Unique Value cho loại đất, cấp đường OSM...),
    /// và Phân cấp (Class Breaks cho diện tích ngập, dân số...) bằng ArcObjects.
    /// Chỉ thay đổi renderer trong tài liệu bản đồ, không tác động tới dữ liệu nguồn.
    /// </summary>
    public static class VectorSymbologyService
    {
        public const int MaxUniqueValues = 200;
        public const int MinClassCount = 2;
        public const int MaxClassCount = 10;

        public const string NonNumericFieldError =
            "Kiểu Phân cấp chỉ nhận trường số. Vui lòng chọn trường số (ví dụ: DienTichNgap, DanSo).";
        public const string MissingFieldError = "Vui lòng chọn trường ký hiệu.";
        public const string InvalidLayerError = "Lớp hiện tại không phải là lớp vector hợp lệ.";
        public const string NoNumericValuesError = "Trường đã chọn không có giá trị số hợp lệ để phân cấp.";
        public const string UnsupportedGeometryError = "Không hỗ trợ thiết lập ký hiệu cho loại hình học này.";
        public const string EmptySymbolListError = "Chưa có danh sách ký hiệu hợp lệ để áp dụng.";

        private const int MaxJenksBins = 400;

        private static readonly Color[][] ColorRamps =
        {
            // 0: Xanh lục → Đỏ
            new[]
            {
                ColorTranslator.FromHtml("#1A9850"),
                ColorTranslator.FromHtml("#A6D96A"),
                ColorTranslator.FromHtml("#FEE08B"),
                ColorTranslator.FromHtml("#FDAE61"),
                ColorTranslator.FromHtml("#D73027")
            },
            // 1: Xanh dương → Đỏ
            new[]
            {
                ColorTranslator.FromHtml("#2C7BB6"),
                ColorTranslator.FromHtml("#ABD9E9"),
                ColorTranslator.FromHtml("#FFFFBF"),
                ColorTranslator.FromHtml("#FDAE61"),
                ColorTranslator.FromHtml("#D7191C")
            },
            // 2: Cam
            new[]
            {
                ColorTranslator.FromHtml("#FFF5EB"),
                ColorTranslator.FromHtml("#FDD0A2"),
                ColorTranslator.FromHtml("#FD8D3C"),
                ColorTranslator.FromHtml("#D94801"),
                ColorTranslator.FromHtml("#7F2704")
            },
            // 3: Xám
            new[]
            {
                ColorTranslator.FromHtml("#F0F0F0"),
                ColorTranslator.FromHtml("#BDBDBD"),
                ColorTranslator.FromHtml("#878787"),
                ColorTranslator.FromHtml("#525252"),
                ColorTranslator.FromHtml("#252525")
            }
        };

        private static readonly Dictionary<string, OsmRoadMeta> OsmRoadLabels =
            new Dictionary<string, OsmRoadMeta>(StringComparer.OrdinalIgnoreCase)
            {
                { "motorway", new OsmRoadMeta(0, "Đường cao tốc") },
                { "motorway_link", new OsmRoadMeta(1, "Nhánh cao tốc") },
                { "trunk", new OsmRoadMeta(2, "Đường trục chính") },
                { "trunk_link", new OsmRoadMeta(3, "Nhánh trục chính") },
                { "primary", new OsmRoadMeta(4, "Đường cấp 1") },
                { "primary_link", new OsmRoadMeta(5, "Nhánh cấp 1") },
                { "secondary", new OsmRoadMeta(6, "Đường cấp 2") },
                { "secondary_link", new OsmRoadMeta(7, "Nhánh cấp 2") },
                { "tertiary", new OsmRoadMeta(8, "Đường cấp 3") },
                { "tertiary_link", new OsmRoadMeta(9, "Nhánh cấp 3") },
                { "unclassified", new OsmRoadMeta(10, "Đường chưa phân loại") },
                { "residential", new OsmRoadMeta(11, "Đường nội thị") },
                { "living_street", new OsmRoadMeta(12, "Đường khu dân cư") },
                { "service", new OsmRoadMeta(13, "Đường dịch vụ") },
                { "track", new OsmRoadMeta(14, "Đường đất") },
                { "footway", new OsmRoadMeta(15, "Đường đi bộ") },
                { "path", new OsmRoadMeta(16, "Đường mòn") },
                { "cycleway", new OsmRoadMeta(17, "Đường xe đạp") }
            };

        private static readonly Dictionary<string, string> LandUseLabels =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { "residential", "Đất ở / dân cư" },
                { "commercial", "Đất thương mại" },
                { "industrial", "Đất công nghiệp" },
                { "retail", "Đất dịch vụ thương mại" },
                { "agricultural", "Đất nông nghiệp" },
                { "farmland", "Đất trồng trọt" },
                { "orchard", "Đất vườn cây ăn quả" },
                { "forest", "Đất rừng" },
                { "wood", "Đất rừng tự nhiên" },
                { "grass", "Đất cỏ / cây xanh" },
                { "meadow", "Đồng cỏ" },
                { "park", "Công viên / cây xanh" },
                { "recreation_ground", "Khu vui chơi giải trí" },
                { "cemetery", "Nghĩa trang" },
                { "water", "Mặt nước" },
                { "riverbank", "Sông / mặt nước" },
                { "reservoir", "Hồ chứa" },
                { "wetland", "Đất ngập nước" },
                { "construction", "Đất xây dựng" },
                { "quarry", "Mỏ khai thác" },
                { "military", "Đất quốc phòng" },
                { "allotments", "Đất canh tác nhỏ" },
                { "dat_o", "Đất ở" },
                { "dato", "Đất ở" },
                { "dat_nn", "Đất nông nghiệp" },
                { "datnn", "Đất nông nghiệp" },
                { "dat_rung", "Đất rừng" },
                { "datrung", "Đất rừng" },
                { "dat_cn", "Đất công nghiệp" },
                { "datcn", "Đất công nghiệp" },
                { "mat_nuoc", "Mặt nước" },
                { "matnuoc", "Mặt nước" }
            };

        private struct OsmRoadMeta
        {
            public readonly int Order;
            public readonly string Label;

            public OsmRoadMeta(int order, string label)
            {
                Order = order;
                Label = label;
            }
        }

        private struct WeightedValue
        {
            public double Value;
            public int Weight;

            public WeightedValue(double value, int weight)
            {
                Value = value;
                Weight = weight;
            }
        }

        public static bool IsValidGeoFeatureLayer(IFeatureLayer layer)
        {
            if (layer == null) return false;
            try
            {
                return (layer is IGeoFeatureLayer) && layer.FeatureClass != null;
            }
            catch
            {
                return false;
            }
        }

        public static esriGeometryType GetGeometryType(IFeatureLayer layer)
        {
            if (layer == null) return esriGeometryType.esriGeometryNull;
            try
            {
                IFeatureClass fc = layer.FeatureClass;
                return fc != null ? fc.ShapeType : esriGeometryType.esriGeometryNull;
            }
            catch
            {
                return esriGeometryType.esriGeometryNull;
            }
        }

        public static bool IsSupportedGeometry(esriGeometryType shapeType)
        {
            return shapeType == esriGeometryType.esriGeometryPoint
                || shapeType == esriGeometryType.esriGeometryMultipoint
                || shapeType == esriGeometryType.esriGeometryPolyline
                || shapeType == esriGeometryType.esriGeometryLine
                || shapeType == esriGeometryType.esriGeometryPolygon;
        }

        public static double GetDefaultSymbolSize(esriGeometryType shapeType)
        {
            switch (shapeType)
            {
                case esriGeometryType.esriGeometryPoint:
                case esriGeometryType.esriGeometryMultipoint:
                    return 6;
                case esriGeometryType.esriGeometryPolyline:
                case esriGeometryType.esriGeometryLine:
                    return 2;
                case esriGeometryType.esriGeometryPolygon:
                default:
                    return 1;
            }
        }

        public static string GetSymbolSizeCaption(esriGeometryType shapeType)
        {
            switch (shapeType)
            {
                case esriGeometryType.esriGeometryPoint:
                case esriGeometryType.esriGeometryMultipoint:
                    return "Cỡ điểm:";
                case esriGeometryType.esriGeometryPolyline:
                case esriGeometryType.esriGeometryLine:
                    return "Độ rộng nét:";
                case esriGeometryType.esriGeometryPolygon:
                    return "Độ dày viền:";
                default:
                    return "Độ rộng nét / cỡ điểm:";
            }
        }

        public static bool IsNumericFieldType(esriFieldType fieldType)
        {
            return fieldType == esriFieldType.esriFieldTypeSmallInteger
                || fieldType == esriFieldType.esriFieldTypeInteger
                || fieldType == esriFieldType.esriFieldTypeSingle
                || fieldType == esriFieldType.esriFieldTypeDouble;
        }

        public static List<FieldOption> GetAttributeFields(IFeatureClass featureClass)
        {
            var result = new List<FieldOption>();
            if (featureClass == null) return result;

            try
            {
                IFields fields = featureClass.Fields;
                for (int i = 0; i < fields.FieldCount; i++)
                {
                    IField field = fields.get_Field(i);
                    if (field == null) continue;

                    esriFieldType ft = field.Type;
                    if (ft == esriFieldType.esriFieldTypeOID
                        || ft == esriFieldType.esriFieldTypeGeometry
                        || ft == esriFieldType.esriFieldTypeBlob
                        || ft == esriFieldType.esriFieldTypeRaster
                        || ft == esriFieldType.esriFieldTypeXML)
                    {
                        continue;
                    }

                    result.Add(new FieldOption
                    {
                        Name = field.Name,
                        AliasName = string.IsNullOrWhiteSpace(field.AliasName) ? field.Name : field.AliasName,
                        FieldType = ft,
                        IsNumeric = IsNumericFieldType(ft)
                    });
                }
            }
            catch
            {
                // trả về danh sách đã đọc được nếu gặp lỗi metadata
            }

            return result;
        }

        public static string SuggestPreferredField(IList<FieldOption> fields, VectorSymbologyType type)
        {
            if (fields == null || fields.Count == 0) return null;

            if (type == VectorSymbologyType.ClassBreaks)
            {
                string[] numericKeywords =
                {
                    "dientich", "ngap", "flood", "area", "danso", "pop", "population", "dosau", "depth", "value", "score"
                };

                FieldOption match = FindFieldByKeywords(fields, numericKeywords, requireNumeric: true);
                if (match != null) return match.Name;

                FieldOption firstNumeric = fields.FirstOrDefault(f => f.IsNumeric);
                return firstNumeric != null ? firstNumeric.Name : fields[0].Name;
            }

            if (type == VectorSymbologyType.UniqueValue)
            {
                string[] categoryKeywords =
                {
                    "loaiduong", "capduong", "highway", "fclass", "road", "loaidat", "landuse", "land_use", "loai", "type", "class"
                };

                FieldOption match = FindFieldByKeywords(fields, categoryKeywords, requireNumeric: false);
                if (match != null) return match.Name;

                FieldOption firstText = fields.FirstOrDefault(f => f.FieldType == esriFieldType.esriFieldTypeString);
                return firstText != null ? firstText.Name : fields[0].Name;
            }

            return fields[0].Name;
        }

        public static VectorSymbologyState ReadCurrentState(IFeatureLayer layer)
        {
            esriGeometryType shapeType = GetGeometryType(layer);
            var state = new VectorSymbologyState
            {
                Type = VectorSymbologyType.Simple,
                ClassCount = 4,
                Method = ClassificationMethod.EqualInterval,
                ColorRampIndex = 0,
                SimpleColor = Color.FromArgb(46, 117, 182),
                SymbolSize = GetDefaultSymbolSize(shapeType)
            };

            var geoLayer = layer as IGeoFeatureLayer;
            if (geoLayer == null) return state;

            IFeatureRenderer renderer = null;
            try
            {
                renderer = geoLayer.Renderer;
            }
            catch
            {
                return state;
            }

            if (renderer is ISimpleRenderer simpleRenderer)
            {
                state.Type = VectorSymbologyType.Simple;
                ExtractColorAndSize(simpleRenderer.Symbol, shapeType, out Color c, out double sz);
                state.SimpleColor = c;
                if (sz >= 1) state.SymbolSize = Math.Min(40, Math.Round(sz));
            }
            else if (renderer is IUniqueValueRenderer uvRenderer)
            {
                state.Type = VectorSymbologyType.UniqueValue;
                try
                {
                    if (uvRenderer.FieldCount > 0)
                    {
                        state.FieldName = uvRenderer.get_Field(0);
                    }

                    double? firstSize = null;
                    for (int i = 0; i < uvRenderer.ValueCount; i++)
                    {
                        string val = uvRenderer.get_Value(i);
                        ISymbol sym = uvRenderer.get_Symbol(val);
                        ExtractColorAndSize(sym, shapeType, out Color c, out double sz);
                        if (!firstSize.HasValue && sz >= 1) firstSize = sz;

                        state.ExistingItems.Add(new VectorSymbolItem
                        {
                            RawValue = val,
                            Color = c,
                            Label = uvRenderer.get_Label(val),
                            DisplayValue = string.IsNullOrEmpty(val) ? "<Trống>" : val
                        });
                    }

                    if (firstSize.HasValue)
                    {
                        state.SymbolSize = Math.Min(40, Math.Round(firstSize.Value));
                    }
                }
                catch
                {
                    // giữ trạng thái tối thiểu nếu renderer hiện tại không đọc hết được
                }
            }
            else if (renderer is IClassBreaksRenderer cbRenderer)
            {
                state.Type = VectorSymbologyType.ClassBreaks;
                try
                {
                    state.FieldName = cbRenderer.Field;
                    int count = cbRenderer.BreakCount;
                    if (count >= MinClassCount && count <= MaxClassCount)
                    {
                        state.ClassCount = count;
                    }

                    double? firstSize = null;
                    double prevBreak = cbRenderer.MinimumBreak;
                    for (int i = 0; i < count; i++)
                    {
                        double maxBreak = cbRenderer.get_Break(i);
                        ISymbol sym = cbRenderer.get_Symbol(i);
                        ExtractColorAndSize(sym, shapeType, out Color c, out double sz);
                        if (!firstSize.HasValue && sz >= 1) firstSize = sz;

                        state.ExistingItems.Add(new VectorSymbolItem
                        {
                            Color = c,
                            MinValue = prevBreak,
                            MaxValue = maxBreak,
                            DisplayValue = FormatRange(prevBreak, maxBreak),
                            Label = cbRenderer.get_Label(i)
                        });
                        prevBreak = maxBreak;
                    }

                    if (firstSize.HasValue)
                    {
                        state.SymbolSize = Math.Min(40, Math.Round(firstSize.Value));
                    }
                }
                catch
                {
                    // giữ trạng thái tối thiểu
                }
            }

            return state;
        }

        public static int GetFeatureCountSafe(IFeatureLayer layer)
        {
            if (layer == null) return 0;
            try
            {
                IFeatureClass fc = layer.FeatureClass;
                return fc != null ? fc.FeatureCount(null) : 0;
            }
            catch
            {
                return 0;
            }
        }

        public static List<VectorSymbolItem> BuildSimplePreview(IFeatureLayer layer, Color color)
        {
            string label = TocLayerService.GetLayerDisplayName(layer);
            if (string.IsNullOrWhiteSpace(label)) label = "Ký hiệu mặc định";

            return new List<VectorSymbolItem>
            {
                new VectorSymbolItem
                {
                    Color = color,
                    DisplayValue = "Tất cả đối tượng",
                    Label = label,
                    FeatureCount = GetFeatureCountSafe(layer)
                }
            };
        }

        public static bool TryBuildUniqueValuePreview(
            IFeatureLayer layer,
            string fieldName,
            int colorRampIndex,
            out List<VectorSymbolItem> items,
            out string warningMessage,
            out string errorMessage)
        {
            items = new List<VectorSymbolItem>();
            warningMessage = null;
            errorMessage = null;

            if (!IsValidGeoFeatureLayer(layer))
            {
                errorMessage = InvalidLayerError;
                return false;
            }

            if (string.IsNullOrWhiteSpace(fieldName))
            {
                errorMessage = MissingFieldError;
                return false;
            }

            IFeatureClass fc = layer.FeatureClass;
            int fieldIndex = fc.FindField(fieldName);
            if (fieldIndex < 0)
            {
                errorMessage = "Không tìm thấy trường \"" + fieldName + "\" trong lớp.";
                return false;
            }

            var counts = new Dictionary<string, int>(StringComparer.Ordinal);
            int nullCount = 0;

            IFeatureCursor cursor = null;
            IQueryFilter filter = null;
            try
            {
                filter = new QueryFilterClass { SubFields = fieldName };
                cursor = fc.Search(filter, true);
                IFeature feature;
                while ((feature = cursor.NextFeature()) != null)
                {
                    object raw = feature.get_Value(fieldIndex);
                    if (raw == null || raw == DBNull.Value)
                    {
                        nullCount++;
                        continue;
                    }

                    string key = Convert.ToString(raw, CultureInfo.CurrentCulture) ?? string.Empty;
                    int existing;
                    counts[key] = counts.TryGetValue(key, out existing) ? existing + 1 : 1;
                }
            }
            catch (COMException ex)
            {
                errorMessage = "Không thể đọc giá trị trường \"" + fieldName + "\".\nChi tiết: " + ex.Message;
                return false;
            }
            catch (Exception ex)
            {
                errorMessage = "Không thể đọc giá trị trường \"" + fieldName + "\".\nChi tiết: " + ex.Message;
                return false;
            }
            finally
            {
                ArcComHelper.ReleaseComObject(cursor);
                ArcComHelper.ReleaseComObject(filter);
            }

            esriGeometryType shapeType = GetGeometryType(layer);
            bool isLineGeometry = shapeType == esriGeometryType.esriGeometryPolyline
                || shapeType == esriGeometryType.esriGeometryLine;
            string fieldLower = fieldName.ToLowerInvariant();
            bool fieldLooksLikeLandUse = fieldLower.Contains("dat") || fieldLower.Contains("land");
            bool fieldLooksLikeRoad = fieldLower.Contains("duong") || fieldLower.Contains("highway") || fieldLower.Contains("road");

            bool isOsmRoadField = !fieldLooksLikeLandUse
                && (isLineGeometry || fieldLooksLikeRoad)
                && counts.Keys.Any(k => OsmRoadLabels.ContainsKey(k.Trim()));
            bool isLandUseField = !isOsmRoadField
                && counts.Keys.Any(k => LandUseLabels.ContainsKey(k.Trim()));

            List<KeyValuePair<string, int>> ordered = OrderUniqueValues(counts, isOsmRoadField);

            int otherCount = nullCount;
            bool truncated = false;
            if (ordered.Count > MaxUniqueValues)
            {
                truncated = true;
                for (int i = MaxUniqueValues; i < ordered.Count; i++)
                {
                    otherCount += ordered[i].Value;
                }
                ordered = ordered.Take(MaxUniqueValues).ToList();
                warningMessage = string.Format(
                    "Trường có hơn {0} giá trị duy nhất. Đã giữ {0} giá trị đầu và gộp phần còn lại vào nhóm \"Khác\".",
                    MaxUniqueValues);
            }

            Color[] palette = SampleColorRamp(colorRampIndex, ordered.Count);
            for (int i = 0; i < ordered.Count; i++)
            {
                string rawKey = ordered[i].Key;
                string display = string.IsNullOrEmpty(rawKey) ? "<Trống>" : rawKey;
                string label = ResolveCategoryLabel(rawKey, isOsmRoadField, isLandUseField);

                items.Add(new VectorSymbolItem
                {
                    Color = palette[i],
                    RawValue = rawKey,
                    DisplayValue = display,
                    Label = label,
                    FeatureCount = ordered[i].Value
                });
            }

            if (otherCount > 0)
            {
                items.Add(new VectorSymbolItem
                {
                    Color = Color.FromArgb(160, 160, 160),
                    RawValue = null,
                    IsDefaultGroup = true,
                    IsNullGroup = !truncated,
                    DisplayValue = truncated ? "<Khác / trống>" : "<Trống>",
                    Label = truncated ? "Giá trị khác / trống" : "Không có giá trị",
                    FeatureCount = otherCount
                });
            }

            return true;
        }

        public static bool TryBuildClassBreaksPreview(
            IFeatureLayer layer,
            string fieldName,
            int classCount,
            ClassificationMethod method,
            int colorRampIndex,
            out List<VectorSymbolItem> items,
            out string warningMessage,
            out string errorMessage)
        {
            items = new List<VectorSymbolItem>();
            warningMessage = null;
            errorMessage = null;

            if (!IsValidGeoFeatureLayer(layer))
            {
                errorMessage = InvalidLayerError;
                return false;
            }

            if (string.IsNullOrWhiteSpace(fieldName))
            {
                errorMessage = MissingFieldError;
                return false;
            }

            IFeatureClass fc = layer.FeatureClass;
            int fieldIndex = fc.FindField(fieldName);
            if (fieldIndex < 0)
            {
                errorMessage = "Không tìm thấy trường \"" + fieldName + "\" trong lớp.";
                return false;
            }

            IField field = fc.Fields.get_Field(fieldIndex);
            if (!IsNumericFieldType(field.Type))
            {
                errorMessage = NonNumericFieldError;
                return false;
            }

            int requestedClasses = Math.Max(MinClassCount, Math.Min(MaxClassCount, classCount));
            var values = new List<double>();
            int nullCount = 0;

            IFeatureCursor cursor = null;
            IQueryFilter filter = null;
            try
            {
                filter = new QueryFilterClass { SubFields = fieldName };
                cursor = fc.Search(filter, true);
                IFeature feature;
                while ((feature = cursor.NextFeature()) != null)
                {
                    object raw = feature.get_Value(fieldIndex);
                    if (raw == null || raw == DBNull.Value)
                    {
                        nullCount++;
                        continue;
                    }

                    double d;
                    try
                    {
                        d = Convert.ToDouble(raw, CultureInfo.InvariantCulture);
                    }
                    catch
                    {
                        nullCount++;
                        continue;
                    }

                    if (!ArcComHelper.IsFinite(d))
                    {
                        nullCount++;
                        continue;
                    }

                    values.Add(d);
                }
            }
            catch (COMException ex)
            {
                errorMessage = "Không thể đọc giá trị trường \"" + fieldName + "\".\nChi tiết: " + ex.Message;
                return false;
            }
            catch (Exception ex)
            {
                errorMessage = "Không thể đọc giá trị trường \"" + fieldName + "\".\nChi tiết: " + ex.Message;
                return false;
            }
            finally
            {
                ArcComHelper.ReleaseComObject(cursor);
                ArcComHelper.ReleaseComObject(filter);
            }

            if (values.Count == 0)
            {
                errorMessage = NoNumericValuesError;
                return false;
            }

            values.Sort();
            double minVal = values[0];
            double maxVal = values[values.Count - 1];

            List<double> upperBounds = ComputeUpperBounds(values, requestedClasses, method);
            int actualClasses = upperBounds.Count;
            var classCounts = new int[actualClasses];

            foreach (double v in values)
            {
                int bucket = actualClasses - 1;
                for (int i = 0; i < actualClasses; i++)
                {
                    if (v <= upperBounds[i])
                    {
                        bucket = i;
                        break;
                    }
                }
                classCounts[bucket]++;
            }

            Color[] palette = SampleColorRamp(colorRampIndex, actualClasses);
            double prev = minVal;
            for (int i = 0; i < actualClasses; i++)
            {
                double upper = upperBounds[i];
                string rangeText = FormatRange(prev, upper);
                items.Add(new VectorSymbolItem
                {
                    Color = palette[i],
                    MinValue = prev,
                    MaxValue = upper,
                    DisplayValue = rangeText,
                    Label = rangeText,
                    FeatureCount = classCounts[i]
                });
                prev = upper;
            }

            if (nullCount > 0)
            {
                warningMessage = string.Format(
                    "Bỏ qua {0} đối tượng có giá trị trống/không hợp lệ khi phân cấp.",
                    nullCount.ToString("N0", CultureInfo.InvariantCulture));
            }

            return true;
        }

        public static List<VectorSymbolItem> CountExistingClassBreaks(
            IFeatureLayer layer,
            string fieldName,
            IList<VectorSymbolItem> existingBreaks)
        {
            var cloned = existingBreaks
                .Select(b => new VectorSymbolItem
                {
                    Color = b.Color,
                    MinValue = b.MinValue,
                    MaxValue = b.MaxValue,
                    DisplayValue = b.DisplayValue,
                    Label = b.Label,
                    FeatureCount = 0
                })
                .ToList();

            if (!IsValidGeoFeatureLayer(layer) || string.IsNullOrWhiteSpace(fieldName) || cloned.Count == 0)
            {
                return cloned;
            }

            IFeatureClass fc = layer.FeatureClass;
            int fieldIndex = fc.FindField(fieldName);
            if (fieldIndex < 0) return cloned;

            IFeatureCursor cursor = null;
            IQueryFilter filter = null;
            try
            {
                filter = new QueryFilterClass { SubFields = fieldName };
                cursor = fc.Search(filter, true);
                IFeature feature;
                while ((feature = cursor.NextFeature()) != null)
                {
                    object raw = feature.get_Value(fieldIndex);
                    if (raw == null || raw == DBNull.Value) continue;

                    double v;
                    try
                    {
                        v = Convert.ToDouble(raw, CultureInfo.InvariantCulture);
                    }
                    catch
                    {
                        continue;
                    }
                    if (!ArcComHelper.IsFinite(v)) continue;

                    if (v < cloned[0].MinValue) continue;
                    for (int i = 0; i < cloned.Count; i++)
                    {
                        if (v <= cloned[i].MaxValue)
                        {
                            cloned[i].FeatureCount++;
                            break;
                        }
                    }
                }
            }
            catch
            {
                // trả về kết quả đã đếm được
            }
            finally
            {
                ArcComHelper.ReleaseComObject(cursor);
                ArcComHelper.ReleaseComObject(filter);
            }

            return cloned;
        }

        public static bool ApplyRenderer(
            IFeatureLayer layer,
            VectorSymbologyType type,
            string fieldName,
            double symbolSize,
            Color simpleColor,
            IList<VectorSymbolItem> items,
            out string errorMessage)
        {
            errorMessage = null;

            if (!IsValidGeoFeatureLayer(layer))
            {
                errorMessage = InvalidLayerError;
                return false;
            }

            esriGeometryType shapeType = GetGeometryType(layer);
            if (!IsSupportedGeometry(shapeType))
            {
                errorMessage = UnsupportedGeometryError;
                return false;
            }

            double clampedSize = Math.Max(1.0, Math.Min(40.0, symbolSize));
            var geoLayer = (IGeoFeatureLayer)layer;

            try
            {
                IFeatureRenderer renderer;
                switch (type)
                {
                    case VectorSymbologyType.Simple:
                    {
                        var simple = new SimpleRendererClass
                        {
                            Symbol = CreateSymbol(shapeType, simpleColor, clampedSize)
                        };
                        renderer = simple;
                        break;
                    }
                    case VectorSymbologyType.UniqueValue:
                    {
                        if (string.IsNullOrWhiteSpace(fieldName))
                        {
                            errorMessage = MissingFieldError;
                            return false;
                        }
                        if (items == null || items.Count == 0)
                        {
                            errorMessage = EmptySymbolListError;
                            return false;
                        }

                        var uv = new UniqueValueRendererClass { FieldCount = 1 };
                        uv.set_Field(0, fieldName);

                        VectorSymbolItem defaultItem = items.FirstOrDefault(it => it.IsDefaultGroup);
                        if (defaultItem != null)
                        {
                            uv.DefaultSymbol = CreateSymbol(shapeType, defaultItem.Color, clampedSize, isSimpleMode: false);
                            uv.DefaultLabel = string.IsNullOrWhiteSpace(defaultItem.Label) ? "Khác / trống" : defaultItem.Label;
                            uv.UseDefaultSymbol = true;
                        }
                        else
                        {
                            uv.DefaultSymbol = CreateSymbol(shapeType, Color.FromArgb(160, 160, 160), clampedSize, isSimpleMode: false);
                            uv.DefaultLabel = "Khác";
                            uv.UseDefaultSymbol = false;
                        }

                        var addedKeys = new HashSet<string>(StringComparer.Ordinal);
                        foreach (VectorSymbolItem item in items)
                        {
                            if (item.IsDefaultGroup || item.RawValue == null) continue;
                            if (!addedKeys.Add(item.RawValue)) continue;

                            ISymbol sym = CreateSymbol(shapeType, item.Color, clampedSize, isSimpleMode: false);
                            uv.AddValue(item.RawValue, string.Empty, sym);
                            uv.set_Label(item.RawValue, item.Label ?? item.DisplayValue ?? item.RawValue);
                        }

                        renderer = uv;
                        break;
                    }
                    case VectorSymbologyType.ClassBreaks:
                    {
                        if (string.IsNullOrWhiteSpace(fieldName))
                        {
                            errorMessage = MissingFieldError;
                            return false;
                        }
                        IFeatureClass fc = layer.FeatureClass;
                        int fieldIndex = fc.FindField(fieldName);
                        if (fieldIndex < 0 || !IsNumericFieldType(fc.Fields.get_Field(fieldIndex).Type))
                        {
                            errorMessage = NonNumericFieldError;
                            return false;
                        }
                        if (items == null || items.Count == 0)
                        {
                            errorMessage = EmptySymbolListError;
                            return false;
                        }

                        var cb = new ClassBreaksRendererClass
                        {
                            Field = fieldName,
                            BreakCount = items.Count,
                            MinimumBreak = items[0].MinValue
                        };

                        for (int i = 0; i < items.Count; i++)
                        {
                            VectorSymbolItem item = items[i];
                            cb.set_Break(i, item.MaxValue);
                            cb.set_Symbol(i, CreateSymbol(shapeType, item.Color, clampedSize, isSimpleMode: false));
                            cb.set_Label(i, item.Label ?? item.DisplayValue ?? FormatRange(item.MinValue, item.MaxValue));
                        }

                        renderer = cb;
                        break;
                    }
                    default:
                        errorMessage = "Kiểu ký hiệu không hợp lệ.";
                        return false;
                }

                geoLayer.Renderer = renderer;
                return true;
            }
            catch (COMException ex)
            {
                errorMessage = "Không thể áp dụng ký hiệu cho lớp.\nChi tiết: " + ex.Message;
                return false;
            }
            catch (Exception ex)
            {
                errorMessage = "Không thể áp dụng ký hiệu cho lớp.\nChi tiết: " + ex.Message;
                return false;
            }
        }

        public static Color[] SampleColorRamp(int rampIndex, int count)
        {
            if (count <= 0) return new Color[0];
            int idx = Math.Max(0, Math.Min(ColorRamps.Length - 1, rampIndex));
            Color[] stops = ColorRamps[idx];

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

        private static ISymbol CreateSymbol(
            esriGeometryType shapeType,
            Color fillColor,
            double size,
            bool isSimpleMode = true)
        {
            IRgbColor rgb = ToRgbColor(fillColor);

            switch (shapeType)
            {
                case esriGeometryType.esriGeometryPoint:
                case esriGeometryType.esriGeometryMultipoint:
                {
                    var marker = new SimpleMarkerSymbolClass
                    {
                        Style = esriSimpleMarkerStyle.esriSMSCircle,
                        Color = rgb,
                        Size = size,
                        Outline = true,
                        OutlineColor = ToRgbColor(Darken(fillColor, 0.55)),
                        OutlineSize = 0.6
                    };
                    return marker;
                }
                case esriGeometryType.esriGeometryPolyline:
                case esriGeometryType.esriGeometryLine:
                {
                    var line = new SimpleLineSymbolClass
                    {
                        Style = esriSimpleLineStyle.esriSLSSolid,
                        Color = rgb,
                        Width = size
                    };
                    return line;
                }
                case esriGeometryType.esriGeometryPolygon:
                default:
                {
                    double outlineWidth = isSimpleMode ? size : Math.Min(1.0, Math.Max(0.4, size * 0.5));
                    var outline = new SimpleLineSymbolClass
                    {
                        Style = esriSimpleLineStyle.esriSLSSolid,
                        Color = ToRgbColor(Darken(fillColor, 0.6)),
                        Width = outlineWidth
                    };
                    var fill = new SimpleFillSymbolClass
                    {
                        Style = esriSimpleFillStyle.esriSFSSolid,
                        Color = rgb,
                        Outline = outline
                    };
                    return fill;
                }
            }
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

        private static Color Darken(Color color, double factor)
        {
            return Color.FromArgb(
                ClampByte((int)Math.Round(color.R * factor)),
                ClampByte((int)Math.Round(color.G * factor)),
                ClampByte((int)Math.Round(color.B * factor)));
        }

        private static void ExtractColorAndSize(
            ISymbol symbol,
            esriGeometryType shapeType,
            out Color color,
            out double size)
        {
            color = Color.FromArgb(46, 117, 182);
            size = GetDefaultSymbolSize(shapeType);

            if (symbol == null) return;
            try
            {
                if (symbol is ISimpleMarkerSymbol marker)
                {
                    color = FromIColor(marker.Color, color);
                    size = marker.Size;
                }
                else if (symbol is ISimpleLineSymbol line)
                {
                    color = FromIColor(line.Color, color);
                    size = line.Width;
                }
                else if (symbol is ISimpleFillSymbol fill)
                {
                    color = FromIColor(fill.Color, color);
                    if (fill.Outline != null)
                    {
                        size = fill.Outline.Width;
                    }
                }
            }
            catch
            {
                // giữ màu / cỡ mặc định nếu không đọc được thuộc tính symbol
            }
        }

        private static Color FromIColor(IColor arcColor, Color fallback)
        {
            if (arcColor == null) return fallback;
            try
            {
                if (arcColor is IRgbColor rgb)
                {
                    return Color.FromArgb(ClampByte(rgb.Red), ClampByte(rgb.Green), ClampByte(rgb.Blue));
                }

                // BGR integer format in ArcObjects Color.RGB
                return ColorTranslator.FromOle(arcColor.RGB);
            }
            catch
            {
                return fallback;
            }
        }

        private static FieldOption FindFieldByKeywords(
            IList<FieldOption> fields,
            string[] keywords,
            bool requireNumeric)
        {
            foreach (string keyword in keywords)
            {
                foreach (FieldOption f in fields)
                {
                    if (requireNumeric && !f.IsNumeric) continue;
                    string name = (f.Name ?? string.Empty).ToLowerInvariant();
                    if (name.Contains(keyword))
                    {
                        return f;
                    }
                }
            }
            return null;
        }

        private static List<KeyValuePair<string, int>> OrderUniqueValues(
            Dictionary<string, int> counts,
            bool isOsmRoadField)
        {
            if (isOsmRoadField)
            {
                return counts
                    .OrderBy(kv =>
                    {
                        OsmRoadMeta meta;
                        return OsmRoadLabels.TryGetValue(kv.Key.Trim(), out meta) ? meta.Order : 1000;
                    })
                    .ThenBy(kv => kv.Key, StringComparer.CurrentCultureIgnoreCase)
                    .ToList();
            }

            return counts
                .OrderByDescending(kv => kv.Value)
                .ThenBy(kv => kv.Key, StringComparer.CurrentCultureIgnoreCase)
                .ToList();
        }

        private static string ResolveCategoryLabel(string rawValue, bool isOsmRoadField, bool isLandUseField)
        {
            if (string.IsNullOrEmpty(rawValue)) return "Không có giá trị";

            string trimmed = rawValue.Trim();
            if (isOsmRoadField)
            {
                OsmRoadMeta meta;
                if (OsmRoadLabels.TryGetValue(trimmed, out meta))
                {
                    return meta.Label;
                }
            }
            else if (isLandUseField)
            {
                string label;
                if (LandUseLabels.TryGetValue(trimmed, out label))
                {
                    return label;
                }
            }

            return rawValue;
        }

        internal static List<double> ComputeUpperBounds(
            List<double> sortedValues,
            int requestedClasses,
            ClassificationMethod method)
        {
            double minVal = sortedValues[0];
            double maxVal = sortedValues[sortedValues.Count - 1];

            if (Math.Abs(maxVal - minVal) < 1e-12)
            {
                return new List<double> { maxVal };
            }

            List<double> rawBounds;
            switch (method)
            {
                case ClassificationMethod.Quantile:
                    rawBounds = ComputeQuantileBounds(sortedValues, requestedClasses);
                    break;
                case ClassificationMethod.NaturalBreaks:
                    rawBounds = ComputeJenksBounds(sortedValues, requestedClasses);
                    break;
                case ClassificationMethod.EqualInterval:
                default:
                    rawBounds = ComputeEqualIntervalBounds(minVal, maxVal, requestedClasses);
                    break;
            }

            // Loại bỏ các ngưỡng trùng lặp liên tiếp để không sinh lớp rỗng vô nghĩa.
            var dedup = new List<double>();
            foreach (double b in rawBounds)
            {
                if (dedup.Count == 0 || b > dedup[dedup.Count - 1] + 1e-12)
                {
                    dedup.Add(b);
                }
            }

            if (dedup.Count == 0)
            {
                dedup.Add(maxVal);
            }
            else
            {
                dedup[dedup.Count - 1] = maxVal;
            }

            return dedup;
        }

        private static List<double> ComputeEqualIntervalBounds(double minVal, double maxVal, int classCount)
        {
            var bounds = new List<double>(classCount);
            double step = (maxVal - minVal) / classCount;
            for (int i = 1; i < classCount; i++)
            {
                bounds.Add(minVal + step * i);
            }
            bounds.Add(maxVal);
            return bounds;
        }

        private static List<double> ComputeQuantileBounds(List<double> sortedValues, int classCount)
        {
            var bounds = new List<double>(classCount);
            int n = sortedValues.Count;
            for (int i = 1; i <= classCount; i++)
            {
                int idx = (int)Math.Ceiling((double)i * n / classCount) - 1;
                idx = Math.Max(0, Math.Min(n - 1, idx));
                bounds.Add(sortedValues[idx]);
            }
            bounds[bounds.Count - 1] = sortedValues[n - 1];
            return bounds;
        }

        private static List<double> ComputeJenksBounds(List<double> sortedValues, int classCount)
        {
            List<WeightedValue> bins = BuildWeightedBins(sortedValues, MaxJenksBins);
            int m = bins.Count;
            if (m <= classCount)
            {
                return bins.Select(b => b.Value).ToList();
            }

            // Quy hoạch động Jenks trên mảng giá trị đã gom trọng số (value, weight).
            var lowerClassLimits = new int[m + 1, classCount + 1];
            var varianceCombinations = new double[m + 1, classCount + 1];

            for (int j = 1; j <= classCount; j++)
            {
                lowerClassLimits[1, j] = 1;
                varianceCombinations[1, j] = 0.0;
                for (int i = 2; i <= m; i++)
                {
                    varianceCombinations[i, j] = double.MaxValue;
                }
            }

            for (int l = 2; l <= m; l++)
            {
                double sum = 0.0;
                double sumSquares = 0.0;
                double w = 0.0;

                for (int p = 1; p <= l; p++)
                {
                    int idx = l - p;
                    double val = bins[idx].Value;
                    double weight = bins[idx].Weight;

                    w += weight;
                    sum += val * weight;
                    sumSquares += val * val * weight;

                    double variance = sumSquares - (sum * sum) / w;
                    if (variance < 0.0) variance = 0.0;

                    int prevIdx = idx;
                    if (prevIdx != 0)
                    {
                        for (int j = 2; j <= classCount; j++)
                        {
                            double prevCost = varianceCombinations[prevIdx, j - 1];
                            if (prevCost >= double.MaxValue) continue;

                            double totalCost = variance + prevCost;
                            if (varianceCombinations[l, j] >= totalCost)
                            {
                                lowerClassLimits[l, j] = prevIdx + 1;
                                varianceCombinations[l, j] = totalCost;
                            }
                        }
                    }
                }

                lowerClassLimits[l, 1] = 1;
                varianceCombinations[l, 1] = sumSquares - (sum * sum) / w;
            }

            var bounds = new double[classCount];
            bounds[classCount - 1] = bins[m - 1].Value;
            int k = m;
            for (int j = classCount; j >= 2; j--)
            {
                int breakIdx = lowerClassLimits[k, j] - 2;
                breakIdx = Math.Max(0, Math.Min(m - 1, breakIdx));
                bounds[j - 2] = bins[breakIdx].Value;
                k = lowerClassLimits[k, j] - 1;
                if (k < 1) k = 1;
            }

            return bounds.ToList();
        }

        private static List<WeightedValue> BuildWeightedBins(List<double> sortedValues, int maxBins)
        {
            var unique = new List<WeightedValue>();
            double curVal = sortedValues[0];
            int count = 1;

            for (int i = 1; i < sortedValues.Count; i++)
            {
                double v = sortedValues[i];
                if (Math.Abs(v - curVal) < 1e-12)
                {
                    count++;
                }
                else
                {
                    unique.Add(new WeightedValue(curVal, count));
                    curVal = v;
                    count = 1;
                }
            }
            unique.Add(new WeightedValue(curVal, count));

            if (unique.Count <= maxBins)
            {
                return unique;
            }

            // Gộp các giá trị liền kề theo lượng điểm gần đều để giữ tốc độ O(maxBins^2 * k).
            var compressed = new List<WeightedValue>(maxBins);
            double groupSize = (double)unique.Count / maxBins;
            for (int b = 0; b < maxBins; b++)
            {
                int start = (int)Math.Floor(b * groupSize);
                int end = (b == maxBins - 1) ? unique.Count : (int)Math.Floor((b + 1) * groupSize);
                if (end <= start) end = Math.Min(unique.Count, start + 1);

                int totalWeight = 0;
                double maxBinVal = unique[end - 1].Value;
                for (int i = start; i < end; i++)
                {
                    totalWeight += unique[i].Weight;
                }
                compressed.Add(new WeightedValue(maxBinVal, totalWeight));
            }
            return compressed;
        }

        public static string FormatRange(double minVal, double maxVal)
        {
            return string.Format("{0} – {1}", FormatNumber(minVal), FormatNumber(maxVal));
        }

        private static string FormatNumber(double value)
        {
            if (!ArcComHelper.IsFinite(value)) return "—";
            double abs = Math.Abs(value);
            if (abs >= 1000)
            {
                return Math.Abs(value - Math.Round(value)) < 1e-6
                    ? value.ToString("N0", CultureInfo.InvariantCulture)
                    : value.ToString("N2", CultureInfo.InvariantCulture);
            }
            if (Math.Abs(value - Math.Round(value)) < 1e-6)
            {
                return value.ToString("0", CultureInfo.InvariantCulture);
            }
            return value.ToString("0.##", CultureInfo.InvariantCulture);
        }
    }
}
