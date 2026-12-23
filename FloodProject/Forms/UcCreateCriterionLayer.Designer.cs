namespace FloodProject.Forms
{
    partial class UcCreateCriterionLayer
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
            this.lblEnvironment = new System.Windows.Forms.Label();
            this.pnlBtn = new System.Windows.Forms.Panel();
            this.pnlBtnL = new System.Windows.Forms.FlowLayoutPanel();
            this.btnAll = new System.Windows.Forms.Button();
            this.pnlBtnR = new System.Windows.Forms.FlowLayoutPanel();
            this.btnRun = new System.Windows.Forms.Button();
            this.btnStop = new System.Windows.Forms.Button();
            this.pnlLog = new System.Windows.Forms.Panel();
            this.prgCreate = new System.Windows.Forms.ProgressBar();
            this.rtbLog = new System.Windows.Forms.RichTextBox();
            this.dgvCreate = new System.Windows.Forms.DataGridView();
            this.dgvCreate_Create = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.dgvCreate_Code = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvCreate_Name = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvCreate_Layer = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvCreate_Action = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvCreate_Param = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvCreate_Status = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvCreate_Result = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCreate)).BeginInit();
            this.pnlBtn.SuspendLayout();
            this.pnlBtnL.SuspendLayout();
            this.pnlBtnR.SuspendLayout();
            this.pnlLog.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblEnvironment
            // 
            this.lblEnvironment.AutoSize = false;
            this.lblEnvironment.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblEnvironment.Margin = new System.Windows.Forms.Padding(10, 6, 10, 0);
            this.lblEnvironment.ForeColor = System.Drawing.Color.FromArgb(102, 102, 102);
            this.lblEnvironment.Size = new System.Drawing.Size(1060, 44);
            this.lblEnvironment.Text = "Môi trường phân tích dùng chung: Extent RanhGioiNghienCuu · CellSize 30 m · VN-2000 / UTM 48N (EPSG:3405) · Snap Raster: DEM_30m. Chọn các tiêu chí cần tạo lớp rồi nhấn \"Xác nhận chạy\".";
            this.lblEnvironment.TabIndex = 0;
            // 
            // pnlBtn
            // 
            this.pnlBtn.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBtn.Size = new System.Drawing.Size(1060, 46);
            this.pnlBtn.TabIndex = 1;
            this.pnlBtn.Controls.Add(this.pnlBtnR);
            this.pnlBtn.Controls.Add(this.pnlBtnL);
            // 
            // pnlBtnL
            // 
            this.pnlBtnL.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlBtnL.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
            this.pnlBtnL.WrapContents = false;
            this.pnlBtnL.Padding = new System.Windows.Forms.Padding(8, 8, 0, 0);
            this.pnlBtnL.Size = new System.Drawing.Size(118, 27);
            this.pnlBtnL.TabIndex = 0;
            this.pnlBtnL.Controls.Add(this.btnAll);
            // 
            // btnAll
            // 
            this.btnAll.Size = new System.Drawing.Size(100, 28);
            this.btnAll.Text = "Chọn tất cả";
            this.btnAll.UseVisualStyleBackColor = true;
            this.btnAll.TabIndex = 0;
            // 
            // pnlBtnR
            // 
            this.pnlBtnR.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBtnR.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.pnlBtnR.WrapContents = false;
            this.pnlBtnR.Padding = new System.Windows.Forms.Padding(0, 8, 8, 0);
            this.pnlBtnR.Size = new System.Drawing.Size(300, 27);
            this.pnlBtnR.TabIndex = 1;
            this.pnlBtnR.Controls.Add(this.btnStop);
            this.pnlBtnR.Controls.Add(this.btnRun);
            // 
            // btnRun
            // 
            this.btnRun.Size = new System.Drawing.Size(130, 28);
            this.btnRun.Text = "Xác nhận chạy";
            this.btnRun.UseVisualStyleBackColor = true;
            this.btnRun.TabIndex = 0;
            // 
            // btnStop
            // 
            this.btnStop.Size = new System.Drawing.Size(88, 28);
            this.btnStop.Text = "Dừng";
            this.btnStop.UseVisualStyleBackColor = true;
            this.btnStop.TabIndex = 1;
            // 
            // pnlLog
            // 
            this.pnlLog.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlLog.Padding = new System.Windows.Forms.Padding(10, 4, 10, 4);
            this.pnlLog.Size = new System.Drawing.Size(1060, 150);
            this.pnlLog.TabIndex = 2;
            this.pnlLog.Controls.Add(this.rtbLog);
            this.pnlLog.Controls.Add(this.prgCreate);
            // 
            // prgCreate
            // 
            this.prgCreate.Dock = System.Windows.Forms.DockStyle.Top;
            this.prgCreate.Size = new System.Drawing.Size(200, 20);
            this.prgCreate.Value = 62;
            this.prgCreate.TabIndex = 0;
            // 
            // rtbLog
            // 
            this.rtbLog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtbLog.ReadOnly = true;
            this.rtbLog.BackColor = System.Drawing.SystemColors.Window;
            this.rtbLog.Size = new System.Drawing.Size(1060, 560);
            this.rtbLog.Text = "";
            this.rtbLog.TabIndex = 1;
            // 
            // dgvCreate
            // 
            this.dgvCreate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCreate.AllowUserToAddRows = false;
            this.dgvCreate.AllowUserToDeleteRows = false;
            this.dgvCreate.AllowUserToResizeRows = false;
            this.dgvCreate.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCreate.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvCreate.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCreate.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dgvCreate_Create,
            this.dgvCreate_Code,
            this.dgvCreate_Name,
            this.dgvCreate_Layer,
            this.dgvCreate_Action,
            this.dgvCreate_Param,
            this.dgvCreate_Status,
            this.dgvCreate_Result});
            this.dgvCreate.RowHeadersVisible = false;
            this.dgvCreate.RowTemplate.Height = 23;
            this.dgvCreate.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCreate.Size = new System.Drawing.Size(1060, 560);
            this.dgvCreate.TabIndex = 3;
            // 
            // dgvCreate_Create
            // 
            this.dgvCreate_Create.HeaderText = "Tạo";
            this.dgvCreate_Create.Name = "dgvCreate_Create";
            this.dgvCreate_Create.FillWeight = 35.0F;
            // 
            // dgvCreate_Code
            // 
            this.dgvCreate_Code.HeaderText = "Mã";
            this.dgvCreate_Code.Name = "dgvCreate_Code";
            this.dgvCreate_Code.FillWeight = 45.0F;
            // 
            // dgvCreate_Name
            // 
            this.dgvCreate_Name.HeaderText = "Tiêu chí";
            this.dgvCreate_Name.Name = "dgvCreate_Name";
            this.dgvCreate_Name.FillWeight = 190.0F;
            // 
            // dgvCreate_Layer
            // 
            this.dgvCreate_Layer.HeaderText = "Lớp nguồn";
            this.dgvCreate_Layer.Name = "dgvCreate_Layer";
            this.dgvCreate_Layer.FillWeight = 100.0F;
            // 
            // dgvCreate_Action
            // 
            this.dgvCreate_Action.HeaderText = "Thao tác";
            this.dgvCreate_Action.Name = "dgvCreate_Action";
            this.dgvCreate_Action.FillWeight = 130.0F;
            // 
            // dgvCreate_Param
            // 
            this.dgvCreate_Param.HeaderText = "Trường / tham số";
            this.dgvCreate_Param.Name = "dgvCreate_Param";
            this.dgvCreate_Param.FillWeight = 110.0F;
            // 
            // dgvCreate_Status
            // 
            this.dgvCreate_Status.HeaderText = "Trạng thái";
            this.dgvCreate_Status.Name = "dgvCreate_Status";
            this.dgvCreate_Status.FillWeight = 110.0F;
            // 
            // dgvCreate_Result
            // 
            this.dgvCreate_Result.HeaderText = "Lớp kết quả";
            this.dgvCreate_Result.Name = "dgvCreate_Result";
            this.dgvCreate_Result.FillWeight = 130.0F;
            // 
            // UcCreateCriterionLayer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Size = new System.Drawing.Size(1060, 560);
            this.Controls.Add(this.dgvCreate);
            this.Controls.Add(this.pnlLog);
            this.Controls.Add(this.pnlBtn);
            this.Controls.Add(this.lblEnvironment);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "UcCreateCriterionLayer";
            this.pnlBtn.ResumeLayout(false);
            this.pnlBtn.PerformLayout();
            this.pnlBtnL.ResumeLayout(false);
            this.pnlBtnL.PerformLayout();
            this.pnlBtnR.ResumeLayout(false);
            this.pnlBtnR.PerformLayout();
            this.pnlLog.ResumeLayout(false);
            this.pnlLog.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCreate)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblEnvironment;
        private System.Windows.Forms.Panel pnlBtn;
        private System.Windows.Forms.FlowLayoutPanel pnlBtnL;
        private System.Windows.Forms.Button btnAll;
        private System.Windows.Forms.FlowLayoutPanel pnlBtnR;
        private System.Windows.Forms.Button btnRun;
        private System.Windows.Forms.Button btnStop;
        private System.Windows.Forms.Panel pnlLog;
        private System.Windows.Forms.ProgressBar prgCreate;
        private System.Windows.Forms.RichTextBox rtbLog;
        private System.Windows.Forms.DataGridView dgvCreate;
        private System.Windows.Forms.DataGridViewCheckBoxColumn dgvCreate_Create;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvCreate_Code;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvCreate_Name;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvCreate_Layer;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvCreate_Action;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvCreate_Param;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvCreate_Status;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvCreate_Result;
    }
}
