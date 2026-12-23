namespace FloodProject.Forms
{
    partial class FrmServiceArea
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
            this.btnRun = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.lblOption = new System.Windows.Forms.Label();
            this.grpMethod = new System.Windows.Forms.GroupBox();
            this.fldMethod = new System.Windows.Forms.TableLayoutPanel();
            this.rdoBuffer = new System.Windows.Forms.RadioButton();
            this.rdoRoadNetwork = new System.Windows.Forms.RadioButton();
            this.lbl_numRadius = new System.Windows.Forms.Label();
            this.numRadius = new System.Windows.Forms.NumericUpDown();
            this.lblWarning = new System.Windows.Forms.Label();
            this.grpResult = new System.Windows.Forms.GroupBox();
            this.dgvResult = new System.Windows.Forms.DataGridView();
            this.dgvResult_Metric = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvResult_Option = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvResult_Has = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvResult_Diff = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.numRadius)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvResult)).BeginInit();
            this.pnlBtn.SuspendLayout();
            this.pnlBtnL.SuspendLayout();
            this.pnlBtnR.SuspendLayout();
            this.grpMethod.SuspendLayout();
            this.fldMethod.SuspendLayout();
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
            this.pnlBtnR.Controls.Add(this.btnRun);
            // 
            // btnRun
            // 
            this.btnRun.Size = new System.Drawing.Size(88, 28);
            this.btnRun.Text = "Chạy";
            this.btnRun.UseVisualStyleBackColor = true;
            this.btnRun.TabIndex = 0;
            // 
            // btnClose
            // 
            this.btnClose.Size = new System.Drawing.Size(88, 28);
            this.btnClose.Text = "Đóng";
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.TabIndex = 1;
            // 
            // lblOption
            // 
            this.lblOption.AutoSize = false;
            this.lblOption.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblOption.Margin = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.lblOption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblOption.ForeColor = System.Drawing.Color.FromArgb(31, 78, 121);
            this.lblOption.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblOption.Size = new System.Drawing.Size(700, 34);
            this.lblOption.Text = "Phương án đang chọn: PA03 (hạng 1) – 41.850 m², điểm thích nghi 4,62";
            this.lblOption.TabIndex = 1;
            // 
            // grpMethod
            // 
            this.grpMethod.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpMethod.Size = new System.Drawing.Size(700, 167);
            this.grpMethod.TabStop = false;
            this.grpMethod.Text = "Phương pháp";
            this.grpMethod.TabIndex = 2;
            this.grpMethod.Controls.Add(this.fldMethod);
            // 
            // fldMethod
            // 
            this.fldMethod.Dock = System.Windows.Forms.DockStyle.Top;
            this.fldMethod.ColumnCount = 2;
            this.fldMethod.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.fldMethod.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.fldMethod.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.fldMethod.RowCount = 4;
            this.fldMethod.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.fldMethod.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.fldMethod.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldMethod.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.fldMethod.Size = new System.Drawing.Size(400, 137);
            this.fldMethod.TabIndex = 0;
            this.fldMethod.Controls.Add(this.rdoBuffer, 0, 0);
            this.fldMethod.SetColumnSpan(this.rdoBuffer, 2);
            this.fldMethod.Controls.Add(this.rdoRoadNetwork, 0, 1);
            this.fldMethod.SetColumnSpan(this.rdoRoadNetwork, 2);
            this.fldMethod.Controls.Add(this.lbl_numRadius, 0, 2);
            this.fldMethod.Controls.Add(this.numRadius, 1, 2);
            this.fldMethod.Controls.Add(this.lblWarning, 0, 3);
            this.fldMethod.SetColumnSpan(this.lblWarning, 2);
            // 
            // rdoBuffer
            // 
            this.rdoBuffer.AutoSize = true;
            this.rdoBuffer.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.rdoBuffer.Size = new System.Drawing.Size(231, 19);
            this.rdoBuffer.Text = "Vùng đệm (Buffer) theo bán kính";
            this.rdoBuffer.TabStop = true;
            this.rdoBuffer.Checked = true;
            this.rdoBuffer.UseVisualStyleBackColor = true;
            this.rdoBuffer.TabIndex = 0;
            // 
            // rdoRoadNetwork
            // 
            this.rdoRoadNetwork.AutoSize = true;
            this.rdoRoadNetwork.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.rdoRoadNetwork.Size = new System.Drawing.Size(427, 19);
            this.rdoRoadNetwork.Text = "Theo mạng đường giao thông không ngập (cần Network Analyst)";
            this.rdoRoadNetwork.UseVisualStyleBackColor = true;
            this.rdoRoadNetwork.TabIndex = 1;
            // 
            // lbl_numRadius
            // 
            this.lbl_numRadius.AutoSize = true;
            this.lbl_numRadius.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_numRadius.Size = new System.Drawing.Size(40, 15);
            this.lbl_numRadius.Text = "Bán kính phục vụ (m) *";
            this.lbl_numRadius.TabIndex = 2;
            // 
            // numRadius
            // 
            this.numRadius.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.numRadius.Maximum = new decimal(new int[] {100000, 0, 0, 0});
            this.numRadius.Minimum = new decimal(new int[] {0, 0, 0, 0});
            this.numRadius.Size = new System.Drawing.Size(110, 23);
            this.numRadius.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numRadius.Value = new decimal(new int[] {2000, 0, 0, 0});
            this.numRadius.TabIndex = 3;
            // 
            // lblWarning
            // 
            this.lblWarning.AutoSize = false;
            this.lblWarning.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblWarning.ForeColor = System.Drawing.Color.FromArgb(102, 102, 102);
            this.lblWarning.Size = new System.Drawing.Size(700, 22);
            this.lblWarning.Text = "⚠ Không có Network Analyst hoặc mạng đường: phương pháp này không khả dụng, hãy dùng vùng đệm.";
            this.lblWarning.TabIndex = 4;
            // 
            // grpResult
            // 
            this.grpResult.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpResult.Size = new System.Drawing.Size(700, 600);
            this.grpResult.TabStop = false;
            this.grpResult.Text = "Kết quả và so sánh với cơ sở hiện có (CoSoHienCo)";
            this.grpResult.TabIndex = 3;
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
            this.dgvResult_Metric,
            this.dgvResult_Option,
            this.dgvResult_Has,
            this.dgvResult_Diff});
            this.dgvResult.ReadOnly = true;
            this.dgvResult.RowHeadersVisible = false;
            this.dgvResult.RowTemplate.Height = 23;
            this.dgvResult.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvResult.Size = new System.Drawing.Size(700, 600);
            this.dgvResult.TabIndex = 0;
            // 
            // dgvResult_Metric
            // 
            this.dgvResult_Metric.HeaderText = "Chỉ tiêu";
            this.dgvResult_Metric.Name = "dgvResult_Metric";
            this.dgvResult_Metric.FillWeight = 190.0F;
            // 
            // dgvResult_Option
            // 
            this.dgvResult_Option.HeaderText = "Phương án PA03";
            this.dgvResult_Option.Name = "dgvResult_Option";
            this.dgvResult_Option.FillWeight = 100.0F;
            // 
            // dgvResult_Has
            // 
            this.dgvResult_Has.HeaderText = "Cơ sở hiện có";
            this.dgvResult_Has.Name = "dgvResult_Has";
            this.dgvResult_Has.FillWeight = 100.0F;
            // 
            // dgvResult_Diff
            // 
            this.dgvResult_Diff.HeaderText = "Tăng thêm";
            this.dgvResult_Diff.Name = "dgvResult_Diff";
            this.dgvResult_Diff.FillWeight = 100.0F;
            // 
            // FrmServiceArea
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(700, 600);
            this.Controls.Add(this.grpResult);
            this.Controls.Add(this.grpMethod);
            this.Controls.Add(this.lblOption);
            this.Controls.Add(this.pnlBtn);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.AcceptButton = this.btnRun;
            this.CancelButton = this.btnClose;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Name = "FrmServiceArea";
            this.Text = "Xác định phạm vi phục vụ";
            this.pnlBtn.ResumeLayout(false);
            this.pnlBtn.PerformLayout();
            this.pnlBtnL.ResumeLayout(false);
            this.pnlBtnL.PerformLayout();
            this.pnlBtnR.ResumeLayout(false);
            this.pnlBtnR.PerformLayout();
            this.grpMethod.ResumeLayout(false);
            this.grpMethod.PerformLayout();
            this.fldMethod.ResumeLayout(false);
            this.fldMethod.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numRadius)).EndInit();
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
        private System.Windows.Forms.Button btnRun;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label lblOption;
        private System.Windows.Forms.GroupBox grpMethod;
        private System.Windows.Forms.TableLayoutPanel fldMethod;
        private System.Windows.Forms.RadioButton rdoBuffer;
        private System.Windows.Forms.RadioButton rdoRoadNetwork;
        private System.Windows.Forms.Label lbl_numRadius;
        private System.Windows.Forms.NumericUpDown numRadius;
        private System.Windows.Forms.Label lblWarning;
        private System.Windows.Forms.GroupBox grpResult;
        private System.Windows.Forms.DataGridView dgvResult;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvResult_Metric;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvResult_Option;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvResult_Has;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvResult_Diff;
    }
}
