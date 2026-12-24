namespace FloodProject.Forms
{
    partial class FrmCriterion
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
            this.btnOk = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.grpInfo = new System.Windows.Forms.GroupBox();
            this.fldInfo = new System.Windows.Forms.TableLayoutPanel();
            this.lbl_txtCode = new System.Windows.Forms.Label();
            this.txtCode = new System.Windows.Forms.TextBox();
            this.lbl_cboLayer = new System.Windows.Forms.Label();
            this.cboLayer = new System.Windows.Forms.ComboBox();
            this.lbl_txtName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lbl_rdoFactorFlow = new System.Windows.Forms.Label();
            this.rdoFactorFlow = new System.Windows.Forms.FlowLayoutPanel();
            this.rdoFactor = new System.Windows.Forms.RadioButton();
            this.rdoConstraint = new System.Windows.Forms.RadioButton();
            this.lbl_rdoErrorFlow = new System.Windows.Forms.Label();
            this.rdoErrorFlow = new System.Windows.Forms.FlowLayoutPanel();
            this.rdoError = new System.Windows.Forms.RadioButton();
            this.rdoBoth = new System.Windows.Forms.RadioButton();
            this.lbl_cboStandardization = new System.Windows.Forms.Label();
            this.cboStandardization = new System.Windows.Forms.ComboBox();
            this.lbl_txtFilter = new System.Windows.Forms.Label();
            this.txtFilter = new System.Windows.Forms.TextBox();
            this.grpThreshold = new System.Windows.Forms.GroupBox();
            this.pnlThresholdBtn = new System.Windows.Forms.Panel();
            this.flwThreshold = new System.Windows.Forms.FlowLayoutPanel();
            this.btnAddRow = new System.Windows.Forms.Button();
            this.btnRemoveRow = new System.Windows.Forms.Button();
            this.dgvThreshold = new System.Windows.Forms.DataGridView();
            this.dgvThreshold_From = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvThreshold_To = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvThreshold_Score = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvThreshold)).BeginInit();
            this.pnlBtn.SuspendLayout();
            this.pnlBtnR.SuspendLayout();
            this.grpInfo.SuspendLayout();
            this.fldInfo.SuspendLayout();
            this.rdoFactorFlow.SuspendLayout();
            this.rdoErrorFlow.SuspendLayout();
            this.grpThreshold.SuspendLayout();
            this.pnlThresholdBtn.SuspendLayout();
            this.flwThreshold.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlBtn
            // 
            this.pnlBtn.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBtn.Size = new System.Drawing.Size(680, 46);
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
            this.pnlBtnR.Controls.Add(this.btnCancel);
            this.pnlBtnR.Controls.Add(this.btnOk);
            // 
            // btnOk
            // 
            this.btnOk.Size = new System.Drawing.Size(88, 28);
            this.btnOk.Text = "Lưu";
            this.btnOk.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnOk.UseVisualStyleBackColor = true;
            this.btnOk.TabIndex = 0;
            // 
            // btnCancel
            // 
            this.btnCancel.Size = new System.Drawing.Size(88, 28);
            this.btnCancel.Text = "Hủy";
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.TabIndex = 1;
            // 
            // grpInfo
            // 
            this.grpInfo.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpInfo.Size = new System.Drawing.Size(680, 207);
            this.grpInfo.TabStop = false;
            this.grpInfo.Text = "Thông tin tiêu chí";
            this.grpInfo.TabIndex = 1;
            this.grpInfo.Controls.Add(this.fldInfo);
            // 
            // fldInfo
            // 
            this.fldInfo.Dock = System.Windows.Forms.DockStyle.Top;
            this.fldInfo.ColumnCount = 4;
            this.fldInfo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 95F));
            this.fldInfo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.fldInfo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 105F));
            this.fldInfo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.fldInfo.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.fldInfo.RowCount = 5;
            this.fldInfo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldInfo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldInfo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 37F));
            this.fldInfo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldInfo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldInfo.Size = new System.Drawing.Size(400, 177);
            this.fldInfo.TabIndex = 0;
            this.fldInfo.Controls.Add(this.lbl_txtCode, 0, 0);
            this.fldInfo.Controls.Add(this.txtCode, 1, 0);
            this.fldInfo.Controls.Add(this.lbl_cboLayer, 2, 0);
            this.fldInfo.Controls.Add(this.cboLayer, 3, 0);
            this.fldInfo.Controls.Add(this.lbl_txtName, 0, 1);
            this.fldInfo.Controls.Add(this.txtName, 1, 1);
            this.fldInfo.SetColumnSpan(this.txtName, 3);
            this.fldInfo.Controls.Add(this.lbl_rdoFactorFlow, 0, 2);
            this.fldInfo.Controls.Add(this.rdoFactorFlow, 1, 2);
            this.fldInfo.Controls.Add(this.lbl_rdoErrorFlow, 2, 2);
            this.fldInfo.Controls.Add(this.rdoErrorFlow, 3, 2);
            this.fldInfo.Controls.Add(this.lbl_cboStandardization, 0, 3);
            this.fldInfo.Controls.Add(this.cboStandardization, 1, 3);
            this.fldInfo.SetColumnSpan(this.cboStandardization, 3);
            this.fldInfo.Controls.Add(this.lbl_txtFilter, 0, 4);
            this.fldInfo.Controls.Add(this.txtFilter, 1, 4);
            this.fldInfo.SetColumnSpan(this.txtFilter, 3);
            // 
            // lbl_txtCode
            // 
            this.lbl_txtCode.AutoSize = true;
            this.lbl_txtCode.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_txtCode.Size = new System.Drawing.Size(40, 15);
            this.lbl_txtCode.Text = "Mã tiêu chí *";
            this.lbl_txtCode.TabIndex = 0;
            // 
            // txtCode
            // 
            this.txtCode.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.txtCode.Size = new System.Drawing.Size(120, 23);
            this.txtCode.Text = "TC01";
            this.txtCode.TabIndex = 1;
            // 
            // lbl_cboLayer
            // 
            this.lbl_cboLayer.AutoSize = true;
            this.lbl_cboLayer.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_cboLayer.Size = new System.Drawing.Size(40, 15);
            this.lbl_cboLayer.Text = "Lớp nguồn";
            this.lbl_cboLayer.TabIndex = 2;
            // 
            // cboLayer
            // 
            this.cboLayer.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cboLayer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLayer.FormattingEnabled = true;
            this.cboLayer.Items.AddRange(new object[] {
            "GiaoThong",
            "ThuyHe",
            "DanCu",
            "VungNgapLichSu",
            "CoSoHienCo",
            "SuDungDat",
            "VungCam",
            "DEM_30m"});
            this.cboLayer.SelectedIndex = 0;
            this.cboLayer.Size = new System.Drawing.Size(121, 23);
            this.cboLayer.TabIndex = 3;
            // 
            // lbl_txtName
            // 
            this.lbl_txtName.AutoSize = true;
            this.lbl_txtName.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_txtName.Size = new System.Drawing.Size(40, 15);
            this.lbl_txtName.Text = "Tên tiêu chí *";
            this.lbl_txtName.TabIndex = 4;
            // 
            // txtName
            // 
            this.txtName.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtName.Size = new System.Drawing.Size(100, 23);
            this.txtName.Text = "Khoảng cách đến đường giao thông";
            this.txtName.TabIndex = 5;
            // 
            // lbl_rdoFactorFlow
            // 
            this.lbl_rdoFactorFlow.AutoSize = true;
            this.lbl_rdoFactorFlow.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_rdoFactorFlow.Size = new System.Drawing.Size(40, 15);
            this.lbl_rdoFactorFlow.Text = "Loại tiêu chí *";
            this.lbl_rdoFactorFlow.TabIndex = 6;
            // 
            // rdoFactorFlow
            // 
            this.rdoFactorFlow.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.rdoFactorFlow.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
            this.rdoFactorFlow.WrapContents = false;
            this.rdoFactorFlow.Size = new System.Drawing.Size(300, 29);
            this.rdoFactorFlow.TabIndex = 7;
            this.rdoFactorFlow.Controls.Add(this.rdoFactor);
            this.rdoFactorFlow.Controls.Add(this.rdoConstraint);
            // 
            // rdoFactor
            // 
            this.rdoFactor.AutoSize = true;
            this.rdoFactor.Size = new System.Drawing.Size(63, 19);
            this.rdoFactor.Text = "Nhân tố";
            this.rdoFactor.TabStop = true;
            this.rdoFactor.Checked = true;
            this.rdoFactor.UseVisualStyleBackColor = true;
            this.rdoFactor.TabIndex = 0;
            // 
            // rdoConstraint
            // 
            this.rdoConstraint.AutoSize = true;
            this.rdoConstraint.Size = new System.Drawing.Size(77, 19);
            this.rdoConstraint.Text = "Ràng buộc";
            this.rdoConstraint.UseVisualStyleBackColor = true;
            this.rdoConstraint.TabIndex = 1;
            // 
            // lbl_rdoErrorFlow
            // 
            this.lbl_rdoErrorFlow.AutoSize = true;
            this.lbl_rdoErrorFlow.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_rdoErrorFlow.Size = new System.Drawing.Size(40, 15);
            this.lbl_rdoErrorFlow.Text = "Chiều tác động";
            this.lbl_rdoErrorFlow.TabIndex = 8;
            // 
            // rdoErrorFlow
            // 
            this.rdoErrorFlow.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.rdoErrorFlow.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
            this.rdoErrorFlow.WrapContents = false;
            this.rdoErrorFlow.Size = new System.Drawing.Size(300, 29);
            this.rdoErrorFlow.TabIndex = 9;
            this.rdoErrorFlow.Controls.Add(this.rdoError);
            this.rdoErrorFlow.Controls.Add(this.rdoBoth);
            // 
            // rdoError
            // 
            this.rdoError.AutoSize = true;
            this.rdoError.Size = new System.Drawing.Size(105, 19);
            this.rdoError.Text = "Lợi (Benefit)";
            this.rdoError.UseVisualStyleBackColor = true;
            this.rdoError.TabIndex = 0;
            // 
            // rdoBoth
            // 
            this.rdoBoth.AutoSize = true;
            this.rdoBoth.Size = new System.Drawing.Size(84, 19);
            this.rdoBoth.Text = "Hại (Cost)";
            this.rdoBoth.TabStop = true;
            this.rdoBoth.Checked = true;
            this.rdoBoth.UseVisualStyleBackColor = true;
            this.rdoBoth.TabIndex = 1;
            // 
            // lbl_cboStandardization
            // 
            this.lbl_cboStandardization.AutoSize = true;
            this.lbl_cboStandardization.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_cboStandardization.Size = new System.Drawing.Size(40, 15);
            this.lbl_cboStandardization.Text = "Chuẩn hóa *";
            this.lbl_cboStandardization.TabIndex = 10;
            // 
            // cboStandardization
            // 
            this.cboStandardization.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cboStandardization.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboStandardization.FormattingEnabled = true;
            this.cboStandardization.Items.AddRange(new object[] {
            "Phân loại lại theo bảng ngưỡng (Reclassify)",
            "Chuẩn hóa tuyến tính Min–Max"});
            this.cboStandardization.SelectedIndex = 0;
            this.cboStandardization.Size = new System.Drawing.Size(121, 23);
            this.cboStandardization.TabIndex = 11;
            // 
            // lbl_txtFilter
            // 
            this.lbl_txtFilter.AutoSize = true;
            this.lbl_txtFilter.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_txtFilter.Size = new System.Drawing.Size(40, 15);
            this.lbl_txtFilter.Text = "Điều kiện lọc";
            this.lbl_txtFilter.TabIndex = 12;
            // 
            // txtFilter
            // 
            this.txtFilter.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtFilter.Size = new System.Drawing.Size(100, 23);
            this.txtFilter.Text = "";
            this.txtFilter.TabIndex = 13;
            // 
            // grpThreshold
            // 
            this.grpThreshold.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpThreshold.Size = new System.Drawing.Size(680, 230);
            this.grpThreshold.TabStop = false;
            this.grpThreshold.Text = "Bảng ngưỡng (Reclassify) – khoảng liên tục, không chồng lấn, điểm 1–5";
            this.grpThreshold.TabIndex = 2;
            this.grpThreshold.Controls.Add(this.dgvThreshold);
            this.grpThreshold.Controls.Add(this.pnlThresholdBtn);
            // 
            // pnlThresholdBtn
            // 
            this.pnlThresholdBtn.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlThresholdBtn.Size = new System.Drawing.Size(680, 38);
            this.pnlThresholdBtn.TabIndex = 0;
            this.pnlThresholdBtn.Controls.Add(this.flwThreshold);
            // 
            // flwThreshold
            // 
            this.flwThreshold.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flwThreshold.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
            this.flwThreshold.WrapContents = false;
            this.flwThreshold.Padding = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.flwThreshold.Size = new System.Drawing.Size(300, 27);
            this.flwThreshold.TabIndex = 0;
            this.flwThreshold.Controls.Add(this.btnAddRow);
            this.flwThreshold.Controls.Add(this.btnRemoveRow);
            // 
            // btnAddRow
            // 
            this.btnAddRow.Size = new System.Drawing.Size(95, 28);
            this.btnAddRow.Text = "Thêm dòng";
            this.btnAddRow.UseVisualStyleBackColor = true;
            this.btnAddRow.TabIndex = 0;
            // 
            // btnRemoveRow
            // 
            this.btnRemoveRow.Size = new System.Drawing.Size(95, 28);
            this.btnRemoveRow.Text = "Xóa dòng";
            this.btnRemoveRow.UseVisualStyleBackColor = true;
            this.btnRemoveRow.TabIndex = 1;
            // 
            // dgvThreshold
            // 
            this.dgvThreshold.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvThreshold.AllowUserToAddRows = false;
            this.dgvThreshold.AllowUserToDeleteRows = false;
            this.dgvThreshold.AllowUserToResizeRows = false;
            this.dgvThreshold.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvThreshold.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvThreshold.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvThreshold.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dgvThreshold_From,
            this.dgvThreshold_To,
            this.dgvThreshold_Score});
            this.dgvThreshold.RowHeadersVisible = false;
            this.dgvThreshold.RowTemplate.Height = 23;
            this.dgvThreshold.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvThreshold.Size = new System.Drawing.Size(680, 452);
            this.dgvThreshold.TabIndex = 1;
            // 
            // dgvThreshold_From
            // 
            this.dgvThreshold_From.HeaderText = "Từ (m)";
            this.dgvThreshold_From.Name = "dgvThreshold_From";
            this.dgvThreshold_From.FillWeight = 100.0F;
            // 
            // dgvThreshold_To
            // 
            this.dgvThreshold_To.HeaderText = "Đến (m)";
            this.dgvThreshold_To.Name = "dgvThreshold_To";
            this.dgvThreshold_To.FillWeight = 100.0F;
            // 
            // dgvThreshold_Score
            // 
            this.dgvThreshold_Score.HeaderText = "Điểm (1–5)";
            this.dgvThreshold_Score.Name = "dgvThreshold_Score";
            this.dgvThreshold_Score.FillWeight = 80.0F;
            // 
            // FrmCriterion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(680, 483);
            this.Controls.Add(this.grpThreshold);
            this.Controls.Add(this.grpInfo);
            this.Controls.Add(this.pnlBtn);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.AcceptButton = this.btnOk;
            this.CancelButton = this.btnCancel;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Name = "FrmCriterion";
            this.Text = "Thêm tiêu chí";
            this.pnlBtn.ResumeLayout(false);
            this.pnlBtn.PerformLayout();
            this.pnlBtnR.ResumeLayout(false);
            this.pnlBtnR.PerformLayout();
            this.grpInfo.ResumeLayout(false);
            this.grpInfo.PerformLayout();
            this.fldInfo.ResumeLayout(false);
            this.fldInfo.PerformLayout();
            this.rdoFactorFlow.ResumeLayout(false);
            this.rdoFactorFlow.PerformLayout();
            this.rdoErrorFlow.ResumeLayout(false);
            this.rdoErrorFlow.PerformLayout();
            this.grpThreshold.ResumeLayout(false);
            this.grpThreshold.PerformLayout();
            this.pnlThresholdBtn.ResumeLayout(false);
            this.pnlThresholdBtn.PerformLayout();
            this.flwThreshold.ResumeLayout(false);
            this.flwThreshold.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvThreshold)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlBtn;
        private System.Windows.Forms.FlowLayoutPanel pnlBtnR;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.GroupBox grpInfo;
        private System.Windows.Forms.TableLayoutPanel fldInfo;
        private System.Windows.Forms.Label lbl_txtCode;
        private System.Windows.Forms.TextBox txtCode;
        private System.Windows.Forms.Label lbl_cboLayer;
        private System.Windows.Forms.ComboBox cboLayer;
        private System.Windows.Forms.Label lbl_txtName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lbl_rdoFactorFlow;
        private System.Windows.Forms.FlowLayoutPanel rdoFactorFlow;
        private System.Windows.Forms.RadioButton rdoFactor;
        private System.Windows.Forms.RadioButton rdoConstraint;
        private System.Windows.Forms.Label lbl_rdoErrorFlow;
        private System.Windows.Forms.FlowLayoutPanel rdoErrorFlow;
        private System.Windows.Forms.RadioButton rdoError;
        private System.Windows.Forms.RadioButton rdoBoth;
        private System.Windows.Forms.Label lbl_cboStandardization;
        private System.Windows.Forms.ComboBox cboStandardization;
        private System.Windows.Forms.Label lbl_txtFilter;
        private System.Windows.Forms.TextBox txtFilter;
        private System.Windows.Forms.GroupBox grpThreshold;
        private System.Windows.Forms.Panel pnlThresholdBtn;
        private System.Windows.Forms.FlowLayoutPanel flwThreshold;
        private System.Windows.Forms.Button btnAddRow;
        private System.Windows.Forms.Button btnRemoveRow;
        private System.Windows.Forms.DataGridView dgvThreshold;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvThreshold_From;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvThreshold_To;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvThreshold_Score;
    }
}
