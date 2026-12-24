using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using ESRI.ArcGIS.Carto;
using ESRI.ArcGIS.ConversionTools;
using ESRI.ArcGIS.DataManagementTools;
using ESRI.ArcGIS.Geodatabase;
using ESRI.ArcGIS.Geometry;
using ESRI.ArcGIS.Geoprocessor;
using ESRI.ArcGIS.SpatialAnalystTools;
using FloodProject.Models;
using FloodProject.Utils;
using Path = System.IO.Path;

namespace FloodProject.Services
{
    /// <summary>Loại thao tác tạo lớp raster tiêu chí trong UC13.1.</summary>
    public enum CriterionLayerAction
    {
        EuclideanDistance,
        VectorToRaster,
        Slope,
        UseDirectRaster,
        MissingSource,
        Unsupported
    }

    /// <summary>Kế hoạch tạo lớp raster cho một tiêu chí trong UC13.1.</summary>
    public sealed class CriterionLayerPlanItem
    {
        public Criterion Criterion { get; set; }
        public CriterionLayerAction Action { get; set; }
        public string ActionDisplay { get; set; } = string.Empty;
        public string ParamDisplay { get; set; } = string.Empty;
        public string OutputRasterName { get; set; } = string.Empty;
        public string OutputRasterPath { get; set; } = string.Empty;
        public string EffectiveValueField { get; set; } = string.Empty;
        public bool DefaultSelected { get; set; } = true;
        public bool HasSourceError { get; set; }
        public bool AlreadyExists { get; set; }
        public bool NeedsReprojection { get; set; }
        public string SourceCrsLabel { get; set; } = string.Empty;
        public string InitialStatus { get; set; } = "Chờ chạy";
        public string ErrorMessage { get; set; } = string.Empty;
    }

    /// <summary>Kết quả thực thi tạo lớp raster cho một tiêu chí (UC13.1).</summary>
    public sealed class CriterionLayerRunResult
    {
        public CriterionLayerPlanItem PlanItem { get; set; }
        public bool Success { get; set; }
        public bool ReusedExisting { get; set; }
        public bool ReprojectedCrs { get; set; }
        public string OutputRasterName { get; set; } = string.Empty;
        public string OutputRasterPath { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string WarningMessage { get; set; } = string.Empty;
        public double ElapsedSeconds { get; set; }
    }

    /// <summary>
    /// Dịch vụ xây dựng bản đồ thích nghi – hiện triển khai UC13.1 (Tạo lớp tiêu chí raster:
    /// khoảng cách Euclide, chuyển vector → raster, tính độ dốc / dùng trực tiếp DEM & độ dốc).
    /// </summary>
    public static class SuitabilityMapService
    {
        private static readonly CultureInfo ViCulture = CultureInfo.GetCultureInfo("vi-VN");

        /// <summary>Kiểm tra tiền điều kiện trọng số UC12 trước khi chạy UC13.</summary>
        public static bool AreWeightsReady(Scenario scenario, out string reason)
        {
            reason = null;
            if (scenario == null)
            {
                reason = "Chưa có kịch bản phân tích hiện hành.";
                return false;
            }

            if (scenario.Criteria == null || scenario.Criteria.Count == 0)
            {
                reason = "Kịch bản chưa có tiêu chí nào. Vui lòng khai báo ở Quản lý tiêu chí (UC11.1).";
                return false;
            }

            if (scenario.NeedsWeightRecalc || scenario.Ahp == null)
            {
                reason = "Trọng số chưa được áp dụng (hoặc cần tính lại do thay đổi tiêu chí). Vui lòng mở [Xác định trọng số…] (UC12).";
                return false;
            }

            if (!scenario.Ahp.IsConsistent())
            {
                if (string.Equals(scenario.Ahp.InputMethod, "TrucTiep", StringComparison.OrdinalIgnoreCase))
                {
                    reason = "Tổng trọng số nhập trực tiếp khác 1,000. Vui lòng chỉnh lại ở [Xác định trọng số…] (UC12).";
                }
                else
                {
                    double cr = scenario.Ahp.CR ?? double.NaN;
                    reason = string.Format(
                        ViCulture,
                        "Ma trận AHP chưa nhất quán (CR = {0:0.000} ≥ 0,10). Vui lòng chỉnh lại ở [Xác định trọng số…] (UC12).",
                        cr);
                }
                return false;
            }

            return true;
        }

        /// <summary>
        /// Phân loại thao tác và lập kế hoạch tạo lớp raster cho từng tiêu chí của kịch bản (UC13.1).
        /// </summary>
        public static List<CriterionLayerPlanItem> PlanCriterionLayers(
            Scenario scenario,
            IMap map,
            string outputGdbPath)
        {
            var items = new List<CriterionLayerPlanItem>();
            if (scenario == null || scenario.Criteria == null) return items;

            string scenarioSuffix = WorkspaceHelper.SanitizeDatasetName(
                string.IsNullOrWhiteSpace(scenario.Code) ? "KB01" : scenario.Code,
                "KB01");

            ISpatialReference targetSr = GeoprocessorHelper.CreateSpatialReferenceFromCode(
                scenario.Environment != null ? scenario.Environment.CoordinateSystemCode : null);
            if (targetSr == null && scenario.Environment != null)
            {
                targetSr = AnalysisEnvironmentService.GetMapOrLayerSpatialReference(map, scenario.Environment.ExtentLayer);
            }

            // Bước 1: phân loại thao tác cho từng tiêu chí
            foreach (Criterion criterion in scenario.Criteria)
            {
                var item = new CriterionLayerPlanItem
                {
                    Criterion = criterion
                };

                ILayer layer = AnalysisEnvironmentService.FindLayerByName(map, criterion.SourceLayer);
                if (layer == null)
                {
                    item.Action = CriterionLayerAction.MissingSource;
                    item.ActionDisplay = "Không xác định";
                    item.ParamDisplay = "—";
                    item.OutputRasterName = "—";
                    item.DefaultSelected = false;
                    item.HasSourceError = true;
                    item.InitialStatus = "Lỗi: thiếu lớp nguồn trên bản đồ";
                    item.ErrorMessage = string.Format(
                        "Không tìm thấy lớp nguồn '{0}' trên bản đồ hiện tại.",
                        criterion.SourceLayer);
                    items.Add(item);
                    continue;
                }

                // Kiểm tra hệ tọa độ nguồn so với môi trường phân tích (luồng 2b)
                ISpatialReference sourceSr = WorkspaceHelper.GetLayerSpatialReference(layer);
                item.SourceCrsLabel = LayerDataService.FormatSpatialReference(sourceSr);
                if (targetSr != null && LayerDataService.IsKnownSpatialReference(sourceSr) &&
                    !GeoprocessorHelper.AreSpatialReferencesEquivalent(sourceSr, targetSr))
                {
                    item.NeedsReprojection = true;
                }

                if (layer is IRasterLayer)
                {
                    ClassifyRasterCriterion(criterion, item, scenarioSuffix, outputGdbPath);
                }
                else if (layer is IFeatureLayer)
                {
                    ClassifyVectorCriterion(criterion, (IFeatureLayer)layer, item);
                }
                else
                {
                    item.Action = CriterionLayerAction.Unsupported;
                    item.ActionDisplay = "Không hỗ trợ";
                    item.ParamDisplay = "—";
                    item.OutputRasterName = "—";
                    item.DefaultSelected = false;
                    item.HasSourceError = true;
                    item.InitialStatus = "Lỗi: kiểu lớp không hỗ trợ";
                    item.ErrorMessage = "Lớp nguồn không phải vector hoặc raster.";
                }

                items.Add(item);
            }

            // Bước 2: gán tên lớp kết quả theo SRS Bảng 2.15; nếu 2 tiêu chí cùng nguồn & thao tác nhưng khác bộ lọc/trường thì thêm mã tiêu chí
            AssignOutputNames(items, scenarioSuffix, outputGdbPath);

            // Bước 3: cập nhật trạng thái ban đầu (đã tồn tại hay chờ chạy, cảnh báo CRS)
            foreach (CriterionLayerPlanItem item in items)
            {
                if (item.HasSourceError) continue;

                if (item.Action == CriterionLayerAction.UseDirectRaster && !item.NeedsReprojection)
                {
                    item.AlreadyExists = true;
                    item.InitialStatus = "Sẵn có (dùng trực tiếp)";
                    continue;
                }

                bool existsInGdb = !string.IsNullOrEmpty(outputGdbPath) &&
                                   WorkspaceHelper.DatasetExistsInFileGdb(outputGdbPath, item.OutputRasterName);
                bool matchesSaved = string.Equals(item.Criterion.RasterLayerName, item.OutputRasterName, StringComparison.OrdinalIgnoreCase);

                if (existsInGdb && matchesSaved)
                {
                    item.AlreadyExists = true;
                    item.InitialStatus = item.NeedsReprojection ? "Đã tạo (đã chiếu lại CRS)" : "Đã tạo";
                }
                else if (existsInGdb)
                {
                    item.AlreadyExists = true;
                    item.InitialStatus = item.NeedsReprojection ? "Chờ chạy lại (khác CRS)" : "Đã có tệp (sẽ ghi đè)";
                }
                else
                {
                    item.InitialStatus = item.NeedsReprojection ? "Chờ chạy (sẽ chiếu lại CRS)" : "Chờ chạy";
                }
            }

            return items;
        }

        private static void ClassifyRasterCriterion(
            Criterion criterion,
            CriterionLayerPlanItem item,
            string scenarioSuffix,
            string outputGdbPath)
        {
            string sourceName = (criterion.SourceLayer ?? string.Empty).Trim();
            bool isSlopeCriterion = ContainsSlopeHint(criterion.Name) || ContainsSlopeHint(criterion.Code);
            bool sourceIsDem = sourceName.IndexOf("DEM", StringComparison.OrdinalIgnoreCase) >= 0;

            if (sourceIsDem && isSlopeCriterion)
            {
                item.Action = CriterionLayerAction.Slope;
                item.ActionDisplay = "Độ dốc (Slope)";
                item.ParamDisplay = "Độ (°)";
                item.OutputRasterName = "Slope_" + WorkspaceHelper.GetSourceShortName(sourceName) + "_" + scenarioSuffix;
                item.OutputRasterPath = CombineGdbPath(outputGdbPath, item.OutputRasterName);
                item.DefaultSelected = true;
                return;
            }

            item.Action = CriterionLayerAction.UseDirectRaster;
            if (item.NeedsReprojection)
            {
                item.ActionDisplay = "Chiếu lại raster (CRS)";
                item.ParamDisplay = "Khác CRS";
                item.OutputRasterName = "Prj_" + WorkspaceHelper.GetSourceShortName(sourceName) + "_" + scenarioSuffix;
                item.OutputRasterPath = CombineGdbPath(outputGdbPath, item.OutputRasterName);
            }
            else
            {
                item.ActionDisplay = "Dùng trực tiếp raster";
                item.ParamDisplay = isSlopeCriterion ? "Độ (°)" : "Giá trị gốc";
                item.OutputRasterName = sourceName;
                item.OutputRasterPath = string.Empty;
            }
            item.DefaultSelected = true;
        }

        private static void ClassifyVectorCriterion(
            Criterion criterion,
            IFeatureLayer featureLayer,
            CriterionLayerPlanItem item)
        {
            IFeatureClass fc = null;
            esriGeometryType shapeType = esriGeometryType.esriGeometryNull;
            string oidField = "OBJECTID";
            try
            {
                fc = featureLayer.FeatureClass;
                if (fc != null)
                {
                    shapeType = fc.ShapeType;
                    oidField = string.IsNullOrWhiteSpace(fc.OIDFieldName) ? "OBJECTID" : fc.OIDFieldName;
                }
            }
            catch
            {
                // giữ mặc định
            }

            bool isPolygon = shapeType == esriGeometryType.esriGeometryPolygon;
            string name = criterion.Name ?? string.Empty;
            string source = (criterion.SourceLayer ?? string.Empty).Trim();
            bool nameSuggestsDistance = ContainsAny(name, "khoảng cách", "khoang cach", "hành lang", "hanh lang");

            CriterionLayerAction action;
            if (criterion.Type == CriterionType.RangBuoc)
            {
                if (nameSuggestsDistance || string.Equals(source, "ThuyHe", StringComparison.OrdinalIgnoreCase))
                {
                    action = CriterionLayerAction.EuclideanDistance;
                }
                else if (isPolygon)
                {
                    action = CriterionLayerAction.VectorToRaster;
                }
                else
                {
                    action = CriterionLayerAction.EuclideanDistance;
                }
            }
            else
            {
                bool isDiscrete = criterion.Standardization == StandardizationMethod.BangGiaTriRoiRac;
                bool hasValueField = !string.IsNullOrWhiteSpace(criterion.ValueField);
                bool isLandUse = string.Equals(source, "SuDungDat", StringComparison.OrdinalIgnoreCase);

                if (isDiscrete || (!nameSuggestsDistance && (hasValueField || isLandUse)))
                {
                    action = CriterionLayerAction.VectorToRaster;
                }
                else
                {
                    action = CriterionLayerAction.EuclideanDistance;
                }
            }

            item.Action = action;
            item.DefaultSelected = true;

            if (action == CriterionLayerAction.EuclideanDistance)
            {
                item.ActionDisplay = "Khoảng cách Euclide";
                item.ParamDisplay = string.IsNullOrWhiteSpace(criterion.FilterClause)
                    ? "—"
                    : "Lọc: " + criterion.FilterClause.Trim();
            }
            else
            {
                item.ActionDisplay = "Vector → Raster";
                string chosenField = ResolveVectorValueField(criterion, fc, oidField);
                item.EffectiveValueField = chosenField;
                if (!string.IsNullOrWhiteSpace(criterion.FilterClause))
                {
                    item.ParamDisplay = chosenField + " · Lọc";
                }
                else
                {
                    item.ParamDisplay = string.Equals(chosenField, oidField, StringComparison.OrdinalIgnoreCase)
                        ? chosenField + " (nhị phân)"
                        : chosenField;
                }
            }
        }

        private static string ResolveVectorValueField(Criterion criterion, IFeatureClass fc, string oidField)
        {
            if (fc == null)
            {
                return !string.IsNullOrWhiteSpace(criterion.ValueField) ? criterion.ValueField.Trim() : oidField;
            }

            if (!string.IsNullOrWhiteSpace(criterion.ValueField))
            {
                string requested = criterion.ValueField.Trim();
                if (fc.FindField(requested) >= 0)
                {
                    return requested;
                }
            }

            if (string.Equals(criterion.SourceLayer, "SuDungDat", StringComparison.OrdinalIgnoreCase) &&
                fc.FindField("MaLoaiDat") >= 0)
            {
                return "MaLoaiDat";
            }

            return oidField;
        }

        private static void AssignOutputNames(
            List<CriterionLayerPlanItem> items,
            string scenarioSuffix,
            string outputGdbPath)
        {
            // Nhóm theo (SourceLayer, Action) để phát hiện trường hợp trùng nguồn + thao tác nhưng khác bộ lọc/trường
            var groupCounts = items
                .Where(i => i.Action == CriterionLayerAction.EuclideanDistance || i.Action == CriterionLayerAction.VectorToRaster)
                .GroupBy(i => (i.Criterion.SourceLayer ?? string.Empty).ToUpperInvariant() + "|" + i.Action)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(x => BuildVariantSignature(x)).Distinct(StringComparer.OrdinalIgnoreCase).Count());

            foreach (CriterionLayerPlanItem item in items)
            {
                if (item.Action != CriterionLayerAction.EuclideanDistance &&
                    item.Action != CriterionLayerAction.VectorToRaster)
                {
                    continue;
                }

                string groupKey = (item.Criterion.SourceLayer ?? string.Empty).ToUpperInvariant() + "|" + item.Action;
                int distinctVariants;
                groupCounts.TryGetValue(groupKey, out distinctVariants);

                string prefix = item.Action == CriterionLayerAction.EuclideanDistance ? "KC_" : "R_";
                string mid = distinctVariants > 1
                    ? WorkspaceHelper.SanitizeDatasetName(item.Criterion.Code, "TC")
                    : WorkspaceHelper.GetSourceShortName(item.Criterion.SourceLayer);

                item.OutputRasterName = prefix + mid + "_" + scenarioSuffix;
                item.OutputRasterPath = CombineGdbPath(outputGdbPath, item.OutputRasterName);
            }
        }

        private static string BuildVariantSignature(CriterionLayerPlanItem item)
        {
            return ((item.Criterion.FilterClause ?? string.Empty).Trim() + "|" +
                    (item.EffectiveValueField ?? string.Empty).Trim());
        }

        private static string CombineGdbPath(string gdbPath, string datasetName)
        {
            if (string.IsNullOrWhiteSpace(gdbPath) || string.IsNullOrWhiteSpace(datasetName))
            {
                return string.Empty;
            }
            return Path.Combine(gdbPath, datasetName);
        }

        /// <summary>
        /// Thực thi tạo lớp raster cho một tiêu chí (UC13.1), tự xử lý lọc dữ liệu,
        /// kiểm tra rỗng (2a), cảnh báo &amp; chiếu lại CRS (2b), ghi vào GDB kết quả và thêm lên bản đồ.
        /// </summary>
        public static CriterionLayerRunResult ExecuteCriterionLayer(
            CriterionLayerPlanItem planItem,
            Scenario scenario,
            IMap map,
            string outputGdbPath,
            Geoprocessor gp,
            ISpatialReference targetSr)
        {
            var result = new CriterionLayerRunResult
            {
                PlanItem = planItem,
                OutputRasterName = planItem.OutputRasterName,
                OutputRasterPath = planItem.OutputRasterPath
            };

            var sw = Stopwatch.StartNew();
            string tempFeatureLayer = null;
            string tempProjectedPath = null;
            bool reprojected = false;

            try
            {
                if (planItem == null || planItem.Criterion == null)
                {
                    result.Message = "Thông tin tiêu chí không hợp lệ.";
                    return result;
                }

                if (planItem.HasSourceError)
                {
                    result.Message = planItem.ErrorMessage;
                    return result;
                }

                ILayer sourceLayer = AnalysisEnvironmentService.FindLayerByName(map, planItem.Criterion.SourceLayer);
                if (sourceLayer == null)
                {
                    result.Message = string.Format(
                        "Lớp nguồn '{0}' không còn trên bản đồ (bỏ qua {1}).",
                        planItem.Criterion.SourceLayer,
                        planItem.Criterion.Code);
                    return result;
                }

                string sourcePath = WorkspaceHelper.GetLayerDatasetPath(sourceLayer);
                if (string.IsNullOrEmpty(sourcePath))
                {
                    result.Message = string.Format(
                        "Không xác định được đường dẫn dữ liệu của lớp nguồn '{0}'.",
                        planItem.Criterion.SourceLayer);
                    return result;
                }

                // Kiểm tra hệ tọa độ nguồn so với môi trường (luồng 2b)
                ISpatialReference sourceSr = WorkspaceHelper.GetLayerSpatialReference(sourceLayer);
                bool needsReproject = targetSr != null &&
                                      LayerDataService.IsKnownSpatialReference(sourceSr) &&
                                      !GeoprocessorHelper.AreSpatialReferencesEquivalent(sourceSr, targetSr);

                if (needsReproject)
                {
                    result.WarningMessage = string.Format(
                        "Lớp nguồn '{0}' khác hệ tọa độ ({1}) so với môi trường ({2}) – đã tự động chiếu lại.",
                        planItem.Criterion.SourceLayer,
                        LayerDataService.FormatSpatialReference(sourceSr),
                        scenario.Environment.CoordinateSystemCode);
                    reprojected = true;
                }

                // Nhánh 1: dùng trực tiếp raster gốc (DEM_30m, DoDoc_30m)
                if (planItem.Action == CriterionLayerAction.UseDirectRaster && !needsReproject)
                {
                    planItem.Criterion.RasterLayerName = planItem.OutputRasterName;
                    planItem.Criterion.RasterLayerPath = sourcePath;
                    result.OutputRasterPath = sourcePath;
                    result.ReusedExisting = true;
                    result.Success = true;
                    result.Message = "Dùng trực tiếp raster sẵn có trên bản đồ.";
                    return result;
                }

                if (string.IsNullOrWhiteSpace(outputGdbPath))
                {
                    result.Message = "Chưa xác định được geodatabase lưu kết quả.";
                    return result;
                }

                string gdbError;
                if (!GeoprocessorHelper.EnsureFileGdbExists(outputGdbPath, out gdbError))
                {
                    result.Message = gdbError;
                    return result;
                }

                // Gỡ lớp cũ cùng tên trên bản đồ để tránh lỗi schema lock khi ghi đè
                RemoveLayerByNameIfPresent(map, planItem.OutputRasterName);

                string outRasterPath = Path.Combine(outputGdbPath, planItem.OutputRasterName);
                string envError;
                if (gp == null)
                {
                    gp = GeoprocessorHelper.CreateGeoprocessor(outputGdbPath);
                    if (!GeoprocessorHelper.ApplyEnvironment(gp, scenario.Environment, map, outputGdbPath, out targetSr, out envError))
                    {
                        result.Message = envError;
                        return result;
                    }
                }

                string gpError;
                if (planItem.Action == CriterionLayerAction.UseDirectRaster && needsReproject)
                {
                    if (!RunProjectRaster(gp, sourcePath, outRasterPath, targetSr, scenario.Environment.CellSizeMeters, out gpError))
                    {
                        result.Message = gpError;
                        return result;
                    }
                }
                else if (planItem.Action == CriterionLayerAction.Slope)
                {
                    string demInput = sourcePath;
                    if (needsReproject)
                    {
                        tempProjectedPath = Path.Combine(
                            outputGdbPath,
                            "__tmp_prj_" + WorkspaceHelper.SanitizeDatasetName(planItem.Criterion.Code, "DEM"));
                        if (!RunProjectRaster(gp, sourcePath, tempProjectedPath, targetSr, scenario.Environment.CellSizeMeters, out gpError))
                        {
                            result.Message = gpError;
                            return result;
                        }
                        demInput = tempProjectedPath;
                    }

                    var slopeTool = new Slope
                    {
                        in_raster = demInput,
                        out_raster = outRasterPath,
                        output_measurement = "DEGREE",
                        z_factor = 1
                    };
                    if (!GeoprocessorHelper.ExecuteTool(gp, slopeTool, out gpError))
                    {
                        result.Message = gpError;
                        return result;
                    }
                }
                else
                {
                    // Vector input: EuclideanDistance hoặc VectorToRaster
                    var featureLayer = sourceLayer as IFeatureLayer;
                    IFeatureClass fc = featureLayer != null ? featureLayer.FeatureClass : null;

                    long rawCount = GeoprocessorHelper.GetFeatureCountSafe(gp, sourcePath, fc);
                    if (rawCount == 0)
                    {
                        result.Message = string.Format(
                            "Lớp nguồn '{0}' rỗng (0 đối tượng) – bỏ qua {1}.",
                            planItem.Criterion.SourceLayer,
                            planItem.Criterion.Code);
                        return result;
                    }

                    string inputForTool = sourcePath;
                    string filter = (planItem.Criterion.FilterClause ?? string.Empty).Trim();

                    if (!string.IsNullOrEmpty(filter))
                    {
                        tempFeatureLayer = "tmp_fl_" + WorkspaceHelper.SanitizeDatasetName(planItem.Criterion.Code, "FC") + "_" + (Guid.NewGuid().ToString("N").Substring(0, 6));
                        var makeLayer = new MakeFeatureLayer
                        {
                            in_features = sourcePath,
                            out_layer = tempFeatureLayer,
                            where_clause = filter
                        };
                        if (!GeoprocessorHelper.ExecuteTool(gp, makeLayer, out gpError))
                        {
                            result.Message = "Lỗi áp dụng bộ lọc nguồn: " + gpError;
                            return result;
                        }

                        long filteredCount = GeoprocessorHelper.GetFeatureCountSafe(gp, tempFeatureLayer);
                        if (filteredCount == 0)
                        {
                            result.Message = string.Format(
                                "Lớp nguồn '{0}' rỗng sau khi áp dụng bộ lọc '{1}' – bỏ qua {2}.",
                                planItem.Criterion.SourceLayer,
                                filter,
                                planItem.Criterion.Code);
                            return result;
                        }

                        inputForTool = tempFeatureLayer;
                    }

                    if (needsReproject)
                    {
                        tempProjectedPath = Path.Combine(
                            outputGdbPath,
                            "__tmp_prj_" + WorkspaceHelper.SanitizeDatasetName(planItem.Criterion.Code, "FC") + "_" + (Guid.NewGuid().ToString("N").Substring(0, 4)));
                        var projectTool = new Project
                        {
                            in_dataset = inputForTool,
                            out_dataset = tempProjectedPath,
                            out_coor_system = targetSr
                        };
                        if (!GeoprocessorHelper.ExecuteTool(gp, projectTool, out gpError))
                        {
                            result.Message = "Lỗi chiếu lại hệ tọa độ lớp vector: " + gpError;
                            return result;
                        }

                        inputForTool = tempProjectedPath;
                    }

                    if (planItem.Action == CriterionLayerAction.EuclideanDistance)
                    {
                        var eucTool = new EucDistance
                        {
                            in_source_data = inputForTool,
                            out_distance_raster = outRasterPath,
                            cell_size = scenario.Environment.CellSizeMeters.ToString(CultureInfo.InvariantCulture)
                        };
                        if (!GeoprocessorHelper.ExecuteTool(gp, eucTool, out gpError))
                        {
                            result.Message = gpError;
                            return result;
                        }
                    }
                    else if (planItem.Action == CriterionLayerAction.VectorToRaster)
                    {
                        string fieldName = !string.IsNullOrWhiteSpace(planItem.EffectiveValueField)
                            ? planItem.EffectiveValueField
                            : (fc != null ? fc.OIDFieldName : "OBJECTID");

                        if (fc != null && fc.FindField(fieldName) < 0)
                        {
                            result.Message = string.Format(
                                "Không tìm thấy trường giá trị '{0}' trong lớp '{1}'.",
                                fieldName,
                                planItem.Criterion.SourceLayer);
                            return result;
                        }

                        esriGeometryType shapeType = fc != null ? fc.ShapeType : esriGeometryType.esriGeometryPolygon;
                        if (shapeType == esriGeometryType.esriGeometryPolygon)
                        {
                            var polyTool = new PolygonToRaster
                            {
                                in_features = inputForTool,
                                value_field = fieldName,
                                out_rasterdataset = outRasterPath,
                                cell_assignment = "CELL_CENTER",
                                priority_field = "NONE",
                                cellsize = scenario.Environment.CellSizeMeters.ToString(CultureInfo.InvariantCulture)
                            };
                            if (!GeoprocessorHelper.ExecuteTool(gp, polyTool, out gpError))
                            {
                                result.Message = gpError;
                                return result;
                            }
                        }
                        else
                        {
                            var featTool = new FeatureToRaster
                            {
                                in_features = inputForTool,
                                field = fieldName,
                                out_raster = outRasterPath,
                                cell_size = scenario.Environment.CellSizeMeters.ToString(CultureInfo.InvariantCulture)
                            };
                            if (!GeoprocessorHelper.ExecuteTool(gp, featTool, out gpError))
                            {
                                result.Message = gpError;
                                return result;
                            }
                        }
                    }
                }

                // Thêm lớp raster kết quả lên bản đồ
                string addError;
                ILayer added = WorkspaceHelper.AddOrReplaceRasterLayerOnMap(
                    map,
                    outputGdbPath,
                    planItem.OutputRasterName,
                    planItem.OutputRasterName,
                    out addError);

                planItem.Criterion.RasterLayerName = planItem.OutputRasterName;
                planItem.Criterion.RasterLayerPath = outRasterPath;
                // Tạo lại lớp gốc -> đánh dấu cần chuẩn hóa lại ở UC13.2
                planItem.Criterion.StandardizedRasterName = string.Empty;
                planItem.Criterion.StandardizedRasterPath = string.Empty;
                planItem.Criterion.StandardizedScale = string.Empty;

                result.OutputRasterPath = outRasterPath;
                result.ReprojectedCrs = reprojected;
                result.Success = true;
                if (added == null && !string.IsNullOrEmpty(addError))
                {
                    result.WarningMessage = string.IsNullOrEmpty(result.WarningMessage)
                        ? addError
                        : (result.WarningMessage + " | " + addError);
                }
                result.Message = "Hoàn tất";
                return result;
            }
            catch (Exception ex)
            {
                result.Message = "Lỗi xử lý: " + ex.Message;
                return result;
            }
            finally
            {
                if (!string.IsNullOrEmpty(tempFeatureLayer))
                {
                    GeoprocessorHelper.TryDeleteDataset(gp, tempFeatureLayer);
                }
                if (!string.IsNullOrEmpty(tempProjectedPath))
                {
                    GeoprocessorHelper.TryDeleteDataset(gp, tempProjectedPath);
                }

                sw.Stop();
                result.ElapsedSeconds = sw.Elapsed.TotalSeconds;
            }
        }

        private static bool RunProjectRaster(
            Geoprocessor gp,
            string inputRasterPath,
            string outputRasterPath,
            ISpatialReference targetSr,
            double cellSizeMeters,
            out string errorMessage)
        {
            var projectRaster = new ProjectRaster
            {
                in_raster = inputRasterPath,
                out_raster = outputRasterPath,
                out_coor_system = targetSr,
                resampling_type = "BILINEAR",
                cell_size = cellSizeMeters.ToString(CultureInfo.InvariantCulture)
            };
            return GeoprocessorHelper.ExecuteTool(gp, projectRaster, out errorMessage);
        }

        private static void RemoveLayerByNameIfPresent(IMap map, string layerName)
        {
            if (map == null || string.IsNullOrWhiteSpace(layerName)) return;
            try
            {
                for (int i = map.LayerCount - 1; i >= 0; i--)
                {
                    ILayer layer = map.get_Layer(i);
                    if (layer == null || layer is ICompositeLayer) continue;
                    string name = TocLayerService.GetLayerDisplayName(layer).Trim();
                    if (string.Equals(name, layerName, StringComparison.OrdinalIgnoreCase))
                    {
                        map.DeleteLayer(layer);
                    }
                }
            }
            catch
            {
                // bỏ qua
            }
        }

        private static bool ContainsSlopeHint(string text)
        {
            return ContainsAny(text, "độ dốc", "do doc", "slope");
        }

        private static bool ContainsAny(string text, params string[] keywords)
        {
            if (string.IsNullOrWhiteSpace(text) || keywords == null) return false;
            foreach (string kw in keywords)
            {
                if (text.IndexOf(kw, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return true;
                }
            }
            return false;
        }
    }
}
