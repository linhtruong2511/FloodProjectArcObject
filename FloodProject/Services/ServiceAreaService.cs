using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using ESRI.ArcGIS.Carto;
using ESRI.ArcGIS.DataSourcesGDB;
using ESRI.ArcGIS.Display;
using ESRI.ArcGIS.esriSystem;
using ESRI.ArcGIS.Geodatabase;
using ESRI.ArcGIS.Geometry;
using FloodProject.Models;
using FloodProject.Utils;
using Path = System.IO.Path;

namespace FloodProject.Services
{
    /// <summary>Kết quả thực thi UC16: xác định phạm vi phục vụ và so sánh với cơ sở hiện có.</summary>
    public sealed class ServiceAreaRunResult
    {
        public bool Success { get; set; }
        public ServiceAreaResult Result { get; set; }
        public IFeatureLayer ServiceAreaLayerOnMap { get; set; }
        public string Message { get; set; } = string.Empty;
        public string WarningMessage { get; set; } = string.Empty;
    }

    /// <summary>
    /// Dịch vụ xác định phạm vi phục vụ của một phương án trạm cứu hộ (UC16 / RQ-12, SRS Bảng 2.17):
    /// tạo vùng đệm (Buffer), so sánh diện tích và số nhà/dân/nhà vùng ngập tăng thêm so với
    /// các cơ sở hiện có (CoSoHienCo), ghi vào lớp PhamViPhucVu và hiển thị trên bản đồ.
    /// </summary>
    public static class ServiceAreaService
    {
        public const string ServiceAreaFeatureClassName = "PhamViPhucVu";
        public const string MethodBuffer = "VungDem";
        public const string MethodRoadNetwork = "MangDuong";

        private static readonly CultureInfo ViCulture = CultureInfo.GetCultureInfo("vi-VN");

        /// <summary>
        /// Kiểm tra điều kiện khả dụng cho phương pháp "Theo mạng đường không ngập" (UC16 luồng 2a):
        /// cần cả giấy phép Network Analyst và một Network Dataset trên bản đồ hoặc trong geodatabase.
        /// </summary>
        public static bool CheckRoadNetworkAvailability(
            IMap map,
            string baseGdbPathFallback,
            out bool hasNetworkLicense,
            out bool hasNetworkDataset,
            out string unavailableReason)
        {
            hasNetworkLicense = false;
            hasNetworkDataset = false;

            try
            {
                IAoInitialize init = new AoInitializeClass();
                try
                {
                    if (init.IsExtensionCheckedOut(esriLicenseExtensionCode.esriLicenseExtensionCodeNetwork))
                    {
                        hasNetworkLicense = true;
                    }
                    else
                    {
                        esriLicenseStatus st = init.IsExtensionCodeAvailable(
                            init.InitializedProduct(),
                            esriLicenseExtensionCode.esriLicenseExtensionCodeNetwork);
                        hasNetworkLicense = st == esriLicenseStatus.esriLicenseAvailable ||
                                            st == esriLicenseStatus.esriLicenseCheckedOut;
                    }
                }
                finally
                {
                    ArcComHelper.ReleaseComObject(init);
                }
            }
            catch
            {
                hasNetworkLicense = false;
            }

            hasNetworkDataset = HasNetworkDatasetOnMapOrGdb(map, baseGdbPathFallback);

            if (hasNetworkLicense && hasNetworkDataset)
            {
                unavailableReason = string.Empty;
                return true;
            }

            var missing = new List<string>();
            if (!hasNetworkLicense) missing.Add("giấy phép Network Analyst");
            if (!hasNetworkDataset) missing.Add("dữ liệu mạng đường (Network Dataset)");

            unavailableReason = string.Format(
                "Không có {0}: phương pháp theo mạng đường không ngập không khả dụng.\nVui lòng chọn phương pháp Vùng đệm (Buffer) theo bán kính.",
                string.Join(" và ", missing));
            return false;
        }

        /// <summary>Chạy xác định phạm vi phục vụ bằng vùng đệm (Buffer) và lưu lớp PhamViPhucVu.</summary>
        public static ServiceAreaRunResult RunBufferServiceArea(
            Scenario scenario,
            CandidateOption option,
            double radiusMeters,
            IMap map,
            string outputGdbPath,
            string baseGdbPathFallback,
            Action<string> progressCallback = null)
        {
            if (scenario == null || option == null || string.IsNullOrWhiteSpace(option.OptionCode))
            {
                return new ServiceAreaRunResult
                {
                    Success = false,
                    Message = "Chưa có phương án hợp lệ để xác định phạm vi phục vụ."
                };
            }

            if (radiusMeters <= 0 || !ArcComHelper.IsFinite(radiusMeters))
            {
                return new ServiceAreaRunResult
                {
                    Success = false,
                    Message = "Bán kính phục vụ phải lớn hơn 0 (m)."
                };
            }

            if (string.IsNullOrWhiteSpace(outputGdbPath) || !Directory.Exists(outputGdbPath))
            {
                return new ServiceAreaRunResult
                {
                    Success = false,
                    Message = "Không tìm thấy geodatabase kết quả (CuuHoLu_KetQua.gdb)."
                };
            }

            var warnings = new List<string>();
            IPolygon optionPoly = null;
            IPolygon optionBuffer = null;
            IPolygon existingUnionBuffer = null;
            IPolygon addedAreaPoly = null;

            try
            {
                progressCallback?.Invoke("Đang đọc hình học phương án " + option.OptionCode + "...");
                optionPoly = OptionSelectionService.GetOptionGeometry(outputGdbPath, option.OptionCode);
                if (optionPoly == null || optionPoly.IsEmpty)
                {
                    return new ServiceAreaRunResult
                    {
                        Success = false,
                        Message = string.Format(
                            "Không tìm thấy hình học phương án '{0}' trong lớp VungUngVien.",
                            option.OptionCode)
                    };
                }

                // 1. Tạo vùng đệm (Buffer) cho phương án được chọn
                progressCallback?.Invoke(string.Format(ViCulture, "Đang tạo vùng đệm {0:N0} m cho {1}...", radiusMeters, option.ShortCode));
                optionBuffer = BufferGeometry(optionPoly, radiusMeters);
                if (optionBuffer == null || optionBuffer.IsEmpty)
                {
                    return new ServiceAreaRunResult
                    {
                        Success = false,
                        Message = "Không thể tạo vùng đệm (Buffer) cho phương án đã chọn."
                    };
                }

                double optionAreaM2 = Math.Max(0.0, GetAbsoluteArea(optionBuffer));

                // 2. Đọc CoSoHienCo và tạo vùng đệm hợp nhất cho các cơ sở hiện có
                progressCallback?.Invoke("Đang đọc các cơ sở cứu hộ hiện có (CoSoHienCo)...");
                List<Tuple<double, double>> existingPoints = LoadExistingStationPoints(map, baseGdbPathFallback);
                double existingAreaM2 = 0.0;
                double addedAreaM2 = optionAreaM2;

                if (existingPoints.Count > 0)
                {
                    progressCallback?.Invoke(string.Format(ViCulture, "Đang tính vùng phục vụ của {0} cơ sở hiện có...", existingPoints.Count));
                    existingUnionBuffer = BuildUnionBufferForPoints(existingPoints, radiusMeters, optionPoly.SpatialReference);
                    if (existingUnionBuffer != null && !existingUnionBuffer.IsEmpty)
                    {
                        existingAreaM2 = Math.Max(0.0, GetAbsoluteArea(existingUnionBuffer));
                        IGeometry diff = ((ITopologicalOperator)optionBuffer).Difference(existingUnionBuffer);
                        addedAreaPoly = diff as IPolygon;
                        if (addedAreaPoly != null && !addedAreaPoly.IsEmpty)
                        {
                            addedAreaM2 = Math.Max(0.0, GetAbsoluteArea(addedAreaPoly));
                        }
                        else
                        {
                            addedAreaM2 = 0.0;
                        }
                    }
                }
                else
                {
                    warnings.Add("Không tìm thấy lớp CoSoHienCo; diện tích hiện có tạm tính bằng 0.");
                }

                // 3. Tính số nhà, dân số và số nhà ngập được phục vụ (dùng lại cache lưới không gian của UC14)
                string dwellWarning;
                OptionSelectionService.SpatialBucketGrid<OptionSelectionService.DwellingPoint> dwellingGrid =
                    OptionSelectionService.GetOrLoadDwellingGrid(map, baseGdbPathFallback, progressCallback, out dwellWarning);
                if (!string.IsNullOrWhiteSpace(dwellWarning))
                {
                    warnings.Add(dwellWarning);
                }

                long optHouses = 0, exHouses = 0, addHouses = 0;
                double optPop = 0.0, exPop = 0.0, addPop = 0.0;
                long optFlooded = 0, exFlooded = 0, addFlooded = 0;

                if (dwellingGrid != null)
                {
                    progressCallback?.Invoke("Đang tính số nhà, dân số và nhà vùng ngập được ứng cứu...");
                    List<double[]> optRingsX, optRingsY;
                    double optMinX, optMinY, optMaxX, optMaxY;
                    ExtractPolygonRings(optionPoly, out optRingsX, out optRingsY, out optMinX, out optMinY, out optMaxX, out optMaxY);

                    double radiusSq = radiusMeters * radiusMeters;

                    // Quét hợp nhất hai phạm vi để chỉ duyệt mỗi điểm nhà tối đa 1 lần
                    double scanMinX = optMinX - radiusMeters;
                    double scanMaxX = optMaxX + radiusMeters;
                    double scanMinY = optMinY - radiusMeters;
                    double scanMaxY = optMaxY + radiusMeters;

                    for (int i = 0; i < existingPoints.Count; i++)
                    {
                        double ex = existingPoints[i].Item1;
                        double ey = existingPoints[i].Item2;
                        if (ex - radiusMeters < scanMinX) scanMinX = ex - radiusMeters;
                        if (ex + radiusMeters > scanMaxX) scanMaxX = ex + radiusMeters;
                        if (ey - radiusMeters < scanMinY) scanMinY = ey - radiusMeters;
                        if (ey + radiusMeters > scanMaxY) scanMaxY = ey + radiusMeters;
                    }

                    // Tránh đếm trùng do điểm nằm gần biên bucket (dùng AddPoint nên mỗi điểm nằm đúng 1 bucket)
                    foreach (List<OptionSelectionService.DwellingPoint> bucket in
                        dwellingGrid.QueryBuckets(scanMinX, scanMinY, scanMaxX, scanMaxY))
                    {
                        for (int bi = 0; bi < bucket.Count; bi++)
                        {
                            OptionSelectionService.DwellingPoint dp = bucket[bi];

                            bool inOpt = false;
                            if (dp.X >= optMinX - radiusMeters && dp.X <= optMaxX + radiusMeters &&
                                dp.Y >= optMinY - radiusMeters && dp.Y <= optMaxY + radiusMeters)
                            {
                                inOpt = IsPointWithinPolygonOrRadius(dp.X, dp.Y, optRingsX, optRingsY, radiusSq);
                            }

                            bool inExisting = false;
                            for (int si = 0; si < existingPoints.Count; si++)
                            {
                                double dx = dp.X - existingPoints[si].Item1;
                                double dy = dp.Y - existingPoints[si].Item2;
                                if (dx * dx + dy * dy <= radiusSq)
                                {
                                    inExisting = true;
                                    break;
                                }
                            }

                            if (inOpt)
                            {
                                optHouses++;
                                optPop += dp.Pop;
                                if (dp.IsFlooded) optFlooded++;
                            }

                            if (inExisting)
                            {
                                exHouses++;
                                exPop += dp.Pop;
                                if (dp.IsFlooded) exFlooded++;
                            }

                            if (inOpt && !inExisting)
                            {
                                addHouses++;
                                addPop += dp.Pop;
                                if (dp.IsFlooded) addFlooded++;
                            }
                        }
                    }
                }

                double optKm2 = optionAreaM2 / 1_000_000.0;
                double exKm2 = existingAreaM2 / 1_000_000.0;
                double addKm2 = addedAreaM2 / 1_000_000.0;
                double addPct = exKm2 > 1e-9 ? (addKm2 / exKm2) * 100.0 : 0.0;

                var result = new ServiceAreaResult
                {
                    OptionCode = option.OptionCode,
                    MethodCode = MethodBuffer,
                    MethodDisplay = "Vùng đệm theo bán kính",
                    RadiusMeters = radiusMeters,
                    OptionAreaKm2 = optKm2,
                    OptionAreaHa = optionAreaM2 / 10_000.0,
                    ExistingAreaKm2 = exKm2,
                    ExistingAreaHa = existingAreaM2 / 10_000.0,
                    AddedAreaKm2 = addKm2,
                    AddedAreaHa = addedAreaM2 / 10_000.0,
                    AddedAreaPercent = addPct,
                    OptionHouseholds = optHouses,
                    OptionPopulation = optPop,
                    OptionFloodedHouseholds = optFlooded,
                    ExistingHouseholds = exHouses,
                    ExistingPopulation = exPop,
                    ExistingFloodedHouseholds = exFlooded,
                    AddedHouseholds = addHouses,
                    AddedPopulation = addPop,
                    AddedFloodedHouseholds = addFlooded,
                    ComputedAt = DateTime.Now
                };

                // 4. Ghi lớp PhamViPhucVu vào CuuHoLu_KetQua.gdb (SRS Bảng 2.17)
                progressCallback?.Invoke("Đang lưu kết quả vào lớp PhamViPhucVu...");
                string fcPath, saveErr;
                if (!SaveServiceAreaToFileGdb(
                    outputGdbPath,
                    result,
                    optionBuffer,
                    optionPoly.SpatialReference,
                    out fcPath,
                    out saveErr))
                {
                    return new ServiceAreaRunResult
                    {
                        Success = false,
                        Message = saveErr
                    };
                }
                result.FeatureClassPath = fcPath;

                // 5. Cập nhật danh sách kết quả vào Scenario
                if (scenario.ServiceAreas == null) scenario.ServiceAreas = new List<ServiceAreaResult>();
                scenario.ServiceAreas.RemoveAll(sa =>
                    string.Equals(sa.OptionCode, option.OptionCode, StringComparison.OrdinalIgnoreCase));
                scenario.ServiceAreas.Add(result);

                // 6. Hiển thị lớp PhamViPhucVu trên bản đồ
                IFeatureLayer layerOnMap = null;
                if (map != null)
                {
                    progressCallback?.Invoke("Đang hiển thị phạm vi phục vụ trên bản đồ...");
                    layerOnMap = AddOrRefreshServiceAreaLayer(map, outputGdbPath, option.OptionCode, optionBuffer);
                }

                return new ServiceAreaRunResult
                {
                    Success = true,
                    Result = result,
                    ServiceAreaLayerOnMap = layerOnMap,
                    Message = string.Format(
                        ViCulture,
                        "Đã tạo phạm vi phục vụ ({0:N0} m) cho {1}: diện tích {2:0.00} km², tăng thêm {3:0.00} km² (+{4:0.0}%).",
                        radiusMeters,
                        option.OptionCode,
                        optKm2,
                        addKm2,
                        addPct),
                    WarningMessage = string.Join(" ", warnings)
                };
            }
            catch (Exception ex)
            {
                return new ServiceAreaRunResult
                {
                    Success = false,
                    Message = "Lỗi khi xác định phạm vi phục vụ: " + ex.Message
                };
            }
            finally
            {
                ArcComHelper.ReleaseComObject(addedAreaPoly);
                ArcComHelper.ReleaseComObject(existingUnionBuffer);
                ArcComHelper.ReleaseComObject(optionBuffer);
                ArcComHelper.ReleaseComObject(optionPoly);
            }
        }

        private static bool HasNetworkDatasetOnMapOrGdb(IMap map, string baseGdbPathFallback)
        {
            if (map != null)
            {
                for (int i = 0; i < map.LayerCount; i++)
                {
                    ILayer layer = map.get_Layer(i);
                    if (layer is INetworkLayer) return true;
                }
            }

            if (string.IsNullOrWhiteSpace(baseGdbPathFallback) || !Directory.Exists(baseGdbPathFallback))
            {
                return false;
            }

            IWorkspaceFactory wsf = null;
            IWorkspace ws = null;
            try
            {
                wsf = new FileGDBWorkspaceFactoryClass();
                ws = wsf.OpenFromFile(baseGdbPathFallback, 0);

                // Kiểm tra root GDB
                IEnumDatasetName rootNames = ws.get_DatasetNames(esriDatasetType.esriDTNetworkDataset);
                if (rootNames != null)
                {
                    bool found = rootNames.Next() != null;
                    ArcComHelper.ReleaseComObject(rootNames);
                    if (found) return true;
                }

                // Kiểm tra bên trong các Feature Dataset
                IEnumDataset fds = ws.get_Datasets(esriDatasetType.esriDTFeatureDataset);
                if (fds != null)
                {
                    IDataset fd;
                    while ((fd = fds.Next()) != null)
                    {
                        IEnumDataset sub = fd.Subsets;
                        if (sub != null)
                        {
                            IDataset child;
                            while ((child = sub.Next()) != null)
                            {
                                bool isNd = child.Type == esriDatasetType.esriDTNetworkDataset;
                                ArcComHelper.ReleaseComObject(child);
                                if (isNd)
                                {
                                    ArcComHelper.ReleaseComObject(sub);
                                    ArcComHelper.ReleaseComObject(fd);
                                    ArcComHelper.ReleaseComObject(fds);
                                    return true;
                                }
                            }
                            ArcComHelper.ReleaseComObject(sub);
                        }
                        ArcComHelper.ReleaseComObject(fd);
                    }
                    ArcComHelper.ReleaseComObject(fds);
                }
            }
            catch
            {
                return false;
            }
            finally
            {
                ArcComHelper.ReleaseComObject(ws);
                ArcComHelper.ReleaseComObject(wsf);
            }

            return false;
        }

        private static IPolygon BufferGeometry(IGeometry geom, double radiusMeters)
        {
            var topo = geom as ITopologicalOperator;
            if (topo == null) return null;
            IGeometry buffered = topo.Buffer(radiusMeters);
            var poly = buffered as IPolygon;
            if (poly != null && !poly.IsEmpty)
            {
                ((ITopologicalOperator)poly).Simplify();
            }
            return poly;
        }

        private static IPolygon BuildUnionBufferForPoints(
            List<Tuple<double, double>> points,
            double radiusMeters,
            ISpatialReference sr)
        {
            IGeometryBag bag = new GeometryBagClass();
            var gc = (IGeometryCollection)bag;
            object missing = Type.Missing;
            var ptList = new List<IPoint>(points.Count);

            try
            {
                foreach (Tuple<double, double> xy in points)
                {
                    IPoint pt = new PointClass();
                    pt.PutCoords(xy.Item1, xy.Item2);
                    if (sr != null) pt.SpatialReference = sr;
                    IPolygon buf = BufferGeometry(pt, radiusMeters);
                    ptList.Add(pt);
                    if (buf != null && !buf.IsEmpty)
                    {
                        gc.AddGeometry(buf, ref missing, ref missing);
                    }
                }

                if (gc.GeometryCount == 0) return null;

                var unionPoly = new PolygonClass();
                if (sr != null) unionPoly.SpatialReference = sr;
                ((ITopologicalOperator)unionPoly).ConstructUnion((IEnumGeometry)bag);
                ((ITopologicalOperator)unionPoly).Simplify();
                return unionPoly;
            }
            finally
            {
                foreach (IPoint pt in ptList) ArcComHelper.ReleaseComObject(pt);
                ArcComHelper.ReleaseComObject(bag);
            }
        }

        private static List<Tuple<double, double>> LoadExistingStationPoints(IMap map, string baseGdbPathFallback)
        {
            var points = new List<Tuple<double, double>>();
            IFeatureClass fc = OptionSelectionService.OpenFeatureClassByName(
                map, "CoSoHienCo", baseGdbPathFallback, out bool shouldClose);
            if (fc == null) return points;

            IFeatureCursor cursor = null;
            try
            {
                cursor = fc.Search(null, true);
                IFeature feat;
                while ((feat = cursor.NextFeature()) != null)
                {
                    IGeometry g = feat.Shape;
                    if (g == null || g.IsEmpty) continue;

                    if (g is IPoint pt)
                    {
                        points.Add(Tuple.Create(pt.X, pt.Y));
                    }
                    else
                    {
                        IEnvelope env = g.Envelope;
                        if (env != null && !env.IsEmpty)
                        {
                            points.Add(Tuple.Create((env.XMin + env.XMax) * 0.5, (env.YMin + env.YMax) * 0.5));
                        }
                    }
                }
            }
            finally
            {
                ArcComHelper.ReleaseComObject(cursor);
                if (shouldClose) OptionSelectionService.ReleaseWorkspaceOfFeatureClass(fc);
            }

            return points;
        }

        private static void ExtractPolygonRings(
            IPolygon poly,
            out List<double[]> ringsX,
            out List<double[]> ringsY,
            out double minX,
            out double minY,
            out double maxX,
            out double maxY)
        {
            ringsX = new List<double[]>();
            ringsY = new List<double[]>();
            IEnvelope env = poly.Envelope;
            minX = env.XMin;
            minY = env.YMin;
            maxX = env.XMax;
            maxY = env.YMax;

            var gc = poly as IGeometryCollection;
            if (gc == null) return;

            for (int gi = 0; gi < gc.GeometryCount; gi++)
            {
                var pts = gc.get_Geometry(gi) as IPointCollection4;
                if (pts == null || pts.PointCount < 3) continue;
                int pc = pts.PointCount;
                var wks = new WKSPoint[pc];
                pts.QueryWKSPoints(0, pc, out wks[0]);
                var rx = new double[pc];
                var ry = new double[pc];
                for (int pi = 0; pi < pc; pi++)
                {
                    rx[pi] = wks[pi].X;
                    ry[pi] = wks[pi].Y;
                }
                ringsX.Add(rx);
                ringsY.Add(ry);
            }
        }

        private static bool IsPointWithinPolygonOrRadius(
            double x,
            double y,
            List<double[]> ringsX,
            List<double[]> ringsY,
            double radiusSq)
        {
            // Kiểm tra điểm nằm trong polygon (even-odd)
            bool inside = false;
            for (int r = 0; r < ringsX.Count; r++)
            {
                double[] xs = ringsX[r];
                double[] ys = ringsY[r];
                int n = xs.Length;
                for (int i = 0, j = n - 1; i < n; j = i++)
                {
                    double yi = ys[i], yj = ys[j];
                    if (((yi > y) != (yj > y)) &&
                        (x < (xs[j] - xs[i]) * (y - yi) / (yj - yi + 1e-18) + xs[i]))
                    {
                        inside = !inside;
                    }
                }
            }
            if (inside) return true;

            // Kiểm tra khoảng cách đến mọi cạnh biên <= radius
            for (int r = 0; r < ringsX.Count; r++)
            {
                double[] xs = ringsX[r];
                double[] ys = ringsY[r];
                int n = xs.Length;
                for (int i = 0; i < n - 1; i++)
                {
                    if (OptionSelectionService.PointToSegmentDistSq(x, y, xs[i], ys[i], xs[i + 1], ys[i + 1]) <= radiusSq)
                    {
                        return true;
                    }
                }
                if (n > 2 && OptionSelectionService.PointToSegmentDistSq(x, y, xs[n - 1], ys[n - 1], xs[0], ys[0]) <= radiusSq)
                {
                    return true;
                }
            }
            return false;
        }

        private static double GetAbsoluteArea(IPolygon poly)
        {
            var area = poly as IArea;
            return area != null ? Math.Abs(area.Area) : 0.0;
        }

        private static bool SaveServiceAreaToFileGdb(
            string outputGdbPath,
            ServiceAreaResult result,
            IPolygon bufferPolygon,
            ISpatialReference spatialReference,
            out string featureClassPath,
            out string errorMessage)
        {
            featureClassPath = Path.Combine(outputGdbPath, ServiceAreaFeatureClassName);
            errorMessage = null;

            IWorkspaceFactory wsf = null;
            IWorkspace ws = null;
            IFeatureClass fc = null;
            IFeatureCursor insertCursor = null;
            IFeatureBuffer buffer = null;
            try
            {
                wsf = new FileGDBWorkspaceFactoryClass();
                ws = wsf.OpenFromFile(outputGdbPath, 0);
                var fws = (IFeatureWorkspace)ws;
                var ws2 = ws as IWorkspace2;

                if (ws2 != null && ws2.get_NameExists(esriDatasetType.esriDTFeatureClass, ServiceAreaFeatureClassName))
                {
                    fc = fws.OpenFeatureClass(ServiceAreaFeatureClassName);
                }
                else
                {
                    fc = CreateServiceAreaFeatureClass(fws, spatialReference);
                }

                // Ghi đè kết quả cũ của cùng MaPhuongAn để không tạo trùng bản ghi
                string safeCode = (result.OptionCode ?? string.Empty).Replace("'", "''");
                var delFilter = new QueryFilterClass
                {
                    WhereClause = "MaPhuongAn = '" + safeCode + "'"
                };
                ((ITable)fc).DeleteSearchedRows(delFilter);

                int iCode = fc.FindField("MaPhuongAn");
                int iMethod = fc.FindField("PhuongPhap");
                int iRadius = fc.FindField("BanKinh_m");
                int iAreaKm2 = fc.FindField("DienTich_km2");
                int iAddedKm2 = fc.FindField("DienTichTangThem_km2");
                int iHouses = fc.FindField("SoNhaPV");
                int iPop = fc.FindField("DanSoPV");
                int iFloodedAdd = fc.FindField("SoNhaNgapTangThem");

                insertCursor = fc.Insert(true);
                buffer = fc.CreateFeatureBuffer();
                buffer.Shape = bufferPolygon;

                if (iCode >= 0) buffer.set_Value(iCode, result.OptionCode);
                if (iMethod >= 0) buffer.set_Value(iMethod, result.MethodCode);
                if (iRadius >= 0) buffer.set_Value(iRadius, (int)Math.Round(result.RadiusMeters));
                if (iAreaKm2 >= 0) buffer.set_Value(iAreaKm2, Math.Round(result.OptionAreaKm2, 4));
                if (iAddedKm2 >= 0) buffer.set_Value(iAddedKm2, Math.Round(result.AddedAreaKm2, 4));
                if (iHouses >= 0) buffer.set_Value(iHouses, (int)Math.Min(int.MaxValue, result.OptionHouseholds));
                if (iPop >= 0) buffer.set_Value(iPop, Math.Round(result.OptionPopulation, 1));
                if (iFloodedAdd >= 0) buffer.set_Value(iFloodedAdd, (int)Math.Min(int.MaxValue, result.AddedFloodedHouseholds));

                insertCursor.InsertFeature(buffer);
                insertCursor.Flush();
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = "Không thể ghi lớp PhamViPhucVu: " + ex.Message;
                return false;
            }
            finally
            {
                ArcComHelper.ReleaseComObject(buffer);
                ArcComHelper.ReleaseComObject(insertCursor);
                ArcComHelper.ReleaseComObject(fc);
                ArcComHelper.ReleaseComObject(ws);
                ArcComHelper.ReleaseComObject(wsf);
            }
        }

        private static IFeatureClass CreateServiceAreaFeatureClass(IFeatureWorkspace fws, ISpatialReference sr)
        {
            IFields fields = new FieldsClass();
            var fieldsEdit = (IFieldsEdit)fields;

            var oidField = new FieldClass();
            var oidEdit = (IFieldEdit)oidField;
            oidEdit.Name_2 = "OBJECTID";
            oidEdit.Type_2 = esriFieldType.esriFieldTypeOID;
            fieldsEdit.AddField(oidField);

            var geomDef = new GeometryDefClass();
            var geomEdit = (IGeometryDefEdit)geomDef;
            geomEdit.GeometryType_2 = esriGeometryType.esriGeometryPolygon;
            geomEdit.SpatialReference_2 = sr ?? GeoprocessorHelper.CreateSpatialReferenceFromCode("EPSG:3405");

            var shapeField = new FieldClass();
            var shapeEdit = (IFieldEdit)shapeField;
            shapeEdit.Name_2 = "Shape";
            shapeEdit.Type_2 = esriFieldType.esriFieldTypeGeometry;
            shapeEdit.GeometryDef_2 = geomDef;
            fieldsEdit.AddField(shapeField);

            // Đúng cấu trúc SRS Bảng 2.17
            OptionSelectionService.AddField(fieldsEdit, "MaPhuongAn", esriFieldType.esriFieldTypeString, 30, false);
            OptionSelectionService.AddField(fieldsEdit, "PhuongPhap", esriFieldType.esriFieldTypeString, 20, false);
            OptionSelectionService.AddField(fieldsEdit, "BanKinh_m", esriFieldType.esriFieldTypeInteger, 0, true);
            OptionSelectionService.AddField(fieldsEdit, "DienTich_km2", esriFieldType.esriFieldTypeDouble, 0, true);
            OptionSelectionService.AddField(fieldsEdit, "DienTichTangThem_km2", esriFieldType.esriFieldTypeDouble, 0, true);
            OptionSelectionService.AddField(fieldsEdit, "SoNhaPV", esriFieldType.esriFieldTypeInteger, 0, true);
            OptionSelectionService.AddField(fieldsEdit, "DanSoPV", esriFieldType.esriFieldTypeDouble, 0, true);
            OptionSelectionService.AddField(fieldsEdit, "SoNhaNgapTangThem", esriFieldType.esriFieldTypeInteger, 0, true);

            return fws.CreateFeatureClass(
                ServiceAreaFeatureClassName,
                fields,
                null,
                null,
                esriFeatureType.esriFTSimple,
                "Shape",
                string.Empty);
        }

        private static IFeatureLayer AddOrRefreshServiceAreaLayer(
            IMap map,
            string outputGdbPath,
            string optionCode,
            IPolygon bufferPolygon)
        {
            if (map == null) return null;

            ILayer existing = AnalysisEnvironmentService.FindLayerByName(map, ServiceAreaFeatureClassName);
            if (existing != null)
            {
                map.DeleteLayer(existing);
                ArcComHelper.ReleaseComObject(existing);
            }

            IWorkspaceFactory wsf = null;
            IWorkspace ws = null;
            try
            {
                wsf = new FileGDBWorkspaceFactoryClass();
                ws = wsf.OpenFromFile(outputGdbPath, 0);
                IFeatureClass fc = ((IFeatureWorkspace)ws).OpenFeatureClass(ServiceAreaFeatureClassName);

                IFeatureLayer layer = new FeatureLayerClass
                {
                    FeatureClass = fc,
                    Name = ServiceAreaFeatureClassName
                };

                var def = layer as IFeatureLayerDefinition;
                if (def != null)
                {
                    def.DefinitionExpression = "MaPhuongAn = '" + (optionCode ?? string.Empty).Replace("'", "''") + "'";
                }

                // Ký hiệu viền nét đứt xanh ngọc đậm, nền rỗng trong suốt để nhìn rõ nhà/ngập bên dưới
                var outline = new SimpleLineSymbolClass
                {
                    Color = new RgbColorClass { Red = 0, Green = 137, Blue = 123 },
                    Width = 2.0,
                    Style = esriSimpleLineStyle.esriSLSDash
                };
                var fill = new SimpleFillSymbolClass
                {
                    Style = esriSimpleFillStyle.esriSFSNull,
                    Outline = outline
                };
                var renderer = new SimpleRendererClass
                {
                    Symbol = (ISymbol)fill,
                    Label = "Phạm vi phục vụ (" + optionCode + ")"
                };

                var geoLayer = layer as IGeoFeatureLayer;
                if (geoLayer != null)
                {
                    geoLayer.Renderer = (IFeatureRenderer)renderer;
                }

                var effects = layer as ILayerEffects;
                if (effects != null) effects.Transparency = 0;

                // Đặt ngay phía trên VungUngVien hoặc trên cùng bản đồ
                map.AddLayer(layer);
                map.MoveLayer(layer, 0);

                // Phóng vừa phạm vi phục vụ trên active view
                var av = map as IActiveView;
                if (av != null && bufferPolygon != null && !bufferPolygon.IsEmpty)
                {
                    IEnvelope env = bufferPolygon.Envelope;
                    if (env != null && !env.IsEmpty)
                    {
                        env.Expand(1.25, 1.25, true);
                        av.Extent = env;
                        av.Refresh();
                    }
                }

                return layer;
            }
            catch
            {
                return null;
            }
            finally
            {
                ArcComHelper.ReleaseComObject(ws);
                ArcComHelper.ReleaseComObject(wsf);
            }
        }
    }
}
