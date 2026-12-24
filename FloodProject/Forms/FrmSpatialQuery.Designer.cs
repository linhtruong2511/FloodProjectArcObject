namespace FloodProject.Forms
{
    partial class FrmSpatialQuery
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
            this.btnClose = new System.Windows.Forms.Button();
            this.btnApply = new System.Windows.Forms.Button();
            this.pnlBtnL = new System.Windows.Forms.FlowLayoutPanel();
            this.btnExport = new System.Windows.Forms.Button();
            this.grpLocation = new System.Windows.Forms.GroupBox();
            this.fldLocation = new System.Windows.Forms.TableLayoutPanel();
            this.lbl_cboTarget = new System.Windows.Forms.Label();
            this.cboTarget = new System.Windows.Forms.ComboBox();
            this.lbl_cboRelation = new System.Windows.Forms.Label();
            this.cboRelation = new System.Windows.Forms.ComboBox();
            this.lbl_cboSource = new System.Windows.Forms.Label();
            this.cboSource = new System.Windows.Forms.ComboBox();
            this.lbl_numD = new System.Windows.Forms.Label();
            this.numD = new System.Windows.Forms.NumericUpDown();
            this.lbl_cboMode = new System.Windows.Forms.Label();
            this.cboMode = new System.Windows.Forms.ComboBox();
            this.grpAttributes = new System.Windows.Forms.GroupBox();
            this.pnlProps = new System.Windows.Forms.Panel();
            this.txtExpression = new System.Windows.Forms.TextBox();
            this.btnBuildExpression = new System.Windows.Forms.Button();
            this.pnlResult = new System.Windows.Forms.Panel();
            this.lblResult = new System.Windows.Forms.Label();
            this.pnlBtn.SuspendLayout();
            this.pnlBtnR.SuspendLayout();
            this.pnlBtnL.SuspendLayout();
            this.grpLocation.SuspendLayout();
            this.fldLocation.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numD)).BeginInit();
            this.grpAttributes.SuspendLayout();
            this.pnlProps.SuspendLayout();
            this.pnlResult.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlBtn
            // 
            this.pnlBtn.Controls.Add(this.pnlBtnR);
            this.pnlBtn.Controls.Add(this.pnlBtnL);
            this.pnlBtn.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBtn.Location = new System.Drawing.Point(0, 347);
            this.pnlBtn.Name = "pnlBtn";
            this.pnlBtn.Size = new System.Drawing.Size(560, 46);
            this.pnlBtn.TabIndex = 0;
            // 
            // pnlBtnR
            // 
            this.pnlBtnR.Controls.Add(this.btnClose);
            this.pnlBtnR.Controls.Add(this.btnApply);
            this.pnlBtnR.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBtnR.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.pnlBtnR.Location = new System.Drawing.Point(148, 0);
            this.pnlBtnR.Name = "pnlBtnR";
            this.pnlBtnR.Padding = new System.Windows.Forms.Padding(0, 8, 8, 0);
            this.pnlBtnR.Size = new System.Drawing.Size(412, 46);
            this.pnlBtnR.TabIndex = 1;
            this.pnlBtnR.WrapContents = false;
            // 
            // btnClose
            // 
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.Location = new System.Drawing.Point(313, 11);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(88, 28);
            this.btnClose.TabIndex = 1;
            this.btnClose.Text = "Đóng";
            this.btnClose.UseVisualStyleBackColor = true;
            // 
            // btnApply
            // 
            this.btnApply.Location = new System.Drawing.Point(219, 11);
            this.btnApply.Name = "btnApply";
            this.btnApply.Size = new System.Drawing.Size(88, 28);
            this.btnApply.TabIndex = 0;
            this.btnApply.Text = "Áp dụng";
            this.btnApply.UseVisualStyleBackColor = true;
            // 
            // pnlBtnL
            // 
            this.pnlBtnL.Controls.Add(this.btnExport);
            this.pnlBtnL.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlBtnL.Location = new System.Drawing.Point(0, 0);
            this.pnlBtnL.Name = "pnlBtnL";
            this.pnlBtnL.Padding = new System.Windows.Forms.Padding(8, 8, 0, 0);
            this.pnlBtnL.Size = new System.Drawing.Size(148, 46);
            this.pnlBtnL.TabIndex = 0;
            this.pnlBtnL.WrapContents = false;
            // 
            // btnExport
            // 
            this.btnExport.Location = new System.Drawing.Point(11, 11);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(130, 28);
            this.btnExport.TabIndex = 0;
            this.btnExport.Text = "Xuất kết quả (KK)";
            this.btnExport.UseVisualStyleBackColor = true;
            // 
            // grpLocation
            // 
            this.grpLocation.Controls.Add(this.fldLocation);
            this.grpLocation.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpLocation.Location = new System.Drawing.Point(0, 0);
            this.grpLocation.Name = "grpLocation";
            this.grpLocation.Size = new System.Drawing.Size(560, 201);
            this.grpLocation.TabIndex = 1;
            this.grpLocation.TabStop = false;
            this.grpLocation.Text = "Quan hệ không gian";
            // 
            // fldLocation
            // 
            this.fldLocation.ColumnCount = 2;
            this.fldLocation.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 130F));
            this.fldLocation.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.fldLocation.Controls.Add(this.lbl_cboTarget, 0, 0);
            this.fldLocation.Controls.Add(this.cboTarget, 1, 0);
            this.fldLocation.Controls.Add(this.lbl_cboRelation, 0, 1);
            this.fldLocation.Controls.Add(this.cboRelation, 1, 1);
            this.fldLocation.Controls.Add(this.lbl_cboSource, 0, 2);
            this.fldLocation.Controls.Add(this.cboSource, 1, 2);
            this.fldLocation.Controls.Add(this.lbl_numD, 0, 3);
            this.fldLocation.Controls.Add(this.numD, 1, 3);
            this.fldLocation.Controls.Add(this.lbl_cboMode, 0, 4);
            this.fldLocation.Controls.Add(this.cboMode, 1, 4);
            this.fldLocation.Dock = System.Windows.Forms.DockStyle.Top;
            this.fldLocation.Location = new System.Drawing.Point(3, 19);
            this.fldLocation.Name = "fldLocation";
            this.fldLocation.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.fldLocation.RowCount = 5;
            this.fldLocation.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldLocation.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldLocation.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldLocation.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldLocation.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldLocation.Size = new System.Drawing.Size(554, 171);
            this.fldLocation.TabIndex = 0;
            // 
            // lbl_cboTarget
            // 
            this.lbl_cboTarget.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_cboTarget.AutoSize = true;
            this.lbl_cboTarget.Location = new System.Drawing.Point(13, 16);
            this.lbl_cboTarget.Name = "lbl_cboTarget";
            this.lbl_cboTarget.Size = new System.Drawing.Size(61, 15);
            this.lbl_cboTarget.TabIndex = 0;
            this.lbl_cboTarget.Text = "Lớp đích *";
            // 
            // cboTarget
            // 
            this.cboTarget.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cboTarget.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTarget.FormattingEnabled = true;
            this.cboTarget.Items.AddRange(new object[] {
            "DanCu",
            "GiaoThong",
            "CoSoHienCo"});
            this.cboTarget.Location = new System.Drawing.Point(143, 13);
            this.cboTarget.Name = "cboTarget";
            this.cboTarget.Size = new System.Drawing.Size(398, 23);
            this.cboTarget.TabIndex = 1;
            // 
            // lbl_cboRelation
            // 
            this.lbl_cboRelation.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_cboRelation.AutoSize = true;
            this.lbl_cboRelation.Location = new System.Drawing.Point(13, 47);
            this.lbl_cboRelation.Name = "lbl_cboRelation";
            this.lbl_cboRelation.Size = new System.Drawing.Size(60, 15);
            this.lbl_cboRelation.TabIndex = 2;
            this.lbl_cboRelation.Text = "Quan hệ *";
            // 
            // cboRelation
            // 
            this.cboRelation.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cboRelation.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboRelation.FormattingEnabled = true;
            this.cboRelation.Items.AddRange(new object[] {
            "Giao nhau",
            "Nằm trong",
            "Chứa",
            "Tiếp giáp",
            "Trong khoảng cách"});
            this.cboRelation.Location = new System.Drawing.Point(143, 44);
            this.cboRelation.Name = "cboRelation";
            this.cboRelation.Size = new System.Drawing.Size(398, 23);
            this.cboRelation.TabIndex = 3;
            // 
            // lbl_cboSource
            // 
            this.lbl_cboSource.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_cboSource.AutoSize = true;
            this.lbl_cboSource.Location = new System.Drawing.Point(13, 78);
            this.lbl_cboSource.Name = "lbl_cboSource";
            this.lbl_cboSource.Size = new System.Drawing.Size(73, 15);
            this.lbl_cboSource.TabIndex = 4;
            this.lbl_cboSource.Text = "Lớp nguồn *";
            // 
            // cboSource
            // 
            this.cboSource.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cboSource.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSource.FormattingEnabled = true;
            this.cboSource.Items.AddRange(new object[] {
            "VungNgapLichSu",
            "ThuyHe",
            "RanhGioiNghienCuu"});
            this.cboSource.Location = new System.Drawing.Point(143, 75);
            this.cboSource.Name = "cboSource";
            this.cboSource.Size = new System.Drawing.Size(398, 23);
            this.cboSource.TabIndex = 5;
            // 
            // lbl_numD
            // 
            this.lbl_numD.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_numD.AutoSize = true;
            this.lbl_numD.Location = new System.Drawing.Point(13, 109);
            this.lbl_numD.Name = "lbl_numD";
            this.lbl_numD.Size = new System.Drawing.Size(116, 15);
            this.lbl_numD.TabIndex = 6;
            this.lbl_numD.Text = "Khoảng cách d (m) *";
            // 
            // numD
            // 
            this.numD.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.numD.DecimalPlaces = 1;
            this.numD.Location = new System.Drawing.Point(143, 105);
            this.numD.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.numD.Name = "numD";
            this.numD.Size = new System.Drawing.Size(120, 23);
            this.numD.TabIndex = 7;
            this.numD.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numD.Value = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            // 
            // lbl_cboMode
            // 
            this.lbl_cboMode.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_cboMode.AutoSize = true;
            this.lbl_cboMode.Location = new System.Drawing.Point(13, 140);
            this.lbl_cboMode.Name = "lbl_cboMode";
            this.lbl_cboMode.Size = new System.Drawing.Size(83, 15);
            this.lbl_cboMode.TabIndex = 8;
            this.lbl_cboMode.Text = "Chế độ chọn *";
            // 
            // cboMode
            // 
            this.cboMode.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cboMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMode.FormattingEnabled = true;
            this.cboMode.Items.AddRange(new object[] {
            "Chọn mới",
            "Thêm vào tập chọn",
            "Bớt khỏi tập chọn",
            "Chọn trong tập đang chọn"});
            this.cboMode.Location = new System.Drawing.Point(143, 137);
            this.cboMode.Name = "cboMode";
            this.cboMode.Size = new System.Drawing.Size(398, 23);
            this.cboMode.TabIndex = 9;
            // 
            // grpAttributes
            // 
            this.grpAttributes.Controls.Add(this.pnlProps);
            this.grpAttributes.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpAttributes.Location = new System.Drawing.Point(0, 201);
            this.grpAttributes.Name = "grpAttributes";
            this.grpAttributes.Size = new System.Drawing.Size(560, 110);
            this.grpAttributes.TabIndex = 2;
            this.grpAttributes.TabStop = false;
            this.grpAttributes.Text = "Điều kiện thuộc tính (chế độ Kết hợp)";
            // 
            // pnlProps
            // 
            this.pnlProps.Controls.Add(this.txtExpression);
            this.pnlProps.Controls.Add(this.btnBuildExpression);
            this.pnlProps.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlProps.Location = new System.Drawing.Point(3, 19);
            this.pnlProps.Name = "pnlProps";
            this.pnlProps.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
            this.pnlProps.Size = new System.Drawing.Size(554, 88);
            this.pnlProps.TabIndex = 0;
            // 
            // txtExpression
            // 
            this.txtExpression.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtExpression.Location = new System.Drawing.Point(8, 4);
            this.txtExpression.Multiline = true;
            this.txtExpression.Name = "txtExpression";
            this.txtExpression.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtExpression.Size = new System.Drawing.Size(538, 52);
            this.txtExpression.TabIndex = 1;
            this.txtExpression.Text = "SoHo > 100";
            // 
            // btnBuildExpression
            // 
            this.btnBuildExpression.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnBuildExpression.Location = new System.Drawing.Point(8, 56);
            this.btnBuildExpression.Name = "btnBuildExpression";
            this.btnBuildExpression.Size = new System.Drawing.Size(538, 28);
            this.btnBuildExpression.TabIndex = 0;
            this.btnBuildExpression.Text = "Trình tạo biểu thức…";
            this.btnBuildExpression.UseVisualStyleBackColor = true;
            // 
            // pnlResult
            // 
            this.pnlResult.Controls.Add(this.lblResult);
            this.pnlResult.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlResult.Location = new System.Drawing.Point(0, 311);
            this.pnlResult.Name = "pnlResult";
            this.pnlResult.Padding = new System.Windows.Forms.Padding(10, 0, 8, 0);
            this.pnlResult.Size = new System.Drawing.Size(560, 36);
            this.pnlResult.TabIndex = 3;
            // 
            // lblResult
            // 
            this.lblResult.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblResult.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            this.lblResult.Location = new System.Drawing.Point(10, 0);
            this.lblResult.Name = "lblResult";
            this.lblResult.Size = new System.Drawing.Size(542, 36);
            this.lblResult.TabIndex = 0;
            this.lblResult.Text = "Kết quả: 37 đối tượng DanCu cách VungNgapLichSu ≤ 1.000 m và SoHo > 100";
            this.lblResult.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // FrmSpatialQuery
            // 
            this.AcceptButton = this.btnApply;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnClose;
            this.ClientSize = new System.Drawing.Size(560, 393);
            this.Controls.Add(this.pnlResult);
            this.Controls.Add(this.grpAttributes);
            this.Controls.Add(this.grpLocation);
            this.Controls.Add(this.pnlBtn);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
            this.Name = "FrmSpatialQuery";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Truy vấn theo vị trí";
            this.pnlBtn.ResumeLayout(false);
            this.pnlBtnR.ResumeLayout(false);
            this.pnlBtnL.ResumeLayout(false);
            this.grpLocation.ResumeLayout(false);
            this.fldLocation.ResumeLayout(false);
            this.fldLocation.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numD)).EndInit();
            this.grpAttributes.ResumeLayout(false);
            this.pnlProps.ResumeLayout(false);
            this.pnlProps.PerformLayout();
            this.pnlResult.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlBtn;
        private System.Windows.Forms.FlowLayoutPanel pnlBtnL;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.FlowLayoutPanel pnlBtnR;
        private System.Windows.Forms.Button btnApply;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.GroupBox grpLocation;
        private System.Windows.Forms.TableLayoutPanel fldLocation;
        private System.Windows.Forms.Label lbl_cboTarget;
        private System.Windows.Forms.ComboBox cboTarget;
        private System.Windows.Forms.Label lbl_cboRelation;
        private System.Windows.Forms.ComboBox cboRelation;
        private System.Windows.Forms.Label lbl_cboSource;
        private System.Windows.Forms.ComboBox cboSource;
        private System.Windows.Forms.Label lbl_numD;
        private System.Windows.Forms.NumericUpDown numD;
        private System.Windows.Forms.Label lbl_cboMode;
        private System.Windows.Forms.ComboBox cboMode;
        private System.Windows.Forms.GroupBox grpAttributes;
        private System.Windows.Forms.Panel pnlProps;
        private System.Windows.Forms.Button btnBuildExpression;
        private System.Windows.Forms.TextBox txtExpression;
        private System.Windows.Forms.Panel pnlResult;
        private System.Windows.Forms.Label lblResult;
    }
}
