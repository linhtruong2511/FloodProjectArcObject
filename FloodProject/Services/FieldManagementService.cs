using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using ESRI.ArcGIS.Carto;
using ESRI.ArcGIS.Geodatabase;
using ESRI.ArcGIS.Geometry;
using FloodProject.Utils;

namespace FloodProject.Services
{
    /// <summary>Loại đại lượng hình học cần tính toán cho trường số (UC05.2 / NT-15).</summary>
    public enum GeometryCalcKind
    {
        AreaSquareMeters,
        AreaHectares,
        LengthMeters
    }

    /// <summary>
    /// Cung cấp nghiệp vụ quản lý trường thuộc tính (thêm, xóa trường) và tự động tính toán
    /// diện tích (m², ha) / chiều dài (m) từ hình học (UC05.2 / NT-15).
    /// </summary>
    public static class FieldManagementService
    {
        public const int MaxFieldNameLength = 64;
        public const int MaxShapefileFieldNameLength = 10;
        public const int MinTextFieldLength = 1;
        public const int MaxTextFieldLength = 255;

        public const string InvalidLayerError = "Lớp vector không hợp lệ hoặc đã mất nguồn dữ liệu.";
        public const string InvalidFieldNameError =
            "Tên trường phải bắt đầu bằng chữ cái, không dấu, không khoảng trắng, chỉ gồm chữ cái, chữ số hoặc dấu gạch dưới (_), tối đa 64 ký tự.";
        public const string DuplicateFieldNameErrorFormat =
            "Tên trường \"{0}\" đã tồn tại trong lớp dữ liệu.";
        public const string ShapefileFieldNameLengthError =
            "Lớp Shapefile chỉ hỗ trợ tên trường tối đa 10 ký tự (không dấu, không khoảng trắng).";
        public const string InvalidTextLengthError =
            "Độ dài trường Text phải là số nguyên từ 1 đến 255.";
        public const string InvalidFieldTypeError =
            "Kiểu dữ liệu trường không hợp lệ.";
        public const string EditingSessionSchemaError =
            "Không thể thêm hoặc xóa trường khi lớp dữ liệu đang ở chế độ biên tập. Vui lòng kết thúc phiên biên tập trước.";
        public const string SystemFieldDeleteErrorFormat =
            "Không được xóa trường hệ thống ({0}).";
        public const string FieldNotFoundErrorFormat =
            "Không tìm thấy trường \"{0}\" trong lớp dữ liệu.";
        public const string NoFieldSelectedError =
            "Vui lòng chọn một cột (nhấp vào tiêu đề cột hoặc một ô thuộc trường cần xóa).";
        public const string PointGeometryNotSupportedError =
            "Lớp điểm không có diện tích hoặc chiều dài để tính toán.";
        public const string UnsupportedGeometryError =
            "Loại hình học của lớp này không hỗ trợ tính diện tích hoặc chiều dài.";
        public const string IncompatibleGeometryCalcError =
            "Đại lượng cần tính không phù hợp với loại hình học của lớp.";
        public const string NoEditableNumericFieldError =
            "Lớp chưa có trường số nào có thể ghi dữ liệu. Vui lòng thêm trường số (ví dụ: Double hoặc Float) trước khi tính hình học.";
        public const string NonEditableNumericTargetErrorFormat =
            "Trường \"{0}\" không phải trường số có thể ghi dữ liệu.";
        public const string NoSelectedFeaturesError =
            "Chưa có đối tượng nào đang chọn để tính toán.";

        private static readonly Regex ValidFieldNameRegex =
            new Regex(@"^[A-Za-z][A-Za-z0-9_]*$", RegexOptions.Compiled);

        private static readonly HashSet<string> SystemFieldNames =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "OBJECTID",
                "FID",
                "SHAPE",
                "SHAPE_LENGTH",
                "SHAPE_LEN",
                "SHAPE_AREA",
                "SHAPE.STAREA()",
                "SHAPE.STLENGTH()",
                "GLOBALID"
            };

        public static bool IsShapefile(IFeatureClass featureClass)
        {
            if (featureClass == null) return false;
            try
            {
                var dataset = featureClass as IDataset;
                IWorkspace workspace = dataset != null ? dataset.Workspace : null;
                return workspace != null && workspace.Type == esriWorkspaceType.esriFileSystemWorkspace;
            }
            catch
            {
                return false;
            }
        }

        public static bool IsSystemField(IFeatureClass featureClass, IField field)
        {
            if (field == null) return true;

            esriFieldType type = field.Type;
            if (type == esriFieldType.esriFieldTypeOID
                || type == esriFieldType.esriFieldTypeGeometry
                || type == esriFieldType.esriFieldTypeGlobalID
                || type == esriFieldType.esriFieldTypeRaster
                || type == esriFieldType.esriFieldTypeBlob
                || type == esriFieldType.esriFieldTypeXML)
            {
                return true;
            }

            if (field.Required || !field.Editable)
            {
                return true;
            }

            string name = field.Name ?? string.Empty;
            if (SystemFieldNames.Contains(name))
            {
                return true;
            }

            if (featureClass != null)
            {
                if (featureClass.HasOID && string.Equals(name, featureClass.OIDFieldName, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }

                if (string.Equals(name, featureClass.ShapeFieldName, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }

                try
                {
                    IField lengthField = featureClass.LengthField;
                    if (lengthField != null && string.Equals(name, lengthField.Name, StringComparison.OrdinalIgnoreCase))
                    {
                        return true;
                    }
                }
                catch
                {
                    // bỏ qua nếu nguồn dữ liệu không định nghĩa LengthField
                }

                try
                {
                    IField areaField = featureClass.AreaField;
                    if (areaField != null && string.Equals(name, areaField.Name, StringComparison.OrdinalIgnoreCase))
                    {
                        return true;
                    }
                }
                catch
                {
                    // bỏ qua nếu nguồn dữ liệu không định nghĩa AreaField
                }
            }

            return false;
        }

        public static bool TryMapFieldType(string typeLabel, out esriFieldType fieldType)
        {
            switch ((typeLabel ?? string.Empty).Trim())
            {
                case "Short":
                    fieldType = esriFieldType.esriFieldTypeSmallInteger;
                    return true;
                case "Long":
                    fieldType = esriFieldType.esriFieldTypeInteger;
                    return true;
                case "Float":
                    fieldType = esriFieldType.esriFieldTypeSingle;
                    return true;
                case "Double":
                    fieldType = esriFieldType.esriFieldTypeDouble;
                    return true;
                case "Text":
                    fieldType = esriFieldType.esriFieldTypeString;
                    return true;
                case "Date":
                    fieldType = esriFieldType.esriFieldTypeDate;
                    return true;
                default:
                    fieldType = esriFieldType.esriFieldTypeDouble;
                    return false;
            }
        }

        public static bool ValidateNewFieldName(
            IFeatureClass featureClass,
            string rawName,
            out string normalizedName,
            out string errorMessage)
        {
            normalizedName = (rawName ?? string.Empty).Trim();
            errorMessage = null;

            if (string.IsNullOrEmpty(normalizedName)
                || normalizedName.Length > MaxFieldNameLength
                || !ValidFieldNameRegex.IsMatch(normalizedName))
            {
                errorMessage = InvalidFieldNameError;
                return false;
            }

            if (featureClass != null && IsShapefile(featureClass) && normalizedName.Length > MaxShapefileFieldNameLength)
            {
                errorMessage = ShapefileFieldNameLengthError;
                return false;
            }

            if (featureClass != null && FieldExistsCaseInsensitive(featureClass, normalizedName))
            {
                errorMessage = string.Format(DuplicateFieldNameErrorFormat, normalizedName);
                return false;
            }

            return true;
        }

        public static bool TryAddField(
            IFeatureLayer layer,
            string rawName,
            string typeLabel,
            int textLength,
            out string addedFieldName,
            out string errorMessage)
        {
            addedFieldName = null;
            errorMessage = null;

            esriFieldType fieldType;
            if (!TryMapFieldType(typeLabel, out fieldType))
            {
                errorMessage = InvalidFieldTypeError;
                return false;
            }

            return TryAddField(layer, rawName, fieldType, textLength, out addedFieldName, out errorMessage);
        }

        public static bool TryAddField(
            IFeatureLayer layer,
            string rawName,
            esriFieldType fieldType,
            int textLength,
            out string addedFieldName,
            out string errorMessage)
        {
            addedFieldName = null;
            errorMessage = null;

            if (!AttributeTableService.IsValidLayer(layer))
            {
                errorMessage = InvalidLayerError;
                return false;
            }

            IFeatureClass featureClass = layer.FeatureClass;
            if (featureClass == null)
            {
                errorMessage = InvalidLayerError;
                return false;
            }

            string name;
            if (!ValidateNewFieldName(featureClass, rawName, out name, out errorMessage))
            {
                return false;
            }

            if (fieldType == esriFieldType.esriFieldTypeString
                && (textLength < MinTextFieldLength || textLength > MaxTextFieldLength))
            {
                errorMessage = InvalidTextLengthError;
                return false;
            }

            if (IsWorkspaceBeingEdited(featureClass))
            {
                errorMessage = EditingSessionSchemaError;
                return false;
            }

            IField field = null;
            try
            {
                field = new FieldClass();
                var fieldEdit = (IFieldEdit)field;
                fieldEdit.Name_2 = name;
                fieldEdit.AliasName_2 = name;
                fieldEdit.Type_2 = fieldType;
                fieldEdit.IsNullable_2 = true;

                if (fieldType == esriFieldType.esriFieldTypeString)
                {
                    fieldEdit.Length_2 = textLength;
                }

                featureClass.AddField(field);
                addedFieldName = name;
                return true;
            }
            catch (COMException ex)
            {
                errorMessage = FormatSchemaComError("thêm trường", name, ex);
                return false;
            }
            catch (Exception ex)
            {
                errorMessage = "Không thể thêm trường \"" + name + "\".\nChi tiết: " + ex.Message;
                return false;
            }
            finally
            {
                ArcComHelper.ReleaseComObject(field);
            }
        }

        public static bool TryDeleteField(
            IFeatureLayer layer,
            string fieldName,
            out string errorMessage)
        {
            errorMessage = null;

            if (!AttributeTableService.IsValidLayer(layer))
            {
                errorMessage = InvalidLayerError;
                return false;
            }

            if (string.IsNullOrWhiteSpace(fieldName))
            {
                errorMessage = NoFieldSelectedError;
                return false;
            }

            IFeatureClass featureClass = layer.FeatureClass;
            if (featureClass == null)
            {
                errorMessage = InvalidLayerError;
                return false;
            }

            int fieldIndex = featureClass.FindField(fieldName);
            if (fieldIndex < 0)
            {
                errorMessage = string.Format(FieldNotFoundErrorFormat, fieldName);
                return false;
            }

            IField field = featureClass.Fields.get_Field(fieldIndex);
            if (IsSystemField(featureClass, field))
            {
                errorMessage = string.Format(SystemFieldDeleteErrorFormat, field != null ? field.Name : fieldName);
                return false;
            }

            if (IsWorkspaceBeingEdited(featureClass))
            {
                errorMessage = EditingSessionSchemaError;
                return false;
            }

            try
            {
                featureClass.DeleteField(field);
                return true;
            }
            catch (COMException ex)
            {
                errorMessage = FormatSchemaComError("xóa trường", fieldName, ex);
                return false;
            }
            catch (Exception ex)
            {
                errorMessage = "Không thể xóa trường \"" + fieldName + "\".\nChi tiết: " + ex.Message;
                return false;
            }
        }

        public static bool IsAreaGeometry(esriGeometryType shapeType)
        {
            return shapeType == esriGeometryType.esriGeometryPolygon;
        }

        public static bool IsLengthGeometry(esriGeometryType shapeType)
        {
            return shapeType == esriGeometryType.esriGeometryPolyline
                || shapeType == esriGeometryType.esriGeometryLine;
        }

        public static bool CanCalculateGeometry(IFeatureLayer layer, out string errorMessage)
        {
            errorMessage = null;
            if (!AttributeTableService.IsValidLayer(layer) || layer.FeatureClass == null)
            {
                errorMessage = InvalidLayerError;
                return false;
            }

            esriGeometryType shapeType = layer.FeatureClass.ShapeType;
            if (shapeType == esriGeometryType.esriGeometryPoint
                || shapeType == esriGeometryType.esriGeometryMultipoint)
            {
                errorMessage = PointGeometryNotSupportedError;
                return false;
            }

            if (!IsAreaGeometry(shapeType) && !IsLengthGeometry(shapeType))
            {
                errorMessage = UnsupportedGeometryError;
                return false;
            }

            return true;
        }

        public static List<AttributeFieldInfo> GetEditableNumericFields(IFeatureLayer layer)
        {
            var result = new List<AttributeFieldInfo>();
            if (!AttributeTableService.IsValidLayer(layer) || layer.FeatureClass == null)
            {
                return result;
            }

            try
            {
                IFeatureClass fc = layer.FeatureClass;
                IFields fields = fc.Fields;
                if (fields == null) return result;

                for (int i = 0; i < fields.FieldCount; i++)
                {
                    IField field = fields.get_Field(i);
                    if (field == null) continue;
                    if (!VectorSymbologyService.IsNumericFieldType(field.Type)) continue;
                    if (IsSystemField(fc, field)) continue;

                    string name = field.Name ?? string.Empty;
                    string alias = field.AliasName ?? string.Empty;
                    result.Add(new AttributeFieldInfo
                    {
                        Index = i,
                        Name = name,
                        AliasName = alias,
                        DisplayName = string.IsNullOrWhiteSpace(alias) ? name : alias,
                        FieldType = field.Type,
                        IsNumeric = true,
                        IsEditable = true,
                        IsSystemField = false,
                        Length = field.Length
                    });
                }
            }
            catch
            {
                // trả về danh sách trường đã đọc được nếu gặp lỗi metadata
            }

            return result;
        }

        public static string GetGeometryCalcLabel(GeometryCalcKind kind)
        {
            switch (kind)
            {
                case GeometryCalcKind.AreaSquareMeters: return "Diện tích (m²)";
                case GeometryCalcKind.AreaHectares: return "Diện tích (ha)";
                case GeometryCalcKind.LengthMeters: return "Chiều dài (m)";
                default: return kind.ToString();
            }
        }

        public static bool TryCalculateGeometry(
            IFeatureLayer layer,
            string targetFieldName,
            GeometryCalcKind kind,
            bool selectedOnly,
            ICollection<int> selectedOids,
            IMap map,
            out int updatedCount,
            out int skippedCount,
            out string errorMessage)
        {
            updatedCount = 0;
            skippedCount = 0;
            errorMessage = null;

            if (!CanCalculateGeometry(layer, out errorMessage))
            {
                return false;
            }

            IFeatureClass featureClass = layer.FeatureClass;
            esriGeometryType shapeType = featureClass.ShapeType;

            bool wantsArea = kind == GeometryCalcKind.AreaSquareMeters || kind == GeometryCalcKind.AreaHectares;
            if ((wantsArea && !IsAreaGeometry(shapeType)) || (!wantsArea && !IsLengthGeometry(shapeType)))
            {
                errorMessage = IncompatibleGeometryCalcError;
                return false;
            }

            if (string.IsNullOrWhiteSpace(targetFieldName))
            {
                errorMessage = NoEditableNumericFieldError;
                return false;
            }

            int targetFieldIndex = featureClass.FindField(targetFieldName);
            if (targetFieldIndex < 0)
            {
                errorMessage = string.Format(FieldNotFoundErrorFormat, targetFieldName);
                return false;
            }

            IField targetField = featureClass.Fields.get_Field(targetFieldIndex);
            if (targetField == null || !VectorSymbologyService.IsNumericFieldType(targetField.Type) || IsSystemField(featureClass, targetField))
            {
                errorMessage = string.Format(NonEditableNumericTargetErrorFormat, targetFieldName);
                return false;
            }

            if (selectedOnly && (selectedOids == null || selectedOids.Count == 0))
            {
                errorMessage = NoSelectedFeaturesError;
                return false;
            }

            ISpatialReference layerSr = GetLayerSpatialReference(featureClass);
            ISpatialReference mapSr = null;
            try
            {
                mapSr = map != null ? map.SpatialReference : null;
            }
            catch
            {
                mapSr = null;
            }

            ILinearUnit meterUnit = CreateMeterUnit();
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
                            // Một số nguồn dữ liệu có thể không cần hoặc không hỗ trợ phiên edit; thử update trực tiếp.
                            startedEditing = false;
                        }
                    }

                    if (wsEdit.IsBeingEdited())
                    {
                        wsEdit.StartEditOperation();
                        startedOperation = true;
                    }
                }

                if (selectedOnly && featureClass.HasOID)
                {
                    int[] oids = selectedOids is int[] arr ? arr : selectedOids.ToArray();
                    const int chunkSize = 200;
                    for (int offset = 0; offset < oids.Length; offset += chunkSize)
                    {
                        int count = Math.Min(chunkSize, oids.Length - offset);
                        var idStrings = new string[count];
                        for (int i = 0; i < count; i++)
                        {
                            idStrings[i] = oids[offset + i].ToString(CultureInfo.InvariantCulture);
                        }

                        IQueryFilter filter = null;
                        try
                        {
                            filter = new QueryFilterClass
                            {
                                WhereClause = featureClass.OIDFieldName + " IN (" + string.Join(",", idStrings) + ")"
                            };

                            UpdateFeaturesWithFilter(
                                featureClass,
                                filter,
                                targetFieldIndex,
                                targetField.Type,
                                kind,
                                layerSr,
                                mapSr,
                                meterUnit,
                                ref updatedCount,
                                ref skippedCount);
                        }
                        finally
                        {
                            ArcComHelper.ReleaseComObject(filter);
                        }
                    }
                }
                else
                {
                    UpdateFeaturesWithFilter(
                        featureClass,
                        null,
                        targetFieldIndex,
                        targetField.Type,
                        kind,
                        layerSr,
                        mapSr,
                        meterUnit,
                        ref updatedCount,
                        ref skippedCount);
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
                errorMessage = "Không thể tính toán hình học cho trường \"" + targetFieldName + "\".\nChi tiết: " + ex.Message;
                return false;
            }
            catch (Exception ex)
            {
                AbortEditSafely(wsEdit, startedOperation, startedEditing);
                errorMessage = "Không thể tính toán hình học cho trường \"" + targetFieldName + "\".\nChi tiết: " + ex.Message;
                return false;
            }
            finally
            {
                ArcComHelper.ReleaseComObject(meterUnit);
            }
        }

        private static void UpdateFeaturesWithFilter(
            IFeatureClass featureClass,
            IQueryFilter filter,
            int targetFieldIndex,
            esriFieldType targetFieldType,
            GeometryCalcKind kind,
            ISpatialReference layerSr,
            ISpatialReference mapSr,
            ILinearUnit meterUnit,
            ref int updatedCount,
            ref int skippedCount)
        {
            IFeatureCursor cursor = null;
            try
            {
                cursor = featureClass.Update(filter, false);
                IFeature feature;
                while ((feature = cursor.NextFeature()) != null)
                {
                    IGeometry shape = null;
                    try
                    {
                        shape = feature.Shape;
                        double? rawMeasure = ComputeMeasure(shape, kind, layerSr, mapSr, meterUnit);
                        object dbValue;
                        if (!rawMeasure.HasValue || !TryConvertToTargetFieldType(rawMeasure.Value, targetFieldType, out dbValue))
                        {
                            skippedCount++;
                            continue;
                        }

                        feature.set_Value(targetFieldIndex, dbValue);
                        cursor.UpdateFeature(feature);
                        updatedCount++;
                    }
                    finally
                    {
                        ArcComHelper.ReleaseComObject(shape);
                        ArcComHelper.ReleaseComObject(feature);
                    }
                }
            }
            finally
            {
                ArcComHelper.ReleaseComObject(cursor);
            }
        }

        private static double? ComputeMeasure(
            IGeometry shape,
            GeometryCalcKind kind,
            ISpatialReference layerSr,
            ISpatialReference mapSr,
            ILinearUnit meterUnit)
        {
            if (shape == null || shape.IsEmpty)
            {
                return null;
            }

            ISpatialReference sr = shape.SpatialReference ?? layerSr;
            bool isArea = kind == GeometryCalcKind.AreaSquareMeters || kind == GeometryCalcKind.AreaHectares;
            double valueInBaseUnits;

            if (sr is IProjectedCoordinateSystem pcs)
            {
                double metersPerUnit = 1.0;
                if (pcs.CoordinateUnit != null && pcs.CoordinateUnit.MetersPerUnit > 0)
                {
                    metersPerUnit = pcs.CoordinateUnit.MetersPerUnit;
                }

                if (isArea)
                {
                    var area = shape as IArea;
                    if (area == null) return null;
                    valueInBaseUnits = Math.Abs(area.Area) * metersPerUnit * metersPerUnit;
                }
                else
                {
                    var curve = shape as ICurve;
                    if (curve == null) return null;
                    valueInBaseUnits = Math.Abs(curve.Length) * metersPerUnit;
                }
            }
            else if (sr is IGeographicCoordinateSystem)
            {
                if (!TryComputeGeodetic(shape, isArea, meterUnit, out valueInBaseUnits))
                {
                    if (!TryComputeViaMapProjection(shape, isArea, mapSr, out valueInBaseUnits))
                    {
                        return null;
                    }
                }
            }
            else
            {
                // Hệ tọa độ chưa xác định: tính phẳng theo đơn vị tọa độ gốc của lớp.
                if (isArea)
                {
                    var area = shape as IArea;
                    if (area == null) return null;
                    valueInBaseUnits = Math.Abs(area.Area);
                }
                else
                {
                    var curve = shape as ICurve;
                    if (curve == null) return null;
                    valueInBaseUnits = Math.Abs(curve.Length);
                }
            }

            if (!ArcComHelper.IsFinite(valueInBaseUnits))
            {
                return null;
            }

            return kind == GeometryCalcKind.AreaHectares ? valueInBaseUnits / 10000.0 : valueInBaseUnits;
        }

        private static bool TryComputeGeodetic(
            IGeometry shape,
            bool isArea,
            ILinearUnit meterUnit,
            out double resultMeters)
        {
            resultMeters = 0;
            if (meterUnit == null) return false;

            try
            {
                if (isArea)
                {
                    var geoArea = shape as IAreaGeodetic;
                    if (geoArea == null) return false;
                    resultMeters = Math.Abs(geoArea.get_AreaGeodetic(esriGeodeticType.esriGeodeticTypeGeodesic, meterUnit));
                    return ArcComHelper.IsFinite(resultMeters);
                }
                else
                {
                    var geoCurve = shape as IPolycurveGeodetic;
                    if (geoCurve == null) return false;
                    resultMeters = Math.Abs(geoCurve.get_LengthGeodetic(esriGeodeticType.esriGeodeticTypeGeodesic, meterUnit));
                    return ArcComHelper.IsFinite(resultMeters);
                }
            }
            catch
            {
                return false;
            }
        }

        private static bool TryComputeViaMapProjection(
            IGeometry shape,
            bool isArea,
            ISpatialReference mapSr,
            out double resultMeters)
        {
            resultMeters = 0;
            var pcs = mapSr as IProjectedCoordinateSystem;
            if (pcs == null) return false;

            IGeometry clone = null;
            try
            {
                var cloner = shape as ESRI.ArcGIS.esriSystem.IClone;
                if (cloner == null) return false;
                clone = cloner.Clone() as IGeometry;
                if (clone == null || clone.IsEmpty) return false;

                clone.Project(mapSr);
                double metersPerUnit = pcs.CoordinateUnit != null && pcs.CoordinateUnit.MetersPerUnit > 0
                    ? pcs.CoordinateUnit.MetersPerUnit
                    : 1.0;

                if (isArea)
                {
                    var area = clone as IArea;
                    if (area == null) return false;
                    resultMeters = Math.Abs(area.Area) * metersPerUnit * metersPerUnit;
                }
                else
                {
                    var curve = clone as ICurve;
                    if (curve == null) return false;
                    resultMeters = Math.Abs(curve.Length) * metersPerUnit;
                }

                return ArcComHelper.IsFinite(resultMeters);
            }
            catch
            {
                return false;
            }
            finally
            {
                ArcComHelper.ReleaseComObject(clone);
            }
        }

        private static bool TryConvertToTargetFieldType(double value, esriFieldType fieldType, out object result)
        {
            result = null;
            if (!ArcComHelper.IsFinite(value)) return false;

            switch (fieldType)
            {
                case esriFieldType.esriFieldTypeDouble:
                    result = value;
                    return true;
                case esriFieldType.esriFieldTypeSingle:
                    float singleVal = (float)value;
                    if (!ArcComHelper.IsFinite(singleVal)) return false;
                    result = singleVal;
                    return true;
                case esriFieldType.esriFieldTypeInteger:
                    double roundedInt = Math.Round(value, MidpointRounding.AwayFromZero);
                    if (roundedInt < int.MinValue || roundedInt > int.MaxValue) return false;
                    result = (int)roundedInt;
                    return true;
                case esriFieldType.esriFieldTypeSmallInteger:
                    double roundedShort = Math.Round(value, MidpointRounding.AwayFromZero);
                    if (roundedShort < short.MinValue || roundedShort > short.MaxValue) return false;
                    result = (short)roundedShort;
                    return true;
                default:
                    return false;
            }
        }

        private static bool FieldExistsCaseInsensitive(IFeatureClass featureClass, string fieldName)
        {
            if (featureClass == null || string.IsNullOrEmpty(fieldName)) return false;
            if (featureClass.FindField(fieldName) >= 0) return true;

            try
            {
                IFields fields = featureClass.Fields;
                for (int i = 0; i < fields.FieldCount; i++)
                {
                    IField f = fields.get_Field(i);
                    if (f != null && string.Equals(f.Name, fieldName, StringComparison.OrdinalIgnoreCase))
                    {
                        return true;
                    }
                }
            }
            catch
            {
                // bỏ qua
            }

            return false;
        }

        private static ISpatialReference GetLayerSpatialReference(IFeatureClass featureClass)
        {
            try
            {
                var geoDataset = featureClass as IGeoDataset;
                return geoDataset != null ? geoDataset.SpatialReference : null;
            }
            catch
            {
                return null;
            }
        }

        private static ILinearUnit CreateMeterUnit()
        {
            try
            {
                ISpatialReferenceFactory srFactory = new SpatialReferenceEnvironmentClass();
                return srFactory.CreateUnit((int)esriSRUnitType.esriSRUnit_Meter) as ILinearUnit;
            }
            catch
            {
                return null;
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

        private static bool IsWorkspaceBeingEdited(IFeatureClass featureClass)
        {
            try
            {
                IWorkspaceEdit wsEdit = GetWorkspaceEdit(featureClass);
                return wsEdit != null && wsEdit.IsBeingEdited();
            }
            catch
            {
                return false;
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
                // bỏ qua lỗi dừng edit session
            }
        }

        private static string FormatSchemaComError(string actionLabel, string fieldName, COMException ex)
        {
            // FDO_E_SCHEMA_LOCKED = 0x80041555 (-2147216043) / 0x80040220 / general lock errors
            string msg = ex.Message ?? string.Empty;
            if (ex.ErrorCode == -2147216043 || msg.IndexOf("lock", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return string.Format(
                    "Không thể {0} \"{1}\" vì dữ liệu đang bị khóa bởi tiến trình hoặc cửa sổ khác. Vui lòng đóng ứng dụng khác đang sử dụng tệp và thử lại.",
                    actionLabel,
                    fieldName);
            }

            if (msg.IndexOf("read-only", StringComparison.OrdinalIgnoreCase) >= 0
                || msg.IndexOf("permission", StringComparison.OrdinalIgnoreCase) >= 0
                || msg.IndexOf("access", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return string.Format(
                    "Không thể {0} \"{1}\" vì nguồn dữ liệu đang ở chế độ chỉ đọc hoặc không có quyền ghi.",
                    actionLabel,
                    fieldName);
            }

            return string.Format(
                "Không thể {0} \"{1}\".\nChi tiết: {2}",
                actionLabel,
                fieldName,
                msg);
        }
    }
}
