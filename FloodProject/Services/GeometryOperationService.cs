using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using ESRI.ArcGIS.Carto;
using ESRI.ArcGIS.DataSourcesFile;
using ESRI.ArcGIS.DataSourcesGDB;
using ESRI.ArcGIS.esriSystem;
using ESRI.ArcGIS.Geodatabase;
using ESRI.ArcGIS.Geometry;
using FloodProject.Utils;
using Path = System.IO.Path;

namespace FloodProject.Services
{
    /// <summary>Các phép toán hình học hỗ trợ trong UC09.4 (NT-26).</summary>
    public enum GeometryOperationType
    {
        Buffer = 0,
        Intersect = 1,
        Union = 2,
        Difference = 3,
        Cut = 4
    }

    /// <summary>Tùy chọn lớp đầu vào kèm số lượng đối tượng đang chọn.</summary>
    public sealed class GeometryLayerOption
    {
        public IFeatureLayer Layer { get; set; }
        public string DisplayName { get; set; }
        public int SelectedCount { get; set; }
        public esriGeometryType GeometryType { get; set; }
        public string GeometryTypeLabel { get; set; }

        public override string ToString()
        {
            return string.Format("{0} (đang chọn: {1})", DisplayName, SelectedCount);
        }
    }

    /// <summary>Kết quả thực thi một phép toán hình học (NT-26).</summary>
    public sealed class GeometryOperationResult
    {
        public bool Success { get; set; }
        public string ErrorMessage { get; set; }
        public string SummaryMessage { get; set; }
        public List<IGeometry> OutputGeometries { get; set; } = new List<IGeometry>();
        public esriGeometryType OutputGeometryType { get; set; } = esriGeometryType.esriGeometryNull;
        public ISpatialReference OutputSpatialReference { get; set; }
        public IFeatureLayer CreatedLayer { get; set; }

        public void ReleaseGeometries()
        {
            for (int i = 0; i < OutputGeometries.Count; i++)
            {
                ArcComHelper.ReleaseComObject(OutputGeometries[i]);
            }
            OutputGeometries.Clear();
        }
    }

    /// <summary>
    /// Thực hiện các phép toán hình học (Buffer, Intersect, Union, Difference, Cut) trên đối tượng đang chọn
    /// và lưu kết quả dạng đồ họa tạm thời hoặc lớp dữ liệu mới (UC09.4 / NT-26).
    /// </summary>
    public static class GeometryOperationService
    {
        private const int Wgs84UtmNorthBaseWkid = 32601;
        private const int Wgs84UtmSouthBaseWkid = 32701;

        /// <summary>Lấy danh sách các lớp vector hợp lệ trên bản đồ kèm số lượng đối tượng đang chọn.</summary>
        public static List<GeometryLayerOption> GetLayerOptions(IMap map)
        {
            var options = new List<GeometryLayerOption>();
            if (map == null) return options;

            var layers = new List<IFeatureLayer>();
            CollectFeatureLayers(map, layers);

            foreach (IFeatureLayer layer in layers)
            {
                if (!AttributeTableService.IsValidLayer(layer)) continue;

                int selectedCount = 0;
                var fs = layer as IFeatureSelection;
                if (fs != null && fs.SelectionSet != null)
                {
                    try { selectedCount = fs.SelectionSet.Count; } catch { selectedCount = 0; }
                }

                esriGeometryType shapeType = EditSessionService.GetGeometryType(layer);
                options.Add(new GeometryLayerOption
                {
                    Layer = layer,
                    DisplayName = TocLayerService.GetLayerDisplayName(layer),
                    SelectedCount = selectedCount,
                    GeometryType = shapeType,
                    GeometryTypeLabel = EditSessionService.GetGeometryTypeLabel(shapeType)
                });
            }

            return options;
        }

        /// <summary>Thực hiện phép toán hình học theo tham số đầu vào.</summary>
        public static GeometryOperationResult Execute(
            GeometryOperationType operation,
            IFeatureLayer layerA,
            IFeatureLayer layerB,
            double bufferDistanceMeters,
            IPolyline cutLine,
            ISpatialReference mapSr)
        {
            var result = new GeometryOperationResult();

            if (!AttributeTableService.IsValidLayer(layerA))
            {
                result.ErrorMessage = "Vui lòng chọn lớp đối tượng A hợp lệ.";
                return result;
            }

            ISpatialReference workingSr = mapSr ?? EditSessionService.GetFeatureClassSpatialReference(layerA.FeatureClass);
            List<IGeometry> geomsA = ReadSelectedGeometries(layerA, workingSr);
            if (geomsA.Count == 0)
            {
                result.ErrorMessage = string.Format(
                    "Lớp \"{0}\" chưa có đối tượng nào được chọn. Hãy chọn đối tượng trên bản đồ trước khi thực hiện.",
                    TocLayerService.GetLayerDisplayName(layerA));
                return result;
            }

            List<IGeometry> geomsB = null;
            try
            {
                switch (operation)
                {
                    case GeometryOperationType.Buffer:
                        ExecuteBuffer(geomsA, bufferDistanceMeters, workingSr, result);
                        break;

                    case GeometryOperationType.Intersect:
                        geomsB = ReadOptionalSecondInput(layerA, layerB, workingSr, ref geomsA, result);
                        if (string.IsNullOrEmpty(result.ErrorMessage))
                        {
                            ExecuteIntersect(geomsA, geomsB, workingSr, result);
                        }
                        break;

                    case GeometryOperationType.Union:
                        geomsB = ReadOptionalSecondInput(layerA, layerB, workingSr, ref geomsA, result);
                        if (string.IsNullOrEmpty(result.ErrorMessage))
                        {
                            ExecuteUnion(geomsA, geomsB, workingSr, result);
                        }
                        break;

                    case GeometryOperationType.Difference:
                        geomsB = ReadOptionalSecondInput(layerA, layerB, workingSr, ref geomsA, result);
                        if (string.IsNullOrEmpty(result.ErrorMessage))
                        {
                            ExecuteDifference(geomsA, geomsB, workingSr, result);
                        }
                        break;

                    case GeometryOperationType.Cut:
                        ExecuteCut(geomsA, cutLine, workingSr, result);
                        break;
                }

                if (result.Success)
                {
                    result.OutputSpatialReference = workingSr;
                    if (result.OutputGeometries.Count > 0 && result.OutputGeometryType == esriGeometryType.esriGeometryNull)
                    {
                        result.OutputGeometryType = result.OutputGeometries[0].GeometryType;
                    }
                }
            }
            catch (COMException ex)
            {
                result.ReleaseGeometries();
                result.Success = false;
                result.ErrorMessage = "Không thể thực hiện phép toán hình học.\nChi tiết: " + ex.Message;
            }
            catch (Exception ex)
            {
                result.ReleaseGeometries();
                result.Success = false;
                result.ErrorMessage = "Không thể thực hiện phép toán hình học.\nChi tiết: " + ex.Message;
            }
            finally
            {
                ReleaseList(geomsA);
                ReleaseList(geomsB);
            }

            return result;
        }

        /// <summary>Vẽ danh sách hình học kết quả dưới dạng đồ họa tạm thời trên bản đồ.</summary>
        public static int DrawResultAsGraphics(
            DrawGraphicsService drawGraphicsService,
            GeometryOperationType operation,
            GeometryOperationResult opResult,
            string labelPrefix)
        {
            if (drawGraphicsService == null || opResult == null || opResult.OutputGeometries.Count == 0)
            {
                return 0;
            }

            Color color = GetOperationColor(operation);
            int drawn = 0;
            for (int i = 0; i < opResult.OutputGeometries.Count; i++)
            {
                IGeometry g = opResult.OutputGeometries[i];
                if (g == null || g.IsEmpty) continue;

                string label = opResult.OutputGeometries.Count == 1
                    ? labelPrefix
                    : string.Format("{0} (#{1})", labelPrefix, i + 1);
                if (drawGraphicsService.AddExternalGeometry(g, label, color, 2.2) != null)
                {
                    drawn++;
                }
            }
            return drawn;
        }

        /// <summary>
        /// Đề xuất thư mục/GDB mặc định để lưu lớp mới dựa trên nguồn của lớp A.
        /// Trả về false nếu cần hỏi người dùng qua SaveFileDialog.
        /// </summary>
        public static bool TryGetDefaultOutputLocation(
            IFeatureLayer layerA,
            bool isFileGdbEditing,
            out string locationPath,
            out bool isFileGdb)
        {
            locationPath = null;
            isFileGdb = false;
            if (layerA == null || layerA.FeatureClass == null) return false;

            try
            {
                var ds = layerA.FeatureClass as IDataset;
                IWorkspace ws = ds != null ? ds.Workspace : null;
                if (ws == null) return false;

                string wsPath = ws.PathName;
                if (string.IsNullOrWhiteSpace(wsPath)) return false;

                if (ws.Type == esriWorkspaceType.esriFileSystemWorkspace && Directory.Exists(wsPath))
                {
                    locationPath = wsPath;
                    isFileGdb = false;
                    return true;
                }

                if (ws.Type == esriWorkspaceType.esriLocalDatabaseWorkspace &&
                    wsPath.EndsWith(".gdb", StringComparison.OrdinalIgnoreCase) &&
                    Directory.Exists(wsPath) &&
                    !isFileGdbEditing)
                {
                    locationPath = wsPath;
                    isFileGdb = true;
                    return true;
                }
            }
            catch
            {
                // fallback SaveFileDialog
            }

            return false;
        }

        /// <summary>Chuẩn hóa tên lớp hợp lệ cho Shapefile / FileGDB.</summary>
        public static string SanitizeLayerName(string rawName, bool isShapefile)
        {
            if (string.IsNullOrWhiteSpace(rawName)) return string.Empty;

            string name = rawName.Trim();
            if (name.EndsWith(".shp", StringComparison.OrdinalIgnoreCase))
            {
                name = name.Substring(0, name.Length - 4);
            }

            char[] invalidChars = Path.GetInvalidFileNameChars();
            var chars = new char[name.Length];
            for (int i = 0; i < name.Length; i++)
            {
                char c = name[i];
                if (System.Array.IndexOf(invalidChars, c) >= 0 || c == ' ' || c == '-' || c == '.')
                {
                    chars[i] = '_';
                }
                else
                {
                    chars[i] = c;
                }
            }

            string cleaned = new string(chars).Trim('_');
            if (cleaned.Length > 0 && char.IsDigit(cleaned[0]))
            {
                cleaned = "L_" + cleaned;
            }
            if (isShapefile && cleaned.Length > 60)
            {
                cleaned = cleaned.Substring(0, 60);
            }
            return cleaned;
        }

        /// <summary>Tạo lớp FeatureClass mới (Shapefile hoặc FileGDB), chèn các hình học kết quả và thêm vào bản đồ.</summary>
        public static bool SaveResultToNewLayer(
            string outputContainerPath,
            bool isFileGdb,
            string rawLayerName,
            GeometryOperationType operation,
            string sourceLayerName,
            GeometryOperationResult opResult,
            IMap map,
            out IFeatureLayer createdLayer,
            out string errorMessage)
        {
            createdLayer = null;
            errorMessage = null;

            if (opResult == null || opResult.OutputGeometries.Count == 0)
            {
                errorMessage = "Không có hình học kết quả để lưu.";
                return false;
            }

            string cleanName = SanitizeLayerName(rawLayerName, !isFileGdb);
            if (string.IsNullOrEmpty(cleanName))
            {
                errorMessage = "Tên lớp mới không hợp lệ.";
                return false;
            }

            IWorkspaceFactory wsFactory = null;
            IFeatureWorkspace fws = null;
            IFeatureClass fc = null;
            IFields fields = null;
            try
            {
                if (isFileGdb)
                {
                    wsFactory = new FileGDBWorkspaceFactoryClass();
                }
                else
                {
                    wsFactory = new ShapefileWorkspaceFactoryClass();
                }

                fws = wsFactory.OpenFromFile(outputContainerPath, 0) as IFeatureWorkspace;
                if (fws == null)
                {
                    errorMessage = "Không thể mở thư mục/CSDL đích để lưu lớp mới.";
                    return false;
                }

                string finalName = EnsureUniqueName(outputContainerPath, isFileGdb, cleanName, fws);
                esriGeometryType shapeType = NormalizeOutputShapeType(opResult.OutputGeometryType);
                ISpatialReference sr = opResult.OutputSpatialReference ?? (map != null ? map.SpatialReference : null);

                fields = BuildOutputFields(shapeType, sr);

                fc = fws.CreateFeatureClass(
                    finalName,
                    fields,
                    null,
                    null,
                    esriFeatureType.esriFTSimple,
                    "Shape",
                    string.Empty);

                int opIdx = fc.FindField("OP_TYPE");
                int srcIdx = fc.FindField("SRC_LAYER");
                int noteIdx = fc.FindField("NOTE");
                string opText = operation.ToString();
                string srcText = Truncate(sourceLayerName, 100);

                for (int i = 0; i < opResult.OutputGeometries.Count; i++)
                {
                    IGeometry raw = opResult.OutputGeometries[i];
                    if (raw == null || raw.IsEmpty) continue;

                    IGeometry prepared = EditSessionService.PrepareGeometryForFeatureClass(raw, fc, sr);
                    if (prepared == null || prepared.IsEmpty) continue;

                    IFeature feature = null;
                    try
                    {
                        feature = fc.CreateFeature();
                        feature.Shape = prepared;
                        if (opIdx >= 0) feature.set_Value(opIdx, opText);
                        if (srcIdx >= 0) feature.set_Value(srcIdx, srcText);
                        if (noteIdx >= 0) feature.set_Value(noteIdx, string.Format("Kết quả {0} #{1}", opText, i + 1));
                        feature.Store();
                    }
                    finally
                    {
                        ArcComHelper.ReleaseComObject(feature);
                        ArcComHelper.ReleaseComObject(prepared);
                    }
                }

                createdLayer = new FeatureLayerClass
                {
                    FeatureClass = fc,
                    Name = finalName
                };

                if (map != null)
                {
                    map.AddLayer(createdLayer);
                }

                opResult.CreatedLayer = createdLayer;
                return true;
            }
            catch (COMException ex)
            {
                errorMessage = "Không thể lưu kết quả ra lớp mới.\nChi tiết: " + ex.Message;
                return false;
            }
            catch (Exception ex)
            {
                errorMessage = "Không thể lưu kết quả ra lớp mới.\nChi tiết: " + ex.Message;
                return false;
            }
            finally
            {
                ArcComHelper.ReleaseComObject(fields);
                ArcComHelper.ReleaseComObject(fws);
                ArcComHelper.ReleaseComObject(wsFactory);
            }
        }

        #region Operation Implementations

        private static void ExecuteBuffer(
            List<IGeometry> geomsA,
            double distanceMeters,
            ISpatialReference workingSr,
            GeometryOperationResult result)
        {
            if (distanceMeters <= 0 || !ArcComHelper.IsFinite(distanceMeters))
            {
                result.ErrorMessage = "Khoảng cách đệm (Buffer) phải lớn hơn 0.";
                return;
            }

            foreach (IGeometry geom in geomsA)
            {
                IGeometry buffered = BufferGeometryInMeters(geom, distanceMeters, workingSr);
                if (buffered != null && !buffered.IsEmpty)
                {
                    EnsureSpatialReference(buffered, workingSr);
                    SimplifySafe(buffered);
                    result.OutputGeometries.Add(buffered);
                }
                else
                {
                    ArcComHelper.ReleaseComObject(buffered);
                }
            }

            if (result.OutputGeometries.Count == 0)
            {
                result.ErrorMessage = "Không thể tạo vùng đệm từ đối tượng đã chọn.";
                return;
            }

            result.OutputGeometryType = esriGeometryType.esriGeometryPolygon;
            result.Success = true;
            result.SummaryMessage = string.Format(
                "Đã tạo {0} vùng đệm (Buffer {1:0.##} m).",
                result.OutputGeometries.Count,
                distanceMeters);
        }

        private static void ExecuteIntersect(
            List<IGeometry> geomsA,
            List<IGeometry> geomsB,
            ISpatialReference workingSr,
            GeometryOperationResult result)
        {
            if (geomsB == null || geomsB.Count == 0)
            {
                result.ErrorMessage = "Phép toán Intersect cần ít nhất 2 đối tượng (từ A & B hoặc ít nhất 2 đối tượng chọn trên A).";
                return;
            }

            IGeometry unionA = UnionAll(geomsA, workingSr);
            IGeometry unionB = UnionAll(geomsB, workingSr);
            if (unionA == null || unionB == null)
            {
                ArcComHelper.ReleaseComObject(unionA);
                ArcComHelper.ReleaseComObject(unionB);
                result.ErrorMessage = "Không thể chuẩn hóa hình học đầu vào cho phép toán Intersect.";
                return;
            }

            try
            {
                var topo = unionA as ITopologicalOperator;
                if (topo == null)
                {
                    result.ErrorMessage = "Hình học đầu vào không hỗ trợ phép toán Intersect.";
                    return;
                }

                esriGeometryDimension targetDim = GetLowerDimension(unionA.Dimension, unionB.Dimension);
                IGeometry output = topo.Intersect(unionB, targetDim);
                if ((output == null || output.IsEmpty) && targetDim == esriGeometryDimension.esriGeometry1Dimension)
                {
                    ArcComHelper.ReleaseComObject(output);
                    output = topo.Intersect(unionB, esriGeometryDimension.esriGeometry0Dimension);
                }

                if (output == null || output.IsEmpty)
                {
                    ArcComHelper.ReleaseComObject(output);
                    result.ErrorMessage = "Hai đối tượng không có phần giao nhau (Intersect rỗng).";
                    return;
                }

                EnsureSpatialReference(output, workingSr);
                SimplifySafe(output);
                result.OutputGeometries.Add(output);
                result.OutputGeometryType = output.GeometryType;
                result.Success = true;
                result.SummaryMessage = "Đã thực hiện phép toán Intersect thành công (1 hình học giao).";
            }
            finally
            {
                ArcComHelper.ReleaseComObject(unionA);
                ArcComHelper.ReleaseComObject(unionB);
            }
        }

        private static void ExecuteUnion(
            List<IGeometry> geomsA,
            List<IGeometry> geomsB,
            ISpatialReference workingSr,
            GeometryOperationResult result)
        {
            var combined = new List<IGeometry>(geomsA.Count + (geomsB != null ? geomsB.Count : 0));
            combined.AddRange(geomsA);
            if (geomsB != null) combined.AddRange(geomsB);

            if (combined.Count < 2)
            {
                result.ErrorMessage = "Phép toán Union cần ít nhất 2 đối tượng.";
                return;
            }

            if (combined[0].Dimension != combined[combined.Count - 1].Dimension)
            {
                result.ErrorMessage = "Phép toán Union yêu cầu hai lớp đối tượng cùng loại hình học (Point/Polyline/Polygon).";
                return;
            }

            IGeometry output = UnionAll(combined, workingSr);
            if (output == null || output.IsEmpty)
            {
                ArcComHelper.ReleaseComObject(output);
                result.ErrorMessage = "Không thể hợp nhất (Union) các đối tượng đã chọn.";
                return;
            }

            EnsureSpatialReference(output, workingSr);
            SimplifySafe(output);
            result.OutputGeometries.Add(output);
            result.OutputGeometryType = output.GeometryType;
            result.Success = true;
            result.SummaryMessage = string.Format("Đã hợp nhất (Union) {0} đối tượng thành 1 hình học.", combined.Count);
        }

        private static void ExecuteDifference(
            List<IGeometry> geomsA,
            List<IGeometry> geomsB,
            ISpatialReference workingSr,
            GeometryOperationResult result)
        {
            if (geomsB == null || geomsB.Count == 0)
            {
                result.ErrorMessage = "Phép toán Difference cần ít nhất 2 đối tượng (A trừ B).";
                return;
            }

            IGeometry unionA = UnionAll(geomsA, workingSr);
            IGeometry unionB = UnionAll(geomsB, workingSr);
            if (unionA == null || unionB == null)
            {
                ArcComHelper.ReleaseComObject(unionA);
                ArcComHelper.ReleaseComObject(unionB);
                result.ErrorMessage = "Không thể chuẩn hóa hình học đầu vào cho phép toán Difference.";
                return;
            }

            try
            {
                var topo = unionA as ITopologicalOperator;
                if (topo == null)
                {
                    result.ErrorMessage = "Hình học đầu vào không hỗ trợ phép toán Difference.";
                    return;
                }

                IGeometry output = topo.Difference(unionB);
                if (output == null || output.IsEmpty)
                {
                    ArcComHelper.ReleaseComObject(output);
                    result.ErrorMessage = "Kết quả phép toán Difference rỗng (đối tượng A nằm hoàn toàn trong đối tượng B).";
                    return;
                }

                EnsureSpatialReference(output, workingSr);
                SimplifySafe(output);
                result.OutputGeometries.Add(output);
                result.OutputGeometryType = output.GeometryType;
                result.Success = true;
                result.SummaryMessage = "Đã thực hiện phép toán Difference (A − B) thành công.";
            }
            finally
            {
                ArcComHelper.ReleaseComObject(unionA);
                ArcComHelper.ReleaseComObject(unionB);
            }
        }

        private static void ExecuteCut(
            List<IGeometry> geomsA,
            IPolyline cutLine,
            ISpatialReference workingSr,
            GeometryOperationResult result)
        {
            if (cutLine == null || cutLine.IsEmpty)
            {
                result.ErrorMessage = "Vui lòng vẽ đường cắt trên bản đồ trước khi thực hiện phép toán Cut.";
                return;
            }

            IPolyline cutter = ((IClone)cutLine).Clone() as IPolyline;
            EnsureSpatialReference(cutter, workingSr);
            if (workingSr != null && cutter.SpatialReference != null &&
                !EditSessionService.SpatialReferencesEqual(cutter.SpatialReference, workingSr))
            {
                try { cutter.Project(workingSr); } catch { }
            }
            SimplifySafe(cutter);

            int cutCount = 0;
            try
            {
                foreach (IGeometry geom in geomsA)
                {
                    if (geom.GeometryType != esriGeometryType.esriGeometryPolygon &&
                        geom.GeometryType != esriGeometryType.esriGeometryPolyline)
                    {
                        continue;
                    }

                    var topo = geom as ITopologicalOperator;
                    if (topo == null) continue;

                    IGeometry leftGeom = null;
                    IGeometry rightGeom = null;
                    try
                    {
                        topo.Cut(cutter, out leftGeom, out rightGeom);
                        bool gotPiece = false;
                        if (leftGeom != null && !leftGeom.IsEmpty)
                        {
                            EnsureSpatialReference(leftGeom, workingSr);
                            SimplifySafe(leftGeom);
                            result.OutputGeometries.Add(leftGeom);
                            leftGeom = null;
                            gotPiece = true;
                        }
                        if (rightGeom != null && !rightGeom.IsEmpty)
                        {
                            EnsureSpatialReference(rightGeom, workingSr);
                            SimplifySafe(rightGeom);
                            result.OutputGeometries.Add(rightGeom);
                            rightGeom = null;
                            gotPiece = true;
                        }

                        if (gotPiece) cutCount++;
                    }
                    catch
                    {
                        // bỏ qua đối tượng không bị cắt bởi đường cắt
                    }
                    finally
                    {
                        ArcComHelper.ReleaseComObject(leftGeom);
                        ArcComHelper.ReleaseComObject(rightGeom);
                    }
                }
            }
            finally
            {
                ArcComHelper.ReleaseComObject(cutter);
            }

            if (result.OutputGeometries.Count == 0 || cutCount == 0)
            {
                result.ReleaseGeometries();
                result.ErrorMessage = "Đường cắt không giao cắt với đối tượng nào đang chọn.";
                return;
            }

            result.OutputGeometryType = result.OutputGeometries[0].GeometryType;
            result.Success = true;
            result.SummaryMessage = string.Format(
                "Đã cắt {0} đối tượng thành {1} phần hình học.",
                cutCount,
                result.OutputGeometries.Count);
        }

        private static List<IGeometry> ReadOptionalSecondInput(
            IFeatureLayer layerA,
            IFeatureLayer layerB,
            ISpatialReference workingSr,
            ref List<IGeometry> geomsA,
            GeometryOperationResult result)
        {
            if (layerB == null || ReferenceEquals(layerA, layerB))
            {
                // Dùng các đối tượng đang chọn trên cùng lớp A (đối tượng đầu vs phần còn lại).
                if (geomsA.Count < 2)
                {
                    result.ErrorMessage = string.Format(
                        "Vui lòng chọn thêm lớp đối tượng B hoặc chọn ít nhất 2 đối tượng trên lớp \"{0}\".",
                        TocLayerService.GetLayerDisplayName(layerA));
                    return null;
                }

                var firstOnly = new List<IGeometry> { geomsA[0] };
                var rest = geomsA.Skip(1).ToList();
                geomsA = firstOnly;
                return rest;
            }

            List<IGeometry> listB = ReadSelectedGeometries(layerB, workingSr);
            if (listB.Count == 0)
            {
                result.ErrorMessage = string.Format(
                    "Lớp B (\"{0}\") chưa có đối tượng nào được chọn.",
                    TocLayerService.GetLayerDisplayName(layerB));
                return null;
            }
            return listB;
        }

        private static List<IGeometry> ReadSelectedGeometries(IFeatureLayer layer, ISpatialReference workingSr)
        {
            var list = new List<IGeometry>();
            if (layer == null || layer.FeatureClass == null) return list;

            var fs = layer as IFeatureSelection;
            if (fs == null || fs.SelectionSet == null || fs.SelectionSet.Count == 0) return list;

            ISpatialReference layerSr = EditSessionService.GetFeatureClassSpatialReference(layer.FeatureClass);
            ICursor cursor = null;
            try
            {
                fs.SelectionSet.Search(null, false, out cursor);
                var fCursor = cursor as IFeatureCursor;
                if (fCursor == null) return list;

                IFeature feature;
                while ((feature = fCursor.NextFeature()) != null)
                {
                    try
                    {
                        if (feature.Shape == null || feature.Shape.IsEmpty) continue;
                        IGeometry clone = feature.ShapeCopy;
                        if (clone.SpatialReference == null && layerSr != null)
                        {
                            clone.SpatialReference = layerSr;
                        }
                        if (workingSr != null && clone.SpatialReference != null &&
                            !EditSessionService.SpatialReferencesEqual(clone.SpatialReference, workingSr))
                        {
                            try { clone.Project(workingSr); } catch { }
                        }
                        SimplifySafe(clone);
                        list.Add(clone);
                    }
                    finally
                    {
                        ArcComHelper.ReleaseComObject(feature);
                    }
                }
            }
            finally
            {
                ArcComHelper.ReleaseComObject(cursor);
            }

            return list;
        }

        private static IGeometry UnionAll(List<IGeometry> geometries, ISpatialReference workingSr)
        {
            if (geometries == null || geometries.Count == 0) return null;
            if (geometries.Count == 1)
            {
                var single = ((IClone)geometries[0]).Clone() as IGeometry;
                EnsureSpatialReference(single, workingSr);
                return single;
            }

            IGeometry accumulator = ((IClone)geometries[0]).Clone() as IGeometry;
            EnsureSpatialReference(accumulator, workingSr);

            for (int i = 1; i < geometries.Count; i++)
            {
                IGeometry next = geometries[i];
                if (next == null || next.IsEmpty) continue;
                var topo = accumulator as ITopologicalOperator;
                if (topo == null) break;

                IGeometry merged = topo.Union(next);
                if (merged != null && !merged.IsEmpty)
                {
                    ArcComHelper.ReleaseComObject(accumulator);
                    accumulator = merged;
                }
                else
                {
                    ArcComHelper.ReleaseComObject(merged);
                }
            }

            SimplifySafe(accumulator);
            return accumulator;
        }

        private static IGeometry BufferGeometryInMeters(IGeometry geometry, double distanceMeters, ISpatialReference fallbackSr)
        {
            if (geometry == null || geometry.IsEmpty) return null;

            ISpatialReference originalSr = geometry.SpatialReference ?? fallbackSr;
            var projCs = originalSr as IProjectedCoordinateSystem;
            if (projCs != null)
            {
                double metersPerUnit = projCs.CoordinateUnit != null ? projCs.CoordinateUnit.MetersPerUnit : 1.0;
                if (metersPerUnit <= 0) metersPerUnit = 1.0;
                var topo = geometry as ITopologicalOperator;
                return topo != null ? topo.Buffer(distanceMeters / metersPerUnit) : null;
            }

            var geoCs = originalSr as IGeographicCoordinateSystem;
            if (geoCs != null)
            {
                ISpatialReference utmSr = CreateLocalUtmSpatialReference(geometry);
                if (utmSr != null)
                {
                    IGeometry utmGeom = ((IClone)geometry).Clone() as IGeometry;
                    try
                    {
                        EnsureSpatialReference(utmGeom, originalSr);
                        utmGeom.Project(utmSr);
                        var utmTopo = utmGeom as ITopologicalOperator;
                        IGeometry bufferedUtm = utmTopo != null ? utmTopo.Buffer(distanceMeters) : null;
                        if (bufferedUtm != null && !bufferedUtm.IsEmpty)
                        {
                            bufferedUtm.Project(originalSr);
                            return bufferedUtm;
                        }
                        ArcComHelper.ReleaseComObject(bufferedUtm);
                    }
                    catch
                    {
                        // fallback dưới đây
                    }
                    finally
                    {
                        ArcComHelper.ReleaseComObject(utmGeom);
                    }
                }

                // Fallback xấp xỉ theo độ nếu không chiếu sang UTM được.
                IEnvelope env = geometry.Envelope;
                double midLat = env != null && !env.IsEmpty ? (env.YMin + env.YMax) * 0.5 : 0.0;
                double cosLat = Math.Max(0.1, Math.Abs(Math.Cos(midLat * Math.PI / 180.0)));
                double approxDeg = distanceMeters / (111320.0 * cosLat);
                var geoTopo = geometry as ITopologicalOperator;
                return geoTopo != null ? geoTopo.Buffer(approxDeg) : null;
            }

            // CRS chưa rõ -> giả định đơn vị bản đồ là mét.
            var defaultTopo = geometry as ITopologicalOperator;
            return defaultTopo != null ? defaultTopo.Buffer(distanceMeters) : null;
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

                int wkid = lat >= 0 ? Wgs84UtmNorthBaseWkid + (zone - 1) : Wgs84UtmSouthBaseWkid + (zone - 1);
                var srFactory = new SpatialReferenceEnvironmentClass();
                return srFactory.CreateProjectedCoordinateSystem(wkid);
            }
            catch
            {
                return null;
            }
        }

        #endregion

        #region Schema & Utility Helpers

        private static IFields BuildOutputFields(esriGeometryType shapeType, ISpatialReference sr)
        {
            IFields fields = new FieldsClass();
            var fieldsEdit = (IFieldsEdit)fields;

            var oidField = new FieldClass();
            var oidEdit = (IFieldEdit)oidField;
            oidEdit.Name_2 = "OID";
            oidEdit.Type_2 = esriFieldType.esriFieldTypeOID;
            fieldsEdit.AddField(oidField);

            var geomDef = new GeometryDefClass();
            var geomDefEdit = (IGeometryDefEdit)geomDef;
            geomDefEdit.GeometryType_2 = shapeType;
            if (sr != null)
            {
                geomDefEdit.SpatialReference_2 = sr;
            }

            var shapeField = new FieldClass();
            var shapeEdit = (IFieldEdit)shapeField;
            shapeEdit.Name_2 = "Shape";
            shapeEdit.Type_2 = esriFieldType.esriFieldTypeGeometry;
            shapeEdit.GeometryDef_2 = geomDef;
            fieldsEdit.AddField(shapeField);

            fieldsEdit.AddField(CreateTextField("OP_TYPE", 32));
            fieldsEdit.AddField(CreateTextField("SRC_LAYER", 100));
            fieldsEdit.AddField(CreateTextField("NOTE", 254));

            return fields;
        }

        private static IField CreateTextField(string name, int length)
        {
            var field = new FieldClass();
            var edit = (IFieldEdit)field;
            edit.Name_2 = name;
            edit.Type_2 = esriFieldType.esriFieldTypeString;
            edit.Length_2 = length;
            edit.IsNullable_2 = true;
            return field;
        }

        private static string EnsureUniqueName(string containerPath, bool isFileGdb, string baseName, IFeatureWorkspace fws)
        {
            string candidate = baseName;
            int suffix = 1;
            while (suffix < 1000)
            {
                bool exists;
                if (isFileGdb)
                {
                    var ws2 = fws as IWorkspace2;
                    exists = ws2 != null && ws2.get_NameExists(esriDatasetType.esriDTFeatureClass, candidate);
                }
                else
                {
                    exists = File.Exists(Path.Combine(containerPath, candidate + ".shp"));
                }

                if (!exists) return candidate;
                suffix++;
                candidate = baseName + "_" + suffix;
            }
            return baseName + "_" + DateTime.Now.ToString("HHmmss");
        }

        private static esriGeometryType NormalizeOutputShapeType(esriGeometryType type)
        {
            switch (type)
            {
                case esriGeometryType.esriGeometryPoint:
                    return esriGeometryType.esriGeometryPoint;
                case esriGeometryType.esriGeometryMultipoint:
                    return esriGeometryType.esriGeometryMultipoint;
                case esriGeometryType.esriGeometryPolyline:
                case esriGeometryType.esriGeometryLine:
                    return esriGeometryType.esriGeometryPolyline;
                default:
                    return esriGeometryType.esriGeometryPolygon;
            }
        }

        private static esriGeometryDimension GetLowerDimension(esriGeometryDimension a, esriGeometryDimension b)
        {
            return (int)a <= (int)b ? a : b;
        }

        private static Color GetOperationColor(GeometryOperationType op)
        {
            switch (op)
            {
                case GeometryOperationType.Buffer:
                    return Color.FromArgb(25, 118, 210);
                case GeometryOperationType.Intersect:
                    return Color.FromArgb(46, 125, 50);
                case GeometryOperationType.Union:
                    return Color.FromArgb(142, 36, 170);
                case GeometryOperationType.Difference:
                    return Color.FromArgb(230, 81, 0);
                case GeometryOperationType.Cut:
                    return Color.FromArgb(0, 131, 143);
                default:
                    return Color.FromArgb(229, 57, 53);
            }
        }

        private static void EnsureSpatialReference(IGeometry geom, ISpatialReference sr)
        {
            if (geom != null && sr != null && geom.SpatialReference == null)
            {
                geom.SpatialReference = sr;
            }
        }

        private static void SimplifySafe(IGeometry geom)
        {
            if (geom == null || geom.IsEmpty) return;
            try
            {
                var topo = geom as ITopologicalOperator;
                if (topo != null) topo.Simplify();
            }
            catch
            {
                // bỏ qua
            }
        }

        private static string Truncate(string value, int maxLen)
        {
            if (string.IsNullOrEmpty(value)) return string.Empty;
            return value.Length <= maxLen ? value : value.Substring(0, maxLen);
        }

        private static void CollectFeatureLayers(IMap map, List<IFeatureLayer> output)
        {
            for (int i = 0; i < map.LayerCount; i++)
            {
                CollectFeatureLayersRecursive(map.get_Layer(i), output);
            }
        }

        private static void CollectFeatureLayersRecursive(ILayer layer, List<IFeatureLayer> output)
        {
            if (layer == null) return;
            if (layer is ICompositeLayer composite)
            {
                for (int i = 0; i < composite.Count; i++)
                {
                    CollectFeatureLayersRecursive(composite.get_Layer(i), output);
                }
                return;
            }
            if (layer is IFeatureLayer fl) output.Add(fl);
        }

        private static void ReleaseList(List<IGeometry> list)
        {
            if (list == null) return;
            for (int i = 0; i < list.Count; i++)
            {
                ArcComHelper.ReleaseComObject(list[i]);
            }
            list.Clear();
        }

        #endregion
    }
}
