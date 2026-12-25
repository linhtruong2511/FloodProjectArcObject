using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace FloodProject.Models
{
    /// <summary>Vòng đời trạng thái của kịch bản phân tích (SRS mục 3.1.4).</summary>
    public enum ScenarioStatus
    {
        Moi,
        DaApDungTrongSo,
        DaCoBanDoThichNghi,
        DaXepHang,
        CanChayLai
    }

    /// <summary>Loại tiêu chí đánh giá (RQ-01).</summary>
    public enum CriterionType
    {
        NhanTo,
        RangBuoc
    }

    /// <summary>Chiều tác động của tiêu chí nhân tố (RQ-01, RQ-05).</summary>
    public enum ImpactDirection
    {
        Loi,
        Hai
    }

    /// <summary>Phương pháp chuẩn hóa lớp tiêu chí (RQ-05).</summary>
    public enum StandardizationMethod
    {
        PhanLoaiLai,
        MinMax,
        BangGiaTriRoiRac
    }

    /// <summary>Một dòng ánh xạ giá trị rời rạc (ví dụ MaLoaiDat) sang điểm chuẩn hóa.</summary>
    public sealed class DiscreteValueMapping
    {
        public double Value { get; set; }
        public string Label { get; set; } = string.Empty;
        public int Score { get; set; }

        public DiscreteValueMapping Clone()
        {
            return new DiscreteValueMapping
            {
                Value = this.Value,
                Label = this.Label,
                Score = this.Score
            };
        }

        public string FormatValue()
        {
            return ThresholdRange.FormatNumber(this.Value);
        }
    }

    /// <summary>
    /// Một khoảng giá trị nửa mở [FromValue, ToValue) kèm điểm số trong bảng ngưỡng.
    /// Khi ToValue là null, khoảng được hiểu là đến +∞.
    /// </summary>
    public sealed class ThresholdRange
    {
        public double FromValue { get; set; }
        public double? ToValue { get; set; }
        public int Score { get; set; }

        public ThresholdRange Clone()
        {
            return new ThresholdRange
            {
                FromValue = this.FromValue,
                ToValue = this.ToValue,
                Score = this.Score
            };
        }

        public string FormatFrom()
        {
            return FormatNumber(this.FromValue);
        }

        public string FormatTo()
        {
            return this.ToValue.HasValue ? FormatNumber(this.ToValue.Value) : "∞";
        }

        public static string FormatNumber(double value)
        {
            return value.ToString("0.###", CultureInfo.GetCultureInfo("vi-VN"));
        }
    }

    /// <summary>Thực thể một tiêu chí trong bài toán lựa chọn vị trí trạm cứu hộ (SRS mục 2.8, 3.1.4).</summary>
    public sealed class Criterion
    {
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string SourceLayer { get; set; } = string.Empty;
        public string FilterClause { get; set; } = string.Empty;
        public string ValueField { get; set; } = string.Empty;
        public CriterionType Type { get; set; } = CriterionType.NhanTo;
        public ImpactDirection Direction { get; set; } = ImpactDirection.Hai;
        public StandardizationMethod Standardization { get; set; } = StandardizationMethod.PhanLoaiLai;
        public List<ThresholdRange> Thresholds { get; set; } = new List<ThresholdRange>();
        public List<DiscreteValueMapping> DiscreteMappings { get; set; } = new List<DiscreteValueMapping>();
        public double? Weight { get; set; }

        /// <summary>Tên lớp raster tiêu chí đã tạo ở UC13.1 (tên dataset trong GDB kết quả hoặc lớp gốc).</summary>
        public string RasterLayerName { get; set; } = string.Empty;

        /// <summary>Đường dẫn đầy đủ đến raster tiêu chí đã tạo ở UC13.1 (nếu có).</summary>
        public string RasterLayerPath { get; set; } = string.Empty;

        /// <summary>Tên lớp raster đã chuẩn hóa ở UC13.2 (ví dụ CH_TC01_KB01).</summary>
        public string StandardizedRasterName { get; set; } = string.Empty;

        /// <summary>Đường dẫn đầy đủ đến raster đã chuẩn hóa ở UC13.2.</summary>
        public string StandardizedRasterPath { get; set; } = string.Empty;

        /// <summary>Thang điểm đã chuẩn hóa ("1-5" hoặc "0-1").</summary>
        public string StandardizedScale { get; set; } = string.Empty;

        public string TypeDisplay
        {
            get { return this.Type == CriterionType.NhanTo ? "Nhân tố" : "Ràng buộc"; }
        }

        public string DirectionDisplay
        {
            get
            {
                if (this.Type == CriterionType.RangBuoc) return "—";
                return this.Direction == ImpactDirection.Loi ? "Lợi (Benefit)" : "Hại (Cost)";
            }
        }

        public string StandardizationDisplay
        {
            get
            {
                if (this.Type == CriterionType.RangBuoc) return "Nhị phân 0/1";
                switch (this.Standardization)
                {
                    case StandardizationMethod.MinMax:
                        return "Min–Max";
                    case StandardizationMethod.BangGiaTriRoiRac:
                        return "Bảng giá trị rời rạc";
                    default:
                        return "Phân loại lại (Reclassify)";
                }
            }
        }

        public Criterion Clone()
        {
            return new Criterion
            {
                Code = this.Code,
                Name = this.Name,
                SourceLayer = this.SourceLayer,
                FilterClause = this.FilterClause,
                ValueField = this.ValueField,
                Type = this.Type,
                Direction = this.Direction,
                Standardization = this.Standardization,
                Thresholds = (this.Thresholds ?? new List<ThresholdRange>())
                    .Select(t => t.Clone())
                    .ToList(),
                DiscreteMappings = (this.DiscreteMappings ?? new List<DiscreteValueMapping>())
                    .Select(d => d.Clone())
                    .ToList(),
                Weight = this.Weight,
                RasterLayerName = this.RasterLayerName,
                RasterLayerPath = this.RasterLayerPath,
                StandardizedRasterName = this.StandardizedRasterName,
                StandardizedRasterPath = this.StandardizedRasterPath,
                StandardizedScale = this.StandardizedScale
            };
        }
    }

    /// <summary>Cấu hình môi trường phân tích raster dùng chung (UC11.2, RQ-02).</summary>
    public sealed class AnalysisEnvironment
    {
        public string ExtentLayer { get; set; } = "RanhGioiNghienCuu";
        public string MaskLayer { get; set; } = "RanhGioiNghienCuu";
        public string SnapRasterLayer { get; set; } = "DEM_30m";
        public double CellSizeMeters { get; set; } = 30.0;
        public string CoordinateSystemCode { get; set; } = "EPSG:3405";
        public string CoordinateSystemName { get; set; } = "VN-2000 / UTM 48N (EPSG:3405)";
        public string OutputFolder { get; set; } = string.Empty;

        public static AnalysisEnvironment CreateDefault()
        {
            return new AnalysisEnvironment();
        }
    }

    /// <summary>Tham số phân tích dùng cho các bước tiếp theo (UC13, UC14, UC16).</summary>
    public sealed class AnalysisParameters
    {
        public double ServiceRadiusMeters { get; set; } = 2000.0;
        public double MinAreaSquareMeters { get; set; } = 5000.0;
        public double FloodSafetyBufferMeters { get; set; } = 0.0;
    }

    /// <summary>Kết quả xác định trọng số AHP (sẽ hoàn thiện trong UC12).</summary>
    public sealed class AhpResult
    {
        public string InputMethod { get; set; } = "AHP";
        public List<string> FactorCodes { get; set; } = new List<string>();
        public List<double> Weights { get; set; } = new List<double>();
        public double[][] PairwiseMatrix { get; set; }
        public double? LambdaMax { get; set; }
        public double? CI { get; set; }
        public double? CR { get; set; }

        public bool IsConsistent()
        {
            if (string.Equals(this.InputMethod, "TrucTiep", StringComparison.OrdinalIgnoreCase))
            {
                return this.Weights != null && this.Weights.Count > 0 &&
                       Math.Abs(this.Weights.Sum() - 1.0) <= 0.001;
            }
            return this.CR.HasValue && this.CR.Value < 0.10;
        }
    }

    /// <summary>Thống kê diện tích và tỷ lệ % của một mức thích nghi (SRS: ThongKeMuc, RQ-08).</summary>
    public sealed class LevelStatistic
    {
        public int LevelCode { get; set; }
        public string LevelName { get; set; } = string.Empty;
        public string ColorHex { get; set; } = string.Empty;
        public long CellCount { get; set; }
        public double AreaHectares { get; set; }
        public double Percent { get; set; }
    }

    /// <summary>Kết quả chồng xếp và lập bản đồ thích nghi (SRS: KetQuaThichNghi, UC13.4 / RQ-08).</summary>
    public sealed class SuitabilityResult
    {
        public string ScoreRasterName { get; set; } = string.Empty;
        public string ScoreRasterPath { get; set; } = string.Empty;
        public string LevelRasterName { get; set; } = string.Empty;
        public string LevelRasterPath { get; set; } = string.Empty;
        public string ScaleCode { get; set; } = "1-5";
        /// <summary>Ba ngưỡng phân S thành 4 mức: [t1, t2, t3] (tăng dần).</summary>
        public List<double> LevelThresholds { get; set; } = new List<double>();
        public double ScoreMin { get; set; }
        public double ScoreMax { get; set; }
        public List<LevelStatistic> LevelStats { get; set; } = new List<LevelStatistic>();
        public long ReweightedCellCount { get; set; }
        public DateTime? ComputedAt { get; set; }
    }

    /// <summary>Một phương án vùng ứng viên đã trích xuất và xếp hạng (UC14 / SRS Bảng 2.16).</summary>
    public sealed class CandidateOption
    {
        public string OptionCode { get; set; } = string.Empty;
        public string ShortCode { get; set; } = string.Empty;
        public string ScenarioCode { get; set; } = string.Empty;
        public int Rank { get; set; }
        public double AreaSquareMeters { get; set; }
        public double AreaHectares { get; set; }
        public double MeanScore { get; set; }
        public double DistanceToRoadMeters { get; set; }
        public double MeanSlopeDegrees { get; set; }
        public long HouseholdsServed { get; set; }
        public double PopulationServed { get; set; }
        public long FloodedHouseholdsServed { get; set; }
        public double CentroidX { get; set; }
        public double CentroidY { get; set; }
        public bool IsSelected { get; set; }
    }

    /// <summary>Kết quả lựa chọn và xếp hạng phương án của một kịch bản (UC14 / RQ-09, RQ-10).</summary>
    public sealed class OptionSelectionResult
    {
        public string FeatureClassName { get; set; } = "VungUngVien";
        public string FeatureClassPath { get; set; } = string.Empty;
        public bool UseVerySuitableLevel { get; set; } = true;
        public double ScoreThreshold { get; set; } = 4.0;
        public double MinAreaSquareMeters { get; set; } = 5000.0;
        public int RequestedCount { get; set; } = 5;
        public double ServiceRadiusMeters { get; set; } = 2000.0;
        public int TotalQualifiedCount { get; set; }
        public List<CandidateOption> Options { get; set; } = new List<CandidateOption>();
        public DateTime? ComputedAt { get; set; }
    }

    /// <summary>Kết quả xác định phạm vi phục vụ của một phương án và so sánh với CoSoHienCo (UC16 / SRS Bảng 2.17).</summary>
    public sealed class ServiceAreaResult
    {
        public string OptionCode { get; set; } = string.Empty;
        public string MethodCode { get; set; } = "VungDem";
        public string MethodDisplay { get; set; } = "Vùng đệm theo bán kính";
        public double RadiusMeters { get; set; } = 2000.0;
        public double OptionAreaKm2 { get; set; }
        public double OptionAreaHa { get; set; }
        public double ExistingAreaKm2 { get; set; }
        public double ExistingAreaHa { get; set; }
        public double AddedAreaKm2 { get; set; }
        public double AddedAreaHa { get; set; }
        public double AddedAreaPercent { get; set; }
        public long OptionHouseholds { get; set; }
        public double OptionPopulation { get; set; }
        public long OptionFloodedHouseholds { get; set; }
        public long ExistingHouseholds { get; set; }
        public double ExistingPopulation { get; set; }
        public long ExistingFloodedHouseholds { get; set; }
        public long AddedHouseholds { get; set; }
        public double AddedPopulation { get; set; }
        public long AddedFloodedHouseholds { get; set; }
        public string FeatureClassPath { get; set; } = string.Empty;
        public DateTime? ComputedAt { get; set; }
    }

    /// <summary>Kết quả của một mức biến thiên trọng số trong phân tích độ nhạy (UC15.2 / SRS: KetQuaDoNhay).</summary>
    public sealed class SensitivityLevelResult
    {
        public string LevelKey { get; set; } = string.Empty;      // "M20", "M10", "P10", "P20"
        public string LevelLabel { get; set; } = string.Empty;    // "−20 %", "−10 %", "+10 %", "+20 %"
        public double Delta { get; set; }                         // -0.20, -0.10, +0.10, +0.20
        public bool IsSkipped { get; set; }
        public string Note { get; set; } = string.Empty;
        public double AdjustedPrimaryWeight { get; set; }
        public List<string> FactorCodes { get; set; } = new List<string>();
        public List<double> AdjustedWeights { get; set; } = new List<double>();
        /// <summary>Thứ hạng mới theo từng ShortCode của phương án gốc (null nếu không còn đạt chuẩn).</summary>
        public Dictionary<string, int?> NewRanks { get; set; } = new Dictionary<string, int?>(StringComparer.OrdinalIgnoreCase);
        public string TopOneOptionLabel { get; set; } = string.Empty;
        public string SavedScenarioPath { get; set; } = string.Empty;
        public List<LevelStatistic> LevelStats { get; set; } = new List<LevelStatistic>();
    }

    /// <summary>Tổng hợp kết quả một lần phân tích độ nhạy (UC15.2 / RQ-11).</summary>
    public sealed class SensitivityAnalysisResult
    {
        public bool Success { get; set; }
        public string ErrorMessage { get; set; } = string.Empty;
        public string BaseScenarioCode { get; set; } = string.Empty;
        public string BaseScenarioName { get; set; } = string.Empty;
        public string PrimaryCriterionCode { get; set; } = string.Empty;
        public string PrimaryCriterionName { get; set; } = string.Empty;
        public List<string> FactorCodes { get; set; } = new List<string>();
        public List<string> FactorNames { get; set; } = new List<string>();
        public List<double> BaseWeights { get; set; } = new List<double>();
        public List<CandidateOption> BaseOptions { get; set; } = new List<CandidateOption>();
        public List<SensitivityLevelResult> Levels { get; set; } = new List<SensitivityLevelResult>();
        public string ConclusionText { get; set; } = string.Empty;
        public string NoteText { get; set; } = string.Empty;
        public string OutputDirectory { get; set; } = string.Empty;
        public string SavedRankCsvPath { get; set; } = string.Empty;
        public DateTime ComputedAt { get; set; } = DateTime.Now;
    }

    /// <summary>Kịch bản phân tích trung tâm (SRS mục 2.8, 3.1.4).</summary>
    public sealed class Scenario
    {
        public string Code { get; set; } = "KB01";
        public string Name { get; set; } = "Cơ sở";
        public AnalysisEnvironment Environment { get; set; } = AnalysisEnvironment.CreateDefault();
        public AnalysisParameters Parameters { get; set; } = new AnalysisParameters();
        public List<Criterion> Criteria { get; set; } = new List<Criterion>();
        public AhpResult Ahp { get; set; }
        public ScenarioStatus Status { get; set; } = ScenarioStatus.Moi;
        public bool NeedsWeightRecalc { get; set; }
        public DateTime? SavedAt { get; set; }

        /// <summary>Tên lớp ràng buộc tổng hợp RB_TongHop_&lt;KB&gt; đã tạo ở UC13.3.</summary>
        public string CompositeConstraintRasterName { get; set; } = string.Empty;

        /// <summary>Đường dẫn đầy đủ đến lớp ràng buộc tổng hợp đã tạo ở UC13.3.</summary>
        public string CompositeConstraintRasterPath { get; set; } = string.Empty;

        /// <summary>Kết quả bản đồ thích nghi đã tính ở UC13.4 (S, mức thích nghi, thống kê diện tích).</summary>
        public SuitabilityResult Suitability { get; set; }

        /// <summary>Kết quả lựa chọn và xếp hạng phương án đã tính ở UC14 (VungUngVien, bảng xếp hạng).</summary>
        public OptionSelectionResult OptionSelection { get; set; }

        /// <summary>Danh sách kết quả phạm vi phục vụ theo từng phương án đã chạy UC16 (PhamViPhucVu).</summary>
        public List<ServiceAreaResult> ServiceAreas { get; set; } = new List<ServiceAreaResult>();

        public string DisplayTitle
        {
            get
            {
                if (string.IsNullOrWhiteSpace(this.Code)) return this.Name ?? "Kịch bản mới";
                if (string.IsNullOrWhiteSpace(this.Name)) return this.Code;
                return this.Code + " – " + this.Name;
            }
        }

        public int FactorCount
        {
            get { return this.Criteria.Count(c => c.Type == CriterionType.NhanTo); }
        }

        public int ConstraintCount
        {
            get { return this.Criteria.Count(c => c.Type == CriterionType.RangBuoc); }
        }

        public void AddCriterion(Criterion criterion)
        {
            if (criterion == null) throw new ArgumentNullException(nameof(criterion));
            this.Criteria.Add(criterion);
            if (criterion.Type == CriterionType.NhanTo)
            {
                InvalidateWeights();
            }
            else
            {
                MarkNeedsRerunIfComputed();
            }
        }

        public void UpdateCriterion(string originalCode, Criterion updated)
        {
            if (updated == null) throw new ArgumentNullException(nameof(updated));

            int index = this.Criteria.FindIndex(c =>
                string.Equals(c.Code, originalCode, StringComparison.OrdinalIgnoreCase));
            if (index < 0)
            {
                throw new InvalidOperationException("Không tìm thấy tiêu chí cần cập nhật: " + originalCode);
            }

            Criterion previous = this.Criteria[index];
            bool affectsFactorSet =
                previous.Type != updated.Type ||
                (updated.Type == CriterionType.NhanTo &&
                 !string.Equals(previous.Code, updated.Code, StringComparison.OrdinalIgnoreCase));

            if (!affectsFactorSet && updated.Type == CriterionType.NhanTo)
            {
                updated.Weight = previous.Weight;
            }

            bool sourceChanged =
                previous.Type != updated.Type ||
                !string.Equals(previous.SourceLayer, updated.SourceLayer, StringComparison.OrdinalIgnoreCase) ||
                !string.Equals(previous.FilterClause ?? string.Empty, updated.FilterClause ?? string.Empty, StringComparison.OrdinalIgnoreCase) ||
                !string.Equals(previous.ValueField ?? string.Empty, updated.ValueField ?? string.Empty, StringComparison.OrdinalIgnoreCase);

            if (!sourceChanged && string.IsNullOrEmpty(updated.RasterLayerName))
            {
                updated.RasterLayerName = previous.RasterLayerName;
                updated.RasterLayerPath = previous.RasterLayerPath;
            }
            else if (sourceChanged)
            {
                updated.RasterLayerName = string.Empty;
                updated.RasterLayerPath = string.Empty;
            }

            bool standardizationChanged =
                sourceChanged ||
                previous.Direction != updated.Direction ||
                previous.Standardization != updated.Standardization;

            if (!standardizationChanged && string.IsNullOrEmpty(updated.StandardizedRasterName))
            {
                updated.StandardizedRasterName = previous.StandardizedRasterName;
                updated.StandardizedRasterPath = previous.StandardizedRasterPath;
                updated.StandardizedScale = previous.StandardizedScale;
            }
            else if (standardizationChanged)
            {
                updated.StandardizedRasterName = string.Empty;
                updated.StandardizedRasterPath = string.Empty;
                updated.StandardizedScale = string.Empty;
            }

            this.Criteria[index] = updated;

            if (affectsFactorSet)
            {
                InvalidateWeights();
            }
            else
            {
                MarkNeedsRerunIfComputed();
            }
        }

        public bool RemoveCriterion(string code)
        {
            int index = this.Criteria.FindIndex(c =>
                string.Equals(c.Code, code, StringComparison.OrdinalIgnoreCase));
            if (index < 0) return false;

            Criterion removed = this.Criteria[index];
            this.Criteria.RemoveAt(index);

            if (removed.Type == CriterionType.NhanTo)
            {
                InvalidateWeights();
            }
            else
            {
                MarkNeedsRerunIfComputed();
            }

            return true;
        }

        public void InvalidateWeights()
        {
            this.Ahp = null;
            foreach (Criterion criterion in this.Criteria)
            {
                criterion.Weight = null;
            }
            this.NeedsWeightRecalc = true;
            this.Status = ScenarioStatus.Moi;
        }

        /// <summary>
        /// Áp dụng kết quả trọng số AHP (hoặc nhập trực tiếp) vào kịch bản (UC12 / SRS mục 3.1.4).
        /// Nếu kịch bản đã từng có bản đồ thích nghi hoặc xếp hạng thì đánh dấu cần chạy lại.
        /// </summary>
        public void ApplyWeights(AhpResult ahpResult)
        {
            if (ahpResult == null) throw new ArgumentNullException(nameof(ahpResult));

            this.Ahp = ahpResult;

            foreach (Criterion criterion in this.Criteria)
            {
                if (criterion.Type != CriterionType.NhanTo)
                {
                    criterion.Weight = null;
                    continue;
                }

                int idx = ahpResult.FactorCodes != null
                    ? ahpResult.FactorCodes.FindIndex(c =>
                        string.Equals(c, criterion.Code, StringComparison.OrdinalIgnoreCase))
                    : -1;

                criterion.Weight = (idx >= 0 && ahpResult.Weights != null && idx < ahpResult.Weights.Count)
                    ? (double?)ahpResult.Weights[idx]
                    : null;
            }

            this.NeedsWeightRecalc = false;

            if (this.Status == ScenarioStatus.DaCoBanDoThichNghi ||
                this.Status == ScenarioStatus.DaXepHang ||
                this.Status == ScenarioStatus.CanChayLai)
            {
                this.Status = ScenarioStatus.CanChayLai;
            }
            else
            {
                this.Status = ScenarioStatus.DaApDungTrongSo;
            }
        }

        public void MarkNeedsRerunIfComputed()
        {
            if (this.Status == ScenarioStatus.DaCoBanDoThichNghi ||
                this.Status == ScenarioStatus.DaXepHang)
            {
                this.Status = ScenarioStatus.CanChayLai;
            }
        }
    }
}
