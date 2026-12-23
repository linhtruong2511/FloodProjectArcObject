namespace FloodProject.Forms
{
    partial class FrmAttributeQuery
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
            this.btnValidate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnResults = new System.Windows.Forms.Button();
            this.btnExport = new System.Windows.Forms.Button();
            this.pnlBtnR = new System.Windows.Forms.FlowLayoutPanel();
            this.btnApply = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.fldLayer = new System.Windows.Forms.TableLayoutPanel();
            this.lbl_cboLayer = new System.Windows.Forms.Label();
            this.cboLayer = new System.Windows.Forms.ComboBox();
            this.lbl_cboMode = new System.Windows.Forms.Label();
            this.cboMode = new System.Windows.Forms.ComboBox();
            this.pnlTop = new System.Windows.Forms.Panel();
            this.grpField = new System.Windows.Forms.GroupBox();
            this.lstFields = new System.Windows.Forms.ListBox();
            this.grpValues = new System.Windows.Forms.GroupBox();
            this.pnlGetValues = new System.Windows.Forms.Panel();
            this.btnGetValues = new System.Windows.Forms.Button();
            this.lstValues = new System.Windows.Forms.ListBox();
            this.grpOperators = new System.Windows.Forms.GroupBox();
            this.flwOperators = new System.Windows.Forms.FlowLayoutPanel();
            this.btnOpEq = new System.Windows.Forms.Button();
            this.btnOpNe = new System.Windows.Forms.Button();
            this.btnOpGt = new System.Windows.Forms.Button();
            this.btnOpGe = new System.Windows.Forms.Button();
            this.btnOpLt = new System.Windows.Forms.Button();
            this.btnOpLe = new System.Windows.Forms.Button();
            this.btnOpLike = new System.Windows.Forms.Button();
            this.btnOpAnd = new System.Windows.Forms.Button();
            this.btnOpOr = new System.Windows.Forms.Button();
            this.btnOpNot = new System.Windows.Forms.Button();
            this.btnOpIn = new System.Windows.Forms.Button();
            this.btnOpNull = new System.Windows.Forms.Button();
            this.grpExpression = new System.Windows.Forms.GroupBox();
            this.txtExpression = new System.Windows.Forms.TextBox();
            this.pnlResult = new System.Windows.Forms.Panel();
            this.lblResult = new System.Windows.Forms.Label();
            this.pnlBtn.SuspendLayout();
            this.pnlBtnL.SuspendLayout();
            this.pnlBtnR.SuspendLayout();
            this.fldLayer.SuspendLayout();
            this.pnlTop.SuspendLayout();
            this.grpField.SuspendLayout();
            this.grpValues.SuspendLayout();
            this.pnlGetValues.SuspendLayout();
            this.grpOperators.SuspendLayout();
            this.flwOperators.SuspendLayout();
            this.grpExpression.SuspendLayout();
            this.pnlResult.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlBtn
            // 
            this.pnlBtn.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBtn.Size = new System.Drawing.Size(720, 46);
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
            this.pnlBtnL.Size = new System.Drawing.Size(462, 27);
            this.pnlBtnL.TabIndex = 0;
            this.pnlBtnL.Controls.Add(this.btnValidate);
            this.pnlBtnL.Controls.Add(this.btnDelete);
            this.pnlBtnL.Controls.Add(this.btnResults);
            this.pnlBtnL.Controls.Add(this.btnExport);
            // 
            // btnValidate
            // 
            this.btnValidate.Size = new System.Drawing.Size(88, 28);
            this.btnValidate.Text = "Kiểm tra";
            this.btnValidate.UseVisualStyleBackColor = true;
            this.btnValidate.TabIndex = 0;
            // 
            // btnDelete
            // 
            this.btnDelete.Size = new System.Drawing.Size(88, 28);
            this.btnDelete.Text = "Xóa";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.TabIndex = 1;
            // 
            // btnResults
            // 
            this.btnResults.Size = new System.Drawing.Size(120, 28);
            this.btnResults.Text = "Bảng kết quả…";
            this.btnResults.UseVisualStyleBackColor = true;
            this.btnResults.TabIndex = 2;
            // 
            // btnExport
            // 
            this.btnExport.Size = new System.Drawing.Size(130, 28);
            this.btnExport.Text = "Xuất kết quả (KK)";
            this.btnExport.UseVisualStyleBackColor = true;
            this.btnExport.TabIndex = 3;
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
            // fldLayer
            // 
            this.fldLayer.Dock = System.Windows.Forms.DockStyle.Top;
            this.fldLayer.ColumnCount = 4;
            this.fldLayer.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            this.fldLayer.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.fldLayer.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.fldLayer.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.fldLayer.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.fldLayer.RowCount = 1;
            this.fldLayer.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldLayer.Size = new System.Drawing.Size(400, 47);
            this.fldLayer.TabIndex = 1;
            this.fldLayer.Controls.Add(this.lbl_cboLayer, 0, 0);
            this.fldLayer.Controls.Add(this.cboLayer, 1, 0);
            this.fldLayer.Controls.Add(this.lbl_cboMode, 2, 0);
            this.fldLayer.Controls.Add(this.cboMode, 3, 0);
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
            "GiaoThong",
            "VungNgapLichSu",
            "SuDungDat"});
            this.cboLayer.SelectedIndex = 0;
            this.cboLayer.Size = new System.Drawing.Size(121, 23);
            this.cboLayer.TabIndex = 1;
            // 
            // lbl_cboMode
            // 
            this.lbl_cboMode.AutoSize = true;
            this.lbl_cboMode.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_cboMode.Size = new System.Drawing.Size(40, 15);
            this.lbl_cboMode.Text = "Chế độ chọn";
            this.lbl_cboMode.TabIndex = 2;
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
            this.cboMode.TabIndex = 3;
            // 
            // pnlTop
            // 
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Size = new System.Drawing.Size(720, 210);
            this.pnlTop.TabIndex = 2;
            this.pnlTop.Controls.Add(this.grpOperators);
            this.pnlTop.Controls.Add(this.grpValues);
            this.pnlTop.Controls.Add(this.grpField);
            // 
            // grpField
            // 
            this.grpField.Dock = System.Windows.Forms.DockStyle.Left;
            this.grpField.Size = new System.Drawing.Size(190, 620);
            this.grpField.TabStop = false;
            this.grpField.Text = "Trường";
            this.grpField.TabIndex = 0;
            this.grpField.Controls.Add(this.lstFields);
            // 
            // lstFields
            // 
            this.lstFields.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstFields.FormattingEnabled = true;
            this.lstFields.Items.AddRange(new object[] {
            "OBJECTID",
            "MaXa",
            "TenXa",
            "SoHo",
            "DienTich_ha",
            "LoaiDat",
            "DoSauTB_m"});
            this.lstFields.Size = new System.Drawing.Size(720, 620);
            this.lstFields.TabIndex = 0;
            // 
            // grpValues
            // 
            this.grpValues.Dock = System.Windows.Forms.DockStyle.Right;
            this.grpValues.Size = new System.Drawing.Size(230, 620);
            this.grpValues.TabStop = false;
            this.grpValues.Text = "Giá trị duy nhất";
            this.grpValues.TabIndex = 1;
            this.grpValues.Controls.Add(this.lstValues);
            this.grpValues.Controls.Add(this.pnlGetValues);
            // 
            // pnlGetValues
            // 
            this.pnlGetValues.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlGetValues.Size = new System.Drawing.Size(720, 34);
            this.pnlGetValues.TabIndex = 0;
            this.pnlGetValues.Controls.Add(this.btnGetValues);
            // 
            // btnGetValues
            // 
            this.btnGetValues.Dock = System.Windows.Forms.DockStyle.Left;
            this.btnGetValues.Size = new System.Drawing.Size(150, 28);
            this.btnGetValues.Text = "Lấy giá trị duy nhất";
            this.btnGetValues.UseVisualStyleBackColor = true;
            this.btnGetValues.TabIndex = 0;
            // 
            // lstValues
            // 
            this.lstValues.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstValues.FormattingEnabled = true;
            this.lstValues.Items.AddRange(new object[] {
            "Đất ở",
            "Đất nông nghiệp",
            "Đất rừng",
            "Mặt nước"});
            this.lstValues.Size = new System.Drawing.Size(720, 620);
            this.lstValues.TabIndex = 1;
            // 
            // grpOperators
            // 
            this.grpOperators.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpOperators.Size = new System.Drawing.Size(720, 620);
            this.grpOperators.TabStop = false;
            this.grpOperators.Text = "Toán tử";
            this.grpOperators.TabIndex = 2;
            this.grpOperators.Controls.Add(this.flwOperators);
            // 
            // flwOperators
            // 
            this.flwOperators.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flwOperators.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
            this.flwOperators.WrapContents = true;
            this.flwOperators.Padding = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.flwOperators.Size = new System.Drawing.Size(300, 27);
            this.flwOperators.TabIndex = 0;
            this.flwOperators.Controls.Add(this.btnOpEq);
            this.flwOperators.Controls.Add(this.btnOpNe);
            this.flwOperators.Controls.Add(this.btnOpGt);
            this.flwOperators.Controls.Add(this.btnOpGe);
            this.flwOperators.Controls.Add(this.btnOpLt);
            this.flwOperators.Controls.Add(this.btnOpLe);
            this.flwOperators.Controls.Add(this.btnOpLike);
            this.flwOperators.Controls.Add(this.btnOpAnd);
            this.flwOperators.Controls.Add(this.btnOpOr);
            this.flwOperators.Controls.Add(this.btnOpNot);
            this.flwOperators.Controls.Add(this.btnOpIn);
            this.flwOperators.Controls.Add(this.btnOpNull);
            // 
            // btnOpEq
            // 
            this.btnOpEq.Size = new System.Drawing.Size(52, 28);
            this.btnOpEq.Text = "=";
            this.btnOpEq.UseVisualStyleBackColor = true;
            this.btnOpEq.TabIndex = 0;
            // 
            // btnOpNe
            // 
            this.btnOpNe.Size = new System.Drawing.Size(52, 28);
            this.btnOpNe.Text = "<>";
            this.btnOpNe.UseVisualStyleBackColor = true;
            this.btnOpNe.TabIndex = 1;
            // 
            // btnOpGt
            // 
            this.btnOpGt.Size = new System.Drawing.Size(52, 28);
            this.btnOpGt.Text = ">";
            this.btnOpGt.UseVisualStyleBackColor = true;
            this.btnOpGt.TabIndex = 2;
            // 
            // btnOpGe
            // 
            this.btnOpGe.Size = new System.Drawing.Size(52, 28);
            this.btnOpGe.Text = ">=";
            this.btnOpGe.UseVisualStyleBackColor = true;
            this.btnOpGe.TabIndex = 3;
            // 
            // btnOpLt
            // 
            this.btnOpLt.Size = new System.Drawing.Size(52, 28);
            this.btnOpLt.Text = "<";
            this.btnOpLt.UseVisualStyleBackColor = true;
            this.btnOpLt.TabIndex = 4;
            // 
            // btnOpLe
            // 
            this.btnOpLe.Size = new System.Drawing.Size(52, 28);
            this.btnOpLe.Text = "<=";
            this.btnOpLe.UseVisualStyleBackColor = true;
            this.btnOpLe.TabIndex = 5;
            // 
            // btnOpLike
            // 
            this.btnOpLike.Size = new System.Drawing.Size(52, 28);
            this.btnOpLike.Text = "LIKE";
            this.btnOpLike.UseVisualStyleBackColor = true;
            this.btnOpLike.TabIndex = 6;
            // 
            // btnOpAnd
            // 
            this.btnOpAnd.Size = new System.Drawing.Size(52, 28);
            this.btnOpAnd.Text = "AND";
            this.btnOpAnd.UseVisualStyleBackColor = true;
            this.btnOpAnd.TabIndex = 7;
            // 
            // btnOpOr
            // 
            this.btnOpOr.Size = new System.Drawing.Size(52, 28);
            this.btnOpOr.Text = "OR";
            this.btnOpOr.UseVisualStyleBackColor = true;
            this.btnOpOr.TabIndex = 8;
            // 
            // btnOpNot
            // 
            this.btnOpNot.Size = new System.Drawing.Size(52, 28);
            this.btnOpNot.Text = "NOT";
            this.btnOpNot.UseVisualStyleBackColor = true;
            this.btnOpNot.TabIndex = 9;
            // 
            // btnOpIn
            // 
            this.btnOpIn.Size = new System.Drawing.Size(52, 28);
            this.btnOpIn.Text = "IN";
            this.btnOpIn.UseVisualStyleBackColor = true;
            this.btnOpIn.TabIndex = 10;
            // 
            // btnOpNull
            // 
            this.btnOpNull.Size = new System.Drawing.Size(74, 28);
            this.btnOpNull.Text = "IS NULL";
            this.btnOpNull.UseVisualStyleBackColor = true;
            this.btnOpNull.TabIndex = 11;
            // 
            // grpExpression
            // 
            this.grpExpression.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpExpression.Size = new System.Drawing.Size(720, 120);
            this.grpExpression.TabStop = false;
            this.grpExpression.Text = "SELECT * FROM DanCu WHERE";
            this.grpExpression.TabIndex = 3;
            this.grpExpression.Controls.Add(this.txtExpression);
            // 
            // txtExpression
            // 
            this.txtExpression.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtExpression.Multiline = true;
            this.txtExpression.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtExpression.Size = new System.Drawing.Size(100, 23);
            this.txtExpression.Text = "SoHo > 100 AND LoaiDat = 'Đất ở'";
            this.txtExpression.TabIndex = 0;
            // 
            // pnlResult
            // 
            this.pnlResult.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlResult.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.pnlResult.Size = new System.Drawing.Size(720, 30);
            this.pnlResult.TabIndex = 4;
            this.pnlResult.Controls.Add(this.lblResult);
            // 
            // lblResult
            // 
            this.lblResult.AutoSize = false;
            this.lblResult.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblResult.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblResult.ForeColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this.lblResult.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblResult.Size = new System.Drawing.Size(720, 620);
            this.lblResult.Text = "Đã chọn 128 / 12.458 đối tượng";
            this.lblResult.TabIndex = 0;
            // 
            // FrmAttributeQuery
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(720, 620);
            this.Controls.Add(this.pnlResult);
            this.Controls.Add(this.grpExpression);
            this.Controls.Add(this.pnlTop);
            this.Controls.Add(this.fldLayer);
            this.Controls.Add(this.pnlBtn);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.CancelButton = this.btnClose;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Name = "FrmAttributeQuery";
            this.Text = "Truy vấn theo thuộc tính";
            this.pnlBtn.ResumeLayout(false);
            this.pnlBtn.PerformLayout();
            this.pnlBtnL.ResumeLayout(false);
            this.pnlBtnL.PerformLayout();
            this.pnlBtnR.ResumeLayout(false);
            this.pnlBtnR.PerformLayout();
            this.fldLayer.ResumeLayout(false);
            this.fldLayer.PerformLayout();
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.grpField.ResumeLayout(false);
            this.grpField.PerformLayout();
            this.grpValues.ResumeLayout(false);
            this.grpValues.PerformLayout();
            this.pnlGetValues.ResumeLayout(false);
            this.pnlGetValues.PerformLayout();
            this.grpOperators.ResumeLayout(false);
            this.grpOperators.PerformLayout();
            this.flwOperators.ResumeLayout(false);
            this.flwOperators.PerformLayout();
            this.grpExpression.ResumeLayout(false);
            this.grpExpression.PerformLayout();
            this.pnlResult.ResumeLayout(false);
            this.pnlResult.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlBtn;
        private System.Windows.Forms.FlowLayoutPanel pnlBtnL;
        private System.Windows.Forms.Button btnValidate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnResults;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.FlowLayoutPanel pnlBtnR;
        private System.Windows.Forms.Button btnApply;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.TableLayoutPanel fldLayer;
        private System.Windows.Forms.Label lbl_cboLayer;
        private System.Windows.Forms.ComboBox cboLayer;
        private System.Windows.Forms.Label lbl_cboMode;
        private System.Windows.Forms.ComboBox cboMode;
        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.GroupBox grpField;
        private System.Windows.Forms.ListBox lstFields;
        private System.Windows.Forms.GroupBox grpValues;
        private System.Windows.Forms.Panel pnlGetValues;
        private System.Windows.Forms.Button btnGetValues;
        private System.Windows.Forms.ListBox lstValues;
        private System.Windows.Forms.GroupBox grpOperators;
        private System.Windows.Forms.FlowLayoutPanel flwOperators;
        private System.Windows.Forms.Button btnOpEq;
        private System.Windows.Forms.Button btnOpNe;
        private System.Windows.Forms.Button btnOpGt;
        private System.Windows.Forms.Button btnOpGe;
        private System.Windows.Forms.Button btnOpLt;
        private System.Windows.Forms.Button btnOpLe;
        private System.Windows.Forms.Button btnOpLike;
        private System.Windows.Forms.Button btnOpAnd;
        private System.Windows.Forms.Button btnOpOr;
        private System.Windows.Forms.Button btnOpNot;
        private System.Windows.Forms.Button btnOpIn;
        private System.Windows.Forms.Button btnOpNull;
        private System.Windows.Forms.GroupBox grpExpression;
        private System.Windows.Forms.TextBox txtExpression;
        private System.Windows.Forms.Panel pnlResult;
        private System.Windows.Forms.Label lblResult;
    }
}
