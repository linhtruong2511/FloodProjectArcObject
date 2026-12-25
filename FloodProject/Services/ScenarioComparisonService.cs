using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using ESRI.ArcGIS.Carto;
using ESRI.ArcGIS.Geometry;
using ESRI.ArcGIS.Geoprocessor;
using FloodProject.Models;
using Path = System.IO.Path;

namespace FloodProject.Services
{
    /// <summary>Thông tin một kịch bản trong danh sách so sánh (UC15.1).</summary>
    public sealed class ScenarioComparisonItem
    {
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public bool IsCurrentSession { get; set; }
        public Scenario Scenario { get; set; }

        public bool HasValidWeights { get; set; }
        public string WeightError { get; set; } = string.Empty;
        public string LoadError { get; set; } = string.Empty;

        public bool HasSuitability { get; set; }
        public bool HasRanking { get; set; }

        public string DisplayName
        {
            get
            {
                string title = this.Scenario != null ? this.Scenario.DisplayTitle : (this.Code + " – " + this.Name).Trim(' ', '–');
                if (this.IsCurrentSession && string.IsNullOrEmpty(this.FilePath))
                {
                    return title + " (hiện hành, chưa lưu)";
                }
                return string.IsNullOrWhiteSpace(title)
                    ? (!string.IsNullOrWhiteSpace(this.FilePath) ? Path.GetFileNameWithoutExtension(this.FilePath) : "Kịch bản")
                    : title;
            }
        }

        public string ShortHeader
        {
            get
            {
                string code = !string.IsNullOrWhiteSpace(this.Code) ? this.Code.Trim() : "KB";
                string name = (this.Name ?? string.Empty).Trim();
                if (string.IsNullOrEmpty(name)) return code;
                if (name.Length > 18) name = name.Substring(0, 17).TrimEnd() + "…";
                return code + " " + name;
            }
        }

        public string SuitabilityStatusText
        {
            get
            {
                if (!string.IsNullOrEmpty(this.LoadError)) return "Lỗi đọc tệp";
                if (this.HasSuitability) return "Đã có";
                if (!this.HasValidWeights) return "Chưa có (thiếu trọng số)";
                return "Chưa có";
            }
        }

        public string RankingStatusText
        {
            get
            {
                if (!string.IsNullOrEmpty(this.LoadError)) return this.LoadError;
                if (this.HasRanking) return "Đã có";
                if (!this.HasValidWeights) return "Cần áp dụng trọng số (UC12)";
                if (!this.HasSuitability) return "Chưa có – sẽ chạy UC13 + UC14";
                return "Chưa có – sẽ chạy UC14";
            }
        }
    }

    /// <summary>Một dòng trong bảng so sánh diện tích từng mức thích nghi giữa các kịch bản (UC15.1).</summary>
    public sealed class AreaComparisonRow
    {
        public int LevelCode { get; set; }
        public string LevelName { get; set; } = string.Empty;
        public string ColorHex { get; set; } = string.Empty;
        public double[] AreaHectares { get; set; } = new double[0];
    }

    /// <summary>Một dòng trong bảng so sánh thứ hạng phương án giữa các kịch bản (UC15.1).</summary>
    public sealed class RankComparisonRow
    {
        public string OptionLabel { get; set; } = string.Empty;
        public int?[] Ranks { get; set; } = new int?[0];
        public string[] OptionCodes { get; set; } = new string[0];
        public double[] MeanScores { get; set; } = new double[0];
        public double[] AreaHectares { get; set; } = new double[0];
        public string ChangeSummary { get; set; } = string.Empty;
        public bool HasRankChange { get; set; }
        public double AnchorX { get; set; }
        public double AnchorY { get; set; }
        public bool HasAnchor { get; set; }
    }

    /// <summary>Kết quả so sánh nhiều kịch bản (UC15.1).</summary>
    public sealed class ScenarioComparisonResult
    {
        public bool Success { get; set; }
        public string ErrorMessage { get; set; } = string.Empty;
        public List<ScenarioComparisonItem> Scenarios { get; set; } = new List<ScenarioComparisonItem>();
        public List<AreaComparisonRow> AreaRows { get; set; } = new List<AreaComparisonRow>();
        public List<RankComparisonRow> RankRows { get; set; } = new List<RankComparisonRow>();
        public List<string> Warnings { get; set; } = new List<string>();
        public DateTime ComputedAt { get; set; } = DateTime.Now;
    }

    /// <summary>
    /// Dịch vụ so sánh kịch bản (UC15.1 / RQ-11).
    /// Tự động chạy UC13 và UC14 (include) cho kịch bản chưa có kết quả.
    /// </summary>
    public static class ScenarioComparisonService
    {
        private static readonly CultureInfo ViCulture = CultureInfo.GetCultureInfo("vi-VN");

        /// <summary>
        /// Thu thập danh sách kịch bản đã lưu (*.json, *.xml) từ thư mục KichBan,
        /// thư mục kịch bản hiện hành, các đường dẫn người dùng thêm và phiên hiện hành.
        /// </summary>
        public static List<ScenarioComparisonItem> DiscoverScenarios(
            AnalysisSession session,
            IMap map,
            IEnumerable<string> extraPaths = null)
        {
            var items = new List<ScenarioComparisonItem>();
            var seenPaths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            Scenario activeScenario = session != null ? session.CurrentScenario : null;
            string activePath = NormalizeFullPath(session != null ? session.CurrentScenarioPath : null);
            bool activeMatchedOnDisk = false;

            // 1. Tập hợp các thư mục tìm kiếm kịch bản
            var folders = new List<string>();
            if (!string.IsNullOrEmpty(activePath))
            {
                AddUniqueFolder(folders, Path.GetDirectoryName(activePath));
            }

            if (activeScenario != null)
            {
                string gdbPath = WorkspaceHelper.ResolveOutputGdbPath(activeScenario.Environment);
                FindSiblingFolderUpwards(gdbPath, "KichBan", folders);
                if (activeScenario.Environment != null && !string.IsNullOrWhiteSpace(activeScenario.Environment.OutputFolder))
                {
                    AddUniqueFolder(folders, activeScenario.Environment.OutputFolder);
                    FindSiblingFolderUpwards(activeScenario.Environment.OutputFolder, "KichBan", folders);
                }
            }

            FindSiblingFolderUpwards(AppDomain.CurrentDomain.BaseDirectory, "KichBan", folders);

            // 2. Gom tệp kịch bản
            var candidateFiles = new List<string>();
            foreach (string folder in folders)
            {
                if (!Directory.Exists(folder)) continue;
                try
                {
                    foreach (string file in Directory.GetFiles(folder, "*.*", SearchOption.TopDirectoryOnly))
                    {
                        string ext = Path.GetExtension(file).ToLowerInvariant();
                        if (ext == ".json" || ext == ".xml")
                        {
                            candidateFiles.Add(file);
                        }
                    }
                }
                catch
                {
                    // bỏ qua thư mục không truy cập được
                }
            }

            if (extraPaths != null)
            {
                foreach (string extra in extraPaths)
                {
                    if (!string.IsNullOrWhiteSpace(extra))
                    {
                        candidateFiles.Add(extra);
                    }
                }
            }

            // 3. Nạp từng tệp kịch bản
            foreach (string rawPath in candidateFiles)
            {
                string fullPath = NormalizeFullPath(rawPath);
                if (string.IsNullOrEmpty(fullPath) || !seenPaths.Add(fullPath)) continue;
                if (!File.Exists(fullPath)) continue;

                // Nếu trùng đường dẫn với kịch bản hiện hành, ưu tiên bản trong bộ nhớ (đã có kết quả mới nhất)
                if (!string.IsNullOrEmpty(activePath) &&
                    string.Equals(fullPath, activePath, StringComparison.OrdinalIgnoreCase) &&
                    activeScenario != null)
                {
                    var activeItem = CreateItemFromScenario(activeScenario, fullPath, true, map);
                    items.Add(activeItem);
                    activeMatchedOnDisk = true;
                    continue;
                }

                ScenarioComparisonItem item = LoadItemFromFile(fullPath, map);
                if (item != null)
                {
                    items.Add(item);
                }
            }

            // 4. Nếu kịch bản hiện hành chưa được lưu hoặc nằm ngoài danh sách quét -> thêm vào đầu danh sách
            if (activeScenario != null && !activeMatchedOnDisk)
            {
                bool hasContent = !string.IsNullOrWhiteSpace(activeScenario.Code) &&
                                  ((activeScenario.Criteria != null && activeScenario.Criteria.Count > 0) ||
                                   activeScenario.Suitability != null ||
                                   activeScenario.OptionSelection != null);
                if (hasContent)
                {
                    var liveItem = CreateItemFromScenario(activeScenario, activePath, true, map);
                    if (string.IsNullOrEmpty(activePath) || !seenPaths.Contains(activePath))
                    {
                        items.Insert(0, liveItem);
                    }
                }
            }

            return items
                .OrderBy(x => x.Code, StringComparer.OrdinalIgnoreCase)
                .ThenBy(x => x.Name, StringComparer.OrdinalIgnoreCase)
                .ToList();
        }

        public static ScenarioComparisonItem LoadItemFromFile(string filePath, IMap map)
        {
            string fullPath = NormalizeFullPath(filePath);
            if (string.IsNullOrEmpty(fullPath) || !File.Exists(fullPath)) return null;

            ScenarioLoadResult load = ScenarioService.Load(fullPath, map);
            if (!load.ParsedSuccessfully || load.Scenario == null)
            {
                return new ScenarioComparisonItem
                {
                    Code = Path.GetFileNameWithoutExtension(fullPath),
                    Name = Path.GetFileName(fullPath),
                    FilePath = fullPath,
                    LoadError = string.IsNullOrWhiteSpace(load.ErrorMessage) ? "Không đọc được tệp kịch bản." : load.ErrorMessage
                };
            }

            return CreateItemFromScenario(load.Scenario, fullPath, false, map);
        }

        public static ScenarioComparisonItem CreateItemFromScenario(
            Scenario scenario,
            string filePath,
            bool isCurrentSession,
            IMap map)
        {
            var item = new ScenarioComparisonItem
            {
                Code = scenario != null ? (scenario.Code ?? string.Empty).Trim() : string.Empty,
                Name = scenario != null ? (scenario.Name ?? string.Empty).Trim() : string.Empty,
                FilePath = filePath ?? string.Empty,
                IsCurrentSession = isCurrentSession,
                Scenario = scenario
            };
            RefreshItemStatus(item, map);
            return item;
        }

        /// <summary>Kiểm tra lại trạng thái trọng số, bản đồ thích nghi và bảng xếp hạng của một kịch bản.</summary>
        public static void RefreshItemStatus(ScenarioComparisonItem item, IMap map)
        {
            if (item == null || item.Scenario == null) return;

            Scenario s = item.Scenario;
            item.Code = (s.Code ?? string.Empty).Trim();
            item.Name = (s.Name ?? string.Empty).Trim();

            string weightErr;
            item.HasValidWeights = SuitabilityMapService.AreWeightsReady(s, out weightErr);
            item.WeightError = weightErr ?? string.Empty;

            string gdbPath = WorkspaceHelper.ResolveOutputGdbPath(s.Environment);
            item.HasSuitability = HasSuitabilityStatsOrRaster(s, gdbPath);
            item.HasRanking = s.OptionSelection != null &&
                              s.OptionSelection.Options != null &&
                              s.OptionSelection.Options.Count > 0;
        }

        /// <summary>
        /// Thực hiện so sánh tối thiểu 2 kịch bản (UC15.1).
        /// Nếu kịch bản nào chưa có bản đồ thích nghi hoặc bảng xếp hạng thì tự chạy UC13 và UC14 (luồng 1a).
        /// </summary>
        public static ScenarioComparisonResult CompareScenarios(
            IList<ScenarioComparisonItem> selectedItems,
            IMap map,
            string baseGdbFallback,
            Action<string> progressCallback = null)
        {
            var result = new ScenarioComparisonResult();

            if (selectedItems == null || selectedItems.Count < 2)
            {
                result.ErrorMessage = "Vui lòng chọn ít nhất 2 kịch bản để so sánh.";
                return result;
            }

            // Kiểm tra lỗi đọc tệp
            foreach (ScenarioComparisonItem item in selectedItems)
            {
                if (!string.IsNullOrEmpty(item.LoadError) || item.Scenario == null)
                {
                    result.ErrorMessage = string.Format(
                        "Kịch bản '{0}' không hợp lệ: {1}",
                        item.DisplayName,
                        string.IsNullOrEmpty(item.LoadError) ? "Thiếu dữ liệu." : item.LoadError);
                    return result;
                }
            }

            // Cảnh báo nếu có hai kịch bản trùng mã (sẽ ghi đè lớp kết quả cùng tên trong GDB)
            var dupCodes = selectedItems
                .GroupBy(i => (i.Code ?? string.Empty).Trim(), StringComparer.OrdinalIgnoreCase)
                .Where(g => g.Count() > 1)
                .Select(g => g.Key)
                .ToList();
            if (dupCodes.Count > 0)
            {
                result.ErrorMessage = string.Format(
                    "Các kịch bản được chọn có mã trùng nhau ({0}). Vui lòng đặt mã riêng cho từng kịch bản (ví dụ KB01, KB02) để tránh ghi đè dữ liệu kết quả trong geodatabase.",
                    string.Join(", ", dupCodes));
                return result;
            }

            // Đảm bảo từng kịch bản có đầy đủ kết quả UC13 + UC14 (include)
            foreach (ScenarioComparisonItem item in selectedItems)
            {
                RefreshItemStatus(item, map);
                if (!item.HasSuitability || !item.HasRanking)
                {
                    string ensureErr;
                    var warnings = new List<string>();
                    bool ok = EnsureScenarioResults(item, map, baseGdbFallback, progressCallback, warnings, out ensureErr);
                    if (!ok)
                    {
                        result.ErrorMessage = ensureErr;
                        return result;
                    }
                    result.Warnings.AddRange(warnings);
                }
                else
                {
                    // Đảm bảo có đủ 4 dòng LevelStats (nếu raster đã có sẵn nhưng thiếu stats trong JSON)
                    string gdbPath = WorkspaceHelper.ResolveOutputGdbPath(item.Scenario.Environment);
                    if (item.Scenario.Suitability == null ||
                        item.Scenario.Suitability.LevelStats == null ||
                        item.Scenario.Suitability.LevelStats.Count < 4)
                    {
                        TryPopulateStatsFromExistingLevelRaster(item.Scenario, gdbPath);
                    }
                }
            }

            result.Scenarios = new List<ScenarioComparisonItem>(selectedItems);
            result.AreaRows = BuildAreaRows(selectedItems);
            result.RankRows = BuildRankRows(selectedItems);
            result.Success = true;
            result.ComputedAt = DateTime.Now;
            return result;
        }

        /// <summary>
        /// Chạy tự động UC13 (13.1 → 13.2 → 13.3 → 13.4) và/hoặc UC14 cho một kịch bản còn thiếu kết quả.
        /// </summary>
        public static bool EnsureScenarioResults(
            ScenarioComparisonItem item,
            IMap map,
            string baseGdbFallback,
            Action<string> progressCallback,
            List<string> warnings,
            out string errorMessage)
        {
            errorMessage = null;
            Scenario scenario = item.Scenario;
            string label = item.DisplayName;
            string outputGdbPath = WorkspaceHelper.ResolveOutputGdbPath(scenario.Environment);

            string weightReason;
            if (!SuitabilityMapService.AreWeightsReady(scenario, out weightReason))
            {
                errorMessage = string.Format(
                    "Kịch bản '{0}' chưa đủ điều kiện chạy tự động UC13 + UC14:\n{1}",
                    label,
                    weightReason);
                return false;
            }

            if (map == null)
            {
                errorMessage = string.Format(
                    "Không thể chạy tự động UC13 cho kịch bản '{0}' vì chưa có bản đồ đang mở.",
                    label);
                return false;
            }

            string gdbErr;
            if (!GeoprocessorHelper.EnsureFileGdbExists(outputGdbPath, out gdbErr))
            {
                errorMessage = gdbErr;
                return false;
            }

            // Nếu đã có raster thích nghi trong GDB nhưng chưa có LevelStats trong đối tượng Scenario thì đọc nhanh
            bool needSuitabilityRun = !HasSuitabilityStatsOrRaster(scenario, outputGdbPath);
            if (!needSuitabilityRun &&
                (scenario.Suitability == null || scenario.Suitability.LevelStats == null || scenario.Suitability.LevelStats.Count < 4))
            {
                if (!TryPopulateStatsFromExistingLevelRaster(scenario, outputGdbPath))
                {
                    needSuitabilityRun = true;
                }
            }

            if (needSuitabilityRun)
            {
                // UC13.1: Tạo các lớp raster tiêu chí còn thiếu
                progressCallback?.Invoke(string.Format("[{0}] UC13.1: Đang chuẩn bị lớp tiêu chí…", item.Code));
                List<CriterionLayerPlanItem> plans = SuitabilityMapService.PlanCriterionLayers(scenario, map, outputGdbPath);
                Geoprocessor gp = GeoprocessorHelper.CreateGeoprocessor(outputGdbPath);
                ISpatialReference targetSr;
                string envErr;
                GeoprocessorHelper.ApplyEnvironment(gp, scenario.Environment, map, outputGdbPath, out targetSr, out envErr);

                foreach (CriterionLayerPlanItem plan in plans)
                {
                    if (plan.HasSourceError)
                    {
                        errorMessage = string.Format(
                            "[{0}] Lỗi lớp nguồn ở tiêu chí {1}: {2}",
                            item.Code,
                            plan.Criterion != null ? plan.Criterion.Code : "?",
                            plan.ErrorMessage);
                        return false;
                    }

                    // Tái sử dụng raster nếu đã tồn tại và không cần chiếu lại CRS
                    if (plan.Action == CriterionLayerAction.UseDirectRaster && !plan.NeedsReprojection)
                    {
                        ILayer srcLayer = AnalysisEnvironmentService.FindLayerByName(map, plan.Criterion.SourceLayer);
                        plan.Criterion.RasterLayerName = plan.OutputRasterName;
                        plan.Criterion.RasterLayerPath = WorkspaceHelper.GetLayerDatasetPath(srcLayer);
                        continue;
                    }

                    if (!plan.NeedsReprojection &&
                        WorkspaceHelper.DatasetExistsInFileGdb(outputGdbPath, plan.OutputRasterName))
                    {
                        plan.Criterion.RasterLayerName = plan.OutputRasterName;
                        plan.Criterion.RasterLayerPath = Path.Combine(outputGdbPath, plan.OutputRasterName);
                        continue;
                    }

                    progressCallback?.Invoke(string.Format("[{0}] UC13.1: Đang tạo lớp {1}…", item.Code, plan.Criterion.Code));
                    CriterionLayerRunResult r1 = SuitabilityMapService.ExecuteCriterionLayer(
                        plan, scenario, map, outputGdbPath, gp, targetSr);
                    if (!r1.Success)
                    {
                        errorMessage = string.Format("[{0}] Lỗi UC13.1 ({1}): {2}", item.Code, plan.Criterion.Code, r1.Message);
                        return false;
                    }
                    if (!string.IsNullOrWhiteSpace(r1.WarningMessage))
                    {
                        warnings?.Add(string.Format("[{0}] {1}", item.Code, r1.WarningMessage));
                    }
                }

                // UC13.2: Chuẩn hóa các tiêu chí nhân tố cùng thang điểm
                StandardizationScale scale = DetectScenarioScale(scenario);
                List<Criterion> factors = scenario.Criteria.Where(c => c.Type == CriterionType.NhanTo).ToList();
                foreach (Criterion factor in factors)
                {
                    string expectedName = StandardizationService.GetOutputRasterName(factor, scenario);
                    string expectedPath = Path.Combine(outputGdbPath, expectedName);
                    bool existsStd = !string.IsNullOrEmpty(factor.StandardizedRasterPath) &&
                                     WorkspaceHelper.DatasetExistsInFileGdb(outputGdbPath, expectedName);
                    bool sameScale = string.Equals(
                        string.IsNullOrWhiteSpace(factor.StandardizedScale) ? StandardizationService.GetScaleCode(scale) : factor.StandardizedScale,
                        StandardizationService.GetScaleCode(scale),
                        StringComparison.OrdinalIgnoreCase);
                    if (existsStd && sameScale)
                    {
                        factor.StandardizedRasterName = expectedName;
                        factor.StandardizedRasterPath = expectedPath;
                        continue;
                    }

                    progressCallback?.Invoke(string.Format("[{0}] UC13.2: Đang chuẩn hóa {1}…", item.Code, factor.Code));
                    StandardizationResult r2 = StandardizationService.ApplyAndSave(
                        factor, scenario, map, outputGdbPath, scale, generatePreview: false);
                    if (!r2.Success)
                    {
                        errorMessage = string.Format("[{0}] Lỗi UC13.2 ({1}): {2}", item.Code, factor.Code, r2.Message);
                        return false;
                    }
                }

                // UC13.3: Tạo lớp ràng buộc tổng hợp nếu chưa có
                string compositeName = ConstraintService.GetCompositeRasterName(scenario);
                if (!WorkspaceHelper.DatasetExistsInFileGdb(outputGdbPath, compositeName))
                {
                    progressCallback?.Invoke(string.Format("[{0}] UC13.3: Đang tạo lớp ràng buộc tổng hợp…", item.Code));
                    double corridor = ConstraintService.ReadDefaultCorridorMeters(scenario);
                    double maxSlope = ConstraintService.ReadDefaultMaxSlopeDegrees(scenario);
                    List<ConstraintPlanItem> cPlans = ConstraintService.PlanConstraints(scenario, map, outputGdbPath, corridor, maxSlope);
                    List<ConstraintPlanItem> validConstraints = cPlans.Where(p => !p.HasInputError).ToList();
                    if (validConstraints.Count == 0)
                    {
                        errorMessage = string.Format("[{0}] Không tìm thấy tiêu chí ràng buộc hợp lệ để tạo lớp {1}.", item.Code, compositeName);
                        return false;
                    }

                    CompositeConstraintResult r3 = ConstraintService.CreateCompositeConstraints(
                        scenario, validConstraints, map, outputGdbPath, corridor, maxSlope);
                    if (!r3.Success)
                    {
                        errorMessage = string.Format("[{0}] Lỗi UC13.3: {1}", item.Code, r3.Message);
                        return false;
                    }
                }

                // UC13.4: Chồng xếp có trọng số và phân 4 mức
                progressCallback?.Invoke(string.Format("[{0}] UC13.4: Đang chồng xếp bản đồ thích nghi…", item.Code));
                OverlayInputCheckResult check = OverlayService.ValidateInputs(scenario, map, outputGdbPath);
                if (!check.IsReadyToRun)
                {
                    errorMessage = string.Format(
                        "[{0}] Chưa đủ điều kiện chồng xếp (UC13.4):\n- {1}\n- {2}\n- {3}",
                        item.Code,
                        check.StandardizedMessage,
                        check.ConstraintMessage,
                        check.WeightsMessage);
                    return false;
                }

                double[] thresholds = (scenario.Suitability != null &&
                                       scenario.Suitability.LevelThresholds != null &&
                                       scenario.Suitability.LevelThresholds.Count == 3)
                    ? scenario.Suitability.LevelThresholds.ToArray()
                    : OverlayService.GetDefaultThresholds(check.CommonScaleCode);

                OverlayRunResult r4 = OverlayService.RunOverlay(scenario, check, thresholds, map, outputGdbPath);
                if (!r4.Success)
                {
                    errorMessage = string.Format("[{0}] Lỗi UC13.4: {1}", item.Code, r4.Message);
                    return false;
                }
                if (!string.IsNullOrWhiteSpace(r4.WarningMessage))
                {
                    warnings?.Add(string.Format("[{0}] {1}", item.Code, r4.WarningMessage));
                }

                item.HasSuitability = true;
            }

            // UC14: Trích xuất và xếp hạng phương án nếu chưa có
            bool needRankingRun = scenario.OptionSelection == null ||
                                  scenario.OptionSelection.Options == null ||
                                  scenario.OptionSelection.Options.Count == 0;
            if (needRankingRun)
            {
                progressCallback?.Invoke(string.Format("[{0}] UC14: Đang trích xuất và xếp hạng phương án…", item.Code));
                string scaleCode = scenario.Suitability != null ? scenario.Suitability.ScaleCode : "1-5";
                double defaultThreshold = string.Equals(scaleCode, "0-1", StringComparison.OrdinalIgnoreCase) ? 0.8 : 4.0;
                var selParams = new OptionSelectionParams
                {
                    UseVerySuitableLevel = scenario.OptionSelection != null ? scenario.OptionSelection.UseVerySuitableLevel : true,
                    ScoreThreshold = scenario.OptionSelection != null ? scenario.OptionSelection.ScoreThreshold : defaultThreshold,
                    MinAreaSquareMeters = scenario.OptionSelection != null
                        ? scenario.OptionSelection.MinAreaSquareMeters
                        : (scenario.Parameters != null && scenario.Parameters.MinAreaSquareMeters > 0 ? scenario.Parameters.MinAreaSquareMeters : 5000.0),
                    RequestedCount = scenario.OptionSelection != null && scenario.OptionSelection.RequestedCount > 0
                        ? scenario.OptionSelection.RequestedCount
                        : 5,
                    ServiceRadiusMeters = scenario.OptionSelection != null
                        ? scenario.OptionSelection.ServiceRadiusMeters
                        : (scenario.Parameters != null && scenario.Parameters.ServiceRadiusMeters > 0 ? scenario.Parameters.ServiceRadiusMeters : 2000.0)
                };

                OptionSelectionRunResult rSel = OptionSelectionService.RunSelection(
                    scenario, selParams, map, outputGdbPath, baseGdbFallback,
                    msg => progressCallback?.Invoke(string.Format("[{0}] UC14: {1}", item.Code, msg)));
                if (!rSel.Success)
                {
                    errorMessage = string.Format("[{0}] Lỗi UC14: {1}", item.Code, rSel.Message);
                    return false;
                }
                if (!string.IsNullOrWhiteSpace(rSel.WarningMessage))
                {
                    warnings?.Add(string.Format("[{0}] {1}", item.Code, rSel.WarningMessage));
                }

                item.HasRanking = true;
            }

            // Lưu lại kịch bản đã có kết quả nếu kịch bản có tệp trên đĩa
            if (!string.IsNullOrWhiteSpace(item.FilePath))
            {
                try
                {
                    ScenarioService.Save(scenario, item.FilePath);
                }
                catch (Exception ex)
                {
                    warnings?.Add(string.Format("[{0}] Không lưu được kết quả vào tệp kịch bản: {1}", item.Code, ex.Message));
                }
            }

            if (item.IsCurrentSession)
            {
                AnalysisSession.Instance.NotifyScenarioModified();
            }

            RefreshItemStatus(item, map);
            return true;
        }

        private static List<AreaComparisonRow> BuildAreaRows(IList<ScenarioComparisonItem> scenarios)
        {
            var rows = new List<AreaComparisonRow>(4);
            int[] levels = { 4, 3, 2, 1 };

            foreach (int lvl in levels)
            {
                var row = new AreaComparisonRow
                {
                    LevelCode = lvl,
                    LevelName = OverlayService.GetLevelName(lvl),
                    ColorHex = OverlayService.GetLevelColorHex(lvl),
                    AreaHectares = new double[scenarios.Count]
                };

                for (int i = 0; i < scenarios.Count; i++)
                {
                    SuitabilityResult sr = scenarios[i].Scenario != null ? scenarios[i].Scenario.Suitability : null;
                    if (sr != null && sr.LevelStats != null)
                    {
                        LevelStatistic stat = sr.LevelStats.FirstOrDefault(s => s.LevelCode == lvl);
                        if (stat != null)
                        {
                            row.AreaHectares[i] = stat.AreaHectares;
                        }
                    }
                }

                rows.Add(row);
            }

            return rows;
        }

        /// <summary>
        /// Ghép nối phương án giữa các kịch bản theo khoảng cách tâm vùng (vì mỗi kịch bản đánh số PA01..PAn theo thứ hạng riêng)
        /// và tính chuỗi tóm tắt biến động thứ hạng so với kịch bản đầu tiên.
        /// </summary>
        public static List<RankComparisonRow> BuildRankRows(IList<ScenarioComparisonItem> scenarios)
        {
            int scCount = scenarios.Count;
            var rows = new List<RankComparisonRow>();

            for (int si = 0; si < scCount; si++)
            {
                Scenario sc = scenarios[si].Scenario;
                List<CandidateOption> opts = (sc != null && sc.OptionSelection != null && sc.OptionSelection.Options != null)
                    ? sc.OptionSelection.Options.OrderBy(o => o.Rank).ToList()
                    : new List<CandidateOption>();

                var usedRows = new HashSet<int>();

                foreach (CandidateOption opt in opts)
                {
                    int matchedRowIdx = FindBestMatchingRow(rows, usedRows, opt, si);
                    if (matchedRowIdx >= 0)
                    {
                        usedRows.Add(matchedRowIdx);
                        RankComparisonRow r = rows[matchedRowIdx];
                        r.Ranks[si] = opt.Rank;
                        r.OptionCodes[si] = opt.OptionCode;
                        r.MeanScores[si] = opt.MeanScore;
                        r.AreaHectares[si] = opt.AreaHectares;
                    }
                    else
                    {
                        string label = si == 0
                            ? (!string.IsNullOrWhiteSpace(opt.ShortCode) ? opt.ShortCode : opt.OptionCode)
                            : (!string.IsNullOrWhiteSpace(opt.OptionCode) ? opt.OptionCode : (scenarios[si].Code + "_" + opt.ShortCode));

                        bool hasCoords = Math.Abs(opt.CentroidX) > 1e-6 || Math.Abs(opt.CentroidY) > 1e-6;
                        var newRow = new RankComparisonRow
                        {
                            OptionLabel = label,
                            Ranks = new int?[scCount],
                            OptionCodes = new string[scCount],
                            MeanScores = new double[scCount],
                            AreaHectares = new double[scCount],
                            AnchorX = opt.CentroidX,
                            AnchorY = opt.CentroidY,
                            HasAnchor = hasCoords
                        };
                        newRow.Ranks[si] = opt.Rank;
                        newRow.OptionCodes[si] = opt.OptionCode;
                        newRow.MeanScores[si] = opt.MeanScore;
                        newRow.AreaHectares[si] = opt.AreaHectares;
                        usedRows.Add(rows.Count);
                        rows.Add(newRow);
                    }
                }
            }

            // Tính tóm tắt biến động so với kịch bản đầu tiên (mốc)
            foreach (RankComparisonRow row in rows)
            {
                int? baseRank = row.Ranks[0];
                var parts = new List<string>();
                bool changed = false;

                for (int si = 1; si < scCount; si++)
                {
                    int? curRank = row.Ranks[si];
                    string code = !string.IsNullOrWhiteSpace(scenarios[si].Code) ? scenarios[si].Code : ("KB" + (si + 1));

                    if (baseRank.HasValue && curRank.HasValue)
                    {
                        int delta = baseRank.Value - curRank.Value; // > 0 là tăng hạng (ví dụ 2 -> 1 => ↑1)
                        if (delta > 0)
                        {
                            parts.Add(string.Format("↑{0} ở {1}", delta, code));
                            changed = true;
                        }
                        else if (delta < 0)
                        {
                            parts.Add(string.Format("↓{0} ở {1}", -delta, code));
                            changed = true;
                        }
                    }
                    else if (baseRank.HasValue && !curRank.HasValue)
                    {
                        parts.Add(string.Format("Ngoài top ở {0}", code));
                        changed = true;
                    }
                    else if (!baseRank.HasValue && curRank.HasValue)
                    {
                        parts.Add(string.Format("Hạng {0} ở {1}", curRank.Value, code));
                        changed = true;
                    }
                }

                row.HasRankChange = changed;
                row.ChangeSummary = parts.Count > 0 ? string.Join(", ", parts) : "Không đổi";
            }

            return rows
                .OrderBy(r => r.Ranks[0].HasValue ? 0 : 1)
                .ThenBy(r => r.Ranks[0] ?? int.MaxValue)
                .ThenBy(r => r.Ranks.FirstOrDefault(x => x.HasValue) ?? int.MaxValue)
                .ToList();
        }

        private static int FindBestMatchingRow(
            List<RankComparisonRow> rows,
            HashSet<int> usedRows,
            CandidateOption opt,
            int scenarioIndex)
        {
            if (rows.Count == 0 || scenarioIndex == 0) return -1;

            bool optHasCoords = Math.Abs(opt.CentroidX) > 1e-6 || Math.Abs(opt.CentroidY) > 1e-6;
            if (!optHasCoords)
            {
                for (int i = 0; i < rows.Count; i++)
                {
                    if (usedRows.Contains(i)) continue;
                    if (!string.IsNullOrWhiteSpace(opt.ShortCode) &&
                        string.Equals(rows[i].OptionLabel, opt.ShortCode, StringComparison.OrdinalIgnoreCase))
                    {
                        return i;
                    }
                }
                return -1;
            }

            // Ngưỡng ghép nối thích ứng theo kích thước vùng (250m .. 1000m)
            double areaM2 = opt.AreaSquareMeters > 0 ? opt.AreaSquareMeters : (opt.AreaHectares * 10000.0);
            double tolerance = Math.Max(250.0, Math.Min(1000.0, Math.Sqrt(Math.Max(0.0, areaM2)) * 0.75));
            double bestDist = tolerance;
            int bestIdx = -1;

            for (int i = 0; i < rows.Count; i++)
            {
                if (usedRows.Contains(i) || !rows[i].HasAnchor) continue;
                double dx = rows[i].AnchorX - opt.CentroidX;
                double dy = rows[i].AnchorY - opt.CentroidY;
                double dist = Math.Sqrt(dx * dx + dy * dy);
                if (dist <= bestDist)
                {
                    bestDist = dist;
                    bestIdx = i;
                }
            }

            return bestIdx;
        }

        /// <summary>Tạo DataTable xuất bảng diện tích từng mức thích nghi (UC15.1 → UC07).</summary>
        public static DataTable BuildAreaExportTable(ScenarioComparisonResult result)
        {
            var dt = new DataTable("SoSanhDienTich");
            dt.Columns.Add("MucThichNghi", typeof(string));
            if (result == null) return dt;

            for (int i = 0; i < result.Scenarios.Count; i++)
            {
                dt.Columns.Add(result.Scenarios[i].ShortHeader + " (ha)", typeof(double));
            }

            foreach (AreaComparisonRow row in result.AreaRows)
            {
                DataRow dr = dt.NewRow();
                dr[0] = row.LevelName;
                for (int i = 0; i < row.AreaHectares.Length; i++)
                {
                    dr[i + 1] = Math.Round(row.AreaHectares[i], 2);
                }
                dt.Rows.Add(dr);
            }

            return dt;
        }

        /// <summary>Tạo DataTable xuất bảng so sánh thứ hạng phương án (UC15.1 → UC07).</summary>
        public static DataTable BuildRankExportTable(ScenarioComparisonResult result)
        {
            var dt = new DataTable("SoSanhThuHang");
            dt.Columns.Add("PhuongAn", typeof(string));
            if (result == null) return dt;

            for (int i = 0; i < result.Scenarios.Count; i++)
            {
                string code = !string.IsNullOrWhiteSpace(result.Scenarios[i].Code) ? result.Scenarios[i].Code : ("KB" + (i + 1));
                dt.Columns.Add(code, typeof(string));
            }
            dt.Columns.Add("BienDong", typeof(string));

            foreach (RankComparisonRow row in result.RankRows)
            {
                DataRow dr = dt.NewRow();
                dr[0] = row.OptionLabel;
                for (int i = 0; i < row.Ranks.Length; i++)
                {
                    dr[i + 1] = row.Ranks[i].HasValue ? row.Ranks[i].Value.ToString(CultureInfo.InvariantCulture) : "—";
                }
                dr[row.Ranks.Length + 1] = row.ChangeSummary;
                dt.Rows.Add(dr);
            }

            return dt;
        }

        private static bool HasSuitabilityStatsOrRaster(Scenario scenario, string outputGdbPath)
        {
            if (scenario == null) return false;
            if (scenario.Suitability != null &&
                scenario.Suitability.LevelStats != null &&
                scenario.Suitability.LevelStats.Count == 4)
            {
                return true;
            }

            string levelName = OverlayService.GetLevelRasterName(scenario);
            return !string.IsNullOrWhiteSpace(outputGdbPath) &&
                   WorkspaceHelper.DatasetExistsInFileGdb(outputGdbPath, levelName);
        }

        private static bool TryPopulateStatsFromExistingLevelRaster(Scenario scenario, string outputGdbPath)
        {
            if (scenario == null || string.IsNullOrWhiteSpace(outputGdbPath)) return false;

            string levelName = OverlayService.GetLevelRasterName(scenario);
            string scoreName = OverlayService.GetScoreRasterName(scenario);
            string levelPath = Path.Combine(outputGdbPath, levelName);
            string scorePath = Path.Combine(outputGdbPath, scoreName);
            if (!WorkspaceHelper.DatasetExistsInFileGdb(outputGdbPath, levelName)) return false;

            string err;
            RasterGridData grid = StandardizationService.ReadRaster(levelPath, out err);
            if (grid == null) return false;

            long[] counts = new long[5];
            long validCells = 0;
            int total = grid.Width * grid.Height;
            for (int i = 0; i < total; i++)
            {
                if (grid.IsNoData[i]) continue;
                int lvl = (int)Math.Round(grid.Values[i]);
                if (lvl < 1 || lvl > 4) continue;
                counts[lvl]++;
                validCells++;
            }

            if (validCells == 0) return false;

            double cellAreaM2 = Math.Abs(grid.CellSizeX * grid.CellSizeY);
            if (cellAreaM2 <= 0) cellAreaM2 = 900.0;

            var stats = new List<LevelStatistic>(4);
            for (int lvl = 4; lvl >= 1; lvl--)
            {
                stats.Add(new LevelStatistic
                {
                    LevelCode = lvl,
                    LevelName = OverlayService.GetLevelName(lvl),
                    ColorHex = OverlayService.GetLevelColorHex(lvl),
                    CellCount = counts[lvl],
                    AreaHectares = (counts[lvl] * cellAreaM2) / 10000.0,
                    Percent = 100.0 * counts[lvl] / validCells
                });
            }

            if (scenario.Suitability == null)
            {
                scenario.Suitability = new SuitabilityResult();
            }
            scenario.Suitability.LevelRasterName = levelName;
            scenario.Suitability.LevelRasterPath = levelPath;
            scenario.Suitability.ScoreRasterName = scoreName;
            scenario.Suitability.ScoreRasterPath = scorePath;
            scenario.Suitability.LevelStats = stats;
            if (!scenario.Suitability.ComputedAt.HasValue)
            {
                scenario.Suitability.ComputedAt = DateTime.Now;
            }
            return true;
        }

        private static StandardizationScale DetectScenarioScale(Scenario scenario)
        {
            if (scenario == null) return StandardizationScale.Scale1To5;
            if (scenario.Suitability != null && !string.IsNullOrWhiteSpace(scenario.Suitability.ScaleCode))
            {
                return StandardizationService.ParseScaleCode(scenario.Suitability.ScaleCode);
            }
            if (scenario.Criteria != null)
            {
                Criterion anyStd = scenario.Criteria.FirstOrDefault(c =>
                    c.Type == CriterionType.NhanTo && !string.IsNullOrWhiteSpace(c.StandardizedScale));
                if (anyStd != null)
                {
                    return StandardizationService.ParseScaleCode(anyStd.StandardizedScale);
                }
            }
            return StandardizationScale.Scale1To5;
        }

        private static void AddUniqueFolder(List<string> folders, string dir)
        {
            if (string.IsNullOrWhiteSpace(dir)) return;
            string norm = NormalizeFullPath(dir);
            if (string.IsNullOrEmpty(norm)) return;
            if (!folders.Any(f => string.Equals(f, norm, StringComparison.OrdinalIgnoreCase)))
            {
                folders.Add(norm);
            }
        }

        private static void FindSiblingFolderUpwards(string startPath, string folderName, List<string> targetList)
        {
            if (string.IsNullOrWhiteSpace(startPath)) return;
            try
            {
                string dirPath = File.Exists(startPath) || startPath.EndsWith(".gdb", StringComparison.OrdinalIgnoreCase)
                    ? Path.GetDirectoryName(startPath.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar))
                    : startPath;
                DirectoryInfo current = !string.IsNullOrEmpty(dirPath) ? new DirectoryInfo(dirPath) : null;
                for (int depth = 0; depth < 6 && current != null; depth++)
                {
                    string candidate = Path.Combine(current.FullName, folderName);
                    if (Directory.Exists(candidate))
                    {
                        AddUniqueFolder(targetList, candidate);
                    }
                    current = current.Parent;
                }
            }
            catch
            {
                // bỏ qua lỗi đường dẫn
            }
        }

        private static string NormalizeFullPath(string path)
        {
            if (string.IsNullOrWhiteSpace(path)) return string.Empty;
            try
            {
                return Path.GetFullPath(path.Trim().TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar));
            }
            catch
            {
                return path.Trim();
            }
        }

        public static string FormatAreaHa(double ha)
        {
            return ha.ToString("N1", ViCulture);
        }

        public static string FormatWeight(double w)
        {
            return w.ToString("0.000", ViCulture);
        }

        /// <summary>Một định nghĩa mức biến thiên độ nhạy chuẩn theo SRS (UC15.2).</summary>
        public struct VariationLevelDef
        {
            public string Key;
            public string Label;
            public double Delta;

            public VariationLevelDef(string key, string label, double delta)
            {
                Key = key;
                Label = label;
                Delta = delta;
            }
        }

        public static readonly VariationLevelDef[] StandardVariationLevels =
        {
            new VariationLevelDef("M20", "−20 %", -0.20),
            new VariationLevelDef("M10", "−10 %", -0.10),
            new VariationLevelDef("P10", "+10 %", +0.10),
            new VariationLevelDef("P20", "+20 %", +0.20)
        };

        /// <summary>
        /// Thực hiện phân tích độ nhạy một chiều (UC15.2 / RQ-11) trên bản sao kịch bản gốc.
        /// Kịch bản gốc tuyệt đối không bị thay đổi.
        /// </summary>
        public static SensitivityAnalysisResult RunSensitivityAnalysis(
            Scenario baseScenario,
            string primaryCriterionCode,
            IList<VariationLevelDef> selectedLevels,
            IMap map,
            Action<string> progressCallback = null)
        {
            var result = new SensitivityAnalysisResult();

            // 1. Kiểm tra tiền điều kiện
            if (baseScenario == null)
            {
                result.ErrorMessage = "Chưa có kịch bản hiện hành để phân tích độ nhạy.";
                return result;
            }

            string weightReason;
            if (!SuitabilityMapService.AreWeightsReady(baseScenario, out weightReason))
            {
                result.ErrorMessage = "Kịch bản hiện tại chưa có trọng số hợp lệ (UC12):\n" + weightReason;
                return result;
            }

            if (baseScenario.OptionSelection == null ||
                baseScenario.OptionSelection.Options == null ||
                baseScenario.OptionSelection.Options.Count == 0)
            {
                result.ErrorMessage = "Kịch bản hiện tại chưa có bảng xếp hạng phương án (UC14).\nVui lòng chạy Phân tích → Lựa chọn phương án trước khi phân tích độ nhạy.";
                return result;
            }

            if (selectedLevels == null || selectedLevels.Count == 0)
            {
                result.ErrorMessage = "Vui lòng chọn ít nhất một mức biến thiên (−20 %, −10 %, +10 %, +20 %).";
                return result;
            }

            List<Criterion> factors = (baseScenario.Criteria ?? new List<Criterion>())
                .Where(c => c.Type == CriterionType.NhanTo)
                .ToList();
            if (factors.Count < 2)
            {
                result.ErrorMessage = "Cần ít nhất 2 tiêu chí nhân tố để phân tích độ nhạy.";
                return result;
            }

            int primaryIdx = factors.FindIndex(f =>
                string.Equals(f.Code, primaryCriterionCode, StringComparison.OrdinalIgnoreCase));
            if (primaryIdx < 0)
            {
                result.ErrorMessage = "Không tìm thấy tiêu chí chính '" + primaryCriterionCode + "' trong danh sách tiêu chí nhân tố.";
                return result;
            }

            string outputGdbPath = WorkspaceHelper.ResolveOutputGdbPath(baseScenario.Environment);
            OverlayInputCheckResult check = OverlayService.ValidateInputs(baseScenario, map, outputGdbPath);
            if (!check.IsReadyToRun)
            {
                result.ErrorMessage = "Chưa đủ lớp raster đầu vào của UC13 để chạy lại chồng xếp:\n• " +
                                      string.Join("\n• ", new[] { check.StandardizedMessage, check.ConstraintMessage, check.WeightsMessage }
                                          .Where(m => !string.IsNullOrWhiteSpace(m)));
                return result;
            }

            // 2. Đọc lớp ràng buộc và các lớp chuẩn hóa một lần duy nhất vào bộ nhớ
            progressCallback?.Invoke("Đang đọc lớp ràng buộc và các lớp tiêu chí chuẩn hóa…");
            string readErr;
            RasterGridData constraintGrid = StandardizationService.ReadRaster(check.ConstraintRasterPath, out readErr);
            if (constraintGrid == null)
            {
                result.ErrorMessage = "Không đọc được lớp ràng buộc tổng hợp: " + readErr;
                return result;
            }

            var factorGrids = new List<RasterGridData>(factors.Count);
            var baseWeights = new List<double>(factors.Count);
            var factorCodes = new List<string>(factors.Count);
            var factorNames = new List<string>(factors.Count);

            foreach (Criterion f in factors)
            {
                string fPath;
                if (!check.FactorRasterPaths.TryGetValue(f.Code, out fPath))
                {
                    result.ErrorMessage = "Thiếu lớp chuẩn hóa cho tiêu chí " + f.Code;
                    return result;
                }
                RasterGridData fg = StandardizationService.ReadRaster(fPath, out readErr);
                if (fg == null)
                {
                    result.ErrorMessage = "Không đọc được lớp chuẩn hóa " + f.Code + ": " + readErr;
                    return result;
                }
                if (fg.Width != constraintGrid.Width || fg.Height != constraintGrid.Height)
                {
                    result.ErrorMessage = string.Format(
                        "Kích thước lưới của {0} ({1}×{2}) không khớp với C_total ({3}×{4}).",
                        f.Code, fg.Width, fg.Height, constraintGrid.Width, constraintGrid.Height);
                    return result;
                }

                factorGrids.Add(fg);
                baseWeights.Add(f.Weight ?? 0.0);
                factorCodes.Add(f.Code);
                factorNames.Add(f.Name);
            }

            // Đọc mặt nạ ranh giới nghiên cứu (nếu có) giống OverlayService
            bool[] studyOutsideMask = null;
            string maskLayerName = (baseScenario.Environment != null && !string.IsNullOrWhiteSpace(baseScenario.Environment.SnapRasterLayer))
                ? baseScenario.Environment.SnapRasterLayer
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

            // Tham số chồng xếp và trích xuất giống kịch bản gốc
            double scaleMax = OverlayService.GetScaleMax(check.CommonScaleCode);
            double[] thresholds = (baseScenario.Suitability != null &&
                                   baseScenario.Suitability.LevelThresholds != null &&
                                   baseScenario.Suitability.LevelThresholds.Count == 3)
                ? baseScenario.Suitability.LevelThresholds.ToArray()
                : OverlayService.GetDefaultThresholds(check.CommonScaleCode);

            OptionSelectionResult baseSel = baseScenario.OptionSelection;
            List<CandidateOption> baseOptions = baseSel.Options
                .OrderBy(o => o.Rank)
                .ToList();

            string serializerPayload = new JsonScenarioSerializer().Serialize(baseScenario);
            string outDir = ResolveSensitivityOutputDirectory(baseScenario, outputGdbPath);
            try
            {
                if (!Directory.Exists(outDir)) Directory.CreateDirectory(outDir);
            }
            catch
            {
                outDir = string.Empty;
            }

            result.BaseScenarioCode = baseScenario.Code ?? "KB01";
            result.BaseScenarioName = baseScenario.Name ?? string.Empty;
            result.PrimaryCriterionCode = factors[primaryIdx].Code;
            result.PrimaryCriterionName = factors[primaryIdx].Name;
            result.FactorCodes = factorCodes;
            result.FactorNames = factorNames;
            result.BaseWeights = baseWeights;
            result.BaseOptions = baseOptions;
            result.OutputDirectory = outDir;

            var skippedNotes = new List<string>();
            double baseWk = baseWeights[primaryIdx];
            double otherSum = 1.0 - baseWk;

            // 3. Chạy lần lượt từng mức biến thiên
            foreach (VariationLevelDef levelDef in selectedLevels)
            {
                progressCallback?.Invoke(string.Format("Đang phân tích mức {0}…", levelDef.Label));

                var levelRes = new SensitivityLevelResult
                {
                    LevelKey = levelDef.Key,
                    LevelLabel = levelDef.Label,
                    Delta = levelDef.Delta,
                    FactorCodes = new List<string>(factorCodes)
                };

                double newWk = baseWk * (1.0 + levelDef.Delta);
                levelRes.AdjustedPrimaryWeight = newWk;

                // Luồng thay thế 2a: trọng số sau biến thiên < 0 hoặc > 1 (hoặc không thể chuẩn hóa phần còn lại)
                if (newWk < 0.0 || newWk > 1.0)
                {
                    levelRes.IsSkipped = true;
                    levelRes.Note = string.Format(
                        ViCulture,
                        "Mức {0} bị bỏ: trọng số {1} sau biến thiên = {2:0.000} (ngoài khoảng [0; 1]).",
                        levelDef.Label,
                        factors[primaryIdx].Code,
                        newWk);
                    skippedNotes.Add(levelRes.Note);
                    result.Levels.Add(levelRes);
                    continue;
                }

                if (otherSum <= 1e-12 && Math.Abs(newWk - 1.0) > 1e-9)
                {
                    levelRes.IsSkipped = true;
                    levelRes.Note = string.Format(
                        ViCulture,
                        "Mức {0} bị bỏ: không còn tiêu chí khác có trọng số > 0 để chuẩn hóa lại (Σ = 1).",
                        levelDef.Label);
                    skippedNotes.Add(levelRes.Note);
                    result.Levels.Add(levelRes);
                    continue;
                }

                // Chuẩn hóa lại các trọng số còn lại để tổng bằng 1
                var adjWeights = new List<double>(factors.Count);
                for (int i = 0; i < factors.Count; i++)
                {
                    if (i == primaryIdx)
                    {
                        adjWeights.Add(newWk);
                    }
                    else if (otherSum > 1e-12)
                    {
                        adjWeights.Add(baseWeights[i] * ((1.0 - newWk) / otherSum));
                    }
                    else
                    {
                        adjWeights.Add(0.0);
                    }
                }
                levelRes.AdjustedWeights = adjWeights;

                // Chồng xếp trong bộ nhớ (UC13.4) với bộ trọng số mới
                int width = constraintGrid.Width;
                int height = constraintGrid.Height;
                int total = width * height;
                var scoreValues = new float[total];
                var levelValues = new int[total];
                var outNoData = new bool[total];
                long[] levelCounts = new long[5];
                long validStudyCells = 0;
                double sMin = double.PositiveInfinity;
                double sMax = double.NegativeInfinity;
                double t1 = thresholds[0], t2 = thresholds[1], t3 = thresholds[2];

                for (int i = 0; i < total; i++)
                {
                    if (constraintGrid.IsNoData[i] || (studyOutsideMask != null && studyOutsideMask[i]))
                    {
                        outNoData[i] = true;
                        continue;
                    }

                    validStudyCells++;
                    if (constraintGrid.Values[i] <= 0.5)
                    {
                        scoreValues[i] = 0.0f;
                        levelValues[i] = 1;
                        levelCounts[1]++;
                        if (0.0 < sMin) sMin = 0.0;
                        if (0.0 > sMax) sMax = 0.0;
                        continue;
                    }

                    double wSum = 0.0;
                    double wPresent = 0.0;
                    for (int k = 0; k < factorGrids.Count; k++)
                    {
                        if (!factorGrids[k].IsNoData[i])
                        {
                            wSum += adjWeights[k] * factorGrids[k].Values[i];
                            wPresent += adjWeights[k];
                        }
                    }

                    if (wPresent <= 1e-9)
                    {
                        outNoData[i] = true;
                        validStudyCells--;
                        continue;
                    }

                    double s = wPresent < 0.999 ? (wSum / wPresent) : wSum;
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

                double cellAreaM2 = Math.Abs(constraintGrid.CellSizeX * constraintGrid.CellSizeY);
                if (cellAreaM2 <= 0) cellAreaM2 = 900.0;

                var levelStats = new List<LevelStatistic>(4);
                for (int lvl = 4; lvl >= 1; lvl--)
                {
                    long cnt = levelCounts[lvl];
                    levelStats.Add(new LevelStatistic
                    {
                        LevelCode = lvl,
                        LevelName = OverlayService.GetLevelName(lvl),
                        ColorHex = OverlayService.GetLevelColorHex(lvl),
                        CellCount = cnt,
                        AreaHectares = (cnt * cellAreaM2) / 10000.0,
                        Percent = validStudyCells > 0 ? (100.0 * cnt / validStudyCells) : 0.0
                    });
                }
                levelRes.LevelStats = levelStats;

                // Trích xuất vùng liên thông và xếp hạng trong bộ nhớ (UC14)
                List<SensitivityRegion> regions = ExtractAndRankSensitivityRegions(
                    constraintGrid,
                    scoreValues,
                    levelValues,
                    outNoData,
                    baseSel.UseVerySuitableLevel,
                    baseSel.ScoreThreshold,
                    baseSel.MinAreaSquareMeters,
                    baseOptions);

                // Ghép nối vùng xếp hạng mới về từng phương án gốc
                var usedRegionIndices = new HashSet<int>();
                foreach (CandidateOption baseOpt in baseOptions)
                {
                    int matched = MatchBaseOptionToRegion(baseOpt, regions, usedRegionIndices);
                    if (matched >= 0)
                    {
                        usedRegionIndices.Add(matched);
                        levelRes.NewRanks[baseOpt.ShortCode] = regions[matched].Rank;
                    }
                    else
                    {
                        levelRes.NewRanks[baseOpt.ShortCode] = null;
                    }
                }

                // Xác định ai đang ở hạng 1 ở mức biến thiên này
                if (regions.Count > 0)
                {
                    SensitivityRegion topReg = regions[0];
                    string matchedBaseLabel = FindMatchedBaseShortCode(topReg, baseOptions);
                    levelRes.TopOneOptionLabel = !string.IsNullOrEmpty(matchedBaseLabel)
                        ? matchedBaseLabel
                        : "Vùng mới";
                }
                else
                {
                    levelRes.TopOneOptionLabel = "Không có";
                }

                // Lưu bản sao kịch bản biến thiên (không ảnh hưởng kịch bản gốc)
                if (!string.IsNullOrEmpty(outDir))
                {
                    try
                    {
                        string varCode = WorkspaceHelper.SanitizeDatasetName(
                            result.BaseScenarioCode + "_" + result.PrimaryCriterionCode + "_" + levelDef.Key,
                            "KB_DoNhay");
                        Scenario cloned = new JsonScenarioSerializer().Deserialize(serializerPayload);
                        cloned.Code = varCode;
                        cloned.Name = string.Format(
                            "{0} ({1} {2})",
                            baseScenario.Name,
                            result.PrimaryCriterionCode,
                            levelDef.Label);
                        cloned.SavedAt = DateTime.Now;
                        cloned.ServiceAreas = new List<ServiceAreaResult>();

                        var newAhp = new AhpResult
                        {
                            InputMethod = "DoNhay",
                            FactorCodes = new List<string>(factorCodes),
                            Weights = new List<double>(adjWeights),
                            LambdaMax = null,
                            CI = null,
                            CR = null
                        };
                        cloned.ApplyWeights(newAhp);

                        cloned.Suitability = new SuitabilityResult
                        {
                            ScoreRasterName = OverlayService.GetScoreRasterName(cloned),
                            ScoreRasterPath = string.Empty,
                            LevelRasterName = OverlayService.GetLevelRasterName(cloned),
                            LevelRasterPath = string.Empty,
                            ScaleCode = check.CommonScaleCode,
                            LevelThresholds = new List<double>(thresholds),
                            ScoreMin = double.IsInfinity(sMin) ? 0.0 : sMin,
                            ScoreMax = double.IsInfinity(sMax) ? 0.0 : sMax,
                            LevelStats = levelStats,
                            ComputedAt = DateTime.Now
                        };
                        cloned.Status = ScenarioStatus.DaCoBanDoThichNghi;

                        var clonedOpts = regions.Take(Math.Max(baseSel.RequestedCount, baseOptions.Count))
                            .Select(r => new CandidateOption
                            {
                                OptionCode = varCode + "_PA" + r.Rank.ToString("00", CultureInfo.InvariantCulture),
                                ShortCode = "PA" + r.Rank.ToString("00", CultureInfo.InvariantCulture),
                                ScenarioCode = varCode,
                                Rank = r.Rank,
                                AreaSquareMeters = r.AreaM2,
                                AreaHectares = r.AreaM2 / 10000.0,
                                MeanScore = r.MeanScore,
                                DistanceToRoadMeters = r.DistanceToRoadMeters,
                                MeanSlopeDegrees = r.MeanSlopeDegrees,
                                HouseholdsServed = r.HouseholdsServed,
                                PopulationServed = r.PopulationServed,
                                FloodedHouseholdsServed = r.FloodedHouseholdsServed,
                                CentroidX = r.CentroidX,
                                CentroidY = r.CentroidY,
                                IsSelected = (r.Rank == 1)
                            })
                            .ToList();

                        cloned.OptionSelection = new OptionSelectionResult
                        {
                            FeatureClassName = OptionSelectionService.CandidateFeatureClassName,
                            FeatureClassPath = string.Empty,
                            UseVerySuitableLevel = baseSel.UseVerySuitableLevel,
                            ScoreThreshold = baseSel.ScoreThreshold,
                            MinAreaSquareMeters = baseSel.MinAreaSquareMeters,
                            RequestedCount = baseSel.RequestedCount,
                            ServiceRadiusMeters = baseSel.ServiceRadiusMeters,
                            TotalQualifiedCount = regions.Count,
                            Options = clonedOpts,
                            ComputedAt = DateTime.Now
                        };
                        if (clonedOpts.Count > 0)
                        {
                            cloned.Status = ScenarioStatus.DaXepHang;
                        }

                        string filePath = Path.Combine(outDir, varCode + ".json");
                        ScenarioService.Save(cloned, filePath);
                        levelRes.SavedScenarioPath = filePath;
                    }
                    catch
                    {
                        // bỏ qua lỗi ghi tệp biến thiên, vẫn giữ kết quả phân tích
                    }
                }

                result.Levels.Add(levelRes);
            }

            // 4. Tạo kết luận và ghi chú
            result.ConclusionText = BuildSensitivityConclusion(result);

            var noteParts = new List<string>();
            if (skippedNotes.Count > 0)
            {
                noteParts.Add(string.Join(" | ", skippedNotes));
            }
            else
            {
                noteParts.Add("Mức nào làm trọng số tiêu chí chính < 0 hoặc > 1 sẽ bị bỏ và ghi chú tại đây. Lần này: không có mức nào bị bỏ.");
            }

            // Lưu bảng CSV so sánh thứ hạng & trọng số
            if (!string.IsNullOrEmpty(outDir))
            {
                try
                {
                    string prefix = WorkspaceHelper.SanitizeDatasetName(
                        result.BaseScenarioCode + "_" + result.PrimaryCriterionCode + "_DoNhay",
                        "DoNhay");
                    string rankCsv = Path.Combine(outDir, prefix + "_ThuHang.csv");
                    string weightCsv = Path.Combine(outDir, prefix + "_TrongSo.csv");
                    WriteDataTableCsvUtf8(BuildSensitivityRanksExportTable(result), rankCsv);
                    WriteDataTableCsvUtf8(BuildSensitivityWeightsExportTable(result), weightCsv);
                    result.SavedRankCsvPath = rankCsv;
                    noteParts.Add("Đã lưu các kịch bản biến thiên và bảng so sánh tại: " + outDir + " (kịch bản gốc không thay đổi).");
                }
                catch
                {
                    // bỏ qua lỗi ghi CSV
                }
            }

            result.NoteText = string.Join("\n", noteParts);
            result.Success = true;
            result.ComputedAt = DateTime.Now;
            return result;
        }

        private sealed class SensitivityRegion
        {
            public int Rank;
            public double MeanScore;
            public double AreaM2;
            public double CentroidX;
            public double CentroidY;
            public long HouseholdsServed;
            public double PopulationServed;
            public long FloodedHouseholdsServed;
            public double DistanceToRoadMeters;
            public double MeanSlopeDegrees;
        }

        private static List<SensitivityRegion> ExtractAndRankSensitivityRegions(
            RasterGridData grid,
            float[] scoreValues,
            int[] levelValues,
            bool[] outNoData,
            bool useVerySuitableLevel,
            double scoreThreshold,
            double minAreaM2,
            List<CandidateOption> baseOptions)
        {
            int width = grid.Width;
            int height = grid.Height;
            int total = width * height;
            double cellAreaM2 = Math.Abs(grid.CellSizeX * grid.CellSizeY);
            if (cellAreaM2 <= 0) cellAreaM2 = 900.0;

            double xMin = grid.Extent != null ? grid.Extent.XMin : 0.0;
            double yMax = grid.Extent != null ? grid.Extent.YMax : 0.0;
            double absCellY = Math.Abs(grid.CellSizeY);

            var qualified = new bool[total];
            int qCount = 0;
            for (int i = 0; i < total; i++)
            {
                if (outNoData[i]) continue;
                bool ok = useVerySuitableLevel
                    ? (levelValues[i] >= 4)
                    : (scoreValues[i] >= (float)(scoreThreshold - 1e-6));
                if (ok)
                {
                    qualified[i] = true;
                    qCount++;
                }
            }

            var list = new List<SensitivityRegion>();
            if (qCount == 0) return list;

            var visited = new bool[total];
            var queue = new int[qCount];

            for (int start = 0; start < total; start++)
            {
                if (!qualified[start] || visited[start]) continue;

                int head = 0, tail = 0;
                queue[tail++] = start;
                visited[start] = true;

                int count = 0;
                double sumScore = 0.0;
                double sumX = 0.0;
                double sumY = 0.0;

                while (head < tail)
                {
                    int cur = queue[head++];
                    count++;
                    sumScore += scoreValues[cur];

                    int x = cur % width;
                    int y = cur / width;
                    sumX += xMin + (x + 0.5) * grid.CellSizeX;
                    sumY += yMax - (y + 0.5) * absCellY;

                    if (x > 0)
                    {
                        int n = cur - 1;
                        if (qualified[n] && !visited[n]) { visited[n] = true; queue[tail++] = n; }
                    }
                    if (x < width - 1)
                    {
                        int n = cur + 1;
                        if (qualified[n] && !visited[n]) { visited[n] = true; queue[tail++] = n; }
                    }
                    if (y > 0)
                    {
                        int n = cur - width;
                        if (qualified[n] && !visited[n]) { visited[n] = true; queue[tail++] = n; }
                    }
                    if (y < height - 1)
                    {
                        int n = cur + width;
                        if (qualified[n] && !visited[n]) { visited[n] = true; queue[tail++] = n; }
                    }
                }

                double areaM2 = count * cellAreaM2;
                if (areaM2 + 1e-6 < minAreaM2) continue;

                var reg = new SensitivityRegion
                {
                    MeanScore = count > 0 ? sumScore / count : 0.0,
                    AreaM2 = areaM2,
                    CentroidX = count > 0 ? sumX / count : 0.0,
                    CentroidY = count > 0 ? sumY / count : 0.0
                };

                // Kế thừa chỉ tiêu vector từ phương án gốc gần nhất (vì vị trí đường/dân/độ dốc không đổi)
                string matchCode = FindMatchedBaseShortCode(reg, baseOptions);
                if (!string.IsNullOrEmpty(matchCode))
                {
                    CandidateOption bo = baseOptions.FirstOrDefault(o =>
                        string.Equals(o.ShortCode, matchCode, StringComparison.OrdinalIgnoreCase));
                    if (bo != null)
                    {
                        reg.HouseholdsServed = bo.HouseholdsServed;
                        reg.PopulationServed = bo.PopulationServed;
                        reg.FloodedHouseholdsServed = bo.FloodedHouseholdsServed;
                        reg.DistanceToRoadMeters = bo.DistanceToRoadMeters;
                        reg.MeanSlopeDegrees = bo.MeanSlopeDegrees;
                    }
                }

                list.Add(reg);
            }

            List<SensitivityRegion> ranked = list
                .OrderByDescending(r => Math.Round(r.MeanScore, 6))
                .ThenByDescending(r => r.HouseholdsServed)
                .ThenBy(r => r.DistanceToRoadMeters)
                .ThenByDescending(r => r.AreaM2)
                .ToList();

            for (int i = 0; i < ranked.Count; i++)
            {
                ranked[i].Rank = i + 1;
            }
            return ranked;
        }

        private static int MatchBaseOptionToRegion(
            CandidateOption baseOpt,
            List<SensitivityRegion> regions,
            HashSet<int> usedIndices)
        {
            if (baseOpt == null || regions == null || regions.Count == 0) return -1;

            double areaM2 = baseOpt.AreaSquareMeters > 0 ? baseOpt.AreaSquareMeters : (baseOpt.AreaHectares * 10000.0);
            double tolerance = Math.Max(250.0, Math.Min(1000.0, Math.Sqrt(Math.Max(0.0, areaM2)) * 0.75));
            double bestDist = tolerance;
            int bestIdx = -1;

            for (int i = 0; i < regions.Count; i++)
            {
                if (usedIndices.Contains(i)) continue;
                double dx = regions[i].CentroidX - baseOpt.CentroidX;
                double dy = regions[i].CentroidY - baseOpt.CentroidY;
                double dist = Math.Sqrt(dx * dx + dy * dy);
                if (dist <= bestDist)
                {
                    bestDist = dist;
                    bestIdx = i;
                }
            }
            return bestIdx;
        }

        private static string FindMatchedBaseShortCode(SensitivityRegion region, List<CandidateOption> baseOptions)
        {
            if (region == null || baseOptions == null || baseOptions.Count == 0) return null;

            double tolerance = Math.Max(250.0, Math.Min(1000.0, Math.Sqrt(Math.Max(0.0, region.AreaM2)) * 0.75));
            double bestDist = tolerance;
            CandidateOption bestOpt = null;

            foreach (CandidateOption opt in baseOptions)
            {
                double dx = region.CentroidX - opt.CentroidX;
                double dy = region.CentroidY - opt.CentroidY;
                double dist = Math.Sqrt(dx * dx + dy * dy);
                if (dist <= bestDist)
                {
                    bestDist = dist;
                    bestOpt = opt;
                }
            }
            return bestOpt != null ? bestOpt.ShortCode : null;
        }

        private static string BuildSensitivityConclusion(SensitivityAnalysisResult result)
        {
            var validLevels = result.Levels.Where(l => !l.IsSkipped).ToList();
            if (validLevels.Count == 0)
            {
                return "Tất cả mức biến thiên đã chọn đều làm trọng số tiêu chí chính vượt ngoài khoảng [0; 1]. Không có kết quả để kết luận.";
            }

            CandidateOption top1 = result.BaseOptions.FirstOrDefault(o => o.Rank == 1) ?? result.BaseOptions.FirstOrDefault();
            if (top1 == null) return "Không có phương án số 1 trong kịch bản gốc.";

            int keptCount = 0;
            var lostDetails = new List<string>();
            foreach (SensitivityLevelResult lvl in validLevels)
            {
                int? newRank;
                bool kept = lvl.NewRanks.TryGetValue(top1.ShortCode, out newRank) && newRank == 1;
                if (kept)
                {
                    keptCount++;
                }
                else
                {
                    string repl = !string.IsNullOrEmpty(lvl.TopOneOptionLabel) ? lvl.TopOneOptionLabel : "phương án khác";
                    lostDetails.Add(string.Format("mức {0} ({1} lên hạng 1)", lvl.LevelLabel, repl));
                }
            }

            string stability;
            if (keptCount == validLevels.Count)
            {
                stability = "phương án số 1 rất vững (giữ nguyên hạng 1 ở mọi mức biến thiên).";
            }
            else if (keptCount * 2 >= validLevels.Count)
            {
                stability = "phương án số 1 tương đối vững.";
            }
            else
            {
                stability = "phương án số 1 nhạy cảm với trọng số tiêu chí này, nên cân nhắc thêm các tiêu chí khác.";
            }

            if (lostDetails.Count == 0)
            {
                return string.Format(
                    "{0} (hạng 1) giữ hạng 1 ở {1}/{2} mức biến thiên. Kết luận: {3}",
                    top1.ShortCode, keptCount, validLevels.Count, stability);
            }

            return string.Format(
                "{0} (hạng 1) giữ hạng 1 ở {1}/{2} mức biến thiên; mất hạng 1 ở {3}. Kết luận: {4}",
                top1.ShortCode,
                keptCount,
                validLevels.Count,
                string.Join(", ", lostDetails),
                stability);
        }

        private static string ResolveSensitivityOutputDirectory(Scenario baseScenario, string outputGdbPath)
        {
            if (baseScenario != null && baseScenario.Environment != null &&
                !string.IsNullOrWhiteSpace(baseScenario.Environment.OutputFolder))
            {
                string folder = baseScenario.Environment.OutputFolder.Trim();
                if (folder.EndsWith(".gdb", StringComparison.OrdinalIgnoreCase))
                {
                    string parent = Path.GetDirectoryName(folder.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar));
                    if (!string.IsNullOrEmpty(parent)) return Path.Combine(parent, "DoNhay");
                }
                return Path.Combine(folder, "DoNhay");
            }

            if (!string.IsNullOrWhiteSpace(outputGdbPath))
            {
                string parent = Path.GetDirectoryName(outputGdbPath.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar));
                if (!string.IsNullOrEmpty(parent)) return Path.Combine(parent, "DoNhay");
            }

            return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "DoNhay");
        }

        /// <summary>Tạo DataTable xuất bảng trọng số sau biến thiên (UC15.2 → UC07).</summary>
        public static DataTable BuildSensitivityWeightsExportTable(SensitivityAnalysisResult result)
        {
            var dt = new DataTable("TrongSoDoNhay");
            dt.Columns.Add("TieuChi", typeof(string));
            dt.Columns.Add("Goc", typeof(string));
            if (result == null) return dt;

            foreach (SensitivityLevelResult lvl in result.Levels)
            {
                dt.Columns.Add(lvl.LevelLabel, typeof(string));
            }

            for (int i = 0; i < result.FactorCodes.Count; i++)
            {
                DataRow dr = dt.NewRow();
                dr[0] = result.FactorCodes[i] + " " + (i < result.FactorNames.Count ? result.FactorNames[i] : string.Empty);
                dr[1] = FormatWeight(result.BaseWeights[i]);

                for (int li = 0; li < result.Levels.Count; li++)
                {
                    SensitivityLevelResult lvl = result.Levels[li];
                    if (lvl.IsSkipped || i >= lvl.AdjustedWeights.Count)
                    {
                        dr[li + 2] = "Bỏ";
                    }
                    else
                    {
                        dr[li + 2] = FormatWeight(lvl.AdjustedWeights[i]);
                    }
                }
                dt.Rows.Add(dr);
            }

            return dt;
        }

        /// <summary>Tạo DataTable xuất bảng thay đổi thứ hạng phương án (UC15.2 → UC07).</summary>
        public static DataTable BuildSensitivityRanksExportTable(SensitivityAnalysisResult result)
        {
            var dt = new DataTable("ThuHangDoNhay");
            dt.Columns.Add("PhuongAn", typeof(string));
            dt.Columns.Add("Goc", typeof(string));
            if (result == null) return dt;

            foreach (SensitivityLevelResult lvl in result.Levels)
            {
                dt.Columns.Add(lvl.LevelLabel, typeof(string));
            }

            foreach (CandidateOption opt in result.BaseOptions)
            {
                DataRow dr = dt.NewRow();
                dr[0] = opt.ShortCode;
                dr[1] = opt.Rank.ToString(CultureInfo.InvariantCulture);

                for (int li = 0; li < result.Levels.Count; li++)
                {
                    SensitivityLevelResult lvl = result.Levels[li];
                    if (lvl.IsSkipped)
                    {
                        dr[li + 2] = "Bỏ";
                    }
                    else
                    {
                        int? newRank;
                        dr[li + 2] = (lvl.NewRanks.TryGetValue(opt.ShortCode, out newRank) && newRank.HasValue)
                            ? newRank.Value.ToString(CultureInfo.InvariantCulture)
                            : "—";
                    }
                }
                dt.Rows.Add(dr);
            }

            return dt;
        }

        private static void WriteDataTableCsvUtf8(DataTable dt, string filePath)
        {
            if (dt == null || string.IsNullOrWhiteSpace(filePath)) return;
            var sb = new System.Text.StringBuilder();
            for (int c = 0; c < dt.Columns.Count; c++)
            {
                if (c > 0) sb.Append(',');
                sb.Append(EscapeCsvField(dt.Columns[c].ColumnName));
            }
            sb.AppendLine();

            foreach (DataRow row in dt.Rows)
            {
                for (int c = 0; c < dt.Columns.Count; c++)
                {
                    if (c > 0) sb.Append(',');
                    sb.Append(EscapeCsvField(Convert.ToString(row[c], ViCulture)));
                }
                sb.AppendLine();
            }

            File.WriteAllText(filePath, sb.ToString(), new System.Text.UTF8Encoding(true));
        }

        private static string EscapeCsvField(string raw)
        {
            if (string.IsNullOrEmpty(raw)) return string.Empty;
            if (raw.IndexOfAny(new[] { ',', '"', '\r', '\n' }) >= 0)
            {
                return "\"" + raw.Replace("\"", "\"\"") + "\"";
            }
            return raw;
        }
    }
}
