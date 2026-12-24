namespace FloodProject.Forms
{
    partial class FrmAttributeTable
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.toolTable = new System.Windows.Forms.ToolStrip();
            this.tbSelectAll = new System.Windows.Forms.ToolStripButton();
            this.tbClearSelection = new System.Windows.Forms.ToolStripButton();
            this.tbZoomIn = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.tbAddField = new System.Windows.Forms.ToolStripButton();
            this.tbDeleteField = new System.Windows.Forms.ToolStripButton();
            this.tbCalcGeometry = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.tbEditForm = new System.Windows.Forms.ToolStripButton();
            this.tbSave = new System.Windows.Forms.ToolStripButton();
            this.tbCancel = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.tbExport = new System.Windows.Forms.ToolStripButton();
            this.statusTable = new System.Windows.Forms.StatusStrip();
            this.slRecordCount = new System.Windows.Forms.ToolStripStatusLabel();
            this.slSelected = new System.Windows.Forms.ToolStripStatusLabel();
            this.slStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.pnlPaging = new System.Windows.Forms.Panel();
            this.flwPage = new System.Windows.Forms.FlowLayoutPanel();
            this.btnFirst = new System.Windows.Forms.Button();
            this.btnPrev = new System.Windows.Forms.Button();
            this.lblPage = new System.Windows.Forms.Label();
            this.numPage = new System.Windows.Forms.NumericUpDown();
            this.lblTotal = new System.Windows.Forms.Label();
            this.btnNext = new System.Windows.Forms.Button();
            this.btnLast = new System.Windows.Forms.Button();
            this.lblPageSize = new System.Windows.Forms.Label();
            this.cboPageSize = new System.Windows.Forms.ComboBox();
            this.pnlFilter = new System.Windows.Forms.Panel();
            this.flwFilter = new System.Windows.Forms.FlowLayoutPanel();
            this.lblLayer = new System.Windows.Forms.Label();
            this.chkSelectedOnly = new System.Windows.Forms.CheckBox();
            this.dgvTable = new System.Windows.Forms.DataGridView();
            this.dgvBang_OBJECTID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvTable_CommuneCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvTable_CommuneName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvTable_LandUse = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.dgvTable_Households = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvTable_Area_ha = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvTable_AvgDepth_m = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.toolTable.SuspendLayout();
            this.statusTable.SuspendLayout();
            this.pnlPaging.SuspendLayout();
            this.flwPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPage)).BeginInit();
            this.pnlFilter.SuspendLayout();
            this.flwFilter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTable)).BeginInit();
            this.SuspendLayout();
            // 
            // toolTable
            // 
            this.toolTable.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.toolTable.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.toolTable.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tbSelectAll,
            this.tbClearSelection,
            this.tbZoomIn,
            this.toolStripSeparator1,
            this.tbAddField,
            this.tbDeleteField,
            this.tbCalcGeometry,
            this.toolStripSeparator2,
            this.tbEditForm,
            this.tbSave,
            this.tbCancel,
            this.toolStripSeparator3,
            this.tbExport});
            this.toolTable.Location = new System.Drawing.Point(0, 0);
            this.toolTable.Name = "toolTable";
            this.toolTable.Size = new System.Drawing.Size(1000, 25);
            this.toolTable.TabIndex = 6;
            this.toolTable.Text = "toolTable";
            // 
            // tbSelectAll
            // 
            this.tbSelectAll.Name = "tbSelectAll";
            this.tbSelectAll.Size = new System.Drawing.Size(72, 22);
            this.tbSelectAll.Text = "Chọn tất cả";
            this.tbSelectAll.ToolTipText = "Chọn toàn bộ bản ghi";
            // 
            // tbClearSelection
            // 
            this.tbClearSelection.Name = "tbClearSelection";
            this.tbClearSelection.Size = new System.Drawing.Size(55, 22);
            this.tbClearSelection.Text = "Bỏ chọn";
            this.tbClearSelection.ToolTipText = "Bỏ chọn tất cả";
            // 
            // tbZoomIn
            // 
            this.tbZoomIn.Name = "tbZoomIn";
            this.tbZoomIn.Size = new System.Drawing.Size(63, 22);
            this.tbZoomIn.Text = "Phóng tới";
            this.tbZoomIn.ToolTipText = "Phóng tới các đối tượng đang chọn";
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 25);
            // 
            // tbAddField
            // 
            this.tbAddField.Name = "tbAddField";
            this.tbAddField.Size = new System.Drawing.Size(81, 22);
            this.tbAddField.Text = "Thêm trường";
            this.tbAddField.ToolTipText = "Thêm trường thuộc tính mới";
            // 
            // tbDeleteField
            // 
            this.tbDeleteField.Name = "tbDeleteField";
            this.tbDeleteField.Size = new System.Drawing.Size(70, 22);
            this.tbDeleteField.Text = "Xóa trường";
            this.tbDeleteField.ToolTipText = "Xóa trường đang chọn";
            // 
            // tbCalcGeometry
            // 
            this.tbCalcGeometry.Name = "tbCalcGeometry";
            this.tbCalcGeometry.Size = new System.Drawing.Size(85, 22);
            this.tbCalcGeometry.Text = "Tính hình học";
            this.tbCalcGeometry.ToolTipText = "Tự động tính diện tích (m², ha) / chiều dài (m) từ hình học";
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(6, 25);
            // 
            // tbEditForm
            // 
            this.tbEditForm.Name = "tbEditForm";
            this.tbEditForm.Size = new System.Drawing.Size(61, 22);
            this.tbEditForm.Text = "Sửa Form";
            this.tbEditForm.ToolTipText = "Sửa thuộc tính đối tượng đang chọn trên Form";
            // 
            // tbSave
            // 
            this.tbSave.Name = "tbSave";
            this.tbSave.Size = new System.Drawing.Size(31, 22);
            this.tbSave.Text = "Lưu";
            this.tbSave.ToolTipText = "Ghi thay đổi vào dữ liệu";
            // 
            // tbCancel
            // 
            this.tbCancel.Name = "tbCancel";
            this.tbCancel.Size = new System.Drawing.Size(33, 22);
            this.tbCancel.Text = "Hủy";
            this.tbCancel.ToolTipText = "Khôi phục giá trị cũ";
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(6, 25);
            // 
            // tbExport
            // 
            this.tbExport.Name = "tbExport";
            this.tbExport.Size = new System.Drawing.Size(90, 22);
            this.tbExport.Text = "Xuất bảng (KK)";
            this.tbExport.ToolTipText = "Xuất bảng ra CSV / Excel";
            // 
            // statusTable
            // 
            this.statusTable.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusTable.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.slRecordCount,
            this.slSelected,
            this.slStatus});
            this.statusTable.Location = new System.Drawing.Point(0, 598);
            this.statusTable.Name = "statusTable";
            this.statusTable.Size = new System.Drawing.Size(1000, 22);
            this.statusTable.TabIndex = 5;
            this.statusTable.Text = "statusTable";
            // 
            // slRecordCount
            // 
            this.slRecordCount.Name = "slRecordCount";
            this.slRecordCount.Size = new System.Drawing.Size(735, 17);
            this.slRecordCount.Spring = true;
            this.slRecordCount.Text = "Hiển thị 1–1.000 / 12.458 bản ghi";
            // 
            // slSelected
            // 
            this.slSelected.AutoSize = false;
            this.slSelected.BorderSides = ((System.Windows.Forms.ToolStripStatusLabelBorderSides)((System.Windows.Forms.ToolStripStatusLabelBorderSides.Left | System.Windows.Forms.ToolStripStatusLabelBorderSides.Right)));
            this.slSelected.BorderStyle = System.Windows.Forms.Border3DStyle.Etched;
            this.slSelected.Name = "slSelected";
            this.slSelected.Size = new System.Drawing.Size(110, 17);
            this.slSelected.Text = "3 đã chọn";
            // 
            // slStatus
            // 
            this.slStatus.AutoSize = false;
            this.slStatus.BorderSides = ((System.Windows.Forms.ToolStripStatusLabelBorderSides)((System.Windows.Forms.ToolStripStatusLabelBorderSides.Left | System.Windows.Forms.ToolStripStatusLabelBorderSides.Right)));
            this.slStatus.BorderStyle = System.Windows.Forms.Border3DStyle.Etched;
            this.slStatus.Name = "slStatus";
            this.slStatus.Size = new System.Drawing.Size(140, 17);
            this.slStatus.Text = "Chưa có thay đổi";
            // 
            // pnlPaging
            // 
            this.pnlPaging.Controls.Add(this.flwPage);
            this.pnlPaging.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlPaging.Location = new System.Drawing.Point(0, 562);
            this.pnlPaging.Name = "pnlPaging";
            this.pnlPaging.Size = new System.Drawing.Size(1000, 36);
            this.pnlPaging.TabIndex = 2;
            // 
            // flwPage
            // 
            this.flwPage.Controls.Add(this.btnFirst);
            this.flwPage.Controls.Add(this.btnPrev);
            this.flwPage.Controls.Add(this.lblPage);
            this.flwPage.Controls.Add(this.numPage);
            this.flwPage.Controls.Add(this.lblTotal);
            this.flwPage.Controls.Add(this.btnNext);
            this.flwPage.Controls.Add(this.btnLast);
            this.flwPage.Controls.Add(this.lblPageSize);
            this.flwPage.Controls.Add(this.cboPageSize);
            this.flwPage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flwPage.Location = new System.Drawing.Point(0, 0);
            this.flwPage.Name = "flwPage";
            this.flwPage.Padding = new System.Windows.Forms.Padding(8, 3, 0, 0);
            this.flwPage.Size = new System.Drawing.Size(1000, 36);
            this.flwPage.TabIndex = 0;
            this.flwPage.WrapContents = false;
            // 
            // btnFirst
            // 
            this.btnFirst.Location = new System.Drawing.Point(11, 6);
            this.btnFirst.Name = "btnFirst";
            this.btnFirst.Size = new System.Drawing.Size(40, 26);
            this.btnFirst.TabIndex = 0;
            this.btnFirst.Text = "◀◀";
            this.btnFirst.UseVisualStyleBackColor = true;
            // 
            // btnPrev
            // 
            this.btnPrev.Location = new System.Drawing.Point(57, 6);
            this.btnPrev.Name = "btnPrev";
            this.btnPrev.Size = new System.Drawing.Size(40, 26);
            this.btnPrev.TabIndex = 1;
            this.btnPrev.Text = "◀";
            this.btnPrev.UseVisualStyleBackColor = true;
            // 
            // lblPage
            // 
            this.lblPage.AutoSize = true;
            this.lblPage.Location = new System.Drawing.Point(106, 10);
            this.lblPage.Margin = new System.Windows.Forms.Padding(6, 7, 0, 0);
            this.lblPage.Name = "lblPage";
            this.lblPage.Size = new System.Drawing.Size(37, 15);
            this.lblPage.TabIndex = 2;
            this.lblPage.Text = "Trang";
            // 
            // numPage
            // 
            this.numPage.Location = new System.Drawing.Point(146, 6);
            this.numPage.Maximum = new decimal(new int[] {
            13,
            0,
            0,
            0});
            this.numPage.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numPage.Name = "numPage";
            this.numPage.Size = new System.Drawing.Size(60, 23);
            this.numPage.TabIndex = 3;
            this.numPage.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numPage.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.Location = new System.Drawing.Point(209, 10);
            this.lblTotal.Margin = new System.Windows.Forms.Padding(0, 7, 6, 0);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(27, 15);
            this.lblTotal.TabIndex = 4;
            this.lblTotal.Text = "/ 13";
            // 
            // btnNext
            // 
            this.btnNext.Location = new System.Drawing.Point(245, 6);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(40, 26);
            this.btnNext.TabIndex = 5;
            this.btnNext.Text = "▶";
            this.btnNext.UseVisualStyleBackColor = true;
            // 
            // btnLast
            // 
            this.btnLast.Location = new System.Drawing.Point(291, 6);
            this.btnLast.Name = "btnLast";
            this.btnLast.Size = new System.Drawing.Size(40, 26);
            this.btnLast.TabIndex = 6;
            this.btnLast.Text = "▶▶";
            this.btnLast.UseVisualStyleBackColor = true;
            // 
            // lblPageSize
            // 
            this.lblPageSize.AutoSize = true;
            this.lblPageSize.Location = new System.Drawing.Point(354, 10);
            this.lblPageSize.Margin = new System.Windows.Forms.Padding(20, 7, 0, 0);
            this.lblPageSize.Name = "lblPageSize";
            this.lblPageSize.Size = new System.Drawing.Size(102, 15);
            this.lblPageSize.TabIndex = 7;
            this.lblPageSize.Text = "Số bản ghi / trang";
            // 
            // cboPageSize
            // 
            this.cboPageSize.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPageSize.FormattingEnabled = true;
            this.cboPageSize.Items.AddRange(new object[] {
            "500",
            "1000",
            "5000"});
            this.cboPageSize.Location = new System.Drawing.Point(459, 6);
            this.cboPageSize.Name = "cboPageSize";
            this.cboPageSize.Size = new System.Drawing.Size(80, 23);
            this.cboPageSize.TabIndex = 8;
            // 
            // pnlFilter
            // 
            this.pnlFilter.Controls.Add(this.flwFilter);
            this.pnlFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFilter.Location = new System.Drawing.Point(0, 25);
            this.pnlFilter.Name = "pnlFilter";
            this.pnlFilter.Size = new System.Drawing.Size(1000, 34);
            this.pnlFilter.TabIndex = 3;
            // 
            // flwFilter
            // 
            this.flwFilter.Controls.Add(this.lblLayer);
            this.flwFilter.Controls.Add(this.chkSelectedOnly);
            this.flwFilter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flwFilter.Location = new System.Drawing.Point(0, 0);
            this.flwFilter.Name = "flwFilter";
            this.flwFilter.Padding = new System.Windows.Forms.Padding(8, 3, 0, 0);
            this.flwFilter.Size = new System.Drawing.Size(1000, 34);
            this.flwFilter.TabIndex = 0;
            this.flwFilter.WrapContents = false;
            // 
            // lblLayer
            // 
            this.lblLayer.AutoSize = true;
            this.lblLayer.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblLayer.Location = new System.Drawing.Point(11, 9);
            this.lblLayer.Margin = new System.Windows.Forms.Padding(3, 6, 20, 0);
            this.lblLayer.Name = "lblLayer";
            this.lblLayer.Size = new System.Drawing.Size(218, 15);
            this.lblLayer.TabIndex = 0;
            this.lblLayer.Text = "Lớp: DanCu (Polygon) – 12.458 bản ghi";
            // 
            // chkSelectedOnly
            // 
            this.chkSelectedOnly.AutoSize = true;
            this.chkSelectedOnly.Location = new System.Drawing.Point(252, 6);
            this.chkSelectedOnly.Name = "chkSelectedOnly";
            this.chkSelectedOnly.Size = new System.Drawing.Size(173, 19);
            this.chkSelectedOnly.TabIndex = 1;
            this.chkSelectedOnly.Text = "Chỉ hiện bản ghi đang chọn";
            this.chkSelectedOnly.UseVisualStyleBackColor = true;
            // 
            // dgvTable
            // 
            this.dgvTable.AllowUserToAddRows = false;
            this.dgvTable.AllowUserToDeleteRows = false;
            this.dgvTable.AllowUserToResizeRows = false;
            this.dgvTable.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTable.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvTable.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTable.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dgvBang_OBJECTID,
            this.dgvTable_CommuneCode,
            this.dgvTable_CommuneName,
            this.dgvTable_LandUse,
            this.dgvTable_Households,
            this.dgvTable_Area_ha,
            this.dgvTable_AvgDepth_m});
            this.dgvTable.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvTable.Location = new System.Drawing.Point(0, 59);
            this.dgvTable.Name = "dgvTable";
            this.dgvTable.RowHeadersVisible = false;
            this.dgvTable.RowTemplate.Height = 23;
            this.dgvTable.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTable.Size = new System.Drawing.Size(1000, 503);
            this.dgvTable.TabIndex = 4;
            // 
            // dgvBang_OBJECTID
            // 
            this.dgvBang_OBJECTID.FillWeight = 70F;
            this.dgvBang_OBJECTID.HeaderText = "OBJECTID";
            this.dgvBang_OBJECTID.Name = "dgvBang_OBJECTID";
            this.dgvBang_OBJECTID.ReadOnly = true;
            // 
            // dgvTable_CommuneCode
            // 
            this.dgvTable_CommuneCode.FillWeight = 80F;
            this.dgvTable_CommuneCode.HeaderText = "MaXa";
            this.dgvTable_CommuneCode.Name = "dgvTable_CommuneCode";
            // 
            // dgvTable_CommuneName
            // 
            this.dgvTable_CommuneName.FillWeight = 140F;
            this.dgvTable_CommuneName.HeaderText = "TenXa";
            this.dgvTable_CommuneName.Name = "dgvTable_CommuneName";
            // 
            // dgvTable_LandUse
            // 
            this.dgvTable_LandUse.FillWeight = 110F;
            this.dgvTable_LandUse.HeaderText = "LoaiDat";
            this.dgvTable_LandUse.Items.AddRange(new object[] {
            "Đất ở",
            "Đất nông nghiệp",
            "Đất rừng",
            "Mặt nước"});
            this.dgvTable_LandUse.Name = "dgvTable_LandUse";
            // 
            // dgvTable_Households
            // 
            this.dgvTable_Households.FillWeight = 70F;
            this.dgvTable_Households.HeaderText = "SoHo";
            this.dgvTable_Households.Name = "dgvTable_Households";
            // 
            // dgvTable_Area_ha
            // 
            this.dgvTable_Area_ha.FillWeight = 90F;
            this.dgvTable_Area_ha.HeaderText = "DienTich_ha";
            this.dgvTable_Area_ha.Name = "dgvTable_Area_ha";
            this.dgvTable_Area_ha.ReadOnly = true;
            // 
            // dgvTable_AvgDepth_m
            // 
            this.dgvTable_AvgDepth_m.FillWeight = 80F;
            this.dgvTable_AvgDepth_m.HeaderText = "DoSauTB_m";
            this.dgvTable_AvgDepth_m.Name = "dgvTable_AvgDepth_m";
            // 
            // FrmAttributeTable
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 620);
            this.Controls.Add(this.dgvTable);
            this.Controls.Add(this.pnlFilter);
            this.Controls.Add(this.pnlPaging);
            this.Controls.Add(this.statusTable);
            this.Controls.Add(this.toolTable);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimizeBox = false;
            this.Name = "FrmAttributeTable";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Bảng thuộc tính – DanCu";
            this.toolTable.ResumeLayout(false);
            this.toolTable.PerformLayout();
            this.statusTable.ResumeLayout(false);
            this.statusTable.PerformLayout();
            this.pnlPaging.ResumeLayout(false);
            this.flwPage.ResumeLayout(false);
            this.flwPage.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPage)).EndInit();
            this.pnlFilter.ResumeLayout(false);
            this.flwFilter.ResumeLayout(false);
            this.flwFilter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTable)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ToolStrip toolTable;
        private System.Windows.Forms.StatusStrip statusTable;
        private System.Windows.Forms.Panel pnlPaging;
        private System.Windows.Forms.FlowLayoutPanel flwPage;
        private System.Windows.Forms.Button btnFirst;
        private System.Windows.Forms.Button btnPrev;
        private System.Windows.Forms.Label lblPage;
        private System.Windows.Forms.NumericUpDown numPage;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Button btnNext;
        private System.Windows.Forms.Button btnLast;
        private System.Windows.Forms.Label lblPageSize;
        private System.Windows.Forms.ComboBox cboPageSize;
        private System.Windows.Forms.Panel pnlFilter;
        private System.Windows.Forms.FlowLayoutPanel flwFilter;
        private System.Windows.Forms.Label lblLayer;
        private System.Windows.Forms.CheckBox chkSelectedOnly;
        private System.Windows.Forms.DataGridView dgvTable;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvBang_OBJECTID;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTable_CommuneCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTable_CommuneName;
        private System.Windows.Forms.DataGridViewComboBoxColumn dgvTable_LandUse;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTable_Households;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTable_Area_ha;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTable_AvgDepth_m;
        private System.Windows.Forms.ToolStripButton tbSelectAll;
        private System.Windows.Forms.ToolStripButton tbClearSelection;
        private System.Windows.Forms.ToolStripButton tbZoomIn;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripButton tbAddField;
        private System.Windows.Forms.ToolStripButton tbDeleteField;
        private System.Windows.Forms.ToolStripButton tbCalcGeometry;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripButton tbEditForm;
        private System.Windows.Forms.ToolStripButton tbSave;
        private System.Windows.Forms.ToolStripButton tbCancel;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripButton tbExport;
        private System.Windows.Forms.ToolStripStatusLabel slRecordCount;
        private System.Windows.Forms.ToolStripStatusLabel slSelected;
        private System.Windows.Forms.ToolStripStatusLabel slStatus;
    }
}
