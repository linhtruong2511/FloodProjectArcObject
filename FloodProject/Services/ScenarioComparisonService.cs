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
    }
}
