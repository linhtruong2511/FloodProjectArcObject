using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using ESRI.ArcGIS.Carto;
using ESRI.ArcGIS.ConversionTools;
using ESRI.ArcGIS.DataManagementTools;
using ESRI.ArcGIS.DataSourcesGDB;
using ESRI.ArcGIS.Display;
using ESRI.ArcGIS.esriSystem;
using ESRI.ArcGIS.Geodatabase;
using ESRI.ArcGIS.Geometry;
using ESRI.ArcGIS.Geoprocessor;
using FloodProject.Models;
using FloodProject.Utils;
using Path = System.IO.Path;

namespace FloodProject.Services
{
    /// <summary>Tham số đầu vào của UC14: Lựa chọn và xếp hạng phương án.</summary>
    public sealed class OptionSelectionParams
    {
        public bool UseVerySuitableLevel { get; set; } = true;
        public double ScoreThreshold { get; set; } = 4.0;
        public double MinAreaSquareMeters { get; set; } = 5000.0;
        public int RequestedCount { get; set; } = 5;
        public double ServiceRadiusMeters { get; set; } = 2000.0;
    }

    /// <summary>Kết quả thực thi UC14: trích xuất vùng ứng viên, tính chỉ tiêu, xếp hạng và ghi VungUngVien.</summary>
    public sealed class OptionSelectionRunResult
    {
        public bool Success { get; set; }
        public bool NoRegionsFound { get; set; }
        public bool FewerThanRequested { get; set; }
        public OptionSelectionResult Result { get; set; }
        public IFeatureLayer CandidateLayerOnMap { get; set; }
        public string Message { get; set; } = string.Empty;
        public string WarningMessage { get; set; } = string.Empty;
        public double ElapsedSeconds { get; set; }
    }

    /// <summary>
    /// Dịch vụ trích xuất vùng ứng viên, tính chỉ tiêu đánh giá, xếp hạng và làm nổi bật phương án
    /// trên bản đồ theo UC14 (RQ-09, RQ-10; SRS Bảng 2.16).
    /// </summary>
    public static class OptionSelectionService
    {
        public const string CandidateFeatureClassName = "VungUngVien";
        private static readonly CultureInfo ViCulture = CultureInfo.GetCultureInfo("vi-VN");

        // Bộ nhớ đệm chỉ mục không gian trong phiên để các lần chạy lại (đổi ngưỡng/bán kính/UC15) hoàn tất trong vài giây
        private static string _cachedFloodKey;
        private static SpatialBucketGrid<FloodPolyCache> _cachedFloodGrid;
        private static string _cachedDwellingKey;
        private static SpatialBucketGrid<DwellingPoint> _cachedDwellingGrid;
        private static string _cachedRoadKey;
        private static SpatialBucketGrid<RoadSegment> _cachedRoadGrid;

        /// <summary>Kiểm tra kịch bản đã có bản đồ thích nghi để chạy UC14 hay chưa (tiền điều kiện).</summary>
        public static bool HasSuitabilityMap(
            Scenario scenario,
            string outputGdbPath,
            out string scoreRasterPath,
            out string levelRasterPath,
            out string errorMessage)
        {
            scoreRasterPath = null;
            levelRasterPath = null;
            errorMessage = null;

            if (scenario == null)
            {
                errorMessage = "Chưa có kịch bản hiện hành.";
                return false;
            }

            if (scenario.Suitability != null)
            {
                if (RasterPathExists(scenario.Suitability.ScoreRasterPath))
                    scoreRasterPath = scenario.Suitability.ScoreRasterPath;
                if (RasterPathExists(scenario.Suitability.LevelRasterPath))
                    levelRasterPath = scenario.Suitability.LevelRasterPath;
            }

            if (string.IsNullOrEmpty(scoreRasterPath) && !string.IsNullOrWhiteSpace(outputGdbPath))
            {
                string name = OverlayService.GetScoreRasterName(scenario);
                if (WorkspaceHelper.DatasetExistsInFileGdb(outputGdbPath, name))
                {
                    scoreRasterPath = Path.Combine(outputGdbPath, name);
                }
            }

            if (string.IsNullOrEmpty(levelRasterPath) && !string.IsNullOrWhiteSpace(outputGdbPath))
            {
                string name = OverlayService.GetLevelRasterName(scenario);
                if (WorkspaceHelper.DatasetExistsInFileGdb(outputGdbPath, name))
                {
                    levelRasterPath = Path.Combine(outputGdbPath, name);
                }
            }

            if (string.IsNullOrEmpty(scoreRasterPath) || string.IsNullOrEmpty(levelRasterPath))
            {
                errorMessage = string.Format(
                    "Kịch bản '{0}' chưa có bản đồ thích nghi (ThichNghi / ThichNghi_Muc).\nVui lòng chạy Phân tích → Xây dựng bản đồ thích nghi (UC13) trước.",
                    scenario.DisplayTitle);
                return false;
            }

            return true;
        }

        /// <summary>Kiểm tra hợp lệ các tham số trích xuất (UC14: luồng thay thế 2a).</summary>
        public static bool ValidateParameters(
            OptionSelectionParams parameters,
            Scenario scenario,
            double scoreMin,
            double scoreMax,
            out string errorMessage)
        {
            errorMessage = null;
            if (parameters == null)
            {
                errorMessage = "Thiếu tham số trích xuất phương án.";
                return false;
            }

            double scaleMax = scenario != null && scenario.Suitability != null
                ? OverlayService.GetScaleMax(scenario.Suitability.ScaleCode)
                : Math.Max(5.0, scoreMax);

            if (!parameters.UseVerySuitableLevel)
            {
                double allowedMax = Math.Max(scaleMax, scoreMax);
                if (!ArcComHelper.IsFinite(parameters.ScoreThreshold) ||
                    parameters.ScoreThreshold < 0.0 ||
                    parameters.ScoreThreshold > allowedMax)
                {
                    errorMessage = string.Format(
                        ViCulture,
                        "Ngưỡng S ({0:0.##}) nằm ngoài miền giá trị hợp lệ [0; {1:0.##}].",
                        parameters.ScoreThreshold,
                        allowedMax);
                    return false;
                }
            }

            if (!ArcComHelper.IsFinite(parameters.MinAreaSquareMeters) || parameters.MinAreaSquareMeters <= 0.0)
            {
                errorMessage = "Diện tích tối thiểu phải lớn hơn 0 (m²).";
                return false;
            }

            if (parameters.RequestedCount < 1)
            {
                errorMessage = "Số phương án đề xuất phải là số nguyên lớn hơn hoặc bằng 1.";
                return false;
            }

            if (!ArcComHelper.IsFinite(parameters.ServiceRadiusMeters) || parameters.ServiceRadiusMeters <= 0.0)
            {
                errorMessage = "Bán kính phục vụ phải lớn hơn 0 (m).";
                return false;
            }

            return true;
        }

        /// <summary>
        /// Thực thi trọn quy trình UC14: lọc ô → gom vùng liên thông 4 hướng → loại mảnh nhỏ →
        /// chuyển raster sang polygon → tính chỉ tiêu vector &amp; độ dốc → xếp hạng →
        /// ghi VungUngVien (giữ các kịch bản khác) → hiển thị lên bản đồ.
        /// </summary>
        public static OptionSelectionRunResult RunSelection(
            Scenario scenario,
            OptionSelectionParams parameters,
            IMap map,
            string outputGdbPath,
            string baseGdbPathFallback = null,
            Action<string> progressCallback = null)
        {
            var run = new OptionSelectionRunResult();
            var sw = Stopwatch.StartNew();

            try
            {
                string scorePath, levelPath, err;
                if (!HasSuitabilityMap(scenario, outputGdbPath, out scorePath, out levelPath, out err))
                {
                    run.Message = err;
                    return run;
                }

                if (!GeoprocessorHelper.EnsureFileGdbExists(outputGdbPath, out err))
                {
                    run.Message = err;
                    return run;
                }

                progressCallback?.Invoke("Đang đọc bản đồ thích nghi...");
                RasterGridData scoreGrid = StandardizationService.ReadRaster(scorePath, out err);
                if (scoreGrid == null)
                {
                    run.Message = "Không thể đọc lớp điểm thích nghi: " + err;
                    return run;
                }

                RasterGridData levelGrid = StandardizationService.ReadRaster(levelPath, out err);
                if (levelGrid == null)
                {
                    run.Message = "Không thể đọc lớp mức thích nghi: " + err;
                    return run;
                }

                if (!ValidateParameters(parameters, scenario, scoreGrid.MinValue, scoreGrid.MaxValue, out err))
                {
                    run.Message = err;
                    return run;
                }

                int width = scoreGrid.Width;
                int height = scoreGrid.Height;
                int totalCells = width * height;
                double cellAreaM2 = Math.Abs(scoreGrid.CellSizeX * scoreGrid.CellSizeY);
                if (cellAreaM2 <= 0) cellAreaM2 = 900.0;

                // 1. Lọc ô đạt điều kiện
                progressCallback?.Invoke("Đang lọc ô đạt điều kiện và gom vùng liên thông...");
                var qualified = new bool[totalCells];
                int qualifiedCount = 0;
                double thresh = parameters.ScoreThreshold;
                for (int i = 0; i < totalCells; i++)
                {
                    if (scoreGrid.IsNoData[i]) continue;
                    bool ok = parameters.UseVerySuitableLevel
                        ? (!levelGrid.IsNoData[i] && Math.Round(levelGrid.Values[i]) >= 4.0)
                        : (scoreGrid.Values[i] >= (float)(thresh - 1e-6));

                    if (ok)
                    {
                        qualified[i] = true;
                        qualifiedCount++;
                    }
                }

                if (qualifiedCount == 0)
                {
                    run.NoRegionsFound = true;
                    run.Message = parameters.UseVerySuitableLevel
                        ? "Không có ô nào đạt mức 'Rất phù hợp'. Hãy thử chọn chế độ ngưỡng S và hạ ngưỡng xuống."
                        : string.Format(ViCulture, "Không có ô nào đạt S ≥ {0:0.##}. Hãy hạ ngưỡng S.", thresh);
                    return run;
                }

                // 2. Gom vùng liên thông 4 hướng (khớp RasterToPolygon) và lọc diện tích tối thiểu ngay trong bộ nhớ
                var regionIdByCell = new int[totalCells];
                var regions = new List<RegionAccumulator>();
                var queue = new int[qualifiedCount];

                for (int start = 0; start < totalCells; start++)
                {
                    if (!qualified[start] || regionIdByCell[start] != 0) continue;

                    int head = 0, tail = 0;
                    queue[tail++] = start;
                    regionIdByCell[start] = -1; // đánh dấu tạm đã thăm

                    var memberCells = new List<int>();
                    double sumScore = 0.0;
                    int minX = width, maxX = -1, minY = height, maxY = -1;

                    while (head < tail)
                    {
                        int cur = queue[head++];
                        memberCells.Add(cur);
                        sumScore += scoreGrid.Values[cur];

                        int x = cur % width;
                        int y = cur / width;
                        if (x < minX) minX = x;
                        if (x > maxX) maxX = x;
                        if (y < minY) minY = y;
                        if (y > maxY) maxY = y;

                        if (x > 0)
                        {
                            int n = cur - 1;
                            if (qualified[n] && regionIdByCell[n] == 0) { regionIdByCell[n] = -1; queue[tail++] = n; }
                        }
                        if (x < width - 1)
                        {
                            int n = cur + 1;
                            if (qualified[n] && regionIdByCell[n] == 0) { regionIdByCell[n] = -1; queue[tail++] = n; }
                        }
                        if (y > 0)
                        {
                            int n = cur - width;
                            if (qualified[n] && regionIdByCell[n] == 0) { regionIdByCell[n] = -1; queue[tail++] = n; }
                        }
                        if (y < height - 1)
                        {
                            int n = cur + width;
                            if (qualified[n] && regionIdByCell[n] == 0) { regionIdByCell[n] = -1; queue[tail++] = n; }
                        }
                    }

                    double approxAreaM2 = memberCells.Count * cellAreaM2;
                    if (approxAreaM2 + 1e-6 < parameters.MinAreaSquareMeters)
                    {
                        continue; // loại mảnh nhỏ hơn diện tích tối thiểu
                    }

                    int newId = regions.Count + 1;
                    foreach (int idx in memberCells)
                    {
                        regionIdByCell[idx] = newId;
                    }

                    regions.Add(new RegionAccumulator
                    {
                        Id = newId,
                        CellCount = memberCells.Count,
                        MemberCells = memberCells,
                        SumScore = sumScore,
                        AreaSquareMeters = approxAreaM2,
                        AreaHectares = approxAreaM2 / 10000.0
                    });
                }

                // Dọn các cell đánh dấu tạm (-1) về 0
                for (int i = 0; i < totalCells; i++)
                {
                    if (regionIdByCell[i] < 0) regionIdByCell[i] = 0;
                }

                if (regions.Count == 0)
                {
                    run.NoRegionsFound = true;
                    run.Message = string.Format(
                        ViCulture,
                        "Có {0:N0} ô đạt điều kiện nhưng không có vùng liên thông nào đạt diện tích tối thiểu {1:N0} m². Hãy hạ ngưỡng S hoặc diện tích tối thiểu.",
                        qualifiedCount,
                        parameters.MinAreaSquareMeters);
                    return run;
                }

                // 3. Đọc độ dốc trung bình từ DoDoc_30m (nếu tìm thấy)
                progressCallback?.Invoke("Đang tính độ dốc trung bình cho từng vùng...");
                RasterGridData slopeGrid = TryReadSlopeGrid(map, scenario, baseGdbPathFallback);
                bool slopeAvailable = slopeGrid != null && slopeGrid.Width == width && slopeGrid.Height == height;
                if (slopeAvailable)
                {
                    foreach (RegionAccumulator reg in regions)
                    {
                        double sumSlope = 0.0;
                        int slopeCount = 0;
                        foreach (int idx in reg.MemberCells)
                        {
                            if (!slopeGrid.IsNoData[idx])
                            {
                                sumSlope += slopeGrid.Values[idx];
                                slopeCount++;
                            }
                        }
                        reg.MeanSlopeDegrees = slopeCount > 0 ? sumSlope / slopeCount : 0.0;
                    }
                }
                else
                {
                    run.WarningMessage = AppendWarning(run.WarningMessage, "Không tìm thấy lớp DoDoc_30m cùng lưới; độ dốc trung bình tạm ghi 0°.");
                }

                // 4. Chuyển các vùng đạt chuẩn sang Polygon bằng ArcGIS RasterToPolygon (NO_SIMPLIFY)
                progressCallback?.Invoke(string.Format("Đang chuyển {0} vùng ứng viên sang polygon...", regions.Count));
                Dictionary<int, IPolygon> polygonsById = ConvertRegionsToPolygons(
                    scoreGrid,
                    regionIdByCell,
                    regions.Count,
                    outputGdbPath,
                    out err);

                if (polygonsById == null || polygonsById.Count == 0)
                {
                    run.Message = "Không thể chuyển vùng ứng viên sang polygon: " + (err ?? "Không rõ nguyên nhân.");
                    return run;
                }

                // Lọc lại chính xác theo diện tích hình học polygon
                var survivingRegions = new List<RegionAccumulator>();
                foreach (RegionAccumulator reg in regions)
                {
                    IPolygon poly;
                    if (!polygonsById.TryGetValue(reg.Id, out poly) || poly == null || poly.IsEmpty) continue;

                    double areaM2 = ((IArea)poly).Area;
                    if (areaM2 < 0) areaM2 = Math.Abs(areaM2);
                    if (areaM2 + 1e-6 < parameters.MinAreaSquareMeters) continue;

                    reg.Geometry = poly;
                    reg.AreaSquareMeters = areaM2;
                    reg.AreaHectares = areaM2 / 10000.0;
                    IPoint centroid = ((IArea)poly).Centroid;
                    if (centroid != null && !centroid.IsEmpty)
                    {
                        reg.CentroidX = centroid.X;
                        reg.CentroidY = centroid.Y;
                    }
                    reg.MeanScore = reg.CellCount > 0 ? reg.SumScore / reg.CellCount : 0.0;
                    survivingRegions.Add(reg);
                }

                if (survivingRegions.Count == 0)
                {
                    run.NoRegionsFound = true;
                    run.Message = string.Format(
                        ViCulture,
                        "Không có vùng nào đạt diện tích tối thiểu {0:N0} m² sau khi chuyển sang polygon. Hãy hạ diện tích tối thiểu.",
                        parameters.MinAreaSquareMeters);
                    ReleasePolygons(polygonsById);
                    return run;
                }

                // 5. Tính các chỉ tiêu vector: KcDuongGan_m, SoNhaPV, DanSoPV, SoNhaNgapPV
                progressCallback?.Invoke("Đang tính khoảng cách đường giao thông và số hộ/dân phục vụ...");
                string vectorWarning;
                ComputeVectorMetrics(
                    survivingRegions,
                    scoreGrid,
                    regionIdByCell,
                    parameters.ServiceRadiusMeters,
                    map,
                    baseGdbPathFallback,
                    progressCallback,
                    out vectorWarning);
                if (!string.IsNullOrEmpty(vectorWarning))
                {
                    run.WarningMessage = AppendWarning(run.WarningMessage, vectorWarning);
                }

                // 6. Xếp hạng: ưu tiên Điểm TN TB giảm dần → Số nhà PV giảm dần → KC đường tăng dần → Diện tích giảm dần
                List<RegionAccumulator> ranked = survivingRegions
                    .OrderByDescending(r => Math.Round(r.MeanScore, 6))
                    .ThenByDescending(r => r.HouseholdsServed)
                    .ThenBy(r => r.DistanceToRoadMeters)
                    .ThenByDescending(r => r.AreaSquareMeters)
                    .ToList();

                int totalQualified = ranked.Count;
                int showCount = Math.Min(parameters.RequestedCount, totalQualified);
                run.FewerThanRequested = totalQualified < parameters.RequestedCount;

                string kbCode = WorkspaceHelper.SanitizeDatasetName(
                    !string.IsNullOrWhiteSpace(scenario.Code) ? scenario.Code : "KB01",
                    "KB01");

                var topRegions = ranked.Take(showCount).ToList();
                var options = new List<CandidateOption>(showCount);

                for (int i = 0; i < topRegions.Count; i++)
                {
                    RegionAccumulator r = topRegions[i];
                    int rank = i + 1;
                    string shortCode = "PA" + rank.ToString("00", CultureInfo.InvariantCulture);
                    string fullCode = kbCode + "_" + shortCode;

                    options.Add(new CandidateOption
                    {
                        OptionCode = fullCode,
                        ShortCode = shortCode,
                        ScenarioCode = scenario.Code ?? kbCode,
                        Rank = rank,
                        AreaSquareMeters = r.AreaSquareMeters,
                        AreaHectares = r.AreaHectares,
                        MeanScore = r.MeanScore,
                        DistanceToRoadMeters = r.DistanceToRoadMeters,
                        MeanSlopeDegrees = r.MeanSlopeDegrees,
                        HouseholdsServed = r.HouseholdsServed,
                        PopulationServed = r.PopulationServed,
                        FloodedHouseholdsServed = r.FloodedHouseholdsServed,
                        CentroidX = r.CentroidX,
                        CentroidY = r.CentroidY,
                        IsSelected = (rank == 1)
                    });
                }

                // 7. Ghi lớp VungUngVien vào File GDB kết quả (giữ nguyên kết quả của các kịch bản khác)
                progressCallback?.Invoke("Đang ghi lớp VungUngVien vào cơ sở dữ liệu kết quả...");
                if (map != null)
                {
                    WorkspaceHelper.ReleaseAndRemoveMapLayer(map, CandidateFeatureClassName);
                }

                string fcPath;
                if (!SaveCandidatesToFileGdb(outputGdbPath, scenario.Code ?? kbCode, options, topRegions, scoreGrid.SpatialReference, out fcPath, out err))
                {
                    ReleasePolygons(polygonsById);
                    run.Message = err;
                    return run;
                }

                // 8. Thêm/cập nhật lớp VungUngVien trên bản đồ với ký hiệu nổi bật
                IFeatureLayer candidateLayer = null;
                if (map != null)
                {
                    string mapErr;
                    candidateLayer = AddOrReplaceCandidateLayerOnMap(map, outputGdbPath, scenario.Code ?? kbCode, out mapErr);
                    if (!string.IsNullOrEmpty(mapErr))
                    {
                        run.WarningMessage = AppendWarning(run.WarningMessage, mapErr);
                    }
                }

                ReleasePolygons(polygonsById);

                var selResult = new OptionSelectionResult
                {
                    FeatureClassName = CandidateFeatureClassName,
                    FeatureClassPath = fcPath,
                    UseVerySuitableLevel = parameters.UseVerySuitableLevel,
                    ScoreThreshold = parameters.ScoreThreshold,
                    MinAreaSquareMeters = parameters.MinAreaSquareMeters,
                    RequestedCount = parameters.RequestedCount,
                    ServiceRadiusMeters = parameters.ServiceRadiusMeters,
                    TotalQualifiedCount = totalQualified,
                    Options = options,
                    ComputedAt = DateTime.Now
                };

                scenario.OptionSelection = selResult;
                scenario.Status = ScenarioStatus.DaXepHang;

                run.Success = true;
                run.Result = selResult;
                run.CandidateLayerOnMap = candidateLayer;
                run.Message = "Hoàn tất";
                return run;
            }
            catch (Exception ex)
            {
                run.Message = "Lỗi lựa chọn và xếp hạng phương án: " + ex.Message;
                return run;
            }
            finally
            {
                sw.Stop();
                run.ElapsedSeconds = sw.Elapsed.TotalSeconds;
            }
        }

        /// <summary>Thêm hoặc thay thế lớp VungUngVien trên bản đồ, lọc theo mã kịch bản hiện tại và áp dụng ký hiệu nổi bật.</summary>
        public static IFeatureLayer AddOrReplaceCandidateLayerOnMap(
            IMap map,
            string outputGdbPath,
            string scenarioCode,
            out string errorMessage)
        {
            errorMessage = null;
            if (map == null || string.IsNullOrWhiteSpace(outputGdbPath) || !Directory.Exists(outputGdbPath))
            {
                errorMessage = "Không đủ thông tin bản đồ hoặc GDB kết quả để hiển thị VungUngVien.";
                return null;
            }

            IWorkspaceFactory wsf = null;
            IWorkspace ws = null;
            IFeatureClass fc = null;
            try
            {
                wsf = new FileGDBWorkspaceFactoryClass();
                ws = wsf.OpenFromFile(outputGdbPath, 0);
                var ws2 = ws as IWorkspace2;
                if (ws2 == null || !ws2.get_NameExists(esriDatasetType.esriDTFeatureClass, CandidateFeatureClassName))
                {
                    errorMessage = "Không tìm thấy lớp VungUngVien trong " + outputGdbPath;
                    return null;
                }

                fc = ((IFeatureWorkspace)ws).OpenFeatureClass(CandidateFeatureClassName);
                var fl = new FeatureLayerClass
                {
                    FeatureClass = fc,
                    Name = CandidateFeatureClassName,
                    Visible = true
                };

                var flDef = (IFeatureLayerDefinition)fl;
                if (!string.IsNullOrWhiteSpace(scenarioCode))
                {
                    string safeCode = scenarioCode.Replace("'", "''");
                    flDef.DefinitionExpression = "MaKichBan = '" + safeCode + "'";
                }

                ApplyCandidateSymbology(fl);

                WorkspaceHelper.ReleaseAndRemoveMapLayer(map, CandidateFeatureClassName);
                map.AddLayer(fl);
                // Đưa lớp VungUngVien lên trên cùng để luôn nhìn thấy rõ trên nền raster thích nghi
                try { map.MoveLayer(fl, 0); } catch { }

                return fl;
            }
            catch (Exception ex)
            {
                errorMessage = "Không thể thêm lớp VungUngVien lên bản đồ: " + ex.Message;
                return null;
            }
            finally
            {
                ArcComHelper.ReleaseComObject(fc);
                ArcComHelper.ReleaseComObject(ws);
                ArcComHelper.ReleaseComObject(wsf);
            }
        }

        /// <summary>Áp dụng ký hiệu viền xanh dương đậm / nền xanh nhạt bán trong suốt và nhãn mã PA cho VungUngVien.</summary>
        public static void ApplyCandidateSymbology(IFeatureLayer featureLayer)
        {
            if (featureLayer == null) return;
            try
            {
                var geoLayer = featureLayer as IGeoFeatureLayer;
                if (geoLayer == null) return;

                var outline = new SimpleLineSymbolClass
                {
                    Color = new RgbColorClass { Red = 0, Green = 90, Blue = 230 },
                    Width = 2.0,
                    Style = esriSimpleLineStyle.esriSLSSolid
                };
                var fill = new SimpleFillSymbolClass
                {
                    Color = new RgbColorClass { Red = 80, Green = 210, Blue = 255 },
                    Style = esriSimpleFillStyle.esriSFSHollow,
                    Outline = outline
                };

                var renderer = new SimpleRendererClass
                {
                    Symbol = (ISymbol)fill,
                    Label = "Vùng ứng viên"
                };
                geoLayer.Renderer = (IFeatureRenderer)renderer;

                // Hiển thị nhãn XepHang / MaPhuongAn
                IAnnotateLayerPropertiesCollection propsColl = geoLayer.AnnotationProperties;
                if (propsColl != null)
                {
                    propsColl.Clear();
                    var labelEngine = new LabelEngineLayerPropertiesClass();
                    labelEngine.Expression = "[MaPhuongAn]";
                    var textSym = new TextSymbolClass
                    {
                        Color = new RgbColorClass { Red = 0, Green = 35, Blue = 110 },
                        Size = 8.5,
                        HorizontalAlignment = esriTextHorizontalAlignment.esriTHACenter,
                        VerticalAlignment = esriTextVerticalAlignment.esriTVACenter
                    };
                    stdole.IFontDisp labelFont = textSym.Font;
                    if (labelFont != null)
                    {
                        labelFont.Name = "Segoe UI";
                        labelFont.Bold = true;
                        labelFont.Size = 8.5m;
                        textSym.Font = labelFont;
                    }
                    labelEngine.Symbol = textSym;
                    propsColl.Add((IAnnotateLayerProperties)labelEngine);
                    geoLayer.DisplayAnnotation = true;
                }
            }
            catch
            {
                // giữ ký hiệu mặc định nếu có lỗi COM
            }
        }

        /// <summary>Đọc hình học polygon của một phương án trong VungUngVien.</summary>
        public static IPolygon GetOptionGeometry(string outputGdbPath, string optionCode)
        {
            if (string.IsNullOrWhiteSpace(outputGdbPath) || string.IsNullOrWhiteSpace(optionCode)) return null;
            if (!WorkspaceHelper.DatasetExistsInFileGdb(outputGdbPath, CandidateFeatureClassName, esriDatasetType.esriDTFeatureClass))
                return null;

            IWorkspaceFactory wsf = null;
            IWorkspace ws = null;
            IFeatureClass fc = null;
            IFeatureCursor cursor = null;
            try
            {
                wsf = new FileGDBWorkspaceFactoryClass();
                ws = wsf.OpenFromFile(outputGdbPath, 0);
                fc = ((IFeatureWorkspace)ws).OpenFeatureClass(CandidateFeatureClassName);

                var qf = new QueryFilterClass
                {
                    WhereClause = "MaPhuongAn = '" + optionCode.Replace("'", "''") + "'"
                };
                cursor = fc.Search(qf, false);
                IFeature feat = cursor.NextFeature();
                if (feat != null && feat.ShapeCopy is IPolygon poly)
                {
                    return poly;
                }
                return null;
            }
            catch
            {
                return null;
            }
            finally
            {
                ArcComHelper.ReleaseComObject(cursor);
                ArcComHelper.ReleaseComObject(fc);
                ArcComHelper.ReleaseComObject(ws);
                ArcComHelper.ReleaseComObject(wsf);
            }
        }

        /// <summary>Chọn, làm nổi bật phương án trên lớp VungUngVien và phóng tới phạm vi bao quanh trên bản đồ chính.</summary>
        public static bool SelectAndZoomToOption(
            IMap map,
            IActiveView activeView,
            string outputGdbPath,
            string optionCode,
            out IPolygon optionGeometry)
        {
            optionGeometry = null;
            if (map == null || activeView == null || string.IsNullOrWhiteSpace(optionCode)) return false;

            try
            {
                IFeatureLayer candidateLayer = FindFeatureLayerByName(map, CandidateFeatureClassName);
                if (candidateLayer != null)
                {
                    var fs = candidateLayer as IFeatureSelection;
                    if (fs != null)
                    {
                        var qf = new QueryFilterClass
                        {
                            WhereClause = "MaPhuongAn = '" + optionCode.Replace("'", "''") + "'"
                        };
                        fs.Clear();
                        fs.SelectFeatures(qf, esriSelectionResultEnum.esriSelectionResultNew, false);
                    }
                }

                optionGeometry = GetOptionGeometry(outputGdbPath, optionCode);
                if (optionGeometry == null || optionGeometry.IsEmpty)
                {
                    return false;
                }

                IEnvelope env = optionGeometry.Envelope;
                if (env == null || env.IsEmpty) return false;

                double w = Math.Max(env.Width * 3.0, 900.0);
                double h = Math.Max(env.Height * 3.0, 900.0);
                double cx = (env.XMin + env.XMax) * 0.5;
                double cy = (env.YMin + env.YMax) * 0.5;

                IEnvelope target = new EnvelopeClass();
                target.PutCoords(cx - w * 0.5, cy - h * 0.5, cx + w * 0.5, cy + h * 0.5);
                if (optionGeometry.SpatialReference != null)
                {
                    target.SpatialReference = optionGeometry.SpatialReference;
                }

                activeView.Extent = target;
                activeView.Refresh();
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>Vẽ ảnh thu nhỏ (mini-map) thực tế của phương án đang chọn trên nền bản đồ mức thích nghi.</summary>
        public static Bitmap RenderOptionPreviewBitmap(
            RasterGridData levelGrid,
            IPolygon optionPolygon,
            int targetWidth,
            int targetHeight)
        {
            if (levelGrid == null || optionPolygon == null || optionPolygon.IsEmpty || targetWidth <= 20 || targetHeight <= 20)
            {
                return null;
            }

            IEnvelope gridExt = levelGrid.Extent;
            IEnvelope polyExt = optionPolygon.Envelope;
            if (gridExt == null || gridExt.IsEmpty || polyExt == null || polyExt.IsEmpty) return null;

            double halfW = Math.Max(polyExt.Width * 2.2, 600.0);
            double halfH = Math.Max(polyExt.Height * 2.2, 450.0);
            double cx = (polyExt.XMin + polyExt.XMax) * 0.5;
            double cy = (polyExt.YMin + polyExt.YMax) * 0.5;

            // Giữ đúng tỷ lệ khung hình ảnh thu nhỏ
            double aspect = (double)targetWidth / targetHeight;
            if (halfW / halfH > aspect) halfH = halfW / aspect;
            else halfW = halfH * aspect;

            double viewMinX = cx - halfW;
            double viewMaxX = cx + halfW;
            double viewMinY = cy - halfH;
            double viewMaxY = cy + halfH;

            var bmp = new Bitmap(targetWidth, targetHeight);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.FromArgb(245, 245, 240));
                g.SmoothingMode = SmoothingMode.AntiAlias;

                Color[] palette =
                {
                    Color.FromArgb(245, 245, 240),
                    ColorTranslator.FromHtml(OverlayService.ColorNotSuitable),
                    ColorTranslator.FromHtml(OverlayService.ColorLessSuitable),
                    ColorTranslator.FromHtml(OverlayService.ColorSuitable),
                    ColorTranslator.FromHtml(OverlayService.ColorVerySuitable)
                };

                double cellX = Math.Abs(levelGrid.CellSizeX);
                double cellY = Math.Abs(levelGrid.CellSizeY);
                if (cellX <= 0 || cellY <= 0) return bmp;

                int colStart = Math.Max(0, (int)Math.Floor((viewMinX - gridExt.XMin) / cellX));
                int colEnd = Math.Min(levelGrid.Width - 1, (int)Math.Ceiling((viewMaxX - gridExt.XMin) / cellX));
                int rowStart = Math.Max(0, (int)Math.Floor((gridExt.YMax - viewMaxY) / cellY));
                int rowEnd = Math.Min(levelGrid.Height - 1, (int)Math.Ceiling((gridExt.YMax - viewMinY) / cellY));

                double scaleX = targetWidth / (viewMaxX - viewMinX);
                double scaleY = targetHeight / (viewMaxY - viewMinY);

                for (int r = rowStart; r <= rowEnd; r++)
                {
                    double yTop = gridExt.YMax - r * cellY;
                    float py = (float)((viewMaxY - yTop) * scaleY);
                    float ph = (float)Math.Ceiling(cellY * scaleY) + 0.5f;
                    int rowOff = r * levelGrid.Width;

                    for (int c = colStart; c <= colEnd; c++)
                    {
                        int idx = rowOff + c;
                        if (levelGrid.IsNoData[idx]) continue;

                        int lvl = (int)Math.Round(levelGrid.Values[idx]);
                        if (lvl < 1 || lvl > 4) continue;

                        double xLeft = gridExt.XMin + c * cellX;
                        float px = (float)((xLeft - viewMinX) * scaleX);
                        float pw = (float)Math.Ceiling(cellX * scaleX) + 0.5f;

                        using (var br = new SolidBrush(palette[lvl]))
                        {
                            g.FillRectangle(br, px, py, pw, ph);
                        }
                    }
                }

                // Vẽ viền polygon phương án nổi bật trên nền mức thích nghi
                var rings = optionPolygon as IGeometryCollection;
                if (rings != null)
                {
                    using (var penHalo = new Pen(Color.White, 4.0f))
                    using (var penLine = new Pen(Color.FromArgb(0, 90, 230), 2.2f))
                    {
                        for (int gi = 0; gi < rings.GeometryCount; gi++)
                        {
                            var ring = rings.get_Geometry(gi) as IPointCollection;
                            if (ring == null || ring.PointCount < 3) continue;

                            var pts = new PointF[ring.PointCount];
                            for (int pi = 0; pi < ring.PointCount; pi++)
                            {
                                IPoint pt = ring.get_Point(pi);
                                pts[pi] = new PointF(
                                    (float)((pt.X - viewMinX) * scaleX),
                                    (float)((viewMaxY - pt.Y) * scaleY));
                            }
                            g.DrawPolygon(penHalo, pts);
                            g.DrawPolygon(penLine, pts);
                        }
                    }
                }
            }

            return bmp;
        }

        private sealed class RegionAccumulator
        {
            public int Id { get; set; }
            public int CellCount { get; set; }
            public List<int> MemberCells { get; set; }
            public double SumScore { get; set; }
            public double MeanScore { get; set; }
            public double AreaSquareMeters { get; set; }
            public double AreaHectares { get; set; }
            public double MeanSlopeDegrees { get; set; }
            public double DistanceToRoadMeters { get; set; }
            public long HouseholdsServed { get; set; }
            public double PopulationServed { get; set; }
            public long FloodedHouseholdsServed { get; set; }
            public double CentroidX { get; set; }
            public double CentroidY { get; set; }
            public IPolygon Geometry { get; set; }
        }

        private static Dictionary<int, IPolygon> ConvertRegionsToPolygons(
            RasterGridData template,
            int[] regionIdByCell,
            int maxRegionId,
            string gdbPath,
            out string errorMessage)
        {
            errorMessage = null;
            string tag = Guid.NewGuid().ToString("N").Substring(0, 8);
            string tmpRasterName = "__tmp_pa_ras_" + tag;
            string tmpPolyName = "__tmp_pa_poly_" + tag;
            string tmpRasterPath = Path.Combine(gdbPath, tmpRasterName);
            string tmpPolyPath = Path.Combine(gdbPath, tmpPolyName);

            int total = regionIdByCell.Length;
            var floatVals = new float[total];
            var noData = new bool[total];
            for (int i = 0; i < total; i++)
            {
                if (regionIdByCell[i] > 0)
                {
                    floatVals[i] = regionIdByCell[i];
                    noData[i] = false;
                }
                else
                {
                    floatVals[i] = StandardizationService.OutputNoDataValue;
                    noData[i] = true;
                }
            }

            // Nếu <= 254 vùng, ghi trực tiếp 8_BIT_UNSIGNED bằng helper đã xác minh.
            // Nếu > 254 vùng, dùng CopyRaster 16_BIT_UNSIGNED.
            Geoprocessor gp = GeoprocessorHelper.CreateGeoprocessor(gdbPath);
            try
            {
                if (maxRegionId <= 254)
                {
                    if (!StandardizationService.WriteFloatRasterToFileGdb(
                        template, floatVals, noData, gdbPath, tmpRasterName, out errorMessage, asByteUnsigned: true))
                    {
                        return null;
                    }
                }
                else
                {
                    string tmpFloatName = "__tmp_pa_flt_" + tag;
                    string tmpFloatPath = Path.Combine(gdbPath, tmpFloatName);
                    if (!StandardizationService.WriteFloatRasterToFileGdb(
                        template, floatVals, noData, gdbPath, tmpFloatName, out errorMessage, asByteUnsigned: false))
                    {
                        return null;
                    }
                    try
                    {
                        var copy16 = new CopyRaster
                        {
                            in_raster = tmpFloatPath,
                            out_rasterdataset = tmpRasterPath,
                            pixel_type = "16_BIT_UNSIGNED"
                        };
                        if (!GeoprocessorHelper.ExecuteTool(gp, copy16, out errorMessage))
                        {
                            return null;
                        }
                    }
                    finally
                    {
                        GeoprocessorHelper.DeleteRasterAndOrphans(gp, gdbPath, tmpFloatName);
                    }
                }

                var r2p = new RasterToPolygon
                {
                    in_raster = tmpRasterPath,
                    out_polygon_features = tmpPolyPath,
                    simplify = "NO_SIMPLIFY",
                    raster_field = "Value"
                };

                if (!GeoprocessorHelper.ExecuteTool(gp, r2p, out errorMessage))
                {
                    return null;
                }

                return ReadPolygonsGroupedByGridCode(gdbPath, tmpPolyName, out errorMessage);
            }
            finally
            {
                GeoprocessorHelper.DeleteRasterAndOrphans(gp, gdbPath, tmpRasterName);
                GeoprocessorHelper.TryDeleteDataset(gp, tmpPolyPath);
            }
        }

        private static Dictionary<int, IPolygon> ReadPolygonsGroupedByGridCode(
            string gdbPath,
            string fcName,
            out string errorMessage)
        {
            errorMessage = null;
            var result = new Dictionary<int, IPolygon>();

            IWorkspaceFactory wsf = null;
            IWorkspace ws = null;
            IFeatureClass fc = null;
            IFeatureCursor cursor = null;
            try
            {
                wsf = new FileGDBWorkspaceFactoryClass();
                ws = wsf.OpenFromFile(gdbPath, 0);
                fc = ((IFeatureWorkspace)ws).OpenFeatureClass(fcName);

                int codeIdx = fc.FindField("gridcode");
                if (codeIdx < 0) codeIdx = fc.FindField("GRIDCODE");
                if (codeIdx < 0)
                {
                    errorMessage = "Không tìm thấy trường gridcode sau khi chạy RasterToPolygon.";
                    return null;
                }

                cursor = fc.Search(null, false);
                IFeature feat;
                while ((feat = cursor.NextFeature()) != null)
                {
                    object rawCode = feat.get_Value(codeIdx);
                    if (rawCode == null || rawCode == DBNull.Value) continue;
                    int gridCode = Convert.ToInt32(rawCode, CultureInfo.InvariantCulture);

                    var poly = feat.ShapeCopy as IPolygon;
                    if (poly == null || poly.IsEmpty) continue;

                    IPolygon existing;
                    if (result.TryGetValue(gridCode, out existing) && existing != null)
                    {
                        var topo = (ITopologicalOperator)existing;
                        IGeometry unioned = topo.Union(poly);
                        if (unioned is IPolygon merged)
                        {
                            result[gridCode] = merged;
                        }
                    }
                    else
                    {
                        result[gridCode] = poly;
                    }
                }

                return result;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return null;
            }
            finally
            {
                ArcComHelper.ReleaseComObject(cursor);
                ArcComHelper.ReleaseComObject(fc);
                ArcComHelper.ReleaseComObject(ws);
                ArcComHelper.ReleaseComObject(wsf);
            }
        }

        internal struct DwellingPoint
        {
            public double X;
            public double Y;
            public double Pop;
            public bool IsFlooded;
        }

        internal struct RoadSegment
        {
            public double X1, Y1, X2, Y2;
        }

        internal sealed class FloodPolyCache
        {
            public double MinX, MinY, MaxX, MaxY;
            public List<double[]> RingsX = new List<double[]>();
            public List<double[]> RingsY = new List<double[]>();
        }

        internal sealed class SpatialBucketGrid<T>
        {
            private readonly double _cellSize;
            private readonly Dictionary<long, List<T>> _buckets = new Dictionary<long, List<T>>();

            public SpatialBucketGrid(double cellSize)
            {
                _cellSize = cellSize;
            }

            private static long MakeKey(int gx, int gy)
            {
                return ((long)gx << 32) ^ (uint)gy;
            }

            public void AddPoint(double x, double y, T item)
            {
                int gx = (int)Math.Floor(x / _cellSize);
                int gy = (int)Math.Floor(y / _cellSize);
                long key = MakeKey(gx, gy);
                List<T> list;
                if (!_buckets.TryGetValue(key, out list))
                {
                    list = new List<T>();
                    _buckets[key] = list;
                }
                list.Add(item);
            }

            public void AddEnvelope(double minX, double minY, double maxX, double maxY, T item)
            {
                int gx0 = (int)Math.Floor(minX / _cellSize);
                int gx1 = (int)Math.Floor(maxX / _cellSize);
                int gy0 = (int)Math.Floor(minY / _cellSize);
                int gy1 = (int)Math.Floor(maxY / _cellSize);
                for (int gx = gx0; gx <= gx1; gx++)
                {
                    for (int gy = gy0; gy <= gy1; gy++)
                    {
                        long key = MakeKey(gx, gy);
                        List<T> list;
                        if (!_buckets.TryGetValue(key, out list))
                        {
                            list = new List<T>();
                            _buckets[key] = list;
                        }
                        list.Add(item);
                    }
                }
            }

            public IEnumerable<List<T>> QueryBuckets(double minX, double minY, double maxX, double maxY)
            {
                int gx0 = (int)Math.Floor(minX / _cellSize);
                int gx1 = (int)Math.Floor(maxX / _cellSize);
                int gy0 = (int)Math.Floor(minY / _cellSize);
                int gy1 = (int)Math.Floor(maxY / _cellSize);
                for (int gx = gx0; gx <= gx1; gx++)
                {
                    for (int gy = gy0; gy <= gy1; gy++)
                    {
                        List<T> list;
                        if (_buckets.TryGetValue(MakeKey(gx, gy), out list))
                        {
                            yield return list;
                        }
                    }
                }
            }
        }

        private static void ComputeVectorMetrics(
            List<RegionAccumulator> regions,
            RasterGridData scoreGrid,
            int[] regionIdByCell,
            double serviceRadiusMeters,
            IMap map,
            string baseGdbPathFallback,
            Action<string> progressCallback,
            out string warningMessage)
        {
            var warnings = new List<string>();

            IFeatureClass roadFc = OpenFeatureClassByName(map, "GiaoThong", baseGdbPathFallback, out bool closeRoad);
            IFeatureClass dwellingFc = OpenFeatureClassByName(map, "DanCu", baseGdbPathFallback, out bool closeDwelling);
            IFeatureClass floodFc = OpenFeatureClassByName(map, "VungNgapLichSu", baseGdbPathFallback, out bool closeFlood);

            try
            {
                // 1. Nạp VungNgapLichSu một lần vào chỉ mục lưới trong bộ nhớ (có cache theo đường dẫn + số bản ghi)
                SpatialBucketGrid<FloodPolyCache> floodGrid = null;
                string floodKey = BuildFeatureClassCacheKey(floodFc);
                if (floodFc != null)
                {
                    if (_cachedFloodGrid != null && string.Equals(_cachedFloodKey, floodKey, StringComparison.OrdinalIgnoreCase))
                    {
                        floodGrid = _cachedFloodGrid;
                    }
                    else
                    {
                        progressCallback?.Invoke("Đang nạp vùng ngập lịch sử...");
                        floodGrid = LoadFloodPolygonsIntoGrid(floodFc, 500.0);
                        _cachedFloodGrid = floodGrid;
                        _cachedFloodKey = floodKey;
                        // Xóa cache DanCu khi dữ liệu ngập thay đổi
                        _cachedDwellingGrid = null;
                        _cachedDwellingKey = null;
                    }
                }

                // 2. Nạp DanCu (LaNhaO = 1) một lần (chỉ đọc tâm bao + dân số + cờ ngập) vào chỉ mục lưới
                SpatialBucketGrid<DwellingPoint> dwellingGrid = null;
                if (dwellingFc != null)
                {
                    string dwellingKey = BuildFeatureClassCacheKey(dwellingFc) + "|" + floodKey;
                    if (_cachedDwellingGrid != null && string.Equals(_cachedDwellingKey, dwellingKey, StringComparison.OrdinalIgnoreCase))
                    {
                        dwellingGrid = _cachedDwellingGrid;
                    }
                    else
                    {
                        progressCallback?.Invoke("Đang nạp dữ liệu nhà ở (DanCu) — lần đầu có thể mất ~30 giây...");
                        dwellingGrid = LoadDwellingsIntoGrid(dwellingFc, floodGrid, 500.0);
                        _cachedDwellingGrid = dwellingGrid;
                        _cachedDwellingKey = dwellingKey;
                    }
                }
                else
                {
                    warnings.Add("Không tìm thấy lớp DanCu; số hộ/dân phục vụ tạm ghi 0.");
                }

                // 3. Nạp các đoạn GiaoThong (TrucChinh = 1 AND BiNgap = 0) một lần vào chỉ mục lưới
                SpatialBucketGrid<RoadSegment> roadGrid = null;
                if (roadFc != null)
                {
                    string roadKey = BuildFeatureClassCacheKey(roadFc);
                    if (_cachedRoadGrid != null && string.Equals(_cachedRoadKey, roadKey, StringComparison.OrdinalIgnoreCase))
                    {
                        roadGrid = _cachedRoadGrid;
                    }
                    else
                    {
                        progressCallback?.Invoke("Đang nạp trục giao thông chính...");
                        roadGrid = LoadRoadSegmentsIntoGrid(roadFc, 500.0);
                        _cachedRoadGrid = roadGrid;
                        _cachedRoadKey = roadKey;
                    }
                }
                else
                {
                    warnings.Add("Không tìm thấy lớp GiaoThong; khoảng cách đến đường tạm ghi 0 m.");
                }

                progressCallback?.Invoke(string.Format("Đang tính chỉ tiêu đánh giá cho {0} vùng ứng viên...", regions.Count));

                int width = scoreGrid.Width;
                int height = scoreGrid.Height;
                double cellX = Math.Abs(scoreGrid.CellSizeX);
                double cellY = Math.Abs(scoreGrid.CellSizeY);
                double xMin = scoreGrid.Extent.XMin;
                double yMax = scoreGrid.Extent.YMax;
                double radiusSq = serviceRadiusMeters * serviceRadiusMeters;

                // 4. Tính nhanh chỉ tiêu cho toàn bộ vùng ứng viên bằng hình học thuần trong bộ nhớ
                foreach (RegionAccumulator reg in regions)
                {
                    if (reg.MemberCells == null || reg.MemberCells.Count == 0) continue;

                    // Chỉ lấy các ô biên của vùng (tiếp giáp nền hoặc biên lưới) để tính khoảng cách chính xác & cực nhanh
                    var bxMin = new List<double>();
                    var bxMax = new List<double>();
                    var byMin = new List<double>();
                    var byMax = new List<double>();
                    double regMinX = double.MaxValue, regMaxX = double.MinValue;
                    double regMinY = double.MaxValue, regMaxY = double.MinValue;

                    foreach (int idx in reg.MemberCells)
                    {
                        int col = idx % width;
                        int row = idx / width;
                        double cx0 = xMin + col * cellX;
                        double cx1 = cx0 + cellX;
                        double cy1 = yMax - row * cellY;
                        double cy0 = cy1 - cellY;
                        if (cx0 < regMinX) regMinX = cx0;
                        if (cx1 > regMaxX) regMaxX = cx1;
                        if (cy0 < regMinY) regMinY = cy0;
                        if (cy1 > regMaxY) regMaxY = cy1;

                        bool isBoundary =
                            col == 0 || col == width - 1 || row == 0 || row == height - 1 ||
                            regionIdByCell[idx - 1] != reg.Id ||
                            regionIdByCell[idx + 1] != reg.Id ||
                            regionIdByCell[idx - width] != reg.Id ||
                            regionIdByCell[idx + width] != reg.Id;

                        if (isBoundary)
                        {
                            bxMin.Add(cx0);
                            bxMax.Add(cx1);
                            byMin.Add(cy0);
                            byMax.Add(cy1);
                        }
                    }

                    // a) Khoảng cách gần nhất đến đường trục chính không ngập
                    if (roadGrid != null && bxMin.Count > 0)
                    {
                        reg.DistanceToRoadMeters = ComputeNearestRoadDistanceFast(
                            roadGrid, regMinX, regMinY, regMaxX, regMaxY,
                            bxMin, bxMax, byMin, byMax);
                    }

                    // b) Số nhà ở, dân số ước tính và số nhà ngập lịch sử trong bán kính phục vụ
                    if (dwellingGrid != null)
                    {
                        long houseCount = 0;
                        double popSum = 0.0;
                        long floodedCount = 0;
                        double qMinX = regMinX - serviceRadiusMeters;
                        double qMaxX = regMaxX + serviceRadiusMeters;
                        double qMinY = regMinY - serviceRadiusMeters;
                        double qMaxY = regMaxY + serviceRadiusMeters;

                        foreach (List<DwellingPoint> bucket in dwellingGrid.QueryBuckets(qMinX, qMinY, qMaxX, qMaxY))
                        {
                            for (int bi = 0; bi < bucket.Count; bi++)
                            {
                                DwellingPoint dp = bucket[bi];
                                if (dp.X < qMinX || dp.X > qMaxX || dp.Y < qMinY || dp.Y > qMaxY) continue;

                                bool inside = false;

                                // Kiểm tra nhanh điểm nằm ngay trong một ô thuộc vùng
                                if (dp.X >= regMinX && dp.X <= regMaxX && dp.Y >= regMinY && dp.Y <= regMaxY)
                                {
                                    int col = (int)Math.Floor((dp.X - xMin) / cellX);
                                    int row = (int)Math.Floor((yMax - dp.Y) / cellY);
                                    if (col >= 0 && col < width && row >= 0 && row < height &&
                                        regionIdByCell[row * width + col] == reg.Id)
                                    {
                                        inside = true;
                                    }
                                }

                                if (!inside)
                                {
                                    // Tính bình phương khoảng cách ngắn nhất từ điểm nhà đến các ô biên của vùng
                                    for (int k = 0; k < bxMin.Count; k++)
                                    {
                                        double dx = 0.0;
                                        if (dp.X < bxMin[k]) dx = bxMin[k] - dp.X;
                                        else if (dp.X > bxMax[k]) dx = dp.X - bxMax[k];

                                        double dy = 0.0;
                                        if (dp.Y < byMin[k]) dy = byMin[k] - dp.Y;
                                        else if (dp.Y > byMax[k]) dy = dp.Y - byMax[k];

                                        if (dx * dx + dy * dy <= radiusSq)
                                        {
                                            inside = true;
                                            break;
                                        }
                                    }
                                }

                                if (inside)
                                {
                                    houseCount++;
                                    popSum += dp.Pop;
                                    if (dp.IsFlooded) floodedCount++;
                                }
                            }
                        }

                        reg.HouseholdsServed = houseCount;
                        reg.PopulationServed = popSum;
                        reg.FloodedHouseholdsServed = floodedCount;
                    }
                }
            }
            finally
            {
                if (closeRoad) ReleaseWorkspaceOfFeatureClass(roadFc);
                if (closeDwelling) ReleaseWorkspaceOfFeatureClass(dwellingFc);
                if (closeFlood) ReleaseWorkspaceOfFeatureClass(floodFc);
            }

            warningMessage = warnings.Count > 0 ? string.Join(" ", warnings) : string.Empty;
        }

        private static string BuildFeatureClassCacheKey(IFeatureClass fc)
        {
            if (fc == null) return string.Empty;
            try
            {
                var ds = fc as IDataset;
                string wsPath = ds != null && ds.Workspace != null ? ds.Workspace.PathName : string.Empty;
                string name = ds != null ? ds.Name : string.Empty;
                int count = fc.FeatureCount(null);
                return wsPath + "|" + name + "|" + count.ToString(CultureInfo.InvariantCulture);
            }
            catch
            {
                return Guid.NewGuid().ToString("N");
            }
        }

        private static SpatialBucketGrid<FloodPolyCache> LoadFloodPolygonsIntoGrid(IFeatureClass floodFc, double bucketSize)
        {
            var grid = new SpatialBucketGrid<FloodPolyCache>(bucketSize);
            IFeatureCursor cursor = null;
            try
            {
                cursor = floodFc.Search(null, true);
                IFeature feat;
                while ((feat = cursor.NextFeature()) != null)
                {
                    IGeometry g = feat.Shape;
                    if (g == null || g.IsEmpty) continue;
                    IEnvelope env = g.Envelope;
                    if (env == null || env.IsEmpty) continue;

                    var cache = new FloodPolyCache
                    {
                        MinX = env.XMin,
                        MinY = env.YMin,
                        MaxX = env.XMax,
                        MaxY = env.YMax
                    };

                    var gc = g as IGeometryCollection;
                    if (gc != null)
                    {
                        for (int gi = 0; gi < gc.GeometryCount; gi++)
                        {
                            var pts = gc.get_Geometry(gi) as IPointCollection4;
                            if (pts == null || pts.PointCount < 3) continue;
                            int pc = pts.PointCount;
                            var wks = new WKSPoint[pc];
                            pts.QueryWKSPoints(0, pc, out wks[0]);
                            var rx = new double[pc];
                            var ry = new double[pc];
                            for (int pi = 0; pi < pc; pi++)
                            {
                                rx[pi] = wks[pi].X;
                                ry[pi] = wks[pi].Y;
                            }
                            cache.RingsX.Add(rx);
                            cache.RingsY.Add(ry);
                        }
                    }

                    if (cache.RingsX.Count > 0)
                    {
                        grid.AddEnvelope(cache.MinX, cache.MinY, cache.MaxX, cache.MaxY, cache);
                    }
                }
            }
            finally
            {
                ArcComHelper.ReleaseComObject(cursor);
            }
            return grid;
        }

        private static bool IsPointInFloodGrid(double x, double y, SpatialBucketGrid<FloodPolyCache> floodGrid)
        {
            if (floodGrid == null) return false;
            foreach (List<FloodPolyCache> bucket in floodGrid.QueryBuckets(x, y, x, y))
            {
                for (int i = 0; i < bucket.Count; i++)
                {
                    FloodPolyCache fp = bucket[i];
                    if (x < fp.MinX || x > fp.MaxX || y < fp.MinY || y > fp.MaxY) continue;
                    if (PointInPolygonEvenOdd(x, y, fp.RingsX, fp.RingsY)) return true;
                }
            }
            return false;
        }

        private static bool PointInPolygonEvenOdd(double x, double y, List<double[]> ringsX, List<double[]> ringsY)
        {
            bool inside = false;
            for (int r = 0; r < ringsX.Count; r++)
            {
                double[] xs = ringsX[r];
                double[] ys = ringsY[r];
                int n = xs.Length;
                for (int i = 0, j = n - 1; i < n; j = i++)
                {
                    double yi = ys[i], yj = ys[j];
                    if (((yi > y) != (yj > y)) &&
                        (x < (xs[j] - xs[i]) * (y - yi) / (yj - yi + 1e-18) + xs[i]))
                    {
                        inside = !inside;
                    }
                }
            }
            return inside;
        }

        private static SpatialBucketGrid<DwellingPoint> LoadDwellingsIntoGrid(
            IFeatureClass dwellingFc,
            SpatialBucketGrid<FloodPolyCache> floodGrid,
            double bucketSize)
        {
            var grid = new SpatialBucketGrid<DwellingPoint>(bucketSize);
            int popIdx = dwellingFc.FindField("DanSoUocTinh");
            string filter = BuildDwellingFilter(dwellingFc);
            var qf = new QueryFilterClass
            {
                WhereClause = filter,
                SubFields = popIdx >= 0 ? "Shape,DanSoUocTinh" : "Shape"
            };

            IFeatureCursor cursor = null;
            IEnvelope env = new EnvelopeClass();
            try
            {
                cursor = dwellingFc.Search(qf, true);
                IFeature feat;
                while ((feat = cursor.NextFeature()) != null)
                {
                    IGeometry g = feat.Shape;
                    if (g == null || g.IsEmpty) continue;
                    g.QueryEnvelope(env);
                    if (env.IsEmpty) continue;

                    double cx = (env.XMin + env.XMax) * 0.5;
                    double cy = (env.YMin + env.YMax) * 0.5;
                    double pop = 0.0;
                    if (popIdx >= 0)
                    {
                        object rawPop = feat.get_Value(popIdx);
                        if (rawPop != null && rawPop != DBNull.Value)
                        {
                            double p = rawPop is double d ? d : Convert.ToDouble(rawPop, CultureInfo.InvariantCulture);
                            if (ArcComHelper.IsFinite(p) && p > 0) pop = p;
                        }
                    }

                    grid.AddPoint(cx, cy, new DwellingPoint
                    {
                        X = cx,
                        Y = cy,
                        Pop = pop,
                        IsFlooded = IsPointInFloodGrid(cx, cy, floodGrid)
                    });
                }
            }
            finally
            {
                ArcComHelper.ReleaseComObject(env);
                ArcComHelper.ReleaseComObject(cursor);
            }
            return grid;
        }

        private static SpatialBucketGrid<RoadSegment> LoadRoadSegmentsIntoGrid(IFeatureClass roadFc, double bucketSize)
        {
            var grid = new SpatialBucketGrid<RoadSegment>(bucketSize);
            string filter = BuildRoadFilter(roadFc);
            var qf = new QueryFilterClass
            {
                WhereClause = filter,
                SubFields = "Shape"
            };

            IFeatureCursor cursor = null;
            try
            {
                cursor = roadFc.Search(qf, true);
                IFeature feat;
                while ((feat = cursor.NextFeature()) != null)
                {
                    IGeometry g = feat.Shape;
                    if (g == null || g.IsEmpty) continue;
                    var gc = g as IGeometryCollection;
                    if (gc == null) continue;

                    for (int gi = 0; gi < gc.GeometryCount; gi++)
                    {
                        var pts = gc.get_Geometry(gi) as IPointCollection4;
                        if (pts == null || pts.PointCount < 2) continue;
                        int pc = pts.PointCount;
                        var wks = new WKSPoint[pc];
                        pts.QueryWKSPoints(0, pc, out wks[0]);
                        double px = wks[0].X, py = wks[0].Y;
                        for (int pi = 1; pi < pc; pi++)
                        {
                            double cx = wks[pi].X, cy = wks[pi].Y;
                            var seg = new RoadSegment { X1 = px, Y1 = py, X2 = cx, Y2 = cy };
                            grid.AddEnvelope(
                                Math.Min(px, cx), Math.Min(py, cy),
                                Math.Max(px, cx), Math.Max(py, cy),
                                seg);
                            px = cx;
                            py = cy;
                        }
                    }
                }
            }
            finally
            {
                ArcComHelper.ReleaseComObject(cursor);
            }
            return grid;
        }

        private static double ComputeNearestRoadDistanceFast(
            SpatialBucketGrid<RoadSegment> roadGrid,
            double regMinX, double regMinY, double regMaxX, double regMaxY,
            List<double> bxMin, List<double> bxMax, List<double> byMin, List<double> byMax)
        {
            double[] searchRadii = { 250.0, 750.0, 2000.0, 5000.0, 15000.0, 50000.0 };
            foreach (double r in searchRadii)
            {
                double minDistSq = double.MaxValue;
                foreach (List<RoadSegment> bucket in roadGrid.QueryBuckets(regMinX - r, regMinY - r, regMaxX + r, regMaxY + r))
                {
                    for (int si = 0; si < bucket.Count; si++)
                    {
                        RoadSegment seg = bucket[si];
                        for (int k = 0; k < bxMin.Count; k++)
                        {
                            double cx = (bxMin[k] + bxMax[k]) * 0.5;
                            double cy = (byMin[k] + byMax[k]) * 0.5;
                            double dSq = PointToSegmentDistSq(cx, cy, seg.X1, seg.Y1, seg.X2, seg.Y2);
                            if (dSq < minDistSq) minDistSq = dSq;
                        }
                    }
                }

                if (minDistSq < double.MaxValue)
                {
                    double minDist = Math.Sqrt(minDistSq);
                    if (minDist <= r) return minDist;
                }
            }
            return 0.0;
        }

        internal static SpatialBucketGrid<DwellingPoint> GetOrLoadDwellingGrid(
            IMap map,
            string baseGdbPathFallback,
            Action<string> progressCallback,
            out string warningMessage)
        {
            warningMessage = string.Empty;
            IFeatureClass dwellingFc = OpenFeatureClassByName(map, "DanCu", baseGdbPathFallback, out bool closeDwelling);
            IFeatureClass floodFc = OpenFeatureClassByName(map, "VungNgapLichSu", baseGdbPathFallback, out bool closeFlood);
            try
            {
                SpatialBucketGrid<FloodPolyCache> floodGrid = null;
                string floodKey = BuildFeatureClassCacheKey(floodFc);
                if (floodFc != null)
                {
                    if (_cachedFloodGrid != null && string.Equals(_cachedFloodKey, floodKey, StringComparison.OrdinalIgnoreCase))
                    {
                        floodGrid = _cachedFloodGrid;
                    }
                    else
                    {
                        progressCallback?.Invoke("Đang nạp vùng ngập lịch sử...");
                        floodGrid = LoadFloodPolygonsIntoGrid(floodFc, 500.0);
                        _cachedFloodGrid = floodGrid;
                        _cachedFloodKey = floodKey;
                        _cachedDwellingGrid = null;
                        _cachedDwellingKey = null;
                    }
                }

                if (dwellingFc == null)
                {
                    warningMessage = "Không tìm thấy lớp DanCu; số hộ/dân phục vụ tạm ghi 0.";
                    return null;
                }

                string dwellingKey = BuildFeatureClassCacheKey(dwellingFc) + "|" + floodKey;
                if (_cachedDwellingGrid != null && string.Equals(_cachedDwellingKey, dwellingKey, StringComparison.OrdinalIgnoreCase))
                {
                    return _cachedDwellingGrid;
                }

                progressCallback?.Invoke("Đang nạp dữ liệu nhà ở (DanCu) — lần đầu có thể mất ~30 giây...");
                SpatialBucketGrid<DwellingPoint> dwellingGrid = LoadDwellingsIntoGrid(dwellingFc, floodGrid, 500.0);
                _cachedDwellingGrid = dwellingGrid;
                _cachedDwellingKey = dwellingKey;
                return dwellingGrid;
            }
            finally
            {
                if (closeDwelling) ReleaseWorkspaceOfFeatureClass(dwellingFc);
                if (closeFlood) ReleaseWorkspaceOfFeatureClass(floodFc);
            }
        }

        internal static double PointToSegmentDistSq(double px, double py, double x1, double y1, double x2, double y2)
        {
            double dx = x2 - x1;
            double dy = y2 - y1;
            double lenSq = dx * dx + dy * dy;
            if (lenSq <= 1e-12)
            {
                double ox = px - x1;
                double oy = py - y1;
                return ox * ox + oy * oy;
            }
            double t = ((px - x1) * dx + (py - y1) * dy) / lenSq;
            if (t < 0.0) t = 0.0;
            else if (t > 1.0) t = 1.0;
            double projX = x1 + t * dx;
            double projY = y1 + t * dy;
            double ex = px - projX;
            double ey = py - projY;
            return ex * ex + ey * ey;
        }

        private static string BuildRoadFilter(IFeatureClass roadFc)
        {
            if (roadFc == null) return string.Empty;
            bool hasTruc = roadFc.FindField("TrucChinh") >= 0;
            bool hasBiNgap = roadFc.FindField("BiNgap") >= 0;
            if (hasTruc && hasBiNgap) return "TrucChinh = 1 AND BiNgap = 0";
            if (hasTruc) return "TrucChinh = 1";
            return string.Empty;
        }

        private static string BuildDwellingFilter(IFeatureClass dwellingFc)
        {
            if (dwellingFc == null) return string.Empty;
            return dwellingFc.FindField("LaNhaO") >= 0 ? "LaNhaO = 1" : string.Empty;
        }

        private static bool SaveCandidatesToFileGdb(
            string outputGdbPath,
            string scenarioCode,
            List<CandidateOption> options,
            List<RegionAccumulator> regions,
            ISpatialReference spatialReference,
            out string featureClassPath,
            out string errorMessage)
        {
            featureClassPath = Path.Combine(outputGdbPath, CandidateFeatureClassName);
            errorMessage = null;

            IWorkspaceFactory wsf = null;
            IWorkspace ws = null;
            IFeatureClass fc = null;
            IFeatureCursor insertCursor = null;
            IFeatureBuffer buffer = null;
            try
            {
                wsf = new FileGDBWorkspaceFactoryClass();
                ws = wsf.OpenFromFile(outputGdbPath, 0);
                var fws = (IFeatureWorkspace)ws;
                var ws2 = ws as IWorkspace2;

                if (ws2 != null && ws2.get_NameExists(esriDatasetType.esriDTFeatureClass, CandidateFeatureClassName))
                {
                    fc = fws.OpenFeatureClass(CandidateFeatureClassName);
                }
                else
                {
                    fc = CreateCandidateFeatureClass(fws, spatialReference);
                }

                // Xóa riêng các phương án cũ của cùng MaKichBan (bảo toàn dữ liệu các kịch bản khác cho UC15)
                string safeKb = (scenarioCode ?? string.Empty).Replace("'", "''");
                var delFilter = new QueryFilterClass
                {
                    WhereClause = "MaKichBan = '" + safeKb + "'"
                };
                ((ITable)fc).DeleteSearchedRows(delFilter);

                int iCode = fc.FindField("MaPhuongAn");
                int iKb = fc.FindField("MaKichBan");
                int iArea = fc.FindField("DienTich_ha");
                int iScore = fc.FindField("DiemThichNghiTB");
                int iDist = fc.FindField("KcDuongGan_m");
                int iSlope = fc.FindField("DoDocTB");
                int iHouse = fc.FindField("SoNhaPV");
                int iPop = fc.FindField("DanSoPV");
                int iFloodHouse = fc.FindField("SoNhaNgapPV");
                int iRank = fc.FindField("XepHang");
                int iSel = fc.FindField("DuocChon");

                insertCursor = fc.Insert(true);
                buffer = fc.CreateFeatureBuffer();

                for (int i = 0; i < options.Count; i++)
                {
                    CandidateOption opt = options[i];
                    RegionAccumulator reg = regions[i];

                    buffer.Shape = reg.Geometry;
                    if (iCode >= 0) buffer.set_Value(iCode, opt.OptionCode);
                    if (iKb >= 0) buffer.set_Value(iKb, opt.ScenarioCode);
                    if (iArea >= 0) buffer.set_Value(iArea, Math.Round(opt.AreaHectares, 4));
                    if (iScore >= 0) buffer.set_Value(iScore, Math.Round(opt.MeanScore, 4));
                    if (iDist >= 0) buffer.set_Value(iDist, Math.Round(opt.DistanceToRoadMeters, 2));
                    if (iSlope >= 0) buffer.set_Value(iSlope, Math.Round(opt.MeanSlopeDegrees, 2));
                    if (iHouse >= 0) buffer.set_Value(iHouse, (int)Math.Min(int.MaxValue, opt.HouseholdsServed));
                    if (iPop >= 0) buffer.set_Value(iPop, Math.Round(opt.PopulationServed, 1));
                    if (iFloodHouse >= 0) buffer.set_Value(iFloodHouse, (int)Math.Min(int.MaxValue, opt.FloodedHouseholdsServed));
                    if (iRank >= 0) buffer.set_Value(iRank, (short)opt.Rank);
                    if (iSel >= 0) buffer.set_Value(iSel, (short)(opt.IsSelected ? 1 : 0));

                    insertCursor.InsertFeature(buffer);
                }

                insertCursor.Flush();
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = "Không thể ghi lớp VungUngVien: " + ex.Message;
                return false;
            }
            finally
            {
                ArcComHelper.ReleaseComObject(buffer);
                ArcComHelper.ReleaseComObject(insertCursor);
                ArcComHelper.ReleaseComObject(fc);
                ArcComHelper.ReleaseComObject(ws);
                ArcComHelper.ReleaseComObject(wsf);
            }
        }

        private static IFeatureClass CreateCandidateFeatureClass(IFeatureWorkspace fws, ISpatialReference sr)
        {
            IFields fields = new FieldsClass();
            var fieldsEdit = (IFieldsEdit)fields;

            var oidField = new FieldClass();
            var oidEdit = (IFieldEdit)oidField;
            oidEdit.Name_2 = "OBJECTID";
            oidEdit.Type_2 = esriFieldType.esriFieldTypeOID;
            fieldsEdit.AddField(oidField);

            var geomDef = new GeometryDefClass();
            var geomEdit = (IGeometryDefEdit)geomDef;
            geomEdit.GeometryType_2 = esriGeometryType.esriGeometryPolygon;
            geomEdit.SpatialReference_2 = sr ?? GeoprocessorHelper.CreateSpatialReferenceFromCode("EPSG:3405");

            var shapeField = new FieldClass();
            var shapeEdit = (IFieldEdit)shapeField;
            shapeEdit.Name_2 = "Shape";
            shapeEdit.Type_2 = esriFieldType.esriFieldTypeGeometry;
            shapeEdit.GeometryDef_2 = geomDef;
            fieldsEdit.AddField(shapeField);

            AddField(fieldsEdit, "MaPhuongAn", esriFieldType.esriFieldTypeString, 30, false);
            AddField(fieldsEdit, "MaKichBan", esriFieldType.esriFieldTypeString, 20, false);
            AddField(fieldsEdit, "DienTich_ha", esriFieldType.esriFieldTypeDouble, 0, true);
            AddField(fieldsEdit, "DiemThichNghiTB", esriFieldType.esriFieldTypeDouble, 0, true);
            AddField(fieldsEdit, "KcDuongGan_m", esriFieldType.esriFieldTypeDouble, 0, true);
            AddField(fieldsEdit, "DoDocTB", esriFieldType.esriFieldTypeDouble, 0, true);
            AddField(fieldsEdit, "SoNhaPV", esriFieldType.esriFieldTypeInteger, 0, true);
            AddField(fieldsEdit, "DanSoPV", esriFieldType.esriFieldTypeDouble, 0, true);
            AddField(fieldsEdit, "SoNhaNgapPV", esriFieldType.esriFieldTypeInteger, 0, true);
            AddField(fieldsEdit, "XepHang", esriFieldType.esriFieldTypeSmallInteger, 0, true);
            AddField(fieldsEdit, "DuocChon", esriFieldType.esriFieldTypeSmallInteger, 0, true);

            return fws.CreateFeatureClass(
                CandidateFeatureClassName,
                fields,
                null,
                null,
                esriFeatureType.esriFTSimple,
                "Shape",
                string.Empty);
        }

        internal static void AddField(IFieldsEdit fieldsEdit, string name, esriFieldType type, int length, bool nullable)
        {
            var field = new FieldClass();
            var edit = (IFieldEdit)field;
            edit.Name_2 = name;
            edit.Type_2 = type;
            edit.IsNullable_2 = nullable;
            if (length > 0) edit.Length_2 = length;
            fieldsEdit.AddField(field);
        }

        private static RasterGridData TryReadSlopeGrid(IMap map, Scenario scenario, string baseGdbPathFallback)
        {
            string slopePath = null;
            if (map != null)
            {
                ILayer layer = AnalysisEnvironmentService.FindLayerByName(map, "DoDoc_30m");
                slopePath = WorkspaceHelper.GetLayerDatasetPath(layer);
            }

            if (string.IsNullOrEmpty(slopePath) && !string.IsNullOrWhiteSpace(baseGdbPathFallback))
            {
                if (WorkspaceHelper.DatasetExistsInFileGdb(baseGdbPathFallback, "DoDoc_30m"))
                {
                    slopePath = Path.Combine(baseGdbPathFallback, "DoDoc_30m");
                }
            }

            if (string.IsNullOrEmpty(slopePath) && scenario != null)
            {
                Criterion slopeCrit = (scenario.Criteria ?? new List<Criterion>())
                    .FirstOrDefault(c => string.Equals(c.SourceLayer, "DoDoc_30m", StringComparison.OrdinalIgnoreCase));
                if (slopeCrit != null && RasterPathExists(slopeCrit.RasterLayerPath))
                {
                    slopePath = slopeCrit.RasterLayerPath;
                }
            }

            if (string.IsNullOrEmpty(slopePath)) return null;

            string err;
            return StandardizationService.ReadRaster(slopePath, out err);
        }

        internal static IFeatureClass OpenFeatureClassByName(
            IMap map,
            string layerName,
            string baseGdbPathFallback,
            out bool shouldReleaseWorkspace)
        {
            shouldReleaseWorkspace = false;

            if (map != null)
            {
                IFeatureLayer fl = FindFeatureLayerByName(map, layerName);
                if (fl != null && fl.FeatureClass != null)
                {
                    return fl.FeatureClass;
                }
            }

            if (!string.IsNullOrWhiteSpace(baseGdbPathFallback) && Directory.Exists(baseGdbPathFallback))
            {
                IWorkspaceFactory wsf = null;
                IWorkspace ws = null;
                try
                {
                    wsf = new FileGDBWorkspaceFactoryClass();
                    ws = wsf.OpenFromFile(baseGdbPathFallback, 0);
                    var fws = (IFeatureWorkspace)ws;
                    shouldReleaseWorkspace = true;
                    ArcComHelper.ReleaseComObject(wsf);
                    return fws.OpenFeatureClass(layerName);
                }
                catch
                {
                    ArcComHelper.ReleaseComObject(ws);
                    ArcComHelper.ReleaseComObject(wsf);
                }
            }

            return null;
        }

        internal static void ReleaseWorkspaceOfFeatureClass(IFeatureClass fc)
        {
            if (fc == null) return;
            try
            {
                var ds = fc as IDataset;
                IWorkspace ws = ds != null ? ds.Workspace : null;
                ArcComHelper.ReleaseComObject(fc);
                ArcComHelper.ReleaseComObject(ws);
            }
            catch
            {
                ArcComHelper.ReleaseComObject(fc);
            }
        }

        internal static IFeatureLayer FindFeatureLayerByName(IMap map, string name)
        {
            return AnalysisEnvironmentService.FindLayerByName(map, name) as IFeatureLayer;
        }

        private static bool RasterPathExists(string path)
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

        private static void ReleasePolygons(Dictionary<int, IPolygon> map)
        {
            if (map == null) return;
            foreach (var p in map.Values)
            {
                ArcComHelper.ReleaseComObject(p);
            }
            map.Clear();
        }

        private static string AppendWarning(string current, string extra)
        {
            if (string.IsNullOrWhiteSpace(extra)) return current ?? string.Empty;
            if (string.IsNullOrWhiteSpace(current)) return extra.Trim();
            return current.Trim() + " " + extra.Trim();
        }
    }
}
