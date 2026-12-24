namespace FloodProject.Forms
{
    partial class FrmAddField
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
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnOk = new System.Windows.Forms.Button();
            this.fldField = new System.Windows.Forms.TableLayoutPanel();
            this.lbl_txtName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lbl_cboType = new System.Windows.Forms.Label();
            this.cboType = new System.Windows.Forms.ComboBox();
            this.lbl_numLength = new System.Windows.Forms.Label();
            this.numLength = new System.Windows.Forms.NumericUpDown();
            this.lblHint = new System.Windows.Forms.Label();
            this.pnlBtn.SuspendLayout();
            this.pnlBtnR.SuspendLayout();
            this.fldField.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numLength)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlBtn
            // 
            this.pnlBtn.Controls.Add(this.pnlBtnR);
            this.pnlBtn.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBtn.Location = new System.Drawing.Point(0, 139);
            this.pnlBtn.Name = "pnlBtn";
            this.pnlBtn.Size = new System.Drawing.Size(440, 46);
            this.pnlBtn.TabIndex = 0;
            // 
            // pnlBtnR
            // 
            this.pnlBtnR.Controls.Add(this.btnCancel);
            this.pnlBtnR.Controls.Add(this.btnOk);
            this.pnlBtnR.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBtnR.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.pnlBtnR.Location = new System.Drawing.Point(0, 0);
            this.pnlBtnR.Name = "pnlBtnR";
            this.pnlBtnR.Padding = new System.Windows.Forms.Padding(0, 8, 8, 0);
            this.pnlBtnR.Size = new System.Drawing.Size(440, 46);
            this.pnlBtnR.TabIndex = 0;
            this.pnlBtnR.WrapContents = false;
            // 
            // btnCancel
            // 
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(341, 11);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(88, 28);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "Hủy";
            this.btnCancel.UseVisualStyleBackColor = true;
            // 
            // btnOk
            // 
            this.btnOk.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnOk.Location = new System.Drawing.Point(247, 11);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(88, 28);
            this.btnOk.TabIndex = 0;
            this.btnOk.Text = "Lưu";
            this.btnOk.UseVisualStyleBackColor = true;
            // 
            // fldField
            // 
            this.fldField.ColumnCount = 2;
            this.fldField.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 110F));
            this.fldField.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.fldField.Controls.Add(this.lbl_txtName, 0, 0);
            this.fldField.Controls.Add(this.txtName, 1, 0);
            this.fldField.Controls.Add(this.lbl_cboType, 0, 1);
            this.fldField.Controls.Add(this.cboType, 1, 1);
            this.fldField.Controls.Add(this.lbl_numLength, 0, 2);
            this.fldField.Controls.Add(this.numLength, 1, 2);
            this.fldField.Controls.Add(this.lblHint, 0, 3);
            this.fldField.Dock = System.Windows.Forms.DockStyle.Top;
            this.fldField.Location = new System.Drawing.Point(0, 0);
            this.fldField.Name = "fldField";
            this.fldField.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.fldField.RowCount = 4;
            this.fldField.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldField.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldField.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldField.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.fldField.Size = new System.Drawing.Size(440, 139);
            this.fldField.TabIndex = 1;
            // 
            // lbl_txtName
            // 
            this.lbl_txtName.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_txtName.AutoSize = true;
            this.lbl_txtName.Location = new System.Drawing.Point(13, 16);
            this.lbl_txtName.Name = "lbl_txtName";
            this.lbl_txtName.Size = new System.Drawing.Size(73, 15);
            this.lbl_txtName.TabIndex = 0;
            this.lbl_txtName.Text = "Tên trường *";
            // 
            // txtName
            // 
            this.txtName.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtName.Location = new System.Drawing.Point(123, 12);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(304, 23);
            this.txtName.TabIndex = 1;
            this.txtName.Text = "DienTich_ha";
            // 
            // lbl_cboType
            // 
            this.lbl_cboType.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_cboType.AutoSize = true;
            this.lbl_cboType.Location = new System.Drawing.Point(13, 47);
            this.lbl_cboType.Name = "lbl_cboType";
            this.lbl_cboType.Size = new System.Drawing.Size(77, 15);
            this.lbl_cboType.TabIndex = 2;
            this.lbl_cboType.Text = "Kiểu dữ liệu *";
            // 
            // cboType
            // 
            this.cboType.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cboType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboType.FormattingEnabled = true;
            this.cboType.Items.AddRange(new object[] {
            "Short",
            "Long",
            "Float",
            "Double",
            "Text",
            "Date"});
            this.cboType.Location = new System.Drawing.Point(123, 44);
            this.cboType.Name = "cboType";
            this.cboType.Size = new System.Drawing.Size(304, 23);
            this.cboType.TabIndex = 3;
            // 
            // lbl_numLength
            // 
            this.lbl_numLength.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_numLength.AutoSize = true;
            this.lbl_numLength.Location = new System.Drawing.Point(13, 78);
            this.lbl_numLength.Name = "lbl_numLength";
            this.lbl_numLength.Size = new System.Drawing.Size(49, 15);
            this.lbl_numLength.TabIndex = 4;
            this.lbl_numLength.Text = "Độ dài *";
            // 
            // numLength
            // 
            this.numLength.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.numLength.Location = new System.Drawing.Point(123, 74);
            this.numLength.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.numLength.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numLength.Name = "numLength";
            this.numLength.Size = new System.Drawing.Size(90, 23);
            this.numLength.TabIndex = 5;
            this.numLength.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numLength.Value = new decimal(new int[] {
            50,
            0,
            0,
            0});
            // 
            // lblHint
            // 
            this.fldField.SetColumnSpan(this.lblHint, 2);
            this.lblHint.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(102)))), ((int)(((byte)(102)))), ((int)(((byte)(102)))));
            this.lblHint.Location = new System.Drawing.Point(13, 101);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new System.Drawing.Size(414, 30);
            this.lblHint.TabIndex = 6;
            this.lblHint.Text = "Độ dài chỉ có hiệu lực với kiểu Text.";
            // 
            // FrmAddField
            // 
            this.AcceptButton = this.btnOk;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(440, 185);
            this.Controls.Add(this.fldField);
            this.Controls.Add(this.pnlBtn);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmAddField";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Thêm trường thuộc tính";
            this.pnlBtn.ResumeLayout(false);
            this.pnlBtnR.ResumeLayout(false);
            this.fldField.ResumeLayout(false);
            this.fldField.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numLength)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlBtn;
        private System.Windows.Forms.FlowLayoutPanel pnlBtnR;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.TableLayoutPanel fldField;
        private System.Windows.Forms.Label lbl_txtName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lbl_cboType;
        private System.Windows.Forms.ComboBox cboType;
        private System.Windows.Forms.Label lbl_numLength;
        private System.Windows.Forms.NumericUpDown numLength;
        private System.Windows.Forms.Label lblHint;
    }
}
