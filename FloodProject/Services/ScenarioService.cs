using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Web.Script.Serialization;
using System.Xml;
using System.Xml.Serialization;
using ESRI.ArcGIS.Carto;
using FloodProject.Models;

namespace FloodProject.Services
{
    /// <summary>Một lỗi hoặc cảnh báo phát hiện khi nạp kịch bản từ tệp (UC11.3: 2a).</summary>
    public sealed class ScenarioIssue
    {
        public string Code { get; set; } = string.Empty;
        public string Layer { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public bool IsWarning { get; set; }
    }

    /// <summary>Kết quả nạp và kiểm tra tệp kịch bản (UC11.3).</summary>
    public sealed class ScenarioLoadResult
    {
        public bool ParsedSuccessfully { get; set; }
        public Scenario Scenario { get; set; }
        public string FilePath { get; set; } = string.Empty;
        public List<ScenarioIssue> Issues { get; set; } = new List<ScenarioIssue>();
        public string ErrorMessage { get; set; } = string.Empty;

        public bool HasBlockingErrors
        {
            get { return !this.ParsedSuccessfully || this.Issues.Any(i => !i.IsWarning); }
        }
    }

    /// <summary>Giao diện tuần tự hóa kịch bản theo mẫu Strategy (SRS mục 3.1.1: IKichBanSerializer).</summary>
    public interface IScenarioSerializer
    {
        string Serialize(Scenario scenario);
        Scenario Deserialize(string content);
    }

    #region DTO trung gian để tuần tự hóa XML sạch theo quy ước tiếng Việt (SRS Bảng 2.21)

    [XmlRoot("KichBan")]
    public sealed class ScenarioXmlDto
    {
        [XmlElement("maKichBan")]
        public string Code { get; set; }

        [XmlElement("tenKichBan")]
        public string Name { get; set; }

        [XmlElement("trangThai")]
        public string Status { get; set; }

        [XmlElement("canTinhLaiTrongSo")]
        public bool NeedsWeightRecalc { get; set; }

        [XmlElement("ngayLuu")]
        public string SavedAt { get; set; }

        [XmlElement("tenLopRangBuocTongHop")]
        public string CompositeConstraintRasterName { get; set; }

        [XmlElement("duongDanRangBuocTongHop")]
        public string CompositeConstraintRasterPath { get; set; }

        [XmlElement("moiTruong")]
        public EnvironmentXmlDto Environment { get; set; }

        [XmlElement("thamSo")]
        public ParametersXmlDto Parameters { get; set; }

        [XmlArray("tieuChi")]
        [XmlArrayItem("TieuChi")]
        public List<CriterionXmlDto> Criteria { get; set; } = new List<CriterionXmlDto>();

        [XmlElement("ahp")]
        public AhpXmlDto Ahp { get; set; }

        [XmlElement("ketQuaThichNghi")]
        public SuitabilityXmlDto Suitability { get; set; }

        [XmlElement("ketQuaPhuongAn")]
        public OptionSelectionXmlDto OptionSelection { get; set; }

        [XmlArray("phamViPhucVu")]
        [XmlArrayItem("PhamVi")]
        public List<ServiceAreaXmlDto> ServiceAreas { get; set; } = new List<ServiceAreaXmlDto>();
    }

    public sealed class ServiceAreaXmlDto
    {
        [XmlElement("maPhuongAn")]
        public string OptionCode { get; set; }

        [XmlElement("phuongPhap")]
        public string MethodCode { get; set; }

        [XmlElement("tenPhuongPhap")]
        public string MethodDisplay { get; set; }

        [XmlElement("banKinh_m")]
        public double RadiusMeters { get; set; }

        [XmlElement("dienTichPA_km2")]
        public double OptionAreaKm2 { get; set; }

        [XmlElement("dienTichPA_ha")]
        public double OptionAreaHa { get; set; }

        [XmlElement("dienTichHienCo_km2")]
        public double ExistingAreaKm2 { get; set; }

        [XmlElement("dienTichHienCo_ha")]
        public double ExistingAreaHa { get; set; }

        [XmlElement("dienTichTangThem_km2")]
        public double AddedAreaKm2 { get; set; }

        [XmlElement("dienTichTangThem_ha")]
        public double AddedAreaHa { get; set; }

        [XmlElement("phanTramTangThem")]
        public double AddedAreaPercent { get; set; }

        [XmlElement("soNhaPA")]
        public long OptionHouseholds { get; set; }

        [XmlElement("danSoPA")]
        public double OptionPopulation { get; set; }

        [XmlElement("soNhaNgapPA")]
        public long OptionFloodedHouseholds { get; set; }

        [XmlElement("soNhaHienCo")]
        public long ExistingHouseholds { get; set; }

        [XmlElement("danSoHienCo")]
        public double ExistingPopulation { get; set; }

        [XmlElement("soNhaNgapHienCo")]
        public long ExistingFloodedHouseholds { get; set; }

        [XmlElement("soNhaTangThem")]
        public long AddedHouseholds { get; set; }

        [XmlElement("danSoTangThem")]
        public double AddedPopulation { get; set; }

        [XmlElement("soNhaNgapTangThem")]
        public long AddedFloodedHouseholds { get; set; }

        [XmlElement("duongDanLop")]
        public string FeatureClassPath { get; set; }

        [XmlElement("thoiGianTinh")]
        public string ComputedAt { get; set; }
    }

    public sealed class OptionSelectionXmlDto
    {
        [XmlElement("tenLop")]
        public string FeatureClassName { get; set; }

        [XmlElement("duongDanLop")]
        public string FeatureClassPath { get; set; }

        [XmlElement("dungMucRatPhuHop")]
        public bool UseVerySuitableLevel { get; set; }

        [XmlElement("nguongS")]
        public double ScoreThreshold { get; set; }

        [XmlElement("dienTichToiThieu_m2")]
        public double MinAreaSquareMeters { get; set; }

        [XmlElement("soPhuongAnYeuCau")]
        public int RequestedCount { get; set; }

        [XmlElement("banKinhPhucVu_m")]
        public double ServiceRadiusMeters { get; set; }

        [XmlElement("tongSoVungDat")]
        public int TotalQualifiedCount { get; set; }

        [XmlElement("thoiGianTinh")]
        public string ComputedAt { get; set; }

        [XmlArray("dsPhuongAn")]
        [XmlArrayItem("PhuongAn")]
        public List<CandidateOptionXmlDto> Options { get; set; } = new List<CandidateOptionXmlDto>();
    }

    public sealed class CandidateOptionXmlDto
    {
        [XmlElement("maPhuongAn")]
        public string OptionCode { get; set; }

        [XmlElement("maNgan")]
        public string ShortCode { get; set; }

        [XmlElement("maKichBan")]
        public string ScenarioCode { get; set; }

        [XmlElement("xepHang")]
        public int Rank { get; set; }

        [XmlElement("dienTich_m2")]
        public double AreaSquareMeters { get; set; }

        [XmlElement("dienTich_ha")]
        public double AreaHectares { get; set; }

        [XmlElement("diemThichNghiTB")]
        public double MeanScore { get; set; }

        [XmlElement("kcDuongGan_m")]
        public double DistanceToRoadMeters { get; set; }

        [XmlElement("doDocTB")]
        public double MeanSlopeDegrees { get; set; }

        [XmlElement("soNhaPV")]
        public long HouseholdsServed { get; set; }

        [XmlElement("danSoPV")]
        public double PopulationServed { get; set; }

        [XmlElement("soNhaNgapPV")]
        public long FloodedHouseholdsServed { get; set; }

        [XmlElement("tamX")]
        public double CentroidX { get; set; }

        [XmlElement("tamY")]
        public double CentroidY { get; set; }

        [XmlElement("duocChon")]
        public bool IsSelected { get; set; }
    }

    public sealed class SuitabilityXmlDto
    {
        [XmlElement("tenLopS")]
        public string ScoreRasterName { get; set; }

        [XmlElement("duongDanS")]
        public string ScoreRasterPath { get; set; }

        [XmlElement("tenLopMuc")]
        public string LevelRasterName { get; set; }

        [XmlElement("duongDanMuc")]
        public string LevelRasterPath { get; set; }

        [XmlElement("thangDiem")]
        public string ScaleCode { get; set; }

        [XmlArray("nguongMuc")]
        [XmlArrayItem("GiaTri")]
        public List<double> LevelThresholds { get; set; } = new List<double>();

        [XmlElement("diemMin")]
        public double ScoreMin { get; set; }

        [XmlElement("diemMax")]
        public double ScoreMax { get; set; }

        [XmlElement("soOTaiChuanHoaTrongSo")]
        public long ReweightedCellCount { get; set; }

        [XmlElement("thoiGianTinh")]
        public string ComputedAt { get; set; }

        [XmlArray("dsThongKe")]
        [XmlArrayItem("Muc")]
        public List<LevelStatXmlDto> LevelStats { get; set; } = new List<LevelStatXmlDto>();
    }

    public sealed class LevelStatXmlDto
    {
        [XmlElement("maMuc")]
        public int LevelCode { get; set; }

        [XmlElement("tenMuc")]
        public string LevelName { get; set; }

        [XmlElement("mauHex")]
        public string ColorHex { get; set; }

        [XmlElement("soO")]
        public long CellCount { get; set; }

        [XmlElement("dienTich_ha")]
        public double AreaHectares { get; set; }

        [XmlElement("tyLe")]
        public double Percent { get; set; }
    }

    public sealed class EnvironmentXmlDto
    {
        [XmlElement("lopPhamVi")]
        public string ExtentLayer { get; set; }

        [XmlElement("lopMatNa")]
        public string MaskLayer { get; set; }

        [XmlElement("lopCanLuoi")]
        public string SnapRasterLayer { get; set; }

        [XmlElement("kichThuocO_m")]
        public double CellSizeMeters { get; set; }

        [XmlElement("heToaDo")]
        public string CoordinateSystemCode { get; set; }

        [XmlElement("tenHeToaDo")]
        public string CoordinateSystemName { get; set; }

        [XmlElement("thuMucKetQua")]
        public string OutputFolder { get; set; }
    }

    public sealed class ParametersXmlDto
    {
        [XmlElement("banKinhPhucVu_m")]
        public double ServiceRadiusMeters { get; set; }

        [XmlElement("dienTichToiThieu_m2")]
        public double MinAreaSquareMeters { get; set; }

        [XmlElement("khoangDemAnToan_m")]
        public double FloodSafetyBufferMeters { get; set; }
    }

    public sealed class CriterionXmlDto
    {
        [XmlElement("ma")]
        public string Code { get; set; }

        [XmlElement("ten")]
        public string Name { get; set; }

        [XmlElement("loai")]
        public string Type { get; set; }

        [XmlElement("lopNguon")]
        public string SourceLayer { get; set; }

        [XmlElement("boLoc")]
        public string FilterClause { get; set; }

        [XmlElement("truongGiaTri")]
        public string ValueField { get; set; }

        [XmlElement("chieuTacDong")]
        public string Direction { get; set; }

        [XmlElement("phuongPhapChuanHoa")]
        public string Standardization { get; set; }

        [XmlArray("bangNguong")]
        [XmlArrayItem("Khoang")]
        public List<ThresholdXmlDto> Thresholds { get; set; } = new List<ThresholdXmlDto>();

        [XmlArray("bangGiaTriRoiRac")]
        [XmlArrayItem("Muc")]
        public List<DiscreteValueXmlDto> DiscreteMappings { get; set; } = new List<DiscreteValueXmlDto>();

        [XmlElement("trongSo", IsNullable = true)]
        public double? Weight { get; set; }

        [XmlElement("tenLopRaster")]
        public string RasterLayerName { get; set; }

        [XmlElement("duongDanRaster")]
        public string RasterLayerPath { get; set; }

        [XmlElement("tenLopChuanHoa")]
        public string StandardizedRasterName { get; set; }

        [XmlElement("duongDanChuanHoa")]
        public string StandardizedRasterPath { get; set; }

        [XmlElement("thangDiemChuanHoa")]
        public string StandardizedScale { get; set; }
    }

    public sealed class DiscreteValueXmlDto
    {
        [XmlElement("giaTri")]
        public double Value { get; set; }

        [XmlElement("nhan")]
        public string Label { get; set; }

        [XmlElement("diem")]
        public int Score { get; set; }
    }

    public sealed class ThresholdXmlDto
    {
        [XmlElement("tuGiaTri")]
        public double FromValue { get; set; }

        [XmlElement("denGiaTri", IsNullable = true)]
        public double? ToValue { get; set; }

        [XmlElement("diem")]
        public int Score { get; set; }
    }

    public sealed class AhpXmlDto
    {
        [XmlElement("cachNhap")]
        public string InputMethod { get; set; }

        [XmlArray("maTieuChi")]
        [XmlArrayItem("Ma")]
        public List<string> FactorCodes { get; set; } = new List<string>();

        [XmlArray("maTran")]
        [XmlArrayItem("Hang")]
        public List<MatrixRowXmlDto> MatrixRows { get; set; }

        [XmlArray("trongSo")]
        [XmlArrayItem("GiaTri")]
        public List<double> Weights { get; set; } = new List<double>();

        [XmlElement("lambdaMax", IsNullable = true)]
        public double? LambdaMax { get; set; }

        [XmlElement("CI", IsNullable = true)]
        public double? CI { get; set; }

        [XmlElement("CR", IsNullable = true)]
        public double? CR { get; set; }

        [XmlElement("chuaNhatQuan")]
        public bool IsInconsistent { get; set; }
    }

    public sealed class MatrixRowXmlDto
    {
        [XmlElement("GiaTri")]
        public List<double> Values { get; set; } = new List<double>();
    }

    #endregion

    /// <summary>Serializer định dạng JSON đúng khóa cấu trúc SRS Bảng 2.21.</summary>
    public sealed class JsonScenarioSerializer : IScenarioSerializer
    {
        public string Serialize(Scenario scenario)
        {
            if (scenario == null) throw new ArgumentNullException(nameof(scenario));

            var root = ScenarioService.ToDictionary(scenario);
            var js = new JavaScriptSerializer { MaxJsonLength = int.MaxValue };
            string compact = js.Serialize(root);
            return ScenarioService.FormatJson(compact);
        }

        public Scenario Deserialize(string content)
        {
            if (string.IsNullOrWhiteSpace(content))
            {
                throw new InvalidDataException("Nội dung tệp JSON rỗng.");
            }

            object raw;
            try
            {
                var js = new JavaScriptSerializer { MaxJsonLength = int.MaxValue };
                raw = js.DeserializeObject(content);
            }
            catch (Exception ex)
            {
                throw new InvalidDataException("Tệp JSON sai cú pháp: " + ex.Message, ex);
            }

            var root = raw as Dictionary<string, object>;
            if (root == null)
            {
                throw new InvalidDataException("Cấu trúc tệp JSON không hợp lệ (gốc phải là một đối tượng).");
            }

            return ScenarioService.FromDictionary(root);
        }
    }

    /// <summary>Serializer định dạng XML UTF-8.</summary>
    public sealed class XmlScenarioSerializer : IScenarioSerializer
    {
        public string Serialize(Scenario scenario)
        {
            if (scenario == null) throw new ArgumentNullException(nameof(scenario));

            ScenarioXmlDto dto = ScenarioService.ToXmlDto(scenario);
            var serializer = new XmlSerializer(typeof(ScenarioXmlDto));
            var sb = new StringBuilder();
            var settings = new XmlWriterSettings
            {
                Indent = true,
                IndentChars = "  ",
                Encoding = new UTF8Encoding(false),
                OmitXmlDeclaration = false
            };

            using (var writer = new Utf8StringWriter(sb))
            using (XmlWriter xmlWriter = XmlWriter.Create(writer, settings))
            {
                serializer.Serialize(xmlWriter, dto);
            }

            return sb.ToString();
        }

        public Scenario Deserialize(string content)
        {
            if (string.IsNullOrWhiteSpace(content))
            {
                throw new InvalidDataException("Nội dung tệp XML rỗng.");
            }

            ScenarioXmlDto dto;
            try
            {
                var serializer = new XmlSerializer(typeof(ScenarioXmlDto));
                using (var reader = new StringReader(content))
                {
                    dto = serializer.Deserialize(reader) as ScenarioXmlDto;
                }
            }
            catch (Exception ex)
            {
                throw new InvalidDataException("Tệp XML sai cấu trúc: " + ex.Message, ex);
            }

            if (dto == null)
            {
                throw new InvalidDataException("Không thể đọc dữ liệu kịch bản từ tệp XML.");
            }

            return ScenarioService.FromXmlDto(dto);
        }

        private sealed class Utf8StringWriter : StringWriter
        {
            public Utf8StringWriter(StringBuilder sb) : base(sb) { }
            public override Encoding Encoding { get { return new UTF8Encoding(false); } }
        }
    }

    /// <summary>
    /// Dịch vụ lưu, mở và kiểm tra tệp kịch bản JSON/XML (UC11.3 / RQ-01).
    /// Kiểm tra lớp nguồn đối chiếu trực tiếp với các lớp đang nạp trên bản đồ (IMap), không truy cập file geodatabase.
    /// </summary>
    public static class ScenarioService
    {
        private static readonly CultureInfo ViCulture = CultureInfo.GetCultureInfo("vi-VN");

        public static IScenarioSerializer GetSerializer(string filePath)
        {
            string ext = Path.GetExtension(filePath ?? string.Empty).ToLowerInvariant();
            if (ext == ".json") return new JsonScenarioSerializer();
            if (ext == ".xml") return new XmlScenarioSerializer();
            throw new NotSupportedException("Chỉ hỗ trợ tệp kịch bản định dạng JSON (.json) hoặc XML (.xml).");
        }

        public static void Save(Scenario scenario, string filePath)
        {
            if (scenario == null) throw new ArgumentNullException(nameof(scenario));
            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException("Vui lòng nhập đường dẫn tệp lưu kịch bản.", nameof(filePath));
            }

            string fullPath = Path.GetFullPath(filePath.Trim());
            IScenarioSerializer serializer = GetSerializer(fullPath);

            scenario.SavedAt = DateTime.Now;
            string payload = serializer.Serialize(scenario);

            string folder = Path.GetDirectoryName(fullPath);
            if (!string.IsNullOrEmpty(folder) && !Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
            }

            File.WriteAllText(fullPath, payload, new UTF8Encoding(false));
        }

        public static ScenarioLoadResult Load(string filePath, IMap map)
        {
            var result = new ScenarioLoadResult
            {
                FilePath = filePath != null ? filePath.Trim() : string.Empty
            };

            if (string.IsNullOrWhiteSpace(result.FilePath))
            {
                result.ErrorMessage = "Vui lòng chọn tệp kịch bản.";
                return result;
            }

            if (!File.Exists(result.FilePath))
            {
                result.ErrorMessage = "Không tìm thấy tệp kịch bản:\n" + result.FilePath;
                result.Issues.Add(new ScenarioIssue
                {
                    Code = "Tệp",
                    Layer = Path.GetFileName(result.FilePath),
                    Message = "Tệp kịch bản không tồn tại."
                });
                return result;
            }

            IScenarioSerializer serializer;
            try
            {
                serializer = GetSerializer(result.FilePath);
            }
            catch (Exception ex)
            {
                result.ErrorMessage = ex.Message;
                result.Issues.Add(new ScenarioIssue
                {
                    Code = "Tệp",
                    Layer = Path.GetFileName(result.FilePath),
                    Message = ex.Message
                });
                return result;
            }

            Scenario scenario;
            try
            {
                string content = File.ReadAllText(result.FilePath, Encoding.UTF8);
                scenario = serializer.Deserialize(content);
            }
            catch (Exception ex)
            {
                result.ErrorMessage = ex.Message;
                result.Issues.Add(new ScenarioIssue
                {
                    Code = "Tệp",
                    Layer = Path.GetFileName(result.FilePath),
                    Message = ex.Message
                });
                return result;
            }

            result.ParsedSuccessfully = true;
            result.Scenario = scenario;

            ValidateLoadedScenario(scenario, map, result.Issues);
            return result;
        }

        public static void ValidateLoadedScenario(Scenario scenario, IMap map, List<ScenarioIssue> issues)
        {
            if (scenario == null || issues == null) return;

            var availableLayers = new HashSet<string>(
                AnalysisSession.GetMapLayers(map).Select(l => l.Name),
                StringComparer.OrdinalIgnoreCase);

            var seenCodes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            if (scenario.Criteria == null)
            {
                scenario.Criteria = new List<Criterion>();
            }

            foreach (Criterion criterion in scenario.Criteria)
            {
                string code = (criterion.Code ?? string.Empty).Trim();
                string displayCode = string.IsNullOrEmpty(code) ? "(trống)" : code;
                string layer = (criterion.SourceLayer ?? string.Empty).Trim();

                if (string.IsNullOrEmpty(code))
                {
                    issues.Add(new ScenarioIssue
                    {
                        Code = displayCode,
                        Layer = layer,
                        Message = "Thiếu mã tiêu chí."
                    });
                }
                else if (!seenCodes.Add(code))
                {
                    issues.Add(new ScenarioIssue
                    {
                        Code = displayCode,
                        Layer = layer,
                        Message = "Mã tiêu chí bị trùng trong kịch bản."
                    });
                }

                if (string.IsNullOrWhiteSpace(criterion.Name))
                {
                    issues.Add(new ScenarioIssue
                    {
                        Code = displayCode,
                        Layer = layer,
                        Message = "Thiếu tên tiêu chí."
                    });
                }

                if (string.IsNullOrEmpty(layer))
                {
                    issues.Add(new ScenarioIssue
                    {
                        Code = displayCode,
                        Layer = "(trống)",
                        Message = "Thiếu tên lớp nguồn."
                    });
                }
                else if (!availableLayers.Contains(layer))
                {
                    issues.Add(new ScenarioIssue
                    {
                        Code = displayCode,
                        Layer = layer,
                        Message = "Lớp nguồn không có trên bản đồ"
                    });
                }

                if (criterion.Type != CriterionType.RangBuoc &&
                    criterion.Standardization == StandardizationMethod.BangGiaTriRoiRac)
                {
                    if (string.IsNullOrWhiteSpace(criterion.ValueField))
                    {
                        issues.Add(new ScenarioIssue
                        {
                            Code = displayCode,
                            Layer = layer,
                            Message = "Thiếu trường mã giá trị rời rạc (truongGiaTri)."
                        });
                    }

                    var discreteRows = (criterion.DiscreteMappings ?? new List<DiscreteValueMapping>())
                        .Select((d, idx) => new DiscreteRowInput
                        {
                            RowIndex = idx,
                            ValueText = d.Value.ToString(CultureInfo.InvariantCulture),
                            LabelText = d.Label ?? string.Empty,
                            ScoreText = d.Score.ToString(CultureInfo.InvariantCulture)
                        })
                        .ToList();

                    CriteriaValidationResult discreteCheck =
                        CriteriaValidationService.ValidateDiscreteMappings(discreteRows, criterion.Type);
                    if (!discreteCheck.IsValid)
                    {
                        issues.Add(new ScenarioIssue
                        {
                            Code = displayCode,
                            Layer = layer,
                            Message = "Bảng giá trị rời rạc không hợp lệ: " + discreteCheck.ErrorMessage
                        });
                    }
                    continue;
                }

                bool requiresThresholds =
                    criterion.Type == CriterionType.RangBuoc ||
                    criterion.Standardization == StandardizationMethod.PhanLoaiLai;

                if (requiresThresholds)
                {
                    var rows = (criterion.Thresholds ?? new List<ThresholdRange>())
                        .Select((t, idx) => new ThresholdRowInput
                        {
                            RowIndex = idx,
                            FromText = t.FromValue.ToString(CultureInfo.InvariantCulture),
                            ToText = t.ToValue.HasValue ? t.ToValue.Value.ToString(CultureInfo.InvariantCulture) : "∞",
                            ScoreText = t.Score.ToString(CultureInfo.InvariantCulture)
                        })
                        .ToList();

                    CriteriaValidationResult thresholdCheck =
                        CriteriaValidationService.ValidateThresholds(rows, criterion.Type);
                    if (!thresholdCheck.IsValid)
                    {
                        issues.Add(new ScenarioIssue
                        {
                            Code = displayCode,
                            Layer = layer,
                            Message = "Bảng ngưỡng không hợp lệ: " + thresholdCheck.ErrorMessage
                        });
                    }
                }
            }

            if (scenario.Environment != null)
            {
                CheckEnvironmentLayer(scenario.Environment.ExtentLayer, "Lớp phạm vi (Extent)", availableLayers, issues);
                CheckEnvironmentLayer(scenario.Environment.MaskLayer, "Lớp mặt nạ (Mask)", availableLayers, issues);
                CheckEnvironmentLayer(scenario.Environment.SnapRasterLayer, "Raster căn lưới (Snap)", availableLayers, issues);
            }
        }

        private static void CheckEnvironmentLayer(
            string layerName,
            string label,
            HashSet<string> availableLayers,
            List<ScenarioIssue> issues)
        {
            if (string.IsNullOrWhiteSpace(layerName)) return;
            if (string.Equals(layerName, AnalysisEnvironmentService.NoMaskLabel, StringComparison.OrdinalIgnoreCase)) return;
            if (string.Equals(layerName, AnalysisEnvironmentService.NoSnapRasterLabel, StringComparison.OrdinalIgnoreCase)) return;

            string trimmed = layerName.Trim();
            if (!availableLayers.Contains(trimmed))
            {
                issues.Add(new ScenarioIssue
                {
                    Code = "Môi trường",
                    Layer = trimmed,
                    Message = label + " không có trên bản đồ (sẽ cần chọn lại ở Môi trường phân tích).",
                    IsWarning = true
                });
            }
        }

        public static bool IsInconsistentAhp(Scenario scenario)
        {
            if (scenario == null || scenario.Ahp == null) return false;
            return !scenario.Ahp.IsConsistent();
        }

        public static string FormatWeightSummary(Scenario scenario, out bool isWarning)
        {
            isWarning = false;
            if (scenario == null)
            {
                return "Chưa có dữ liệu";
            }

            if (scenario.Ahp == null || scenario.NeedsWeightRecalc)
            {
                if (scenario.NeedsWeightRecalc)
                {
                    isWarning = true;
                    return "Cần tính lại trọng số (UC12)";
                }
                return "Chưa xác định trọng số";
            }

            if (string.Equals(scenario.Ahp.InputMethod, "TrucTiep", StringComparison.OrdinalIgnoreCase))
            {
                double sum = scenario.Ahp.Weights != null ? scenario.Ahp.Weights.Sum() : 0.0;
                if (scenario.Ahp.IsConsistent())
                {
                    return string.Format(ViCulture, "Nhập trực tiếp · Σw = {0:0.###} (hợp lệ)", sum);
                }
                isWarning = true;
                return string.Format(ViCulture, "Nhập trực tiếp · Σw = {0:0.###} (chưa hợp lệ)", sum);
            }

            if (scenario.Ahp.CR.HasValue)
            {
                double cr = scenario.Ahp.CR.Value;
                if (cr < 0.10)
                {
                    return string.Format(ViCulture, "Đã áp dụng · CR = {0:0.000} (nhất quán)", cr);
                }
                isWarning = true;
                return string.Format(ViCulture, "CR = {0:0.000} (chưa nhất quán – không dùng được ở UC13)", cr);
            }

            return "Chưa xác định trọng số";
        }

        public static string FormatCrShort(Scenario scenario, out bool isWarning)
        {
            isWarning = false;
            if (scenario == null || scenario.Ahp == null)
            {
                return "Chưa có";
            }

            if (string.Equals(scenario.Ahp.InputMethod, "TrucTiep", StringComparison.OrdinalIgnoreCase))
            {
                isWarning = !scenario.Ahp.IsConsistent();
                return "Trực tiếp";
            }

            if (!scenario.Ahp.CR.HasValue)
            {
                return "Chưa có";
            }

            double cr = scenario.Ahp.CR.Value;
            if (cr >= 0.10)
            {
                isWarning = true;
                return string.Format(ViCulture, "{0:0.000} (chưa nhất quán)", cr);
            }
            return string.Format(ViCulture, "{0:0.000}", cr);
        }

        #region Ánh xạ JSON (Dictionary<string, object>) theo SRS Bảng 2.21

        internal static Dictionary<string, object> ToDictionary(Scenario scenario)
        {
            AnalysisEnvironment env = scenario.Environment ?? AnalysisEnvironment.CreateDefault();
            AnalysisParameters param = scenario.Parameters ?? new AnalysisParameters();

            var criteriaList = new List<object>();
            foreach (Criterion c in scenario.Criteria ?? new List<Criterion>())
            {
                var thresholds = new List<object>();
                foreach (ThresholdRange t in c.Thresholds ?? new List<ThresholdRange>())
                {
                    thresholds.Add(new Dictionary<string, object>
                    {
                        { "tuGiaTri", t.FromValue },
                        { "denGiaTri", t.ToValue.HasValue ? (object)t.ToValue.Value : null },
                        { "diem", t.Score }
                    });
                }

                var discreteList = new List<object>();
                foreach (DiscreteValueMapping d in c.DiscreteMappings ?? new List<DiscreteValueMapping>())
                {
                    discreteList.Add(new Dictionary<string, object>
                    {
                        { "giaTri", d.Value },
                        { "nhan", d.Label ?? string.Empty },
                        { "diem", d.Score }
                    });
                }

                criteriaList.Add(new Dictionary<string, object>
                {
                    { "ma", c.Code ?? string.Empty },
                    { "ten", c.Name ?? string.Empty },
                    { "loai", c.Type == CriterionType.RangBuoc ? "RangBuoc" : "NhanTo" },
                    { "lopNguon", c.SourceLayer ?? string.Empty },
                    { "boLoc", c.FilterClause ?? string.Empty },
                    { "truongGiaTri", c.ValueField ?? string.Empty },
                    { "chieuTacDong", c.Direction == ImpactDirection.Loi ? "Loi" : "Hai" },
                    { "phuongPhapChuanHoa", FormatStandardization(c.Standardization) },
                    { "bangNguong", thresholds },
                    { "bangGiaTriRoiRac", discreteList },
                    { "trongSo", c.Weight.HasValue ? (object)c.Weight.Value : null },
                    { "tenLopRaster", string.IsNullOrEmpty(c.RasterLayerName) ? null : c.RasterLayerName },
                    { "duongDanRaster", string.IsNullOrEmpty(c.RasterLayerPath) ? null : c.RasterLayerPath },
                    { "tenLopChuanHoa", string.IsNullOrEmpty(c.StandardizedRasterName) ? null : c.StandardizedRasterName },
                    { "duongDanChuanHoa", string.IsNullOrEmpty(c.StandardizedRasterPath) ? null : c.StandardizedRasterPath },
                    { "thangDiemChuanHoa", string.IsNullOrEmpty(c.StandardizedScale) ? null : c.StandardizedScale }
                });
            }

            object ahpObject = null;
            if (scenario.Ahp != null)
            {
                object matrixObject = null;
                if (scenario.Ahp.PairwiseMatrix != null)
                {
                    var rows = new List<object>();
                    foreach (double[] row in scenario.Ahp.PairwiseMatrix)
                    {
                        rows.Add(row != null ? row.Cast<object>().ToList() : new List<object>());
                    }
                    matrixObject = rows;
                }

                ahpObject = new Dictionary<string, object>
                {
                    { "cachNhap", scenario.Ahp.InputMethod ?? "AHP" },
                    { "maTieuChi", (scenario.Ahp.FactorCodes ?? new List<string>()).Cast<object>().ToList() },
                    { "maTran", matrixObject },
                    { "trongSo", (scenario.Ahp.Weights ?? new List<double>()).Cast<object>().ToList() },
                    { "lambdaMax", scenario.Ahp.LambdaMax.HasValue ? (object)scenario.Ahp.LambdaMax.Value : null },
                    { "CI", scenario.Ahp.CI.HasValue ? (object)scenario.Ahp.CI.Value : null },
                    { "CR", scenario.Ahp.CR.HasValue ? (object)scenario.Ahp.CR.Value : null },
                    { "chuaNhatQuan", !scenario.Ahp.IsConsistent() }
                };
            }

            object suitabilityObject = null;
            if (scenario.Suitability != null)
            {
                var statsList = new List<object>();
                foreach (LevelStatistic st in scenario.Suitability.LevelStats ?? new List<LevelStatistic>())
                {
                    statsList.Add(new Dictionary<string, object>
                    {
                        { "maMuc", st.LevelCode },
                        { "tenMuc", st.LevelName ?? string.Empty },
                        { "mauHex", st.ColorHex ?? string.Empty },
                        { "soO", st.CellCount },
                        { "dienTich_ha", st.AreaHectares },
                        { "tyLe", st.Percent }
                    });
                }

                suitabilityObject = new Dictionary<string, object>
                {
                    { "tenLopS", scenario.Suitability.ScoreRasterName ?? string.Empty },
                    { "duongDanS", scenario.Suitability.ScoreRasterPath ?? string.Empty },
                    { "tenLopMuc", scenario.Suitability.LevelRasterName ?? string.Empty },
                    { "duongDanMuc", scenario.Suitability.LevelRasterPath ?? string.Empty },
                    { "thangDiem", scenario.Suitability.ScaleCode ?? "1-5" },
                    { "nguongMuc", (scenario.Suitability.LevelThresholds ?? new List<double>()).Cast<object>().ToList() },
                    { "diemMin", scenario.Suitability.ScoreMin },
                    { "diemMax", scenario.Suitability.ScoreMax },
                    { "soOTaiChuanHoaTrongSo", scenario.Suitability.ReweightedCellCount },
                    { "thoiGianTinh", scenario.Suitability.ComputedAt.HasValue ? scenario.Suitability.ComputedAt.Value.ToString("o", CultureInfo.InvariantCulture) : null },
                    { "dsThongKe", statsList }
                };
            }

            object optionSelectionObject = null;
            if (scenario.OptionSelection != null)
            {
                var optList = new List<object>();
                foreach (CandidateOption opt in scenario.OptionSelection.Options ?? new List<CandidateOption>())
                {
                    optList.Add(new Dictionary<string, object>
                    {
                        { "maPhuongAn", opt.OptionCode ?? string.Empty },
                        { "maNgan", opt.ShortCode ?? string.Empty },
                        { "maKichBan", opt.ScenarioCode ?? string.Empty },
                        { "xepHang", opt.Rank },
                        { "dienTich_m2", opt.AreaSquareMeters },
                        { "dienTich_ha", opt.AreaHectares },
                        { "diemThichNghiTB", opt.MeanScore },
                        { "kcDuongGan_m", opt.DistanceToRoadMeters },
                        { "doDocTB", opt.MeanSlopeDegrees },
                        { "soNhaPV", opt.HouseholdsServed },
                        { "danSoPV", opt.PopulationServed },
                        { "soNhaNgapPV", opt.FloodedHouseholdsServed },
                        { "tamX", opt.CentroidX },
                        { "tamY", opt.CentroidY },
                        { "duocChon", opt.IsSelected }
                    });
                }

                optionSelectionObject = new Dictionary<string, object>
                {
                    { "tenLop", scenario.OptionSelection.FeatureClassName ?? "VungUngVien" },
                    { "duongDanLop", scenario.OptionSelection.FeatureClassPath ?? string.Empty },
                    { "dungMucRatPhuHop", scenario.OptionSelection.UseVerySuitableLevel },
                    { "nguongS", scenario.OptionSelection.ScoreThreshold },
                    { "dienTichToiThieu_m2", scenario.OptionSelection.MinAreaSquareMeters },
                    { "soPhuongAnYeuCau", scenario.OptionSelection.RequestedCount },
                    { "banKinhPhucVu_m", scenario.OptionSelection.ServiceRadiusMeters },
                    { "tongSoVungDat", scenario.OptionSelection.TotalQualifiedCount },
                    { "thoiGianTinh", scenario.OptionSelection.ComputedAt.HasValue ? scenario.OptionSelection.ComputedAt.Value.ToString("o", CultureInfo.InvariantCulture) : null },
                    { "dsPhuongAn", optList }
                };
            }

            return new Dictionary<string, object>
            {
                { "maKichBan", scenario.Code ?? string.Empty },
                { "tenKichBan", scenario.Name ?? string.Empty },
                { "trangThai", scenario.Status.ToString() },
                { "canTinhLaiTrongSo", scenario.NeedsWeightRecalc },
                { "ngayLuu", scenario.SavedAt.HasValue ? scenario.SavedAt.Value.ToString("o", CultureInfo.InvariantCulture) : null },
                { "tenLopRangBuocTongHop", string.IsNullOrEmpty(scenario.CompositeConstraintRasterName) ? null : scenario.CompositeConstraintRasterName },
                { "duongDanRangBuocTongHop", string.IsNullOrEmpty(scenario.CompositeConstraintRasterPath) ? null : scenario.CompositeConstraintRasterPath },
                {
                    "moiTruong", new Dictionary<string, object>
                    {
                        { "lopPhamVi", env.ExtentLayer ?? string.Empty },
                        { "lopMatNa", env.MaskLayer ?? string.Empty },
                        { "lopCanLuoi", env.SnapRasterLayer ?? string.Empty },
                        { "kichThuocO_m", env.CellSizeMeters },
                        { "heToaDo", env.CoordinateSystemCode ?? string.Empty },
                        { "tenHeToaDo", env.CoordinateSystemName ?? string.Empty },
                        { "thuMucKetQua", env.OutputFolder ?? string.Empty }
                    }
                },
                {
                    "thamSo", new Dictionary<string, object>
                    {
                        { "banKinhPhucVu_m", param.ServiceRadiusMeters },
                        { "dienTichToiThieu_m2", param.MinAreaSquareMeters },
                        { "khoangDemAnToan_m", param.FloodSafetyBufferMeters }
                    }
                },
                { "tieuChi", criteriaList },
                { "ahp", ahpObject },
                { "ketQuaThichNghi", suitabilityObject },
                { "ketQuaPhuongAn", optionSelectionObject },
                {
                    "phamViPhucVu",
                    (scenario.ServiceAreas ?? new List<ServiceAreaResult>())
                        .Select(sa => new Dictionary<string, object>
                        {
                            { "maPhuongAn", sa.OptionCode ?? string.Empty },
                            { "phuongPhap", sa.MethodCode ?? "VungDem" },
                            { "tenPhuongPhap", sa.MethodDisplay ?? string.Empty },
                            { "banKinh_m", sa.RadiusMeters },
                            { "dienTichPA_km2", sa.OptionAreaKm2 },
                            { "dienTichPA_ha", sa.OptionAreaHa },
                            { "dienTichHienCo_km2", sa.ExistingAreaKm2 },
                            { "dienTichHienCo_ha", sa.ExistingAreaHa },
                            { "dienTichTangThem_km2", sa.AddedAreaKm2 },
                            { "dienTichTangThem_ha", sa.AddedAreaHa },
                            { "phanTramTangThem", sa.AddedAreaPercent },
                            { "soNhaPA", sa.OptionHouseholds },
                            { "danSoPA", sa.OptionPopulation },
                            { "soNhaNgapPA", sa.OptionFloodedHouseholds },
                            { "soNhaHienCo", sa.ExistingHouseholds },
                            { "danSoHienCo", sa.ExistingPopulation },
                            { "soNhaNgapHienCo", sa.ExistingFloodedHouseholds },
                            { "soNhaTangThem", sa.AddedHouseholds },
                            { "danSoTangThem", sa.AddedPopulation },
                            { "soNhaNgapTangThem", sa.AddedFloodedHouseholds },
                            { "duongDanLop", sa.FeatureClassPath ?? string.Empty },
                            { "thoiGianTinh", sa.ComputedAt.HasValue ? sa.ComputedAt.Value.ToString("o", CultureInfo.InvariantCulture) : null }
                        })
                        .ToList()
                }
            };
        }

        internal static Scenario FromDictionary(Dictionary<string, object> root)
        {
            if (!root.ContainsKey("maKichBan") && !root.ContainsKey("tieuChi"))
            {
                throw new InvalidDataException("Tệp JSON thiếu trường cấu trúc kịch bản ('maKichBan' / 'tieuChi').");
            }

            var scenario = new Scenario
            {
                Code = ReadString(root, "maKichBan"),
                Name = ReadString(root, "tenKichBan"),
                NeedsWeightRecalc = ReadBool(root, "canTinhLaiTrongSo", false),
                CompositeConstraintRasterName = ReadString(root, "tenLopRangBuocTongHop"),
                CompositeConstraintRasterPath = ReadString(root, "duongDanRangBuocTongHop")
            };

            string statusText = ReadString(root, "trangThai");
            ScenarioStatus parsedStatus;
            if (!string.IsNullOrEmpty(statusText) && Enum.TryParse(statusText, true, out parsedStatus))
            {
                scenario.Status = parsedStatus;
            }

            string savedAtText = ReadString(root, "ngayLuu");
            DateTime parsedDate;
            if (!string.IsNullOrEmpty(savedAtText) &&
                DateTime.TryParse(savedAtText, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out parsedDate))
            {
                scenario.SavedAt = parsedDate;
            }

            Dictionary<string, object> envDict = ReadDict(root, "moiTruong");
            if (envDict != null)
            {
                scenario.Environment = new AnalysisEnvironment
                {
                    ExtentLayer = ReadString(envDict, "lopPhamVi", "RanhGioiNghienCuu"),
                    MaskLayer = ReadString(envDict, "lopMatNa", string.Empty),
                    SnapRasterLayer = ReadString(envDict, "lopCanLuoi", string.Empty),
                    CellSizeMeters = ReadDouble(envDict, "kichThuocO_m", 30.0),
                    CoordinateSystemCode = ReadString(envDict, "heToaDo", "EPSG:3405"),
                    CoordinateSystemName = ReadString(envDict, "tenHeToaDo", "VN-2000 / UTM 48N (EPSG:3405)"),
                    OutputFolder = ReadString(envDict, "thuMucKetQua", string.Empty)
                };
            }

            Dictionary<string, object> paramDict = ReadDict(root, "thamSo");
            if (paramDict != null)
            {
                scenario.Parameters = new AnalysisParameters
                {
                    ServiceRadiusMeters = ReadDouble(paramDict, "banKinhPhucVu_m", 2000.0),
                    MinAreaSquareMeters = ReadDouble(paramDict, "dienTichToiThieu_m2", 5000.0),
                    FloodSafetyBufferMeters = ReadDouble(paramDict, "khoangDemAnToan_m", 0.0)
                };
            }

            object rawCriteria;
            if (root.TryGetValue("tieuChi", out rawCriteria) && rawCriteria != null)
            {
                var list = rawCriteria as IList;
                if (list == null)
                {
                    throw new InvalidDataException("Trường 'tieuChi' phải là một mảng danh sách tiêu chí.");
                }

                scenario.Criteria = new List<Criterion>();
                foreach (object item in list)
                {
                    var cDict = item as Dictionary<string, object>;
                    if (cDict == null)
                    {
                        throw new InvalidDataException("Một phần tử trong 'tieuChi' không đúng định dạng đối tượng.");
                    }

                    string loaiText = ReadString(cDict, "loai");
                    string chieuText = ReadString(cDict, "chieuTacDong");
                    string ppText = ReadString(cDict, "phuongPhapChuanHoa");

                    var criterion = new Criterion
                    {
                        Code = ReadString(cDict, "ma"),
                        Name = ReadString(cDict, "ten"),
                        SourceLayer = ReadString(cDict, "lopNguon"),
                        FilterClause = ReadString(cDict, "boLoc"),
                        ValueField = ReadString(cDict, "truongGiaTri"),
                        Type = ParseCriterionType(loaiText),
                        Direction = ParseImpactDirection(chieuText),
                        Standardization = ParseStandardization(ppText),
                        Weight = ReadNullableDouble(cDict, "trongSo"),
                        RasterLayerName = ReadString(cDict, "tenLopRaster"),
                        RasterLayerPath = ReadString(cDict, "duongDanRaster"),
                        StandardizedRasterName = ReadString(cDict, "tenLopChuanHoa"),
                        StandardizedRasterPath = ReadString(cDict, "duongDanChuanHoa"),
                        StandardizedScale = ReadString(cDict, "thangDiemChuanHoa"),
                        Thresholds = new List<ThresholdRange>(),
                        DiscreteMappings = new List<DiscreteValueMapping>()
                    };

                    object rawThresholds;
                    if (cDict.TryGetValue("bangNguong", out rawThresholds) && rawThresholds != null)
                    {
                        var tList = rawThresholds as IList;
                        if (tList == null)
                        {
                            throw new InvalidDataException("Trường 'bangNguong' của tiêu chí '" + criterion.Code + "' phải là một mảng.");
                        }

                        foreach (object tItem in tList)
                        {
                            var tDict = tItem as Dictionary<string, object>;
                            if (tDict == null)
                            {
                                throw new InvalidDataException("Một dòng trong 'bangNguong' của tiêu chí '" + criterion.Code + "' không hợp lệ.");
                            }

                            criterion.Thresholds.Add(new ThresholdRange
                            {
                                FromValue = ReadDouble(tDict, "tuGiaTri", 0.0),
                                ToValue = ReadNullableDouble(tDict, "denGiaTri"),
                                Score = ReadInt(tDict, "diem", 0)
                            });
                        }
                    }

                    object rawDiscrete;
                    if (cDict.TryGetValue("bangGiaTriRoiRac", out rawDiscrete) && rawDiscrete != null)
                    {
                        var dList = rawDiscrete as IList;
                        if (dList == null)
                        {
                            throw new InvalidDataException("Trường 'bangGiaTriRoiRac' của tiêu chí '" + criterion.Code + "' phải là một mảng.");
                        }

                        foreach (object dItem in dList)
                        {
                            var dDict = dItem as Dictionary<string, object>;
                            if (dDict == null)
                            {
                                throw new InvalidDataException("Một dòng trong 'bangGiaTriRoiRac' của tiêu chí '" + criterion.Code + "' không hợp lệ.");
                            }

                            criterion.DiscreteMappings.Add(new DiscreteValueMapping
                            {
                                Value = ReadDouble(dDict, "giaTri", 0.0),
                                Label = ReadString(dDict, "nhan"),
                                Score = ReadInt(dDict, "diem", 0)
                            });
                        }
                    }

                    scenario.Criteria.Add(criterion);
                }
            }

            Dictionary<string, object> ahpDict = ReadDict(root, "ahp");
            if (ahpDict != null)
            {
                var ahp = new AhpResult
                {
                    InputMethod = ReadString(ahpDict, "cachNhap", "AHP"),
                    FactorCodes = ReadStringList(ahpDict, "maTieuChi"),
                    Weights = ReadDoubleList(ahpDict, "trongSo"),
                    LambdaMax = ReadNullableDouble(ahpDict, "lambdaMax"),
                    CI = ReadNullableDouble(ahpDict, "CI"),
                    CR = ReadNullableDouble(ahpDict, "CR"),
                    PairwiseMatrix = ReadMatrix(ahpDict, "maTran")
                };
                scenario.Ahp = ahp;
            }

            Dictionary<string, object> suitDict = ReadDict(root, "ketQuaThichNghi");
            if (suitDict != null)
            {
                var suit = new SuitabilityResult
                {
                    ScoreRasterName = ReadString(suitDict, "tenLopS"),
                    ScoreRasterPath = ReadString(suitDict, "duongDanS"),
                    LevelRasterName = ReadString(suitDict, "tenLopMuc"),
                    LevelRasterPath = ReadString(suitDict, "duongDanMuc"),
                    ScaleCode = ReadString(suitDict, "thangDiem", "1-5"),
                    LevelThresholds = ReadDoubleList(suitDict, "nguongMuc"),
                    ScoreMin = ReadDouble(suitDict, "diemMin", 0.0),
                    ScoreMax = ReadDouble(suitDict, "diemMax", 0.0),
                    ReweightedCellCount = (long)ReadDouble(suitDict, "soOTaiChuanHoaTrongSo", 0.0),
                    LevelStats = new List<LevelStatistic>()
                };

                string compText = ReadString(suitDict, "thoiGianTinh");
                DateTime compDate;
                if (!string.IsNullOrEmpty(compText) &&
                    DateTime.TryParse(compText, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out compDate))
                {
                    suit.ComputedAt = compDate;
                }

                object rawStats;
                if (suitDict.TryGetValue("dsThongKe", out rawStats) && rawStats is IList)
                {
                    foreach (object item in (IList)rawStats)
                    {
                        var stDict = item as Dictionary<string, object>;
                        if (stDict == null) continue;
                        suit.LevelStats.Add(new LevelStatistic
                        {
                            LevelCode = ReadInt(stDict, "maMuc", 0),
                            LevelName = ReadString(stDict, "tenMuc"),
                            ColorHex = ReadString(stDict, "mauHex"),
                            CellCount = (long)ReadDouble(stDict, "soO", 0.0),
                            AreaHectares = ReadDouble(stDict, "dienTich_ha", 0.0),
                            Percent = ReadDouble(stDict, "tyLe", 0.0)
                        });
                    }
                }

                scenario.Suitability = suit;
            }

            Dictionary<string, object> optSelDict = ReadDict(root, "ketQuaPhuongAn");
            if (optSelDict != null)
            {
                var optSel = new OptionSelectionResult
                {
                    FeatureClassName = ReadString(optSelDict, "tenLop", "VungUngVien"),
                    FeatureClassPath = ReadString(optSelDict, "duongDanLop"),
                    UseVerySuitableLevel = ReadBool(optSelDict, "dungMucRatPhuHop", true),
                    ScoreThreshold = ReadDouble(optSelDict, "nguongS", 4.0),
                    MinAreaSquareMeters = ReadDouble(optSelDict, "dienTichToiThieu_m2", 5000.0),
                    RequestedCount = ReadInt(optSelDict, "soPhuongAnYeuCau", 5),
                    ServiceRadiusMeters = ReadDouble(optSelDict, "banKinhPhucVu_m", 2000.0),
                    TotalQualifiedCount = ReadInt(optSelDict, "tongSoVungDat", 0),
                    Options = new List<CandidateOption>()
                };

                string optCompText = ReadString(optSelDict, "thoiGianTinh");
                DateTime optCompDate;
                if (!string.IsNullOrEmpty(optCompText) &&
                    DateTime.TryParse(optCompText, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out optCompDate))
                {
                    optSel.ComputedAt = optCompDate;
                }

                object rawOpts;
                if (optSelDict.TryGetValue("dsPhuongAn", out rawOpts) && rawOpts is IList)
                {
                    foreach (object item in (IList)rawOpts)
                    {
                        var od = item as Dictionary<string, object>;
                        if (od == null) continue;
                        optSel.Options.Add(new CandidateOption
                        {
                            OptionCode = ReadString(od, "maPhuongAn"),
                            ShortCode = ReadString(od, "maNgan"),
                            ScenarioCode = ReadString(od, "maKichBan"),
                            Rank = ReadInt(od, "xepHang", 0),
                            AreaSquareMeters = ReadDouble(od, "dienTich_m2", 0.0),
                            AreaHectares = ReadDouble(od, "dienTich_ha", 0.0),
                            MeanScore = ReadDouble(od, "diemThichNghiTB", 0.0),
                            DistanceToRoadMeters = ReadDouble(od, "kcDuongGan_m", 0.0),
                            MeanSlopeDegrees = ReadDouble(od, "doDocTB", 0.0),
                            HouseholdsServed = (long)ReadDouble(od, "soNhaPV", 0.0),
                            PopulationServed = ReadDouble(od, "danSoPV", 0.0),
                            FloodedHouseholdsServed = (long)ReadDouble(od, "soNhaNgapPV", 0.0),
                            CentroidX = ReadDouble(od, "tamX", 0.0),
                            CentroidY = ReadDouble(od, "tamY", 0.0),
                            IsSelected = ReadBool(od, "duocChon", false)
                        });
                    }
                }

                scenario.OptionSelection = optSel;
            }

            object rawSa;
            if (root.TryGetValue("phamViPhucVu", out rawSa) && rawSa is IList && ((IList)rawSa).Count > 0)
            {
                scenario.ServiceAreas = new List<ServiceAreaResult>();
                foreach (object item in (IList)rawSa)
                {
                    var sd = item as Dictionary<string, object>;
                    if (sd == null) continue;
                    DateTime saDate;
                    DateTime? parsedSaDate = null;
                    string saStr = ReadString(sd, "thoiGianTinh");
                    if (!string.IsNullOrEmpty(saStr) &&
                        DateTime.TryParse(saStr, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out saDate))
                    {
                        parsedSaDate = saDate;
                    }

                    scenario.ServiceAreas.Add(new ServiceAreaResult
                    {
                        OptionCode = ReadString(sd, "maPhuongAn"),
                        MethodCode = ReadString(sd, "phuongPhap") ?? "VungDem",
                        MethodDisplay = ReadString(sd, "tenPhuongPhap") ?? "Vùng đệm theo bán kính",
                        RadiusMeters = ReadDouble(sd, "banKinh_m", 2000.0),
                        OptionAreaKm2 = ReadDouble(sd, "dienTichPA_km2", 0.0),
                        OptionAreaHa = ReadDouble(sd, "dienTichPA_ha", 0.0),
                        ExistingAreaKm2 = ReadDouble(sd, "dienTichHienCo_km2", 0.0),
                        ExistingAreaHa = ReadDouble(sd, "dienTichHienCo_ha", 0.0),
                        AddedAreaKm2 = ReadDouble(sd, "dienTichTangThem_km2", 0.0),
                        AddedAreaHa = ReadDouble(sd, "dienTichTangThem_ha", 0.0),
                        AddedAreaPercent = ReadDouble(sd, "phanTramTangThem", 0.0),
                        OptionHouseholds = (long)ReadDouble(sd, "soNhaPA", 0.0),
                        OptionPopulation = ReadDouble(sd, "danSoPA", 0.0),
                        OptionFloodedHouseholds = (long)ReadDouble(sd, "soNhaNgapPA", 0.0),
                        ExistingHouseholds = (long)ReadDouble(sd, "soNhaHienCo", 0.0),
                        ExistingPopulation = ReadDouble(sd, "danSoHienCo", 0.0),
                        ExistingFloodedHouseholds = (long)ReadDouble(sd, "soNhaNgapHienCo", 0.0),
                        AddedHouseholds = (long)ReadDouble(sd, "soNhaTangThem", 0.0),
                        AddedPopulation = ReadDouble(sd, "danSoTangThem", 0.0),
                        AddedFloodedHouseholds = (long)ReadDouble(sd, "soNhaNgapTangThem", 0.0),
                        FeatureClassPath = ReadString(sd, "duongDanLop") ?? string.Empty,
                        ComputedAt = parsedSaDate
                    });
                }
            }

            return scenario;
        }

        #endregion

        #region Ánh xạ XML DTO

        internal static ScenarioXmlDto ToXmlDto(Scenario scenario)
        {
            AnalysisEnvironment env = scenario.Environment ?? AnalysisEnvironment.CreateDefault();
            AnalysisParameters param = scenario.Parameters ?? new AnalysisParameters();

            var dto = new ScenarioXmlDto
            {
                Code = scenario.Code ?? string.Empty,
                Name = scenario.Name ?? string.Empty,
                Status = scenario.Status.ToString(),
                NeedsWeightRecalc = scenario.NeedsWeightRecalc,
                SavedAt = scenario.SavedAt.HasValue ? scenario.SavedAt.Value.ToString("o", CultureInfo.InvariantCulture) : null,
                CompositeConstraintRasterName = string.IsNullOrEmpty(scenario.CompositeConstraintRasterName) ? null : scenario.CompositeConstraintRasterName,
                CompositeConstraintRasterPath = string.IsNullOrEmpty(scenario.CompositeConstraintRasterPath) ? null : scenario.CompositeConstraintRasterPath,
                Environment = new EnvironmentXmlDto
                {
                    ExtentLayer = env.ExtentLayer ?? string.Empty,
                    MaskLayer = env.MaskLayer ?? string.Empty,
                    SnapRasterLayer = env.SnapRasterLayer ?? string.Empty,
                    CellSizeMeters = env.CellSizeMeters,
                    CoordinateSystemCode = env.CoordinateSystemCode ?? string.Empty,
                    CoordinateSystemName = env.CoordinateSystemName ?? string.Empty,
                    OutputFolder = env.OutputFolder ?? string.Empty
                },
                Parameters = new ParametersXmlDto
                {
                    ServiceRadiusMeters = param.ServiceRadiusMeters,
                    MinAreaSquareMeters = param.MinAreaSquareMeters,
                    FloodSafetyBufferMeters = param.FloodSafetyBufferMeters
                },
                Criteria = (scenario.Criteria ?? new List<Criterion>())
                    .Select(c => new CriterionXmlDto
                    {
                        Code = c.Code ?? string.Empty,
                        Name = c.Name ?? string.Empty,
                        Type = c.Type == CriterionType.RangBuoc ? "RangBuoc" : "NhanTo",
                        SourceLayer = c.SourceLayer ?? string.Empty,
                        FilterClause = c.FilterClause ?? string.Empty,
                        ValueField = c.ValueField ?? string.Empty,
                        Direction = c.Direction == ImpactDirection.Loi ? "Loi" : "Hai",
                        Standardization = FormatStandardization(c.Standardization),
                        Weight = c.Weight,
                        RasterLayerName = string.IsNullOrEmpty(c.RasterLayerName) ? null : c.RasterLayerName,
                        RasterLayerPath = string.IsNullOrEmpty(c.RasterLayerPath) ? null : c.RasterLayerPath,
                        StandardizedRasterName = string.IsNullOrEmpty(c.StandardizedRasterName) ? null : c.StandardizedRasterName,
                        StandardizedRasterPath = string.IsNullOrEmpty(c.StandardizedRasterPath) ? null : c.StandardizedRasterPath,
                        StandardizedScale = string.IsNullOrEmpty(c.StandardizedScale) ? null : c.StandardizedScale,
                        Thresholds = (c.Thresholds ?? new List<ThresholdRange>())
                            .Select(t => new ThresholdXmlDto
                            {
                                FromValue = t.FromValue,
                                ToValue = t.ToValue,
                                Score = t.Score
                            })
                            .ToList(),
                        DiscreteMappings = (c.DiscreteMappings ?? new List<DiscreteValueMapping>())
                            .Select(d => new DiscreteValueXmlDto
                            {
                                Value = d.Value,
                                Label = d.Label ?? string.Empty,
                                Score = d.Score
                            })
                            .ToList()
                    })
                    .ToList()
            };

            if (scenario.Ahp != null)
            {
                dto.Ahp = new AhpXmlDto
                {
                    InputMethod = scenario.Ahp.InputMethod ?? "AHP",
                    FactorCodes = scenario.Ahp.FactorCodes ?? new List<string>(),
                    Weights = scenario.Ahp.Weights ?? new List<double>(),
                    LambdaMax = scenario.Ahp.LambdaMax,
                    CI = scenario.Ahp.CI,
                    CR = scenario.Ahp.CR,
                    IsInconsistent = !scenario.Ahp.IsConsistent(),
                    MatrixRows = scenario.Ahp.PairwiseMatrix == null
                        ? null
                        : scenario.Ahp.PairwiseMatrix
                            .Select(r => new MatrixRowXmlDto
                            {
                                Values = r != null ? r.ToList() : new List<double>()
                            })
                            .ToList()
                };
            }

            if (scenario.Suitability != null)
            {
                dto.Suitability = new SuitabilityXmlDto
                {
                    ScoreRasterName = scenario.Suitability.ScoreRasterName ?? string.Empty,
                    ScoreRasterPath = scenario.Suitability.ScoreRasterPath ?? string.Empty,
                    LevelRasterName = scenario.Suitability.LevelRasterName ?? string.Empty,
                    LevelRasterPath = scenario.Suitability.LevelRasterPath ?? string.Empty,
                    ScaleCode = scenario.Suitability.ScaleCode ?? "1-5",
                    LevelThresholds = scenario.Suitability.LevelThresholds ?? new List<double>(),
                    ScoreMin = scenario.Suitability.ScoreMin,
                    ScoreMax = scenario.Suitability.ScoreMax,
                    ReweightedCellCount = scenario.Suitability.ReweightedCellCount,
                    ComputedAt = scenario.Suitability.ComputedAt.HasValue ? scenario.Suitability.ComputedAt.Value.ToString("o", CultureInfo.InvariantCulture) : null,
                    LevelStats = (scenario.Suitability.LevelStats ?? new List<LevelStatistic>())
                        .Select(st => new LevelStatXmlDto
                        {
                            LevelCode = st.LevelCode,
                            LevelName = st.LevelName ?? string.Empty,
                            ColorHex = st.ColorHex ?? string.Empty,
                            CellCount = st.CellCount,
                            AreaHectares = st.AreaHectares,
                            Percent = st.Percent
                        })
                        .ToList()
                };
            }

            if (scenario.OptionSelection != null)
            {
                dto.OptionSelection = new OptionSelectionXmlDto
                {
                    FeatureClassName = scenario.OptionSelection.FeatureClassName ?? "VungUngVien",
                    FeatureClassPath = scenario.OptionSelection.FeatureClassPath ?? string.Empty,
                    UseVerySuitableLevel = scenario.OptionSelection.UseVerySuitableLevel,
                    ScoreThreshold = scenario.OptionSelection.ScoreThreshold,
                    MinAreaSquareMeters = scenario.OptionSelection.MinAreaSquareMeters,
                    RequestedCount = scenario.OptionSelection.RequestedCount,
                    ServiceRadiusMeters = scenario.OptionSelection.ServiceRadiusMeters,
                    TotalQualifiedCount = scenario.OptionSelection.TotalQualifiedCount,
                    ComputedAt = scenario.OptionSelection.ComputedAt.HasValue ? scenario.OptionSelection.ComputedAt.Value.ToString("o", CultureInfo.InvariantCulture) : null,
                    Options = (scenario.OptionSelection.Options ?? new List<CandidateOption>())
                        .Select(opt => new CandidateOptionXmlDto
                        {
                            OptionCode = opt.OptionCode ?? string.Empty,
                            ShortCode = opt.ShortCode ?? string.Empty,
                            ScenarioCode = opt.ScenarioCode ?? string.Empty,
                            Rank = opt.Rank,
                            AreaSquareMeters = opt.AreaSquareMeters,
                            AreaHectares = opt.AreaHectares,
                            MeanScore = opt.MeanScore,
                            DistanceToRoadMeters = opt.DistanceToRoadMeters,
                            MeanSlopeDegrees = opt.MeanSlopeDegrees,
                            HouseholdsServed = opt.HouseholdsServed,
                            PopulationServed = opt.PopulationServed,
                            FloodedHouseholdsServed = opt.FloodedHouseholdsServed,
                            CentroidX = opt.CentroidX,
                            CentroidY = opt.CentroidY,
                            IsSelected = opt.IsSelected
                        })
                        .ToList()
                };
            }

            if (scenario.ServiceAreas != null && scenario.ServiceAreas.Count > 0)
            {
                dto.ServiceAreas = scenario.ServiceAreas
                    .Select(sa => new ServiceAreaXmlDto
                    {
                        OptionCode = sa.OptionCode ?? string.Empty,
                        MethodCode = sa.MethodCode ?? "VungDem",
                        MethodDisplay = sa.MethodDisplay ?? string.Empty,
                        RadiusMeters = sa.RadiusMeters,
                        OptionAreaKm2 = sa.OptionAreaKm2,
                        OptionAreaHa = sa.OptionAreaHa,
                        ExistingAreaKm2 = sa.ExistingAreaKm2,
                        ExistingAreaHa = sa.ExistingAreaHa,
                        AddedAreaKm2 = sa.AddedAreaKm2,
                        AddedAreaHa = sa.AddedAreaHa,
                        AddedAreaPercent = sa.AddedAreaPercent,
                        OptionHouseholds = sa.OptionHouseholds,
                        OptionPopulation = sa.OptionPopulation,
                        OptionFloodedHouseholds = sa.OptionFloodedHouseholds,
                        ExistingHouseholds = sa.ExistingHouseholds,
                        ExistingPopulation = sa.ExistingPopulation,
                        ExistingFloodedHouseholds = sa.ExistingFloodedHouseholds,
                        AddedHouseholds = sa.AddedHouseholds,
                        AddedPopulation = sa.AddedPopulation,
                        AddedFloodedHouseholds = sa.AddedFloodedHouseholds,
                        FeatureClassPath = sa.FeatureClassPath ?? string.Empty,
                        ComputedAt = sa.ComputedAt.HasValue ? sa.ComputedAt.Value.ToString("o", CultureInfo.InvariantCulture) : null
                    })
                    .ToList();
            }

            return dto;
        }

        internal static Scenario FromXmlDto(ScenarioXmlDto dto)
        {
            var scenario = new Scenario
            {
                Code = dto.Code ?? string.Empty,
                Name = dto.Name ?? string.Empty,
                NeedsWeightRecalc = dto.NeedsWeightRecalc,
                CompositeConstraintRasterName = dto.CompositeConstraintRasterName ?? string.Empty,
                CompositeConstraintRasterPath = dto.CompositeConstraintRasterPath ?? string.Empty
            };

            ScenarioStatus status;
            if (!string.IsNullOrEmpty(dto.Status) && Enum.TryParse(dto.Status, true, out status))
            {
                scenario.Status = status;
            }

            DateTime savedAt;
            if (!string.IsNullOrEmpty(dto.SavedAt) &&
                DateTime.TryParse(dto.SavedAt, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out savedAt))
            {
                scenario.SavedAt = savedAt;
            }

            if (dto.Environment != null)
            {
                scenario.Environment = new AnalysisEnvironment
                {
                    ExtentLayer = dto.Environment.ExtentLayer ?? "RanhGioiNghienCuu",
                    MaskLayer = dto.Environment.MaskLayer ?? string.Empty,
                    SnapRasterLayer = dto.Environment.SnapRasterLayer ?? string.Empty,
                    CellSizeMeters = dto.Environment.CellSizeMeters > 0 ? dto.Environment.CellSizeMeters : 30.0,
                    CoordinateSystemCode = dto.Environment.CoordinateSystemCode ?? "EPSG:3405",
                    CoordinateSystemName = dto.Environment.CoordinateSystemName ?? "VN-2000 / UTM 48N (EPSG:3405)",
                    OutputFolder = dto.Environment.OutputFolder ?? string.Empty
                };
            }

            if (dto.Parameters != null)
            {
                scenario.Parameters = new AnalysisParameters
                {
                    ServiceRadiusMeters = dto.Parameters.ServiceRadiusMeters > 0 ? dto.Parameters.ServiceRadiusMeters : 2000.0,
                    MinAreaSquareMeters = dto.Parameters.MinAreaSquareMeters > 0 ? dto.Parameters.MinAreaSquareMeters : 5000.0,
                    FloodSafetyBufferMeters = dto.Parameters.FloodSafetyBufferMeters
                };
            }

            scenario.Criteria = (dto.Criteria ?? new List<CriterionXmlDto>())
                .Select(c => new Criterion
                {
                    Code = c.Code ?? string.Empty,
                    Name = c.Name ?? string.Empty,
                    Type = ParseCriterionType(c.Type),
                    SourceLayer = c.SourceLayer ?? string.Empty,
                    FilterClause = c.FilterClause ?? string.Empty,
                    ValueField = c.ValueField ?? string.Empty,
                    Direction = ParseImpactDirection(c.Direction),
                    Standardization = ParseStandardization(c.Standardization),
                    Weight = c.Weight,
                    RasterLayerName = c.RasterLayerName ?? string.Empty,
                    RasterLayerPath = c.RasterLayerPath ?? string.Empty,
                    StandardizedRasterName = c.StandardizedRasterName ?? string.Empty,
                    StandardizedRasterPath = c.StandardizedRasterPath ?? string.Empty,
                    StandardizedScale = c.StandardizedScale ?? string.Empty,
                    Thresholds = (c.Thresholds ?? new List<ThresholdXmlDto>())
                        .Select(t => new ThresholdRange
                        {
                            FromValue = t.FromValue,
                            ToValue = t.ToValue,
                            Score = t.Score
                        })
                        .ToList(),
                    DiscreteMappings = (c.DiscreteMappings ?? new List<DiscreteValueXmlDto>())
                        .Select(d => new DiscreteValueMapping
                        {
                            Value = d.Value,
                            Label = d.Label ?? string.Empty,
                            Score = d.Score
                        })
                        .ToList()
                })
                .ToList();

            if (dto.Ahp != null)
            {
                scenario.Ahp = new AhpResult
                {
                    InputMethod = dto.Ahp.InputMethod ?? "AHP",
                    FactorCodes = dto.Ahp.FactorCodes ?? new List<string>(),
                    Weights = dto.Ahp.Weights ?? new List<double>(),
                    LambdaMax = dto.Ahp.LambdaMax,
                    CI = dto.Ahp.CI,
                    CR = dto.Ahp.CR,
                    PairwiseMatrix = dto.Ahp.MatrixRows == null
                        ? null
                        : dto.Ahp.MatrixRows.Select(r => (r.Values ?? new List<double>()).ToArray()).ToArray()
                };
            }

            if (dto.Suitability != null)
            {
                DateTime compDate;
                DateTime? parsedComp = null;
                if (!string.IsNullOrEmpty(dto.Suitability.ComputedAt) &&
                    DateTime.TryParse(dto.Suitability.ComputedAt, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out compDate))
                {
                    parsedComp = compDate;
                }

                scenario.Suitability = new SuitabilityResult
                {
                    ScoreRasterName = dto.Suitability.ScoreRasterName ?? string.Empty,
                    ScoreRasterPath = dto.Suitability.ScoreRasterPath ?? string.Empty,
                    LevelRasterName = dto.Suitability.LevelRasterName ?? string.Empty,
                    LevelRasterPath = dto.Suitability.LevelRasterPath ?? string.Empty,
                    ScaleCode = dto.Suitability.ScaleCode ?? "1-5",
                    LevelThresholds = dto.Suitability.LevelThresholds ?? new List<double>(),
                    ScoreMin = dto.Suitability.ScoreMin,
                    ScoreMax = dto.Suitability.ScoreMax,
                    ReweightedCellCount = dto.Suitability.ReweightedCellCount,
                    ComputedAt = parsedComp,
                    LevelStats = (dto.Suitability.LevelStats ?? new List<LevelStatXmlDto>())
                        .Select(st => new LevelStatistic
                        {
                            LevelCode = st.LevelCode,
                            LevelName = st.LevelName ?? string.Empty,
                            ColorHex = st.ColorHex ?? string.Empty,
                            CellCount = st.CellCount,
                            AreaHectares = st.AreaHectares,
                            Percent = st.Percent
                        })
                        .ToList()
                };
            }

            if (dto.OptionSelection != null)
            {
                DateTime optCompDate;
                DateTime? parsedOptComp = null;
                if (!string.IsNullOrEmpty(dto.OptionSelection.ComputedAt) &&
                    DateTime.TryParse(dto.OptionSelection.ComputedAt, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out optCompDate))
                {
                    parsedOptComp = optCompDate;
                }

                scenario.OptionSelection = new OptionSelectionResult
                {
                    FeatureClassName = dto.OptionSelection.FeatureClassName ?? "VungUngVien",
                    FeatureClassPath = dto.OptionSelection.FeatureClassPath ?? string.Empty,
                    UseVerySuitableLevel = dto.OptionSelection.UseVerySuitableLevel,
                    ScoreThreshold = dto.OptionSelection.ScoreThreshold,
                    MinAreaSquareMeters = dto.OptionSelection.MinAreaSquareMeters,
                    RequestedCount = dto.OptionSelection.RequestedCount,
                    ServiceRadiusMeters = dto.OptionSelection.ServiceRadiusMeters,
                    TotalQualifiedCount = dto.OptionSelection.TotalQualifiedCount,
                    ComputedAt = parsedOptComp,
                    Options = (dto.OptionSelection.Options ?? new List<CandidateOptionXmlDto>())
                        .Select(opt => new CandidateOption
                        {
                            OptionCode = opt.OptionCode ?? string.Empty,
                            ShortCode = opt.ShortCode ?? string.Empty,
                            ScenarioCode = opt.ScenarioCode ?? string.Empty,
                            Rank = opt.Rank,
                            AreaSquareMeters = opt.AreaSquareMeters,
                            AreaHectares = opt.AreaHectares,
                            MeanScore = opt.MeanScore,
                            DistanceToRoadMeters = opt.DistanceToRoadMeters,
                            MeanSlopeDegrees = opt.MeanSlopeDegrees,
                            HouseholdsServed = opt.HouseholdsServed,
                            PopulationServed = opt.PopulationServed,
                            FloodedHouseholdsServed = opt.FloodedHouseholdsServed,
                            CentroidX = opt.CentroidX,
                            CentroidY = opt.CentroidY,
                            IsSelected = opt.IsSelected
                        })
                        .ToList()
                };
            }

            if (dto.ServiceAreas != null && dto.ServiceAreas.Count > 0)
            {
                scenario.ServiceAreas = dto.ServiceAreas
                    .Select(sa =>
                    {
                        DateTime saDate;
                        DateTime? parsedSaDate = null;
                        if (!string.IsNullOrEmpty(sa.ComputedAt) &&
                            DateTime.TryParse(sa.ComputedAt, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out saDate))
                        {
                            parsedSaDate = saDate;
                        }

                        return new ServiceAreaResult
                        {
                            OptionCode = sa.OptionCode ?? string.Empty,
                            MethodCode = sa.MethodCode ?? "VungDem",
                            MethodDisplay = sa.MethodDisplay ?? "Vùng đệm theo bán kính",
                            RadiusMeters = sa.RadiusMeters,
                            OptionAreaKm2 = sa.OptionAreaKm2,
                            OptionAreaHa = sa.OptionAreaHa,
                            ExistingAreaKm2 = sa.ExistingAreaKm2,
                            ExistingAreaHa = sa.ExistingAreaHa,
                            AddedAreaKm2 = sa.AddedAreaKm2,
                            AddedAreaHa = sa.AddedAreaHa,
                            AddedAreaPercent = sa.AddedAreaPercent,
                            OptionHouseholds = sa.OptionHouseholds,
                            OptionPopulation = sa.OptionPopulation,
                            OptionFloodedHouseholds = sa.OptionFloodedHouseholds,
                            ExistingHouseholds = sa.ExistingHouseholds,
                            ExistingPopulation = sa.ExistingPopulation,
                            ExistingFloodedHouseholds = sa.ExistingFloodedHouseholds,
                            AddedHouseholds = sa.AddedHouseholds,
                            AddedPopulation = sa.AddedPopulation,
                            AddedFloodedHouseholds = sa.AddedFloodedHouseholds,
                            FeatureClassPath = sa.FeatureClassPath ?? string.Empty,
                            ComputedAt = parsedSaDate
                        };
                    })
                    .ToList();
            }

            return scenario;
        }

        #endregion

        #region Tiện ích đọc Dictionary & định dạng JSON

        private static CriterionType ParseCriterionType(string text)
        {
            return string.Equals(text, "RangBuoc", StringComparison.OrdinalIgnoreCase)
                ? CriterionType.RangBuoc
                : CriterionType.NhanTo;
        }

        private static ImpactDirection ParseImpactDirection(string text)
        {
            return string.Equals(text, "Loi", StringComparison.OrdinalIgnoreCase)
                ? ImpactDirection.Loi
                : ImpactDirection.Hai;
        }

        private static string FormatStandardization(StandardizationMethod method)
        {
            switch (method)
            {
                case StandardizationMethod.MinMax:
                    return "MinMax";
                case StandardizationMethod.BangGiaTriRoiRac:
                    return "BangGiaTriRoiRac";
                default:
                    return "PhanLoaiLai";
            }
        }

        private static StandardizationMethod ParseStandardization(string text)
        {
            if (string.Equals(text, "MinMax", StringComparison.OrdinalIgnoreCase))
            {
                return StandardizationMethod.MinMax;
            }
            if (string.Equals(text, "BangGiaTriRoiRac", StringComparison.OrdinalIgnoreCase))
            {
                return StandardizationMethod.BangGiaTriRoiRac;
            }
            return StandardizationMethod.PhanLoaiLai;
        }

        private static string ReadString(Dictionary<string, object> dict, string key, string defaultValue = "")
        {
            object val;
            if (dict == null || !dict.TryGetValue(key, out val) || val == null) return defaultValue;
            return Convert.ToString(val, CultureInfo.InvariantCulture) ?? defaultValue;
        }

        private static bool ReadBool(Dictionary<string, object> dict, string key, bool defaultValue)
        {
            object val;
            if (dict == null || !dict.TryGetValue(key, out val) || val == null) return defaultValue;
            if (val is bool b) return b;
            bool parsed;
            return bool.TryParse(Convert.ToString(val, CultureInfo.InvariantCulture), out parsed) ? parsed : defaultValue;
        }

        private static int ReadInt(Dictionary<string, object> dict, string key, int defaultValue)
        {
            object val;
            if (dict == null || !dict.TryGetValue(key, out val) || val == null) return defaultValue;
            try
            {
                return Convert.ToInt32(val, CultureInfo.InvariantCulture);
            }
            catch
            {
                return defaultValue;
            }
        }

        private static double ReadDouble(Dictionary<string, object> dict, string key, double defaultValue)
        {
            double? parsed = ReadNullableDouble(dict, key);
            return parsed ?? defaultValue;
        }

        private static double? ReadNullableDouble(Dictionary<string, object> dict, string key)
        {
            object val;
            if (dict == null || !dict.TryGetValue(key, out val) || val == null) return null;
            try
            {
                return Convert.ToDouble(val, CultureInfo.InvariantCulture);
            }
            catch
            {
                return null;
            }
        }

        private static Dictionary<string, object> ReadDict(Dictionary<string, object> dict, string key)
        {
            object val;
            if (dict == null || !dict.TryGetValue(key, out val) || val == null) return null;
            return val as Dictionary<string, object>;
        }

        private static List<string> ReadStringList(Dictionary<string, object> dict, string key)
        {
            var result = new List<string>();
            object val;
            if (dict == null || !dict.TryGetValue(key, out val) || val == null) return result;
            var list = val as IList;
            if (list == null) return result;
            foreach (object item in list)
            {
                if (item != null) result.Add(Convert.ToString(item, CultureInfo.InvariantCulture));
            }
            return result;
        }

        private static List<double> ReadDoubleList(Dictionary<string, object> dict, string key)
        {
            var result = new List<double>();
            object val;
            if (dict == null || !dict.TryGetValue(key, out val) || val == null) return result;
            var list = val as IList;
            if (list == null) return result;
            foreach (object item in list)
            {
                if (item != null) result.Add(Convert.ToDouble(item, CultureInfo.InvariantCulture));
            }
            return result;
        }

        private static double[][] ReadMatrix(Dictionary<string, object> dict, string key)
        {
            object val;
            if (dict == null || !dict.TryGetValue(key, out val) || val == null) return null;
            var rows = val as IList;
            if (rows == null) return null;

            var matrix = new List<double[]>();
            foreach (object rowObj in rows)
            {
                var rowList = rowObj as IList;
                if (rowList == null) continue;
                var row = new double[rowList.Count];
                for (int i = 0; i < rowList.Count; i++)
                {
                    row[i] = rowList[i] != null ? Convert.ToDouble(rowList[i], CultureInfo.InvariantCulture) : 0.0;
                }
                matrix.Add(row);
            }
            return matrix.ToArray();
        }

        internal static string FormatJson(string json)
        {
            if (string.IsNullOrEmpty(json)) return json;

            var sb = new StringBuilder(json.Length * 2);
            int indent = 0;
            bool inString = false;
            bool escaped = false;

            for (int i = 0; i < json.Length; i++)
            {
                char ch = json[i];
                if (inString)
                {
                    sb.Append(ch);
                    if (escaped)
                    {
                        escaped = false;
                    }
                    else if (ch == '\\')
                    {
                        escaped = true;
                    }
                    else if (ch == '"')
                    {
                        inString = false;
                    }
                    continue;
                }

                switch (ch)
                {
                    case '"':
                        inString = true;
                        sb.Append(ch);
                        break;
                    case '{':
                    case '[':
                        sb.Append(ch);
                        if (i + 1 < json.Length && json[i + 1] != '}' && json[i + 1] != ']')
                        {
                            indent++;
                            sb.AppendLine();
                            sb.Append(' ', indent * 2);
                        }
                        break;
                    case '}':
                    case ']':
                        if (i > 0 && json[i - 1] != '{' && json[i - 1] != '[')
                        {
                            indent--;
                            sb.AppendLine();
                            sb.Append(' ', indent * 2);
                        }
                        sb.Append(ch);
                        break;
                    case ',':
                        sb.Append(ch);
                        sb.AppendLine();
                        sb.Append(' ', indent * 2);
                        break;
                    case ':':
                        sb.Append(": ");
                        break;
                    default:
                        if (!char.IsWhiteSpace(ch)) sb.Append(ch);
                        break;
                }
            }

            return sb.ToString();
        }

        #endregion
    }
}
