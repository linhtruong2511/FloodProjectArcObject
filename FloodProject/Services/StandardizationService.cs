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
using ESRI.ArcGIS.DataSourcesGDB;
using ESRI.ArcGIS.DataSourcesRaster;
using ESRI.ArcGIS.Geodatabase;
using ESRI.ArcGIS.Geometry;
using FloodProject.Models;
using FloodProject.Utils;
using Path = System.IO.Path;

namespace FloodProject.Services
{
    /// <summary>Thang điểm chuẩn hóa lớp tiêu chí (UC13.2 / RQ-05).</summary>
    public enum StandardizationScale
    {
        Scale1To5,
        Scale0To1
    }

    /// <summary>Dữ liệu lưới raster đọc trọn bộ vào bộ nhớ để chuẩn hóa nhanh, chính xác và xem trước.</summary>
    public sealed class RasterGridData
    {
        public int Width { get; set; }
        public int Height { get; set; }
        public double CellSizeX { get; set; }
        public double CellSizeY { get; set; }
        public IEnvelope Extent { get; set; }
        public ISpatialReference SpatialReference { get; set; }
        public float[] Values { get; set; }
        public bool[] IsNoData { get; set; }
        public double MinValue { get; set; }
        public double MaxValue { get; set; }
        public long ValidCount { get; set; }
        public long NoDataCount { get; set; }

        public bool HasValidPixels
        {
            get { return this.ValidCount > 0 && ArcComHelper.IsFinite(this.MinValue) && ArcComHelper.IsFinite(this.MaxValue); }
        }
    }

    /// <summary>Kết quả chuẩn hóa một tiêu chí (cả xem trước lẫn ghi GDB).</summary>
    public sealed class StandardizationResult
    {
        public bool Success { get; set; }
        public bool IsConstantRasterError { get; set; }
        public string OutputRasterName { get; set; } = string.Empty;
        public string OutputRasterPath { get; set; } = string.Empty;
        public string ScaleCode { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string WarningMessage { get; set; } = string.Empty;
        public double InputMin { get; set; }
        public double InputMax { get; set; }
        public double OutputMin { get; set; }
        public double OutputMax { get; set; }
        public long ValidCount { get; set; }
        public long NoDataCount { get; set; }
        public long UnmappedCount { get; set; }
        public long[] ClassCounts { get; set; } = new long[5];
        public double ElapsedSeconds { get; set; }
        public Bitmap PreviewBitmap { get; set; }
        internal float[] OutputValues { get; set; }
        internal bool[] OutputNoData { get; set; }
    }

    /// <summary>Giao diện chuẩn hóa theo mẫu Strategy (SRS mục 3.1.1: IChuanHoa).</summary>
    public interface IStandardizationStrategy
    {
        StandardizationResult Compute(
            Criterion criterion,
            RasterGridData input,
            StandardizationScale scale);
    }

    /// <summary>Phân loại lại theo bảng ngưỡng liên tục (SRS: PhanLoaiLaiChuanHoa).</summary>
    public sealed class ReclassifyStandardization : IStandardizationStrategy
    {
        public StandardizationResult Compute(
            Criterion criterion,
            RasterGridData input,
            StandardizationScale scale)
        {
            var res = StandardizationService.CreateBaseResult(input, scale);

            List<ThresholdRange> ranges = (criterion.Thresholds ?? new List<ThresholdRange>())
                .OrderBy(t => t.FromValue)
                .ToList();

            if (ranges.Count == 0)
            {
                res.Message = "Chưa có bảng ngưỡng phân loại để chuẩn hóa.";
                return res;
            }

            int total = input.Values.Length;
            var outVals = new float[total];
            var outNoData = new bool[total];

            double outMin = double.PositiveInfinity;
            double outMax = double.NegativeInfinity;
            long validOut = 0;
            long unmapped = 0;
            var classCounts = new long[5];

            const double eps = 1e-9;
            int lastIdx = ranges.Count - 1;

            for (int i = 0; i < total; i++)
            {
                if (input.IsNoData[i])
                {
                    outVals[i] = StandardizationService.OutputNoDataValue;
                    outNoData[i] = true;
                    continue;
                }

                double v = input.Values[i];
                int matchedScore = -1;

                for (int r = 0; r < ranges.Count; r++)
                {
                    ThresholdRange range = ranges[r];
                    bool lowerOk = v >= range.FromValue - eps;
                    bool upperOk = !range.ToValue.HasValue ||
                                   v < range.ToValue.Value - eps ||
                                   (r == lastIdx && Math.Abs(v - range.ToValue.Value) <= eps);

                    if (lowerOk && upperOk)
                    {
                        matchedScore = range.Score;
                        break;
                    }
                }

                if (matchedScore < 0)
                {
                    outVals[i] = StandardizationService.OutputNoDataValue;
                    outNoData[i] = true;
                    unmapped++;
                    continue;
                }

                float norm = StandardizationService.ScaleIntegerScore(matchedScore, scale);
                outVals[i] = norm;
                outNoData[i] = false;
                validOut++;
                if (norm < outMin) outMin = norm;
                if (norm > outMax) outMax = norm;
                StandardizationService.AccumulateClassBin(matchedScore, classCounts);
            }

            res.OutputValues = outVals;
            res.OutputNoData = outNoData;
            res.ValidCount = validOut;
            res.NoDataCount = total - validOut;
            res.UnmappedCount = unmapped;
            res.ClassCounts = classCounts;
            res.OutputMin = validOut > 0 ? outMin : 0;
            res.OutputMax = validOut > 0 ? outMax : 0;

            if (validOut == 0)
            {
                res.Message = "Không có ô lưới nào nằm trong các khoảng của bảng phân loại (kiểm tra lại ngưỡng từ–đến).";
                return res;
            }

            if (unmapped > 0)
            {
                res.WarningMessage = string.Format(
                    CultureInfo.GetCultureInfo("vi-VN"),
                    "Có {0:N0} ô giá trị nằm ngoài bảng ngưỡng (được gán NoData).",
                    unmapped);
            }

            res.Success = true;
            res.Message = "Hoàn tất";
            return res;
        }
    }

    /// <summary>Phân loại lại theo bảng giá trị rời rạc (ví dụ MaLoaiDat → điểm 1–5).</summary>
    public sealed class DiscreteReclassifyStandardization : IStandardizationStrategy
    {
        public StandardizationResult Compute(
            Criterion criterion,
            RasterGridData input,
            StandardizationScale scale)
        {
            var res = StandardizationService.CreateBaseResult(input, scale);

            List<DiscreteValueMapping> mappings = criterion.DiscreteMappings ?? new List<DiscreteValueMapping>();
            if (mappings.Count == 0)
            {
                res.Message = "Chưa có bảng giá trị rời rạc để chuẩn hóa.";
                return res;
            }

            var lookup = new Dictionary<long, int>();
            foreach (DiscreteValueMapping m in mappings)
            {
                long key = (long)Math.Round(m.Value);
                lookup[key] = m.Score;
            }

            int total = input.Values.Length;
            var outVals = new float[total];
            var outNoData = new bool[total];

            double outMin = double.PositiveInfinity;
            double outMax = double.NegativeInfinity;
            long validOut = 0;
            long unmapped = 0;
            var classCounts = new long[5];

            for (int i = 0; i < total; i++)
            {
                if (input.IsNoData[i])
                {
                    outVals[i] = StandardizationService.OutputNoDataValue;
                    outNoData[i] = true;
                    continue;
                }

                long key = (long)Math.Round(input.Values[i]);
                int matchedScore;
                if (!lookup.TryGetValue(key, out matchedScore))
                {
                    outVals[i] = StandardizationService.OutputNoDataValue;
                    outNoData[i] = true;
                    unmapped++;
                    continue;
                }

                float norm = StandardizationService.ScaleIntegerScore(matchedScore, scale);
                outVals[i] = norm;
                outNoData[i] = false;
                validOut++;
                if (norm < outMin) outMin = norm;
                if (norm > outMax) outMax = norm;
                StandardizationService.AccumulateClassBin(matchedScore, classCounts);
            }

            res.OutputValues = outVals;
            res.OutputNoData = outNoData;
            res.ValidCount = validOut;
            res.NoDataCount = total - validOut;
            res.UnmappedCount = unmapped;
            res.ClassCounts = classCounts;
            res.OutputMin = validOut > 0 ? outMin : 0;
            res.OutputMax = validOut > 0 ? outMax : 0;

            if (validOut == 0)
            {
                res.Message = "Không có ô lưới nào khớp với bảng mã giá trị rời rạc.";
                return res;
            }

            if (unmapped > 0)
            {
                res.WarningMessage = string.Format(
                    CultureInfo.GetCultureInfo("vi-VN"),
                    "Có {0:N0} ô có mã giá trị chưa được khai báo trong bảng rời rạc (được gán NoData).",
                    unmapped);
            }

            res.Success = true;
            res.Message = "Hoàn tất";
            return res;
        }
    }

    /// <summary>Chuẩn hóa Min–Max có xét chiều Lợi/Hại (SRS: MinMaxChuanHoa).</summary>
    public sealed class MinMaxStandardization : IStandardizationStrategy
    {
        public StandardizationResult Compute(
            Criterion criterion,
            RasterGridData input,
            StandardizationScale scale)
        {
            var res = StandardizationService.CreateBaseResult(input, scale);

            if (!input.HasValidPixels)
            {
                res.Message = "Lớp raster không có giá trị hợp lệ để chuẩn hóa Min–Max.";
                return res;
            }

            double min = input.MinValue;
            double max = input.MaxValue;
            double range = max - min;

            // Luồng thay thế 3a: lớp hằng Min = Max
            if (Math.Abs(range) <= 1e-12)
            {
                res.IsConstantRasterError = true;
                res.Message = string.Format(
                    CultureInfo.GetCultureInfo("vi-VN"),
                    "Không thể chuẩn hóa Min–Max vì lớp raster là hằng số (Min = Max = {0:0.###}).",
                    min);
                return res;
            }

            bool isBenefit = criterion.Direction == ImpactDirection.Loi;
            int total = input.Values.Length;
            var outVals = new float[total];
            var outNoData = new bool[total];

            double outMin = double.PositiveInfinity;
            double outMax = double.NegativeInfinity;
            long validOut = 0;
            var classCounts = new long[5];

            for (int i = 0; i < total; i++)
            {
                if (input.IsNoData[i])
                {
                    outVals[i] = StandardizationService.OutputNoDataValue;
                    outNoData[i] = true;
                    continue;
                }

                double norm01 = isBenefit
                    ? (input.Values[i] - min) / range
                    : (max - input.Values[i]) / range;

                if (norm01 < 0.0) norm01 = 0.0;
                if (norm01 > 1.0) norm01 = 1.0;

                float scaled = scale == StandardizationScale.Scale1To5
                    ? (float)(1.0 + 4.0 * norm01)
                    : (float)norm01;

                outVals[i] = scaled;
                outNoData[i] = false;
                validOut++;
                if (scaled < outMin) outMin = scaled;
                if (scaled > outMax) outMax = scaled;

                int bin = (int)Math.Floor(norm01 * 5.0);
                if (bin < 0) bin = 0;
                if (bin > 4) bin = 4;
                classCounts[bin]++;
            }

            res.OutputValues = outVals;
            res.OutputNoData = outNoData;
            res.ValidCount = validOut;
            res.NoDataCount = total - validOut;
            res.ClassCounts = classCounts;
            res.OutputMin = validOut > 0 ? outMin : 0;
            res.OutputMax = validOut > 0 ? outMax : 0;
            res.Success = true;
            res.Message = "Hoàn tất";
            return res;
        }
    }

    /// <summary>
    /// Dịch vụ chuẩn hóa lớp tiêu chí nhân tố (UC13.2 / RQ-05):
    /// chọn chiến lược IStandardizationStrategy, tạo ảnh xem trước nhanh và lưu Float32 vào GDB kết quả.
    /// </summary>
    public static class StandardizationService
    {
        /// <summary>Giá trị sentinel NoData ghi tạm trước khi chuyển sang mặt nạ NoData gốc bằng CopyRaster.</summary>
        public const float OutputNoDataValue = -9999.0f;

        private static readonly Color[] FiveClassPalette =
        {
            ColorTranslator.FromHtml("#D73027"), // 1 / 0.0–0.2 (Rất thấp)
            ColorTranslator.FromHtml("#FDAE61"), // 2 / 0.2–0.4 (Thấp)
            ColorTranslator.FromHtml("#FEE08B"), // 3 / 0.4–0.6 (Trung bình)
            ColorTranslator.FromHtml("#A6D96A"), // 4 / 0.6–0.8 (Cao)
            ColorTranslator.FromHtml("#1A9850")  // 5 / 0.8–1.0 (Rất cao)
        };

        private static readonly Color NoDataColor = Color.FromArgb(240, 240, 236);

        public static string GetScaleCode(StandardizationScale scale)
        {
            return scale == StandardizationScale.Scale0To1 ? "0-1" : "1-5";
        }

        public static string GetScaleLabel(StandardizationScale scale)
        {
            return scale == StandardizationScale.Scale0To1 ? "0 – 1" : "1 – 5";
        }

        public static StandardizationScale ParseScaleCode(string code)
        {
            if (string.Equals((code ?? string.Empty).Trim(), "0-1", StringComparison.OrdinalIgnoreCase))
            {
                return StandardizationScale.Scale0To1;
            }
            return StandardizationScale.Scale1To5;
        }

        public static string GetOutputRasterName(Criterion criterion, Scenario scenario)
        {
            string code = WorkspaceHelper.SanitizeDatasetName(
                criterion != null ? criterion.Code : "TC",
                "TC");
            string kb = WorkspaceHelper.SanitizeDatasetName(
                scenario != null && !string.IsNullOrWhiteSpace(scenario.Code) ? scenario.Code : "KB01",
                "KB01");
            return "CH_" + code + "_" + kb;
        }

        public static IStandardizationStrategy GetStrategy(Criterion criterion)
        {
            if (criterion == null) throw new ArgumentNullException(nameof(criterion));

            switch (criterion.Standardization)
            {
                case StandardizationMethod.MinMax:
                    return new MinMaxStandardization();
                case StandardizationMethod.BangGiaTriRoiRac:
                    return new DiscreteReclassifyStandardization();
                default:
                    return new ReclassifyStandardization();
            }
        }

        internal static StandardizationResult CreateBaseResult(RasterGridData input, StandardizationScale scale)
        {
            return new StandardizationResult
            {
                ScaleCode = GetScaleCode(scale),
                InputMin = input != null ? input.MinValue : 0,
                InputMax = input != null ? input.MaxValue : 0
            };
        }

        internal static float ScaleIntegerScore(int score1To5, StandardizationScale scale)
        {
            if (scale == StandardizationScale.Scale0To1)
            {
                double v = (score1To5 - 1.0) / 4.0;
                if (v < 0.0) v = 0.0;
                if (v > 1.0) v = 1.0;
                return (float)v;
            }
            return score1To5;
        }

        internal static void AccumulateClassBin(int score1To5, long[] classCounts)
        {
            int idx = score1To5 - 1;
            if (idx < 0) idx = 0;
            if (idx > 4) idx = 4;
            classCounts[idx]++;
        }

        /// <summary>Xác định đường dẫn raster đầu vào (ưu tiên kết quả UC13.1, sau đó tìm trên bản đồ/GDB).</summary>
        public static bool TryResolveInputRaster(
            Criterion criterion,
            IMap map,
            string outputGdbPath,
            out string rasterPath,
            out string errorMessage)
        {
            rasterPath = null;
            errorMessage = null;

            if (criterion == null)
            {
                errorMessage = "Tiêu chí không hợp lệ.";
                return false;
            }

            // 1. Đường dẫn đã lưu trực tiếp từ UC13.1
            if (!string.IsNullOrWhiteSpace(criterion.RasterLayerPath))
            {
                if (RasterPathExists(criterion.RasterLayerPath))
                {
                    rasterPath = criterion.RasterLayerPath;
                    return true;
                }
            }

            // 2. Tên lớp raster từ UC13.1 (tìm trong GDB kết quả hoặc trên bản đồ)
            if (!string.IsNullOrWhiteSpace(criterion.RasterLayerName))
            {
                if (!string.IsNullOrWhiteSpace(outputGdbPath) &&
                    WorkspaceHelper.DatasetExistsInFileGdb(outputGdbPath, criterion.RasterLayerName))
                {
                    rasterPath = Path.Combine(outputGdbPath, criterion.RasterLayerName);
                    return true;
                }

                ILayer onMap = AnalysisEnvironmentService.FindLayerByName(map, criterion.RasterLayerName);
                if (onMap is IRasterLayer)
                {
                    string p = WorkspaceHelper.GetLayerDatasetPath(onMap);
                    if (!string.IsNullOrEmpty(p))
                    {
                        rasterPath = p;
                        return true;
                    }
                }
            }

            // 3. Nếu lớp nguồn gốc bản thân là raster (DEM_30m, DoDoc_30m)
            ILayer srcLayer = AnalysisEnvironmentService.FindLayerByName(map, criterion.SourceLayer);
            if (srcLayer is IRasterLayer)
            {
                string p = WorkspaceHelper.GetLayerDatasetPath(srcLayer);
                if (!string.IsNullOrEmpty(p))
                {
                    rasterPath = p;
                    return true;
                }
            }

            errorMessage = string.Format(
                "Tiêu chí '{0}' chưa có lớp raster đầu vào. Vui lòng chạy tab 1 (Tạo lớp tiêu chí – UC13.1) trước.",
                criterion.Code);
            return false;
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

        /// <summary>Đọc toàn bộ raster từ đường dẫn (File GDB dataset hoặc GeoTIFF/Grid).</summary>
        public static RasterGridData ReadRaster(string rasterPath, out string errorMessage)
        {
            errorMessage = null;
            if (string.IsNullOrWhiteSpace(rasterPath))
            {
                errorMessage = "Đường dẫn raster đầu vào rỗng.";
                return null;
            }

            IWorkspaceFactory wsf = null;
            IWorkspace ws = null;
            IRasterDataset rd = null;
            IRaster raster = null;
            IPixelBlock pixelBlock = null;
            try
            {
                int gdbIdx = rasterPath.IndexOf(".gdb\\", StringComparison.OrdinalIgnoreCase);
                if (gdbIdx >= 0)
                {
                    string gdbPath = rasterPath.Substring(0, gdbIdx + 4);
                    string dsName = rasterPath.Substring(gdbIdx + 5).Trim('\\', '/');
                    wsf = new FileGDBWorkspaceFactoryClass();
                    ws = wsf.OpenFromFile(gdbPath, 0);
                    var rws = ws as IRasterWorkspaceEx;
                    rd = rws.OpenRasterDataset(dsName);
                }
                else
                {
                    string dir = Path.GetDirectoryName(rasterPath);
                    string file = Path.GetFileName(rasterPath);
                    wsf = new ESRI.ArcGIS.DataSourcesRaster.RasterWorkspaceFactoryClass();
                    ws = wsf.OpenFromFile(dir, 0);
                    var rws = ws as IRasterWorkspace;
                    rd = rws.OpenRasterDataset(file);
                }

                if (rd == null)
                {
                    errorMessage = "Không thể mở raster: " + rasterPath;
                    return null;
                }

                raster = rd.CreateDefaultRaster();
                var props = (IRasterProps)raster;
                int width = props.Width;
                int height = props.Height;
                if (width <= 0 || height <= 0)
                {
                    errorMessage = "Kích thước lưới raster không hợp lệ.";
                    return null;
                }

                IPnt cs = props.MeanCellSize();
                IEnvelope ext = props.Extent;
                ISpatialReference sr = props.SpatialReference;
                object noDataObj = props.NoDataValue;

                // Đọc NoData sentinel theo band 0
                bool hasNoData = false;
                double noDataVal = 0.0;
                if (noDataObj != null)
                {
                    try
                    {
                        var arr = noDataObj as Array;
                        object single = arr != null && arr.Length > 0 ? arr.GetValue(0) : noDataObj;
                        if (single != null)
                        {
                            noDataVal = Convert.ToDouble(single, CultureInfo.InvariantCulture);
                            hasNoData = true;
                        }
                    }
                    catch
                    {
                        hasNoData = false;
                    }
                }

                var blockSize = new PntClass();
                blockSize.SetCoords(width, height);
                pixelBlock = raster.CreatePixelBlock(blockSize);

                var topLeft = new PntClass();
                topLeft.SetCoords(0, 0);
                raster.Read(topLeft, pixelBlock);

                var pb3 = (IPixelBlock3)pixelBlock;
                var pixelArray = (Array)pb3.get_PixelData(0);
                // ArcGIS File GDB lưu NoData bằng NoDataMask riêng biệt (IRasterProps.NoDataValue có thể null).
                object maskObj = null;
                try { maskObj = pb3.get_NoDataMask(0); } catch { maskObj = null; }
                var maskArr = maskObj as Array;
                bool is2DMask = maskArr != null && maskArr.Rank == 2;
                byte[] maskBytes = (maskArr != null && maskArr.Rank == 1) ? (maskArr as byte[]) : null;

                int total = width * height;
                var values = new float[total];
                var isNoData = new bool[total];

                double minVal = double.PositiveInfinity;
                double maxVal = double.NegativeInfinity;
                long validCount = 0;
                long noDataCount = 0;

                // Lưu ý: PixelData(0) có thứ tự [x, y] (cột, hàng)
                for (int y = 0; y < height; y++)
                {
                    int rowOffset = y * width;
                    for (int x = 0; x < width; x++)
                    {
                        int idx = rowOffset + x;

                        // Kiểm tra mặt nạ NoData gốc của ArcGIS File GDB trước
                        if (is2DMask)
                        {
                            byte mv = Convert.ToByte(maskArr.GetValue(x, y));
                            if (mv == 0)
                            {
                                isNoData[idx] = true;
                                values[idx] = OutputNoDataValue;
                                noDataCount++;
                                continue;
                            }
                        }
                        else if (maskBytes != null && maskBytes.Length == total)
                        {
                            if (maskBytes[idx] == 0)
                            {
                                isNoData[idx] = true;
                                values[idx] = OutputNoDataValue;
                                noDataCount++;
                                continue;
                            }
                        }

                        object raw = pixelArray.GetValue(x, y);
                        if (raw == null || raw == DBNull.Value)
                        {
                            isNoData[idx] = true;
                            values[idx] = OutputNoDataValue;
                            noDataCount++;
                            continue;
                        }

                        double d = Convert.ToDouble(raw, CultureInfo.InvariantCulture);
                        if (!ArcComHelper.IsFinite(d) ||
                            (hasNoData && Math.Abs(d - noDataVal) <= 1e-6 * Math.Max(1.0, Math.Abs(noDataVal))) ||
                            d <= -3.0e38)
                        {
                            isNoData[idx] = true;
                            values[idx] = OutputNoDataValue;
                            noDataCount++;
                            continue;
                        }

                        values[idx] = (float)d;
                        isNoData[idx] = false;
                        validCount++;
                        if (d < minVal) minVal = d;
                        if (d > maxVal) maxVal = d;
                    }
                }

                return new RasterGridData
                {
                    Width = width,
                    Height = height,
                    CellSizeX = cs != null ? cs.X : 30.0,
                    CellSizeY = cs != null ? cs.Y : 30.0,
                    Extent = ext,
                    SpatialReference = sr,
                    Values = values,
                    IsNoData = isNoData,
                    MinValue = validCount > 0 ? minVal : 0.0,
                    MaxValue = validCount > 0 ? maxVal : 0.0,
                    ValidCount = validCount,
                    NoDataCount = noDataCount
                };
            }
            catch (Exception ex)
            {
                errorMessage = "Không thể đọc dữ liệu raster '" + rasterPath + "': " + ex.Message;
                return null;
            }
            finally
            {
                ArcComHelper.ReleaseComObject(pixelBlock);
                ArcComHelper.ReleaseComObject(raster);
                ArcComHelper.ReleaseComObject(rd);
                ArcComHelper.ReleaseComObject(ws);
                ArcComHelper.ReleaseComObject(wsf);
            }
        }

        /// <summary>Thực hiện chuẩn hóa xem trước (không ghi đĩa, trả kèm ảnh Bitmap).</summary>
        public static StandardizationResult Preview(
            Criterion criterion,
            IMap map,
            string outputGdbPath,
            StandardizationScale scale)
        {
            var sw = Stopwatch.StartNew();
            string rasterPath;
            string err;
            if (!TryResolveInputRaster(criterion, map, outputGdbPath, out rasterPath, out err))
            {
                return new StandardizationResult { Message = err };
            }

            RasterGridData input = ReadRaster(rasterPath, out err);
            if (input == null)
            {
                return new StandardizationResult { Message = err };
            }

            IStandardizationStrategy strategy = GetStrategy(criterion);
            StandardizationResult res = strategy.Compute(criterion, input, scale);
            if (res.Success)
            {
                res.PreviewBitmap = RenderPreviewBitmap(res.OutputValues, res.OutputNoData, input.Width, input.Height, scale);
            }

            sw.Stop();
            res.ElapsedSeconds = sw.Elapsed.TotalSeconds;
            return res;
        }

        /// <summary>Thực hiện chuẩn hóa, ghi Float32 vào GDB kết quả (CH_&lt;Ma&gt;_&lt;KB&gt;) và thêm lên bản đồ.</summary>
        public static StandardizationResult ApplyAndSave(
            Criterion criterion,
            Scenario scenario,
            IMap map,
            string outputGdbPath,
            StandardizationScale scale,
            bool generatePreview = true)
        {
            var sw = Stopwatch.StartNew();
            string outName = GetOutputRasterName(criterion, scenario);

            string rasterPath;
            string err;
            if (!TryResolveInputRaster(criterion, map, outputGdbPath, out rasterPath, out err))
            {
                return new StandardizationResult { OutputRasterName = outName, Message = err };
            }

            RasterGridData input = ReadRaster(rasterPath, out err);
            if (input == null)
            {
                return new StandardizationResult { OutputRasterName = outName, Message = err };
            }

            IStandardizationStrategy strategy = GetStrategy(criterion);
            StandardizationResult res = strategy.Compute(criterion, input, scale);
            res.OutputRasterName = outName;
            if (!res.Success)
            {
                sw.Stop();
                res.ElapsedSeconds = sw.Elapsed.TotalSeconds;
                return res;
            }

            string gdbErr;
            if (!GeoprocessorHelper.EnsureFileGdbExists(outputGdbPath, out gdbErr))
            {
                res.Success = false;
                res.Message = gdbErr;
                sw.Stop();
                res.ElapsedSeconds = sw.Elapsed.TotalSeconds;
                return res;
            }

            // Gỡ lớp cũ khỏi bản đồ và nhả COM lock trước khi ghi đè
            WorkspaceHelper.ReleaseAndRemoveMapLayer(map, outName);

            string saveErr;
            if (!WriteFloatRasterToFileGdb(input, res.OutputValues, res.OutputNoData, outputGdbPath, outName, out saveErr))
            {
                res.Success = false;
                res.Message = saveErr;
                sw.Stop();
                res.ElapsedSeconds = sw.Elapsed.TotalSeconds;
                return res;
            }

            string addErr;
            ILayer added = WorkspaceHelper.AddOrReplaceRasterLayerOnMap(map, outputGdbPath, outName, outName, out addErr);
            if (added == null && !string.IsNullOrEmpty(addErr))
            {
                res.WarningMessage = string.IsNullOrEmpty(res.WarningMessage)
                    ? addErr
                    : (res.WarningMessage + " | " + addErr);
            }

            string outPath = Path.Combine(outputGdbPath, outName);
            criterion.StandardizedRasterName = outName;
            criterion.StandardizedRasterPath = outPath;
            criterion.StandardizedScale = GetScaleCode(scale);
            res.OutputRasterPath = outPath;

            if (generatePreview)
            {
                res.PreviewBitmap = RenderPreviewBitmap(res.OutputValues, res.OutputNoData, input.Width, input.Height, scale);
            }

            sw.Stop();
            res.ElapsedSeconds = sw.Elapsed.TotalSeconds;
            return res;
        }

        internal static bool WriteFloatRasterToFileGdb(
            RasterGridData template,
            float[] outputValues,
            bool[] outputNoData,
            string gdbPath,
            string rasterName,
            out string errorMessage,
            bool asByteUnsigned = false)
        {
            errorMessage = null;
            bool hasAnyNoData = false;
            var data = new float[template.Width, template.Height];
            for (int y = 0; y < template.Height; y++)
            {
                int rowOffset = y * template.Width;
                for (int x = 0; x < template.Width; x++)
                {
                    int idx = rowOffset + x;
                    bool nd = outputNoData != null && outputNoData[idx];
                    if (nd) hasAnyNoData = true;
                    data[x, y] = nd ? OutputNoDataValue : outputValues[idx];
                }
            }

            // Nếu có ô NoData, ghi ra raster tạm rồi dùng CopyRaster(nodata_value="-9999")
            // để File GDB lưu đúng mặt nạ NoData gốc và thống kê High/Low chính xác
            // (tránh lỗi bản đồ đen thui do Low = -3.40282e+38 khi ghi trực tiếp qua IRasterEdit).
            string writeName = hasAnyNoData
                ? ("__tmp_nd_" + WorkspaceHelper.SanitizeDatasetName(rasterName, "CH") + "_" + Guid.NewGuid().ToString("N").Substring(0, 6))
                : rasterName;

            string writePath = Path.Combine(gdbPath, writeName);
            string finalPath = Path.Combine(gdbPath, rasterName);

            IWorkspaceFactory wsf = null;
            IWorkspace ws = null;
            IRasterDataset rd = null;
            IRaster raster = null;
            IPixelBlock3 pixelBlock = null;
            try
            {
                wsf = new FileGDBWorkspaceFactoryClass();
                ws = wsf.OpenFromFile(gdbPath, 0);

                var ws2 = ws as IWorkspace2;
                var rws = (IRasterWorkspaceEx)ws;
                if (ws2 != null && ws2.get_NameExists(esriDatasetType.esriDTRasterDataset, writeName))
                {
                    IRasterDataset oldDs = rws.OpenRasterDataset(writeName);
                    try { ((IDataset)oldDs).Delete(); }
                    finally { ArcComHelper.ReleaseComObject(oldDs); }
                }
                if (hasAnyNoData && ws2 != null && ws2.get_NameExists(esriDatasetType.esriDTRasterDataset, rasterName))
                {
                    IRasterDataset oldFinal = rws.OpenRasterDataset(rasterName);
                    try { ((IDataset)oldFinal).Delete(); }
                    finally { ArcComHelper.ReleaseComObject(oldFinal); }
                }
                // Nếu tồn tại bảng mồ côi trùng tên (ghost table do lần ghi trước bị lỗi) thì xóa qua GP
                if (ws2 != null && ws2.get_NameExists(esriDatasetType.esriDTTable, rasterName))
                {
                    var gpCleanup = GeoprocessorHelper.CreateGeoprocessor(gdbPath);
                    GeoprocessorHelper.DeleteRasterAndOrphans(gpCleanup, gdbPath, rasterName);
                }

                IRasterDef rasterDef = new RasterDefClass();
                rasterDef.SpatialReference = template.SpatialReference;

                IGeometryDef geomDef = null;
                if (template.Extent != null)
                {
                    var gdef = new GeometryDefClass();
                    var gdefEdit = (IGeometryDefEdit)gdef;
                    gdefEdit.GeometryType_2 = esriGeometryType.esriGeometryPolygon;
                    gdefEdit.SpatialReference_2 = template.SpatialReference;
                    geomDef = gdef;
                }

                rd = rws.CreateRasterDataset(
                    writeName,
                    1,
                    rstPixelType.PT_FLOAT,
                    CreateDefaultStorageDef(template.CellSizeX, template.CellSizeY, template.SpatialReference),
                    string.Empty,
                    rasterDef,
                    geomDef);

                raster = rd.CreateDefaultRaster();
                var props = (IRasterProps)raster;
                props.Width = template.Width;
                props.Height = template.Height;
                props.Extent = template.Extent;

                var blockSize = new PntClass();
                blockSize.SetCoords(template.Width, template.Height);
                pixelBlock = (IPixelBlock3)raster.CreatePixelBlock(blockSize);
                pixelBlock.set_PixelData(0, data);

                var topLeft = new PntClass();
                topLeft.SetCoords(0, 0);
                var rasterEdit = (IRasterEdit)raster;
                rasterEdit.Write(topLeft, (IPixelBlock)pixelBlock);
                rasterEdit.Refresh();

                if (!hasAnyNoData)
                {
                    try
                    {
                        var band = ((IRasterBandCollection)rd).Item(0);
                        band.ComputeStatsAndHist();
                    }
                    catch
                    {
                        // bỏ qua nếu tính thống kê phụ lỗi
                    }
                    return true;
                }
            }
            catch (Exception ex)
            {
                errorMessage = string.Format("Không thể ghi raster chuẩn hóa '{0}': {1}", rasterName, ex.Message);
                return false;
            }
            finally
            {
                ArcComHelper.ReleaseComObject(pixelBlock);
                ArcComHelper.ReleaseComObject(raster);
                ArcComHelper.ReleaseComObject(rd);
                ArcComHelper.ReleaseComObject(ws);
                ArcComHelper.ReleaseComObject(wsf);
            }

            // Chuyển raster tạm sang raster đích với mặt nạ NoData gốc bằng CopyRaster
            ESRI.ArcGIS.Geoprocessor.Geoprocessor gp = GeoprocessorHelper.CreateGeoprocessor(gdbPath);
            try
            {
                // Khóa Extent theo template để CopyRaster không tự cắt hàng/cột biên toàn NoData (giữ đồng nhất lưới cho UC13.4)
                if (template.Extent != null && !template.Extent.IsEmpty)
                {
                    string extText = string.Format(
                        CultureInfo.InvariantCulture,
                        "{0} {1} {2} {3}",
                        template.Extent.XMin,
                        template.Extent.YMin,
                        template.Extent.XMax,
                        template.Extent.YMax);
                    gp.SetEnvironmentValue("extent", extText);
                }

                var copyTool = new ESRI.ArcGIS.DataManagementTools.CopyRaster
                {
                    in_raster = writePath,
                    out_rasterdataset = finalPath,
                    nodata_value = OutputNoDataValue.ToString("0", CultureInfo.InvariantCulture)
                };
                if (asByteUnsigned)
                {
                    copyTool.pixel_type = "8_BIT_UNSIGNED";
                }
                string gpErr;
                if (!GeoprocessorHelper.ExecuteTool(gp, copyTool, out gpErr))
                {
                    errorMessage = string.Format("Không thể ghi mặt nạ NoData cho '{0}': {1}", rasterName, gpErr);
                    return false;
                }

                // Tính lại thống kê chính xác sau CopyRaster để TOC hiển thị đúng High/Low
                ComputeRasterStatisticsSafe(gdbPath, rasterName);
                return true;
            }
            finally
            {
                GeoprocessorHelper.TryDeleteDataset(gp, writePath);
            }
        }

        private static void ComputeRasterStatisticsSafe(string gdbPath, string rasterName)
        {
            IWorkspaceFactory wsf = null;
            IWorkspace ws = null;
            IRasterDataset rd = null;
            try
            {
                wsf = new FileGDBWorkspaceFactoryClass();
                ws = wsf.OpenFromFile(gdbPath, 0);
                rd = ((IRasterWorkspaceEx)ws).OpenRasterDataset(rasterName);
                var band = ((IRasterBandCollection)rd).Item(0);
                band.ComputeStatsAndHist();
            }
            catch
            {
                // bỏ qua
            }
            finally
            {
                ArcComHelper.ReleaseComObject(rd);
                ArcComHelper.ReleaseComObject(ws);
                ArcComHelper.ReleaseComObject(wsf);
            }
        }

        private static IRasterStorageDef CreateDefaultStorageDef(
            double cellSizeX,
            double cellSizeY,
            ISpatialReference sr)
        {
            IRasterStorageDef storageDef = new RasterStorageDefClass();
            var cellSize = new PntClass();
            cellSize.SetCoords(cellSizeX, cellSizeY);
            storageDef.CellSize = cellSize;
            storageDef.CompressionType = esriRasterCompressionType.esriRasterCompressionLZ77;
            return storageDef;
        }

        /// <summary>Vẽ ảnh xem trước Bitmap 5 mức màu từ mảng giá trị chuẩn hóa (rất nhanh bằng LockBits).</summary>
        public static Bitmap RenderPreviewBitmap(
            float[] values,
            bool[] isNoData,
            int width,
            int height,
            StandardizationScale scale)
        {
            var bmp = new Bitmap(width, height, PixelFormat.Format32bppArgb);
            var rect = new Rectangle(0, 0, width, height);
            BitmapData bmpData = bmp.LockBits(rect, ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
            try
            {
                int stride = bmpData.Stride;
                var buffer = new byte[stride * height];
                int[] argbPalette = FiveClassPalette.Select(c => c.ToArgb()).ToArray();
                int noDataArgb = NoDataColor.ToArgb();

                for (int y = 0; y < height; y++)
                {
                    int rowOffset = y * width;
                    int byteRowOffset = y * stride;
                    for (int x = 0; x < width; x++)
                    {
                        int idx = rowOffset + x;
                        int argb;
                        if (isNoData[idx])
                        {
                            argb = noDataArgb;
                        }
                        else
                        {
                            double norm01 = scale == StandardizationScale.Scale1To5
                                ? (values[idx] - 1.0) / 4.0
                                : values[idx];
                            int bin = (int)Math.Floor(norm01 * 5.0);
                            if (bin < 0) bin = 0;
                            if (bin > 4) bin = 4;
                            argb = argbPalette[bin];
                        }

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

        public static Color GetPaletteColor(int classIndex0To4)
        {
            if (classIndex0To4 < 0) classIndex0To4 = 0;
            if (classIndex0To4 > 4) classIndex0To4 = 4;
            return FiveClassPalette[classIndex0To4];
        }

        internal static void RemoveMapLayerByName(IMap map, string targetName)
        {
            WorkspaceHelper.ReleaseAndRemoveMapLayer(map, targetName);
        }
    }
}
