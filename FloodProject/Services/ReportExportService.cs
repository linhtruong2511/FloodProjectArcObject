using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using ESRI.ArcGIS.Carto;
using ESRI.ArcGIS.Geodatabase;
using FloodProject.Models;
using FloodProject.Utils;
using Path = System.IO.Path;

namespace FloodProject.Services
{
    /// <summary>Loại thành phần trong hồ sơ báo cáo quyết định (UC17 / RQ-13).</summary>
    public enum ReportComponentKind
    {
        CriteriaTable,
        AhpMatrix,
        WeightsAndCr,
        SuitabilityStats,
        RankingTable,
        SuitabilityMap,
        SelectedOptionMap,
        ServiceAreaTable
    }

    /// <summary>Mô tả một thành phần báo cáo cùng trạng thái sẵn sàng dữ liệu.</summary>
    public sealed class ReportComponentItem
    {
        public ReportComponentKind Kind { get; set; }
        public string Title { get; set; } = string.Empty;
        public string FormatDisplay { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
        public bool IsAvailable { get; set; }
        public string StatusText { get; set; } = string.Empty;
        public bool DefaultChecked { get; set; }
    }

    /// <summary>
    /// Dịch vụ xuất hồ sơ báo cáo quyết định (UC17 / RQ-13):
    /// gọi lại TableExportService (UC07) cho các bảng Excel (.xlsx) và MapExportService (UC10)
    /// cho các bản đồ PDF. Không làm thay đổi dữ liệu phân tích hay geodatabase.
    /// </summary>
    public static class ReportExportService
    {
        private static readonly CultureInfo ViCulture = CultureInfo.GetCultureInfo("vi-VN");

        public static List<ReportComponentItem> BuildComponentList(
            Scenario scenario,
            CandidateOption selectedOption,
            string outputGdbPath,
            string baseGdbPathFallback)
        {
            string kb = scenario != null && !string.IsNullOrWhiteSpace(scenario.Code)
                ? WorkspaceHelper.SanitizeDatasetName(scenario.Code, "KB01")
                : "KB01";
            string optCode = selectedOption != null && !string.IsNullOrWhiteSpace(selectedOption.OptionCode)
                ? WorkspaceHelper.SanitizeDatasetName(selectedOption.OptionCode, "PA01")
                : "PA01";

            bool hasCriteria = scenario != null && scenario.Criteria != null && scenario.Criteria.Count > 0;
            bool hasAhpMatrix = scenario != null && scenario.Ahp != null &&
                                scenario.Ahp.PairwiseMatrix != null && scenario.Ahp.PairwiseMatrix.Length >= 2;
            bool hasWeights = scenario != null && scenario.Ahp != null &&
                              scenario.Ahp.Weights != null && scenario.Ahp.Weights.Count > 0;
            bool hasStats = scenario != null && scenario.Suitability != null &&
                            scenario.Suitability.LevelStats != null && scenario.Suitability.LevelStats.Count > 0;
            bool hasRanking = scenario != null && scenario.OptionSelection != null &&
                              scenario.OptionSelection.Options != null && scenario.OptionSelection.Options.Count > 0;

            string scorePath, levelPath, mapErr;
            bool hasSuitabilityMap = OptionSelectionService.HasSuitabilityMap(
                scenario, outputGdbPath, out scorePath, out levelPath, out mapErr);

            bool hasOptionGeom = selectedOption != null && hasRanking &&
                                 WorkspaceHelper.DatasetExistsInFileGdb(
                                     outputGdbPath,
                                     OptionSelectionService.CandidateFeatureClassName,
                                     esriDatasetType.esriDTFeatureClass);

            ServiceAreaResult sa = ResolveServiceAreaResult(scenario, selectedOption, outputGdbPath);
            bool hasServiceArea = sa != null;

            return new List<ReportComponentItem>
            {
                new ReportComponentItem
                {
                    Kind = ReportComponentKind.CriteriaTable,
                    Title = "Bảng bộ tiêu chí",
                    FormatDisplay = "Excel (.xlsx)",
                    FileName = "BoTieuChi_" + kb + ".xlsx",
                    IsAvailable = hasCriteria,
                    DefaultChecked = hasCriteria,
                    StatusText = hasCriteria ? "Sẵn sàng" : "Thiếu: chưa khai báo tiêu chí (UC11.1)"
                },
                new ReportComponentItem
                {
                    Kind = ReportComponentKind.AhpMatrix,
                    Title = "Ma trận so sánh cặp AHP",
                    FormatDisplay = "Excel (.xlsx)",
                    FileName = "MaTranAHP_" + kb + ".xlsx",
                    IsAvailable = hasAhpMatrix,
                    DefaultChecked = hasAhpMatrix,
                    StatusText = hasAhpMatrix
                        ? "Sẵn sàng"
                        : (hasWeights ? "Không có ma trận (nhập trọng số trực tiếp)" : "Thiếu: chưa chạy UC12 – Xác định trọng số AHP")
                },
                new ReportComponentItem
                {
                    Kind = ReportComponentKind.WeightsAndCr,
                    Title = "Vector trọng số và chỉ số CR",
                    FormatDisplay = "Excel (.xlsx)",
                    FileName = "TrongSo_CR_" + kb + ".xlsx",
                    IsAvailable = hasWeights,
                    DefaultChecked = hasWeights,
                    StatusText = hasWeights ? "Sẵn sàng" : "Thiếu: chưa chạy UC12 – Xác định trọng số AHP"
                },
                new ReportComponentItem
                {
                    Kind = ReportComponentKind.SuitabilityStats,
                    Title = "Bảng thống kê diện tích thích nghi",
                    FormatDisplay = "Excel (.xlsx)",
                    FileName = "DienTichThichNghi_" + kb + ".xlsx",
                    IsAvailable = hasStats,
                    DefaultChecked = hasStats,
                    StatusText = hasStats ? "Sẵn sàng" : "Thiếu: chưa chạy UC13.4 – Bản đồ thích nghi"
                },
                new ReportComponentItem
                {
                    Kind = ReportComponentKind.RankingTable,
                    Title = "Bảng xếp hạng phương án",
                    FormatDisplay = "Excel (.xlsx)",
                    FileName = "BangXepHang_" + kb + ".xlsx",
                    IsAvailable = hasRanking,
                    DefaultChecked = hasRanking,
                    StatusText = hasRanking ? "Sẵn sàng" : "Thiếu: chưa chạy UC14 – Lựa chọn phương án"
                },
                new ReportComponentItem
                {
                    Kind = ReportComponentKind.SuitabilityMap,
                    Title = "Bản đồ thích nghi",
                    FormatDisplay = "PDF",
                    FileName = "BanDoThichNghi_" + kb + ".pdf",
                    IsAvailable = hasSuitabilityMap,
                    DefaultChecked = hasSuitabilityMap,
                    StatusText = hasSuitabilityMap ? "Sẵn sàng" : "Thiếu: chưa chạy UC13.4 – Bản đồ thích nghi"
                },
                new ReportComponentItem
                {
                    Kind = ReportComponentKind.SelectedOptionMap,
                    Title = "Bản đồ phương án được chọn",
                    FormatDisplay = "PDF",
                    FileName = "BanDoPhuongAn_" + optCode + ".pdf",
                    IsAvailable = hasOptionGeom,
                    DefaultChecked = hasOptionGeom,
                    StatusText = hasOptionGeom ? "Sẵn sàng" : "Thiếu: chưa chạy UC14 hoặc chưa chọn phương án"
                },
                new ReportComponentItem
                {
                    Kind = ReportComponentKind.ServiceAreaTable,
                    Title = "Bảng phạm vi phục vụ (KK)",
                    FormatDisplay = "Excel (.xlsx)",
                    FileName = "PhamViPhucVu_" + optCode + ".xlsx",
                    IsAvailable = hasServiceArea,
                    DefaultChecked = hasServiceArea,
                    StatusText = hasServiceArea ? "Sẵn sàng" : "Thiếu: chưa chạy UC16 – Xác định phạm vi phục vụ"
                }
            };
        }

        public static bool ExportComponent(
            ReportComponentItem item,
            Scenario scenario,
            CandidateOption selectedOption,
            string folderPath,
            string outputGdbPath,
            string baseGdbPathFallback,
            IMap map,
            IPageLayout pageLayout,
            out string createdPath,
            out string errorMessage)
        {
            createdPath = Path.Combine(folderPath, item.FileName);
            errorMessage = null;

            try
            {
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                switch (item.Kind)
                {
                    case ReportComponentKind.CriteriaTable:
                        return ExportDataTableExcel(BuildCriteriaDataTable(scenario), "BoTieuChi", createdPath, out errorMessage);

                    case ReportComponentKind.AhpMatrix:
                        return ExportDataTableExcel(BuildAhpMatrixDataTable(scenario), "MaTranAHP", createdPath, out errorMessage);

                    case ReportComponentKind.WeightsAndCr:
                        return ExportDataTableExcel(BuildWeightsDataTable(scenario), "TrongSo_CR", createdPath, out errorMessage);

                    case ReportComponentKind.SuitabilityStats:
                        return ExportDataTableExcel(BuildSuitabilityStatsDataTable(scenario), "DienTichThichNghi", createdPath, out errorMessage);

                    case ReportComponentKind.RankingTable:
                        return ExportDataTableExcel(BuildRankingDataTable(scenario), "BangXepHang", createdPath, out errorMessage);

                    case ReportComponentKind.ServiceAreaTable:
                        ServiceAreaResult sa = ResolveServiceAreaResult(scenario, selectedOption, outputGdbPath);
                        if (sa == null)
                        {
                            errorMessage = "Không tìm thấy kết quả phạm vi phục vụ (UC16) cho phương án này.";
                            return false;
                        }
                        return ExportDataTableExcel(BuildServiceAreaDataTable(sa), "PhamViPhucVu", createdPath, out errorMessage);

                    case ReportComponentKind.SuitabilityMap:
                    {
                        if (MapExportService.HasCustomLayoutElements(pageLayout))
                        {
                            return MapExportService.ExportPageLayoutToPdf(pageLayout, createdPath, out errorMessage);
                        }
                        string scorePath, levelPath, err;
                        if (!OptionSelectionService.HasSuitabilityMap(scenario, outputGdbPath, out scorePath, out levelPath, out err))
                        {
                            errorMessage = err;
                            return false;
                        }
                        return MapExportService.ExportSuitabilityMapPdf(
                            scenario, levelPath, outputGdbPath, baseGdbPathFallback, map, createdPath, out errorMessage);
                    }

                    case ReportComponentKind.SelectedOptionMap:
                    {
                        string scorePath, levelPath, err;
                        OptionSelectionService.HasSuitabilityMap(scenario, outputGdbPath, out scorePath, out levelPath, out err);
                        ServiceAreaResult optSa = ResolveServiceAreaResult(scenario, selectedOption, outputGdbPath);
                        return MapExportService.ExportSelectedOptionMapPdf(
                            scenario, selectedOption, optSa, levelPath, outputGdbPath, baseGdbPathFallback, map, createdPath, out errorMessage);
                    }

                    default:
                        errorMessage = "Thành phần báo cáo không được hỗ trợ.";
                        return false;
                }
            }
            catch (Exception ex)
            {
                errorMessage = "Lỗi ghi tệp: " + ex.Message;
                return false;
            }
        }

        public static ServiceAreaResult ResolveServiceAreaResult(
            Scenario scenario,
            CandidateOption option,
            string outputGdbPath)
        {
            if (option == null || string.IsNullOrWhiteSpace(option.OptionCode)) return null;

            if (scenario != null && scenario.ServiceAreas != null)
            {
                ServiceAreaResult found = scenario.ServiceAreas.FirstOrDefault(sa =>
                    string.Equals(sa.OptionCode, option.OptionCode, StringComparison.OrdinalIgnoreCase));
                if (found != null) return found;
            }

            // Đọc dự phòng trực tiếp từ lớp PhamViPhucVu trong GDB kết quả (không sửa dữ liệu)
            if (!string.IsNullOrWhiteSpace(outputGdbPath) &&
                WorkspaceHelper.DatasetExistsInFileGdb(
                    outputGdbPath,
                    ServiceAreaService.ServiceAreaFeatureClassName,
                    esriDatasetType.esriDTFeatureClass))
            {
                IFeatureClass fc = OptionSelectionService.OpenFeatureClassByName(
                    null, ServiceAreaService.ServiceAreaFeatureClassName, outputGdbPath, out bool close);
                if (fc != null)
                {
                    IFeatureCursor cur = null;
                    try
                    {
                        var qf = new QueryFilterClass
                        {
                            WhereClause = "MaPhuongAn = '" + option.OptionCode.Replace("'", "''") + "'"
                        };
                        cur = fc.Search(qf, true);
                        IFeature f = cur.NextFeature();
                        if (f != null)
                        {
                            string methodCode = ReadFieldString(f, fc, "PhuongPhap", "VungDem");
                            double areaKm2 = ReadFieldDouble(f, fc, "DienTich_km2", 0.0);
                            double addedKm2 = ReadFieldDouble(f, fc, "DienTichTangThem_km2", 0.0);
                            return new ServiceAreaResult
                            {
                                OptionCode = option.OptionCode,
                                MethodCode = methodCode,
                                MethodDisplay = string.Equals(methodCode, "MangDuong", StringComparison.OrdinalIgnoreCase)
                                    ? "Mạng đường không ngập"
                                    : "Vùng đệm theo bán kính",
                                RadiusMeters = ReadFieldDouble(f, fc, "BanKinh_m", 2000.0),
                                OptionAreaKm2 = areaKm2,
                                OptionAreaHa = areaKm2 * 100.0,
                                AddedAreaKm2 = addedKm2,
                                AddedAreaHa = addedKm2 * 100.0,
                                OptionHouseholds = (long)ReadFieldDouble(f, fc, "SoNhaPV", 0.0),
                                OptionPopulation = ReadFieldDouble(f, fc, "DanSoPV", 0.0),
                                AddedFloodedHouseholds = (long)ReadFieldDouble(f, fc, "SoNhaNgapTangThem", 0.0),
                                FeatureClassPath = Path.Combine(outputGdbPath, ServiceAreaService.ServiceAreaFeatureClassName)
                            };
                        }
                    }
                    catch { }
                    finally
                    {
                        ArcComHelper.ReleaseComObject(cur);
                        if (close) OptionSelectionService.ReleaseWorkspaceOfFeatureClass(fc);
                    }
                }
            }

            return null;
        }

        private static bool ExportDataTableExcel(DataTable table, string sheetName, string outputPath, out string errorMessage)
        {
            TableExportResult exportResult;
            bool ok = TableExportService.Export(
                TableExportSource.FromDataTable(table, Path.GetFileNameWithoutExtension(outputPath), sheetName, sheetName),
                TableExportFormat.ExcelXlsx,
                outputPath,
                false,
                out exportResult);
            errorMessage = ok ? null : (exportResult != null ? exportResult.ErrorMessage : "Không thể xuất tệp Excel.");
            return ok;
        }

        private static DataTable BuildCriteriaDataTable(Scenario scenario)
        {
            var dt = new DataTable("BoTieuChi");
            dt.Columns.Add("Mã tiêu chí", typeof(string));
            dt.Columns.Add("Tên tiêu chí", typeof(string));
            dt.Columns.Add("Loại", typeof(string));
            dt.Columns.Add("Lớp nguồn", typeof(string));
            dt.Columns.Add("Bộ lọc", typeof(string));
            dt.Columns.Add("Chiều tác động", typeof(string));
            dt.Columns.Add("Chuẩn hóa", typeof(string));
            dt.Columns.Add("Trọng số", typeof(double));
            dt.Columns.Add("Lớp chuẩn hóa", typeof(string));

            foreach (Criterion c in scenario.Criteria ?? new List<Criterion>())
            {
                dt.Rows.Add(
                    c.Code,
                    c.Name,
                    c.TypeDisplay,
                    c.SourceLayer,
                    c.FilterClause,
                    c.DirectionDisplay,
                    c.StandardizationDisplay,
                    c.Weight.HasValue ? (object)Math.Round(c.Weight.Value, 6) : DBNull.Value,
                    c.StandardizedRasterName);
            }
            return dt;
        }

        private static DataTable BuildAhpMatrixDataTable(Scenario scenario)
        {
            var dt = new DataTable("MaTranAHP");
            List<string> codes = scenario.Ahp.FactorCodes ?? new List<string>();
            double[][] m = scenario.Ahp.PairwiseMatrix;

            dt.Columns.Add("Tiêu chí", typeof(string));
            for (int j = 0; j < codes.Count; j++)
            {
                dt.Columns.Add(codes[j], typeof(double));
            }

            for (int i = 0; i < m.Length; i++)
            {
                DataRow row = dt.NewRow();
                row[0] = i < codes.Count ? codes[i] : ("TC" + (i + 1));
                for (int j = 0; j < m[i].Length && j < codes.Count; j++)
                {
                    row[j + 1] = Math.Round(m[i][j], 4);
                }
                dt.Rows.Add(row);
            }
            return dt;
        }

        private static DataTable BuildWeightsDataTable(Scenario scenario)
        {
            var dt = new DataTable("TrongSo_CR");
            dt.Columns.Add("Mã tiêu chí", typeof(string));
            dt.Columns.Add("Tên tiêu chí", typeof(string));
            dt.Columns.Add("Trọng số (wi)", typeof(double));
            dt.Columns.Add("Tỷ trọng (%)", typeof(double));

            List<string> codes = scenario.Ahp.FactorCodes ?? new List<string>();
            List<double> weights = scenario.Ahp.Weights ?? new List<double>();
            for (int i = 0; i < weights.Count; i++)
            {
                string code = i < codes.Count ? codes[i] : ("TC" + (i + 1));
                Criterion crit = (scenario.Criteria ?? new List<Criterion>())
                    .FirstOrDefault(c => string.Equals(c.Code, code, StringComparison.OrdinalIgnoreCase));
                dt.Rows.Add(code, crit != null ? crit.Name : code, Math.Round(weights[i], 6), Math.Round(weights[i] * 100.0, 2));
            }

            dt.Rows.Add(string.Empty, "Phương pháp xác định", DBNull.Value, DBNull.Value);
            dt.Rows[dt.Rows.Count - 1][0] = scenario.Ahp.InputMethod ?? "AHP";
            if (scenario.Ahp.LambdaMax.HasValue)
            {
                dt.Rows.Add("λmax", "Giá trị riêng lớn nhất", Math.Round(scenario.Ahp.LambdaMax.Value, 6), DBNull.Value);
            }
            if (scenario.Ahp.CI.HasValue)
            {
                dt.Rows.Add("CI", "Chỉ số nhất quán", Math.Round(scenario.Ahp.CI.Value, 6), DBNull.Value);
            }
            if (scenario.Ahp.CR.HasValue)
            {
                dt.Rows.Add("CR", scenario.Ahp.CR.Value < 0.10 ? "Tỷ số nhất quán (< 0,10 – Đạt)" : "Tỷ số nhất quán (≥ 0,10 – Không đạt)", Math.Round(scenario.Ahp.CR.Value, 6), DBNull.Value);
            }
            return dt;
        }

        private static DataTable BuildSuitabilityStatsDataTable(Scenario scenario)
        {
            var dt = new DataTable("DienTichThichNghi");
            dt.Columns.Add("Mã mức", typeof(int));
            dt.Columns.Add("Mức thích nghi", typeof(string));
            dt.Columns.Add("Số ô raster", typeof(long));
            dt.Columns.Add("Diện tích (ha)", typeof(double));
            dt.Columns.Add("Tỷ lệ (%)", typeof(double));

            foreach (LevelStatistic st in (scenario.Suitability.LevelStats ?? new List<LevelStatistic>()).OrderByDescending(s => s.LevelCode))
            {
                dt.Rows.Add(st.LevelCode, st.LevelName, st.CellCount, Math.Round(st.AreaHectares, 2), Math.Round(st.Percent, 2));
            }
            return dt;
        }

        private static DataTable BuildRankingDataTable(Scenario scenario)
        {
            var dt = new DataTable("BangXepHang");
            dt.Columns.Add("Hạng", typeof(int));
            dt.Columns.Add("Mã phương án", typeof(string));
            dt.Columns.Add("Diện tích (m²)", typeof(double));
            dt.Columns.Add("Diện tích (ha)", typeof(double));
            dt.Columns.Add("Điểm thích nghi TB", typeof(double));
            dt.Columns.Add("KC đường gần nhất (m)", typeof(double));
            dt.Columns.Add("Độ dốc TB (độ)", typeof(double));
            dt.Columns.Add("Số nhà PV", typeof(long));
            dt.Columns.Add("Dân số PV", typeof(double));
            dt.Columns.Add("Số nhà ngập PV", typeof(long));
            dt.Columns.Add("Tâm X", typeof(double));
            dt.Columns.Add("Tâm Y", typeof(double));

            foreach (CandidateOption opt in (scenario.OptionSelection.Options ?? new List<CandidateOption>()).OrderBy(o => o.Rank))
            {
                dt.Rows.Add(
                    opt.Rank,
                    opt.OptionCode,
                    Math.Round(opt.AreaSquareMeters, 1),
                    Math.Round(opt.AreaHectares, 3),
                    Math.Round(opt.MeanScore, 4),
                    Math.Round(opt.DistanceToRoadMeters, 2),
                    Math.Round(opt.MeanSlopeDegrees, 2),
                    opt.HouseholdsServed,
                    Math.Round(opt.PopulationServed, 1),
                    opt.FloodedHouseholdsServed,
                    Math.Round(opt.CentroidX, 2),
                    Math.Round(opt.CentroidY, 2));
            }
            return dt;
        }

        private static DataTable BuildServiceAreaDataTable(ServiceAreaResult sa)
        {
            var dt = new DataTable("PhamViPhucVu");
            dt.Columns.Add("Chỉ tiêu", typeof(string));
            dt.Columns.Add("Phương án " + sa.OptionCode, typeof(string));
            dt.Columns.Add("Cơ sở hiện có", typeof(string));
            dt.Columns.Add("Tăng thêm", typeof(string));

            string pct = sa.ExistingAreaKm2 > 1e-9
                ? string.Format(ViCulture, " (+{0:0.0}%)", sa.AddedAreaPercent)
                : string.Empty;

            dt.Rows.Add("Diện tích vùng phục vụ (ha)",
                sa.OptionAreaHa.ToString("N1", ViCulture),
                sa.ExistingAreaHa.ToString("N1", ViCulture),
                string.Format(ViCulture, "+{0:N1}{1}", sa.AddedAreaHa, pct));

            dt.Rows.Add("Diện tích vùng phục vụ (km²)",
                sa.OptionAreaKm2.ToString("0.00", ViCulture),
                sa.ExistingAreaKm2.ToString("0.00", ViCulture),
                string.Format(ViCulture, "+{0:0.00}{1}", sa.AddedAreaKm2, pct));

            dt.Rows.Add("Số nhà dân được ứng cứu",
                sa.OptionHouseholds.ToString("N0", ViCulture),
                sa.ExistingHouseholds.ToString("N0", ViCulture),
                "+" + sa.AddedHouseholds.ToString("N0", ViCulture));

            dt.Rows.Add("Dân số được ứng cứu (người)",
                sa.OptionPopulation.ToString("N0", ViCulture),
                sa.ExistingPopulation.ToString("N0", ViCulture),
                "+" + sa.AddedPopulation.ToString("N0", ViCulture));

            dt.Rows.Add("Số nhà vùng ngập được ứng cứu",
                sa.OptionFloodedHouseholds.ToString("N0", ViCulture),
                sa.ExistingFloodedHouseholds.ToString("N0", ViCulture),
                "+" + sa.AddedFloodedHouseholds.ToString("N0", ViCulture));

            dt.Rows.Add("Phương pháp / bán kính",
                string.Format(ViCulture, "{0} ({1:N0} m)", sa.MethodDisplay, sa.RadiusMeters),
                string.Format(ViCulture, "Buffer {0:N0} m", sa.RadiusMeters),
                "—");

            return dt;
        }

        private static string ReadFieldString(IFeature f, IFeatureClass fc, string name, string fallback)
        {
            int idx = fc.FindField(name);
            if (idx < 0) return fallback;
            object v = f.get_Value(idx);
            return v != null && v != DBNull.Value ? Convert.ToString(v) : fallback;
        }

        private static double ReadFieldDouble(IFeature f, IFeatureClass fc, string name, double fallback)
        {
            int idx = fc.FindField(name);
            if (idx < 0) return fallback;
            object v = f.get_Value(idx);
            return v != null && v != DBNull.Value ? Convert.ToDouble(v, CultureInfo.InvariantCulture) : fallback;
        }
    }
}
