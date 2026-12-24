using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using ESRI.ArcGIS.Carto;
using ESRI.ArcGIS.Geodatabase;
using FloodProject.Utils;

namespace FloodProject.Services
{
    /// <summary>Kết quả kiểm tra hợp lệ của một giá trị thuộc tính trước khi lưu (UC05.3 / NT-16).</summary>
    public sealed class AttributeValidationResult
    {
        public bool IsValid { get; set; }
        public object ParsedDbValue { get; set; }
        public string ErrorMessage { get; set; }

        public static AttributeValidationResult Ok(object dbValue)
        {
            return new AttributeValidationResult
            {
                IsValid = true,
                ParsedDbValue = dbValue ?? DBNull.Value,
                ErrorMessage = null
            };
        }

        public static AttributeValidationResult Fail(string message)
        {
            return new AttributeValidationResult
            {
                IsValid = false,
                ParsedDbValue = null,
                ErrorMessage = message
            };
        }
    }

    /// <summary>
    /// Nghiệp vụ kiểm tra hợp lệ và ghi dữ liệu chỉnh sửa thuộc tính cho UC05.3 / NT-16
    /// (kiểu dữ liệu, trường bắt buộc, độ dài chuỗi, CodedValueDomain, RangeDomain, giao dịch edit).
    /// </summary>
    public static class AttributeEditService
    {
        public const string NullDomainKey = "\u0001__NULL__";

        public const string InvalidLayerError = "Lớp vector không hợp lệ hoặc đã mất nguồn dữ liệu.";
        public const string NoOidError = "Lớp dữ liệu không có trường mã định danh (OID) nên không hỗ trợ chỉnh sửa trực tiếp.";
        public const string NoEditableFieldsError = "Lớp dữ liệu không có trường thuộc tính nào có thể chỉnh sửa.";
        public const string FeatureNotFoundErrorFormat = "Không tìm thấy đối tượng có OBJECTID = {0}.";
        public const string UnsavedChangesPrompt =
            "Bảng thuộc tính đang có thay đổi chưa lưu.\nBạn có muốn lưu thay đổi trước khi tiếp tục không?";
        public const string SelectSingleFeaturePrompt =
            "Vui lòng chọn đúng 1 đối tượng để sửa thuộc tính trên Form.";

        private static readonly CultureInfo ViCulture = CultureInfo.GetCultureInfo("vi-VN");

        private static readonly string[] DateInputFormats =
        {
            "dd/MM/yyyy",
            "d/M/yyyy",
            "dd/MM/yyyy HH:mm",
            "dd/MM/yyyy HH:mm:ss",
            "d/M/yyyy H:mm",
            "d/M/yyyy H:mm:ss",
            "yyyy-MM-dd",
            "yyyy-MM-dd HH:mm",
            "yyyy-MM-dd HH:mm:ss",
            "yyyy-MM-ddTHH:mm:ss",
            "MM/dd/yyyy",
            "M/d/yyyy"
        };

        /// <summary>Chuẩn hóa giá trị mã CodedValueDomain thành khóa chuỗi duy nhất để binding ComboBox ổn định.</summary>
        public static string ToDomainKey(object rawValue)
        {
            if (rawValue == null || rawValue == DBNull.Value)
            {
                return NullDomainKey;
            }

            if (rawValue is string s)
            {
                return s;
            }

            if (rawValue is DateTime dt)
            {
                return dt.ToString("o", CultureInfo.InvariantCulture);
            }

            if (rawValue is double d)
            {
                return d.ToString("R", CultureInfo.InvariantCulture);
            }

            if (rawValue is float f)
            {
                return f.ToString("R", CultureInfo.InvariantCulture);
            }

            return Convert.ToString(rawValue, CultureInfo.InvariantCulture) ?? NullDomainKey;
        }

        public static bool IsNullInput(object rawInput)
        {
            if (rawInput == null || rawInput == DBNull.Value) return true;
            if (rawInput is string s)
            {
                return string.IsNullOrWhiteSpace(s) || string.Equals(s, NullDomainKey, StringComparison.Ordinal);
            }
            return false;
        }

        /// <summary>Mô tả ngắn gọn ràng buộc của trường để hiển thị tooltip/gợi ý.</summary>
        public static string BuildFieldConstraintHint(AttributeFieldInfo field)
        {
            if (field == null) return string.Empty;

            var parts = new List<string> { field.Name + " (" + field.TypeLabel + ")" };

            if (field.IsRequired)
            {
                parts.Add("Bắt buộc");
            }

            if (field.FieldType == esriFieldType.esriFieldTypeString && field.Length > 0)
            {
                parts.Add("Tối đa " + field.Length + " ký tự");
            }

            if (field.HasCodedDomain)
            {
                parts.Add("Miền danh mục" + (string.IsNullOrWhiteSpace(field.DomainName) ? string.Empty : ": " + field.DomainName));
            }
            else if (field.HasRangeDomain)
            {
                parts.Add(string.Format(
                    "Miền: {0} – {1}",
                    FormatBound(field.RangeMin, field.FieldType),
                    FormatBound(field.RangeMax, field.FieldType)));
            }

            if (!field.CanEdit && !field.IsOid)
            {
                parts.Add("Chỉ đọc");
            }

            return string.Join(" | ", parts);
        }

        /// <summary>
        /// Kiểm tra một giá trị nhập vào (từ ô DataGridView hoặc control trên Form) theo:
        /// kiểu dữ liệu, trường bắt buộc, độ dài chuỗi, CodedValueDomain và RangeDomain.
        /// </summary>
        public static AttributeValidationResult ValidateValue(AttributeFieldInfo field, object rawInput)
        {
            if (field == null)
            {
                return AttributeValidationResult.Fail("Trường dữ liệu không hợp lệ.");
            }

            if (!field.CanEdit)
            {
                return AttributeValidationResult.Fail(
                    string.Format("Trường \"{0}\" là trường hệ thống hoặc chỉ đọc, không thể sửa.", field.DisplayName));
            }

            // Miền danh mục (CodedValueDomain)
            if (field.HasCodedDomain)
            {
                return ValidateCodedDomainValue(field, rawInput);
            }

            // Trường rỗng / NULL
            if (IsNullInput(rawInput))
            {
                if (field.IsRequired)
                {
                    return AttributeValidationResult.Fail(
                        string.Format("Trường \"{0}\" là bắt buộc, không được để trống.", field.DisplayName));
                }
                return AttributeValidationResult.Ok(DBNull.Value);
            }

            // Kiểm tra và chuyển đổi theo kiểu dữ liệu
            object parsed;
            string typeError;
            if (!TryParseByFieldType(field, rawInput, out parsed, out typeError))
            {
                return AttributeValidationResult.Fail(typeError);
            }

            // Kiểm tra RangeDomain nếu có
            if (field.HasRangeDomain)
            {
                string rangeError;
                if (!ValidateRangeDomain(field, parsed, out rangeError))
                {
                    return AttributeValidationResult.Fail(rangeError);
                }
            }

            return AttributeValidationResult.Ok(parsed);
        }

        private static AttributeValidationResult ValidateCodedDomainValue(AttributeFieldInfo field, object rawInput)
        {
            if (IsNullInput(rawInput))
            {
                if (field.IsRequired)
                {
                    return AttributeValidationResult.Fail(
                        string.Format("Trường \"{0}\" là bắt buộc, vui lòng chọn một giá trị trong danh mục.", field.DisplayName));
                }
                return AttributeValidationResult.Ok(DBNull.Value);
            }

            string key = ToDomainKey(rawInput);
            CodedDomainOption matched = field.CodedValues.FirstOrDefault(
                opt => !opt.IsEmptyOption && string.Equals(opt.CodeKey, key, StringComparison.Ordinal));

            if (matched == null && field.FieldType == esriFieldType.esriFieldTypeString)
            {
                // Cho phép tìm không phân biệt hoa thường? Không, domain coded string trong GDB phân biệt chính xác mã.
                // Vẫn thử khớp nếu người dùng gõ nhãn hiển thị (DisplayName) trên lưới.
                matched = field.CodedValues.FirstOrDefault(
                    opt => !opt.IsEmptyOption && string.Equals(opt.DisplayName, Convert.ToString(rawInput, CultureInfo.CurrentCulture), StringComparison.OrdinalIgnoreCase));
            }

            if (matched == null)
            {
                return AttributeValidationResult.Fail(
                    string.Format("Giá trị tại trường \"{0}\" không thuộc miền giá trị cho phép.", field.DisplayName));
            }

            object parsed;
            string typeError;
            if (!TryParseByFieldType(field, matched.RawValue, out parsed, out typeError))
            {
                return AttributeValidationResult.Fail(typeError);
            }

            return AttributeValidationResult.Ok(parsed);
        }

        private static bool TryParseByFieldType(
            AttributeFieldInfo field,
            object rawInput,
            out object parsed,
            out string errorMessage)
        {
            parsed = null;
            errorMessage = null;

            switch (field.FieldType)
            {
                case esriFieldType.esriFieldTypeString:
                {
                    string text = Convert.ToString(rawInput, CultureInfo.CurrentCulture) ?? string.Empty;
                    if (field.IsRequired && string.IsNullOrWhiteSpace(text))
                    {
                        errorMessage = string.Format("Trường \"{0}\" là bắt buộc, không được để trống.", field.DisplayName);
                        return false;
                    }
                    if (field.Length > 0 && text.Length > field.Length)
                    {
                        errorMessage = string.Format(
                            "Trường \"{0}\" vượt quá độ dài cho phép ({1}/{2} ký tự).",
                            field.DisplayName,
                            text.Length,
                            field.Length);
                        return false;
                    }
                    parsed = text;
                    return true;
                }

                case esriFieldType.esriFieldTypeSmallInteger:
                {
                    double numeric;
                    if (!TryParseDoubleFlexible(rawInput, out numeric))
                    {
                        errorMessage = string.Format("Trường \"{0}\" phải là số nguyên (Short).", field.DisplayName);
                        return false;
                    }
                    if (numeric != Math.Truncate(numeric) || numeric < short.MinValue || numeric > short.MaxValue)
                    {
                        errorMessage = string.Format(
                            "Trường \"{0}\" phải là số nguyên từ {1} đến {2}.",
                            field.DisplayName,
                            short.MinValue,
                            short.MaxValue);
                        return false;
                    }
                    parsed = (short)numeric;
                    return true;
                }

                case esriFieldType.esriFieldTypeInteger:
                {
                    double numeric;
                    if (!TryParseDoubleFlexible(rawInput, out numeric))
                    {
                        errorMessage = string.Format("Trường \"{0}\" phải là số nguyên (Long).", field.DisplayName);
                        return false;
                    }
                    if (numeric != Math.Truncate(numeric) || numeric < int.MinValue || numeric > int.MaxValue)
                    {
                        errorMessage = string.Format(
                            "Trường \"{0}\" phải là số nguyên từ {1} đến {2}.",
                            field.DisplayName,
                            int.MinValue.ToString("N0", ViCulture),
                            int.MaxValue.ToString("N0", ViCulture));
                        return false;
                    }
                    parsed = (int)numeric;
                    return true;
                }

                case esriFieldType.esriFieldTypeSingle:
                {
                    double numeric;
                    if (!TryParseDoubleFlexible(rawInput, out numeric))
                    {
                        errorMessage = string.Format("Trường \"{0}\" phải là số thực hợp lệ.", field.DisplayName);
                        return false;
                    }
                    float singleVal = (float)numeric;
                    if (!ArcComHelper.IsFinite(singleVal))
                    {
                        errorMessage = string.Format("Giá trị tại trường \"{0}\" vượt quá phạm vi số thực đơn (Float).", field.DisplayName);
                        return false;
                    }
                    parsed = singleVal;
                    return true;
                }

                case esriFieldType.esriFieldTypeDouble:
                {
                    double numeric;
                    if (!TryParseDoubleFlexible(rawInput, out numeric) || !ArcComHelper.IsFinite(numeric))
                    {
                        errorMessage = string.Format("Trường \"{0}\" phải là số thực hợp lệ.", field.DisplayName);
                        return false;
                    }
                    parsed = numeric;
                    return true;
                }

                case esriFieldType.esriFieldTypeDate:
                {
                    if (rawInput is DateTime dt)
                    {
                        parsed = dt;
                        return true;
                    }

                    string text = (Convert.ToString(rawInput, CultureInfo.CurrentCulture) ?? string.Empty).Trim();
                    DateTime parsedDate;
                    if (DateTime.TryParseExact(text, DateInputFormats, ViCulture, DateTimeStyles.None, out parsedDate)
                        || DateTime.TryParseExact(text, DateInputFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out parsedDate)
                        || DateTime.TryParse(text, ViCulture, DateTimeStyles.None, out parsedDate)
                        || DateTime.TryParse(text, CultureInfo.CurrentCulture, DateTimeStyles.None, out parsedDate))
                    {
                        parsed = parsedDate;
                        return true;
                    }

                    errorMessage = string.Format(
                        "Trường \"{0}\" phải là ngày giờ hợp lệ (ví dụ: 24/12/2026).",
                        field.DisplayName);
                    return false;
                }

                case esriFieldType.esriFieldTypeGUID:
                {
                    string text = (Convert.ToString(rawInput, CultureInfo.CurrentCulture) ?? string.Empty).Trim();
                    Guid g;
                    if (!Guid.TryParse(text, out g))
                    {
                        errorMessage = string.Format("Trường \"{0}\" phải là mã GUID hợp lệ.", field.DisplayName);
                        return false;
                    }
                    parsed = g.ToString("B").ToUpperInvariant();
                    return true;
                }

                default:
                    parsed = rawInput;
                    return true;
            }
        }

        private static bool TryParseDoubleFlexible(object rawInput, out double value)
        {
            value = 0;
            if (rawInput == null || rawInput == DBNull.Value) return false;

            if (rawInput is short s) { value = s; return true; }
            if (rawInput is int i) { value = i; return true; }
            if (rawInput is long l) { value = l; return true; }
            if (rawInput is float f) { value = f; return ArcComHelper.IsFinite(value); }
            if (rawInput is double d) { value = d; return ArcComHelper.IsFinite(value); }
            if (rawInput is decimal m) { value = (double)m; return true; }

            string text = Convert.ToString(rawInput, CultureInfo.CurrentCulture);
            if (string.IsNullOrWhiteSpace(text)) return false;
            text = text.Trim();

            // Ưu tiên Invariant (dấu chấm thập phân) và Culture hiện hành / vi-VN (dấu phẩy thập phân).
            // Tránh nhập nhằng dấu phân cách nghìn bằng cách chỉ dùng NumberStyles.Float.
            if (double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value) && ArcComHelper.IsFinite(value))
            {
                return true;
            }

            if (double.TryParse(text, NumberStyles.Float, ViCulture, out value) && ArcComHelper.IsFinite(value))
            {
                return true;
            }

            if (double.TryParse(text, NumberStyles.Float, CultureInfo.CurrentCulture, out value) && ArcComHelper.IsFinite(value))
            {
                return true;
            }

            return false;
        }

        private static bool ValidateRangeDomain(AttributeFieldInfo field, object parsedValue, out string errorMessage)
        {
            errorMessage = null;
            if (field == null || !field.HasRangeDomain || parsedValue == null || parsedValue == DBNull.Value)
            {
                return true;
            }

            if (field.FieldType == esriFieldType.esriFieldTypeDate)
            {
                if (parsedValue is DateTime dt)
                {
                    bool tooLow = field.RangeMin is DateTime minDt && dt < minDt;
                    bool tooHigh = field.RangeMax is DateTime maxDt && dt > maxDt;
                    if (tooLow || tooHigh)
                    {
                        errorMessage = string.Format(
                            "Trường \"{0}\" phải nằm trong khoảng từ {1} đến {2}.",
                            field.DisplayName,
                            FormatBound(field.RangeMin, field.FieldType),
                            FormatBound(field.RangeMax, field.FieldType));
                        return false;
                    }
                }
                return true;
            }

            double val;
            if (!TryParseDoubleFlexible(parsedValue, out val))
            {
                return true;
            }

            double minVal;
            double maxVal;
            bool hasMin = TryParseDoubleFlexible(field.RangeMin, out minVal);
            bool hasMax = TryParseDoubleFlexible(field.RangeMax, out maxVal);

            if ((hasMin && val < minVal) || (hasMax && val > maxVal))
            {
                errorMessage = string.Format(
                    "Giá trị tại trường \"{0}\" ngoài miền cho phép ({1} – {2}).",
                    field.DisplayName,
                    FormatBound(field.RangeMin, field.FieldType),
                    FormatBound(field.RangeMax, field.FieldType));
                return false;
            }

            return true;
        }

        private static string FormatBound(object bound, esriFieldType fieldType)
        {
            if (bound == null || bound == DBNull.Value) return "—";
            if (fieldType == esriFieldType.esriFieldTypeDate && bound is DateTime dt)
            {
                return dt.ToString("dd/MM/yyyy", ViCulture);
            }

            double num;
            if (TryParseDoubleFlexible(bound, out num))
            {
                if (fieldType == esriFieldType.esriFieldTypeInteger || fieldType == esriFieldType.esriFieldTypeSmallInteger)
                {
                    return num.ToString("N0", ViCulture);
                }
                return num.ToString("0.####", ViCulture);
            }

            return Convert.ToString(bound, ViCulture) ?? string.Empty;
        }

        /// <summary>Đọc toàn bộ giá trị thuộc tính hiện tại của một đối tượng theo OID (dùng cho FrmEditAttributes).</summary>
        public static bool TryLoadFeatureValues(
            IFeatureLayer layer,
            AttributeTableMetadata metadata,
            int oid,
            out Dictionary<string, object> valuesByFieldName,
            out string errorMessage)
        {
            valuesByFieldName = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
            errorMessage = null;

            if (!AttributeTableService.IsValidLayer(layer) || layer.FeatureClass == null || metadata == null)
            {
                errorMessage = InvalidLayerError;
                return false;
            }

            if (!metadata.HasOid)
            {
                errorMessage = NoOidError;
                return false;
            }

            IFeature feature = null;
            try
            {
                feature = layer.FeatureClass.GetFeature(oid);
                if (feature == null)
                {
                    errorMessage = string.Format(FeatureNotFoundErrorFormat, oid);
                    return false;
                }

                foreach (AttributeFieldInfo field in metadata.Fields)
                {
                    object raw = field.IsOid ? (object)feature.OID : SafeGetValue(feature, field.Index);
                    valuesByFieldName[field.Name] = raw == null ? DBNull.Value : raw;
                }

                return true;
            }
            catch (COMException ex)
            {
                errorMessage = string.Format("Không thể đọc thuộc tính của đối tượng OBJECTID = {0}.\nChi tiết: {1}", oid, ex.Message);
                return false;
            }
            catch (Exception ex)
            {
                errorMessage = string.Format("Không thể đọc thuộc tính của đối tượng OBJECTID = {0}.\nChi tiết: {1}", oid, ex.Message);
                return false;
            }
            finally
            {
                ArcComHelper.ReleaseComObject(feature);
            }
        }

        /// <summary>
        /// Ghi thay đổi thuộc tính của nhiều đối tượng (theo OID -> Dictionary[fieldName, validatedDbValue])
        /// trong một edit operation an toàn (UC05.3 / NT-16).
        /// </summary>
        public static bool TrySaveEdits(
            IFeatureLayer layer,
            AttributeTableMetadata metadata,
            IDictionary<int, Dictionary<string, object>> changesByOid,
            out int updatedFeatureCount,
            out int updatedCellCount,
            out string errorMessage)
        {
            updatedFeatureCount = 0;
            updatedCellCount = 0;
            errorMessage = null;

            if (!AttributeTableService.IsValidLayer(layer) || layer.FeatureClass == null || metadata == null)
            {
                errorMessage = InvalidLayerError;
                return false;
            }

            if (!metadata.HasOid)
            {
                errorMessage = NoOidError;
                return false;
            }

            if (changesByOid == null || changesByOid.Count == 0)
            {
                return true;
            }

            IFeatureClass featureClass = layer.FeatureClass;
            Dictionary<string, AttributeFieldInfo> fieldLookup = metadata.Fields.ToDictionary(
                f => f.Name,
                f => f,
                StringComparer.OrdinalIgnoreCase);

            // Kiểm tra trước toàn bộ giá trị trước khi mở giao dịch ghi dữ liệu.
            var validatedChanges = new Dictionary<int, List<KeyValuePair<AttributeFieldInfo, object>>>();
            foreach (KeyValuePair<int, Dictionary<string, object>> featureEntry in changesByOid)
            {
                if (featureEntry.Value == null || featureEntry.Value.Count == 0) continue;

                var fieldUpdates = new List<KeyValuePair<AttributeFieldInfo, object>>();
                foreach (KeyValuePair<string, object> cellEntry in featureEntry.Value)
                {
                    AttributeFieldInfo info;
                    if (!fieldLookup.TryGetValue(cellEntry.Key, out info))
                    {
                        errorMessage = string.Format("Không tìm thấy trường \"{0}\" trong lớp dữ liệu.", cellEntry.Key);
                        return false;
                    }

                    AttributeValidationResult vr = ValidateValue(info, cellEntry.Value);
                    if (!vr.IsValid)
                    {
                        errorMessage = string.Format("OBJECTID = {0}: {1}", featureEntry.Key, vr.ErrorMessage);
                        return false;
                    }

                    fieldUpdates.Add(new KeyValuePair<AttributeFieldInfo, object>(info, vr.ParsedDbValue));
                }

                if (fieldUpdates.Count > 0)
                {
                    validatedChanges[featureEntry.Key] = fieldUpdates;
                }
            }

            if (validatedChanges.Count == 0)
            {
                return true;
            }

            IWorkspaceEdit wsEdit = GetWorkspaceEdit(featureClass);
            bool startedEditing = false;
            bool startedOperation = false;

            try
            {
                if (wsEdit != null)
                {
                    if (!wsEdit.IsBeingEdited())
                    {
                        try
                        {
                            wsEdit.StartEditing(false);
                            startedEditing = true;
                        }
                        catch
                        {
                            startedEditing = false;
                        }
                    }

                    if (wsEdit.IsBeingEdited())
                    {
                        wsEdit.StartEditOperation();
                        startedOperation = true;
                    }
                }

                foreach (KeyValuePair<int, List<KeyValuePair<AttributeFieldInfo, object>>> entry in validatedChanges)
                {
                    int oid = entry.Key;
                    IFeature feature = null;
                    try
                    {
                        feature = featureClass.GetFeature(oid);
                        if (feature == null)
                        {
                            throw new InvalidOperationException(string.Format(FeatureNotFoundErrorFormat, oid));
                        }

                        foreach (KeyValuePair<AttributeFieldInfo, object> update in entry.Value)
                        {
                            object dbVal = update.Value ?? DBNull.Value;
                            feature.set_Value(update.Key.Index, dbVal);
                            updatedCellCount++;
                        }

                        feature.Store();
                        updatedFeatureCount++;
                    }
                    finally
                    {
                        ArcComHelper.ReleaseComObject(feature);
                    }
                }

                if (startedOperation && wsEdit != null)
                {
                    wsEdit.StopEditOperation();
                    startedOperation = false;
                }

                if (startedEditing && wsEdit != null)
                {
                    wsEdit.StopEditing(true);
                    startedEditing = false;
                }

                return true;
            }
            catch (COMException ex)
            {
                AbortEditSafely(wsEdit, startedOperation, startedEditing);
                errorMessage = FormatWriteComError(ex);
                return false;
            }
            catch (Exception ex)
            {
                AbortEditSafely(wsEdit, startedOperation, startedEditing);
                errorMessage = "Không thể lưu thay đổi thuộc tính.\nChi tiết: " + ex.Message;
                return false;
            }
        }

        private static object SafeGetValue(IFeature feature, int fieldIndex)
        {
            try
            {
                return feature.get_Value(fieldIndex);
            }
            catch
            {
                return DBNull.Value;
            }
        }

        private static IWorkspaceEdit GetWorkspaceEdit(IFeatureClass featureClass)
        {
            try
            {
                var dataset = featureClass as IDataset;
                return dataset != null ? dataset.Workspace as IWorkspaceEdit : null;
            }
            catch
            {
                return null;
            }
        }

        private static void AbortEditSafely(IWorkspaceEdit wsEdit, bool startedOperation, bool startedEditing)
        {
            if (wsEdit == null) return;
            try
            {
                if (startedOperation)
                {
                    wsEdit.AbortEditOperation();
                }
            }
            catch
            {
                // bỏ qua lỗi hoàn tác operation
            }

            try
            {
                if (startedEditing)
                {
                    wsEdit.StopEditing(false);
                }
            }
            catch
            {
                // bỏ qua lỗi đóng edit session
            }
        }

        private static string FormatWriteComError(COMException ex)
        {
            string msg = ex.Message ?? string.Empty;
            if (ex.ErrorCode == -2147216043 || msg.IndexOf("lock", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return "Không thể lưu thay đổi thuộc tính vì dữ liệu đang bị khóa bởi tiến trình hoặc cửa sổ khác.";
            }

            if (msg.IndexOf("read-only", StringComparison.OrdinalIgnoreCase) >= 0
                || msg.IndexOf("permission", StringComparison.OrdinalIgnoreCase) >= 0
                || msg.IndexOf("access", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return "Không thể lưu thay đổi thuộc tính vì nguồn dữ liệu đang ở chế độ chỉ đọc hoặc không có quyền ghi.";
            }

            return "Không thể lưu thay đổi thuộc tính.\nChi tiết: " + msg;
        }
    }
}
