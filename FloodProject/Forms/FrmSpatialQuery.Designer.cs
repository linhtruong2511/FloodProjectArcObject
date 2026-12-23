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
            this.pnlBtnL = new System.Windows.Forms.FlowLayoutPanel();
            this.btnExport = new System.Windows.Forms.Button();
            this.pnlBtnR = new System.Windows.Forms.FlowLayoutPanel();
            this.btnApply = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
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
            this.btnBuildExpression = new System.Windows.Forms.Button();
            this.txtExpression = new System.Windows.Forms.TextBox();
            this.pnlResult = new System.Windows.Forms.Panel();
            this.lblResult = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.numD)).BeginInit();
            this.pnlBtn.SuspendLayout();
            this.pnlBtnL.SuspendLayout();
            this.pnlBtnR.SuspendLayout();
            this.grpLocation.SuspendLayout();
            this.fldLocation.SuspendLayout();
            this.grpAttributes.SuspendLayout();
            this.pnlProps.SuspendLayout();
            this.pnlResult.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlBtn
            // 
            this.pnlBtn.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBtn.Size = new System.Drawing.Size(560, 46);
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
            this.pnlBtnL.Size = new System.Drawing.Size(148, 27);
            this.pnlBtnL.TabIndex = 0;
            this.pnlBtnL.Controls.Add(this.btnExport);
            // 
            // btnExport
            // 
            this.btnExport.Size = new System.Drawing.Size(130, 28);
            this.btnExport.Text = "Xuất kết quả (KK)";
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
            this.pnlBtnR.Controls.Add(this.btnApply);
            // 
            // btnApply
            // 
            this.btnApply.Size = new System.Drawing.Size(88, 28);
            this.btnApply.Text = "Áp dụng";
            this.btnApply.UseVisualStyleBackColor = true;
            this.btnApply.TabIndex = 0;
            // 
            // btnClose
            // 
            this.btnClose.Size = new System.Drawing.Size(88, 28);
            this.btnClose.Text = "Đóng";
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.TabIndex = 1;
            // 
            // grpLocation
            // 
            this.grpLocation.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpLocation.Size = new System.Drawing.Size(560, 201);
            this.grpLocation.TabStop = false;
            this.grpLocation.Text = "Quan hệ không gian";
            this.grpLocation.TabIndex = 1;
            this.grpLocation.Controls.Add(this.fldLocation);
            // 
            // fldLocation
            // 
            this.fldLocation.Dock = System.Windows.Forms.DockStyle.Top;
            this.fldLocation.ColumnCount = 2;
            this.fldLocation.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 130F));
            this.fldLocation.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.fldLocation.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.fldLocation.RowCount = 5;
            this.fldLocation.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldLocation.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldLocation.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldLocation.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldLocation.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldLocation.Size = new System.Drawing.Size(400, 171);
            this.fldLocation.TabIndex = 0;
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
            // 
            // lbl_cboTarget
            // 
            this.lbl_cboTarget.AutoSize = true;
            this.lbl_cboTarget.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_cboTarget.Size = new System.Drawing.Size(40, 15);
            this.lbl_cboTarget.Text = "Lớp đích *";
            this.lbl_cboTarget.TabIndex = 0;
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
            this.cboTarget.SelectedIndex = 0;
            this.cboTarget.Size = new System.Drawing.Size(121, 23);
            this.cboTarget.TabIndex = 1;
            // 
            // lbl_cboRelation
            // 
            this.lbl_cboRelation.AutoSize = true;
            this.lbl_cboRelation.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_cboRelation.Size = new System.Drawing.Size(40, 15);
            this.lbl_cboRelation.Text = "Quan hệ *";
            this.lbl_cboRelation.TabIndex = 2;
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
            this.cboRelation.SelectedIndex = 4;
            this.cboRelation.Size = new System.Drawing.Size(121, 23);
            this.cboRelation.TabIndex = 3;
            // 
            // lbl_cboSource
            // 
            this.lbl_cboSource.AutoSize = true;
            this.lbl_cboSource.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_cboSource.Size = new System.Drawing.Size(40, 15);
            this.lbl_cboSource.Text = "Lớp nguồn *";
            this.lbl_cboSource.TabIndex = 4;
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
            this.cboSource.SelectedIndex = 0;
            this.cboSource.Size = new System.Drawing.Size(121, 23);
            this.cboSource.TabIndex = 5;
            // 
            // lbl_numD
            // 
            this.lbl_numD.AutoSize = true;
            this.lbl_numD.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_numD.Size = new System.Drawing.Size(40, 15);
            this.lbl_numD.Text = "Khoảng cách d (m) *";
            this.lbl_numD.TabIndex = 6;
            // 
            // numD
            // 
            this.numD.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.numD.DecimalPlaces = 1;
            this.numD.Maximum = new decimal(new int[] {1000000, 0, 0, 0});
            this.numD.Minimum = new decimal(new int[] {0, 0, 0, 0});
            this.numD.Size = new System.Drawing.Size(120, 23);
            this.numD.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numD.Value = new decimal(new int[] {1000, 0, 0, 0});
            this.numD.TabIndex = 7;
            // 
            // lbl_cboMode
            // 
            this.lbl_cboMode.AutoSize = true;
            this.lbl_cboMode.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_cboMode.Size = new System.Drawing.Size(40, 15);
            this.lbl_cboMode.Text = "Chế độ chọn *";
            this.lbl_cboMode.TabIndex = 8;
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
            this.cboMode.SelectedIndex = 0;
            this.cboMode.Size = new System.Drawing.Size(121, 23);
            this.cboMode.TabIndex = 9;
            // 
            // grpAttributes
            // 
            this.grpAttributes.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpAttributes.Size = new System.Drawing.Size(560, 110);
            this.grpAttributes.TabStop = false;
            this.grpAttributes.Text = "Điều kiện thuộc tính (chế độ Kết hợp)";
            this.grpAttributes.TabIndex = 2;
            this.grpAttributes.Controls.Add(this.pnlProps);
            // 
            // pnlProps
            // 
            this.pnlProps.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlProps.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
            this.pnlProps.Size = new System.Drawing.Size(560, 393);
            this.pnlProps.TabIndex = 0;
            this.pnlProps.Controls.Add(this.txtExpression);
            this.pnlProps.Controls.Add(this.btnBuildExpression);
            // 
            // btnBuildExpression
            // 
            this.btnBuildExpression.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnBuildExpression.Size = new System.Drawing.Size(160, 28);
            this.btnBuildExpression.Text = "Trình tạo biểu thức…";
            this.btnBuildExpression.UseVisualStyleBackColor = true;
            this.btnBuildExpression.TabIndex = 0;
            // 
            // txtExpression
            // 
            this.txtExpression.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtExpression.Multiline = true;
            this.txtExpression.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtExpression.Size = new System.Drawing.Size(100, 23);
            this.txtExpression.Text = "SoHo > 100";
            this.txtExpression.TabIndex = 1;
            // 
            // pnlResult
            // 
            this.pnlResult.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlResult.Padding = new System.Windows.Forms.Padding(10, 0, 8, 0);
            this.pnlResult.Size = new System.Drawing.Size(560, 36);
            this.pnlResult.TabIndex = 3;
            this.pnlResult.Controls.Add(this.lblResult);
            // 
            // lblResult
            // 
            this.lblResult.AutoSize = false;
            this.lblResult.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblResult.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblResult.ForeColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this.lblResult.Size = new System.Drawing.Size(560, 393);
            this.lblResult.Text = "Kết quả: 37 đối tượng DanCu cách VungNgapLichSu ≤ 1.000 m và SoHo > 100";
            this.lblResult.TabIndex = 0;
            // 
            // FrmSpatialQuery
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(560, 393);
            this.Controls.Add(this.pnlResult);
            this.Controls.Add(this.grpAttributes);
            this.Controls.Add(this.grpLocation);
            this.Controls.Add(this.pnlBtn);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.AcceptButton = this.btnApply;
            this.CancelButton = this.btnClose;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Name = "FrmSpatialQuery";
            this.Text = "Truy vấn theo vị trí";
            this.pnlBtn.ResumeLayout(false);
            this.pnlBtn.PerformLayout();
            this.pnlBtnL.ResumeLayout(false);
            this.pnlBtnL.PerformLayout();
            this.pnlBtnR.ResumeLayout(false);
            this.pnlBtnR.PerformLayout();
            this.grpLocation.ResumeLayout(false);
            this.grpLocation.PerformLayout();
            this.fldLocation.ResumeLayout(false);
            this.fldLocation.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numD)).EndInit();
            this.grpAttributes.ResumeLayout(false);
            this.grpAttributes.PerformLayout();
            this.pnlProps.ResumeLayout(false);
            this.pnlProps.PerformLayout();
            this.pnlResult.ResumeLayout(false);
            this.pnlResult.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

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
