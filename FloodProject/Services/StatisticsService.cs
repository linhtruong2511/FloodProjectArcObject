using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using ESRI.ArcGIS.Carto;
using ESRI.ArcGIS.Geodatabase;
using FloodProject.Utils;

namespace FloodProject.Services
{
    /// <summary>Một dòng thống kê (theo từng nhóm hoặc dòng tổng hợp toàn phạm vi).</summary>
    public sealed class StatisticsRow
    {
        public string GroupLabel { get; set; }
        public int Count { get; set; }
        public int NullCount { get; set; }
        public double Sum { get; set; }
        public double Average { get; set; }
        public double Min { get; set; }
        public double Max { get; set; }
        public double StdDev { get; set; }
        public bool IsSummaryRow { get; set; }
        public bool HasNumericValues { get { return Count > 0; } }
    }

    /// <summary>Kết quả thống kê trường số (UC06.3 / NT-18).</summary>
    public sealed class StatisticsResult
    {
        public string LayerName { get; set; }
        public string NumericFieldName { get; set; }
        public string GroupFieldName { get; set; }
        public bool SelectedOnly { get; set; }
        public int TotalRecordsScanned { get; set; }
        public int TotalValidCount { get; set; }
        public int TotalNullCount { get; set; }
        public List<StatisticsRow> Rows { get; set; } = new List<StatisticsRow>();
    }

    /// <summary>
    /// Cung cấp nghiệp vụ thống kê trường số (Count, Sum, Average, Min, Max, StdDev)
    /// theo toàn lớp hoặc tập đang chọn, có hỗ trợ nhóm theo một trường thuộc tính (UC06.3 / NT-18).
    /// Sử dụng thuật toán Welford để đảm bảo độ chính xác số học ổn định.
    /// </summary>
    public static class StatisticsService
    {
        public const string NullGroupLabel = "(Trống / NULL)";
        public const string NoNumericFieldsMessage = "Lớp này không có trường số nào để thống kê.";
        public const string NoSelectionForStatsMessage = "Không có đối tượng nào đang được chọn trong lớp để thống kê.";

        private sealed class WelfordAccumulator
        {
            public int Count;
            public int NullCount;
            public double Sum;
            public double Mean;
            public double M2;
            public double Min = double.PositiveInfinity;
            public double Max = double.NegativeInfinity;

            public void AddNull()
            {
                NullCount++;
            }

            public void AddValue(double value)
            {
                Count++;
                Sum += value;

                if (value < Min) Min = value;
                if (value > Max) Max = value;

                double delta = value - Mean;
                Mean += delta / Count;
                double delta2 = value - Mean;
                M2 += delta * delta2;
            }

            public StatisticsRow ToRow(string groupLabel, bool isSummary)
            {
                bool hasValues = Count > 0;
                return new StatisticsRow
                {
                    GroupLabel = groupLabel,
                    Count = Count,
                    NullCount = NullCount,
                    Sum = hasValues ? Sum : 0,
                    Average = hasValues ? Mean : 0,
                    Min = hasValues ? Min : 0,
                    Max = hasValues ? Max : 0,
                    // Độ lệch chuẩn tổng thể (giống IDataStatistics / Summary Statistics trong ArcGIS)
                    StdDev = hasValues ? Math.Sqrt(Math.Max(0.0, M2 / Count)) : 0,
                    IsSummaryRow = isSummary
                };
            }
        }

        public static bool ComputeStatistics(
            IFeatureLayer layer,
            string numericFieldName,
            string groupFieldName,
            bool selectedOnly,
            out StatisticsResult result,
            out string errorMessage)
        {
            result = null;
            errorMessage = null;

            if (!AttributeTableService.IsValidLayer(layer))
            {
                errorMessage = AttributeTableService.InvalidLayerError;
                return false;
            }

            if (string.IsNullOrWhiteSpace(numericFieldName))
            {
                errorMessage = "Vui lòng chọn trường số cần thống kê.";
                return false;
            }

            IFeatureClass fc = layer.FeatureClass;
            int numFieldIdx = fc.FindField(numericFieldName);
            if (numFieldIdx < 0)
            {
                errorMessage = "Không tìm thấy trường \"" + numericFieldName + "\" trong lớp.";
                return false;
            }

            IField numField = fc.Fields.get_Field(numFieldIdx);
            if (!VectorSymbologyService.IsNumericFieldType(numField.Type) &&
                numField.Type != esriFieldType.esriFieldTypeOID)
            {
                errorMessage = "Trường \"" + numericFieldName + "\" không phải là trường số.";
                return false;
            }

            bool hasGroup = !string.IsNullOrWhiteSpace(groupFieldName);
            int groupFieldIdx = -1;
            Dictionary<string, string> groupDomainLabels = null;

            if (hasGroup)
            {
                groupFieldIdx = fc.FindField(groupFieldName);
                if (groupFieldIdx < 0)
                {
                    errorMessage = "Không tìm thấy trường nhóm \"" + groupFieldName + "\" trong lớp.";
                    return false;
                }

                groupDomainLabels = ReadCodedDomainMap(fc.Fields.get_Field(groupFieldIdx));
            }

            IQueryFilter filter = null;
            ICursor rawCursor = null;
            IFeatureCursor featureCursor = null;

            try
            {
                filter = new QueryFilterClass();
                filter.SubFields = hasGroup && !string.Equals(numericFieldName, groupFieldName, StringComparison.OrdinalIgnoreCase)
                    ? numericFieldName + "," + groupFieldName
                    : numericFieldName;

                if (selectedOnly)
                {
                    var featureSelection = layer as IFeatureSelection;
                    ISelectionSet selectionSet = featureSelection != null ? featureSelection.SelectionSet : null;
                    if (selectionSet == null || selectionSet.Count == 0)
                    {
                        errorMessage = NoSelectionForStatsMessage;
                        return false;
                    }

                    selectionSet.Search(filter, true, out rawCursor);
                    featureCursor = rawCursor as IFeatureCursor;
                }
                else
                {
                    featureCursor = fc.Search(filter, true);
                }

                if (featureCursor == null)
                {
                    errorMessage = "Không thể đọc dữ liệu để tính toán thống kê.";
                    return false;
                }

                var overall = new WelfordAccumulator();
                var groups = new Dictionary<string, WelfordAccumulator>(StringComparer.CurrentCultureIgnoreCase);
                int scanned = 0;

                IFeature feature;
                while ((feature = featureCursor.NextFeature()) != null)
                {
                    scanned++;
                    object rawNum = feature.get_Value(numFieldIdx);
                    double numValue;
                    bool isValidNum = TryParseNumericValue(rawNum, out numValue);

                    if (isValidNum)
                    {
                        overall.AddValue(numValue);
                    }
                    else
                    {
                        overall.AddNull();
                    }

                    if (hasGroup)
                    {
                        object rawGroup = feature.get_Value(groupFieldIdx);
                        string groupKey = FormatGroupLabel(rawGroup, groupDomainLabels);
                        WelfordAccumulator acc;
                        if (!groups.TryGetValue(groupKey, out acc))
                        {
                            acc = new WelfordAccumulator();
                            groups[groupKey] = acc;
                        }

                        if (isValidNum)
                        {
                            acc.AddValue(numValue);
                        }
                        else
                        {
                            acc.AddNull();
                        }
                    }
                }

                var rows = new List<StatisticsRow>();
                if (hasGroup)
                {
                    foreach (var pair in groups.OrderBy(p => p.Key, StringComparer.CurrentCultureIgnoreCase))
                    {
                        rows.Add(pair.Value.ToRow(pair.Key, isSummary: false));
                    }
                }

                string summaryLabel = selectedOnly ? "Tập đang chọn" : "Toàn lớp";
                rows.Add(overall.ToRow(summaryLabel, isSummary: true));

                result = new StatisticsResult
                {
                    LayerName = TocLayerService.GetLayerDisplayName(layer),
                    NumericFieldName = numericFieldName,
                    GroupFieldName = hasGroup ? groupFieldName : null,
                    SelectedOnly = selectedOnly,
                    TotalRecordsScanned = scanned,
                    TotalValidCount = overall.Count,
                    TotalNullCount = overall.NullCount,
                    Rows = rows
                };

                return true;
            }
            catch (COMException ex)
            {
                errorMessage = "Không thể tính toán thống kê.\nChi tiết: " + ex.Message;
                return false;
            }
            catch (Exception ex)
            {
                errorMessage = "Không thể tính toán thống kê.\nChi tiết: " + ex.Message;
                return false;
            }
            finally
            {
                ArcComHelper.ReleaseComObject(featureCursor);
                if (!ReferenceEquals(rawCursor, featureCursor))
                {
                    ArcComHelper.ReleaseComObject(rawCursor);
                }
                ArcComHelper.ReleaseComObject(filter);
            }
        }

        private static bool TryParseNumericValue(object raw, out double value)
        {
            value = 0;
            if (raw == null || raw == DBNull.Value) return false;

            try
            {
                double d = Convert.ToDouble(raw, CultureInfo.InvariantCulture);
                if (!ArcComHelper.IsFinite(d)) return false;
                value = d;
                return true;
            }
            catch
            {
                return false;
            }
        }

        private static string FormatGroupLabel(object rawGroup, Dictionary<string, string> domainMap)
        {
            if (rawGroup == null || rawGroup == DBNull.Value)
            {
                return NullGroupLabel;
            }

            string rawText;
            if (rawGroup is DateTime dt)
            {
                rawText = dt.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
            }
            else
            {
                rawText = Convert.ToString(rawGroup, CultureInfo.InvariantCulture) ?? string.Empty;
            }

            if (rawText.Trim().Length == 0)
            {
                return NullGroupLabel;
            }

            string domainName;
            if (domainMap != null && domainMap.TryGetValue(rawText, out domainName))
            {
                return domainName;
            }

            return rawText;
        }

        private static Dictionary<string, string> ReadCodedDomainMap(IField field)
        {
            if (field == null) return null;
            try
            {
                var coded = field.Domain as ICodedValueDomain;
                if (coded == null || coded.CodeCount == 0) return null;

                var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                for (int i = 0; i < coded.CodeCount; i++)
                {
                    object code = coded.get_Value(i);
                    string name = coded.get_Name(i);
                    if (code != null)
                    {
                        string key = Convert.ToString(code, CultureInfo.InvariantCulture);
                        if (!string.IsNullOrEmpty(key) && !map.ContainsKey(key))
                        {
                            map[key] = string.IsNullOrWhiteSpace(name) ? key : name;
                        }
                    }
                }
                return map;
            }
            catch
            {
                return null;
            }
        }
    }
}
