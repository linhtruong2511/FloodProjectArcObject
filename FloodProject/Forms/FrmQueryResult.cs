using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using ESRI.ArcGIS.Carto;
using ESRI.ArcGIS.Controls;
using FloodProject.Services;
using FloodProject.Utils;

namespace FloodProject.Forms
{
    /// <summary>
    /// Cửa sổ hiển thị bảng kết quả truy vấn (thuộc tính / không gian / kết hợp),
    /// hỗ trợ phân trang cho kết quả lớn, phóng tới tất cả hoặc từng đối tượng khi nhấp đúp.
    /// </summary>
    public partial class FrmQueryResult : Form
    {
        private const int PageSize = 500;

        private readonly IFeatureLayer _featureLayer;
        private readonly AxMapControl _mapControl;
        private readonly ToolTip _toolTip = new ToolTip();

        private AttributeTableMetadata _metadata;
        private List<int> _resultOids = new List<int>();
        private string _queryDescription = string.Empty;
        private int _currentPageIndex;
        private int _totalPages = 1;

        private Button _btnPrevPage;
        private Button _btnNextPage;
        private Label _lblPageInfo;

        public FrmQueryResult()
        {
            InitializeComponent();
        }

        public FrmQueryResult(
            IFeatureLayer featureLayer,
            AxMapControl mapControl,
            IList<int> resultOids,
            string queryDescription)
            : this()
        {
            _featureLayer = featureLayer;
            _mapControl = mapControl;

            InitializeControls();
            WireEvents();
            LoadResults(featureLayer, resultOids, queryDescription);
        }

        public IFeatureLayer FeatureLayer
        {
            get { return _featureLayer; }
        }

        /// <summary>Cập nhật dữ liệu kết quả mới mà không cần đóng/mở lại cửa sổ.</summary>
        public void LoadResults(
            IFeatureLayer featureLayer,
            IList<int> resultOids,
            string queryDescription)
        {
            _resultOids = resultOids != null ? new List<int>(resultOids) : new List<int>();
            _queryDescription = queryDescription ?? string.Empty;
            _currentPageIndex = 0;

            this.dgvResult.DataSource = null;
            this.dgvResult.Columns.Clear();
            _metadata = null;

            if (!AttributeTableService.IsValidLayer(featureLayer))
            {
                this.lblTitle.Text = AttributeTableService.InvalidLayerError;
                this.btnZoomTo.Enabled = false;
                this.btnExport.Enabled = false;
                UpdatePagingControls();
                return;
            }

            string errorMessage;
            if (!AttributeTableService.TryGetMetadata(featureLayer, out _metadata, out errorMessage))
            {
                this.lblTitle.Text = errorMessage ?? "Không thể đọc cấu trúc lớp.";
                this.btnZoomTo.Enabled = false;
                this.btnExport.Enabled = false;
                UpdatePagingControls();
                return;
            }

            this.Text = "Kết quả truy vấn – " + _metadata.LayerName;
            _totalPages = Math.Max(1, (int)Math.Ceiling(_resultOids.Count / (double)PageSize));

            UpdateTitleLabel();
            this.btnZoomTo.Enabled = _resultOids.Count > 0 && _mapControl != null;
            this.btnExport.Enabled = _resultOids.Count > 0;

            if (_resultOids.Count == 0)
            {
                UpdatePagingControls();
                return;
            }

            LoadCurrentPage();
        }

        private void InitializeControls()
        {
            this.FormClosed += (s, e) => _toolTip.Dispose();

            this.dgvResult.Rows.Clear();
            this.dgvResult.Columns.Clear();
            this.dgvResult.AutoGenerateColumns = true;
            this.dgvResult.VirtualMode = false;

            this.btnExport.Enabled = false;
            _toolTip.SetToolTip(this.btnExport, "Xuất kết quả truy vấn ra CSV (UTF-8) / Excel (.xlsx)");
            _toolTip.SetToolTip(this.btnZoomTo, "Phóng tới và nhấp nháy tất cả đối tượng trong kết quả");
            _toolTip.SetToolTip(this.dgvResult, "Nhấp đúp vào một dòng để phóng tới đối tượng tương ứng trên bản đồ");

            // Thêm cụm phân trang gọn trong vùng nút bên trái (ẩn khi chỉ có 1 trang).
            _btnPrevPage = new Button
            {
                Size = new Size(34, 28),
                Text = "<",
                UseVisualStyleBackColor = true,
                Visible = false
            };
            _lblPageInfo = new Label
            {
                AutoSize = true,
                TextAlign = ContentAlignment.MiddleCenter,
                Margin = new Padding(4, 7, 4, 0),
                Visible = false
            };
            _btnNextPage = new Button
            {
                Size = new Size(34, 28),
                Text = ">",
                UseVisualStyleBackColor = true,
                Visible = false
            };

            this.pnlBtnL.Size = new Size(520, 27);
            this.pnlBtnL.Controls.Add(_btnPrevPage);
            this.pnlBtnL.Controls.Add(_lblPageInfo);
            this.pnlBtnL.Controls.Add(_btnNextPage);
        }

        private void WireEvents()
        {
            this.btnZoomTo.Click += (s, e) => ZoomToAllResults();
            this.btnExport.Click += (s, e) => ExportResults();
            this.btnClose.Click += (s, e) => this.Close();
            this.dgvResult.CellDoubleClick += DgvResult_CellDoubleClick;
            this.dgvResult.KeyDown += DgvResult_KeyDown;
            this._btnPrevPage.Click += (s, e) => ChangePage(_currentPageIndex - 1);
            this._btnNextPage.Click += (s, e) => ChangePage(_currentPageIndex + 1);
        }

        private void LoadCurrentPage()
        {
            if (_featureLayer == null || _metadata == null) return;

            Cursor prev = this.Cursor;
            this.Cursor = Cursors.WaitCursor;
            try
            {
                DataTable pageTable;
                string errorMessage;
                if (!AttributeTableService.LoadPage(
                        _featureLayer.FeatureClass,
                        _metadata,
                        _resultOids,
                        _currentPageIndex,
                        PageSize,
                        false,
                        out pageTable,
                        out errorMessage))
                {
                    MessageHelper.Error(this, errorMessage, "Kết quả truy vấn");
                    return;
                }

                this.dgvResult.AutoSizeColumnsMode = _metadata.Fields.Count > 8
                    ? DataGridViewAutoSizeColumnsMode.DisplayedCells
                    : DataGridViewAutoSizeColumnsMode.Fill;

                this.dgvResult.DataSource = pageTable;

                for (int i = 0; i < _metadata.Fields.Count && i < this.dgvResult.Columns.Count; i++)
                {
                    AttributeFieldInfo info = _metadata.Fields[i];
                    DataGridViewColumn col = this.dgvResult.Columns[i];
                    col.HeaderText = info.Name;
                    col.ToolTipText = info.DisplayName + " (" + info.TypeLabel + ")";
                    if (info.IsNumeric || info.IsOid)
                    {
                        col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    }
                }

                UpdatePagingControls();
            }
            finally
            {
                this.Cursor = prev;
            }
        }

        private void ChangePage(int targetPage)
        {
            if (targetPage < 0 || targetPage >= _totalPages || targetPage == _currentPageIndex)
            {
                return;
            }

            _currentPageIndex = targetPage;
            LoadCurrentPage();
        }

        private void UpdateTitleLabel()
        {
            if (_metadata == null) return;

            var vi = CultureInfo.GetCultureInfo("vi-VN");
            string descPart = string.IsNullOrWhiteSpace(_queryDescription)
                ? string.Empty
                : " (" + _queryDescription + ")";

            this.lblTitle.Text = string.Format(
                vi,
                "Kết quả truy vấn: {0:N0} đối tượng trong lớp {1}{2}",
                _resultOids.Count,
                _metadata.LayerName,
                descPart);
        }

        private void UpdatePagingControls()
        {
            bool showPaging = _totalPages > 1;
            _btnPrevPage.Visible = showPaging;
            _lblPageInfo.Visible = showPaging;
            _btnNextPage.Visible = showPaging;

            if (showPaging)
            {
                _lblPageInfo.Text = string.Format("Trang {0} / {1}", _currentPageIndex + 1, _totalPages);
                _btnPrevPage.Enabled = _currentPageIndex > 0;
                _btnNextPage.Enabled = _currentPageIndex < _totalPages - 1;
            }
        }

        private void ExportResults()
        {
            if (_featureLayer == null || _resultOids.Count == 0)
            {
                MessageHelper.Info(this, "Không có kết quả truy vấn để xuất.", "Xuất kết quả");
                return;
            }

            TableExportSource source = TableExportSource.FromQueryResult(
                _featureLayer,
                _resultOids,
                _queryDescription);
            FrmExportTable.ShowExportDialog(this, source);
        }

        private void ZoomToAllResults()
        {
            if (_featureLayer == null || _mapControl == null || _resultOids.Count == 0)
            {
                return;
            }

            bool ok = AttributeTableService.ZoomAndFlashOids(
                _featureLayer,
                _resultOids,
                _mapControl,
                flash: _resultOids.Count <= AttributeTableService.MaxFlashFeatures);

            if (!ok)
            {
                MessageHelper.Warn(this, "Không thể phóng tới các đối tượng kết quả.", "Kết quả truy vấn");
            }
        }

        private void ZoomToRow(int rowIndex)
        {
            if (_metadata == null || !_metadata.HasOid || _mapControl == null || _featureLayer == null) return;
            if (rowIndex < 0 || rowIndex >= this.dgvResult.Rows.Count) return;

            DataGridViewRow row = this.dgvResult.Rows[rowIndex];
            if (!this.dgvResult.Columns.Contains(_metadata.OidFieldName)) return;

            object rawOid = row.Cells[_metadata.OidFieldName].Value;
            if (rawOid == null || rawOid == DBNull.Value) return;

            int oid;
            if (!int.TryParse(Convert.ToString(rawOid, CultureInfo.InvariantCulture), out oid)) return;

            AttributeTableService.ZoomAndFlashOids(_featureLayer, new[] { oid }, _mapControl, flash: true);
        }

        private void DgvResult_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            ZoomToRow(e.RowIndex);
        }

        private void DgvResult_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && this.dgvResult.CurrentRow != null)
            {
                e.Handled = true;
                ZoomToRow(this.dgvResult.CurrentRow.Index);
            }
        }
    }
}
