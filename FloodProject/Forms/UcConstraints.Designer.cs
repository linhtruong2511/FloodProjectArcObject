namespace FloodProject.Forms
{
    partial class UcConstraints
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
            this.pnlBtnR = new System.Windows.Forms.FlowLayoutPanel();
            this.btnCreate = new System.Windows.Forms.Button();
            this.pnlList = new System.Windows.Forms.Panel();
            this.dgvConstraints = new System.Windows.Forms.DataGridView();
            this.dgvConstraints_Create = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.dgvConstraints_Code = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvConstraints_Name = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvConstraints_Layer = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvConstraints_Condition = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvConstraints_Status = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.grpThreshold = new System.Windows.Forms.GroupBox();
            this.fldThreshold = new System.Windows.Forms.TableLayoutPanel();
            this.lbl_numCorridor = new System.Windows.Forms.Label();
            this.numCorridor = new System.Windows.Forms.NumericUpDown();
            this.lbl_numSlope = new System.Windows.Forms.Label();
            this.numSlope = new System.Windows.Forms.NumericUpDown();
            this.splitRB = new System.Windows.Forms.SplitContainer();
            this.grpResult = new System.Windows.Forms.GroupBox();
            this.fldResult = new System.Windows.Forms.TableLayoutPanel();
            this.lbl_txtFormula = new System.Windows.Forms.Label();
            this.txtFormula = new System.Windows.Forms.TextBox();
            this.lbl_txtConsidered = new System.Windows.Forms.Label();
            this.txtConsidered = new System.Windows.Forms.TextBox();
            this.lbl_txtExcluded = new System.Windows.Forms.Label();
            this.txtExcluded = new System.Windows.Forms.TextBox();
            this.lblWarning = new System.Windows.Forms.Label();
            this.grpView = new System.Windows.Forms.GroupBox();
            this.picCtotal = new System.Windows.Forms.Panel();
            this.picCtotalLbl = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvConstraints)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCorridor)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSlope)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitRB)).BeginInit();
            this.pnlBtn.SuspendLayout();
            this.pnlBtnR.SuspendLayout();
            this.pnlList.SuspendLayout();
            this.grpThreshold.SuspendLayout();
            this.fldThreshold.SuspendLayout();
            this.splitRB.Panel1.SuspendLayout();
            this.splitRB.Panel2.SuspendLayout();
            this.splitRB.SuspendLayout();
            this.grpResult.SuspendLayout();
            this.fldResult.SuspendLayout();
            this.grpView.SuspendLayout();
            this.picCtotal.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlBtn
            // 
            this.pnlBtn.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBtn.Size = new System.Drawing.Size(1060, 46);
            this.pnlBtn.TabIndex = 0;
            this.pnlBtn.Controls.Add(this.pnlBtnR);
            // 
            // pnlBtnR
            // 
            this.pnlBtnR.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBtnR.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.pnlBtnR.WrapContents = false;
            this.pnlBtnR.Padding = new System.Windows.Forms.Padding(0, 8, 8, 0);
            this.pnlBtnR.Size = new System.Drawing.Size(300, 27);
            this.pnlBtnR.TabIndex = 0;
            this.pnlBtnR.Controls.Add(this.btnCreate);
            // 
            // btnCreate
            // 
            this.btnCreate.Size = new System.Drawing.Size(130, 28);
            this.btnCreate.Text = "Tạo ràng buộc";
            this.btnCreate.UseVisualStyleBackColor = true;
            this.btnCreate.TabIndex = 0;
            // 
            // pnlList
            // 
            this.pnlList.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlList.Padding = new System.Windows.Forms.Padding(10, 6, 10, 0);
            this.pnlList.Size = new System.Drawing.Size(1060, 170);
            this.pnlList.TabIndex = 1;
            this.pnlList.Controls.Add(this.dgvConstraints);
            // 
            // dgvConstraints
            // 
            this.dgvConstraints.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvConstraints.AllowUserToAddRows = false;
            this.dgvConstraints.AllowUserToDeleteRows = false;
            this.dgvConstraints.AllowUserToResizeRows = false;
            this.dgvConstraints.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvConstraints.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvConstraints.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvConstraints.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dgvConstraints_Create,
            this.dgvConstraints_Code,
            this.dgvConstraints_Name,
            this.dgvConstraints_Layer,
            this.dgvConstraints_Condition,
            this.dgvConstraints_Status});
            this.dgvConstraints.RowHeadersVisible = false;
            this.dgvConstraints.RowTemplate.Height = 23;
            this.dgvConstraints.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvConstraints.Size = new System.Drawing.Size(1060, 560);
            this.dgvConstraints.TabIndex = 0;
            // 
            // dgvConstraints_Create
            // 
            this.dgvConstraints_Create.HeaderText = "Tạo";
            this.dgvConstraints_Create.Name = "dgvConstraints_Create";
            this.dgvConstraints_Create.FillWeight = 35.0F;
            // 
            // dgvConstraints_Code
            // 
            this.dgvConstraints_Code.HeaderText = "Mã";
            this.dgvConstraints_Code.Name = "dgvConstraints_Code";
            this.dgvConstraints_Code.FillWeight = 45.0F;
            // 
            // dgvConstraints_Name
            // 
            this.dgvConstraints_Name.HeaderText = "Ràng buộc";
            this.dgvConstraints_Name.Name = "dgvConstraints_Name";
            this.dgvConstraints_Name.FillWeight = 210.0F;
            // 
            // dgvConstraints_Layer
            // 
            this.dgvConstraints_Layer.HeaderText = "Lớp nguồn";
            this.dgvConstraints_Layer.Name = "dgvConstraints_Layer";
            this.dgvConstraints_Layer.FillWeight = 110.0F;
            // 
            // dgvConstraints_Condition
            // 
            this.dgvConstraints_Condition.HeaderText = "Điều kiện loại trừ (cj = 0)";
            this.dgvConstraints_Condition.Name = "dgvConstraints_Condition";
            this.dgvConstraints_Condition.FillWeight = 220.0F;
            // 
            // dgvConstraints_Status
            // 
            this.dgvConstraints_Status.HeaderText = "Trạng thái";
            this.dgvConstraints_Status.Name = "dgvConstraints_Status";
            this.dgvConstraints_Status.FillWeight = 90.0F;
            // 
            // grpThreshold
            // 
            this.grpThreshold.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpThreshold.Size = new System.Drawing.Size(1060, 77);
            this.grpThreshold.TabStop = false;
            this.grpThreshold.Text = "Ngưỡng ràng buộc";
            this.grpThreshold.TabIndex = 2;
            this.grpThreshold.Controls.Add(this.fldThreshold);
            // 
            // fldThreshold
            // 
            this.fldThreshold.Dock = System.Windows.Forms.DockStyle.Top;
            this.fldThreshold.ColumnCount = 4;
            this.fldThreshold.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.fldThreshold.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.fldThreshold.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.fldThreshold.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.fldThreshold.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.fldThreshold.RowCount = 1;
            this.fldThreshold.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldThreshold.Size = new System.Drawing.Size(400, 47);
            this.fldThreshold.TabIndex = 0;
            this.fldThreshold.Controls.Add(this.lbl_numCorridor, 0, 0);
            this.fldThreshold.Controls.Add(this.numCorridor, 1, 0);
            this.fldThreshold.Controls.Add(this.lbl_numSlope, 2, 0);
            this.fldThreshold.Controls.Add(this.numSlope, 3, 0);
            // 
            // lbl_numCorridor
            // 
            this.lbl_numCorridor.AutoSize = true;
            this.lbl_numCorridor.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_numCorridor.Size = new System.Drawing.Size(40, 15);
            this.lbl_numCorridor.Text = "Hành lang sông (m) *";
            this.lbl_numCorridor.TabIndex = 0;
            // 
            // numCorridor
            // 
            this.numCorridor.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.numCorridor.Maximum = new decimal(new int[] {10000, 0, 0, 0});
            this.numCorridor.Minimum = new decimal(new int[] {1, 0, 0, 0});
            this.numCorridor.Size = new System.Drawing.Size(100, 23);
            this.numCorridor.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numCorridor.Value = new decimal(new int[] {100, 0, 0, 0});
            this.numCorridor.TabIndex = 1;
            // 
            // lbl_numSlope
            // 
            this.lbl_numSlope.AutoSize = true;
            this.lbl_numSlope.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_numSlope.Size = new System.Drawing.Size(40, 15);
            this.lbl_numSlope.Text = "Độ dốc tối đa (°)";
            this.lbl_numSlope.TabIndex = 2;
            // 
            // numSlope
            // 
            this.numSlope.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.numSlope.Maximum = new decimal(new int[] {90, 0, 0, 0});
            this.numSlope.Minimum = new decimal(new int[] {1, 0, 0, 0});
            this.numSlope.Size = new System.Drawing.Size(100, 23);
            this.numSlope.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numSlope.Value = new decimal(new int[] {15, 0, 0, 0});
            this.numSlope.TabIndex = 3;
            // 
            // splitRB
            // 
            this.splitRB.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitRB.Size = new System.Drawing.Size(1060, 560);
            this.splitRB.SplitterDistance = 520;
            this.splitRB.TabIndex = 3;
            this.splitRB.Panel1.Controls.Add(this.grpResult);
            this.splitRB.Panel2.Controls.Add(this.grpView);
            // 
            // grpResult
            // 
            this.grpResult.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpResult.Size = new System.Drawing.Size(1060, 560);
            this.grpResult.TabStop = false;
            this.grpResult.Text = "Lớp ràng buộc tổng hợp";
            this.grpResult.TabIndex = 0;
            this.grpResult.Controls.Add(this.fldResult);
            // 
            // fldResult
            // 
            this.fldResult.Dock = System.Windows.Forms.DockStyle.Top;
            this.fldResult.ColumnCount = 2;
            this.fldResult.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.fldResult.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.fldResult.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.fldResult.RowCount = 4;
            this.fldResult.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldResult.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldResult.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldResult.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.fldResult.Size = new System.Drawing.Size(400, 151);
            this.fldResult.TabIndex = 0;
            this.fldResult.Controls.Add(this.lbl_txtFormula, 0, 0);
            this.fldResult.Controls.Add(this.txtFormula, 1, 0);
            this.fldResult.Controls.Add(this.lbl_txtConsidered, 0, 1);
            this.fldResult.Controls.Add(this.txtConsidered, 1, 1);
            this.fldResult.Controls.Add(this.lbl_txtExcluded, 0, 2);
            this.fldResult.Controls.Add(this.txtExcluded, 1, 2);
            this.fldResult.Controls.Add(this.lblWarning, 0, 3);
            this.fldResult.SetColumnSpan(this.lblWarning, 2);
            // 
            // lbl_txtFormula
            // 
            this.lbl_txtFormula.AutoSize = true;
            this.lbl_txtFormula.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_txtFormula.Size = new System.Drawing.Size(40, 15);
            this.lbl_txtFormula.Text = "Công thức";
            this.lbl_txtFormula.TabIndex = 0;
            // 
            // txtFormula
            // 
            this.txtFormula.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtFormula.ReadOnly = true;
            this.txtFormula.Size = new System.Drawing.Size(100, 23);
            this.txtFormula.Text = "C_total = c1 × c2 × c3 × c4 (0 = loại trừ, 1 = được xét)";
            this.txtFormula.TabIndex = 1;
            // 
            // lbl_txtConsidered
            // 
            this.lbl_txtConsidered.AutoSize = true;
            this.lbl_txtConsidered.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_txtConsidered.Size = new System.Drawing.Size(40, 15);
            this.lbl_txtConsidered.Text = "Ô được xét (=1)";
            this.lbl_txtConsidered.TabIndex = 2;
            // 
            // txtConsidered
            // 
            this.txtConsidered.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtConsidered.ReadOnly = true;
            this.txtConsidered.Size = new System.Drawing.Size(100, 23);
            this.txtConsidered.Text = "1.842.310 ô  (60,7 %)";
            this.txtConsidered.TabIndex = 3;
            // 
            // lbl_txtExcluded
            // 
            this.lbl_txtExcluded.AutoSize = true;
            this.lbl_txtExcluded.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_txtExcluded.Size = new System.Drawing.Size(40, 15);
            this.lbl_txtExcluded.Text = "Ô bị loại (=0)";
            this.lbl_txtExcluded.TabIndex = 4;
            // 
            // txtExcluded
            // 
            this.txtExcluded.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtExcluded.ReadOnly = true;
            this.txtExcluded.Size = new System.Drawing.Size(100, 23);
            this.txtExcluded.Text = "1.191.690 ô  (39,3 %)";
            this.txtExcluded.TabIndex = 5;
            // 
            // lblWarning
            // 
            this.lblWarning.AutoSize = false;
            this.lblWarning.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblWarning.ForeColor = System.Drawing.Color.FromArgb(198, 40, 40);
            this.lblWarning.Size = new System.Drawing.Size(1060, 36);
            this.lblWarning.Text = "⚠ C_total toàn 0: không còn ô được xét. Hãy xem lại ngưỡng ràng buộc.";
            this.lblWarning.TabIndex = 6;
            // 
            // grpView
            // 
            this.grpView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpView.Size = new System.Drawing.Size(1060, 560);
            this.grpView.TabStop = false;
            this.grpView.Text = "Xem trước C_total";
            this.grpView.TabIndex = 1;
            this.grpView.Controls.Add(this.picCtotal);
            // 
            // picCtotal
            // 
            this.picCtotal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picCtotal.BackColor = System.Drawing.Color.FromArgb(245, 245, 240);
            this.picCtotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picCtotal.Size = new System.Drawing.Size(1060, 560);
            this.picCtotal.TabIndex = 0;
            this.picCtotal.Controls.Add(this.picCtotalLbl);
            // 
            // picCtotalLbl
            // 
            this.picCtotalLbl.AutoSize = false;
            this.picCtotalLbl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picCtotalLbl.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.picCtotalLbl.ForeColor = System.Drawing.Color.FromArgb(122, 122, 122);
            this.picCtotalLbl.Size = new System.Drawing.Size(1060, 560);
            this.picCtotalLbl.Text = "Lớp ràng buộc tổng hợp C_total\r\n(đen = loại trừ, trắng = được xét)";
            this.picCtotalLbl.TabIndex = 0;
            // 
            // UcConstraints
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Size = new System.Drawing.Size(1060, 560);
            this.Controls.Add(this.splitRB);
            this.Controls.Add(this.grpThreshold);
            this.Controls.Add(this.pnlList);
            this.Controls.Add(this.pnlBtn);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "UcConstraints";
            this.pnlBtn.ResumeLayout(false);
            this.pnlBtn.PerformLayout();
            this.pnlBtnR.ResumeLayout(false);
            this.pnlBtnR.PerformLayout();
            this.pnlList.ResumeLayout(false);
            this.pnlList.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvConstraints)).EndInit();
            this.grpThreshold.ResumeLayout(false);
            this.grpThreshold.PerformLayout();
            this.fldThreshold.ResumeLayout(false);
            this.fldThreshold.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCorridor)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSlope)).EndInit();
            this.splitRB.Panel1.ResumeLayout(false);
            this.splitRB.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitRB)).EndInit();
            this.splitRB.ResumeLayout(false);
            this.splitRB.PerformLayout();
            this.grpResult.ResumeLayout(false);
            this.grpResult.PerformLayout();
            this.fldResult.ResumeLayout(false);
            this.fldResult.PerformLayout();
            this.grpView.ResumeLayout(false);
            this.grpView.PerformLayout();
            this.picCtotal.ResumeLayout(false);
            this.picCtotal.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlBtn;
        private System.Windows.Forms.FlowLayoutPanel pnlBtnR;
        private System.Windows.Forms.Button btnCreate;
        private System.Windows.Forms.Panel pnlList;
        private System.Windows.Forms.DataGridView dgvConstraints;
        private System.Windows.Forms.DataGridViewCheckBoxColumn dgvConstraints_Create;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvConstraints_Code;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvConstraints_Name;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvConstraints_Layer;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvConstraints_Condition;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvConstraints_Status;
        private System.Windows.Forms.GroupBox grpThreshold;
        private System.Windows.Forms.TableLayoutPanel fldThreshold;
        private System.Windows.Forms.Label lbl_numCorridor;
        private System.Windows.Forms.NumericUpDown numCorridor;
        private System.Windows.Forms.Label lbl_numSlope;
        private System.Windows.Forms.NumericUpDown numSlope;
        private System.Windows.Forms.SplitContainer splitRB;
        private System.Windows.Forms.GroupBox grpResult;
        private System.Windows.Forms.TableLayoutPanel fldResult;
        private System.Windows.Forms.Label lbl_txtFormula;
        private System.Windows.Forms.TextBox txtFormula;
        private System.Windows.Forms.Label lbl_txtConsidered;
        private System.Windows.Forms.TextBox txtConsidered;
        private System.Windows.Forms.Label lbl_txtExcluded;
        private System.Windows.Forms.TextBox txtExcluded;
        private System.Windows.Forms.Label lblWarning;
        private System.Windows.Forms.GroupBox grpView;
        private System.Windows.Forms.Panel picCtotal;
        private System.Windows.Forms.Label picCtotalLbl;
    }
}
