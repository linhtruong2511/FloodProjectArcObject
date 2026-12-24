using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using ESRI.ArcGIS.Geometry;
using ESRI.ArcGIS.Geoprocessor;
using FloodProject.Models;
using FloodProject.Services;
using FloodProject.Utils;

namespace FloodProject.Forms
{
    /// <summary>
    /// Tab 1 của FrmSuitabilityMap – Tạo lớp tiêu chí raster (UC13.1 / RQ-03, RQ-04, độ dốc).
    /// </summary>
    public partial class UcCreateCriterionLayer : UserControl
    {
        private static readonly CultureInfo ViCulture = CultureInfo.GetCultureInfo("vi-VN");

        private AnalysisSession _session;
        private Action _refreshMapCallback;
        private List<CriterionLayerPlanItem> _planItems = new List<CriterionLayerPlanItem>();
        private string _resolvedGdbPath = string.Empty;
        private bool _isRunning;
        private bool _cancelRequested;
        private bool _isPopulating;

        public bool IsRunning
        {
            get { return _isRunning; }
        }

        public UcCreateCriterionLayer()
        {
            InitializeComponent();
            ConfigureGrid();
            WireEvents();
            this.prgCreate.Value = 0;
            this.btnStop.Enabled = false;
            this.rtbLog.Clear();
        }

        public void BindSession(AnalysisSession session, Action refreshMapCallback = null)
        {
            _session = session ?? AnalysisSession.Instance;
            _refreshMapCallback = refreshMapCallback;
            RefreshView();
        }

        public void RequestCancel()
        {
            if (!_isRunning) return;
            _cancelRequested = true;
            this.btnStop.Enabled = false;
            AppendLog("Đã nhận yêu cầu dừng – sẽ dừng sau bước hiện tại…", Color.FromArgb(145, 90, 0));
        }

        private void ConfigureGrid()
        {
            this.dgvCreate.ReadOnly = false;
            foreach (DataGridViewColumn col in this.dgvCreate.Columns)
            {
                col.ReadOnly = !string.Equals(col.Name, this.dgvCreate_Create.Name, StringComparison.Ordinal);
                col.SortMode = DataGridViewColumnSortMode.NotSortable;
            }
            this.dgvCreate.EditMode = DataGridViewEditMode.EditOnEnter;
        }

        private void WireEvents()
        {
            this.btnAll.Click += (s, e) => ToggleSelectAll();
            this.btnRun.Click += (s, e) => RunSelectedCriteria();
            this.btnStop.Click += (s, e) => RequestCancel();

            this.dgvCreate.CurrentCellDirtyStateChanged += (s, e) =>
            {
                if (this.dgvCreate.IsCurrentCellDirty)
                {
                    this.dgvCreate.CommitEdit(DataGridViewDataErrorContexts.Commit);
                }
            };
            this.dgvCreate.CellValueChanged += (s, e) =>
            {
                if (!_isPopulating && e.RowIndex >= 0 && e.ColumnIndex == this.dgvCreate_Create.Index)
                {
                    UpdateSelectAllCaption();
                }
            };
        }

        public void RefreshView()
        {
            if (_session == null || _isRunning) return;

            Scenario scenario = _session.CurrentScenario;
            AnalysisEnvironment env = scenario.Environment ?? AnalysisEnvironment.CreateDefault();
            _resolvedGdbPath = WorkspaceHelper.ResolveOutputGdbPath(env);

            string weightReason;
            bool weightsReady = SuitabilityMapService.AreWeightsReady(scenario, out weightReason);

            string envSummary = string.Format(
                ViCulture,
                "Môi trường dùng chung: Extent {0} · Mask {1} · CellSize {2:0.#} m · {3} · Snap: {4} · GDB kết quả: {5}",
                string.IsNullOrWhiteSpace(env.ExtentLayer) ? "—" : env.ExtentLayer,
                string.IsNullOrWhiteSpace(env.MaskLayer) ? AnalysisEnvironmentService.NoMaskLabel : env.MaskLayer,
                env.CellSizeMeters,
                string.IsNullOrWhiteSpace(env.CoordinateSystemCode) ? "—" : env.CoordinateSystemCode,
                string.IsNullOrWhiteSpace(env.SnapRasterLayer) ? AnalysisEnvironmentService.NoSnapRasterLabel : env.SnapRasterLayer,
                _resolvedGdbPath);

            if (!weightsReady)
            {
                this.lblEnvironment.ForeColor = Color.DarkRed;
                this.lblEnvironment.Text = envSummary + "\r\n⚠ " + weightReason;
            }
            else if (!LicenseInitializer.SpatialAnalystCheckedOut)
            {
                this.lblEnvironment.ForeColor = Color.DarkRed;
                this.lblEnvironment.Text = envSummary + "\r\n⚠ Chưa có giấy phép Spatial Analyst (NT-01) – không thể chạy tạo lớp raster.";
            }
            else
            {
                this.lblEnvironment.ForeColor = Color.FromArgb(80, 80, 80);
                this.lblEnvironment.Text = envSummary + "\r\nChọn các tiêu chí cần tạo lớp raster rồi nhấn \"Xác nhận chạy\".";
            }

            _planItems = SuitabilityMapService.PlanCriterionLayers(scenario, _session.Map, _resolvedGdbPath);

            _isPopulating = true;
            try
            {
                this.dgvCreate.Rows.Clear();
                foreach (CriterionLayerPlanItem item in _planItems)
                {
                    int rowIdx = this.dgvCreate.Rows.Add(
                        item.DefaultSelected,
                        item.Criterion.Code,
                        item.Criterion.Name,
                        item.Criterion.SourceLayer,
                        item.ActionDisplay,
                        item.ParamDisplay,
                        item.InitialStatus,
                        item.OutputRasterName);

                    DataGridViewRow row = this.dgvCreate.Rows[rowIdx];
                    row.Tag = item;

                    if (item.HasSourceError)
                    {
                        row.Cells[this.dgvCreate_Create.Index].ReadOnly = true;
                        row.DefaultCellStyle.BackColor = Color.FromArgb(255, 232, 232);
                        row.Cells[this.dgvCreate_Status.Index].Style.ForeColor = Color.DarkRed;
                    }
                    else if (item.NeedsReprojection)
                    {
                        row.DefaultCellStyle.BackColor = Color.FromArgb(255, 250, 224);
                        row.Cells[this.dgvCreate_Status.Index].Style.ForeColor = Color.FromArgb(145, 90, 0);
                    }
                    else if (item.AlreadyExists)
                    {
                        row.Cells[this.dgvCreate_Status.Index].Style.ForeColor = Color.FromArgb(20, 110, 40);
                    }
                }
            }
            finally
            {
                _isPopulating = false;
            }

            this.btnRun.Enabled = weightsReady && _planItems.Any(p => !p.HasSourceError);
            this.btnAll.Enabled = _planItems.Any(p => !p.HasSourceError);
            this.btnStop.Enabled = false;
            UpdateSelectAllCaption();
        }

        private void ToggleSelectAll()
        {
            if (_isRunning) return;

            bool anyUnchecked = false;
            foreach (DataGridViewRow row in this.dgvCreate.Rows)
            {
                var item = row.Tag as CriterionLayerPlanItem;
                if (item == null || item.HasSourceError) continue;
                bool isChecked = Convert.ToBoolean(row.Cells[this.dgvCreate_Create.Index].Value ?? false);
                if (!isChecked)
                {
                    anyUnchecked = true;
                    break;
                }
            }

            _isPopulating = true;
            try
            {
                foreach (DataGridViewRow row in this.dgvCreate.Rows)
                {
                    var item = row.Tag as CriterionLayerPlanItem;
                    if (item == null || item.HasSourceError) continue;
                    row.Cells[this.dgvCreate_Create.Index].Value = anyUnchecked;
                }
            }
            finally
            {
                _isPopulating = false;
            }

            UpdateSelectAllCaption();
        }

        private void UpdateSelectAllCaption()
        {
            int selectable = 0;
            int checkedCount = 0;
            foreach (DataGridViewRow row in this.dgvCreate.Rows)
            {
                var item = row.Tag as CriterionLayerPlanItem;
                if (item == null || item.HasSourceError) continue;
                selectable++;
                if (Convert.ToBoolean(row.Cells[this.dgvCreate_Create.Index].Value ?? false))
                {
                    checkedCount++;
                }
            }

            this.btnAll.Text = (selectable > 0 && checkedCount == selectable)
                ? "Bỏ chọn hết"
                : "Chọn tất cả";
        }

        private void RunSelectedCriteria()
        {
            if (_isRunning || _session == null) return;

            Scenario scenario = _session.CurrentScenario;
            string weightReason;
            if (!SuitabilityMapService.AreWeightsReady(scenario, out weightReason))
            {
                MessageHelper.Warn(this, weightReason, "Chưa đủ điều kiện chạy UC13");
                return;
            }

            if (!LicenseInitializer.SpatialAnalystCheckedOut)
            {
                MessageHelper.Error(
                    this,
                    "Giấy phép ArcGIS Spatial Analyst chưa được kích hoạt (NT-01).\nKhông thể chạy công cụ khoảng cách Euclide hoặc độ dốc.",
                    "Thiếu giấy phép Spatial Analyst");
                return;
            }

            var selectedRows = new List<DataGridViewRow>();
            foreach (DataGridViewRow row in this.dgvCreate.Rows)
            {
                var item = row.Tag as CriterionLayerPlanItem;
                if (item == null) continue;
                if (Convert.ToBoolean(row.Cells[this.dgvCreate_Create.Index].Value ?? false))
                {
                    selectedRows.Add(row);
                }
            }

            if (selectedRows.Count == 0)
            {
                MessageHelper.Warn(this, "Vui lòng chọn ít nhất một tiêu chí cần tạo lớp raster.", "Chưa chọn tiêu chí");
                return;
            }

            AnalysisEnvironment env = scenario.Environment ?? AnalysisEnvironment.CreateDefault();
            _resolvedGdbPath = WorkspaceHelper.ResolveOutputGdbPath(env);

            // Kiểm tra môi trường phân tích trước khi chạy (bước 2 UC13.1)
            string envError;
            if (string.IsNullOrWhiteSpace(env.ExtentLayer) ||
                !AnalysisSession.IsLayerOnMap(_session.Map, env.ExtentLayer))
            {
                MessageHelper.Error(
                    this,
                    string.Format("Lớp phạm vi (Extent) '{0}' chưa có trên bản đồ.\nVui lòng kiểm tra lại ở Môi trường phân tích (UC11.2).", env.ExtentLayer),
                    "Lỗi môi trường phân tích");
                return;
            }

            if (env.CellSizeMeters <= 0)
            {
                MessageHelper.Error(
                    this,
                    "Kích thước ô lưới phải lớn hơn 0 (m). Vui lòng thiết lập lại ở Môi trường phân tích (UC11.2).",
                    "Lỗi môi trường phân tích");
                return;
            }

            _isRunning = true;
            _cancelRequested = false;
            SetRunningUiState(true);
            this.rtbLog.Clear();
            this.prgCreate.Minimum = 0;
            this.prgCreate.Maximum = selectedRows.Count;
            this.prgCreate.Value = 0;

            int okCount = 0;
            int reusedCount = 0;
            var skippedErrors = new List<string>();
            var warnings = new List<string>();
            var cachedOutputs = new Dictionary<string, CriterionLayerRunResult>(StringComparer.OrdinalIgnoreCase);

            try
            {
                AppendLog("Bắt đầu tạo lớp tiêu chí (UC13.1) – kịch bản " + scenario.DisplayTitle, Color.FromArgb(31, 78, 121));

                string gdbError;
                if (!GeoprocessorHelper.EnsureFileGdbExists(_resolvedGdbPath, out gdbError))
                {
                    AppendLog("LỖI GDB kết quả: " + gdbError, Color.DarkRed);
                    MessageHelper.Error(this, gdbError, "Không thể tạo geodatabase kết quả");
                    return;
                }

                AppendLog("GDB kết quả: " + _resolvedGdbPath, Color.FromArgb(80, 80, 80));

                Geoprocessor gp = GeoprocessorHelper.CreateGeoprocessor(_resolvedGdbPath);
                ISpatialReference targetSr;
                if (!GeoprocessorHelper.ApplyEnvironment(gp, env, _session.Map, _resolvedGdbPath, out targetSr, out envError))
                {
                    AppendLog("LỖI môi trường phân tích: " + envError, Color.DarkRed);
                    MessageHelper.Error(this, envError, "Lỗi môi trường phân tích");
                    return;
                }
                if (!string.IsNullOrEmpty(envError))
                {
                    AppendLog("CẢNH BÁO môi trường: " + envError, Color.FromArgb(145, 90, 0));
                    warnings.Add(envError);
                }
                AppendLog("Kiểm tra môi trường phân tích … OK", Color.FromArgb(20, 110, 40));
                Application.DoEvents();

                for (int i = 0; i < selectedRows.Count; i++)
                {
                    if (_cancelRequested)
                    {
                        for (int k = i; k < selectedRows.Count; k++)
                        {
                            SetRowStatus(selectedRows[k], "Đã hủy", Color.FromArgb(120, 120, 120), Color.White);
                        }
                        AppendLog("Đã dừng quá trình theo yêu cầu người dùng.", Color.FromArgb(145, 90, 0));
                        break;
                    }

                    DataGridViewRow row = selectedRows[i];
                    var item = (CriterionLayerPlanItem)row.Tag;
                    SetRowStatus(row, "Đang chạy…", Color.FromArgb(31, 78, 121), Color.FromArgb(232, 242, 252));
                    row.Cells[this.dgvCreate_Result.Index].Value = item.OutputRasterName;
                    this.dgvCreate.FirstDisplayedScrollingRowIndex = Math.Max(0, row.Index - 2);
                    AppendLog(string.Format("{0} ({1}) … đang chạy", item.Criterion.Code, item.OutputRasterName), Color.FromArgb(31, 78, 121));
                    Application.DoEvents();

                    CriterionLayerRunResult res;
                    string cacheKey = item.Action + "|" + item.OutputRasterName;
                    CriterionLayerRunResult cached;
                    if (item.Action != CriterionLayerAction.UseDirectRaster &&
                        !string.IsNullOrWhiteSpace(item.OutputRasterName) &&
                        item.OutputRasterName != "—" &&
                        cachedOutputs.TryGetValue(cacheKey, out cached) &&
                        cached.Success)
                    {
                        item.Criterion.RasterLayerName = cached.OutputRasterName;
                        item.Criterion.RasterLayerPath = cached.OutputRasterPath;
                        res = new CriterionLayerRunResult
                        {
                            PlanItem = item,
                            Success = true,
                            ReusedExisting = true,
                            OutputRasterName = cached.OutputRasterName,
                            OutputRasterPath = cached.OutputRasterPath,
                            Message = "Dùng chung lớp đã tạo trong phiên chạy này.",
                            ElapsedSeconds = 0.0
                        };
                    }
                    else
                    {
                        res = SuitabilityMapService.ExecuteCriterionLayer(
                            item,
                            scenario,
                            _session.Map,
                            _resolvedGdbPath,
                            gp,
                            targetSr);
                        if (res.Success && !res.ReusedExisting)
                        {
                            cachedOutputs[cacheKey] = res;
                        }
                    }

                    if (!string.IsNullOrEmpty(res.WarningMessage))
                    {
                        warnings.Add(item.Criterion.Code + ": " + res.WarningMessage);
                        AppendLog("CẢNH BÁO " + item.Criterion.Code + ": " + res.WarningMessage, Color.FromArgb(145, 90, 0));
                    }

                    if (res.Success)
                    {
                        if (res.ReusedExisting)
                        {
                            reusedCount++;
                            string statusLabel = item.Action == CriterionLayerAction.UseDirectRaster
                                ? "Sẵn có (dùng trực tiếp)"
                                : "Hoàn tất (dùng chung)";
                            SetRowStatus(row, statusLabel, Color.FromArgb(20, 110, 40), Color.FromArgb(236, 249, 238));
                            AppendLog(
                                string.Format("{0} ({1}) … dùng sẵn có", item.Criterion.Code, res.OutputRasterName),
                                Color.FromArgb(20, 110, 40));
                        }
                        else
                        {
                            okCount++;
                            string statusLabel = res.ReprojectedCrs ? "Hoàn tất (đã chiếu lại CRS)" : "Hoàn tất";
                            SetRowStatus(row, statusLabel, Color.FromArgb(20, 110, 40), Color.FromArgb(236, 249, 238));
                            AppendLog(
                                string.Format(ViCulture, "{0} ({1}) … hoàn tất ({2:0.0} s)", item.Criterion.Code, res.OutputRasterName, res.ElapsedSeconds),
                                Color.FromArgb(20, 110, 40));
                        }
                        row.Cells[this.dgvCreate_Result.Index].Value = res.OutputRasterName;
                    }
                    else
                    {
                        string skipText = "Lỗi – bỏ qua";
                        SetRowStatus(row, skipText, Color.DarkRed, Color.FromArgb(255, 232, 232));
                        row.Cells[this.dgvCreate_Result.Index].Value = "—";
                        skippedErrors.Add(item.Criterion.Code + ": " + res.Message);
                        AppendLog("LỖI " + item.Criterion.Code + ": " + res.Message, Color.DarkRed);
                    }

                    this.prgCreate.Value = i + 1;
                    Application.DoEvents();
                }

                // Làm mới bản đồ chính & thông báo kịch bản đã cập nhật
                if (okCount > 0 && _refreshMapCallback != null)
                {
                    _refreshMapCallback();
                }
                _session.NotifyScenarioModified();

                if (skippedErrors.Count > 0)
                {
                    AppendLog("Danh sách tiêu chí bỏ qua:", Color.DarkRed);
                    foreach (string err in skippedErrors)
                    {
                        AppendLog("  • " + err, Color.DarkRed);
                    }
                }

                string summary = string.Format(
                    "Đã hoàn tất tạo lớp tiêu chí (UC13.1).\n• Tạo mới: {0}\n• Dùng sẵn có/dùng chung: {1}\n• Bỏ qua (lỗi): {2}\n• Cảnh báo CRS/khác: {3}\n\nLưu tại: {4}",
                    okCount,
                    reusedCount,
                    skippedErrors.Count,
                    warnings.Count,
                    _resolvedGdbPath);

                if (skippedErrors.Count > 0)
                {
                    summary += "\n\nCác tiêu chí bị bỏ qua:\n• " + string.Join("\n• ", skippedErrors);
                    MessageHelper.Warn(this, summary, "Hoàn tất (có tiêu chí bỏ qua)");
                }
                else if (_cancelRequested)
                {
                    MessageHelper.Info(this, "Đã dừng quá trình theo yêu cầu.\n\n" + summary, "Đã dừng");
                }
                else
                {
                    MessageHelper.Info(this, summary, "Tạo lớp tiêu chí hoàn tất");
                }
            }
            catch (Exception ex)
            {
                AppendLog("LỖI KHÔNG MONG MUỐN: " + ex.Message, Color.DarkRed);
                MessageHelper.Error(this, "Có lỗi xảy ra khi tạo lớp tiêu chí:\n" + ex.Message, "Lỗi UC13.1");
            }
            finally
            {
                _isRunning = false;
                _cancelRequested = false;
                SetRunningUiState(false);
                UpdateSelectAllCaption();
            }
        }

        private void SetRunningUiState(bool running)
        {
            this.btnRun.Enabled = !running;
            this.btnAll.Enabled = !running;
            this.btnStop.Enabled = running;
            this.dgvCreate.Enabled = !running;

            Form parent = this.FindForm();
            var suitForm = parent as FrmSuitabilityMap;
            if (suitForm != null)
            {
                suitForm.SetBusyState(running);
            }
        }

        private void SetRowStatus(DataGridViewRow row, string text, Color foreColor, Color backColor)
        {
            if (row == null) return;
            row.Cells[this.dgvCreate_Status.Index].Value = text;
            row.Cells[this.dgvCreate_Status.Index].Style.ForeColor = foreColor;
            row.DefaultCellStyle.BackColor = backColor;
        }

        private void AppendLog(string message, Color color)
        {
            string line = string.Format("[{0:HH:mm:ss}] {1}{2}", DateTime.Now, message, Environment.NewLine);
            this.rtbLog.SelectionStart = this.rtbLog.TextLength;
            this.rtbLog.SelectionLength = 0;
            this.rtbLog.SelectionColor = color;
            this.rtbLog.AppendText(line);
            this.rtbLog.SelectionColor = this.rtbLog.ForeColor;
            this.rtbLog.ScrollToCaret();
        }
    }
}
