namespace FloodProject.Forms
{
    partial class FrmQueryResult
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
            this.btnZoomTo = new System.Windows.Forms.Button();
            this.btnExport = new System.Windows.Forms.Button();
            this.pnlBtnR = new System.Windows.Forms.FlowLayoutPanel();
            this.btnClose = new System.Windows.Forms.Button();
            this.pnlTitle = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.dgvResult = new System.Windows.Forms.DataGridView();
            this.dgvResult_OBJECTID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvResult_CommuneCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvResult_CommuneName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvResult_LandUse = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvResult_Households = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvResult_Area_ha = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvResult)).BeginInit();
            this.pnlBtn.SuspendLayout();
            this.pnlBtnL.SuspendLayout();
            this.pnlBtnR.SuspendLayout();
            this.pnlTitle.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlBtn
            // 
            this.pnlBtn.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBtn.Size = new System.Drawing.Size(820, 46);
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
            this.pnlBtnL.Size = new System.Drawing.Size(284, 27);
            this.pnlBtnL.TabIndex = 0;
            this.pnlBtnL.Controls.Add(this.btnZoomTo);
            this.pnlBtnL.Controls.Add(this.btnExport);
            // 
            // btnZoomTo
            // 
            this.btnZoomTo.Size = new System.Drawing.Size(130, 28);
            this.btnZoomTo.Text = "Phóng tới tất cả";
            this.btnZoomTo.UseVisualStyleBackColor = true;
            this.btnZoomTo.TabIndex = 0;
            // 
            // btnExport
            // 
            this.btnExport.Size = new System.Drawing.Size(130, 28);
            this.btnExport.Text = "Xuất kết quả (KK)";
            this.btnExport.UseVisualStyleBackColor = true;
            this.btnExport.TabIndex = 1;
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
            // 
            // btnClose
            // 
            this.btnClose.Size = new System.Drawing.Size(88, 28);
            this.btnClose.Text = "Đóng";
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.TabIndex = 0;
            // 
            // pnlTitle
            // 
            this.pnlTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTitle.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.pnlTitle.Size = new System.Drawing.Size(820, 34);
            this.pnlTitle.TabIndex = 1;
            this.pnlTitle.Controls.Add(this.lblTitle);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = false;
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Size = new System.Drawing.Size(820, 480);
            this.lblTitle.Text = "Kết quả truy vấn: 128 đối tượng được chọn trong lớp DanCu (SoHo > 100)";
            this.lblTitle.TabIndex = 0;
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
            this.dgvResult_OBJECTID,
            this.dgvResult_CommuneCode,
            this.dgvResult_CommuneName,
            this.dgvResult_LandUse,
            this.dgvResult_Households,
            this.dgvResult_Area_ha});
            this.dgvResult.ReadOnly = true;
            this.dgvResult.RowHeadersVisible = false;
            this.dgvResult.RowTemplate.Height = 23;
            this.dgvResult.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvResult.Size = new System.Drawing.Size(820, 480);
            this.dgvResult.TabIndex = 2;
            // 
            // dgvResult_OBJECTID
            // 
            this.dgvResult_OBJECTID.HeaderText = "OBJECTID";
            this.dgvResult_OBJECTID.Name = "dgvResult_OBJECTID";
            this.dgvResult_OBJECTID.FillWeight = 70.0F;
            // 
            // dgvResult_CommuneCode
            // 
            this.dgvResult_CommuneCode.HeaderText = "MaXa";
            this.dgvResult_CommuneCode.Name = "dgvResult_CommuneCode";
            this.dgvResult_CommuneCode.FillWeight = 70.0F;
            // 
            // dgvResult_CommuneName
            // 
            this.dgvResult_CommuneName.HeaderText = "TenXa";
            this.dgvResult_CommuneName.Name = "dgvResult_CommuneName";
            this.dgvResult_CommuneName.FillWeight = 140.0F;
            // 
            // dgvResult_LandUse
            // 
            this.dgvResult_LandUse.HeaderText = "LoaiDat";
            this.dgvResult_LandUse.Name = "dgvResult_LandUse";
            this.dgvResult_LandUse.FillWeight = 110.0F;
            // 
            // dgvResult_Households
            // 
            this.dgvResult_Households.HeaderText = "SoHo";
            this.dgvResult_Households.Name = "dgvResult_Households";
            this.dgvResult_Households.FillWeight = 60.0F;
            // 
            // dgvResult_Area_ha
            // 
            this.dgvResult_Area_ha.HeaderText = "DienTich_ha";
            this.dgvResult_Area_ha.Name = "dgvResult_Area_ha";
            this.dgvResult_Area_ha.FillWeight = 90.0F;
            // 
            // FrmQueryResult
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(820, 480);
            this.Controls.Add(this.dgvResult);
            this.Controls.Add(this.pnlTitle);
            this.Controls.Add(this.pnlBtn);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Name = "FrmQueryResult";
            this.Text = "Kết quả truy vấn";
            this.pnlBtn.ResumeLayout(false);
            this.pnlBtn.PerformLayout();
            this.pnlBtnL.ResumeLayout(false);
            this.pnlBtnL.PerformLayout();
            this.pnlBtnR.ResumeLayout(false);
            this.pnlBtnR.PerformLayout();
            this.pnlTitle.ResumeLayout(false);
            this.pnlTitle.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvResult)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlBtn;
        private System.Windows.Forms.FlowLayoutPanel pnlBtnL;
        private System.Windows.Forms.Button btnZoomTo;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.FlowLayoutPanel pnlBtnR;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Panel pnlTitle;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.DataGridView dgvResult;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvResult_OBJECTID;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvResult_CommuneCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvResult_CommuneName;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvResult_LandUse;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvResult_Households;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvResult_Area_ha;
    }
}
