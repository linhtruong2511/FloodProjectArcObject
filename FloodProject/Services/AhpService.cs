using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using FloodProject.Models;

namespace FloodProject.Services
{
    /// <summary>Thông tin cặp so sánh mâu thuẫn nhất trong ma trận AHP (KK – UC12 luồng 4a).</summary>
    public sealed class AhpConflictPair
    {
        public int RowIndex { get; set; }
        public int ColIndex { get; set; }
        public double MatrixValue { get; set; }
        public string MatrixLabel { get; set; } = string.Empty;
        public double WeightRatio { get; set; }
        public double DeviationFactor { get; set; }
    }

    /// <summary>Kết quả tính toán AHP đầy đủ để hiển thị và lưu vào kịch bản (UC12 / RQ-07).</summary>
    public sealed class AhpCalculationResult
    {
        public double[][] Matrix { get; set; }
        public double[] Weights { get; set; }
        public double LambdaMax { get; set; }
        public double CI { get; set; }
        public double RI { get; set; }
        public double CR { get; set; }
        public bool IsConsistent { get; set; }
        public AhpConflictPair MostInconsistentPair { get; set; }
    }

    /// <summary>
    /// Dịch vụ nghiệp vụ xác định trọng số theo phương pháp AHP của Saaty (UC12 / RQ-07, SRS mục 3.1.5).
    /// Thuật toán:
    /// - Điền nửa dưới a_ji = 1 / a_ij và đường chéo a_ii = 1.
    /// - Tính vector trọng số w_i bằng trung bình nhân từng hàng rồi chuẩn hóa để tổng bằng 1.
    /// - Tính λmax = (1/n) · Σ[(A·w)_i / w_i], CI = (λmax − n) / (n − 1), CR = CI / RI(n).
    /// - Cặp mâu thuẫn nhất: argmax_{i &lt; j} |ln(a_ij · w_j / w_i)|.
    /// </summary>
    public static class AhpService
    {
        public const double ConsistencyThreshold = 0.10;
        public const double DirectSumTolerance = 0.001;
        public const double MinSaatyValue = 1.0 / 9.0;
        public const double MaxSaatyValue = 9.0;
        private const double ValueMatchTolerance = 1e-4;

        private static readonly CultureInfo ViCulture = CultureInfo.GetCultureInfo("vi-VN");

        public static readonly string[] SaatyScaleItems = new string[]
        {
            "1/9", "1/8", "1/7", "1/6", "1/5", "1/4", "1/3", "1/2",
            "1",
            "2", "3", "4", "5", "6", "7", "8", "9"
        };

        private static readonly double[] SaatyNumericValues = new double[]
        {
            1.0 / 9.0, 1.0 / 8.0, 1.0 / 7.0, 1.0 / 6.0, 1.0 / 5.0, 1.0 / 4.0, 1.0 / 3.0, 1.0 / 2.0,
            1.0,
            2.0, 3.0, 4.0, 5.0, 6.0, 7.0, 8.0, 9.0
        };

        // Bảng chỉ số ngẫu nhiên RI theo Saaty (SRS mục 3.1.5: n = 3..10; mở rộng 11..15).
        private static readonly Dictionary<int, double> RandomIndexTable = new Dictionary<int, double>
        {
            { 1, 0.00 },
            { 2, 0.00 },
            { 3, 0.58 },
            { 4, 0.90 },
            { 5, 1.12 },
            { 6, 1.24 },
            { 7, 1.32 },
            { 8, 1.41 },
            { 9, 1.45 },
            { 10, 1.49 },
            { 11, 1.51 },
            { 12, 1.48 },
            { 13, 1.56 },
            { 14, 1.57 },
            { 15, 1.59 }
        };

        public static double GetRandomIndex(int n)
        {
            if (n <= 2) return 0.0;
            double ri;
            if (RandomIndexTable.TryGetValue(n, out ri)) return ri;
            return 1.59;
        }

        /// <summary>Đọc chuỗi giá trị thuộc thang Saaty (1/9..1..9). Trả về false nếu rỗng hoặc ngoài thang.</summary>
        public static bool TryParseSaatyValue(string rawText, out double value, out string normalizedLabel)
        {
            value = 0.0;
            normalizedLabel = string.Empty;

            if (string.IsNullOrWhiteSpace(rawText)) return false;

            string cleaned = rawText.Trim().Replace(" ", string.Empty);

            for (int i = 0; i < SaatyScaleItems.Length; i++)
            {
                if (string.Equals(cleaned, SaatyScaleItems[i], StringComparison.OrdinalIgnoreCase))
                {
                    value = SaatyNumericValues[i];
                    normalizedLabel = SaatyScaleItems[i];
                    return true;
                }
            }

            // Hỗ trợ trường hợp chuỗi phân số như "1/3" có khoảng trắng đã bị loại hoặc số thực tương đương chính xác.
            double numeric;
            if (TryParseFlexibleDouble(cleaned, out numeric))
            {
                int matchIndex = FindMatchingSaatyIndex(numeric);
                if (matchIndex >= 0)
                {
                    value = SaatyNumericValues[matchIndex];
                    normalizedLabel = SaatyScaleItems[matchIndex];
                    return true;
                }
            }

            return false;
        }

        /// <summary>Tìm nhãn thang Saaty khớp chính xác (hoặc gần nhất khi đọc tệp cũ).</summary>
        public static bool TryFormatSaatyLabel(double value, out string label)
        {
            label = string.Empty;
            if (double.IsNaN(value) || double.IsInfinity(value) || value <= 0.0) return false;

            int exactIndex = FindMatchingSaatyIndex(value);
            if (exactIndex >= 0)
            {
                label = SaatyScaleItems[exactIndex];
                return true;
            }

            return false;
        }

        public static string FormatSaatyLabel(double value)
        {
            string exact;
            if (TryFormatSaatyLabel(value, out exact)) return exact;
            return value.ToString("0.###", ViCulture);
        }

        public static string InverseLabel(string saatyLabel)
        {
            string cleaned = (saatyLabel ?? string.Empty).Trim();
            if (cleaned == "1") return "1";
            if (cleaned.StartsWith("1/")) return cleaned.Substring(2);
            if (!string.IsNullOrEmpty(cleaned)) return "1/" + cleaned;
            return string.Empty;
        }

        /// <summary>
        /// Tính vector trọng số AHP, λmax, CI, CR và cặp mâu thuẫn nhất từ ma trận n×n
        /// (chỉ cần điền chính xác nửa tam giác trên; nửa dưới và đường chéo được tự điền lại).
        /// </summary>
        public static AhpCalculationResult Calculate(double[][] inputMatrix)
        {
            if (inputMatrix == null || inputMatrix.Length < 2)
            {
                throw new ArgumentException("Cần ít nhất 2 tiêu chí nhân tố để tính trọng số AHP.", nameof(inputMatrix));
            }

            int n = inputMatrix.Length;
            var matrix = new double[n][];
            for (int i = 0; i < n; i++)
            {
                if (inputMatrix[i] == null || inputMatrix[i].Length != n)
                {
                    throw new ArgumentException("Ma trận so sánh cặp phải là ma trận vuông n×n.", nameof(inputMatrix));
                }
                matrix[i] = new double[n];
                matrix[i][i] = 1.0;
            }

            for (int i = 0; i < n; i++)
            {
                for (int j = i + 1; j < n; j++)
                {
                    double aij = inputMatrix[i][j];
                    if (double.IsNaN(aij) || double.IsInfinity(aij) ||
                        aij < MinSaatyValue - ValueMatchTolerance ||
                        aij > MaxSaatyValue + ValueMatchTolerance)
                    {
                        throw new ArgumentOutOfRangeException(
                            nameof(inputMatrix),
                            string.Format("Giá trị tại ô ({0}, {1}) nằm ngoài thang Saaty (1/9 – 9).", i + 1, j + 1));
                    }

                    matrix[i][j] = aij;
                    matrix[j][i] = 1.0 / aij;
                }
            }

            // Bước 1: Trung bình nhân từng hàng (dùng exp(mean(ln)) để tránh tràn số khi n lớn).
            var geometricMeans = new double[n];
            double sumGeo = 0.0;
            for (int i = 0; i < n; i++)
            {
                double sumLog = 0.0;
                for (int j = 0; j < n; j++)
                {
                    sumLog += Math.Log(matrix[i][j]);
                }
                double gm = Math.Exp(sumLog / n);
                geometricMeans[i] = gm;
                sumGeo += gm;
            }

            // Bước 2: Chuẩn hóa để tổng trọng số bằng 1.
            var weights = new double[n];
            for (int i = 0; i < n; i++)
            {
                weights[i] = geometricMeans[i] / sumGeo;
            }

            // Bước 3: Tính λmax = (1/n) * Σ[(A·w)_i / w_i].
            double lambdaMax = 0.0;
            for (int i = 0; i < n; i++)
            {
                double awi = 0.0;
                for (int j = 0; j < n; j++)
                {
                    awi += matrix[i][j] * weights[j];
                }
                lambdaMax += awi / weights[i];
            }
            lambdaMax /= n;

            // Bước 4: Tính CI, RI, CR.
            double ci = 0.0;
            double ri = GetRandomIndex(n);
            double cr = 0.0;
            if (n >= 3)
            {
                ci = (lambdaMax - n) / (n - 1);
                if (ci < 0.0 && ci > -1e-9) ci = 0.0;
                cr = ri > 0.0 ? ci / ri : 0.0;
            }

            AhpConflictPair conflict = n >= 3 ? FindMostInconsistentPair(matrix, weights) : null;

            return new AhpCalculationResult
            {
                Matrix = matrix,
                Weights = weights,
                LambdaMax = lambdaMax,
                CI = ci,
                RI = ri,
                CR = cr,
                IsConsistent = n <= 2 || cr < ConsistencyThreshold,
                MostInconsistentPair = conflict
            };
        }

        /// <summary>Tìm cặp (i, j) có độ lệch |ln(a_ij · w_j / w_i)| lớn nhất (KK).</summary>
        public static AhpConflictPair FindMostInconsistentPair(double[][] matrix, double[] weights)
        {
            if (matrix == null || weights == null || matrix.Length < 3 || weights.Length != matrix.Length)
            {
                return null;
            }

            int n = matrix.Length;
            int bestI = -1;
            int bestJ = -1;
            double maxAbsLog = -1.0;

            for (int i = 0; i < n; i++)
            {
                for (int j = i + 1; j < n; j++)
                {
                    double aij = matrix[i][j];
                    if (aij <= 0.0 || weights[i] <= 0.0 || weights[j] <= 0.0) continue;

                    double absLog = Math.Abs(Math.Log(aij * weights[j] / weights[i]));
                    if (absLog > maxAbsLog)
                    {
                        maxAbsLog = absLog;
                        bestI = i;
                        bestJ = j;
                    }
                }
            }

            if (bestI < 0) return null;

            double value = matrix[bestI][bestJ];
            return new AhpConflictPair
            {
                RowIndex = bestI,
                ColIndex = bestJ,
                MatrixValue = value,
                MatrixLabel = FormatSaatyLabel(value),
                WeightRatio = weights[bestI] / weights[bestJ],
                DeviationFactor = Math.Exp(maxAbsLog)
            };
        }

        /// <summary>Kiểm tra danh sách trọng số nhập trực tiếp (0 ≤ w_i ≤ 1 và |Σw_i − 1| ≤ 0,001).</summary>
        public static bool ValidateDirectWeights(
            IList<string> rawTexts,
            out double[] weights,
            out double sum,
            out int errorRowIndex,
            out string errorMessage)
        {
            weights = null;
            sum = 0.0;
            errorRowIndex = -1;
            errorMessage = string.Empty;

            if (rawTexts == null || rawTexts.Count < 2)
            {
                errorMessage = "Cần ít nhất 2 tiêu chí nhân tố để xác định trọng số.";
                return false;
            }

            var parsed = new double[rawTexts.Count];
            for (int i = 0; i < rawTexts.Count; i++)
            {
                string raw = (rawTexts[i] ?? string.Empty).Trim();
                if (string.IsNullOrEmpty(raw))
                {
                    errorRowIndex = i;
                    errorMessage = string.Format("Chưa nhập trọng số tại dòng {0}.", i + 1);
                    return false;
                }

                double w;
                if (!TryParseFlexibleDouble(raw, out w) || double.IsNaN(w) || double.IsInfinity(w))
                {
                    errorRowIndex = i;
                    errorMessage = string.Format("Trọng số '{0}' tại dòng {1} không phải số hợp lệ.", raw, i + 1);
                    return false;
                }

                if (w < 0.0 || w > 1.0)
                {
                    errorRowIndex = i;
                    errorMessage = string.Format(
                        "Trọng số tại dòng {0} phải nằm trong đoạn [0; 1].",
                        i + 1);
                    return false;
                }

                parsed[i] = w;
                sum += w;
            }

            weights = parsed;
            if (Math.Abs(sum - 1.0) > DirectSumTolerance)
            {
                errorMessage = string.Format(
                    ViCulture,
                    "Tổng trọng số Σwi = {0:0.####} ≠ 1 (sai số cho phép ±{1:0.###}). Vui lòng điều chỉnh.",
                    sum,
                    DirectSumTolerance);
                return false;
            }

            return true;
        }

        public static AhpResult CreateAhpResult(IList<string> factorCodes, AhpCalculationResult calc)
        {
            if (factorCodes == null) throw new ArgumentNullException(nameof(factorCodes));
            if (calc == null) throw new ArgumentNullException(nameof(calc));

            return new AhpResult
            {
                InputMethod = "AHP",
                FactorCodes = factorCodes.ToList(),
                Weights = calc.Weights.ToList(),
                PairwiseMatrix = CloneMatrix(calc.Matrix),
                LambdaMax = calc.LambdaMax,
                CI = calc.CI,
                CR = calc.CR
            };
        }

        public static AhpResult CreateDirectResult(IList<string> factorCodes, double[] weights)
        {
            if (factorCodes == null) throw new ArgumentNullException(nameof(factorCodes));
            if (weights == null) throw new ArgumentNullException(nameof(weights));

            return new AhpResult
            {
                InputMethod = "TrucTiep",
                FactorCodes = factorCodes.ToList(),
                Weights = weights.ToList(),
                PairwiseMatrix = null,
                LambdaMax = null,
                CI = null,
                CR = null
            };
        }

        public static bool FactorCodesMatch(AhpResult ahp, IList<Criterion> factors)
        {
            if (ahp == null || ahp.FactorCodes == null || factors == null) return false;
            if (ahp.FactorCodes.Count != factors.Count) return false;

            for (int i = 0; i < factors.Count; i++)
            {
                if (!string.Equals(ahp.FactorCodes[i], factors[i].Code, StringComparison.OrdinalIgnoreCase))
                {
                    return false;
                }
            }
            return true;
        }

        public static bool TryParseFlexibleDouble(string text, out double value)
        {
            value = 0.0;
            if (string.IsNullOrWhiteSpace(text)) return false;

            string cleaned = text.Trim().Replace(" ", string.Empty);
            if (double.TryParse(cleaned, NumberStyles.Float, ViCulture, out value)) return true;
            if (double.TryParse(cleaned, NumberStyles.Float, CultureInfo.InvariantCulture, out value)) return true;

            string dotNormalized = cleaned.Replace(',', '.');
            return double.TryParse(dotNormalized, NumberStyles.Float, CultureInfo.InvariantCulture, out value);
        }

        private static int FindMatchingSaatyIndex(double value)
        {
            for (int i = 0; i < SaatyNumericValues.Length; i++)
            {
                double expected = SaatyNumericValues[i];
                double relDiff = Math.Abs(value - expected) / Math.Max(expected, 1.0);
                if (relDiff <= ValueMatchTolerance || Math.Abs(value - expected) <= ValueMatchTolerance)
                {
                    return i;
                }
            }
            return -1;
        }

        private static double[][] CloneMatrix(double[][] matrix)
        {
            if (matrix == null) return null;
            var clone = new double[matrix.Length][];
            for (int i = 0; i < matrix.Length; i++)
            {
                clone[i] = matrix[i] != null ? (double[])matrix[i].Clone() : null;
            }
            return clone;
        }
    }
}
