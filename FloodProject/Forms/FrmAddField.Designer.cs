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
            this.btnOk = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.fldField = new System.Windows.Forms.TableLayoutPanel();
            this.lbl_txtName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lbl_cboType = new System.Windows.Forms.Label();
            this.cboType = new System.Windows.Forms.ComboBox();
            this.lbl_numLength = new System.Windows.Forms.Label();
            this.numLength = new System.Windows.Forms.NumericUpDown();
            this.lblHint = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.numLength)).BeginInit();
            this.pnlBtn.SuspendLayout();
            this.pnlBtnR.SuspendLayout();
            this.fldField.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlBtn
            // 
            this.pnlBtn.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBtn.Size = new System.Drawing.Size(440, 46);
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
            // fldField
            // 
            this.fldField.Dock = System.Windows.Forms.DockStyle.Top;
            this.fldField.ColumnCount = 2;
            this.fldField.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 110F));
            this.fldField.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.fldField.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.fldField.RowCount = 4;
            this.fldField.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldField.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldField.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldField.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.fldField.Size = new System.Drawing.Size(400, 139);
            this.fldField.TabIndex = 1;
            this.fldField.Controls.Add(this.lbl_txtName, 0, 0);
            this.fldField.Controls.Add(this.txtName, 1, 0);
            this.fldField.Controls.Add(this.lbl_cboType, 0, 1);
            this.fldField.Controls.Add(this.cboType, 1, 1);
            this.fldField.Controls.Add(this.lbl_numLength, 0, 2);
            this.fldField.Controls.Add(this.numLength, 1, 2);
            this.fldField.Controls.Add(this.lblHint, 0, 3);
            this.fldField.SetColumnSpan(this.lblHint, 2);
            // 
            // lbl_txtName
            // 
            this.lbl_txtName.AutoSize = true;
            this.lbl_txtName.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_txtName.Size = new System.Drawing.Size(40, 15);
            this.lbl_txtName.Text = "Tên trường *";
            this.lbl_txtName.TabIndex = 0;
            // 
            // txtName
            // 
            this.txtName.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtName.Size = new System.Drawing.Size(100, 23);
            this.txtName.Text = "DienTich_ha";
            this.txtName.TabIndex = 1;
            // 
            // lbl_cboType
            // 
            this.lbl_cboType.AutoSize = true;
            this.lbl_cboType.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_cboType.Size = new System.Drawing.Size(40, 15);
            this.lbl_cboType.Text = "Kiểu dữ liệu *";
            this.lbl_cboType.TabIndex = 2;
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
            this.cboType.SelectedIndex = 3;
            this.cboType.Size = new System.Drawing.Size(121, 23);
            this.cboType.TabIndex = 3;
            // 
            // lbl_numLength
            // 
            this.lbl_numLength.AutoSize = true;
            this.lbl_numLength.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_numLength.Size = new System.Drawing.Size(40, 15);
            this.lbl_numLength.Text = "Độ dài *";
            this.lbl_numLength.TabIndex = 4;
            // 
            // numLength
            // 
            this.numLength.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.numLength.Maximum = new decimal(new int[] {255, 0, 0, 0});
            this.numLength.Minimum = new decimal(new int[] {1, 0, 0, 0});
            this.numLength.Size = new System.Drawing.Size(90, 23);
            this.numLength.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numLength.Value = new decimal(new int[] {50, 0, 0, 0});
            this.numLength.TabIndex = 5;
            // 
            // lblHint
            // 
            this.lblHint.AutoSize = false;
            this.lblHint.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblHint.ForeColor = System.Drawing.Color.FromArgb(102, 102, 102);
            this.lblHint.Size = new System.Drawing.Size(440, 20);
            this.lblHint.Text = "Độ dài chỉ có hiệu lực với kiểu Text.";
            this.lblHint.TabIndex = 6;
            // 
            // FrmAddField
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(440, 185);
            this.Controls.Add(this.fldField);
            this.Controls.Add(this.pnlBtn);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.AcceptButton = this.btnOk;
            this.CancelButton = this.btnCancel;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Name = "FrmAddField";
            this.Text = "Thêm trường thuộc tính";
            this.pnlBtn.ResumeLayout(false);
            this.pnlBtn.PerformLayout();
            this.pnlBtnR.ResumeLayout(false);
            this.pnlBtnR.PerformLayout();
            this.fldField.ResumeLayout(false);
            this.fldField.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numLength)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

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
