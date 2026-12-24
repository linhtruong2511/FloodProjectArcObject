using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using ESRI.ArcGIS.Carto;
using FloodProject.Models;
using FloodProject.Utils;
using Path = System.IO.Path;

namespace FloodProject.Services
{
    /// <summary>Kiểu điều kiện nhị phân cho một tiêu chí ràng buộc (UC13.3 / RQ-06).</summary>
    public enum ConstraintKind
    {
        /// <summary>Đa giác loại trừ (vùng ngập lịch sử, vùng cấm): ô bên trong polygon = 0, bên ngoài = 1.</summary>
        ExclusionPolygon,
        /// <summary>Khoảng cách hành lang sông/hồ: ô cách mặt nước &lt; ngưỡng (m) = 0.</summary>
        RiverCorridorDistance,
        /// <summary>Độ dốc tối đa: ô có độ dốc &gt; ngưỡng (°) = 0.</summary>
        MaxSlope,
        /// <summary>Ràng buộc liên tục tùy chỉnh theo bảng ngưỡng nhị phân [tu, den) → 0/1.</summary>
        ThresholdTable
    }

    /// <summary>Kế hoạch tạo một lớp ràng buộc nhị phân RB_&lt;Ma&gt;_&lt;KB&gt;.</summary>
    public sealed class ConstraintPlanItem
    {
        public Criterion Criterion { get; set; }
        public ConstraintKind Kind { get; set; }
        public string ConditionDisplay { get; set; } = string.Empty;
        public string OutputRasterName { get; set; } = string.Empty;
        public string InputRasterPath { get; set; } = string.Empty;
        public bool HasInputError { get; set; }
        public bool AlreadyExists { get; set; }
        public bool DefaultSelected { get; set; } = true;
        public string InitialStatus { get; set; } = "Chờ tạo";
        public string ErrorMessage { get; set; } = string.Empty;
    }

    /// <summary>Kết quả tạo một lớp ràng buộc đơn lẻ.</summary>
    public sealed class SingleConstraintResult
    {
        public ConstraintPlanItem PlanItem { get; set; }
        public bool Success { get; set; }
        public string OutputRasterName { get; set; } = string.Empty;
        public string OutputRasterPath { get; set; } = string.Empty;
        public long ConsideredCount { get; set; }
        public long ExcludedCount { get; set; }
        public long ValidStudyCells { get; set; }
        public string Message { get; set; } = string.Empty;
        public double ElapsedSeconds { get; set; }
        internal bool[] BinaryMaskIsConsidered { get; set; }
    }

    /// <summary>Kết quả tổng hợp C_total = Π cj (UC13.3 / RQ-06).</summary>
    public sealed class CompositeConstraintResult
    {
        public bool Success { get; set; }
        public bool IsAllZeroWarning { get; set; }
        public string OutputRasterName { get; set; } = string.Empty;
        public string OutputRasterPath { get; set; } = string.Empty;
        public string FormulaText { get; set; } = string.Empty;
        public long TotalStudyCells { get; set; }
        public long ConsideredCount { get; set; }
        public long ExcludedCount { get; set; }
        public double ConsideredPercent { get; set; }
        public double ExcludedPercent { get; set; }
        public double ConsideredHectares { get; set; }
        public double ExcludedHectares { get; set; }
        public List<SingleConstraintResult> IndividualResults { get; set; } = new List<SingleConstraintResult>();
        public List<string> Errors { get; set; } = new List<string>();
        public Bitmap PreviewBitmap { get; set; }
        public double ElapsedSeconds { get; set; }
        public string Message { get; set; } = string.Empty;
    }

    /// <summary>
    /// Dịch vụ tạo các lớp ràng buộc nhị phân RB_&lt;Ma&gt;_&lt;KB&gt; và lớp tổng hợp RB_TongHop_&lt;KB&gt; (UC13.3 / RQ-06).
    /// Giá trị: 0 = loại trừ, 1 = được xét, NoData ngoài ranh giới nghiên cứu.
    /// </summary>
    public static class ConstraintService
    {
        private static readonly CultureInfo ViCulture = CultureInfo.GetCultureInfo("vi-VN");
        private static readonly Color ColorExcluded = Color.FromArgb(46, 52, 64);      // Đen xám (loại trừ = 0)
        private static readonly Color ColorConsidered = Color.FromArgb(246, 249, 242); // Trắng xanh nhạt (được xét = 1)
        private static readonly Color ColorNoData = Color.FromArgb(228, 228, 222);     // Ngoài ranh giới

        public static string GetConstraintRasterName(Criterion criterion, Scenario scenario)
        {
            string code = WorkspaceHelper.SanitizeDatasetName(criterion != null ? criterion.Code : "RB", "RB");
            string kb = WorkspaceHelper.SanitizeDatasetName(
                scenario != null && !string.IsNullOrWhiteSpace(scenario.Code) ? scenario.Code : "KB01",
                "KB01");
            return "RB_" + code + "_" + kb;
        }

        public static string GetCompositeRasterName(Scenario scenario)
        {
            string kb = WorkspaceHelper.SanitizeDatasetName(
                scenario != null && !string.IsNullOrWhiteSpace(scenario.Code) ? scenario.Code : "KB01",
                "KB01");
            return "RB_TongHop_" + kb;
        }

        public static double ReadDefaultCorridorMeters(Scenario scenario)
        {
            Criterion c = FindCorridorCriterion(scenario);
            if (c != null && c.Thresholds != null)
            {
                ThresholdRange excl = c.Thresholds.FirstOrDefault(t => t.Score == 0 && t.ToValue.HasValue);
                if (excl != null && excl.ToValue.Value >= 1.0 && excl.ToValue.Value <= 10000.0)
                {
                    return excl.ToValue.Value;
                }
            }
            return 100.0;
        }

        public static double ReadDefaultMaxSlopeDegrees(Scenario scenario)
        {
            Criterion c = FindSlopeCriterion(scenario);
            if (c != null && c.Thresholds != null)
            {
                ThresholdRange keep = c.Thresholds.FirstOrDefault(t => t.Score == 1 && t.ToValue.HasValue);
                if (keep != null && keep.ToValue.Value >= 1.0 && keep.ToValue.Value <= 90.0)
                {
                    return keep.ToValue.Value;
                }
            }
            return 15.0;
        }

        public static Criterion FindCorridorCriterion(Scenario scenario)
        {
            if (scenario == null || scenario.Criteria == null) return null;
            return scenario.Criteria.FirstOrDefault(c =>
                c.Type == CriterionType.RangBuoc &&
                ClassifyKind(c) == ConstraintKind.RiverCorridorDistance);
        }

        public static Criterion FindSlopeCriterion(Scenario scenario)
        {
            if (scenario == null || scenario.Criteria == null) return null;
            return scenario.Criteria.FirstOrDefault(c =>
                c.Type == CriterionType.RangBuoc &&
                ClassifyKind(c) == ConstraintKind.MaxSlope);
        }

        public static ConstraintKind ClassifyKind(Criterion criterion)
        {
            if (criterion == null) return ConstraintKind.ThresholdTable;

            string source = (criterion.SourceLayer ?? string.Empty).Trim();
            string name = (criterion.Name ?? string.Empty).Trim();

            if (string.Equals(source, "ThuyHe", StringComparison.OrdinalIgnoreCase) ||
                ContainsAny(name, "hành lang", "hanh lang", "sông", "song", "thủy hệ", "thuy he"))
            {
                return ConstraintKind.RiverCorridorDistance;
            }

            if (string.Equals(source, "DoDoc_30m", StringComparison.OrdinalIgnoreCase) ||
                ContainsAny(name, "độ dốc", "do doc", "slope"))
            {
                return ConstraintKind.MaxSlope;
            }

            if (string.Equals(source, "VungNgapLichSu", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(source, "VungCam", StringComparison.OrdinalIgnoreCase) ||
                ContainsAny(name, "vùng ngập", "vung ngap", "vùng cấm", "vung cam"))
            {
                return ConstraintKind.ExclusionPolygon;
            }

            // Nếu là polygon loại trừ có ngưỡng [0,1)->0 và [1,∞)->1 và không có ValueField riêng -> coi là ExclusionPolygon
            if (criterion.Thresholds != null && criterion.Thresholds.Count == 2 &&
                string.IsNullOrWhiteSpace(criterion.ValueField) &&
                criterion.Thresholds.Any(t => t.Score == 0 && Math.Abs(t.FromValue) < 1e-6 && t.ToValue.HasValue && Math.Abs(t.ToValue.Value - 1.0) < 1e-6))
            {
                return ConstraintKind.ExclusionPolygon;
            }

            return ConstraintKind.ThresholdTable;
        }

        public static List<ConstraintPlanItem> PlanConstraints(
            Scenario scenario,
            IMap map,
            string outputGdbPath,
            double corridorMeters,
            double maxSlopeDegrees)
        {
            var items = new List<ConstraintPlanItem>();
            if (scenario == null || scenario.Criteria == null) return items;

            foreach (Criterion c in scenario.Criteria.Where(x => x.Type == CriterionType.RangBuoc))
            {
                ConstraintKind kind = ClassifyKind(c);
                string outName = GetConstraintRasterName(c, scenario);
                string inputPath;
                string err;
                bool hasInput = StandardizationService.TryResolveInputRaster(c, map, outputGdbPath, out inputPath, out err);

                bool exists = !string.IsNullOrEmpty(outputGdbPath) &&
                              WorkspaceHelper.DatasetExistsInFileGdb(outputGdbPath, outName);

                var item = new ConstraintPlanItem
                {
                    Criterion = c,
                    Kind = kind,
                    ConditionDisplay = FormatCondition(c, kind, corridorMeters, maxSlopeDegrees),
                    OutputRasterName = outName,
                    InputRasterPath = inputPath ?? string.Empty,
                    HasInputError = !hasInput,
                    AlreadyExists = exists,
                    DefaultSelected = hasInput,
                    ErrorMessage = err ?? string.Empty,
                    InitialStatus = !hasInput
                        ? "Chưa tạo lớp (UC13.1)"
                        : (exists ? "Đã tạo" : "Chờ tạo")
                };

                items.Add(item);
            }

            return items;
        }

        public static string FormatCondition(
            Criterion criterion,
            ConstraintKind kind,
            double corridorMeters,
            double maxSlopeDegrees)
        {
            switch (kind)
            {
                case ConstraintKind.RiverCorridorDistance:
                    return string.Format(ViCulture, "Khoảng cách tới sông < {0:0.#} m", corridorMeters);
                case ConstraintKind.MaxSlope:
                    return string.Format(ViCulture, "Độ dốc > {0:0.#}°", maxSlopeDegrees);
                case ConstraintKind.ExclusionPolygon:
                    string src = (criterion.SourceLayer ?? string.Empty).ToLowerInvariant();
                    if (src.Contains("ngap")) return "Nằm trong vùng ngập lịch sử";
                    if (src.Contains("cam")) return "Nằm trong vùng cấm xây dựng";
                    return "Nằm trong vùng " + criterion.SourceLayer;
                default:
                    if (criterion.Thresholds != null && criterion.Thresholds.Count > 0)
                    {
                        ThresholdRange excl = criterion.Thresholds.FirstOrDefault(t => t.Score == 0);
                        if (excl != null)
                        {
                            return string.Format("Giá trị ∈ [{0}, {1})", excl.FormatFrom(), excl.FormatTo());
                        }
                    }
                    return "Theo bảng ngưỡng nhị phân 0/1";
            }
        }

        /// <summary>
        /// Tạo các lớp ràng buộc nhị phân được chọn (RB_&lt;Ma&gt;_&lt;KB&gt;) và nhân thành RB_TongHop_&lt;KB&gt;.
        /// </summary>
        public static CompositeConstraintResult CreateCompositeConstraints(
            Scenario scenario,
            IList<ConstraintPlanItem> selectedItems,
            IMap map,
            string outputGdbPath,
            double corridorMeters,
            double maxSlopeDegrees)
        {
            var sw = Stopwatch.StartNew();
            string compositeName = GetCompositeRasterName(scenario);
            var result = new CompositeConstraintResult
            {
                OutputRasterName = compositeName
            };

            if (selectedItems == null || selectedItems.Count == 0)
            {
                result.Message = "Vui lòng chọn ít nhất một tiêu chí ràng buộc.";
                return result;
            }

            string gdbErr;
            if (!GeoprocessorHelper.EnsureFileGdbExists(outputGdbPath, out gdbErr))
            {
                result.Message = gdbErr;
                return result;
            }

            // Đọc raster mẫu ranh giới nghiên cứu (ưu tiên SnapRaster DEM_30m, sau đó DoDoc_30m hoặc raster đầu tiên)
            string templateErr;
            RasterGridData template = LoadStudyAreaTemplate(scenario, map, selectedItems, out templateErr);
            if (template == null)
            {
                result.Message = templateErr;
                return result;
            }

            int total = template.Width * template.Height;
            var compositeConsidered = new bool[total];
            var studyNoData = new bool[total];
            long totalStudyCells = 0;

            for (int i = 0; i < total; i++)
            {
                if (template.IsNoData[i])
                {
                    studyNoData[i] = true;
                    compositeConsidered[i] = false;
                }
                else
                {
                    studyNoData[i] = false;
                    compositeConsidered[i] = true;
                    totalStudyCells++;
                }
            }

            // Đồng bộ ngưỡng hành lang / độ dốc về đối tượng Criterion
            SyncThresholdsToCriteria(scenario, corridorMeters, maxSlopeDegrees);

            var formulaCodes = new List<string>();
            foreach (ConstraintPlanItem item in selectedItems)
            {
                SingleConstraintResult single = ExecuteSingleConstraint(
                    item,
                    template,
                    studyNoData,
                    map,
                    outputGdbPath,
                    corridorMeters,
                    maxSlopeDegrees);

                result.IndividualResults.Add(single);
                if (!single.Success)
                {
                    result.Errors.Add(item.Criterion.Code + ": " + single.Message);
                    continue;
                }

                formulaCodes.Add(item.Criterion.Code);
                for (int i = 0; i < total; i++)
                {
                    if (!studyNoData[i] && !single.BinaryMaskIsConsidered[i])
                    {
                        compositeConsidered[i] = false;
                    }
                }
            }

            if (formulaCodes.Count == 0)
            {
                result.Message = "Không tạo được lớp ràng buộc nào. Vui lòng kiểm tra lại lớp đầu vào từ UC13.1.";
                sw.Stop();
                result.ElapsedSeconds = sw.Elapsed.TotalSeconds;
                return result;
            }

            // Tính C_total = Π cj và thống kê số ô / diện tích
            var compositeValues = new float[total];
            long consideredCount = 0;
            long excludedCount = 0;
            for (int i = 0; i < total; i++)
            {
                if (studyNoData[i])
                {
                    compositeValues[i] = StandardizationService.OutputNoDataValue;
                }
                else if (compositeConsidered[i])
                {
                    compositeValues[i] = 1.0f;
                    consideredCount++;
                }
                else
                {
                    compositeValues[i] = 0.0f;
                    excludedCount++;
                }
            }

            // Ghi lớp RB_TongHop_<KB> dạng Byte (0/1) với mặt nạ NoData gốc
            StandardizationService.RemoveMapLayerByName(map, compositeName);
            string writeErr;
            if (!StandardizationService.WriteFloatRasterToFileGdb(
                template,
                compositeValues,
                studyNoData,
                outputGdbPath,
                compositeName,
                out writeErr,
                asByteUnsigned: true))
            {
                result.Message = writeErr;
                sw.Stop();
                result.ElapsedSeconds = sw.Elapsed.TotalSeconds;
                return result;
            }

            string addErr;
            WorkspaceHelper.AddOrReplaceRasterLayerOnMap(map, outputGdbPath, compositeName, compositeName, out addErr);
            if (!string.IsNullOrEmpty(addErr))
            {
                result.Errors.Add(addErr);
            }

            string compositePath = Path.Combine(outputGdbPath, compositeName);
            scenario.CompositeConstraintRasterName = compositeName;
            scenario.CompositeConstraintRasterPath = compositePath;

            double cellAreaM2 = Math.Abs(template.CellSizeX * template.CellSizeY);
            if (cellAreaM2 <= 0) cellAreaM2 = 900.0;

            result.OutputRasterPath = compositePath;
            result.FormulaText = compositeName + " = " + string.Join(" × ", formulaCodes) + " (0 = loại trừ, 1 = được xét)";
            result.TotalStudyCells = totalStudyCells;
            result.ConsideredCount = consideredCount;
            result.ExcludedCount = excludedCount;
            result.ConsideredPercent = totalStudyCells > 0 ? (100.0 * consideredCount / totalStudyCells) : 0.0;
            result.ExcludedPercent = totalStudyCells > 0 ? (100.0 * excludedCount / totalStudyCells) : 0.0;
            result.ConsideredHectares = (consideredCount * cellAreaM2) / 10000.0;
            result.ExcludedHectares = (excludedCount * cellAreaM2) / 10000.0;
            result.IsAllZeroWarning = totalStudyCells > 0 && consideredCount == 0;
            result.PreviewBitmap = RenderBinaryPreview(compositeConsidered, studyNoData, template.Width, template.Height);
            result.Success = true;
            result.Message = result.IsAllZeroWarning
                ? "C_total toàn 0: không còn ô được xét. Hãy xem lại ngưỡng ràng buộc."
                : "Hoàn tất";

            sw.Stop();
            result.ElapsedSeconds = sw.Elapsed.TotalSeconds;
            return result;
        }

        private static SingleConstraintResult ExecuteSingleConstraint(
            ConstraintPlanItem item,
            RasterGridData template,
            bool[] studyNoData,
            IMap map,
            string outputGdbPath,
            double corridorMeters,
            double maxSlopeDegrees)
        {
            var sw = Stopwatch.StartNew();
            var res = new SingleConstraintResult
            {
                PlanItem = item,
                OutputRasterName = item.OutputRasterName
            };

            if (item.HasInputError || string.IsNullOrWhiteSpace(item.InputRasterPath))
            {
                res.Message = string.IsNullOrWhiteSpace(item.ErrorMessage)
                    ? "Chưa có lớp raster đầu vào từ UC13.1."
                    : item.ErrorMessage;
                return res;
            }

            string readErr;
            RasterGridData input = StandardizationService.ReadRaster(item.InputRasterPath, out readErr);
            if (input == null)
            {
                res.Message = readErr;
                return res;
            }

            if (input.Width != template.Width || input.Height != template.Height)
            {
                res.Message = string.Format(
                    "Kích thước lưới của '{0}' ({1}×{2}) không khớp với lưới chuẩn ({3}×{4}). Vui lòng chạy lại UC13.1.",
                    item.Criterion.Code,
                    input.Width,
                    input.Height,
                    template.Width,
                    template.Height);
                return res;
            }

            int total = template.Width * template.Height;
            var isConsidered = new bool[total];
            var outVals = new float[total];
            long considered = 0;
            long excluded = 0;
            const double eps = 1e-9;

            for (int i = 0; i < total; i++)
            {
                if (studyNoData[i])
                {
                    outVals[i] = StandardizationService.OutputNoDataValue;
                    continue;
                }

                bool inputNd = input.IsNoData[i];
                double val = input.Values[i];
                bool keep;

                switch (item.Kind)
                {
                    case ConstraintKind.ExclusionPolygon:
                        // Đa giác loại trừ (PolygonToRaster theo OBJECTID > 0): bên trong polygon => 0, bên ngoài (NoData hoặc 0) => 1
                        keep = inputNd || val <= 0.0;
                        break;

                    case ConstraintKind.RiverCorridorDistance:
                        // Hành lang sông: khoảng cách < ngưỡng => 0 (loại trừ), >= ngưỡng => 1
                        keep = inputNd || val >= corridorMeters - eps;
                        break;

                    case ConstraintKind.MaxSlope:
                        // Độ dốc tối đa: > ngưỡng => 0 (loại trừ), <= ngưỡng => 1
                        keep = inputNd || val <= maxSlopeDegrees + eps;
                        break;

                    default:
                        keep = EvaluateThresholdTable(item.Criterion.Thresholds, inputNd, val);
                        break;
                }

                isConsidered[i] = keep;
                outVals[i] = keep ? 1.0f : 0.0f;
                if (keep) considered++; else excluded++;
            }

            // Ghi lớp RB_<Ma>_<KB> dạng Byte (0/1) với mặt nạ NoData gốc
            StandardizationService.RemoveMapLayerByName(map, item.OutputRasterName);
            string writeErr;
            if (!StandardizationService.WriteFloatRasterToFileGdb(
                template,
                outVals,
                studyNoData,
                outputGdbPath,
                item.OutputRasterName,
                out writeErr,
                asByteUnsigned: true))
            {
                res.Message = writeErr;
                sw.Stop();
                res.ElapsedSeconds = sw.Elapsed.TotalSeconds;
                return res;
            }

            string addErr;
            WorkspaceHelper.AddOrReplaceRasterLayerOnMap(map, outputGdbPath, item.OutputRasterName, item.OutputRasterName, out addErr);

            string outPath = Path.Combine(outputGdbPath, item.OutputRasterName);
            item.Criterion.StandardizedRasterName = item.OutputRasterName;
            item.Criterion.StandardizedRasterPath = outPath;
            item.Criterion.StandardizedScale = "0-1";

            res.OutputRasterPath = outPath;
            res.BinaryMaskIsConsidered = isConsidered;
            res.ConsideredCount = considered;
            res.ExcludedCount = excluded;
            res.ValidStudyCells = considered + excluded;
            res.Success = true;
            res.Message = "Đã tạo";
            sw.Stop();
            res.ElapsedSeconds = sw.Elapsed.TotalSeconds;
            return res;
        }

        private static bool EvaluateThresholdTable(List<ThresholdRange> ranges, bool isNoData, double value)
        {
            if (isNoData || ranges == null || ranges.Count == 0) return true;
            const double eps = 1e-9;
            int lastIdx = ranges.Count - 1;
            for (int r = 0; r < ranges.Count; r++)
            {
                ThresholdRange t = ranges[r];
                bool lowerOk = value >= t.FromValue - eps;
                bool upperOk = !t.ToValue.HasValue ||
                               value < t.ToValue.Value - eps ||
                               (r == lastIdx && Math.Abs(value - t.ToValue.Value) <= eps);
                if (lowerOk && upperOk)
                {
                    return t.Score != 0;
                }
            }
            return true;
        }

        private static RasterGridData LoadStudyAreaTemplate(
            Scenario scenario,
            IMap map,
            IList<ConstraintPlanItem> selectedItems,
            out string errorMessage)
        {
            errorMessage = null;
            var candidates = new List<string>();

            if (scenario.Environment != null && !string.IsNullOrWhiteSpace(scenario.Environment.SnapRasterLayer))
            {
                ILayer snap = AnalysisEnvironmentService.FindLayerByName(map, scenario.Environment.SnapRasterLayer);
                string snapPath = WorkspaceHelper.GetLayerDatasetPath(snap);
                if (!string.IsNullOrEmpty(snapPath)) candidates.Add(snapPath);
            }

            foreach (string fallbackName in new[] { "DEM_30m", "DoDoc_30m" })
            {
                ILayer layer = AnalysisEnvironmentService.FindLayerByName(map, fallbackName);
                string p = WorkspaceHelper.GetLayerDatasetPath(layer);
                if (!string.IsNullOrEmpty(p) && !candidates.Contains(p, StringComparer.OrdinalIgnoreCase))
                {
                    candidates.Add(p);
                }
            }

            foreach (ConstraintPlanItem item in selectedItems)
            {
                if (!string.IsNullOrEmpty(item.InputRasterPath) &&
                    !candidates.Contains(item.InputRasterPath, StringComparer.OrdinalIgnoreCase))
                {
                    candidates.Add(item.InputRasterPath);
                }
            }

            foreach (string path in candidates)
            {
                string readErr;
                RasterGridData grid = StandardizationService.ReadRaster(path, out readErr);
                if (grid != null && grid.HasValidPixels)
                {
                    return grid;
                }
            }

            errorMessage = "Không tìm thấy lớp raster mẫu (DEM_30m / Snap Raster) để làm mặt nạ ranh giới nghiên cứu.";
            return null;
        }

        private static void SyncThresholdsToCriteria(Scenario scenario, double corridorMeters, double maxSlopeDegrees)
        {
            Criterion corridorCrit = FindCorridorCriterion(scenario);
            if (corridorCrit != null)
            {
                corridorCrit.Thresholds = new List<ThresholdRange>
                {
                    new ThresholdRange { FromValue = 0, ToValue = corridorMeters, Score = 0 },
                    new ThresholdRange { FromValue = corridorMeters, ToValue = null, Score = 1 }
                };
            }

            Criterion slopeCrit = FindSlopeCriterion(scenario);
            if (slopeCrit != null)
            {
                slopeCrit.Thresholds = new List<ThresholdRange>
                {
                    new ThresholdRange { FromValue = 0, ToValue = maxSlopeDegrees, Score = 1 },
                    new ThresholdRange { FromValue = maxSlopeDegrees, ToValue = null, Score = 0 }
                };
            }
        }

        /// <summary>Vẽ ảnh xem trước nhị phân C_total (đen xám = loại trừ, trắng xanh = được xét).</summary>
        public static Bitmap RenderBinaryPreview(bool[] isConsidered, bool[] isNoData, int width, int height)
        {
            var bmp = new Bitmap(width, height, PixelFormat.Format32bppArgb);
            var rect = new Rectangle(0, 0, width, height);
            BitmapData bmpData = bmp.LockBits(rect, ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
            try
            {
                int stride = bmpData.Stride;
                var buffer = new byte[stride * height];
                int exclArgb = ColorExcluded.ToArgb();
                int keepArgb = ColorConsidered.ToArgb();
                int ndArgb = ColorNoData.ToArgb();

                for (int y = 0; y < height; y++)
                {
                    int rowOffset = y * width;
                    int byteRowOffset = y * stride;
                    for (int x = 0; x < width; x++)
                    {
                        int idx = rowOffset + x;
                        int argb = isNoData[idx] ? ndArgb : (isConsidered[idx] ? keepArgb : exclArgb);
                        int bIdx = byteRowOffset + (x * 4);
                        buffer[bIdx] = (byte)(argb & 0xFF);
                        buffer[bIdx + 1] = (byte)((argb >> 8) & 0xFF);
                        buffer[bIdx + 2] = (byte)((argb >> 16) & 0xFF);
                        buffer[bIdx + 3] = (byte)((argb >> 24) & 0xFF);
                    }
                }

                Marshal.Copy(buffer, 0, bmpData.Scan0, buffer.Length);
            }
            finally
            {
                bmp.UnlockBits(bmpData);
            }
            return bmp;
        }

        private static bool ContainsAny(string text, params string[] keywords)
        {
            if (string.IsNullOrWhiteSpace(text) || keywords == null) return false;
            foreach (string kw in keywords)
            {
                if (text.IndexOf(kw, StringComparison.OrdinalIgnoreCase) >= 0) return true;
            }
            return false;
        }
    }
}
