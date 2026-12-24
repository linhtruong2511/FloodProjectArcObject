using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using ESRI.ArcGIS.Carto;
using ESRI.ArcGIS.DataSourcesRaster;
using ESRI.ArcGIS.esriSystem;
using ESRI.ArcGIS.Geodatabase;
using ESRI.ArcGIS.Geometry;
using FloodProject.Utils;
using Path = System.IO.Path;

namespace FloodProject.Services
{
    /// <summary>Thông tin chi tiết của một lớp Vector hoặc Raster để hiển thị trên FrmLayerInfo (UC03.3 / NT-12).</summary>
    public sealed class LayerInfoModel
    {
        public string Name { get; set; }
        public string Source { get; set; }
        public bool IsRaster { get; set; }
        public bool IsBroken { get; set; }

        // Vector
        public string GeometryType { get; set; }
        public string FeatureCount { get; set; }
        public string XMin { get; set; }
        public string XMax { get; set; }
        public string YMin { get; set; }
        public string YMax { get; set; }

        // Raster
        public string RowCount { get; set; }
        public string ColumnCount { get; set; }
        public string CellSize { get; set; }
        public string NoDataValue { get; set; }
        public string PixelType { get; set; }
        public string SpatialUnit { get; set; }

        // Hệ tọa độ (CRS)
        public string LayerCrs { get; set; }
        public string MapCrs { get; set; }
        public bool HasCrsMismatch { get; set; }
        public string CrsWarningMessage { get; set; }
    }

    /// <summary>
    /// Trích xuất metadata chi tiết cho lớp Vector (loại hình học, số đối tượng, phạm vi, CRS)
    /// và lớp Raster (số hàng/cột, kích thước ô, NoData, kiểu điểm ảnh, đơn vị, CRS) (UC03.3 / NT-12).
    /// </summary>
    public static class LayerInfoService
    {
        private const string UnavailableText = "—";
        private const string BrokenSourceText = "Không đọc được (mất nguồn)";
        private const string NoDataNoneText = "Không có";
        private const string CrsMismatchDefaultWarning = "⚠ Lớp khác hệ tọa độ với bản đồ.";
        private const string CrsUnknownWarning = "⚠ Lớp chưa xác định hệ tọa độ (khác với bản đồ).";

        public static bool TryBuildLayerInfo(
            ILayer layer,
            IMap map,
            out LayerInfoModel info,
            out string errorMessage)
        {
            info = null;
            errorMessage = null;

            if (layer == null)
            {
                errorMessage = MapNavigationService.SelectLayerPrompt;
                return false;
            }

            var featureLayer = layer as IFeatureLayer;
            var rasterLayer = layer as IRasterLayer;

            if (featureLayer == null && rasterLayer == null)
            {
                errorMessage = "Chỉ hỗ trợ xem thông tin chi tiết cho lớp Vector hoặc Raster.";
                return false;
            }

            bool isValid = TocLayerService.IsLayerValidSafe(layer);
            var model = new LayerInfoModel
            {
                Name = TocLayerService.GetLayerDisplayName(layer),
                Source = ResolveSourcePath(layer),
                IsRaster = rasterLayer != null,
                IsBroken = !isValid,
                GeometryType = UnavailableText,
                FeatureCount = UnavailableText,
                XMin = UnavailableText,
                XMax = UnavailableText,
                YMin = UnavailableText,
                YMax = UnavailableText,
                RowCount = UnavailableText,
                ColumnCount = UnavailableText,
                CellSize = UnavailableText,
                NoDataValue = UnavailableText,
                PixelType = UnavailableText,
                SpatialUnit = UnavailableText,
                LayerCrs = LayerDataService.UnknownCrsLabel,
                MapCrs = LayerDataService.UnknownCrsLabel
            };

            ISpatialReference layerSr = null;
            if (featureLayer != null)
            {
                layerSr = FillVectorInfo(featureLayer, model, isValid);
            }
            else
            {
                layerSr = FillRasterInfo(rasterLayer, model, isValid);
            }

            ISpatialReference mapSr = ResolveMapSpatialReference(map);
            model.LayerCrs = LayerDataService.FormatSpatialReference(layerSr);
            model.MapCrs = LayerDataService.FormatSpatialReference(mapSr);

            bool layerHasKnownSr = LayerDataService.IsKnownSpatialReference(layerSr);
            bool mapHasKnownSr = LayerDataService.IsKnownSpatialReference(mapSr);
            if (!LayerDataService.AreSpatialReferencesEqual(layerSr, mapSr))
            {
                model.HasCrsMismatch = true;
                model.CrsWarningMessage = (!layerHasKnownSr && mapHasKnownSr)
                    ? CrsUnknownWarning
                    : CrsMismatchDefaultWarning;
            }

            info = model;
            return true;
        }

        private static ISpatialReference FillVectorInfo(IFeatureLayer featureLayer, LayerInfoModel model, bool isValid)
        {
            if (!isValid)
            {
                model.GeometryType = BrokenSourceText;
                return null;
            }

            IFeatureClass fc = null;
            try
            {
                fc = featureLayer.FeatureClass;
            }
            catch
            {
                fc = null;
            }

            if (fc == null)
            {
                model.IsBroken = true;
                model.GeometryType = BrokenSourceText;
                return null;
            }

            try
            {
                model.GeometryType = GetVietnameseGeometryLabel(fc.ShapeType);
            }
            catch
            {
                model.GeometryType = "Vector";
            }

            try
            {
                int count = fc.FeatureCount(null);
                model.FeatureCount = count.ToString("N0", CultureInfo.InvariantCulture);
            }
            catch
            {
                model.FeatureCount = UnavailableText;
            }

            ISpatialReference layerSr = null;
            IEnvelope extent = null;
            var geoDataset = fc as IGeoDataset;
            if (geoDataset != null)
            {
                try
                {
                    layerSr = geoDataset.SpatialReference;
                }
                catch
                {
                    layerSr = null;
                }

                try
                {
                    extent = geoDataset.Extent;
                }
                catch
                {
                    extent = null;
                }
            }

            if (extent == null || extent.IsEmpty)
            {
                try
                {
                    extent = featureLayer.AreaOfInterest;
                }
                catch
                {
                    extent = null;
                }
            }

            if (extent != null && !extent.IsEmpty)
            {
                bool isGeographic = layerSr is IGeographicCoordinateSystem;
                string numFormat = isGeographic ? "F6" : "F2";
                model.XMin = FormatDoubleSafe(extent.XMin, numFormat);
                model.XMax = FormatDoubleSafe(extent.XMax, numFormat);
                model.YMin = FormatDoubleSafe(extent.YMin, numFormat);
                model.YMax = FormatDoubleSafe(extent.YMax, numFormat);
            }

            return layerSr;
        }

        private static ISpatialReference FillRasterInfo(IRasterLayer rasterLayer, LayerInfoModel model, bool isValid)
        {
            if (!isValid)
            {
                model.PixelType = BrokenSourceText;
                return null;
            }

            IRaster raster = null;
            try
            {
                raster = rasterLayer.Raster;
            }
            catch
            {
                raster = null;
            }

            var props = raster as IRasterProps;
            if (props == null && raster != null)
            {
                var bandCollection = raster as IRasterBandCollection;
                if (bandCollection != null && bandCollection.Count > 0)
                {
                    try
                    {
                        props = bandCollection.Item(0) as IRasterProps;
                    }
                    catch
                    {
                        props = null;
                    }
                }
            }

            int rows = 0;
            int cols = 0;
            if (props != null)
            {
                try { rows = props.Height; } catch { rows = 0; }
                try { cols = props.Width; } catch { cols = 0; }
            }

            if (rows <= 0)
            {
                try { rows = rasterLayer.RowCount; } catch { rows = 0; }
            }
            if (cols <= 0)
            {
                try { cols = rasterLayer.ColumnCount; } catch { cols = 0; }
            }

            model.RowCount = rows > 0 ? rows.ToString("N0", CultureInfo.InvariantCulture) : UnavailableText;
            model.ColumnCount = cols > 0 ? cols.ToString("N0", CultureInfo.InvariantCulture) : UnavailableText;

            ISpatialReference layerSr = null;
            if (props != null)
            {
                try
                {
                    layerSr = props.SpatialReference;
                }
                catch
                {
                    layerSr = null;
                }
            }

            if (!LayerDataService.IsKnownSpatialReference(layerSr))
            {
                try
                {
                    ISpatialReference geoSr = (rasterLayer as IGeoDataset)?.SpatialReference;
                    if (LayerDataService.IsKnownSpatialReference(geoSr))
                    {
                        layerSr = geoSr;
                    }
                }
                catch
                {
                    // giữ nguyên layerSr
                }
            }

            string unitFullName;
            string unitShortSymbol;
            ResolveSpatialUnit(layerSr, out unitFullName, out unitShortSymbol);
            model.SpatialUnit = unitFullName;

            if (props != null)
            {
                try
                {
                    IPnt cellSize = props.MeanCellSize();
                    if (cellSize != null && ArcComHelper.IsFinite(cellSize.X) && ArcComHelper.IsFinite(cellSize.Y))
                    {
                        string xText = FormatCellDimension(cellSize.X);
                        string yText = FormatCellDimension(cellSize.Y);
                        model.CellSize = string.IsNullOrEmpty(unitShortSymbol)
                            ? string.Format("{0} × {1}", xText, yText)
                            : string.Format("{0} × {1}{2}", xText, yText, unitShortSymbol);
                    }
                }
                catch
                {
                    model.CellSize = UnavailableText;
                }

                try
                {
                    model.NoDataValue = FormatNoDataValue(props.NoDataValue);
                }
                catch
                {
                    model.NoDataValue = UnavailableText;
                }

                int bandCount = 0;
                try { bandCount = rasterLayer.BandCount; } catch { bandCount = 0; }
                if (bandCount <= 0)
                {
                    var bands = raster as IRasterBandCollection;
                    if (bands != null)
                    {
                        try { bandCount = bands.Count; } catch { bandCount = 0; }
                    }
                }

                try
                {
                    string pixelLabel = GetShortPixelTypeLabel(props.PixelType);
                    model.PixelType = bandCount > 0
                        ? string.Format("{0}, {1} băng", pixelLabel, bandCount)
                        : pixelLabel;
                }
                catch
                {
                    model.PixelType = UnavailableText;
                }
            }

            return layerSr;
        }

        private static string ResolveSourcePath(ILayer layer)
        {
            var rasterLayer = layer as IRasterLayer;
            if (rasterLayer != null)
            {
                try
                {
                    if (!string.IsNullOrWhiteSpace(rasterLayer.FilePath))
                    {
                        return rasterLayer.FilePath.Trim();
                    }
                }
                catch
                {
                    // fallback sang IDataLayer2 bên dưới
                }
            }

            var dataLayer = layer as IDataLayer2;
            if (dataLayer != null)
            {
                try
                {
                    var dsName = dataLayer.DataSourceName as IDatasetName;
                    if (dsName != null)
                    {
                        string wsPath = dsName.WorkspaceName != null ? dsName.WorkspaceName.PathName : null;
                        string name = dsName.Name;
                        if (!string.IsNullOrWhiteSpace(wsPath) && !string.IsNullOrWhiteSpace(name))
                        {
                            string combined = Path.Combine(wsPath.Trim(), name.Trim());
                            if (!Path.HasExtension(combined) &&
                                dsName.WorkspaceName.Type == esriWorkspaceType.esriFileSystemWorkspace &&
                                layer is IFeatureLayer &&
                                File.Exists(combined + ".shp"))
                            {
                                return combined + ".shp";
                            }
                            return combined;
                        }
                        if (!string.IsNullOrWhiteSpace(name)) return name.Trim();
                        if (!string.IsNullOrWhiteSpace(wsPath)) return wsPath.Trim();
                    }
                }
                catch
                {
                    // fallback tiếp theo
                }
            }

            var featureLayer = layer as IFeatureLayer;
            if (featureLayer != null)
            {
                try
                {
                    var ds = featureLayer.FeatureClass as IDataset;
                    if (ds != null)
                    {
                        string wsPath = ds.Workspace != null ? ds.Workspace.PathName : null;
                        string name = ds.Name;
                        if (!string.IsNullOrWhiteSpace(wsPath) && !string.IsNullOrWhiteSpace(name))
                        {
                            return Path.Combine(wsPath.Trim(), name.Trim());
                        }
                        if (!string.IsNullOrWhiteSpace(name)) return name.Trim();
                    }
                }
                catch
                {
                    // bỏ qua
                }
            }

            return UnavailableText;
        }

        private static ISpatialReference ResolveMapSpatialReference(IMap map)
        {
            if (map == null) return null;
            try
            {
                return map.SpatialReference;
            }
            catch
            {
                return null;
            }
        }

        private static string GetVietnameseGeometryLabel(esriGeometryType shapeType)
        {
            switch (shapeType)
            {
                case esriGeometryType.esriGeometryPoint:
                    return "Point (điểm)";
                case esriGeometryType.esriGeometryMultipoint:
                    return "Multipoint (đa điểm)";
                case esriGeometryType.esriGeometryPolyline:
                case esriGeometryType.esriGeometryLine:
                    return "Polyline (đường)";
                case esriGeometryType.esriGeometryPolygon:
                    return "Polygon (đa giác)";
                case esriGeometryType.esriGeometryMultiPatch:
                    return "MultiPatch";
                default:
                    return LayerDataService.GetGeometryTypeLabel(shapeType);
            }
        }

        private static string GetShortPixelTypeLabel(rstPixelType pixelType)
        {
            switch (pixelType)
            {
                case rstPixelType.PT_U1: return "1-bit";
                case rstPixelType.PT_U2: return "2-bit";
                case rstPixelType.PT_U4: return "4-bit";
                case rstPixelType.PT_CHAR: return "Int8";
                case rstPixelType.PT_UCHAR: return "UInt8";
                case rstPixelType.PT_SHORT: return "Int16";
                case rstPixelType.PT_USHORT: return "UInt16";
                case rstPixelType.PT_LONG: return "Int32";
                case rstPixelType.PT_ULONG: return "UInt32";
                case rstPixelType.PT_FLOAT: return "Float32";
                case rstPixelType.PT_DOUBLE: return "Float64";
                case rstPixelType.PT_COMPLEX: return "Complex32";
                case rstPixelType.PT_DCOMPLEX: return "Complex64";
                default: return "Không rõ";
            }
        }

        private static void ResolveSpatialUnit(ISpatialReference sr, out string displayName, out string shortSuffix)
        {
            displayName = LayerDataService.UnknownCrsLabel;
            shortSuffix = string.Empty;

            if (!LayerDataService.IsKnownSpatialReference(sr))
            {
                return;
            }

            if (sr is IGeographicCoordinateSystem)
            {
                displayName = "Độ";
                shortSuffix = "°";
                return;
            }

            var pcs = sr as IProjectedCoordinateSystem;
            if (pcs != null)
            {
                try
                {
                    ILinearUnit linearUnit = pcs.CoordinateUnit;
                    if (linearUnit != null && !string.IsNullOrWhiteSpace(linearUnit.Name))
                    {
                        string raw = linearUnit.Name.Trim();
                        string lower = raw.ToLowerInvariant();
                        if (lower.Contains("meter") || lower.Contains("metre"))
                        {
                            displayName = "Mét";
                            shortSuffix = " m";
                            return;
                        }
                        if (lower.Contains("kilometer") || lower.Contains("kilometre"))
                        {
                            displayName = "Km";
                            shortSuffix = " km";
                            return;
                        }
                        if (lower.Contains("foot") || lower.Contains("feet"))
                        {
                            displayName = "Feet";
                            shortSuffix = " ft";
                            return;
                        }
                        displayName = raw;
                        shortSuffix = " " + raw;
                    }
                }
                catch
                {
                    // giữ giá trị mặc định
                }
            }
        }

        private static string FormatNoDataValue(object raw)
        {
            if (raw == null || raw == DBNull.Value)
            {
                return NoDataNoneText;
            }

            var array = raw as System.Array;
            if (array != null)
            {
                if (array.Length == 0)
                {
                    return NoDataNoneText;
                }

                var unique = new List<string>();
                foreach (object item in array)
                {
                    if (item == null || item == DBNull.Value) continue;
                    string formatted = FormatScalarNoData(item);
                    if (!unique.Contains(formatted))
                    {
                        unique.Add(formatted);
                    }
                }

                return unique.Count > 0 ? string.Join(", ", unique) : NoDataNoneText;
            }

            return FormatScalarNoData(raw);
        }

        private static string FormatScalarNoData(object value)
        {
            if (value is double d)
            {
                return ArcComHelper.IsFinite(d)
                    ? d.ToString("G10", CultureInfo.InvariantCulture)
                    : UnavailableText;
            }

            if (value is float f)
            {
                return ArcComHelper.IsFinite(f)
                    ? f.ToString("G7", CultureInfo.InvariantCulture)
                    : UnavailableText;
            }

            var formattable = value as IFormattable;
            return formattable != null
                ? formattable.ToString(null, CultureInfo.InvariantCulture)
                : value.ToString();
        }

        private static string FormatCellDimension(double value)
        {
            double abs = Math.Abs(value);
            if (abs >= 1.0)
            {
                return abs.ToString("0.##", CultureInfo.InvariantCulture);
            }
            return abs.ToString("0.######", CultureInfo.InvariantCulture);
        }

        private static string FormatDoubleSafe(double value, string format)
        {
            return ArcComHelper.IsFinite(value)
                ? value.ToString(format, CultureInfo.InvariantCulture)
                : UnavailableText;
        }
    }
}
