namespace FloodProject.Forms
{
    partial class FrmStatistics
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
            this.pnlBtn = new System.Windows.Forms.Panel();
            this.pnlBtnL = new System.Windows.Forms.FlowLayoutPanel();
            this.btnExport = new System.Windows.Forms.Button();
            this.pnlBtnR = new System.Windows.Forms.FlowLayoutPanel();
            this.btnStatistics = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.grpParam = new System.Windows.Forms.GroupBox();
            this.fldParam = new System.Windows.Forms.TableLayoutPanel();
            this.lbl_cboLayer = new System.Windows.Forms.Label();
            this.cboLayer = new System.Windows.Forms.ComboBox();
            this.lbl_cboField = new System.Windows.Forms.Label();
            this.cboField = new System.Windows.Forms.ComboBox();
            this.lbl_rdoWholeLayerFlow = new System.Windows.Forms.Label();
            this.rdoWholeLayerFlow = new System.Windows.Forms.FlowLayoutPanel();
            this.rdoWholeLayer = new System.Windows.Forms.RadioButton();
            this.rdoSelectionSet = new System.Windows.Forms.RadioButton();
            this.lbl_cboGroup = new System.Windows.Forms.Label();
            this.cboGroup = new System.Windows.Forms.ComboBox();
            this.grpResult = new System.Windows.Forms.GroupBox();
            this.dgvResult = new System.Windows.Forms.DataGridView();
            this.dgvResult_Group = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvResult_Count = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvResult_Total = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvResult_Avg = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvResult_Min = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvResult_Max = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvResult_StdDev = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvResult)).BeginInit();
            this.pnlBtn.SuspendLayout();
            this.pnlBtnL.SuspendLayout();
            this.pnlBtnR.SuspendLayout();
            this.grpParam.SuspendLayout();
            this.fldParam.SuspendLayout();
            this.rdoWholeLayerFlow.SuspendLayout();
            this.grpResult.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlBtn
            // 
            this.pnlBtn.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBtn.Size = new System.Drawing.Size(700, 46);
            this.pnlBtn.TabIndex = 0;
            this.pnlBtn.Controls.Add(this.pnlBtnR);
            this.pnlBtn.Controls.Add(this.pnlBtnL);
            // 
            // pnlBtnL
            // 
            this.pnlBtnL.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlBtnL.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
            this.pnlBtnL.WrapContents = false;
            this.pnlBtnL.Padding = new System.Windows.Forms.Padding(8, 8, 0, 0);
            this.pnlBtnL.Size = new System.Drawing.Size(138, 27);
            this.pnlBtnL.TabIndex = 0;
            this.pnlBtnL.Controls.Add(this.btnExport);
            // 
            // btnExport
            // 
            this.btnExport.Size = new System.Drawing.Size(120, 28);
            this.btnExport.Text = "Xuất bảng (KK)";
            this.btnExport.UseVisualStyleBackColor = true;
            this.btnExport.TabIndex = 0;
            // 
            // pnlBtnR
            // 
            this.pnlBtnR.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBtnR.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.pnlBtnR.WrapContents = false;
            this.pnlBtnR.Padding = new System.Windows.Forms.Padding(0, 8, 8, 0);
            this.pnlBtnR.Size = new System.Drawing.Size(300, 27);
            this.pnlBtnR.TabIndex = 1;
            this.pnlBtnR.Controls.Add(this.btnClose);
            this.pnlBtnR.Controls.Add(this.btnStatistics);
            // 
            // btnStatistics
            // 
            this.btnStatistics.Size = new System.Drawing.Size(88, 28);
            this.btnStatistics.Text = "Thống kê";
            this.btnStatistics.UseVisualStyleBackColor = true;
            this.btnStatistics.TabIndex = 0;
            // 
            // btnClose
            // 
            this.btnClose.Size = new System.Drawing.Size(88, 28);
            this.btnClose.Text = "Đóng";
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.TabIndex = 1;
            // 
            // grpParam
            // 
            this.grpParam.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpParam.Size = new System.Drawing.Size(700, 114);
            this.grpParam.TabStop = false;
            this.grpParam.Text = "Tham số thống kê";
            this.grpParam.TabIndex = 1;
            this.grpParam.Controls.Add(this.fldParam);
            // 
            // fldParam
            // 
            this.fldParam.Dock = System.Windows.Forms.DockStyle.Top;
            this.fldParam.ColumnCount = 4;
            this.fldParam.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 70F));
            this.fldParam.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.fldParam.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 110F));
            this.fldParam.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.fldParam.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.fldParam.RowCount = 2;
            this.fldParam.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldParam.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 37F));
            this.fldParam.Size = new System.Drawing.Size(400, 84);
            this.fldParam.TabIndex = 0;
            this.fldParam.Controls.Add(this.lbl_cboLayer, 0, 0);
            this.fldParam.Controls.Add(this.cboLayer, 1, 0);
            this.fldParam.Controls.Add(this.lbl_cboField, 2, 0);
            this.fldParam.Controls.Add(this.cboField, 3, 0);
            this.fldParam.Controls.Add(this.lbl_rdoWholeLayerFlow, 0, 1);
            this.fldParam.Controls.Add(this.rdoWholeLayerFlow, 1, 1);
            this.fldParam.Controls.Add(this.lbl_cboGroup, 2, 1);
            this.fldParam.Controls.Add(this.cboGroup, 3, 1);
            // 
            // lbl_cboLayer
            // 
            this.lbl_cboLayer.AutoSize = true;
            this.lbl_cboLayer.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_cboLayer.Size = new System.Drawing.Size(40, 15);
            this.lbl_cboLayer.Text = "Lớp *";
            this.lbl_cboLayer.TabIndex = 0;
            // 
            // cboLayer
            // 
            this.cboLayer.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cboLayer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLayer.FormattingEnabled = true;
            this.cboLayer.Items.AddRange(new object[] {
            "DanCu",
            "VungNgapLichSu",
            "SuDungDat"});
            this.cboLayer.SelectedIndex = 0;
            this.cboLayer.Size = new System.Drawing.Size(121, 23);
            this.cboLayer.TabIndex = 1;
            // 
            // lbl_cboField
            // 
            this.lbl_cboField.AutoSize = true;
            this.lbl_cboField.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_cboField.Size = new System.Drawing.Size(40, 15);
            this.lbl_cboField.Text = "Trường số";
            this.lbl_cboField.TabIndex = 2;
            // 
            // cboField
            // 
            this.cboField.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cboField.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboField.FormattingEnabled = true;
            this.cboField.Items.AddRange(new object[] {
            "DoSauTB_m",
            "DienTich_ha",
            "SoHo"});
            this.cboField.SelectedIndex = 0;
            this.cboField.Size = new System.Drawing.Size(121, 23);
            this.cboField.TabIndex = 3;
            // 
            // lbl_rdoWholeLayerFlow
            // 
            this.lbl_rdoWholeLayerFlow.AutoSize = true;
            this.lbl_rdoWholeLayerFlow.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_rdoWholeLayerFlow.Size = new System.Drawing.Size(40, 15);
            this.lbl_rdoWholeLayerFlow.Text = "Phạm vi *";
            this.lbl_rdoWholeLayerFlow.TabIndex = 4;
            // 
            // rdoWholeLayerFlow
            // 
            this.rdoWholeLayerFlow.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.rdoWholeLayerFlow.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
            this.rdoWholeLayerFlow.WrapContents = false;
            this.rdoWholeLayerFlow.Size = new System.Drawing.Size(300, 29);
            this.rdoWholeLayerFlow.TabIndex = 5;
            this.rdoWholeLayerFlow.Controls.Add(this.rdoWholeLayer);
            this.rdoWholeLayerFlow.Controls.Add(this.rdoSelectionSet);
            // 
            // rdoWholeLayer
            // 
            this.rdoWholeLayer.AutoSize = true;
            this.rdoWholeLayer.Size = new System.Drawing.Size(70, 19);
            this.rdoWholeLayer.Text = "Toàn lớp";
            this.rdoWholeLayer.TabStop = true;
            this.rdoWholeLayer.Checked = true;
            this.rdoWholeLayer.UseVisualStyleBackColor = true;
            this.rdoWholeLayer.TabIndex = 0;
            // 
            // rdoSelectionSet
            // 
            this.rdoSelectionSet.AutoSize = true;
            this.rdoSelectionSet.Size = new System.Drawing.Size(105, 19);
            this.rdoSelectionSet.Text = "Tập đang chọn";
            this.rdoSelectionSet.UseVisualStyleBackColor = true;
            this.rdoSelectionSet.TabIndex = 1;
            // 
            // lbl_cboGroup
            // 
            this.lbl_cboGroup.AutoSize = true;
            this.lbl_cboGroup.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_cboGroup.Size = new System.Drawing.Size(40, 15);
            this.lbl_cboGroup.Text = "Trường nhóm";
            this.lbl_cboGroup.TabIndex = 6;
            // 
            // cboGroup
            // 
            this.cboGroup.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cboGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboGroup.FormattingEnabled = true;
            this.cboGroup.Items.AddRange(new object[] {
            "(Không nhóm)",
            "MaXa",
            "LoaiDat"});
            this.cboGroup.SelectedIndex = 1;
            this.cboGroup.Size = new System.Drawing.Size(121, 23);
            this.cboGroup.TabIndex = 7;
            // 
            // grpResult
            // 
            this.grpResult.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpResult.Size = new System.Drawing.Size(700, 560);
            this.grpResult.TabStop = false;
            this.grpResult.Text = "Kết quả thống kê";
            this.grpResult.TabIndex = 2;
            this.grpResult.Controls.Add(this.dgvResult);
            // 
            // dgvResult
            // 
            this.dgvResult.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvResult.AllowUserToAddRows = false;
            this.dgvResult.AllowUserToDeleteRows = false;
            this.dgvResult.AllowUserToResizeRows = false;
            this.dgvResult.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvResult.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvResult.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvResult.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dgvResult_Group,
            this.dgvResult_Count,
            this.dgvResult_Total,
            this.dgvResult_Avg,
            this.dgvResult_Min,
            this.dgvResult_Max,
            this.dgvResult_StdDev});
            this.dgvResult.ReadOnly = true;
            this.dgvResult.RowHeadersVisible = false;
            this.dgvResult.RowTemplate.Height = 23;
            this.dgvResult.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvResult.Size = new System.Drawing.Size(700, 560);
            this.dgvResult.TabIndex = 0;
            // 
            // dgvResult_Group
            // 
            this.dgvResult_Group.HeaderText = "Nhóm (MaXa)";
            this.dgvResult_Group.Name = "dgvResult_Group";
            this.dgvResult_Group.FillWeight = 90.0F;
            // 
            // dgvResult_Count
            // 
            this.dgvResult_Count.HeaderText = "Số lượng";
            this.dgvResult_Count.Name = "dgvResult_Count";
            this.dgvResult_Count.FillWeight = 70.0F;
            // 
            // dgvResult_Total
            // 
            this.dgvResult_Total.HeaderText = "Tổng";
            this.dgvResult_Total.Name = "dgvResult_Total";
            this.dgvResult_Total.FillWeight = 80.0F;
            // 
            // dgvResult_Avg
            // 
            this.dgvResult_Avg.HeaderText = "Trung bình";
            this.dgvResult_Avg.Name = "dgvResult_Avg";
            this.dgvResult_Avg.FillWeight = 80.0F;
            // 
            // dgvResult_Min
            // 
            this.dgvResult_Min.HeaderText = "Nhỏ nhất";
            this.dgvResult_Min.Name = "dgvResult_Min";
            this.dgvResult_Min.FillWeight = 70.0F;
            // 
            // dgvResult_Max
            // 
            this.dgvResult_Max.HeaderText = "Lớn nhất";
            this.dgvResult_Max.Name = "dgvResult_Max";
            this.dgvResult_Max.FillWeight = 70.0F;
            // 
            // dgvResult_StdDev
            // 
            this.dgvResult_StdDev.HeaderText = "Độ lệch chuẩn";
            this.dgvResult_StdDev.Name = "dgvResult_StdDev";
            this.dgvResult_StdDev.FillWeight = 90.0F;
            // 
            // FrmStatistics
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(700, 560);
            this.Controls.Add(this.grpResult);
            this.Controls.Add(this.grpParam);
            this.Controls.Add(this.pnlBtn);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.AcceptButton = this.btnStatistics;
            this.CancelButton = this.btnClose;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Name = "FrmStatistics";
            this.Text = "Thống kê thuộc tính";
            this.pnlBtn.ResumeLayout(false);
            this.pnlBtn.PerformLayout();
            this.pnlBtnL.ResumeLayout(false);
            this.pnlBtnL.PerformLayout();
            this.pnlBtnR.ResumeLayout(false);
            this.pnlBtnR.PerformLayout();
            this.grpParam.ResumeLayout(false);
            this.grpParam.PerformLayout();
            this.fldParam.ResumeLayout(false);
            this.fldParam.PerformLayout();
            this.rdoWholeLayerFlow.ResumeLayout(false);
            this.rdoWholeLayerFlow.PerformLayout();
            this.grpResult.ResumeLayout(false);
            this.grpResult.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvResult)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlBtn;
        private System.Windows.Forms.FlowLayoutPanel pnlBtnL;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.FlowLayoutPanel pnlBtnR;
        private System.Windows.Forms.Button btnStatistics;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.GroupBox grpParam;
        private System.Windows.Forms.TableLayoutPanel fldParam;
        private System.Windows.Forms.Label lbl_cboLayer;
        private System.Windows.Forms.ComboBox cboLayer;
        private System.Windows.Forms.Label lbl_cboField;
        private System.Windows.Forms.ComboBox cboField;
        private System.Windows.Forms.Label lbl_rdoWholeLayerFlow;
        private System.Windows.Forms.FlowLayoutPanel rdoWholeLayerFlow;
        private System.Windows.Forms.RadioButton rdoWholeLayer;
        private System.Windows.Forms.RadioButton rdoSelectionSet;
        private System.Windows.Forms.Label lbl_cboGroup;
        private System.Windows.Forms.ComboBox cboGroup;
        private System.Windows.Forms.GroupBox grpResult;
        private System.Windows.Forms.DataGridView dgvResult;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvResult_Group;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvResult_Count;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvResult_Total;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvResult_Avg;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvResult_Min;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvResult_Max;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvResult_StdDev;
    }
}
