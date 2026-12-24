using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using ESRI.ArcGIS.Carto;
using ESRI.ArcGIS.Controls;
using ESRI.ArcGIS.Display;
using ESRI.ArcGIS.esriSystem;
using ESRI.ArcGIS.Geodatabase;
using ESRI.ArcGIS.Geometry;
using FloodProject.Utils;

namespace FloodProject.Services
{
    /// <summary>Phạm vi tìm kiếm của công cụ Xem thông tin đối tượng (NT-20).</summary>
    public enum IdentifyScope
    {
        SelectedLayer = 0,
        AllVisibleLayers = 1
    }

    /// <summary>Một cặp thuộc tính (Trường - Giá trị) hiển thị trong bảng chi tiết Identify.</summary>
    public sealed class IdentifyAttributeEntry
    {
        public string FieldName { get; set; }
        public string Value { get; set; }
    }

    /// <summary>Một đối tượng vector hoặc điểm ảnh raster tìm thấy tại vị trí nhấp chuột.</summary>
    public sealed class IdentifyFeatureItem : IDisposable
    {
        public ILayer Layer { get; set; }
        public string LayerName { get; set; }
        public string DisplayLabel { get; set; }
        public int? ObjectId { get; set; }
        public bool IsRaster { get; set; }
        public IGeometry Geometry { get; set; }
        public List<IdentifyAttributeEntry> Attributes { get; set; } = new List<IdentifyAttributeEntry>();

        public override string ToString()
        {
            return DisplayLabel ?? string.Empty;
        }

        public void Dispose()
        {
            if (Geometry != null)
            {
                ArcComHelper.ReleaseComObject(Geometry);
                Geometry = null;
            }
        }
    }

    /// <summary>Nhóm các đối tượng tìm thấy thuộc cùng một lớp.</summary>
    public sealed class IdentifyLayerGroup : IDisposable
    {
        public ILayer Layer { get; set; }
        public string LayerName { get; set; }
        public List<IdentifyFeatureItem> Items { get; set; } = new List<IdentifyFeatureItem>();

        public void Dispose()
        {
            for (int i = 0; i < Items.Count; i++)
            {
                Items[i].Dispose();
            }
            Items.Clear();
        }
    }

    /// <summary>Kết quả thực thi một lần nhấp chuột Identify.</summary>
    public sealed class IdentifyResult : IDisposable
    {
        public double MapX { get; set; }
        public double MapY { get; set; }
        public esriUnits MapUnits { get; set; }
        public string StatusMessage { get; set; }
        public List<IdentifyLayerGroup> Groups { get; set; } = new List<IdentifyLayerGroup>();

        public int TotalCount
        {
            get
            {
                int total = 0;
                for (int i = 0; i < Groups.Count; i++)
                {
                    total += Groups[i].Items.Count;
                }
                return total;
            }
        }

        public void Dispose()
        {
            for (int i = 0; i < Groups.Count; i++)
            {
                Groups[i].Dispose();
            }
            Groups.Clear();
        }
    }

    /// <summary>
    /// Quản lý chế độ xem thông tin đối tượng tại vị trí nhấp chuột (UC08 / NT-20):
    /// tìm đối tượng vector (theo vùng dung sai màn hình) và giá trị pixel raster,
    /// định dạng thuộc tính (kể cả miền giá trị danh mục) và nhấp nháy hình học trên bản đồ.
    /// </summary>
    public sealed class IdentifyService : IDisposable
    {
        private const double SearchTolerancePixels = 6.0;
        private const int MaxFeaturesPerLayer = 50;

        private readonly AxMapControl _mapControl;
        private readonly AxTOCControl _tocControl;
        private bool _isActive;
        private bool _disposed;

        public IdentifyService(AxMapControl mapControl, AxTOCControl tocControl)
        {
            if (mapControl == null) throw new ArgumentNullException(nameof(mapControl));
            if (tocControl == null) throw new ArgumentNullException(nameof(tocControl));

            _mapControl = mapControl;
            _tocControl = tocControl;
            _mapControl.OnMouseDown += MapControl_OnMouseDown;
        }

        public event EventHandler ActiveChanged;
        public event EventHandler<IdentifyClickEventArgs> MapClicked;

        public bool IsActive
        {
            get { return _isActive; }
        }

        public void SetActive(bool active)
        {
            if (_disposed || _isActive == active) return;

            _isActive = active;
            if (active && _mapControl.CurrentTool != null)
            {
                _mapControl.CurrentTool = null;
            }

            ApplyCursor(active);
            EventHandler handler = ActiveChanged;
            if (handler != null) handler(this, EventArgs.Empty);
        }

        public void ToggleActive()
        {
            SetActive(!_isActive);
        }

        public void ClearMode()
        {
            SetActive(false);
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            _isActive = false;

            try
            {
                _mapControl.OnMouseDown -= MapControl_OnMouseDown;
                ApplyCursor(false);
            }
            catch
            {
                // bỏ qua nếu control đã bị hủy
            }
        }

        /// <summary>Tìm tất cả đối tượng vector/raster tại vị trí nhấp chuột.</summary>
        public IdentifyResult IdentifyAt(int screenX, int screenY, double mapX, double mapY, IdentifyScope scope)
        {
            IMap map = _mapControl.Map;
            esriUnits units = MapStatusService.GetMapUnits(_mapControl);
            var result = new IdentifyResult
            {
                MapX = mapX,
                MapY = mapY,
                MapUnits = units
            };

            if (map == null || map.LayerCount == 0)
            {
                result.StatusMessage = "Bản đồ chưa có lớp dữ liệu.";
                return result;
            }

            var targetLayers = new List<ILayer>();
            if (scope == IdentifyScope.SelectedLayer)
            {
                ILayer selected = TocLayerService.GetSelectedLayer(_tocControl);
                if (selected == null)
                {
                    result.StatusMessage = "Hãy chọn một lớp trên TOC để xem thông tin.";
                    return result;
                }

                if (selected is ICompositeLayer)
                {
                    CollectVisibleLeafLayers(selected, targetLayers);
                }
                else
                {
                    targetLayers.Add(selected);
                }
            }
            else
            {
                for (int i = 0; i < map.LayerCount; i++)
                {
                    CollectVisibleLeafLayers(map.get_Layer(i), targetLayers);
                }
            }

            if (targetLayers.Count == 0)
            {
                result.StatusMessage = scope == IdentifyScope.SelectedLayer
                    ? "Lớp đang chọn không có lớp con hiển thị."
                    : "Không có lớp dữ liệu nào đang hiển thị.";
                return result;
            }

            IEnvelope searchEnvelope = BuildSearchEnvelope(screenX, screenY, SearchTolerancePixels);
            IPoint clickPoint = new PointClass();
            clickPoint.PutCoords(mapX, mapY);
            if (map.SpatialReference != null)
            {
                clickPoint.SpatialReference = map.SpatialReference;
            }

            try
            {
                for (int i = 0; i < targetLayers.Count; i++)
                {
                    ILayer layer = targetLayers[i];
                    if (layer == null || !TocLayerService.IsLayerValidSafe(layer)) continue;

                    IdentifyLayerGroup group = null;
                    if (layer is IFeatureLayer featureLayer)
                    {
                        group = IdentifyFeatureLayer(featureLayer, searchEnvelope, map.SpatialReference);
                    }
                    else if (layer is IRasterLayer rasterLayer)
                    {
                        group = IdentifyRasterLayer(rasterLayer, clickPoint);
                    }

                    if (group != null && group.Items.Count > 0)
                    {
                        result.Groups.Add(group);
                    }
                    else if (group != null)
                    {
                        group.Dispose();
                    }
                }
            }
            finally
            {
                ArcComHelper.ReleaseComObject(clickPoint);
                ArcComHelper.ReleaseComObject(searchEnvelope);
            }

            string coordText = FormatCoordPair(mapX, mapY, units);
            int total = result.TotalCount;
            result.StatusMessage = total > 0
                ? string.Format(CultureInfo.GetCultureInfo("vi-VN"), "{0} đối tượng tại ({1})", total, coordText)
                : string.Format(CultureInfo.GetCultureInfo("vi-VN"), "Không tìm thấy đối tượng tại ({0})", coordText);

            return result;
        }

        /// <summary>Nhấp nháy một đối tượng trên bản đồ.</summary>
        public void FlashGeometry(IGeometry geometry)
        {
            if (_disposed || geometry == null || geometry.IsEmpty) return;

            IGeometry projected = null;
            bool ownsProjected = false;
            object symbol = null;

            try
            {
                IGeometry target = geometry;
                IMap map = _mapControl.Map;
                if (map != null && map.SpatialReference != null && geometry.SpatialReference != null)
                {
                    var srcClone = geometry.SpatialReference as IClone;
                    var dstClone = map.SpatialReference as IClone;
                    if (srcClone != null && dstClone != null && !srcClone.IsEqual(dstClone))
                    {
                        var geomClone = geometry as IClone;
                        if (geomClone != null)
                        {
                            projected = geomClone.Clone() as IGeometry;
                            if (projected != null)
                            {
                                projected.Project(map.SpatialReference);
                                target = projected;
                                ownsProjected = true;
                            }
                        }
                    }
                }

                symbol = CreateFlashSymbol(target.GeometryType);
                _mapControl.FlashShape(target, 2, 120, symbol);
            }
            catch
            {
                // bỏ qua nếu thiết bị đồ họa tạm thời không flash được
            }
            finally
            {
                ArcComHelper.ReleaseComObject(symbol);
                if (ownsProjected)
                {
                    ArcComHelper.ReleaseComObject(projected);
                }
            }
        }

        private void MapControl_OnMouseDown(object sender, IMapControlEvents2_OnMouseDownEvent e)
        {
            if (_disposed || !_isActive || e.button != 1) return;

            EventHandler<IdentifyClickEventArgs> handler = MapClicked;
            if (handler != null)
            {
                handler(this, new IdentifyClickEventArgs(e.x, e.y, e.mapX, e.mapY));
            }
        }

        private void ApplyCursor(bool active)
        {
            try
            {
                _mapControl.MousePointer = active
                    ? esriControlsMousePointer.esriPointerIdentify
                    : esriControlsMousePointer.esriPointerDefault;
            }
            catch
            {
                // bỏ qua nếu control chưa sẵn sàng đổi con trỏ
            }
        }

        private IEnvelope BuildSearchEnvelope(int screenX, int screenY, double tolerancePixels)
        {
            IActiveView activeView = _mapControl.ActiveView;
            if (activeView == null || activeView.ScreenDisplay == null) return null;

            IDisplayTransformation dt = activeView.ScreenDisplay.DisplayTransformation;
            if (dt == null) return null;

            int left = (int)Math.Round(screenX - tolerancePixels);
            int right = (int)Math.Round(screenX + tolerancePixels);
            int top = (int)Math.Round(screenY - tolerancePixels);
            int bottom = (int)Math.Round(screenY + tolerancePixels);

            IPoint p1 = dt.ToMapPoint(left, top);
            IPoint p2 = dt.ToMapPoint(right, bottom);

            var env = new EnvelopeClass();
            IMap map = _mapControl.Map;
            if (map != null && map.SpatialReference != null)
            {
                env.SpatialReference = map.SpatialReference;
            }

            env.PutCoords(
                Math.Min(p1.X, p2.X),
                Math.Min(p1.Y, p2.Y),
                Math.Max(p1.X, p2.X),
                Math.Max(p1.Y, p2.Y));

            ArcComHelper.ReleaseComObject(p1);
            ArcComHelper.ReleaseComObject(p2);
            return env;
        }

        private static void CollectVisibleLeafLayers(ILayer layer, List<ILayer> result)
        {
            if (layer == null) return;
            if (!TocLayerService.GetLayerVisibility(layer)) return;

            if (layer is ICompositeLayer composite)
            {
                for (int i = 0; i < composite.Count; i++)
                {
                    CollectVisibleLeafLayers(composite.get_Layer(i), result);
                }
                return;
            }

            result.Add(layer);
        }

        private static IdentifyLayerGroup IdentifyFeatureLayer(
            IFeatureLayer layer,
            IEnvelope searchEnvelope,
            ISpatialReference mapSr)
        {
            if (layer == null || searchEnvelope == null || searchEnvelope.IsEmpty) return null;

            IFeatureClass fc = layer.FeatureClass;
            if (fc == null) return null;

            string layerName = TocLayerService.GetLayerDisplayName(layer);
            var group = new IdentifyLayerGroup
            {
                Layer = layer,
                LayerName = layerName
            };

            ISpatialFilter filter = null;
            IFeatureCursor cursor = null;
            IGeometry searchGeom = null;
            bool ownsSearchGeom = false;

            try
            {
                searchGeom = ProjectEnvelopeIfNeeded(searchEnvelope, fc, mapSr, out ownsSearchGeom);
                filter = new SpatialFilterClass
                {
                    Geometry = searchGeom,
                    GeometryField = fc.ShapeFieldName,
                    SpatialRel = esriSpatialRelEnum.esriSpatialRelIntersects
                };

                var layerDef = layer as IFeatureLayerDefinition;
                if (layerDef != null && !string.IsNullOrWhiteSpace(layerDef.DefinitionExpression))
                {
                    filter.WhereClause = layerDef.DefinitionExpression;
                }

                // Không dùng recycling cursor để tránh ghi đè buffer khi lấy thông tin & clone geometry.
                cursor = fc.Search(filter, false);
                IFields fields = fc.Fields;
                string displayFieldName = layer.DisplayField;
                int displayFieldIdx = !string.IsNullOrWhiteSpace(displayFieldName) && fields != null
                    ? fields.FindField(displayFieldName)
                    : -1;
                string oidFieldName = fc.HasOID ? fc.OIDFieldName : null;

                IFeature feature;
                int count = 0;
                while ((feature = cursor.NextFeature()) != null && count < MaxFeaturesPerLayer)
                {
                    try
                    {
                        var item = new IdentifyFeatureItem
                        {
                            Layer = layer,
                            LayerName = layerName,
                            IsRaster = false,
                            ObjectId = fc.HasOID ? (int?)feature.OID : null,
                            Geometry = CloneGeometrySafe(feature.Shape)
                        };

                        string displayVal = null;
                        if (fields != null)
                        {
                            for (int f = 0; f < fields.FieldCount; f++)
                            {
                                IField field = fields.get_Field(f);
                                if (field == null) continue;
                                if (field.Type == esriFieldType.esriFieldTypeGeometry ||
                                    field.Type == esriFieldType.esriFieldTypeBlob ||
                                    field.Type == esriFieldType.esriFieldTypeRaster)
                                {
                                    continue;
                                }

                                string fieldLabel = !string.IsNullOrWhiteSpace(field.AliasName)
                                    ? field.AliasName
                                    : field.Name;
                                object raw = SafeGetValue(feature, f);
                                string formatted = FormatFieldValue(field, raw);

                                item.Attributes.Add(new IdentifyAttributeEntry
                                {
                                    FieldName = fieldLabel,
                                    Value = formatted
                                });

                                if (f == displayFieldIdx && !string.IsNullOrWhiteSpace(formatted) && formatted != "<Null>")
                                {
                                    displayVal = formatted;
                                }
                            }
                        }

                        if (!string.IsNullOrWhiteSpace(displayVal))
                        {
                            item.DisplayLabel = item.ObjectId.HasValue
                                ? string.Format("{0} ({1} {2})", displayVal, oidFieldName ?? "OID", item.ObjectId.Value)
                                : displayVal;
                        }
                        else if (item.ObjectId.HasValue)
                        {
                            item.DisplayLabel = string.Format("{0} {1}", oidFieldName ?? "OBJECTID", item.ObjectId.Value);
                        }
                        else
                        {
                            item.DisplayLabel = "Đối tượng " + (count + 1);
                        }

                        group.Items.Add(item);
                        count++;
                    }
                    finally
                    {
                        ArcComHelper.ReleaseComObject(feature);
                    }
                }
            }
            catch (COMException)
            {
                // bỏ qua lớp bị lỗi spatial filter hoặc không truy vấn được
            }
            catch (Exception)
            {
                // bỏ qua ngoại lệ riêng lẻ của từng lớp để không chặn các lớp khác
            }
            finally
            {
                ArcComHelper.ReleaseComObject(cursor);
                ArcComHelper.ReleaseComObject(filter);
                if (ownsSearchGeom)
                {
                    ArcComHelper.ReleaseComObject(searchGeom);
                }
            }

            return group;
        }

        private static IdentifyLayerGroup IdentifyRasterLayer(IRasterLayer layer, IPoint clickPoint)
        {
            if (layer == null || clickPoint == null) return null;

            var identify = layer as IIdentify;
            if (identify == null) return null;

            string layerName = TocLayerService.GetLayerDisplayName(layer);
            var group = new IdentifyLayerGroup
            {
                Layer = layer,
                LayerName = layerName
            };

            IArray array = null;
            try
            {
                array = identify.Identify(clickPoint);
                if (array == null || array.Count == 0) return group;

                for (int i = 0; i < array.Count; i++)
                {
                    object obj = array.get_Element(i);
                    var rasterObj = obj as IRasterIdentifyObj;
                    if (rasterObj == null) continue;

                    string pixelName = string.Empty;
                    try { pixelName = rasterObj.Name ?? string.Empty; } catch { }

                    var item = new IdentifyFeatureItem
                    {
                        Layer = layer,
                        LayerName = layerName,
                        IsRaster = true,
                        DisplayLabel = string.IsNullOrWhiteSpace(pixelName)
                            ? "Giá trị pixel"
                            : "Giá trị pixel: " + pixelName
                    };

                    var props = obj as IIdentifyObj;
                    if (props != null)
                    {
                        try
                        {
                            if (!string.IsNullOrWhiteSpace(props.Name))
                            {
                                item.Attributes.Add(new IdentifyAttributeEntry
                                {
                                    FieldName = "Giá trị",
                                    Value = props.Name
                                });
                            }
                        }
                        catch { }
                    }

                    item.Attributes.Add(new IdentifyAttributeEntry
                    {
                        FieldName = "Tọa độ X",
                        Value = clickPoint.X.ToString("0.######", CultureInfo.GetCultureInfo("vi-VN"))
                    });
                    item.Attributes.Add(new IdentifyAttributeEntry
                    {
                        FieldName = "Tọa độ Y",
                        Value = clickPoint.Y.ToString("0.######", CultureInfo.GetCultureInfo("vi-VN"))
                    });

                    group.Items.Add(item);
                }
            }
            catch
            {
                // bỏ qua nếu lớp raster không hỗ trợ identify tại vị trí này
            }
            finally
            {
                ArcComHelper.ReleaseComObject(array);
            }

            return group;
        }

        private static IGeometry ProjectEnvelopeIfNeeded(
            IEnvelope sourceEnv,
            IFeatureClass fc,
            ISpatialReference mapSr,
            out bool ownsGeometry)
        {
            ownsGeometry = false;
            if (sourceEnv == null) return null;

            ISpatialReference layerSr = null;
            var geoDataset = fc as IGeoDataset;
            if (geoDataset != null)
            {
                try { layerSr = geoDataset.SpatialReference; } catch { }
            }

            if (layerSr == null || mapSr == null) return sourceEnv;

            var srcClone = mapSr as IClone;
            var dstClone = layerSr as IClone;
            if (srcClone != null && dstClone != null && srcClone.IsEqual(dstClone))
            {
                return sourceEnv;
            }

            try
            {
                var envClone = sourceEnv as IClone;
                var projected = envClone != null ? envClone.Clone() as IEnvelope : null;
                if (projected != null)
                {
                    projected.SpatialReference = mapSr;
                    projected.Project(layerSr);
                    ownsGeometry = true;
                    return projected;
                }
            }
            catch
            {
                // fallback dùng envelope gốc
            }

            return sourceEnv;
        }

        private static IGeometry CloneGeometrySafe(IGeometry geom)
        {
            if (geom == null || geom.IsEmpty) return null;
            try
            {
                var cloneable = geom as IClone;
                return cloneable != null ? cloneable.Clone() as IGeometry : null;
            }
            catch
            {
                return null;
            }
        }

        private static object SafeGetValue(IFeature feature, int fieldIndex)
        {
            try
            {
                object val = feature.get_Value(fieldIndex);
                return val == DBNull.Value ? null : val;
            }
            catch
            {
                return null;
            }
        }

        private static string FormatFieldValue(IField field, object raw)
        {
            if (raw == null) return "<Null>";

            var vi = CultureInfo.GetCultureInfo("vi-VN");
            var coded = field.Domain as ICodedValueDomain;
            if (coded != null)
            {
                string rawStr = Convert.ToString(raw, CultureInfo.InvariantCulture);
                for (int i = 0; i < coded.CodeCount; i++)
                {
                    object codeVal = coded.get_Value(i);
                    string codeStr = codeVal != null ? Convert.ToString(codeVal, CultureInfo.InvariantCulture) : null;
                    if (string.Equals(rawStr, codeStr, StringComparison.OrdinalIgnoreCase))
                    {
                        return string.Format("{0} ({1})", coded.get_Name(i), rawStr);
                    }
                }
            }

            if (raw is DateTime dt)
            {
                return dt.TimeOfDay == TimeSpan.Zero
                    ? dt.ToString("dd/MM/yyyy", vi)
                    : dt.ToString("dd/MM/yyyy HH:mm:ss", vi);
            }

            if (raw is double d)
            {
                return ArcComHelper.IsFinite(d) ? d.ToString("0.######", vi) : "<Null>";
            }

            if (raw is float fl)
            {
                return ArcComHelper.IsFinite(fl) ? fl.ToString("0.######", vi) : "<Null>";
            }

            if (raw is decimal dec)
            {
                return dec.ToString("0.######", vi);
            }

            return Convert.ToString(raw, vi) ?? string.Empty;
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

        private static string FormatCoordPair(double x, double y, esriUnits units)
        {
            string fmt = units == esriUnits.esriDecimalDegrees ? "F6" : "F2";
            return string.Format(
                CultureInfo.InvariantCulture,
                "{0} ; {1}",
                x.ToString(fmt, CultureInfo.InvariantCulture),
                y.ToString(fmt, CultureInfo.InvariantCulture));
        }
    }

    /// <summary>Tham số sự kiện khi người dùng nhấp chuột lên bản đồ ở chế độ Identify.</summary>
    public sealed class IdentifyClickEventArgs : EventArgs
    {
        public IdentifyClickEventArgs(int screenX, int screenY, double mapX, double mapY)
        {
            ScreenX = screenX;
            ScreenY = screenY;
            MapX = mapX;
            MapY = mapY;
        }

        public int ScreenX { get; private set; }
        public int ScreenY { get; private set; }
        public double MapX { get; private set; }
        public double MapY { get; private set; }
    }
}
