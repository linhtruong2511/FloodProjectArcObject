using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using ESRI.ArcGIS.Carto;
using ESRI.ArcGIS.Controls;
using ESRI.ArcGIS.esriSystem;
using ESRI.ArcGIS.Geodatabase;
using ESRI.ArcGIS.Geometry;
using FloodProject.Utils;
using Path = System.IO.Path;

namespace FloodProject.Services
{
    /// <summary>Thông tin một lớp vector có thể tham gia phiên biên tập (UC09.1 / NT-23).</summary>
    public sealed class EditableLayerCandidate
    {
        public IFeatureLayer Layer { get; set; }
        public string DisplayName { get; set; }
        public esriGeometryType GeometryType { get; set; }
        public string GeometryTypeLabel { get; set; }
        public bool CanEdit { get; set; }
        public string StatusText { get; set; }
        public bool IsCheckedDefault { get; set; }
    }

    /// <summary>Nhóm các lớp thuộc cùng một Workspace để chọn mở phiên biên tập (UC09.1 / NT-23).</summary>
    public sealed class EditWorkspaceOption
    {
        public string WorkspaceKey { get; set; }
        public string DisplayPath { get; set; }
        public string WorkspaceTypeLabel { get; set; }
        public IWorkspace Workspace { get; set; }
        public IWorkspaceEdit WorkspaceEdit { get; set; }
        public List<EditableLayerCandidate> Layers { get; set; } = new List<EditableLayerCandidate>();

        public override string ToString()
        {
            if (string.IsNullOrEmpty(WorkspaceTypeLabel))
            {
                return DisplayPath ?? string.Empty;
            }
            return string.Format("{0} ({1})", DisplayPath, WorkspaceTypeLabel);
        }
    }

    /// <summary>Kết quả thực thi một thao tác biên tập (tạo/sửa/xóa/lưu/undo/redo).</summary>
    public sealed class EditOperationResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public int CreatedOid { get; set; } = -1;
        public int AffectedCount { get; set; }

        public static EditOperationResult Ok(string message = null, int affectedCount = 0, int createdOid = -1)
        {
            return new EditOperationResult
            {
                Success = true,
                Message = message,
                AffectedCount = affectedCount,
                CreatedOid = createdOid
            };
        }

        public static EditOperationResult Fail(string message)
        {
            return new EditOperationResult
            {
                Success = false,
                Message = message
            };
        }
    }

    /// <summary>
    /// Quản lý phiên biên tập dữ liệu không gian theo Workspace bằng IWorkspaceEdit (UC09.1 / NT-23):
    /// liệt kê workspace/lớp có thể ghi, bắt đầu, lưu, kết thúc, hủy phiên biên tập, hoàn tác (Undo), làm lại (Redo),
    /// lớp đích và bọc các thao tác tạo/chỉnh sửa/xóa đối tượng trong Edit Operation an toàn.
    /// </summary>
    public sealed class EditSessionService : IDisposable
    {
        private readonly AxMapControl _mapControl;
        private readonly List<IFeatureLayer> _editableLayers = new List<IFeatureLayer>();

        private IWorkspace _activeWorkspace;
        private IWorkspaceEdit _activeWorkspaceEdit;
        private string _activeWorkspacePath;
        private IFeatureLayer _targetLayer;
        private bool _isEditing;
        private bool _disposed;

        public EditSessionService(AxMapControl mapControl)
        {
            if (mapControl == null) throw new ArgumentNullException(nameof(mapControl));
            _mapControl = mapControl;
        }

        public event EventHandler StateChanged;

        public bool IsEditing
        {
            get { return _isEditing && _activeWorkspaceEdit != null; }
        }

        public IWorkspace ActiveWorkspace
        {
            get { return _activeWorkspace; }
        }

        public IWorkspaceEdit ActiveWorkspaceEdit
        {
            get { return _activeWorkspaceEdit; }
        }

        public string ActiveWorkspacePath
        {
            get { return _activeWorkspacePath; }
        }

        public IReadOnlyList<IFeatureLayer> EditableLayers
        {
            get { return _editableLayers; }
        }

        public IFeatureLayer TargetLayer
        {
            get { return _targetLayer; }
        }

        public bool HasEdits
        {
            get
            {
                if (!IsEditing) return false;
                try
                {
                    bool hasEdits = false;
                    _activeWorkspaceEdit.HasEdits(ref hasEdits);
                    return hasEdits;
                }
                catch
                {
                    return false;
                }
            }
        }

        public bool CanUndo
        {
            get
            {
                if (!IsEditing) return false;
                try
                {
                    bool hasUndos = false;
                    _activeWorkspaceEdit.HasUndos(ref hasUndos);
                    return hasUndos;
                }
                catch
                {
                    return false;
                }
            }
        }

        public bool CanRedo
        {
            get
            {
                if (!IsEditing) return false;
                try
                {
                    bool hasRedos = false;
                    _activeWorkspaceEdit.HasRedos(ref hasRedos);
                    return hasRedos;
                }
                catch
                {
                    return false;
                }
            }
        }

        /// <summary>Quét toàn bộ các lớp vector trong bản đồ và gom nhóm theo Workspace.</summary>
        public static List<EditWorkspaceOption> GetAvailableWorkspaces(IMap map)
        {
            var result = new List<EditWorkspaceOption>();
            if (map == null) return result;

            var byKey = new Dictionary<string, EditWorkspaceOption>(StringComparer.OrdinalIgnoreCase);
            var layers = new List<IFeatureLayer>();
            CollectFeatureLayers(map, layers);

            foreach (IFeatureLayer layer in layers)
            {
                string displayName = TocLayerService.GetLayerDisplayName(layer);
                IFeatureClass fc = SafeGetFeatureClass(layer);
                if (fc == null)
                {
                    continue;
                }

                var dataset = fc as IDataset;
                IWorkspace ws = SafeGetWorkspace(dataset);
                if (ws == null) continue;

                string wsPath = SafeGetWorkspacePath(ws);
                string key = NormalizeWorkspaceKey(wsPath);
                if (string.IsNullOrEmpty(key)) continue;

                EditWorkspaceOption option;
                if (!byKey.TryGetValue(key, out option))
                {
                    option = new EditWorkspaceOption
                    {
                        WorkspaceKey = key,
                        DisplayPath = wsPath,
                        WorkspaceTypeLabel = GetWorkspaceTypeLabel(ws),
                        Workspace = ws,
                        WorkspaceEdit = ws as IWorkspaceEdit
                    };
                    byKey[key] = option;
                    result.Add(option);
                }

                EditableLayerCandidate candidate = BuildLayerCandidate(layer, displayName, fc, dataset, ws, option.WorkspaceEdit);
                option.Layers.Add(candidate);
            }

            return result;
        }

        /// <summary>Bắt đầu phiên biên tập trên workspace và danh sách lớp được chọn.</summary>
        public bool StartSession(
            EditWorkspaceOption workspaceOption,
            IList<IFeatureLayer> selectedLayers,
            out string errorMessage)
        {
            errorMessage = null;

            if (_disposed)
            {
                errorMessage = "Dịch vụ biên tập đã đóng.";
                return false;
            }

            if (IsEditing)
            {
                errorMessage = "Đang có phiên biên tập khác hoạt động. Vui lòng kết thúc hoặc hủy phiên hiện tại trước.";
                return false;
            }

            if (workspaceOption == null || workspaceOption.Workspace == null)
            {
                errorMessage = "Vui lòng chọn Workspace hợp lệ để biên tập.";
                return false;
            }

            if (workspaceOption.WorkspaceEdit == null)
            {
                errorMessage = "Workspace này không hỗ trợ phiên biên tập dữ liệu.";
                return false;
            }

            if (selectedLayers == null || selectedLayers.Count == 0)
            {
                errorMessage = "Vui lòng chọn ít nhất một lớp có thể ghi để bắt đầu biên tập.";
                return false;
            }

            IWorkspaceEdit wsEdit = workspaceOption.WorkspaceEdit;
            try
            {
                if (!wsEdit.IsBeingEdited())
                {
                    wsEdit.StartEditing(true);
                }

                _activeWorkspace = workspaceOption.Workspace;
                _activeWorkspaceEdit = wsEdit;
                _activeWorkspacePath = workspaceOption.DisplayPath;
                _editableLayers.Clear();
                _editableLayers.AddRange(selectedLayers.Where(l => l != null));
                _targetLayer = _editableLayers.Count > 0 ? _editableLayers[0] : null;
                _isEditing = true;

                RaiseStateChanged();
                return true;
            }
            catch (COMException ex)
            {
                errorMessage = FormatEditComError("Không thể bắt đầu phiên biên tập.", ex);
                return false;
            }
            catch (Exception ex)
            {
                errorMessage = "Không thể bắt đầu phiên biên tập.\nChi tiết: " + ex.Message;
                return false;
            }
        }

        /// <summary>Lưu các thay đổi trong phiên biên tập hiện tại và giữ phiên tiếp tục mở.</summary>
        public bool SaveEdits(out bool hadChanges, out string errorMessage)
        {
            hadChanges = false;
            errorMessage = null;

            if (!IsEditing)
            {
                errorMessage = "Hiện không có phiên biên tập nào đang mở.";
                return false;
            }

            try
            {
                bool hasEdits = false;
                _activeWorkspaceEdit.HasEdits(ref hasEdits);
                if (!hasEdits)
                {
                    hadChanges = false;
                    return true;
                }

                hadChanges = true;
                _activeWorkspaceEdit.StopEditing(true);

                // Mở lại phiên để người dùng tiếp tục biên tập liền mạch như ArcMap.
                _activeWorkspaceEdit.StartEditing(true);

                RefreshMapGeography();
                RaiseStateChanged();
                return true;
            }
            catch (COMException ex)
            {
                errorMessage = FormatEditComError("Không thể lưu thay đổi biên tập.", ex);
                // Cố gắng giữ trạng thái đồng bộ với workspace thực tế.
                try
                {
                    if (!_activeWorkspaceEdit.IsBeingEdited())
                    {
                        ClearSessionFields();
                    }
                }
                catch
                {
                    ClearSessionFields();
                }
                RaiseStateChanged();
                return false;
            }
            catch (Exception ex)
            {
                errorMessage = "Không thể lưu thay đổi biên tập.\nChi tiết: " + ex.Message;
                RaiseStateChanged();
                return false;
            }
        }

        /// <summary>Kết thúc phiên biên tập (lưu hoặc bỏ thay đổi).</summary>
        public bool StopSession(bool saveChanges, out string errorMessage)
        {
            errorMessage = null;

            if (!IsEditing)
            {
                ClearSessionFields();
                RaiseStateChanged();
                return true;
            }

            IWorkspaceEdit wsEdit = _activeWorkspaceEdit;
            try
            {
                if (wsEdit.IsBeingEdited())
                {
                    wsEdit.StopEditing(saveChanges);
                }

                ClearSessionFields();
                RefreshMapGeography();
                RaiseStateChanged();
                return true;
            }
            catch (COMException ex)
            {
                errorMessage = FormatEditComError(
                    saveChanges ? "Không thể lưu và kết thúc phiên biên tập." : "Không thể hủy phiên biên tập.",
                    ex);
                return false;
            }
            catch (Exception ex)
            {
                errorMessage = (saveChanges
                    ? "Không thể lưu và kết thúc phiên biên tập.\nChi tiết: "
                    : "Không thể hủy phiên biên tập.\nChi tiết: ") + ex.Message;
                return false;
            }
        }

        /// <summary>Hoàn tác thao tác biên tập gần nhất (Undo).</summary>
        public bool Undo(out string errorMessage)
        {
            errorMessage = null;
            if (!IsEditing)
            {
                errorMessage = "Hiện không có phiên biên tập nào đang mở.";
                return false;
            }

            if (!CanUndo)
            {
                errorMessage = "Không có thao tác nào để hoàn tác.";
                return false;
            }

            try
            {
                _activeWorkspaceEdit.UndoEditOperation();
                RefreshMapGeography();
                RaiseStateChanged();
                return true;
            }
            catch (COMException ex)
            {
                errorMessage = FormatEditComError("Không thể hoàn tác thao tác biên tập.", ex);
                return false;
            }
            catch (Exception ex)
            {
                errorMessage = "Không thể hoàn tác thao tác biên tập.\nChi tiết: " + ex.Message;
                return false;
            }
        }

        /// <summary>Làm lại thao tác vừa hoàn tác (Redo).</summary>
        public bool Redo(out string errorMessage)
        {
            errorMessage = null;
            if (!IsEditing)
            {
                errorMessage = "Hiện không có phiên biên tập nào đang mở.";
                return false;
            }

            if (!CanRedo)
            {
                errorMessage = "Không có thao tác nào để làm lại.";
                return false;
            }

            try
            {
                _activeWorkspaceEdit.RedoEditOperation();
                RefreshMapGeography();
                RaiseStateChanged();
                return true;
            }
            catch (COMException ex)
            {
                errorMessage = FormatEditComError("Không thể làm lại thao tác biên tập.", ex);
                return false;
            }
            catch (Exception ex)
            {
                errorMessage = "Không thể làm lại thao tác biên tập.\nChi tiết: " + ex.Message;
                return false;
            }
        }

        /// <summary>Đổi lớp đích hiện hành trong phiên biên tập.</summary>
        public void SetTargetLayer(IFeatureLayer layer)
        {
            if (layer == null)
            {
                _targetLayer = null;
                RaiseStateChanged();
                return;
            }

            if (IsLayerEditable(layer))
            {
                _targetLayer = layer;
                RaiseStateChanged();
            }
        }

        public bool IsLayerEditable(IFeatureLayer layer)
        {
            if (!IsEditing || layer == null) return false;

            for (int i = 0; i < _editableLayers.Count; i++)
            {
                if (ReferenceEquals(_editableLayers[i], layer)) return true;
            }
            return false;
        }

        /// <summary>Bọc một thao tác ghi dữ liệu không gian trong StartEditOperation / StopEditOperation.</summary>
        public EditOperationResult ExecuteInEditOperation(Func<EditOperationResult> action)
        {
            if (action == null) return EditOperationResult.Fail("Thao tác biên tập không hợp lệ.");
            if (!IsEditing) return EditOperationResult.Fail("Vui lòng bắt đầu phiên biên tập trước khi chỉnh sửa dữ liệu.");

            bool startedOp = false;
            try
            {
                _activeWorkspaceEdit.StartEditOperation();
                startedOp = true;

                EditOperationResult result = action() ?? EditOperationResult.Ok();
                if (result.Success)
                {
                    _activeWorkspaceEdit.StopEditOperation();
                    startedOp = false;
                    RefreshMapGeography();
                    RaiseStateChanged();
                }
                else
                {
                    _activeWorkspaceEdit.AbortEditOperation();
                    startedOp = false;
                }

                return result;
            }
            catch (COMException ex)
            {
                AbortOperationSafely(startedOp);
                return EditOperationResult.Fail(FormatEditComError("Lỗi khi thực hiện thao tác biên tập.", ex));
            }
            catch (Exception ex)
            {
                AbortOperationSafely(startedOp);
                return EditOperationResult.Fail("Lỗi khi thực hiện thao tác biên tập.\nChi tiết: " + ex.Message);
            }
        }

        /// <summary>Cập nhật danh sách lớp biên tập khi người dùng gỡ một lớp khỏi TOC.</summary>
        public void NotifyLayerRemoved(ILayer layer)
        {
            if (!IsEditing || layer == null) return;

            bool removed = false;
            for (int i = _editableLayers.Count - 1; i >= 0; i--)
            {
                if (ReferenceEquals(_editableLayers[i], layer))
                {
                    _editableLayers.RemoveAt(i);
                    removed = true;
                }
            }

            if (removed)
            {
                if (ReferenceEquals(_targetLayer, layer))
                {
                    _targetLayer = _editableLayers.Count > 0 ? _editableLayers[0] : null;
                }

                if (_editableLayers.Count == 0)
                {
                    string ignore;
                    StopSession(false, out ignore);
                    return;
                }

                RaiseStateChanged();
            }
        }

        /// <summary>Đóng phiên (không lưu) khi thay thế hoặc tạo mới bản đồ.</summary>
        public void ResetForNewMap()
        {
            if (IsEditing)
            {
                string ignore;
                StopSession(false, out ignore);
            }
            else
            {
                ClearSessionFields();
                RaiseStateChanged();
            }
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;

            if (IsEditing)
            {
                try
                {
                    if (_activeWorkspaceEdit.IsBeingEdited())
                    {
                        _activeWorkspaceEdit.StopEditing(false);
                    }
                }
                catch
                {
                    // bỏ qua khi đóng ứng dụng
                }
            }

            ClearSessionFields();
        }

        /// <summary>Lấy kiểu hình học của lớp vector an toàn.</summary>
        public static esriGeometryType GetGeometryType(IFeatureLayer layer)
        {
            IFeatureClass fc = SafeGetFeatureClass(layer);
            if (fc == null) return esriGeometryType.esriGeometryNull;
            try
            {
                return fc.ShapeType;
            }
            catch
            {
                return esriGeometryType.esriGeometryNull;
            }
        }

        public static string GetGeometryTypeLabel(esriGeometryType shapeType)
        {
            switch (shapeType)
            {
                case esriGeometryType.esriGeometryPoint:
                    return "Point";
                case esriGeometryType.esriGeometryMultipoint:
                    return "Multipoint";
                case esriGeometryType.esriGeometryPolyline:
                case esriGeometryType.esriGeometryLine:
                    return "Polyline";
                case esriGeometryType.esriGeometryPolygon:
                    return "Polygon";
                case esriGeometryType.esriGeometryMultiPatch:
                    return "MultiPatch";
                default:
                    return "Khác";
            }
        }

        /// <summary>
        /// Sao chép, chiếu hệ tọa độ về CRS của FeatureClass, đồng bộ cờ Z/M và Simplify hình học
        /// để ghi an toàn vào Shapefile / FileGDB.
        /// </summary>
        public static IGeometry PrepareGeometryForFeatureClass(IGeometry rawGeometry, IFeatureClass fc, ISpatialReference sourceSr)
        {
            if (rawGeometry == null || rawGeometry.IsEmpty || fc == null) return null;

            IGeometry geom = ((IClone)rawGeometry).Clone() as IGeometry;
            if (geom == null) return null;

            if (geom.SpatialReference == null && sourceSr != null)
            {
                geom.SpatialReference = sourceSr;
            }

            ISpatialReference targetSr = GetFeatureClassSpatialReference(fc);
            if (targetSr != null && geom.SpatialReference != null && !SpatialReferencesEqual(geom.SpatialReference, targetSr))
            {
                try
                {
                    geom.Project(targetSr);
                }
                catch
                {
                    // giữ nguyên nếu không chiếu được
                }
            }
            else if (targetSr != null && geom.SpatialReference == null)
            {
                geom.SpatialReference = targetSr;
            }

            AlignZMAwareness(geom, fc);

            try
            {
                if (geom.GeometryType == esriGeometryType.esriGeometryPolyline ||
                    geom.GeometryType == esriGeometryType.esriGeometryPolygon)
                {
                    var topo = geom as ITopologicalOperator;
                    if (topo != null)
                    {
                        topo.Simplify();
                    }
                }
            }
            catch
            {
                // bỏ qua nếu Simplify không áp dụng được
            }

            return geom;
        }

        public static ISpatialReference GetFeatureClassSpatialReference(IFeatureClass fc)
        {
            if (fc == null) return null;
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

        public static bool SpatialReferencesEqual(ISpatialReference a, ISpatialReference b)
        {
            if (a == null && b == null) return true;
            if (a == null || b == null) return false;
            try
            {
                if (a.FactoryCode > 0 && b.FactoryCode > 0)
                {
                    return a.FactoryCode == b.FactoryCode;
                }
                var clone = a as IClone;
                var otherClone = b as IClone;
                if (clone != null && otherClone != null) return clone.IsEqual(otherClone);
            }
            catch
            {
                // bỏ qua
            }
            return string.Equals(a.Name, b.Name, StringComparison.OrdinalIgnoreCase);
        }

        private static void AlignZMAwareness(IGeometry geom, IFeatureClass fc)
        {
            if (geom == null || fc == null) return;
            try
            {
                int shapeIdx = fc.FindField(fc.ShapeFieldName);
                if (shapeIdx < 0) return;

                IField shapeField = fc.Fields.get_Field(shapeIdx);
                IGeometryDef geomDef = shapeField != null ? shapeField.GeometryDef : null;
                if (geomDef == null) return;

                var zAware = geom as IZAware;
                if (zAware != null)
                {
                    if (geomDef.HasZ)
                    {
                        zAware.ZAware = true;
                        SetZeroZIfNeeded(geom);
                    }
                    else if (zAware.ZAware)
                    {
                        zAware.DropZs();
                        zAware.ZAware = false;
                    }
                }

                var mAware = geom as IMAware;
                if (mAware != null)
                {
                    if (geomDef.HasM)
                    {
                        mAware.MAware = true;
                    }
                    else if (mAware.MAware)
                    {
                        mAware.DropMs();
                        mAware.MAware = false;
                    }
                }
            }
            catch
            {
                // bỏ qua nếu lớp không hỗ trợ thao tác Z/M
            }
        }

        private static void SetZeroZIfNeeded(IGeometry geom)
        {
            try
            {
                if (geom is IPoint pt && !ArcComHelper.IsFinite(pt.Z))
                {
                    pt.Z = 0;
                }
                else if (geom is IZ zGeom)
                {
                    zGeom.SetConstantZ(0);
                }
            }
            catch
            {
                // bỏ qua
            }
        }

        private static void CollectFeatureLayers(IMap map, List<IFeatureLayer> output)
        {
            if (map == null) return;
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

            if (layer is IFeatureLayer fl)
            {
                output.Add(fl);
            }
        }

        private static EditableLayerCandidate BuildLayerCandidate(
            IFeatureLayer layer,
            string displayName,
            IFeatureClass fc,
            IDataset dataset,
            IWorkspace ws,
            IWorkspaceEdit wsEdit)
        {
            esriGeometryType shapeType = esriGeometryType.esriGeometryNull;
            try { shapeType = fc.ShapeType; } catch { }

            var candidate = new EditableLayerCandidate
            {
                Layer = layer,
                DisplayName = displayName,
                GeometryType = shapeType,
                GeometryTypeLabel = GetGeometryTypeLabel(shapeType),
                CanEdit = false,
                StatusText = "Không thể ghi",
                IsCheckedDefault = false
            };

            if (!TocLayerService.IsLayerValidSafe(layer))
            {
                candidate.StatusText = "Mất nguồn dữ liệu";
                return candidate;
            }

            if (shapeType != esriGeometryType.esriGeometryPoint &&
                shapeType != esriGeometryType.esriGeometryPolyline &&
                shapeType != esriGeometryType.esriGeometryPolygon)
            {
                candidate.StatusText = "Loại hình học không hỗ trợ";
                return candidate;
            }

            if (wsEdit == null)
            {
                candidate.StatusText = "Chỉ đọc";
                return candidate;
            }

            string statusReason;
            bool writable = CheckLayerWritable(dataset, ws, out statusReason);
            candidate.CanEdit = writable;
            candidate.StatusText = writable ? "Có thể ghi" : statusReason;
            candidate.IsCheckedDefault = writable;
            return candidate;
        }

        private static bool CheckLayerWritable(IDataset dataset, IWorkspace ws, out string reason)
        {
            reason = "Chỉ đọc";
            try
            {
                string wsPath = SafeGetWorkspacePath(ws);
                if (string.IsNullOrEmpty(wsPath))
                {
                    return false;
                }

                // Kiểm tra thuộc tính chỉ đọc đối với Shapefile.
                if (ws.Type == esriWorkspaceType.esriLocalDatabaseWorkspace)
                {
                    if (!Directory.Exists(wsPath) && !File.Exists(wsPath))
                    {
                        reason = "Mất nguồn dữ liệu";
                        return false;
                    }

                    if (File.Exists(wsPath))
                    {
                        var fi = new FileInfo(wsPath);
                        if (fi.IsReadOnly)
                        {
                            reason = "Chỉ đọc";
                            return false;
                        }
                    }

                    return true;
                }

                if (ws.Type == esriWorkspaceType.esriFileSystemWorkspace)
                {
                    if (!Directory.Exists(wsPath))
                    {
                        reason = "Mất nguồn dữ liệu";
                        return false;
                    }

                    if (dataset != null && !string.IsNullOrEmpty(dataset.Name))
                    {
                        string baseName = dataset.Name;
                        if (baseName.EndsWith(".shp", StringComparison.OrdinalIgnoreCase))
                        {
                            baseName = baseName.Substring(0, baseName.Length - 4);
                        }

                        string[] exts = { ".shp", ".dbf", ".shx" };
                        foreach (string ext in exts)
                        {
                            string filePath = Path.Combine(wsPath, baseName + ext);
                            if (File.Exists(filePath) && (File.GetAttributes(filePath) & FileAttributes.ReadOnly) != 0)
                            {
                                reason = "Chỉ đọc";
                                return false;
                            }
                        }

                        // Kiểm tra lock ghi của ArcMap/ArcGIS nếu tồn tại tệp .ed.lock.
                        string[] edLocks = Directory.GetFiles(wsPath, baseName + "*.ed.lock");
                        if (edLocks.Length > 0)
                        {
                            reason = "Đang bị khóa";
                            return false;
                        }
                    }

                    return true;
                }

                return ws.Type == esriWorkspaceType.esriRemoteDatabaseWorkspace;
            }
            catch
            {
                return false;
            }
        }

        private static string GetWorkspaceTypeLabel(IWorkspace ws)
        {
            if (ws == null) return string.Empty;
            try
            {
                if (ws.Type == esriWorkspaceType.esriFileSystemWorkspace) return "Shapefile";
                if (ws.Type == esriWorkspaceType.esriLocalDatabaseWorkspace)
                {
                    string path = SafeGetWorkspacePath(ws);
                    if (!string.IsNullOrEmpty(path) && path.EndsWith(".gdb", StringComparison.OrdinalIgnoreCase))
                    {
                        return "File GDB";
                    }
                    if (!string.IsNullOrEmpty(path) && path.EndsWith(".mdb", StringComparison.OrdinalIgnoreCase))
                    {
                        return "Personal GDB";
                    }
                    return "GDB";
                }
                if (ws.Type == esriWorkspaceType.esriRemoteDatabaseWorkspace) return "SDE";
            }
            catch
            {
                // bỏ qua
            }
            return string.Empty;
        }

        private static IFeatureClass SafeGetFeatureClass(IFeatureLayer layer)
        {
            if (layer == null) return null;
            try { return layer.FeatureClass; }
            catch { return null; }
        }

        private static IWorkspace SafeGetWorkspace(IDataset dataset)
        {
            if (dataset == null) return null;
            try { return dataset.Workspace; }
            catch { return null; }
        }

        private static string SafeGetWorkspacePath(IWorkspace ws)
        {
            if (ws == null) return null;
            try { return ws.PathName; }
            catch { return null; }
        }

        private static string NormalizeWorkspaceKey(string path)
        {
            if (string.IsNullOrWhiteSpace(path)) return string.Empty;
            return path.Trim().TrimEnd('\\', '/').ToUpperInvariant();
        }

        private void ClearSessionFields()
        {
            _isEditing = false;
            _activeWorkspace = null;
            _activeWorkspaceEdit = null;
            _activeWorkspacePath = null;
            _targetLayer = null;
            _editableLayers.Clear();
        }

        private void AbortOperationSafely(bool startedOp)
        {
            if (!startedOp || _activeWorkspaceEdit == null) return;
            try
            {
                _activeWorkspaceEdit.AbortEditOperation();
            }
            catch
            {
                // bỏ qua
            }
        }

        private void RefreshMapGeography()
        {
            try
            {
                IActiveView view = _mapControl.ActiveView;
                if (view != null)
                {
                    view.PartialRefresh(
                        esriViewDrawPhase.esriViewGeography | esriViewDrawPhase.esriViewGeoSelection,
                        null,
                        null);
                }
            }
            catch
            {
                // bỏ qua
            }
        }

        private void RaiseStateChanged()
        {
            EventHandler handler = StateChanged;
            if (handler != null) handler(this, EventArgs.Empty);
        }

        private static string FormatEditComError(string prefix, COMException ex)
        {
            string msg = ex.Message ?? string.Empty;
            if (ex.ErrorCode == -2147216043 || msg.IndexOf("lock", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return prefix + "\nDữ liệu đang bị khóa bởi tiến trình hoặc người dùng khác.";
            }

            if (msg.IndexOf("read-only", StringComparison.OrdinalIgnoreCase) >= 0
                || msg.IndexOf("permission", StringComparison.OrdinalIgnoreCase) >= 0
                || msg.IndexOf("access", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return prefix + "\nNguồn dữ liệu đang ở chế độ chỉ đọc hoặc không có quyền ghi.";
            }

            return prefix + "\nChi tiết: " + msg;
        }
    }
}
