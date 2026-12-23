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
            this.statusTable = new System.Windows.Forms.StatusStrip();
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
            this.slRecordCount = new System.Windows.Forms.ToolStripStatusLabel();
            this.slSelected = new System.Windows.Forms.ToolStripStatusLabel();
            this.slStatus = new System.Windows.Forms.ToolStripStatusLabel();
            ((System.ComponentModel.ISupportInitialize)(this.numPage)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTable)).BeginInit();
            this.toolTable.SuspendLayout();
            this.statusTable.SuspendLayout();
            this.pnlPaging.SuspendLayout();
            this.flwPage.SuspendLayout();
            this.pnlFilter.SuspendLayout();
            this.flwFilter.SuspendLayout();
            this.SuspendLayout();
            // 
            // toolTable
            // 
            this.toolTable.Dock = System.Windows.Forms.DockStyle.Top;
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
            this.toolTable.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.toolTable.Size = new System.Drawing.Size(300, 25);
            this.toolTable.Text = "toolTable";
            // 
            // statusTable
            // 
            this.statusTable.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.statusTable.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusTable.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.slRecordCount,
            this.slSelected,
            this.slStatus});
            this.statusTable.Size = new System.Drawing.Size(300, 22);
            this.statusTable.Text = "statusTable";
            // 
            // pnlPaging
            // 
            this.pnlPaging.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlPaging.Size = new System.Drawing.Size(1000, 36);
            this.pnlPaging.TabIndex = 2;
            this.pnlPaging.Controls.Add(this.flwPage);
            // 
            // flwPage
            // 
            this.flwPage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flwPage.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
            this.flwPage.WrapContents = false;
            this.flwPage.Padding = new System.Windows.Forms.Padding(8, 3, 0, 0);
            this.flwPage.Size = new System.Drawing.Size(300, 27);
            this.flwPage.TabIndex = 0;
            this.flwPage.Controls.Add(this.btnFirst);
            this.flwPage.Controls.Add(this.btnPrev);
            this.flwPage.Controls.Add(this.lblPage);
            this.flwPage.Controls.Add(this.numPage);
            this.flwPage.Controls.Add(this.lblTotal);
            this.flwPage.Controls.Add(this.btnNext);
            this.flwPage.Controls.Add(this.btnLast);
            this.flwPage.Controls.Add(this.lblPageSize);
            this.flwPage.Controls.Add(this.cboPageSize);
            // 
            // btnFirst
            // 
            this.btnFirst.Size = new System.Drawing.Size(40, 26);
            this.btnFirst.Text = "◀◀";
            this.btnFirst.UseVisualStyleBackColor = true;
            this.btnFirst.TabIndex = 0;
            // 
            // btnPrev
            // 
            this.btnPrev.Size = new System.Drawing.Size(40, 26);
            this.btnPrev.Text = "◀";
            this.btnPrev.UseVisualStyleBackColor = true;
            this.btnPrev.TabIndex = 1;
            // 
            // lblPage
            // 
            this.lblPage.AutoSize = true;
            this.lblPage.Margin = new System.Windows.Forms.Padding(6, 7, 0, 0);
            this.lblPage.Size = new System.Drawing.Size(40, 15);
            this.lblPage.Text = "Trang";
            this.lblPage.TabIndex = 2;
            // 
            // numPage
            // 
            this.numPage.Maximum = new decimal(new int[] {13, 0, 0, 0});
            this.numPage.Minimum = new decimal(new int[] {1, 0, 0, 0});
            this.numPage.Size = new System.Drawing.Size(60, 23);
            this.numPage.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numPage.Value = new decimal(new int[] {1, 0, 0, 0});
            this.numPage.TabIndex = 3;
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.Margin = new System.Windows.Forms.Padding(0, 7, 6, 0);
            this.lblTotal.Size = new System.Drawing.Size(40, 15);
            this.lblTotal.Text = "/ 13";
            this.lblTotal.TabIndex = 4;
            // 
            // btnNext
            // 
            this.btnNext.Size = new System.Drawing.Size(40, 26);
            this.btnNext.Text = "▶";
            this.btnNext.UseVisualStyleBackColor = true;
            this.btnNext.TabIndex = 5;
            // 
            // btnLast
            // 
            this.btnLast.Size = new System.Drawing.Size(40, 26);
            this.btnLast.Text = "▶▶";
            this.btnLast.UseVisualStyleBackColor = true;
            this.btnLast.TabIndex = 6;
            // 
            // lblPageSize
            // 
            this.lblPageSize.AutoSize = true;
            this.lblPageSize.Margin = new System.Windows.Forms.Padding(20, 7, 0, 0);
            this.lblPageSize.Size = new System.Drawing.Size(40, 15);
            this.lblPageSize.Text = "Số bản ghi / trang";
            this.lblPageSize.TabIndex = 7;
            // 
            // cboPageSize
            // 
            this.cboPageSize.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPageSize.FormattingEnabled = true;
            this.cboPageSize.Items.AddRange(new object[] {
            "500",
            "1000",
            "5000"});
            this.cboPageSize.SelectedIndex = 1;
            this.cboPageSize.Size = new System.Drawing.Size(80, 23);
            this.cboPageSize.TabIndex = 8;
            // 
            // pnlFilter
            // 
            this.pnlFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFilter.Size = new System.Drawing.Size(1000, 34);
            this.pnlFilter.TabIndex = 3;
            this.pnlFilter.Controls.Add(this.flwFilter);
            // 
            // flwFilter
            // 
            this.flwFilter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flwFilter.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
            this.flwFilter.WrapContents = false;
            this.flwFilter.Padding = new System.Windows.Forms.Padding(8, 3, 0, 0);
            this.flwFilter.Size = new System.Drawing.Size(300, 27);
            this.flwFilter.TabIndex = 0;
            this.flwFilter.Controls.Add(this.lblLayer);
            this.flwFilter.Controls.Add(this.chkSelectedOnly);
            // 
            // lblLayer
            // 
            this.lblLayer.AutoSize = true;
            this.lblLayer.Margin = new System.Windows.Forms.Padding(3, 6, 20, 0);
            this.lblLayer.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblLayer.Size = new System.Drawing.Size(40, 15);
            this.lblLayer.Text = "Lớp: DanCu (Polygon) – 12.458 bản ghi";
            this.lblLayer.TabIndex = 0;
            // 
            // chkSelectedOnly
            // 
            this.chkSelectedOnly.AutoSize = true;
            this.chkSelectedOnly.Size = new System.Drawing.Size(196, 19);
            this.chkSelectedOnly.Text = "Chỉ hiện bản ghi đang chọn";
            this.chkSelectedOnly.UseVisualStyleBackColor = true;
            this.chkSelectedOnly.TabIndex = 1;
            // 
            // dgvTable
            // 
            this.dgvTable.Dock = System.Windows.Forms.DockStyle.Fill;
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
            this.dgvTable.RowHeadersVisible = false;
            this.dgvTable.RowTemplate.Height = 23;
            this.dgvTable.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTable.Size = new System.Drawing.Size(1000, 620);
            this.dgvTable.TabIndex = 4;
            // 
            // dgvBang_OBJECTID
            // 
            this.dgvBang_OBJECTID.HeaderText = "OBJECTID";
            this.dgvBang_OBJECTID.Name = "dgvBang_OBJECTID";
            this.dgvBang_OBJECTID.ReadOnly = true;
            this.dgvBang_OBJECTID.FillWeight = 70.0F;
            // 
            // dgvTable_CommuneCode
            // 
            this.dgvTable_CommuneCode.HeaderText = "MaXa";
            this.dgvTable_CommuneCode.Name = "dgvTable_CommuneCode";
            this.dgvTable_CommuneCode.FillWeight = 80.0F;
            // 
            // dgvTable_CommuneName
            // 
            this.dgvTable_CommuneName.HeaderText = "TenXa";
            this.dgvTable_CommuneName.Name = "dgvTable_CommuneName";
            this.dgvTable_CommuneName.FillWeight = 140.0F;
            // 
            // dgvTable_LandUse
            // 
            this.dgvTable_LandUse.HeaderText = "LoaiDat";
            this.dgvTable_LandUse.Name = "dgvTable_LandUse";
            this.dgvTable_LandUse.FillWeight = 110.0F;
            this.dgvTable_LandUse.Items.AddRange(new object[] {
            "Đất ở",
            "Đất nông nghiệp",
            "Đất rừng",
            "Mặt nước"});
            // 
            // dgvTable_Households
            // 
            this.dgvTable_Households.HeaderText = "SoHo";
            this.dgvTable_Households.Name = "dgvTable_Households";
            this.dgvTable_Households.FillWeight = 70.0F;
            // 
            // dgvTable_Area_ha
            // 
            this.dgvTable_Area_ha.HeaderText = "DienTich_ha";
            this.dgvTable_Area_ha.Name = "dgvTable_Area_ha";
            this.dgvTable_Area_ha.ReadOnly = true;
            this.dgvTable_Area_ha.FillWeight = 90.0F;
            // 
            // dgvTable_AvgDepth_m
            // 
            this.dgvTable_AvgDepth_m.HeaderText = "DoSauTB_m";
            this.dgvTable_AvgDepth_m.Name = "dgvTable_AvgDepth_m";
            this.dgvTable_AvgDepth_m.FillWeight = 80.0F;
            // 
            // tbSelectAll
            // 
            this.tbSelectAll.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.ImageAndText;
            this.tbSelectAll.Size = new System.Drawing.Size(40, 22);
            this.tbSelectAll.Text = "Chọn tất cả";
            this.tbSelectAll.ToolTipText = "Chọn toàn bộ bản ghi";
            // 
            // tbClearSelection
            // 
            this.tbClearSelection.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.ImageAndText;
            this.tbClearSelection.Size = new System.Drawing.Size(40, 22);
            this.tbClearSelection.Text = "Bỏ chọn";
            this.tbClearSelection.ToolTipText = "Bỏ chọn tất cả";
            // 
            // tbZoomIn
            // 
            this.tbZoomIn.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.ImageAndText;
            this.tbZoomIn.Size = new System.Drawing.Size(40, 22);
            this.tbZoomIn.Text = "Phóng tới";
            this.tbZoomIn.ToolTipText = "Phóng tới các đối tượng đang chọn";
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 25);
            // 
            // tbAddField
            // 
            this.tbAddField.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.ImageAndText;
            this.tbAddField.Size = new System.Drawing.Size(40, 22);
            this.tbAddField.Text = "Thêm trường";
            this.tbAddField.ToolTipText = "Thêm trường thuộc tính mới";
            // 
            // tbDeleteField
            // 
            this.tbDeleteField.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.ImageAndText;
            this.tbDeleteField.Size = new System.Drawing.Size(40, 22);
            this.tbDeleteField.Text = "Xóa trường";
            this.tbDeleteField.ToolTipText = "Xóa trường đang chọn";
            // 
            // tbCalcGeometry
            // 
            this.tbCalcGeometry.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.ImageAndText;
            this.tbCalcGeometry.Size = new System.Drawing.Size(40, 22);
            this.tbCalcGeometry.Text = "Tính hình học";
            this.tbCalcGeometry.ToolTipText = "Tự động tính diện tích (m², ha) / chiều dài (m) từ hình học";
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Size = new System.Drawing.Size(6, 25);
            // 
            // tbEditForm
            // 
            this.tbEditForm.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.ImageAndText;
            this.tbEditForm.Size = new System.Drawing.Size(40, 22);
            this.tbEditForm.Text = "Sửa Form";
            this.tbEditForm.ToolTipText = "Sửa thuộc tính đối tượng đang chọn trên Form";
            // 
            // tbSave
            // 
            this.tbSave.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.ImageAndText;
            this.tbSave.Size = new System.Drawing.Size(40, 22);
            this.tbSave.Text = "Lưu";
            this.tbSave.ToolTipText = "Ghi thay đổi vào dữ liệu";
            // 
            // tbCancel
            // 
            this.tbCancel.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.ImageAndText;
            this.tbCancel.Size = new System.Drawing.Size(40, 22);
            this.tbCancel.Text = "Hủy";
            this.tbCancel.ToolTipText = "Khôi phục giá trị cũ";
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Size = new System.Drawing.Size(6, 25);
            // 
            // tbExport
            // 
            this.tbExport.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.ImageAndText;
            this.tbExport.Size = new System.Drawing.Size(40, 22);
            this.tbExport.Text = "Xuất bảng (KK)";
            this.tbExport.ToolTipText = "Xuất bảng ra CSV / Excel";
            // 
            // slRecordCount
            // 
            this.slRecordCount.Size = new System.Drawing.Size(60, 17);
            this.slRecordCount.Spring = true;
            this.slRecordCount.Text = "Hiển thị 1–1.000 / 12.458 bản ghi";
            // 
            // slSelected
            // 
            this.slSelected.AutoSize = false;
            this.slSelected.Size = new System.Drawing.Size(110, 17);
            this.slSelected.Text = "3 đã chọn";
            this.slSelected.BorderSides = ((System.Windows.Forms.ToolStripStatusLabelBorderSides)(((System.Windows.Forms.ToolStripStatusLabelBorderSides.Left | System.Windows.Forms.ToolStripStatusLabelBorderSides.Right))));
            this.slSelected.BorderStyle = System.Windows.Forms.Border3DStyle.Etched;
            // 
            // slStatus
            // 
            this.slStatus.AutoSize = false;
            this.slStatus.Size = new System.Drawing.Size(140, 17);
            this.slStatus.Text = "Chưa có thay đổi";
            this.slStatus.BorderSides = ((System.Windows.Forms.ToolStripStatusLabelBorderSides)(((System.Windows.Forms.ToolStripStatusLabelBorderSides.Left | System.Windows.Forms.ToolStripStatusLabelBorderSides.Right))));
            this.slStatus.BorderStyle = System.Windows.Forms.Border3DStyle.Etched;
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
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Name = "FrmAttributeTable";
            this.Text = "Bảng thuộc tính – DanCu";
            this.toolTable.ResumeLayout(false);
            this.toolTable.PerformLayout();
            this.statusTable.ResumeLayout(false);
            this.statusTable.PerformLayout();
            this.pnlPaging.ResumeLayout(false);
            this.pnlPaging.PerformLayout();
            this.flwPage.ResumeLayout(false);
            this.flwPage.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPage)).EndInit();
            this.pnlFilter.ResumeLayout(false);
            this.pnlFilter.PerformLayout();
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
