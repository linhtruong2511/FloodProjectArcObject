using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using ESRI.ArcGIS.Carto;
using ESRI.ArcGIS.DataSourcesRaster;
using ESRI.ArcGIS.Display;
using ESRI.ArcGIS.Geodatabase;
using ESRI.ArcGIS.Geometry;
using FloodProject.Models;
using FloodProject.Utils;
using Path = System.IO.Path;

namespace FloodProject.Services
{
    /// <summary>Kết quả kiểm tra điều kiện đầu vào trước khi chồng xếp (UC13.4: 1a, 2a).</summary>
    public sealed class OverlayInputCheckResult
    {
        public bool AllStandardizedReady { get; set; }
        public string StandardizedMessage { get; set; } = string.Empty;

        public bool ConstraintReady { get; set; }
        public string ConstraintMessage { get; set; } = string.Empty;

        public bool WeightsReady { get; set; }
        public string WeightsMessage { get; set; } = string.Empty;

        public string CommonScaleCode { get; set; } = "1-5";
        public Dictionary<string, string> FactorRasterPaths { get; set; } = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        public string ConstraintRasterPath { get; set; } = string.Empty;

        public bool IsReadyToRun
        {
            get { return this.AllStandardizedReady && this.ConstraintReady && this.WeightsReady; }
        }
    }

    /// <summary>Kết quả thực thi chồng xếp và lập bản đồ thích nghi (UC13.4 / RQ-08).</summary>
    public sealed class OverlayRunResult
    {
        public bool Success { get; set; }
        public SuitabilityResult Suitability { get; set; }
        public IRasterLayer LevelLayerOnMap { get; set; }
        public string Message { get; set; } = string.Empty;
        public string WarningMessage { get; set; } = string.Empty;
        public double ElapsedSeconds { get; set; }
    }

    /// <summary>
    /// Dịch vụ chồng xếp có trọng số S = (Σ wi·xi) × Π cj, phân 4 mức thích nghi,
    /// thống kê diện tích (ha, %) và áp dụng ký hiệu màu 4 mức trên bản đồ (UC13.4 / RQ-08).
    /// </summary>
    public static class OverlayService
    {
        public const string ColorVerySuitable = "#1A9850";
        public const string ColorSuitable = "#A6D96A";
        public const string ColorLessSuitable = "#FEE08B";
        public const string ColorNotSuitable = "#D73027";

        private static readonly CultureInfo ViCulture = CultureInfo.GetCultureInfo("vi-VN");

        public static string GetScoreRasterName(Scenario scenario)
        {
            string kb = WorkspaceHelper.SanitizeDatasetName(
                scenario != null && !string.IsNullOrWhiteSpace(scenario.Code) ? scenario.Code : "KB01",
                "KB01");
            return "ThichNghi_" + kb;
        }

        public static string GetLevelRasterName(Scenario scenario)
        {
            string kb = WorkspaceHelper.SanitizeDatasetName(
                scenario != null && !string.IsNullOrWhiteSpace(scenario.Code) ? scenario.Code : "KB01",
                "KB01");
            return "ThichNghi_Muc_" + kb;
        }

        /// <summary>Ngưỡng mặc định chia S thành 4 mức theo thang điểm (1–5 hoặc 0–1).</summary>
        public static double[] GetDefaultThresholds(string scaleCode)
        {
            if (string.Equals((scaleCode ?? string.Empty).Trim(), "0-1", StringComparison.OrdinalIgnoreCase))
            {
                return new[] { 0.40, 0.60, 0.80 };
            }
            return new[] { 2.00, 3.00, 4.00 };
        }

        public static double GetScaleMax(string scaleCode)
        {
            return string.Equals((scaleCode ?? string.Empty).Trim(), "0-1", StringComparison.OrdinalIgnoreCase)
                ? 1.0
                : 5.0;
        }

        public static string GetLevelName(int levelCode)
        {
            switch (levelCode)
            {
                case 4: return "Rất phù hợp";
                case 3: return "Phù hợp";
                case 2: return "Ít phù hợp";
                default: return "Không phù hợp";
            }
        }

        public static string GetLevelColorHex(int levelCode)
        {
            switch (levelCode)
            {
                case 4: return ColorVerySuitable;
                case 3: return ColorSuitable;
                case 2: return ColorLessSuitable;
                default: return ColorNotSuitable;
            }
        }

        /// <summary>
        /// Kiểm tra toàn bộ tiền điều kiện UC13.4 (luồng 1a đồng nhất lưới/đủ lớp chuẩn hóa,
        /// lớp C_total, và luồng 2a trọng số hợp lệ CR &lt; 0,10).
        /// </summary>
        public static OverlayInputCheckResult ValidateInputs(Scenario scenario, IMap map, string outputGdbPath)
        {
            var check = new OverlayInputCheckResult();

            if (scenario == null)
            {
                check.StandardizedMessage = "Chưa có kịch bản hiện hành.";
                check.ConstraintMessage = "Chưa có kịch bản hiện hành.";
                check.WeightsMessage = "Chưa có kịch bản hiện hành.";
                return check;
            }

            // 1. Kiểm tra trọng số (luồng 2a)
            string weightReason;
            if (SuitabilityMapService.AreWeightsReady(scenario, out weightReason))
            {
                check.WeightsReady = true;
                bool isWarn;
                string summary = ScenarioService.FormatWeightSummary(scenario, out isWarn);
                check.WeightsMessage = summary;
            }
            else
            {
                check.WeightsReady = false;
                check.WeightsMessage = weightReason;
            }

            // 2. Kiểm tra tất cả các lớp tiêu chí nhân tố đã chuẩn hóa & đồng nhất lưới (luồng 1a)
            List<Criterion> factors = (scenario.Criteria ?? new List<Criterion>())
                .Where(c => c.Type == CriterionType.NhanTo)
                .ToList();

            if (factors.Count == 0)
            {
                check.StandardizedMessage = "Kịch bản chưa có tiêu chí nhân tố nào.";
            }
            else
            {
                var missingCodes = new List<string>();
                var scales = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                int refWidth = 0, refHeight = 0;
                double refCellX = 0, refCellY = 0;
                IEnvelope refExtent = null;
                ISpatialReference refSr = null;
                string refCode = string.Empty;
                string gridMismatchMsg = null;

                foreach (Criterion f in factors)
                {
                    string path = ResolveStandardizedRasterPath(f, scenario, outputGdbPath);
                    if (string.IsNullOrEmpty(path))
                    {
                        missingCodes.Add(f.Code);
                        continue;
                    }

                    check.FactorRasterPaths[f.Code] = path;
                    scales.Add(string.IsNullOrWhiteSpace(f.StandardizedScale) ? "1-5" : f.StandardizedScale.Trim());

                    // Kiểm tra thông số lưới (header nhanh, không đọc PixelData)
                    int w, h;
                    double cx, cy;
                    IEnvelope ext;
                    ISpatialReference sr;
                    string hErr;
                    if (!ReadRasterHeader(path, out w, out h, out cx, out cy, out ext, out sr, out hErr))
                    {
                        gridMismatchMsg = string.Format("Không đọc được thông tin lưới của {0}: {1}", f.Code, hErr);
                        break;
                    }

                    if (refWidth == 0)
                    {
                        refWidth = w;
                        refHeight = h;
                        refCellX = cx;
                        refCellY = cy;
                        refExtent = ext;
                        refSr = sr;
                        refCode = f.Code;
                    }
                    else
                    {
                        string diffReason = CompareGridHeaders(refWidth, refHeight, refCellX, refCellY, refExtent, refSr, w, h, cx, cy, ext, sr);
                        if (!string.IsNullOrEmpty(diffReason))
                        {
                            gridMismatchMsg = string.Format(
                                "Lớp chuẩn hóa của {0} không đồng nhất lưới với {1} ({2}). Hãy chạy lại UC13.1 & UC13.2.",
                                f.Code,
                                refCode,
                                diffReason);
                            break;
                        }
                    }
                }

                if (missingCodes.Count > 0)
                {
                    check.AllStandardizedReady = false;
                    check.StandardizedMessage = string.Format(
                        "Thiếu lớp chuẩn hóa cho: {0}. Vui lòng hoàn tất tab 2 (UC13.2).",
                        string.Join(", ", missingCodes));
                }
                else if (!string.IsNullOrEmpty(gridMismatchMsg))
                {
                    check.AllStandardizedReady = false;
                    check.StandardizedMessage = gridMismatchMsg;
                }
                else if (scales.Count > 1)
                {
                    check.AllStandardizedReady = false;
                    check.StandardizedMessage = string.Format(
                        "Các lớp tiêu chí đang dùng lẫn thang điểm ({0}). Vui lòng chuẩn hóa lại cùng một thang điểm ở tab 2 (UC13.2).",
                        string.Join(" và ", scales));
                }
                else
                {
                    check.CommonScaleCode = scales.FirstOrDefault() ?? "1-5";
                    check.AllStandardizedReady = true;
                    string crsLabel = refSr != null && refSr.FactoryCode > 0
                        ? "EPSG:" + refSr.FactoryCode
                        : (scenario.Environment != null ? scenario.Environment.CoordinateSystemCode : "—");
                    check.StandardizedMessage = string.Format(
                        ViCulture,
                        "{0} lớp tiêu chí chuẩn hóa cùng phạm vi ({1}×{2}), ô {3:0.#} m, {4}, thang {5}",
                        factors.Count,
                        refWidth,
                        refHeight,
                        refCellX,
                        crsLabel,
                        check.CommonScaleCode.Replace("-", "–"));
                }

                // 3. Kiểm tra lớp ràng buộc tổng hợp C_total
                string cPath = ResolveCompositeConstraintPath(scenario, outputGdbPath);
                if (string.IsNullOrEmpty(cPath))
                {
                    check.ConstraintReady = false;
                    check.ConstraintMessage = string.Format(
                        "Chưa tạo lớp ràng buộc tổng hợp {0}. Vui lòng chạy tab 3 (UC13.3).",
                        ConstraintService.GetCompositeRasterName(scenario));
                }
                else
                {
                    int cw, ch;
                    double ccx, ccy;
                    IEnvelope cext;
                    ISpatialReference csr;
                    string chErr;
                    if (!ReadRasterHeader(cPath, out cw, out ch, out ccx, out ccy, out cext, out csr, out chErr))
                    {
                        check.ConstraintReady = false;
                        check.ConstraintMessage = "Không đọc được lớp C_total: " + chErr;
                    }
                    else if (refWidth > 0)
                    {
                        string diff = CompareGridHeaders(refWidth, refHeight, refCellX, refCellY, refExtent, refSr, cw, ch, ccx, ccy, cext, csr);
                        if (!string.IsNullOrEmpty(diff))
                        {
                            check.ConstraintReady = false;
                            check.ConstraintMessage = string.Format(
                                "Lớp ràng buộc {0} không đồng nhất lưới với {1} ({2}). Vui lòng chạy lại tab 3 (UC13.3).",
                                ConstraintService.GetCompositeRasterName(scenario),
                                refCode,
                                diff);
                        }
                        else
                        {
                            check.ConstraintReady = true;
                            check.ConstraintRasterPath = cPath;
                            check.ConstraintMessage = "Lớp ràng buộc tổng hợp " + ConstraintService.GetCompositeRasterName(scenario) + " đã tạo (khớp lưới)";
                        }
                    }
                    else
                    {
                        check.ConstraintReady = true;
                        check.ConstraintRasterPath = cPath;
                        check.ConstraintMessage = "Lớp ràng buộc tổng hợp " + ConstraintService.GetCompositeRasterName(scenario) + " đã tạo";
                    }
                }
            }

            return check;
        }

        /// <summary>
        /// Thực thi chồng xếp S = (Σ wi·xi) × Π cj, phân 4 mức, ghi ThichNghi_&lt;KB&gt; (Float32)
        /// và ThichNghi_Muc_&lt;KB&gt; (Byte 1–4 kèm ký hiệu màu 4 mức), thống kê diện tích (ha, %).
        /// </summary>
        public static OverlayRunResult RunOverlay(
            Scenario scenario,
            OverlayInputCheckResult check,
            double[] levelThresholds,
            IMap map,
            string outputGdbPath)
        {
            var result = new OverlayRunResult();
            var sw = Stopwatch.StartNew();

            try
            {
                if (scenario == null || check == null || !check.IsReadyToRun)
                {
                    result.Message = "Chưa đủ điều kiện đầu vào để chạy chồng xếp (kiểm tra lại mục Kiểm tra đầu vào).";
                    return result;
                }

                if (levelThresholds == null || levelThresholds.Length != 3 ||
                    !(levelThresholds[0] < levelThresholds[1] && levelThresholds[1] < levelThresholds[2]))
                {
                    result.Message = "Ba ngưỡng phân mức S phải tăng dần chặt (Ngưỡng 1 < Ngưỡng 2 < Ngưỡng 3).";
                    return result;
                }

                double scaleMax = GetScaleMax(check.CommonScaleCode);
                if (levelThresholds[0] < 0 || levelThresholds[2] > scaleMax + 1e-6)
                {
                    result.Message = string.Format(
                        ViCulture,
                        "Ngưỡng phân mức S phải nằm trong khoảng [0; {0:0.##}].",
                        scaleMax);
                    return result;
                }

                string gdbErr;
                if (!GeoprocessorHelper.EnsureFileGdbExists(outputGdbPath, out gdbErr))
                {
                    result.Message = gdbErr;
                    return result;
                }

                // Đọc lớp ràng buộc tổng hợp C_total làm mặt nạ ranh giới nghiên cứu
                string readErr;
                RasterGridData constraintGrid = StandardizationService.ReadRaster(check.ConstraintRasterPath, out readErr);
                if (constraintGrid == null)
                {
                    result.Message = "Không đọc được lớp ràng buộc tổng hợp: " + readErr;
                    return result;
                }

                // Đọc tất cả các lớp tiêu chí nhân tố chuẩn hóa và trọng số wi
                List<Criterion> factors = scenario.Criteria.Where(c => c.Type == CriterionType.NhanTo).ToList();
                var grids = new List<RasterGridData>(factors.Count);
                var weights = new List<double>(factors.Count);

                foreach (Criterion f in factors)
                {
                    string fPath;
                    if (!check.FactorRasterPaths.TryGetValue(f.Code, out fPath))
                    {
                        result.Message = "Thiếu lớp chuẩn hóa cho tiêu chí " + f.Code;
                        return result;
                    }

                    RasterGridData fg = StandardizationService.ReadRaster(fPath, out readErr);
                    if (fg == null)
                    {
                        result.Message = "Không đọc được lớp chuẩn hóa " + f.Code + ": " + readErr;
                        return result;
                    }

                    if (fg.Width != constraintGrid.Width || fg.Height != constraintGrid.Height)
                    {
                        result.Message = string.Format("Kích thước lưới của {0} ({1}×{2}) không khớp với C_total ({3}×{4}).",
                            f.Code, fg.Width, fg.Height, constraintGrid.Width, constraintGrid.Height);
                        return result;
                    }

                    double w = f.Weight ?? 0.0;
                    grids.Add(fg);
                    weights.Add(w);
                }

                // Đọc mặt nạ ranh giới nghiên cứu gốc (DEM_30m / SnapRasterLayer) để đảm bảo các ô ngoài ranh giới luôn là NoData
                bool[] studyOutsideMask = null;
                string maskLayerName = (scenario.Environment != null && !string.IsNullOrWhiteSpace(scenario.Environment.SnapRasterLayer))
                    ? scenario.Environment.SnapRasterLayer
                    : "DEM_30m";
                ILayer maskLayer = AnalysisEnvironmentService.FindLayerByName(map, maskLayerName);
                string maskPath = WorkspaceHelper.GetLayerDatasetPath(maskLayer);
                if (!string.IsNullOrEmpty(maskPath))
                {
                    string maskErr;
                    RasterGridData maskGrid = StandardizationService.ReadRaster(maskPath, out maskErr);
                    if (maskGrid != null && maskGrid.Width == constraintGrid.Width && maskGrid.Height == constraintGrid.Height)
                    {
                        studyOutsideMask = maskGrid.IsNoData;
                    }
                }

                int total = constraintGrid.Width * constraintGrid.Height;
                var scoreValues = new float[total];
                var levelValues = new float[total];
                var outNoData = new bool[total];

                double t1 = levelThresholds[0];
                double t2 = levelThresholds[1];
                double t3 = levelThresholds[2];

                long[] levelCounts = new long[5]; // index 1..4
                long validStudyCells = 0;
                long reweightedCells = 0;
                double sMin = double.PositiveInfinity;
                double sMax = double.NegativeInfinity;
                int factorCount = grids.Count;

                for (int i = 0; i < total; i++)
                {
                    if (constraintGrid.IsNoData[i] || (studyOutsideMask != null && studyOutsideMask[i]))
                    {
                        outNoData[i] = true;
                        scoreValues[i] = StandardizationService.OutputNoDataValue;
                        levelValues[i] = StandardizationService.OutputNoDataValue;
                        continue;
                    }

                    validStudyCells++;
                    double cVal = constraintGrid.Values[i];
                    if (cVal <= 0.5)
                    {
                        // Bị loại trừ bởi ràng buộc cứng => S = 0, mức 1 (Không phù hợp)
                        scoreValues[i] = 0.0f;
                        levelValues[i] = 1.0f;
                        levelCounts[1]++;
                        if (0.0 < sMin) sMin = 0.0;
                        if (0.0 > sMax) sMax = 0.0;
                        continue;
                    }

                    double weightedSum = 0.0;
                    double weightPresent = 0.0;
                    for (int k = 0; k < factorCount; k++)
                    {
                        if (!grids[k].IsNoData[i])
                        {
                            weightedSum += weights[k] * grids[k].Values[i];
                            weightPresent += weights[k];
                        }
                    }

                    if (weightPresent <= 1e-9)
                    {
                        outNoData[i] = true;
                        scoreValues[i] = StandardizationService.OutputNoDataValue;
                        levelValues[i] = StandardizationService.OutputNoDataValue;
                        validStudyCells--;
                        continue;
                    }

                    double s;
                    if (weightPresent < 0.999)
                    {
                        // Nội suy chuẩn hóa trọng số cục bộ cho ô có tiêu chí cục bộ NoData (ví dụ ô nền SuDungDat)
                        s = weightedSum / weightPresent;
                        reweightedCells++;
                    }
                    else
                    {
                        s = weightedSum;
                    }

                    if (s < 0.0) s = 0.0;
                    if (s > scaleMax) s = scaleMax;

                    int lvl;
                    if (s >= t3 - 1e-9) lvl = 4;
                    else if (s >= t2 - 1e-9) lvl = 3;
                    else if (s >= t1 - 1e-9) lvl = 2;
                    else lvl = 1;

                    scoreValues[i] = (float)s;
                    levelValues[i] = lvl;
                    levelCounts[lvl]++;
                    if (s < sMin) sMin = s;
                    if (s > sMax) sMax = s;
                }

                if (validStudyCells == 0)
                {
                    result.Message = "Không còn ô hợp lệ nào sau khi chồng xếp.";
                    return result;
                }

                string scoreName = GetScoreRasterName(scenario);
                string levelName = GetLevelRasterName(scenario);

                // Ghi ThichNghi_<KB> (Float32) và ThichNghi_Muc_<KB> (Byte 1..4)
                WorkspaceHelper.ReleaseAndRemoveMapLayer(map, scoreName);
                WorkspaceHelper.ReleaseAndRemoveMapLayer(map, levelName);

                string writeErr;
                if (!StandardizationService.WriteFloatRasterToFileGdb(
                    constraintGrid,
                    scoreValues,
                    outNoData,
                    outputGdbPath,
                    scoreName,
                    out writeErr,
                    asByteUnsigned: false))
                {
                    result.Message = writeErr;
                    return result;
                }

                if (!StandardizationService.WriteFloatRasterToFileGdb(
                    constraintGrid,
                    levelValues,
                    outNoData,
                    outputGdbPath,
                    levelName,
                    out writeErr,
                    asByteUnsigned: true))
                {
                    result.Message = writeErr;
                    return result;
                }

                // Thêm cả 2 lớp lên bản đồ (ThichNghi_Muc ở trên cùng với ký hiệu 4 màu)
                string addErr1, addErr2;
                WorkspaceHelper.AddOrReplaceRasterLayerOnMap(map, outputGdbPath, scoreName, scoreName, out addErr1);
                ILayer levelLayer = WorkspaceHelper.AddOrReplaceRasterLayerOnMap(map, outputGdbPath, levelName, levelName, out addErr2);

                var levelRasterLayer = levelLayer as IRasterLayer;
                if (levelRasterLayer != null)
                {
                    ApplySuitabilityLevelSymbology(levelRasterLayer);
                }

                // Thống kê diện tích (ha) và tỷ lệ (%) đủ 4 mức (4 -> 3 -> 2 -> 1)
                double cellAreaM2 = Math.Abs(constraintGrid.CellSizeX * constraintGrid.CellSizeY);
                if (cellAreaM2 <= 0) cellAreaM2 = 900.0;

                var stats = new List<LevelStatistic>();
                for (int lvl = 4; lvl >= 1; lvl--)
                {
                    long cnt = levelCounts[lvl];
                    double ha = (cnt * cellAreaM2) / 10000.0;
                    double pct = validStudyCells > 0 ? (100.0 * cnt / validStudyCells) : 0.0;
                    stats.Add(new LevelStatistic
                    {
                        LevelCode = lvl,
                        LevelName = GetLevelName(lvl),
                        ColorHex = GetLevelColorHex(lvl),
                        CellCount = cnt,
                        AreaHectares = ha,
                        Percent = pct
                    });
                }

                var suitability = new SuitabilityResult
                {
                    ScoreRasterName = scoreName,
                    ScoreRasterPath = Path.Combine(outputGdbPath, scoreName),
                    LevelRasterName = levelName,
                    LevelRasterPath = Path.Combine(outputGdbPath, levelName),
                    ScaleCode = check.CommonScaleCode,
                    LevelThresholds = new List<double> { t1, t2, t3 },
                    ScoreMin = sMin,
                    ScoreMax = sMax,
                    LevelStats = stats,
                    ReweightedCellCount = reweightedCells,
                    ComputedAt = DateTime.Now
                };

                scenario.Suitability = suitability;
                scenario.Status = ScenarioStatus.DaCoBanDoThichNghi;

                if (reweightedCells > 0)
                {
                    result.WarningMessage = string.Format(
                        ViCulture,
                        "Có {0:N0} ô có dữ liệu NoData cục bộ (ví dụ ngoài đa giác sử dụng đất); hệ thống đã tự chuẩn hóa lại trọng số theo các tiêu chí có dữ liệu tại ô đó.",
                        reweightedCells);
                }

                result.Success = true;
                result.Suitability = suitability;
                result.LevelLayerOnMap = levelRasterLayer;
                result.Message = "Hoàn tất";
                return result;
            }
            catch (Exception ex)
            {
                result.Message = "Lỗi chồng xếp bản đồ thích nghi: " + ex.Message;
                return result;
            }
            finally
            {
                sw.Stop();
                result.ElapsedSeconds = sw.Elapsed.TotalSeconds;
            }
        }

        /// <summary>Áp dụng renderer phân 4 màu chuẩn SRS kèm nhãn tiếng Việt cho lớp ThichNghi_Muc_&lt;KB&gt;.</summary>
        public static void ApplySuitabilityLevelSymbology(IRasterLayer rasterLayer)
        {
            if (rasterLayer == null || rasterLayer.Raster == null) return;

            try
            {
                var uvRenderer = new RasterUniqueValueRendererClass();
                var baseRenderer = (IRasterRenderer)uvRenderer;
                baseRenderer.Raster = rasterLayer.Raster;

                uvRenderer.Field = "VALUE";
                uvRenderer.HeadingCount = 1;
                uvRenderer.set_Heading(0, "Mức thích nghi");

                int[] levels = { 4, 3, 2, 1 };
                uvRenderer.set_ClassCount(0, levels.Length);

                for (int i = 0; i < levels.Length; i++)
                {
                    int lvl = levels[i];
                    Color c = ColorTranslator.FromHtml(GetLevelColorHex(lvl));
                    var fill = new SimpleFillSymbolClass
                    {
                        Color = new RgbColorClass { Red = c.R, Green = c.G, Blue = c.B },
                        Style = esriSimpleFillStyle.esriSFSSolid,
                        Outline = new SimpleLineSymbolClass { Style = esriSimpleLineStyle.esriSLSNull }
                    };

                    uvRenderer.AddValue(0, i, (object)lvl);
                    uvRenderer.set_Label(0, i, GetLevelName(lvl));
                    uvRenderer.set_Symbol(0, i, (ISymbol)fill);
                }

                baseRenderer.Update();
                rasterLayer.Renderer = baseRenderer;
            }
            catch
            {
                // fallback: giữ renderer mặc định nếu RasterUniqueValueRenderer không áp dụng được
            }
        }

        private static string ResolveStandardizedRasterPath(Criterion c, Scenario scenario, string outputGdbPath)
        {
            if (!string.IsNullOrWhiteSpace(c.StandardizedRasterPath) && RasterExists(c.StandardizedRasterPath))
            {
                return c.StandardizedRasterPath;
            }

            string candidateName = !string.IsNullOrWhiteSpace(c.StandardizedRasterName)
                ? c.StandardizedRasterName
                : StandardizationService.GetOutputRasterName(c, scenario);

            if (!string.IsNullOrWhiteSpace(outputGdbPath) &&
                WorkspaceHelper.DatasetExistsInFileGdb(outputGdbPath, candidateName))
            {
                return Path.Combine(outputGdbPath, candidateName);
            }

            return null;
        }

        private static string ResolveCompositeConstraintPath(Scenario scenario, string outputGdbPath)
        {
            if (!string.IsNullOrWhiteSpace(scenario.CompositeConstraintRasterPath) &&
                RasterExists(scenario.CompositeConstraintRasterPath))
            {
                return scenario.CompositeConstraintRasterPath;
            }

            string name = !string.IsNullOrWhiteSpace(scenario.CompositeConstraintRasterName)
                ? scenario.CompositeConstraintRasterName
                : ConstraintService.GetCompositeRasterName(scenario);

            if (!string.IsNullOrWhiteSpace(outputGdbPath) &&
                WorkspaceHelper.DatasetExistsInFileGdb(outputGdbPath, name))
            {
                return Path.Combine(outputGdbPath, name);
            }

            return null;
        }

        private static bool RasterExists(string path)
        {
            if (string.IsNullOrWhiteSpace(path)) return false;
            int gdbIdx = path.IndexOf(".gdb\\", StringComparison.OrdinalIgnoreCase);
            if (gdbIdx >= 0)
            {
                string gdbPath = path.Substring(0, gdbIdx + 4);
                string dsName = path.Substring(gdbIdx + 5).Trim('\\', '/');
                return WorkspaceHelper.DatasetExistsInFileGdb(gdbPath, dsName);
            }
            return File.Exists(path) || Directory.Exists(path);
        }

        private static bool ReadRasterHeader(
            string rasterPath,
            out int width,
            out int height,
            out double cellX,
            out double cellY,
            out IEnvelope extent,
            out ISpatialReference sr,
            out string errorMessage)
        {
            width = 0; height = 0; cellX = 0; cellY = 0; extent = null; sr = null; errorMessage = null;

            IWorkspaceFactory wsf = null;
            IWorkspace ws = null;
            IRasterDataset rd = null;
            IRaster r = null;
            try
            {
                int gdbIdx = rasterPath.IndexOf(".gdb\\", StringComparison.OrdinalIgnoreCase);
                if (gdbIdx >= 0)
                {
                    string gdbPath = rasterPath.Substring(0, gdbIdx + 4);
                    string dsName = rasterPath.Substring(gdbIdx + 5).Trim('\\', '/');
                    wsf = new ESRI.ArcGIS.DataSourcesGDB.FileGDBWorkspaceFactoryClass();
                    ws = wsf.OpenFromFile(gdbPath, 0);
                    rd = ((IRasterWorkspaceEx)ws).OpenRasterDataset(dsName);
                }
                else
                {
                    wsf = new RasterWorkspaceFactoryClass();
                    ws = wsf.OpenFromFile(Path.GetDirectoryName(rasterPath), 0);
                    rd = ((IRasterWorkspace)ws).OpenRasterDataset(Path.GetFileName(rasterPath));
                }

                r = rd.CreateDefaultRaster();
                var props = (IRasterProps)r;
                width = props.Width;
                height = props.Height;
                IPnt cs = props.MeanCellSize();
                cellX = cs != null ? cs.X : 0;
                cellY = cs != null ? cs.Y : 0;
                extent = props.Extent;
                sr = props.SpatialReference;
                return width > 0 && height > 0;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
            finally
            {
                ArcComHelper.ReleaseComObject(r);
                ArcComHelper.ReleaseComObject(rd);
                ArcComHelper.ReleaseComObject(ws);
                ArcComHelper.ReleaseComObject(wsf);
            }
        }

        private static string CompareGridHeaders(
            int refW, int refH, double refCx, double refCy, IEnvelope refExt, ISpatialReference refSr,
            int w, int h, double cx, double cy, IEnvelope ext, ISpatialReference sr)
        {
            if (refW != w || refH != h)
            {
                return string.Format("kích thước {0}×{1} khác {2}×{3}", w, h, refW, refH);
            }
            if (Math.Abs(refCx - cx) > 0.05 || Math.Abs(refCy - cy) > 0.05)
            {
                return string.Format(ViCulture, "kích thước ô {0:0.##}×{1:0.##} m khác {2:0.##}×{3:0.##} m", cx, cy, refCx, refCy);
            }
            if (refSr != null && sr != null && !GeoprocessorHelper.AreSpatialReferencesEquivalent(refSr, sr))
            {
                return "khác hệ tọa độ";
            }
            if (refExt != null && ext != null &&
                (Math.Abs(refExt.XMin - ext.XMin) > 0.5 || Math.Abs(refExt.YMin - ext.YMin) > 0.5))
            {
                return "lệch gốc căn lưới (Snap Raster)";
            }
            return null;
        }
    }
}
