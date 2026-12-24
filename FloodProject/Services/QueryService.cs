using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using ESRI.ArcGIS.Carto;
using ESRI.ArcGIS.Geodatabase;
using ESRI.ArcGIS.Geometry;
using FloodProject.Utils;

namespace FloodProject.Services
{
    /// <summary>Tùy chọn lớp vector có thể truy vấn / thống kê.</summary>
    public sealed class QueryLayerOption
    {
        public IFeatureLayer Layer { get; set; }
        public string DisplayName { get; set; }
        public string GeometryTypeLabel { get; set; }
        public bool HasOid { get; set; }
        public string OidFieldName { get; set; }

        public override string ToString()
        {
            return DisplayName ?? string.Empty;
        }
    }

    /// <summary>Thông tin một trường phục vụ xây dựng biểu thức SQL hoặc nhóm thống kê.</summary>
    public sealed class QueryFieldOption
    {
        public int Index { get; set; }
        public string Name { get; set; }
        public string AliasName { get; set; }
        public esriFieldType FieldType { get; set; }
        public bool IsNumeric { get; set; }
        public bool IsString { get; set; }
        public bool IsDate { get; set; }
        public bool IsOid { get; set; }

        public override string ToString()
        {
            return Name ?? string.Empty;
        }
    }

    /// <summary>Một giá trị duy nhất của trường dữ liệu trong bảng thuộc tính.</summary>
    public sealed class UniqueValueItem
    {
        public object RawValue { get; set; }
        public bool IsNull { get; set; }
        public string DisplayText { get; set; }

        public override string ToString()
        {
            return DisplayText ?? string.Empty;
        }
    }

    /// <summary>Loại quan hệ không gian cho UC06.2 (NT-27, NT-28).</summary>
    public enum SpatialQueryRelation
    {
        Intersects = 0,
        Within = 1,
        Contains = 2,
        Touches = 3,
        WithinDistance = 4
    }

    /// <summary>Kết quả thực thi truy vấn thuộc tính / không gian / kết hợp.</summary>
    public sealed class QueryExecutionResult
    {
        public IFeatureLayer TargetLayer { get; set; }
        public string LayerName { get; set; }
        public int MatchedCount { get; set; }
        public int SelectedCount { get; set; }
        public int TotalCount { get; set; }
        public List<int> MatchedOids { get; set; } = new List<int>();
        public List<int> SelectedOids { get; set; } = new List<int>();
        public string Description { get; set; }
        public string SummaryText { get; set; }
    }

    /// <summary>
    /// Cung cấp nghiệp vụ truy vấn thuộc tính (UC06.1 / NT-17), truy vấn không gian (UC06.2 / NT-27)
    /// và truy vấn kết hợp thuộc tính + không gian (UC06.2 / NT-28) bằng ArcObjects.
    /// </summary>
    public static class QueryService
    {
        public const int DefaultMaxUniqueValues = 500;
        public const string NoQueryableLayerMessage = "Bản đồ hiện chưa có lớp vector hợp lệ để truy vấn.";
        public const string EmptyExpressionError = "Vui lòng nhập biểu thức điều kiện WHERE.";
        public const string MissingTargetLayerError = "Vui lòng chọn lớp đích.";
        public const string MissingSourceLayerError = "Vui lòng chọn lớp nguồn.";
        public const string EmptySourceFeaturesError = "Lớp nguồn không có đối tượng nào để đối chiếu không gian.";
        public const string InvalidDistanceError = "Khoảng cách tìm kiếm phải lớn hơn hoặc bằng 0.";

        private const int Wgs84UtmNorthBaseWkid = 32601;
        private const int Wgs84UtmSouthBaseWkid = 32701;

        /// <summary>Lấy danh sách đệ quy toàn bộ lớp vector hợp lệ trong bản đồ (bao gồm lớp trong Group Layer).</summary>
        public static List<QueryLayerOption> GetQueryableLayers(IMap map)
        {
            var result = new List<QueryLayerOption>();
            if (map == null) return result;

            try
            {
                for (int i = 0; i < map.LayerCount; i++)
                {
                    CollectFeatureLayersRecursive(map.get_Layer(i), result);
                }
            }
            catch
            {
                // giữ nguyên các lớp đã đọc được
            }

            return result;
        }

        private static void CollectFeatureLayersRecursive(ILayer layer, List<QueryLayerOption> result)
        {
            if (layer == null) return;

            var composite = layer as ICompositeLayer;
            if (composite != null)
            {
                try
                {
                    for (int i = 0; i < composite.Count; i++)
                    {
                        CollectFeatureLayersRecursive(composite.get_Layer(i), result);
                    }
                }
                catch
                {
                    // bỏ qua lỗi duyệt group layer
                }
                return;
            }

            var featureLayer = layer as IFeatureLayer;
            if (!AttributeTableService.IsValidLayer(featureLayer)) return;

            try
            {
                IFeatureClass fc = featureLayer.FeatureClass;
                result.Add(new QueryLayerOption
                {
                    Layer = featureLayer,
                    DisplayName = TocLayerService.GetLayerDisplayName(featureLayer),
                    GeometryTypeLabel = FormatGeometryLabel(fc.ShapeType),
                    HasOid = fc.HasOID,
                    OidFieldName = fc.HasOID ? fc.OIDFieldName : null
                });
            }
            catch
            {
                // bỏ qua lớp lỗi COM
            }
        }

        /// <summary>Lấy danh sách trường có thể đưa vào biểu thức truy vấn hoặc nhóm thống kê.</summary>
        public static List<QueryFieldOption> GetLayerFields(IFeatureLayer layer)
        {
            var result = new List<QueryFieldOption>();
            if (!AttributeTableService.IsValidLayer(layer)) return result;

            try
            {
                IFeatureClass fc = layer.FeatureClass;
                IFields fields = fc.Fields;
                if (fields == null) return result;

                string oidName = fc.HasOID ? fc.OIDFieldName : null;
                for (int i = 0; i < fields.FieldCount; i++)
                {
                    IField field = fields.get_Field(i);
                    if (field == null) continue;
                    if (field.Type == esriFieldType.esriFieldTypeGeometry
                        || field.Type == esriFieldType.esriFieldTypeBlob
                        || field.Type == esriFieldType.esriFieldTypeRaster
                        || field.Type == esriFieldType.esriFieldTypeXML)
                    {
                        continue;
                    }

                    string name = field.Name ?? string.Empty;
                    bool isOid = field.Type == esriFieldType.esriFieldTypeOID
                        || (!string.IsNullOrEmpty(oidName) && string.Equals(name, oidName, StringComparison.OrdinalIgnoreCase));

                    result.Add(new QueryFieldOption
                    {
                        Index = i,
                        Name = name,
                        AliasName = field.AliasName ?? name,
                        FieldType = field.Type,
                        IsNumeric = VectorSymbologyService.IsNumericFieldType(field.Type),
                        IsString = field.Type == esriFieldType.esriFieldTypeString,
                        IsDate = field.Type == esriFieldType.esriFieldTypeDate,
                        IsOid = isOid
                    });
                }
            }
            catch
            {
                // trả danh sách hiện có
            }

            return result;
        }

        /// <summary>Ánh xạ chỉ số ComboBox chế độ chọn trên giao diện sang enum ArcObjects.</summary>
        public static esriSelectionResultEnum MapSelectionMode(int modeIndex)
        {
            switch (modeIndex)
            {
                case 1:
                    return esriSelectionResultEnum.esriSelectionResultAdd;
                case 2:
                    return esriSelectionResultEnum.esriSelectionResultSubtract;
                case 3:
                    return esriSelectionResultEnum.esriSelectionResultAnd;
                default:
                    return esriSelectionResultEnum.esriSelectionResultNew;
            }
        }

        /// <summary>Ánh xạ chỉ số ComboBox quan hệ không gian sang enum nội bộ.</summary>
        public static SpatialQueryRelation MapSpatialRelation(int relationIndex)
        {
            switch (relationIndex)
            {
                case 0:
                    return SpatialQueryRelation.Intersects;
                case 1:
                    return SpatialQueryRelation.Within;
                case 2:
                    return SpatialQueryRelation.Contains;
                case 3:
                    return SpatialQueryRelation.Touches;
                default:
                    return SpatialQueryRelation.WithinDistance;
            }
        }

        public static string GetRelationDisplayName(SpatialQueryRelation relation)
        {
            switch (relation)
            {
                case SpatialQueryRelation.Intersects:
                    return "giao nhau với";
                case SpatialQueryRelation.Within:
                    return "nằm trong";
                case SpatialQueryRelation.Contains:
                    return "chứa";
                case SpatialQueryRelation.Touches:
                    return "tiếp giáp với";
                default:
                    return "trong khoảng cách";
            }
        }

        /// <summary>Định dạng định danh trường SQL theo workspace của lớp (Shapefile/FGDB dùng "TenTruong", PGDB dùng [TenTruong]).</summary>
        public static string FormatFieldIdentifier(IFeatureLayer layer, string fieldName)
        {
            if (string.IsNullOrEmpty(fieldName)) return string.Empty;

            try
            {
                var sqlSyntax = GetSqlSyntax(layer);
                if (sqlSyntax != null)
                {
                    string prefix = sqlSyntax.GetSpecialCharacter(esriSQLSpecialCharacters.esriSQL_DelimitedIdentifierPrefix);
                    string suffix = sqlSyntax.GetSpecialCharacter(esriSQLSpecialCharacters.esriSQL_DelimitedIdentifierSuffix);
                    if (!string.IsNullOrEmpty(prefix) && !string.IsNullOrEmpty(suffix))
                    {
                        return prefix + fieldName + suffix;
                    }
                }
            }
            catch
            {
                // fallback dùng dấu ngoặc kép chuẩn SQL
            }

            return "\"" + fieldName + "\"";
        }

        /// <summary>Định dạng giá trị literal SQL đúng kiểu dữ liệu và workspace.</summary>
        public static string FormatSqlLiteral(IFeatureLayer layer, QueryFieldOption field, UniqueValueItem item)
        {
            if (item == null || item.IsNull)
            {
                return "NULL";
            }

            if (field == null)
            {
                return "'" + Convert.ToString(item.RawValue, CultureInfo.InvariantCulture).Replace("'", "''") + "'";
            }

            if (field.IsNumeric || field.IsOid)
            {
                return Convert.ToString(item.RawValue, CultureInfo.InvariantCulture);
            }

            if (field.IsDate)
            {
                DateTime dt;
                if (item.RawValue is DateTime dateValue)
                {
                    dt = dateValue;
                }
                else if (!DateTime.TryParse(Convert.ToString(item.RawValue), out dt))
                {
                    return "'" + Convert.ToString(item.RawValue).Replace("'", "''") + "'";
                }

                if (IsPersonalGeodatabase(layer))
                {
                    return "#" + dt.ToString("MM/dd/yyyy", CultureInfo.InvariantCulture) + "#";
                }

                return "date '" + dt.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) + "'";
            }

            string text = Convert.ToString(item.RawValue) ?? string.Empty;
            return "'" + text.Replace("'", "''") + "'";
        }

        /// <summary>Đọc danh sách giá trị duy nhất của một trường để hỗ trợ tạo biểu thức SQL.</summary>
        public static bool GetUniqueValues(
            IFeatureLayer layer,
            string fieldName,
            int maxValues,
            out List<UniqueValueItem> values,
            out bool truncated,
            out string errorMessage)
        {
            values = new List<UniqueValueItem>();
            truncated = false;
            errorMessage = null;

            if (!AttributeTableService.IsValidLayer(layer))
            {
                errorMessage = AttributeTableService.InvalidLayerError;
                return false;
            }

            if (string.IsNullOrWhiteSpace(fieldName))
            {
                errorMessage = "Vui lòng chọn trường để lấy giá trị duy nhất.";
                return false;
            }

            int limit = maxValues > 0 ? maxValues : DefaultMaxUniqueValues;
            IQueryFilter filter = null;
            IFeatureCursor cursor = null;

            try
            {
                IFeatureClass fc = layer.FeatureClass;
                int fieldIdx = fc.FindField(fieldName);
                if (fieldIdx < 0)
                {
                    errorMessage = "Không tìm thấy trường \"" + fieldName + "\" trong lớp.";
                    return false;
                }

                IField field = fc.Fields.get_Field(fieldIdx);
                bool isNumeric = VectorSymbologyService.IsNumericFieldType(field.Type)
                    || field.Type == esriFieldType.esriFieldTypeOID;
                bool isDate = field.Type == esriFieldType.esriFieldTypeDate;

                filter = new QueryFilterClass
                {
                    SubFields = fieldName
                };

                cursor = fc.Search(filter, true);
                var seen = new HashSet<string>(StringComparer.Ordinal);
                var items = new List<UniqueValueItem>();
                bool hasNull = false;

                IFeature feature;
                while ((feature = cursor.NextFeature()) != null)
                {
                    object raw = feature.get_Value(fieldIdx);
                    if (raw == null || raw == DBNull.Value)
                    {
                        hasNull = true;
                        continue;
                    }

                    string key = BuildValueKey(raw, isNumeric, isDate);
                    if (!seen.Add(key)) continue;

                    if (items.Count >= limit)
                    {
                        truncated = true;
                        break;
                    }

                    items.Add(new UniqueValueItem
                    {
                        RawValue = raw,
                        IsNull = false,
                        DisplayText = FormatUniqueValueDisplay(raw, isNumeric, isDate)
                    });
                }

                SortUniqueValueItems(items, isNumeric, isDate);
                if (hasNull)
                {
                    items.Insert(0, new UniqueValueItem
                    {
                        RawValue = null,
                        IsNull = true,
                        DisplayText = "<NULL>"
                    });
                }

                values = items;
                return true;
            }
            catch (COMException ex)
            {
                errorMessage = "Không thể đọc giá trị duy nhất của trường.\nChi tiết: " + ex.Message;
                return false;
            }
            catch (Exception ex)
            {
                errorMessage = "Không thể đọc giá trị duy nhất của trường.\nChi tiết: " + ex.Message;
                return false;
            }
            finally
            {
                ArcComHelper.ReleaseComObject(cursor);
                ArcComHelper.ReleaseComObject(filter);
            }
        }

        /// <summary>Kiểm tra cú pháp biểu thức WHERE và trả về số lượng đối tượng thỏa mãn.</summary>
        public static bool ValidateWhereClause(
            IFeatureLayer layer,
            string whereClause,
            out int matchedCount,
            out string errorMessage)
        {
            matchedCount = 0;
            errorMessage = null;

            if (!AttributeTableService.IsValidLayer(layer))
            {
                errorMessage = AttributeTableService.InvalidLayerError;
                return false;
            }

            string trimmed = (whereClause ?? string.Empty).Trim();
            if (trimmed.Length == 0)
            {
                errorMessage = EmptyExpressionError;
                return false;
            }

            IQueryFilter filter = null;
            try
            {
                IFeatureClass fc = layer.FeatureClass;
                string effectiveWhere = CombineWithDefinitionExpression(layer, trimmed);
                filter = new QueryFilterClass
                {
                    WhereClause = effectiveWhere
                };

                matchedCount = fc.FeatureCount(filter);
                return true;
            }
            catch (COMException ex)
            {
                errorMessage = BuildFriendlySqlErrorMessage(ex);
                return false;
            }
            catch (Exception ex)
            {
                errorMessage = "Biểu thức điều kiện không hợp lệ.\nChi tiết: " + ex.Message;
                return false;
            }
            finally
            {
                ArcComHelper.ReleaseComObject(filter);
            }
        }

        /// <summary>Thực thi truy vấn theo thuộc tính (UC06.1 / NT-17) và áp dụng tập chọn lên bản đồ.</summary>
        public static bool ExecuteAttributeQuery(
            IFeatureLayer layer,
            string whereClause,
            esriSelectionResultEnum selectionMethod,
            IActiveView activeView,
            out QueryExecutionResult result,
            out string errorMessage)
        {
            result = null;
            errorMessage = null;

            if (!AttributeTableService.IsValidLayer(layer))
            {
                errorMessage = AttributeTableService.InvalidLayerError;
                return false;
            }

            string trimmed = (whereClause ?? string.Empty).Trim();
            if (trimmed.Length == 0)
            {
                errorMessage = EmptyExpressionError;
                return false;
            }

            IQueryFilter filter = null;
            try
            {
                IFeatureClass fc = layer.FeatureClass;
                int totalCount = SafeFeatureCount(fc);

                string effectiveWhere = CombineWithDefinitionExpression(layer, trimmed);
                filter = new QueryFilterClass
                {
                    WhereClause = effectiveWhere
                };

                // Kiểm tra cú pháp và lấy số bản ghi khớp trước khi thay đổi tập chọn hiện tại.
                int matchedCount = fc.FeatureCount(filter);

                var featureSelection = layer as IFeatureSelection;
                if (featureSelection == null)
                {
                    errorMessage = "Lớp này không hỗ trợ chọn đối tượng.";
                    return false;
                }

                // Tách filter gốc (không nhân đôi definition expression vì SelectFeatures tự áp dụng nó).
                ArcComHelper.ReleaseComObject(filter);
                filter = new QueryFilterClass
                {
                    WhereClause = trimmed
                };

                featureSelection.SelectFeatures(filter, selectionMethod, false);
                featureSelection.SelectionChanged();
                AttributeTableService.RefreshGeoSelection(activeView);

                List<int> selectedOids = AttributeTableService.GetSelectedOids(layer);
                string layerName = TocLayerService.GetLayerDisplayName(layer);

                result = new QueryExecutionResult
                {
                    TargetLayer = layer,
                    LayerName = layerName,
                    MatchedCount = matchedCount,
                    SelectedCount = selectedOids.Count,
                    TotalCount = totalCount,
                    MatchedOids = selectedOids.ToList(),
                    SelectedOids = selectedOids,
                    Description = trimmed,
                    SummaryText = string.Format(
                        CultureInfo.GetCultureInfo("vi-VN"),
                        "Đã chọn {0:N0} / {1:N0} đối tượng (biểu thức khớp {2:N0})",
                        selectedOids.Count,
                        totalCount,
                        matchedCount)
                };

                return true;
            }
            catch (COMException ex)
            {
                errorMessage = BuildFriendlySqlErrorMessage(ex);
                return false;
            }
            catch (Exception ex)
            {
                errorMessage = "Không thể thực thi truy vấn thuộc tính.\nChi tiết: " + ex.Message;
                return false;
            }
            finally
            {
                ArcComHelper.ReleaseComObject(filter);
            }
        }

        /// <summary>
        /// Thực thi truy vấn theo quan hệ không gian (NT-27) hoặc kết hợp thuộc tính + không gian (NT-28).
        /// </summary>
        public static bool ExecuteSpatialQuery(
            IFeatureLayer targetLayer,
            IFeatureLayer sourceLayer,
            SpatialQueryRelation relation,
            double distanceMeters,
            bool useSelectedSourceFeatures,
            string attributeWhereClause,
            esriSelectionResultEnum selectionMethod,
            IActiveView activeView,
            out QueryExecutionResult result,
            out string errorMessage)
        {
            result = null;
            errorMessage = null;

            if (!AttributeTableService.IsValidLayer(targetLayer))
            {
                errorMessage = MissingTargetLayerError;
                return false;
            }

            if (!AttributeTableService.IsValidLayer(sourceLayer))
            {
                errorMessage = MissingSourceLayerError;
                return false;
            }

            if (relation == SpatialQueryRelation.WithinDistance && distanceMeters < 0)
            {
                errorMessage = InvalidDistanceError;
                return false;
            }

            string trimmedWhere = (attributeWhereClause ?? string.Empty).Trim();
            if (trimmedWhere.Length > 0)
            {
                int dummyCount;
                if (!ValidateWhereClause(targetLayer, trimmedWhere, out dummyCount, out errorMessage))
                {
                    return false;
                }
            }

            var targetSelection = targetLayer as IFeatureSelection;
            if (targetSelection == null)
            {
                errorMessage = "Lớp đích không hỗ trợ chọn đối tượng.";
                return false;
            }

            List<IGeometry> sourceGeometries = null;
            try
            {
                IFeatureClass targetFc = targetLayer.FeatureClass;
                int totalCount = SafeFeatureCount(targetFc);
                ISpatialReference targetSr = GetDatasetSpatialReference(targetFc);

                sourceGeometries = CollectSourceGeometries(sourceLayer, useSelectedSourceFeatures);
                if (sourceGeometries.Count == 0)
                {
                    errorMessage = useSelectedSourceFeatures
                        ? "Lớp nguồn không có đối tượng nào đang được chọn."
                        : EmptySourceFeaturesError;
                    return false;
                }

                // Chiếu hình học nguồn về cùng hệ tọa độ với lớp đích và buffer (nếu WithinDistance).
                List<IGeometry> searchGeometries = BuildSearchGeometries(
                    sourceGeometries,
                    relation,
                    distanceMeters,
                    targetSr);

                esriSpatialRelEnum arcRel = relation == SpatialQueryRelation.WithinDistance
                    ? esriSpatialRelEnum.esriSpatialRelIntersects
                    : MapToArcSpatialRel(relation);

                HashSet<int> matchedOidSet = FindMatchingOids(targetLayer, searchGeometries, arcRel, trimmedWhere);
                ReleaseGeometries(searchGeometries);

                List<int> newSelectedOids = ApplySelectionSetMode(
                    targetLayer,
                    matchedOidSet,
                    selectionMethod,
                    activeView);

                string targetName = TocLayerService.GetLayerDisplayName(targetLayer);
                string sourceName = TocLayerService.GetLayerDisplayName(sourceLayer);
                string description = BuildSpatialDescription(sourceName, relation, distanceMeters, trimmedWhere);
                var vi = CultureInfo.GetCultureInfo("vi-VN");

                result = new QueryExecutionResult
                {
                    TargetLayer = targetLayer,
                    LayerName = targetName,
                    MatchedCount = matchedOidSet.Count,
                    SelectedCount = newSelectedOids.Count,
                    TotalCount = totalCount,
                    MatchedOids = matchedOidSet.OrderBy(id => id).ToList(),
                    SelectedOids = newSelectedOids,
                    Description = description,
                    SummaryText = string.Format(
                        vi,
                        "Kết quả: {0:N0} đối tượng {1} {2} (đang chọn {3:N0} / {4:N0})",
                        matchedOidSet.Count,
                        targetName,
                        description,
                        newSelectedOids.Count,
                        totalCount)
                };

                return true;
            }
            catch (COMException ex)
            {
                errorMessage = "Không thể thực thi truy vấn không gian.\nChi tiết: " + ex.Message;
                return false;
            }
            catch (Exception ex)
            {
                errorMessage = "Không thể thực thi truy vấn không gian.\nChi tiết: " + ex.Message;
                return false;
            }
            finally
            {
                ReleaseGeometries(sourceGeometries);
            }
        }

        private static List<IGeometry> CollectSourceGeometries(IFeatureLayer sourceLayer, bool selectedOnly)
        {
            var list = new List<IGeometry>();
            IFeatureClass fc = sourceLayer.FeatureClass;
            if (fc == null) return list;

            ICursor rawCursor = null;
            IFeatureCursor featureCursor = null;
            IQueryFilter filter = null;
            try
            {
                filter = new QueryFilterClass
                {
                    SubFields = fc.ShapeFieldName
                };

                if (selectedOnly)
                {
                    var fs = sourceLayer as IFeatureSelection;
                    ISelectionSet selSet = fs != null ? fs.SelectionSet : null;
                    if (selSet == null || selSet.Count == 0)
                    {
                        return list;
                    }

                    selSet.Search(filter, false, out rawCursor);
                    featureCursor = rawCursor as IFeatureCursor;
                }
                else
                {
                    featureCursor = fc.Search(filter, false);
                }

                if (featureCursor == null) return list;

                IFeature feature;
                while ((feature = featureCursor.NextFeature()) != null)
                {
                    IGeometry shape = feature.ShapeCopy;
                    if (shape != null && !shape.IsEmpty)
                    {
                        list.Add(shape);
                    }
                    else
                    {
                        ArcComHelper.ReleaseComObject(shape);
                    }
                }
            }
            finally
            {
                ArcComHelper.ReleaseComObject(featureCursor);
                if (!ReferenceEquals(rawCursor, featureCursor))
                {
                    ArcComHelper.ReleaseComObject(rawCursor);
                }
                ArcComHelper.ReleaseComObject(filter);
            }

            return list;
        }

        private static List<IGeometry> BuildSearchGeometries(
            List<IGeometry> sourceGeometries,
            SpatialQueryRelation relation,
            double distanceMeters,
            ISpatialReference targetSr)
        {
            var result = new List<IGeometry>();
            if (sourceGeometries == null || sourceGeometries.Count == 0) return result;

            bool needBuffer = relation == SpatialQueryRelation.WithinDistance && distanceMeters > 0;

            // Thử gộp các hình học nguồn cùng loại để giảm số lần quét SpatialFilter.
            IGeometry merged = TryUnionGeometries(sourceGeometries);
            if (merged != null && !merged.IsEmpty)
            {
                IGeometry prepared = PrepareSingleSearchGeometry(merged, needBuffer, distanceMeters, targetSr);
                if (!ReferenceEquals(prepared, merged))
                {
                    ArcComHelper.ReleaseComObject(merged);
                }

                if (prepared != null && !prepared.IsEmpty)
                {
                    result.Add(prepared);
                    return result;
                }
            }
            else
            {
                ArcComHelper.ReleaseComObject(merged);
            }

            // Fallback: xử lý từng hình học nguồn nếu ConstructUnion không thành công.
            for (int i = 0; i < sourceGeometries.Count; i++)
            {
                IGeometry clone = CloneGeometry(sourceGeometries[i]);
                if (clone == null || clone.IsEmpty)
                {
                    ArcComHelper.ReleaseComObject(clone);
                    continue;
                }

                IGeometry prepared = PrepareSingleSearchGeometry(clone, needBuffer, distanceMeters, targetSr);
                if (!ReferenceEquals(prepared, clone))
                {
                    ArcComHelper.ReleaseComObject(clone);
                }

                if (prepared != null && !prepared.IsEmpty)
                {
                    result.Add(prepared);
                }
            }

            return result;
        }

        private static IGeometry PrepareSingleSearchGeometry(
            IGeometry geom,
            bool needBuffer,
            double distanceMeters,
            ISpatialReference targetSr)
        {
            if (geom == null || geom.IsEmpty) return null;

            IGeometry working = geom;
            try
            {
                var topo = working as ITopologicalOperator;
                if (topo != null)
                {
                    topo.Simplify();
                }
            }
            catch
            {
                // giữ nguyên nếu Simplify lỗi
            }

            if (needBuffer)
            {
                IGeometry buffered = BufferGeometryInMeters(working, distanceMeters);
                if (buffered != null && !buffered.IsEmpty)
                {
                    working = buffered;
                }
            }

            if (targetSr != null && working.SpatialReference != null)
            {
                try
                {
                    if (!SpatialReferencesEqual(working.SpatialReference, targetSr))
                    {
                        working.Project(targetSr);
                    }
                }
                catch
                {
                    // giữ nguyên hệ tọa độ gốc nếu không chiếu được
                }
            }

            try
            {
                var topoAfter = working as ITopologicalOperator;
                if (topoAfter != null)
                {
                    topoAfter.Simplify();
                }
            }
            catch
            {
                // bỏ qua
            }

            return working;
        }

        private static IGeometry BufferGeometryInMeters(IGeometry geometry, double distanceMeters)
        {
            if (geometry == null || geometry.IsEmpty || distanceMeters <= 0) return geometry;

            ISpatialReference originalSr = geometry.SpatialReference;
            try
            {
                var projCs = originalSr as IProjectedCoordinateSystem;
                if (projCs != null)
                {
                    double metersPerUnit = projCs.CoordinateUnit != null ? projCs.CoordinateUnit.MetersPerUnit : 1.0;
                    if (metersPerUnit <= 0) metersPerUnit = 1.0;
                    double bufferDist = distanceMeters / metersPerUnit;
                    var topo = geometry as ITopologicalOperator;
                    return topo != null ? topo.Buffer(bufferDist) : geometry;
                }

                var geoCs = originalSr as IGeographicCoordinateSystem;
                if (geoCs != null)
                {
                    IGeometry utmGeom = CloneGeometry(geometry);
                    ISpatialReference utmSr = CreateLocalUtmSpatialReference(geometry);
                    if (utmSr != null && utmGeom != null)
                    {
                        try
                        {
                            utmGeom.Project(utmSr);
                            var utmTopo = utmGeom as ITopologicalOperator;
                            IGeometry bufferedUtm = utmTopo != null ? utmTopo.Buffer(distanceMeters) : null;
                            if (bufferedUtm != null && !bufferedUtm.IsEmpty)
                            {
                                bufferedUtm.Project(originalSr);
                                ArcComHelper.ReleaseComObject(utmGeom);
                                return bufferedUtm;
                            }
                        }
                        catch
                        {
                            ArcComHelper.ReleaseComObject(utmGeom);
                        }
                    }

                    // Fallback xấp xỉ theo độ nếu không chiếu được sang UTM.
                    IEnvelope env = geometry.Envelope;
                    double midLat = env != null && !env.IsEmpty ? (env.YMin + env.YMax) * 0.5 : 0.0;
                    double cosLat = Math.Max(0.1, Math.Abs(Math.Cos(midLat * Math.PI / 180.0)));
                    double approxDeg = distanceMeters / (111320.0 * cosLat);
                    var geoTopo = geometry as ITopologicalOperator;
                    return geoTopo != null ? geoTopo.Buffer(approxDeg) : geometry;
                }

                // Không xác định hệ tọa độ -> giả định đơn vị bản đồ là mét.
                var fallbackTopo = geometry as ITopologicalOperator;
                return fallbackTopo != null ? fallbackTopo.Buffer(distanceMeters) : geometry;
            }
            catch
            {
                return geometry;
            }
        }

        private static ISpatialReference CreateLocalUtmSpatialReference(IGeometry geometry)
        {
            try
            {
                IEnvelope env = geometry.Envelope;
                if (env == null || env.IsEmpty) return null;

                double lon = (env.XMin + env.XMax) * 0.5;
                double lat = (env.YMin + env.YMax) * 0.5;

                int zone = (int)Math.Floor((lon + 180.0) / 6.0) + 1;
                if (zone < 1) zone = 1;
                if (zone > 60) zone = 60;

                int wkid = (lat >= 0 ? Wgs84UtmNorthBaseWkid : Wgs84UtmSouthBaseWkid) + (zone - 1);
                var factory = new SpatialReferenceEnvironmentClass();
                return factory.CreateProjectedCoordinateSystem(wkid);
            }
            catch
            {
                return null;
            }
        }

        private static IGeometry TryUnionGeometries(List<IGeometry> geometries)
        {
            if (geometries == null || geometries.Count == 0) return null;
            if (geometries.Count == 1)
            {
                return CloneGeometry(geometries[0]);
            }

            IGeometry first = geometries[0];
            IGeometryBag bag = null;
            try
            {
                bag = new GeometryBagClass
                {
                    SpatialReference = first.SpatialReference
                };
                var bagCol = (IGeometryCollection)bag;
                object missing = Type.Missing;

                for (int i = 0; i < geometries.Count; i++)
                {
                    IGeometry g = geometries[i];
                    if (g == null || g.IsEmpty) continue;
                    if (g.GeometryType != first.GeometryType) return null;
                    bagCol.AddGeometry(g, ref missing, ref missing);
                }

                IGeometry target = CreateEmptyGeometryOfType(first.GeometryType, first.SpatialReference);
                var topo = target as ITopologicalOperator;
                if (topo == null)
                {
                    ArcComHelper.ReleaseComObject(target);
                    return null;
                }

                topo.ConstructUnion((IEnumGeometry)bag);
                return target;
            }
            catch
            {
                return null;
            }
            finally
            {
                ArcComHelper.ReleaseComObject(bag);
            }
        }

        private static HashSet<int> FindMatchingOids(
            IFeatureLayer targetLayer,
            List<IGeometry> searchGeometries,
            esriSpatialRelEnum spatialRel,
            string attributeWhereClause)
        {
            var matchedOids = new HashSet<int>();
            IFeatureClass targetFc = targetLayer.FeatureClass;
            if (targetFc == null || searchGeometries == null || searchGeometries.Count == 0)
            {
                return matchedOids;
            }

            string effectiveWhere = CombineWithDefinitionExpression(targetLayer, attributeWhereClause);
            string subFields = targetFc.HasOID ? targetFc.OIDFieldName : string.Empty;

            for (int i = 0; i < searchGeometries.Count; i++)
            {
                IGeometry searchGeom = searchGeometries[i];
                if (searchGeom == null || searchGeom.IsEmpty) continue;

                ISpatialFilter filter = null;
                IFeatureCursor cursor = null;
                try
                {
                    filter = new SpatialFilterClass
                    {
                        Geometry = searchGeom,
                        GeometryField = targetFc.ShapeFieldName,
                        SpatialRel = spatialRel
                    };

                    if (!string.IsNullOrEmpty(subFields))
                    {
                        filter.SubFields = subFields;
                    }

                    if (!string.IsNullOrEmpty(effectiveWhere))
                    {
                        filter.WhereClause = effectiveWhere;
                    }

                    cursor = targetFc.Search(filter, true);
                    IFeature feature;
                    while ((feature = cursor.NextFeature()) != null)
                    {
                        matchedOids.Add(feature.OID);
                    }
                }
                finally
                {
                    ArcComHelper.ReleaseComObject(cursor);
                    ArcComHelper.ReleaseComObject(filter);
                }
            }

            return matchedOids;
        }

        private static List<int> ApplySelectionSetMode(
            IFeatureLayer targetLayer,
            HashSet<int> matchedOids,
            esriSelectionResultEnum selectionMethod,
            IActiveView activeView)
        {
            var currentOids = new HashSet<int>(AttributeTableService.GetSelectedOids(targetLayer));
            HashSet<int> finalOids;

            switch (selectionMethod)
            {
                case esriSelectionResultEnum.esriSelectionResultAdd:
                    finalOids = new HashSet<int>(currentOids);
                    finalOids.UnionWith(matchedOids);
                    break;
                case esriSelectionResultEnum.esriSelectionResultSubtract:
                    finalOids = new HashSet<int>(currentOids);
                    finalOids.ExceptWith(matchedOids);
                    break;
                case esriSelectionResultEnum.esriSelectionResultAnd:
                    finalOids = new HashSet<int>(currentOids);
                    finalOids.IntersectWith(matchedOids);
                    break;
                default:
                    finalOids = new HashSet<int>(matchedOids);
                    break;
            }

            List<int> sorted = finalOids.OrderBy(id => id).ToList();
            AttributeTableService.SetSelectionByOids(targetLayer, sorted, activeView);
            return sorted;
        }

        private static esriSpatialRelEnum MapToArcSpatialRel(SpatialQueryRelation relation)
        {
            switch (relation)
            {
                case SpatialQueryRelation.Within:
                    return esriSpatialRelEnum.esriSpatialRelWithin;
                case SpatialQueryRelation.Contains:
                    return esriSpatialRelEnum.esriSpatialRelContains;
                case SpatialQueryRelation.Touches:
                    return esriSpatialRelEnum.esriSpatialRelTouches;
                default:
                    return esriSpatialRelEnum.esriSpatialRelIntersects;
            }
        }

        private static string BuildSpatialDescription(
            string sourceName,
            SpatialQueryRelation relation,
            double distanceMeters,
            string whereClause)
        {
            var vi = CultureInfo.GetCultureInfo("vi-VN");
            string spatialPart;
            if (relation == SpatialQueryRelation.WithinDistance)
            {
                string distText = distanceMeters % 1 == 0
                    ? distanceMeters.ToString("N0", vi)
                    : distanceMeters.ToString("N1", vi);
                spatialPart = string.Format("cách {0} ≤ {1} m", sourceName, distText);
            }
            else
            {
                spatialPart = string.Format("{0} {1}", GetRelationDisplayName(relation), sourceName);
            }

            if (!string.IsNullOrWhiteSpace(whereClause))
            {
                return spatialPart + " và " + whereClause;
            }

            return spatialPart;
        }

        private static string CombineWithDefinitionExpression(IFeatureLayer layer, string whereClause)
        {
            string expr = (whereClause ?? string.Empty).Trim();
            string defExpr = string.Empty;
            try
            {
                var def = layer as IFeatureLayerDefinition;
                if (def != null && !string.IsNullOrWhiteSpace(def.DefinitionExpression))
                {
                    defExpr = def.DefinitionExpression.Trim();
                }
            }
            catch
            {
                defExpr = string.Empty;
            }

            if (defExpr.Length == 0) return expr;
            if (expr.Length == 0) return defExpr;
            return "(" + defExpr + ") AND (" + expr + ")";
        }

        private static ISQLSyntax GetSqlSyntax(IFeatureLayer layer)
        {
            try
            {
                var dataset = layer != null ? layer.FeatureClass as IDataset : null;
                return dataset != null ? dataset.Workspace as ISQLSyntax : null;
            }
            catch
            {
                return null;
            }
        }

        private static bool IsPersonalGeodatabase(IFeatureLayer layer)
        {
            try
            {
                var dataset = layer != null ? layer.FeatureClass as IDataset : null;
                IWorkspace ws = dataset != null ? dataset.Workspace : null;
                if (ws == null) return false;
                string progId = ws.WorkspaceFactory != null ? ws.WorkspaceFactory.GetClassID().Value.ToString() : string.Empty;
                string path = ws.PathName ?? string.Empty;
                return path.EndsWith(".mdb", StringComparison.OrdinalIgnoreCase)
                    || progId.IndexOf("71FE75F0", StringComparison.OrdinalIgnoreCase) >= 0;
            }
            catch
            {
                return false;
            }
        }

        private static ISpatialReference GetDatasetSpatialReference(IFeatureClass fc)
        {
            try
            {
                var geoDataset = fc as IGeoDataset;
                return geoDataset != null ? geoDataset.SpatialReference : null;
            }
            catch
            {
                return null;
            }
        }

        private static bool SpatialReferencesEqual(ISpatialReference a, ISpatialReference b)
        {
            if (a == null || b == null) return false;
            try
            {
                return a.FactoryCode != 0 && b.FactoryCode != 0
                    ? a.FactoryCode == b.FactoryCode
                    : string.Equals(a.Name, b.Name, StringComparison.OrdinalIgnoreCase);
            }
            catch
            {
                return false;
            }
        }

        private static IGeometry CloneGeometry(IGeometry source)
        {
            if (source == null) return null;
            var clone = source as ESRI.ArcGIS.esriSystem.IClone;
            return clone != null ? clone.Clone() as IGeometry : source;
        }

        private static IGeometry CreateEmptyGeometryOfType(esriGeometryType type, ISpatialReference sr)
        {
            switch (type)
            {
                case esriGeometryType.esriGeometryPoint:
                case esriGeometryType.esriGeometryMultipoint:
                    return new MultipointClass { SpatialReference = sr };
                case esriGeometryType.esriGeometryPolyline:
                case esriGeometryType.esriGeometryLine:
                    return new PolylineClass { SpatialReference = sr };
                default:
                    return new PolygonClass { SpatialReference = sr };
            }
        }

        private static void ReleaseGeometries(List<IGeometry> geometries)
        {
            if (geometries == null) return;
            for (int i = 0; i < geometries.Count; i++)
            {
                ArcComHelper.ReleaseComObject(geometries[i]);
            }
            geometries.Clear();
        }

        private static int SafeFeatureCount(IFeatureClass fc)
        {
            if (fc == null) return 0;
            try
            {
                return fc.FeatureCount(null);
            }
            catch
            {
                return 0;
            }
        }

        private static string FormatGeometryLabel(esriGeometryType shapeType)
        {
            switch (shapeType)
            {
                case esriGeometryType.esriGeometryPoint:
                case esriGeometryType.esriGeometryMultipoint:
                    return "Điểm";
                case esriGeometryType.esriGeometryPolyline:
                case esriGeometryType.esriGeometryLine:
                    return "Đường";
                case esriGeometryType.esriGeometryPolygon:
                    return "Vùng";
                default:
                    return "Không xác định";
            }
        }

        private static string BuildValueKey(object raw, bool isNumeric, bool isDate)
        {
            if (isNumeric)
            {
                double d = Convert.ToDouble(raw, CultureInfo.InvariantCulture);
                return d.ToString("R", CultureInfo.InvariantCulture);
            }
            if (isDate && raw is DateTime dt)
            {
                return dt.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            }
            return Convert.ToString(raw) ?? string.Empty;
        }

        private static string FormatUniqueValueDisplay(object raw, bool isNumeric, bool isDate)
        {
            if (isDate && raw is DateTime dt)
            {
                return dt.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
            }
            if (isNumeric)
            {
                return Convert.ToString(raw, CultureInfo.InvariantCulture);
            }
            return Convert.ToString(raw) ?? string.Empty;
        }

        private static void SortUniqueValueItems(List<UniqueValueItem> items, bool isNumeric, bool isDate)
        {
            items.Sort((a, b) =>
            {
                if (isNumeric)
                {
                    double da = Convert.ToDouble(a.RawValue, CultureInfo.InvariantCulture);
                    double db = Convert.ToDouble(b.RawValue, CultureInfo.InvariantCulture);
                    return da.CompareTo(db);
                }
                if (isDate && a.RawValue is DateTime ta && b.RawValue is DateTime tb)
                {
                    return ta.CompareTo(tb);
                }
                return string.Compare(a.DisplayText, b.DisplayText, StringComparison.CurrentCultureIgnoreCase);
            });
        }

        private static string BuildFriendlySqlErrorMessage(COMException ex)
        {
            return "Biểu thức SQL không hợp lệ. Vui lòng kiểm tra lại tên trường, toán tử và định dạng giá trị.\n"
                + "Lưu ý: chuỗi ký tự đặt trong dấu nháy đơn ('...'), tên trường có ký tự đặc biệt đặt trong dấu ngoặc kép (\"...\").\n\n"
                + "Chi tiết kỹ thuật: " + ex.Message;
        }
    }
}
