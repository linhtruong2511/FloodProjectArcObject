using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using FloodProject.Models;

namespace FloodProject.Services
{
    /// <summary>Một dòng dữ liệu thô đọc từ bảng ngưỡng trên giao diện.</summary>
    public sealed class ThresholdRowInput
    {
        public int RowIndex { get; set; }
        public string FromText { get; set; }
        public string ToText { get; set; }
        public string ScoreText { get; set; }
    }

    /// <summary>Kết quả kiểm tra dữ liệu tiêu chí hoặc bảng ngưỡng (luồng thay thế 2a, 2b của UC11.1).</summary>
    public sealed class CriteriaValidationResult
    {
        public bool IsValid { get; set; }
        public string ErrorMessage { get; set; }
        public string ErrorField { get; set; }
        public int? ErrorRowIndex { get; set; }
        public List<ThresholdRange> ParsedThresholds { get; set; } = new List<ThresholdRange>();

        public static CriteriaValidationResult Ok(List<ThresholdRange> thresholds = null)
        {
            return new CriteriaValidationResult
            {
                IsValid = true,
                ParsedThresholds = thresholds ?? new List<ThresholdRange>()
            };
        }

        public static CriteriaValidationResult Fail(string message, string field = null, int? rowIndex = null)
        {
            return new CriteriaValidationResult
            {
                IsValid = false,
                ErrorMessage = message,
                ErrorField = field,
                ErrorRowIndex = rowIndex
            };
        }
    }

    /// <summary>Kiểm tra tính hợp lệ của tiêu chí và bảng ngưỡng (UC11.1: 2a, 2b).</summary>
    public static class CriteriaValidationService
    {
        public static CriteriaValidationResult ValidateCriterion(
            Criterion candidate,
            IList<ThresholdRowInput> thresholdRows,
            IEnumerable<Criterion> existingCriteria,
            string originalCode)
        {
            if (candidate == null)
            {
                return CriteriaValidationResult.Fail("Dữ liệu tiêu chí không hợp lệ.");
            }

            string code = (candidate.Code ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(code))
            {
                return CriteriaValidationResult.Fail("Vui lòng nhập mã tiêu chí.", "Code");
            }

            if (code.IndexOf(' ') >= 0)
            {
                return CriteriaValidationResult.Fail("Mã tiêu chí không được chứa khoảng trắng.", "Code");
            }

            bool isDuplicate = (existingCriteria ?? Enumerable.Empty<Criterion>()).Any(c =>
                string.Equals(c.Code, code, StringComparison.OrdinalIgnoreCase) &&
                (string.IsNullOrEmpty(originalCode) ||
                 !string.Equals(c.Code, originalCode, StringComparison.OrdinalIgnoreCase)));

            if (isDuplicate)
            {
                return CriteriaValidationResult.Fail(
                    string.Format("Mã tiêu chí '{0}' đã tồn tại trong kịch bản.", code),
                    "Code");
            }

            string name = (candidate.Name ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(name))
            {
                return CriteriaValidationResult.Fail("Vui lòng nhập tên tiêu chí.", "Name");
            }

            string sourceLayer = (candidate.SourceLayer ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(sourceLayer))
            {
                return CriteriaValidationResult.Fail("Vui lòng chọn lớp nguồn trên bản đồ.", "SourceLayer");
            }

            bool requiresThresholds =
                candidate.Type == CriterionType.RangBuoc ||
                candidate.Standardization == StandardizationMethod.PhanLoaiLai;

            if (!requiresThresholds)
            {
                return CriteriaValidationResult.Ok(new List<ThresholdRange>());
            }

            return ValidateThresholds(thresholdRows, candidate.Type);
        }

        public static CriteriaValidationResult ValidateThresholds(
            IList<ThresholdRowInput> rows,
            CriterionType type)
        {
            if (rows == null || rows.Count == 0)
            {
                return CriteriaValidationResult.Fail(
                    "Bảng ngưỡng phải có ít nhất một khoảng giá trị.",
                    "Threshold");
            }

            var parsedItems = new List<Tuple<int, ThresholdRange>>();
            bool isConstraint = type == CriterionType.RangBuoc;
            int minScore = isConstraint ? 0 : 1;
            int maxScore = isConstraint ? 1 : 5;

            foreach (ThresholdRowInput row in rows)
            {
                int displayRow = row.RowIndex + 1;
                if (string.IsNullOrWhiteSpace(row.FromText))
                {
                    return CriteriaValidationResult.Fail(
                        string.Format("Dòng {0}: thiếu giá trị 'Từ'.", displayRow),
                        "Threshold",
                        row.RowIndex);
                }

                double fromValue;
                if (!TryParseFiniteDouble(row.FromText, out fromValue))
                {
                    return CriteriaValidationResult.Fail(
                        string.Format("Dòng {0}: giá trị 'Từ' không hợp lệ.", displayRow),
                        "Threshold",
                        row.RowIndex);
                }

                if (string.IsNullOrWhiteSpace(row.ToText))
                {
                    return CriteriaValidationResult.Fail(
                        string.Format("Dòng {0}: thiếu giá trị 'Đến' (nhập số hoặc chọn ∞ nếu không giới hạn).", displayRow),
                        "Threshold",
                        row.RowIndex);
                }

                double? toValue;
                if (!TryParseUpperBound(row.ToText, out toValue))
                {
                    return CriteriaValidationResult.Fail(
                        string.Format("Dòng {0}: giá trị 'Đến' không hợp lệ (nhập số hoặc chọn ∞).", displayRow),
                        "Threshold",
                        row.RowIndex);
                }

                if (toValue.HasValue && toValue.Value <= fromValue)
                {
                    return CriteriaValidationResult.Fail(
                        string.Format("Dòng {0}: giá trị 'Đến' phải lớn hơn giá trị 'Từ'.", displayRow),
                        "Threshold",
                        row.RowIndex);
                }

                string scoreText = (row.ScoreText ?? string.Empty).Trim();
                if (string.IsNullOrEmpty(scoreText))
                {
                    return CriteriaValidationResult.Fail(
                        string.Format("Dòng {0}: thiếu giá trị điểm.", displayRow),
                        "Threshold",
                        row.RowIndex);
                }

                int score;
                if (!int.TryParse(scoreText, NumberStyles.Integer, CultureInfo.InvariantCulture, out score) ||
                    score < minScore || score > maxScore)
                {
                    string expected = isConstraint ? "0 hoặc 1" : "số nguyên từ 1 đến 5";
                    return CriteriaValidationResult.Fail(
                        string.Format("Dòng {0}: điểm phải là {1}.", displayRow, expected),
                        "Threshold",
                        row.RowIndex);
                }

                parsedItems.Add(Tuple.Create(row.RowIndex, new ThresholdRange
                {
                    FromValue = fromValue,
                    ToValue = toValue,
                    Score = score
                }));
            }

            // Kiểm tra thứ tự liên tục, chồng lấn và bỏ sót theo đúng bảng người dùng nhập
            const double epsilon = 1e-9;
            for (int i = 0; i < parsedItems.Count - 1; i++)
            {
                ThresholdRange current = parsedItems[i].Item2;
                int nextRowIndex = parsedItems[i + 1].Item1;
                ThresholdRange next = parsedItems[i + 1].Item2;
                int nextDisplayRow = nextRowIndex + 1;

                if (!current.ToValue.HasValue)
                {
                    return CriteriaValidationResult.Fail(
                        string.Format(
                            "Dòng {0}: không được thêm khoảng sau khoảng đã kết thúc bằng ∞ (dòng {1}).",
                            nextDisplayRow,
                            parsedItems[i].Item1 + 1),
                        "Threshold",
                        nextRowIndex);
                }

                double gap = next.FromValue - current.ToValue.Value;
                if (gap < -epsilon)
                {
                    return CriteriaValidationResult.Fail(
                        string.Format(
                            "Dòng {0}: khoảng [{1}, {2}) bị chồng lấn với dòng {3} ([{4}, {5})).",
                            nextDisplayRow,
                            next.FormatFrom(),
                            next.FormatTo(),
                            parsedItems[i].Item1 + 1,
                            current.FormatFrom(),
                            current.FormatTo()),
                        "Threshold",
                        nextRowIndex);
                }

                if (gap > epsilon)
                {
                    return CriteriaValidationResult.Fail(
                        string.Format(
                            "Dòng {0}: bỏ sót khoảng giá trị từ {1} đến {2} so với dòng {3}.",
                            nextDisplayRow,
                            current.FormatTo(),
                            next.FormatFrom(),
                            parsedItems[i].Item1 + 1),
                        "Threshold",
                        nextRowIndex);
                }
            }

            return CriteriaValidationResult.Ok(parsedItems.Select(p => p.Item2).ToList());
        }

        public static bool TryParseFiniteDouble(string text, out double value)
        {
            value = 0;
            if (string.IsNullOrWhiteSpace(text)) return false;

            string normalized = text.Trim().Replace(',', '.');
            return double.TryParse(
                       normalized,
                       NumberStyles.Float,
                       CultureInfo.InvariantCulture,
                       out value) &&
                   !double.IsNaN(value) &&
                   !double.IsInfinity(value);
        }

        public static bool TryParseUpperBound(string text, out double? value)
        {
            value = null;
            if (string.IsNullOrWhiteSpace(text)) return false;

            string trimmed = text.Trim();
            if (trimmed == "∞" ||
                trimmed == "+∞" ||
                string.Equals(trimmed, "inf", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(trimmed, "+inf", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(trimmed, "infinity", StringComparison.OrdinalIgnoreCase))
            {
                value = null;
                return true;
            }

            double parsed;
            if (!TryParseFiniteDouble(trimmed, out parsed)) return false;

            value = parsed;
            return true;
        }
    }
}
