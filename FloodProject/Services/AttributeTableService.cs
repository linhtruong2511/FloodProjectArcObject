using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using ESRI.ArcGIS.Carto;
using ESRI.ArcGIS.Controls;
using ESRI.ArcGIS.Display;
using ESRI.ArcGIS.Geodatabase;
using ESRI.ArcGIS.Geometry;
using FloodProject.Utils;

namespace FloodProject.Services
{
    /// <summary>Một mục lựa chọn của miền giá trị danh mục (CodedValueDomain).</summary>
    public sealed class CodedDomainOption
    {
        public object RawValue { get; set; }
        public string CodeKey { get; set; }
        public string DisplayName { get; set; }
        public bool IsEmptyOption { get; set; }

        public override string ToString()
        {
            return DisplayName ?? string.Empty;
        }
    }

    /// <summary>Thông tin mô tả một trường thuộc tính hiển thị trên bảng thuộc tính (UC05.1–UC05.3).</summary>
    public sealed class AttributeFieldInfo
    {
        public int Index { get; set; }
        public string Name { get; set; }
        public string AliasName { get; set; }
        public string DisplayName { get; set; }
        public string TypeLabel { get; set; }
        public esriFieldType FieldType { get; set; }
        public bool IsOid { get; set; }
        public bool IsNumeric { get; set; }
        public bool IsEditable { get; set; }
        public bool IsNullable { get; set; }
        public bool IsRequired { get; set; }
        public bool IsSystemField { get; set; }
        public bool CanEdit { get; set; }
        public int Length { get; set; }
        public object DefaultValue { get; set; }
        public string DomainName { get; set; }
        public bool HasCodedDomain { get; set; }
        public bool HasRangeDomain { get; set; }
        public object RangeMin { get; set; }
        public object RangeMax { get; set; }
        public List<CodedDomainOption> CodedValues { get; set; } = new List<CodedDomainOption>();
        public Type ColumnType { get; set; }
    }

    /// <summary>Metadata cấu trúc bảng thuộc tính của một lớp vector.</summary>
    public sealed class AttributeTableMetadata
    {
        public string LayerName { get; set; }
        public string GeometryTypeLabel { get; set; }
        public bool HasOid { get; set; }
        public string OidFieldName { get; set; }
        public int TotalCount { get; set; }
        public List<AttributeFieldInfo> Fields { get; set; } = new List<AttributeFieldInfo>();
    }

    /// <summary>
    /// Cung cấp nghiệp vụ đọc bảng thuộc tính theo trang (NT-13) và liên kết hai chiều
    /// Bảng – Bản đồ (NT-14): chọn đối tượng, phóng tới, nhấp nháy hình học (UC05.1).
    /// </summary>
    public static class AttributeTableService
    {
        public const string EmptyLayerMessage = "Lớp này chưa có bản ghi";
        public const string NoSelectedRecordsMessage = "Không có bản ghi nào đang được chọn";
        public const string InvalidLayerError = "Lớp vector không hợp lệ hoặc đã mất nguồn dữ liệu.";
        public const string NoSelectionPrompt = "Chưa có đối tượng nào được chọn.";
        public const int MaxFlashFeatures = 20;
        private const double DefaultPointZoomHalfSize = 150.0;
        private const double EnvelopePaddingRatio = 0.15;

        public static bool IsValidLayer(IFeatureLayer layer)
        {
            return VectorSymbologyService.IsValidGeoFeatureLayer(layer);
        }

        public static bool TryGetMetadata(
            IFeatureLayer layer,
            out AttributeTableMetadata metadata,
            out string errorMessage)
        {
            metadata = null;
            errorMessage = null;

            if (!IsValidLayer(layer))
            {
                errorMessage = InvalidLayerError;
                return false;
            }

            try
            {
                IFeatureClass fc = layer.FeatureClass;
                if (fc == null)
                {
                    errorMessage = InvalidLayerError;
                    return false;
                }

                var meta = new AttributeTableMetadata
                {
                    LayerName = TocLayerService.GetLayerDisplayName(layer),
                    GeometryTypeLabel = FormatGeometryTypeShort(fc.ShapeType),
                    HasOid = fc.HasOID,
                    OidFieldName = fc.HasOID ? fc.OIDFieldName : null,
                    TotalCount = SafeFeatureCount(fc)
                };

                IFields fields = fc.Fields;
                if (fields != null)
                {
                    for (int i = 0; i < fields.FieldCount; i++)
                    {
                        IField field = fields.get_Field(i);
                        if (field == null) continue;
                        if (ShouldSkipField(field.Type)) continue;

                        string name = field.Name ?? string.Empty;
                        string alias = field.AliasName ?? string.Empty;
                        bool isOid = field.Type == esriFieldType.esriFieldTypeOID
                            || (meta.HasOid && string.Equals(name, meta.OidFieldName, StringComparison.OrdinalIgnoreCase));

                        bool isSystem = FieldManagementService.IsSystemField(fc, field);
                        bool isEditable = field.Editable;
                        bool isNullable = field.IsNullable;
                        bool canEdit = !isSystem && isEditable && !isOid;
                        bool isRequired = canEdit && !isNullable;

                        var info = new AttributeFieldInfo
                        {
                            Index = i,
                            Name = name,
                            AliasName = alias,
                            DisplayName = string.IsNullOrWhiteSpace(alias) ? name : alias,
                            TypeLabel = FormatFieldTypeLabel(field.Type),
                            FieldType = field.Type,
                            IsOid = isOid,
                            IsNumeric = VectorSymbologyService.IsNumericFieldType(field.Type),
                            IsEditable = isEditable,
                            IsNullable = isNullable,
                            IsRequired = isRequired,
                            IsSystemField = isSystem,
                            CanEdit = canEdit,
                            Length = field.Length,
                            DefaultValue = SafeGetDefaultValue(field),
                            ColumnType = MapColumnType(field.Type)
                        };

                        PopulateDomainInfo(field, info);
                        meta.Fields.Add(info);
                    }

                    // Đảm bảo cột OID luôn nằm đầu tiên để dễ tra cứu.
                    int oidIdx = meta.Fields.FindIndex(f => f.IsOid);
                    if (oidIdx > 0)
                    {
                        AttributeFieldInfo oidField = meta.Fields[oidIdx];
                        meta.Fields.RemoveAt(oidIdx);
                        meta.Fields.Insert(0, oidField);
                    }
                }

                metadata = meta;
                return true;
            }
            catch (COMException ex)
            {
                errorMessage = "Không thể đọc cấu trúc bảng thuộc tính.\nChi tiết: " + ex.Message;
                return false;
            }
            catch (Exception ex)
            {
                errorMessage = "Không thể đọc cấu trúc bảng thuộc tính.\nChi tiết: " + ex.Message;
                return false;
            }
        }

        /// <summary>
        /// Đọc danh sách OID (chỉ lấy 1 cột OID, recycling=true) để phân trang nhanh cho lớp lớn (> 10.000 bản ghi).
        /// </summary>
        public static bool LoadAllOids(
            IFeatureClass featureClass,
            string oidFieldName,
            out List<int> oids,
            out string errorMessage)
        {
            oids = new List<int>();
            errorMessage = null;

            if (featureClass == null || !featureClass.HasOID || string.IsNullOrEmpty(oidFieldName))
            {
                return true;
            }

            IQueryFilter filter = null;
            IFeatureCursor cursor = null;
            try
            {
                filter = new QueryFilterClass();
                filter.SubFields = oidFieldName;
                cursor = featureClass.Search(filter, true);

                IFeature feature;
                while ((feature = cursor.NextFeature()) != null)
                {
                    oids.Add(feature.OID);
                }

                oids.Sort();
                return true;
            }
            catch (COMException ex)
            {
                errorMessage = "Không thể đọc danh sách mã đối tượng (OID).\nChi tiết: " + ex.Message;
                return false;
            }
            catch (Exception ex)
            {
                errorMessage = "Không thể đọc danh sách mã đối tượng (OID).\nChi tiết: " + ex.Message;
                return false;
            }
            finally
            {
                ArcComHelper.ReleaseComObject(cursor);
                ArcComHelper.ReleaseComObject(filter);
            }
        }

        /// <summary>Lấy danh sách OID đang chọn trên bản đồ của lớp (đã sắp xếp tăng dần).</summary>
        public static List<int> GetSelectedOids(IFeatureLayer layer)
        {
            var result = new List<int>();
            var featureSelection = layer as IFeatureSelection;
            if (featureSelection == null) return result;

            ISelectionSet selectionSet = null;
            IEnumIDs enumIds = null;
            try
            {
                selectionSet = featureSelection.SelectionSet;
                if (selectionSet == null || selectionSet.Count == 0) return result;

                enumIds = selectionSet.IDs;
                if (enumIds == null) return result;

                enumIds.Reset();
                int id = enumIds.Next();
                while (id != -1)
                {
                    result.Add(id);
                    id = enumIds.Next();
                }

                result.Sort();
            }
            catch
            {
                // trả về danh sách hiện có nếu COM selection không đọc được
            }
            finally
            {
                ArcComHelper.ReleaseComObject(enumIds);
            }

            return result;
        }

        public static int GetSelectedCount(IFeatureLayer layer)
        {
            var featureSelection = layer as IFeatureSelection;
            if (featureSelection == null) return 0;

            try
            {
                ISelectionSet selectionSet = featureSelection.SelectionSet;
                return selectionSet != null ? selectionSet.Count : 0;
            }
            catch
            {
                return 0;
            }
        }

        /// <summary>Nạp một trang dữ liệu vào DataTable theo danh sách OID (hoặc tuần tự nếu lớp không có OID).</summary>
        public static bool LoadPage(
            IFeatureClass featureClass,
            AttributeTableMetadata metadata,
            IList<int> sourceOids,
            int pageIndex,
            int pageSize,
            out DataTable table,
            out string errorMessage)
        {
            return LoadPage(featureClass, metadata, sourceOids, pageIndex, pageSize, false, out table, out errorMessage);
        }

        /// <summary>
        /// Nạp một trang dữ liệu vào DataTable. Khi <paramref name="forEditing"/> = true, các cột
        /// có CodedValueDomain dùng khóa chuỗi và các cột còn lại dùng typeof(object) để giữ nguyên
        /// giá trị nhập sai kiểu cho việc tô đỏ và báo lỗi trực quan trên lưới (UC05.3).
        /// </summary>
        public static bool LoadPage(
            IFeatureClass featureClass,
            AttributeTableMetadata metadata,
            IList<int> sourceOids,
            int pageIndex,
            int pageSize,
            bool forEditing,
            out DataTable table,
            out string errorMessage)
        {
            table = CreateEmptyTable(metadata, forEditing);
            errorMessage = null;

            if (featureClass == null || metadata == null || pageSize <= 0 || pageIndex < 0)
            {
                return true;
            }

            int start = pageIndex * pageSize;
            if (metadata.HasOid)
            {
                if (sourceOids == null || start >= sourceOids.Count)
                {
                    return true;
                }

                int take = Math.Min(pageSize, sourceOids.Count - start);
                var pageOids = new int[take];
                for (int i = 0; i < take; i++)
                {
                    pageOids[i] = sourceOids[start + i];
                }

                return FillPageByOids(featureClass, metadata, pageOids, table, forEditing, out errorMessage);
            }

            return FillPageSequentially(featureClass, metadata, start, pageSize, table, forEditing, out errorMessage);
        }

        private static bool FillPageByOids(
            IFeatureClass featureClass,
            AttributeTableMetadata metadata,
            int[] pageOids,
            DataTable table,
            bool forEditing,
            out string errorMessage)
        {
            errorMessage = null;
            var rowsByOid = new Dictionary<int, object[]>(pageOids.Length);

            IFeatureCursor cursor = null;
            try
            {
                cursor = featureClass.GetFeatures(pageOids, true);
                ReadCursorIntoDictionary(cursor, metadata, rowsByOid, forEditing);
            }
            catch
            {
                // Fallback an toàn khi một số provider không hỗ trợ GetFeatures với mảng lớn.
                ArcComHelper.ReleaseComObject(cursor);
                cursor = null;

                if (!TryReadFeaturesByChunks(featureClass, metadata, pageOids, rowsByOid, forEditing, out errorMessage))
                {
                    return false;
                }
            }
            finally
            {
                ArcComHelper.ReleaseComObject(cursor);
            }

            table.BeginLoadData();
            try
            {
                foreach (int oid in pageOids)
                {
                    object[] values;
                    if (rowsByOid.TryGetValue(oid, out values))
                    {
                        table.Rows.Add(values);
                    }
                }
            }
            finally
            {
                table.EndLoadData();
            }

            return true;
        }

        private static bool TryReadFeaturesByChunks(
            IFeatureClass featureClass,
            AttributeTableMetadata metadata,
            int[] pageOids,
            Dictionary<int, object[]> rowsByOid,
            bool forEditing,
            out string errorMessage)
        {
            errorMessage = null;
            const int chunkSize = 200;
            string subFields = BuildSubFields(metadata);

            for (int offset = 0; offset < pageOids.Length; offset += chunkSize)
            {
                int count = Math.Min(chunkSize, pageOids.Length - offset);
                var ids = new string[count];
                for (int i = 0; i < count; i++)
                {
                    ids[i] = pageOids[offset + i].ToString(CultureInfo.InvariantCulture);
                }

                IQueryFilter filter = null;
                IFeatureCursor cursor = null;
                try
                {
                    filter = new QueryFilterClass();
                    filter.SubFields = subFields;
                    filter.WhereClause = metadata.OidFieldName + " IN (" + string.Join(",", ids) + ")";
                    cursor = featureClass.Search(filter, true);
                    ReadCursorIntoDictionary(cursor, metadata, rowsByOid, forEditing);
                }
                catch (COMException ex)
                {
                    errorMessage = "Không thể nạp trang dữ liệu thuộc tính.\nChi tiết: " + ex.Message;
                    return false;
                }
                catch (Exception ex)
                {
                    errorMessage = "Không thể nạp trang dữ liệu thuộc tính.\nChi tiết: " + ex.Message;
                    return false;
                }
                finally
                {
                    ArcComHelper.ReleaseComObject(cursor);
                    ArcComHelper.ReleaseComObject(filter);
                }
            }

            return true;
        }

        private static void ReadCursorIntoDictionary(
            IFeatureCursor cursor,
            AttributeTableMetadata metadata,
            Dictionary<int, object[]> rowsByOid,
            bool forEditing)
        {
            if (cursor == null) return;

            int fieldCount = metadata.Fields.Count;
            IFeature feature;
            while ((feature = cursor.NextFeature()) != null)
            {
                var rowValues = new object[fieldCount];
                for (int i = 0; i < fieldCount; i++)
                {
                    AttributeFieldInfo info = metadata.Fields[i];
                    object raw = info.IsOid ? (object)feature.OID : SafeGetValue(feature, info.Index);
                    rowValues[i] = ConvertCellValue(raw, info, forEditing);
                }

                rowsByOid[feature.OID] = rowValues;
            }
        }

        private static bool FillPageSequentially(
            IFeatureClass featureClass,
            AttributeTableMetadata metadata,
            int skip,
            int take,
            DataTable table,
            bool forEditing,
            out string errorMessage)
        {
            errorMessage = null;
            IQueryFilter filter = null;
            IFeatureCursor cursor = null;

            try
            {
                filter = new QueryFilterClass();
                filter.SubFields = BuildSubFields(metadata);
                cursor = featureClass.Search(filter, true);

                int index = 0;
                int loaded = 0;
                int fieldCount = metadata.Fields.Count;
                table.BeginLoadData();

                IFeature feature;
                while ((feature = cursor.NextFeature()) != null)
                {
                    if (index < skip)
                    {
                        index++;
                        continue;
                    }

                    if (loaded >= take) break;

                    var rowValues = new object[fieldCount];
                    for (int i = 0; i < fieldCount; i++)
                    {
                        AttributeFieldInfo info = metadata.Fields[i];
                        rowValues[i] = ConvertCellValue(SafeGetValue(feature, info.Index), info, forEditing);
                    }

                    table.Rows.Add(rowValues);
                    loaded++;
                    index++;
                }

                return true;
            }
            catch (COMException ex)
            {
                errorMessage = "Không thể nạp dữ liệu thuộc tính.\nChi tiết: " + ex.Message;
                return false;
            }
            catch (Exception ex)
            {
                errorMessage = "Không thể nạp dữ liệu thuộc tính.\nChi tiết: " + ex.Message;
                return false;
            }
            finally
            {
                table.EndLoadData();
                ArcComHelper.ReleaseComObject(cursor);
                ArcComHelper.ReleaseComObject(filter);
            }
        }

        /// <summary>Cập nhật tập đối tượng được chọn trên lớp bản đồ theo danh sách OID.</summary>
        public static void SetSelectionByOids(
            IFeatureLayer layer,
            ICollection<int> oids,
            IActiveView activeView)
        {
            var featureSelection = layer as IFeatureSelection;
            if (featureSelection == null) return;

            try
            {
                featureSelection.Clear();

                if (oids != null && oids.Count > 0)
                {
                    int[] oidArray = oids is int[] arr ? arr : oids.ToArray();
                    ISelectionSet selectionSet = featureSelection.SelectionSet;
                    if (selectionSet != null)
                    {
                        selectionSet.AddList(oidArray.Length, ref oidArray[0]);
                    }
                }

                featureSelection.SelectionChanged();
                RefreshGeoSelection(activeView);
            }
            catch
            {
                // giữ nguyên trạng thái chọn nếu không thể cập nhật COM selection
            }
        }

        public static void SelectAll(IFeatureLayer layer, IActiveView activeView)
        {
            var featureSelection = layer as IFeatureSelection;
            if (featureSelection == null) return;

            try
            {
                featureSelection.SelectFeatures(null, esriSelectionResultEnum.esriSelectionResultNew, false);
                featureSelection.SelectionChanged();
                RefreshGeoSelection(activeView);
            }
            catch
            {
                // bỏ qua nếu lớp không hỗ trợ chọn tất cả
            }
        }

        public static void ClearSelection(IFeatureLayer layer, IActiveView activeView)
        {
            var featureSelection = layer as IFeatureSelection;
            if (featureSelection == null) return;

            try
            {
                featureSelection.Clear();
                featureSelection.SelectionChanged();
                RefreshGeoSelection(activeView);
            }
            catch
            {
                // bỏ qua nếu không thể xóa chọn
            }
        }

        /// <summary>Phóng tới và nhấp nháy các đối tượng tương ứng với danh sách OID (UC05.1 / NT-14).</summary>
        public static bool ZoomAndFlashOids(
            IFeatureLayer layer,
            ICollection<int> oids,
            AxMapControl mapControl,
            bool flash)
        {
            if (!IsValidLayer(layer) || mapControl == null || oids == null || oids.Count == 0)
            {
                return false;
            }

            IEnvelope zoomEnvelope;
            List<IGeometry> geometriesToFlash;
            if (!TryBuildExtentAndFlashGeometries(layer.FeatureClass, oids, mapControl, flash, out zoomEnvelope, out geometriesToFlash))
            {
                return false;
            }

            try
            {
                IActiveView activeView = mapControl.ActiveView;
                if (activeView != null && zoomEnvelope != null && !zoomEnvelope.IsEmpty)
                {
                    activeView.Extent = zoomEnvelope;
                    activeView.Refresh();

                    // Ép vẽ xong khung nhìn mới trước khi flash để không bị flash trên ảnh cũ / sai vị trí.
                    mapControl.Update();
                    if (activeView.ScreenDisplay != null)
                    {
                        activeView.ScreenDisplay.UpdateWindow();
                    }
                }

                if (flash && geometriesToFlash.Count > 0)
                {
                    FlashGeometries(mapControl, geometriesToFlash);
                }

                return true;
            }
            catch
            {
                return false;
            }
            finally
            {
                for (int i = 0; i < geometriesToFlash.Count; i++)
                {
                    ArcComHelper.ReleaseComObject(geometriesToFlash[i]);
                }
            }
        }

        private static bool TryBuildExtentAndFlashGeometries(
            IFeatureClass featureClass,
            ICollection<int> oids,
            AxMapControl mapControl,
            bool collectFlashGeometries,
            out IEnvelope zoomEnvelope,
            out List<IGeometry> geometriesToFlash)
        {
            zoomEnvelope = null;
            geometriesToFlash = new List<IGeometry>();

            if (featureClass == null || !featureClass.HasOID || oids == null || oids.Count == 0)
            {
                return false;
            }

            int[] oidArray = oids is int[] arr ? arr : oids.ToArray();
            bool shouldCollectFlash = collectFlashGeometries && oidArray.Length <= MaxFlashFeatures;

            IEnvelope combined = new EnvelopeClass();
            bool hasAnyEnvelope = false;

            ISpatialReference mapSr = null;
            try
            {
                mapSr = mapControl.Map != null ? mapControl.Map.SpatialReference : null;
            }
            catch
            {
                mapSr = null;
            }

            IFeatureCursor cursor = null;
            try
            {
                cursor = featureClass.GetFeatures(oidArray, true);
                IFeature feature;
                while ((feature = cursor.NextFeature()) != null)
                {
                    IGeometry shape = feature.ShapeCopy;
                    if (shape == null || shape.IsEmpty)
                    {
                        ArcComHelper.ReleaseComObject(shape);
                        continue;
                    }

                    if (mapSr != null && shape.SpatialReference != null)
                    {
                        try
                        {
                            shape.Project(mapSr);
                        }
                        catch
                        {
                            // giữ nguyên hệ tọa độ gốc nếu không chiếu được
                        }
                    }

                    IEnvelope env = shape.Envelope;
                    if (env != null && !env.IsEmpty)
                    {
                        if (!hasAnyEnvelope)
                        {
                            combined.PutCoords(env.XMin, env.YMin, env.XMax, env.YMax);
                            hasAnyEnvelope = true;
                        }
                        else
                        {
                            combined.Union(env);
                        }
                    }

                    if (shouldCollectFlash)
                    {
                        geometriesToFlash.Add(shape);
                    }
                    else
                    {
                        ArcComHelper.ReleaseComObject(shape);
                    }
                }
            }
            catch
            {
                // trả false nếu không thể đọc hình học
            }
            finally
            {
                ArcComHelper.ReleaseComObject(cursor);
            }

            if (!hasAnyEnvelope || combined.IsEmpty)
            {
                return false;
            }

            double width = combined.Width;
            double height = combined.Height;

            if (width <= 0 && height <= 0)
            {
                // Điểm đơn lẻ: giữ khung nhìn hợp lý thay vì phóng vô hạn vào 0x0.
                double halfW = DefaultPointZoomHalfSize;
                double halfH = DefaultPointZoomHalfSize;
                try
                {
                    IEnvelope current = mapControl.ActiveView != null ? mapControl.ActiveView.Extent : null;
                    if (current != null && !current.IsEmpty && current.Width > 0 && current.Height > 0)
                    {
                        halfW = Math.Min(current.Width * 0.25, Math.Max(current.Width * 0.05, 50.0));
                        halfH = Math.Min(current.Height * 0.25, Math.Max(current.Height * 0.05, 50.0));
                    }
                }
                catch
                {
                    // dùng kích thước mặc định
                }

                combined.Expand(halfW, halfH, false);
            }
            else
            {
                double expandX = width > 0 ? 1.0 + EnvelopePaddingRatio : 1.0;
                double expandY = height > 0 ? 1.0 + EnvelopePaddingRatio : 1.0;
                combined.Expand(expandX, expandY, true);

                if (width <= 0)
                {
                    double pad = Math.Max(height * 0.15, 10.0);
                    combined.Expand(pad, 0, false);
                }
                if (height <= 0)
                {
                    double pad = Math.Max(width * 0.15, 10.0);
                    combined.Expand(0, pad, false);
                }
            }

            zoomEnvelope = combined;
            return true;
        }

        private static void FlashGeometries(AxMapControl mapControl, IList<IGeometry> geometries)
        {
            if (mapControl == null || geometries == null || geometries.Count == 0) return;

            IGeometry combined = null;
            bool ownsCombined = false;
            object symbol = null;

            try
            {
                if (geometries.Count == 1)
                {
                    combined = geometries[0];
                }
                else
                {
                    combined = CombineGeometriesForFlash(geometries);
                    ownsCombined = combined != null;
                }

                if (combined == null || combined.IsEmpty) return;

                symbol = CreateFlashSymbol(combined.GeometryType);
                mapControl.FlashShape(combined, 2, 120, symbol);
            }
            catch
            {
                // bỏ qua nếu thiết bị đồ họa tạm thời không vẽ được flash
            }
            finally
            {
                ArcComHelper.ReleaseComObject(symbol);
                if (ownsCombined)
                {
                    ArcComHelper.ReleaseComObject(combined);
                }
            }
        }

        private static IGeometry CombineGeometriesForFlash(IList<IGeometry> geometries)
        {
            IGeometry first = geometries.FirstOrDefault(g => g != null && !g.IsEmpty);
            if (first == null) return null;

            object missing = Type.Missing;
            switch (first.GeometryType)
            {
                case esriGeometryType.esriGeometryPoint:
                case esriGeometryType.esriGeometryMultipoint:
                {
                    var multipoint = new MultipointClass { SpatialReference = first.SpatialReference };
                    var pointCol = (IPointCollection)multipoint;
                    for (int i = 0; i < geometries.Count; i++)
                    {
                        IGeometry g = geometries[i];
                        if (g == null || g.IsEmpty) continue;
                        if (g is IPoint pt)
                        {
                            pointCol.AddPoint(pt, ref missing, ref missing);
                        }
                        else if (g is IPointCollection pc)
                        {
                            pointCol.AddPointCollection(pc);
                        }
                    }
                    return multipoint;
                }

                case esriGeometryType.esriGeometryPolyline:
                case esriGeometryType.esriGeometryLine:
                {
                    var polyline = new PolylineClass { SpatialReference = first.SpatialReference };
                    var targetCol = (IGeometryCollection)polyline;
                    for (int i = 0; i < geometries.Count; i++)
                    {
                        IGeometry g = geometries[i];
                        if (g == null || g.IsEmpty) continue;
                        if (g is IGeometryCollection srcCol)
                        {
                            targetCol.AddGeometryCollection(srcCol);
                        }
                    }
                    return polyline;
                }

                case esriGeometryType.esriGeometryPolygon:
                {
                    IGeometryBag bag = new GeometryBagClass { SpatialReference = first.SpatialReference };
                    try
                    {
                        var bagCol = (IGeometryCollection)bag;
                        for (int i = 0; i < geometries.Count; i++)
                        {
                            IGeometry g = geometries[i];
                            if (g != null && !g.IsEmpty)
                            {
                                bagCol.AddGeometry(g, ref missing, ref missing);
                            }
                        }

                        var unionPoly = new PolygonClass { SpatialReference = first.SpatialReference };
                        ((ITopologicalOperator)unionPoly).ConstructUnion((IEnumGeometry)bag);
                        return unionPoly;
                    }
                    catch
                    {
                        // Fallback nếu có hình học lỗi topology: vẫn gộp các ring để flash đồng loạt.
                        var fallback = new PolygonClass { SpatialReference = first.SpatialReference };
                        var targetCol = (IGeometryCollection)fallback;
                        for (int i = 0; i < geometries.Count; i++)
                        {
                            IGeometry g = geometries[i];
                            if (g == null || g.IsEmpty) continue;
                            if (g is IGeometryCollection srcCol)
                            {
                                targetCol.AddGeometryCollection(srcCol);
                            }
                        }
                        return fallback;
                    }
                    finally
                    {
                        ArcComHelper.ReleaseComObject(bag);
                    }
                }

                default:
                    return null;
            }
        }

        private static object CreateFlashSymbol(esriGeometryType geometryType)
        {
            IRgbColor flashColor = new RgbColorClass { Red = 0, Green = 210, Blue = 255 };
            IRgbColor outlineColor = new RgbColorClass { Red = 0, Green = 110, Blue = 180 };

            switch (geometryType)
            {
                case esriGeometryType.esriGeometryPoint:
                case esriGeometryType.esriGeometryMultipoint:
                    return new SimpleMarkerSymbolClass
                    {
                        Style = esriSimpleMarkerStyle.esriSMSCircle,
                        Size = 11,
                        Color = flashColor,
                        Outline = true,
                        OutlineColor = outlineColor,
                        OutlineSize = 2
                    };

                case esriGeometryType.esriGeometryPolyline:
                case esriGeometryType.esriGeometryLine:
                    return new SimpleLineSymbolClass
                    {
                        Style = esriSimpleLineStyle.esriSLSSolid,
                        Width = 4,
                        Color = flashColor
                    };

                default:
                    return new SimpleFillSymbolClass
                    {
                        Style = esriSimpleFillStyle.esriSFSSolid,
                        Color = flashColor,
                        Outline = new SimpleLineSymbolClass
                        {
                            Style = esriSimpleLineStyle.esriSLSSolid,
                            Width = 2.5,
                            Color = outlineColor
                        }
                    };
            }
        }

        public static void RefreshGeoSelection(IActiveView activeView)
        {
            if (activeView == null) return;
            try
            {
                // Trên AxMapControl (ArcObjects 10.x), chỉ gọi PartialRefresh(esriViewGeoSelection)
                // không xóa pixel highlight cũ đã vẽ trên màn hình; cần Refresh() để vẽ lại sạch.
                activeView.Refresh();
            }
            catch
            {
                try
                {
                    activeView.PartialRefresh(esriViewDrawPhase.esriViewGeoSelection, null, null);
                }
                catch
                {
                    // bỏ qua lỗi làm mới bản đồ
                }
            }
        }

        public static string FormatCount(int value)
        {
            return value.ToString("N0", CultureInfo.GetCultureInfo("vi-VN"));
        }

        private static DataTable CreateEmptyTable(AttributeTableMetadata metadata, bool forEditing)
        {
            var table = new DataTable();
            if (metadata == null) return table;

            foreach (AttributeFieldInfo field in metadata.Fields)
            {
                if (!table.Columns.Contains(field.Name))
                {
                    Type colType;
                    if (forEditing && field.HasCodedDomain)
                    {
                        colType = typeof(string);
                    }
                    else if (forEditing)
                    {
                        colType = typeof(object);
                    }
                    else
                    {
                        colType = field.ColumnType ?? typeof(string);
                    }

                    table.Columns.Add(field.Name, colType);
                }
            }

            return table;
        }

        private static string BuildSubFields(AttributeTableMetadata metadata)
        {
            if (metadata == null || metadata.Fields.Count == 0) return "*";
            return string.Join(",", metadata.Fields.Select(f => f.Name));
        }

        private static object SafeGetValue(IFeature feature, int fieldIndex)
        {
            try
            {
                return feature.get_Value(fieldIndex);
            }
            catch
            {
                return null;
            }
        }

        private static object SafeGetDefaultValue(IField field)
        {
            if (field == null) return null;
            try
            {
                object val = field.DefaultValue;
                return val == DBNull.Value ? null : val;
            }
            catch
            {
                return null;
            }
        }

        private static void PopulateDomainInfo(IField field, AttributeFieldInfo info)
        {
            if (field == null || info == null) return;

            IDomain domain = null;
            try
            {
                domain = field.Domain;
                if (domain == null) return;

                info.DomainName = domain.Name ?? string.Empty;

                if (domain is ICodedValueDomain coded)
                {
                    info.HasCodedDomain = true;
                    if (info.IsNullable)
                    {
                        info.CodedValues.Add(new CodedDomainOption
                        {
                            RawValue = DBNull.Value,
                            CodeKey = AttributeEditService.NullDomainKey,
                            DisplayName = "(Trống)",
                            IsEmptyOption = true
                        });
                    }

                    for (int i = 0; i < coded.CodeCount; i++)
                    {
                        object codeValue = coded.get_Value(i);
                        string codeName = coded.get_Name(i);
                        string key = AttributeEditService.ToDomainKey(codeValue);
                        string display = string.IsNullOrWhiteSpace(codeName)
                            ? Convert.ToString(codeValue, CultureInfo.CurrentCulture)
                            : codeName;

                        info.CodedValues.Add(new CodedDomainOption
                        {
                            RawValue = codeValue,
                            CodeKey = key,
                            DisplayName = display,
                            IsEmptyOption = false
                        });
                    }
                }
                else if (domain is IRangeDomain range)
                {
                    info.HasRangeDomain = true;
                    info.RangeMin = range.MinValue;
                    info.RangeMax = range.MaxValue;
                }
            }
            catch
            {
                // bỏ qua nếu nguồn dữ liệu không đọc được domain
            }
        }

        private static object ConvertCellValue(object raw, AttributeFieldInfo info, bool forEditing)
        {
            if (forEditing && info != null && info.HasCodedDomain)
            {
                return AttributeEditService.ToDomainKey(raw);
            }

            if (raw == null || raw == DBNull.Value)
            {
                return DBNull.Value;
            }

            Type target = info != null ? info.ColumnType : typeof(string);
            if (target == typeof(string))
            {
                return Convert.ToString(raw, CultureInfo.CurrentCulture) ?? string.Empty;
            }

            if (target.IsInstanceOfType(raw))
            {
                return raw;
            }

            try
            {
                return Convert.ChangeType(raw, target, CultureInfo.InvariantCulture);
            }
            catch
            {
                return DBNull.Value;
            }
        }

        private static bool ShouldSkipField(esriFieldType type)
        {
            return type == esriFieldType.esriFieldTypeGeometry
                || type == esriFieldType.esriFieldTypeBlob
                || type == esriFieldType.esriFieldTypeRaster
                || type == esriFieldType.esriFieldTypeXML;
        }

        private static Type MapColumnType(esriFieldType type)
        {
            switch (type)
            {
                case esriFieldType.esriFieldTypeOID:
                case esriFieldType.esriFieldTypeInteger:
                    return typeof(int);
                case esriFieldType.esriFieldTypeSmallInteger:
                    return typeof(short);
                case esriFieldType.esriFieldTypeSingle:
                    return typeof(float);
                case esriFieldType.esriFieldTypeDouble:
                    return typeof(double);
                case esriFieldType.esriFieldTypeDate:
                    return typeof(DateTime);
                default:
                    return typeof(string);
            }
        }

        private static string FormatFieldTypeLabel(esriFieldType type)
        {
            switch (type)
            {
                case esriFieldType.esriFieldTypeOID: return "OID";
                case esriFieldType.esriFieldTypeSmallInteger: return "Số nguyên ngắn";
                case esriFieldType.esriFieldTypeInteger: return "Số nguyên";
                case esriFieldType.esriFieldTypeSingle: return "Số thực đơn";
                case esriFieldType.esriFieldTypeDouble: return "Số thực kép";
                case esriFieldType.esriFieldTypeString: return "Chuỗi ký tự";
                case esriFieldType.esriFieldTypeDate: return "Ngày giờ";
                case esriFieldType.esriFieldTypeGlobalID: return "GlobalID";
                case esriFieldType.esriFieldTypeGUID: return "GUID";
                default: return type.ToString();
            }
        }

        private static string FormatGeometryTypeShort(esriGeometryType geometryType)
        {
            switch (geometryType)
            {
                case esriGeometryType.esriGeometryPoint: return "Point";
                case esriGeometryType.esriGeometryMultipoint: return "Multipoint";
                case esriGeometryType.esriGeometryPolyline:
                case esriGeometryType.esriGeometryLine: return "Polyline";
                case esriGeometryType.esriGeometryPolygon: return "Polygon";
                default: return "Vector";
            }
        }

        private static int SafeFeatureCount(IFeatureClass fc)
        {
            try
            {
                return fc.FeatureCount(null);
            }
            catch
            {
                return 0;
            }
        }
    }
}
