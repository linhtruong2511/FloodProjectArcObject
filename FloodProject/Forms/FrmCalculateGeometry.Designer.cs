namespace FloodProject.Forms
{
    partial class FrmCalculateGeometry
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
            this.grpTarget = new System.Windows.Forms.GroupBox();
            this.fldTarget = new System.Windows.Forms.TableLayoutPanel();
            this.lbl_cboNumericField = new System.Windows.Forms.Label();
            this.cboNumericField = new System.Windows.Forms.ComboBox();
            this.grpKind = new System.Windows.Forms.GroupBox();
            this.fldKind = new System.Windows.Forms.TableLayoutPanel();
            this.rdoM2 = new System.Windows.Forms.RadioButton();
            this.rdoHa = new System.Windows.Forms.RadioButton();
            this.rdoLength = new System.Windows.Forms.RadioButton();
            this.pnlSelect = new System.Windows.Forms.Panel();
            this.chkSelectedOnly = new System.Windows.Forms.CheckBox();
            this.pnlBtn.SuspendLayout();
            this.pnlBtnR.SuspendLayout();
            this.grpTarget.SuspendLayout();
            this.fldTarget.SuspendLayout();
            this.grpKind.SuspendLayout();
            this.fldKind.SuspendLayout();
            this.pnlSelect.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlBtn
            // 
            this.pnlBtn.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBtn.Size = new System.Drawing.Size(480, 46);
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
            this.btnOk.Text = "Tính";
            this.btnOk.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnOk.UseVisualStyleBackColor = true;
            this.btnOk.TabIndex = 0;
            // 
            // btnCancel
            // 
            this.btnCancel.Size = new System.Drawing.Size(88, 28);
            this.btnCancel.Text = "Đóng";
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.TabIndex = 1;
            // 
            // grpTarget
            // 
            this.grpTarget.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpTarget.Size = new System.Drawing.Size(480, 77);
            this.grpTarget.TabStop = false;
            this.grpTarget.Text = "Trường đích";
            this.grpTarget.TabIndex = 1;
            this.grpTarget.Controls.Add(this.fldTarget);
            // 
            // fldTarget
            // 
            this.fldTarget.Dock = System.Windows.Forms.DockStyle.Top;
            this.fldTarget.ColumnCount = 2;
            this.fldTarget.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.fldTarget.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.fldTarget.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.fldTarget.RowCount = 1;
            this.fldTarget.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldTarget.Size = new System.Drawing.Size(400, 47);
            this.fldTarget.TabIndex = 0;
            this.fldTarget.Controls.Add(this.lbl_cboNumericField, 0, 0);
            this.fldTarget.Controls.Add(this.cboNumericField, 1, 0);
            // 
            // lbl_cboNumericField
            // 
            this.lbl_cboNumericField.AutoSize = true;
            this.lbl_cboNumericField.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_cboNumericField.Size = new System.Drawing.Size(40, 15);
            this.lbl_cboNumericField.Text = "Trường số *";
            this.lbl_cboNumericField.TabIndex = 0;
            // 
            // cboNumericField
            // 
            this.cboNumericField.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cboNumericField.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboNumericField.FormattingEnabled = true;
            this.cboNumericField.Items.AddRange(new object[] {
            "DienTich_ha",
            "DienTich_m2",
            "ChieuDai_m"});
            this.cboNumericField.SelectedIndex = 0;
            this.cboNumericField.Size = new System.Drawing.Size(121, 23);
            this.cboNumericField.TabIndex = 1;
            // 
            // grpKind
            // 
            this.grpKind.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpKind.Size = new System.Drawing.Size(480, 136);
            this.grpKind.TabStop = false;
            this.grpKind.Text = "Đại lượng cần tính";
            this.grpKind.TabIndex = 2;
            this.grpKind.Controls.Add(this.fldKind);
            // 
            // fldKind
            // 
            this.fldKind.Dock = System.Windows.Forms.DockStyle.Top;
            this.fldKind.ColumnCount = 2;
            this.fldKind.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 130F));
            this.fldKind.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.fldKind.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.fldKind.RowCount = 3;
            this.fldKind.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.fldKind.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.fldKind.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.fldKind.Size = new System.Drawing.Size(400, 106);
            this.fldKind.TabIndex = 0;
            this.fldKind.Controls.Add(this.rdoM2, 0, 0);
            this.fldKind.SetColumnSpan(this.rdoM2, 2);
            this.fldKind.Controls.Add(this.rdoHa, 0, 1);
            this.fldKind.SetColumnSpan(this.rdoHa, 2);
            this.fldKind.Controls.Add(this.rdoLength, 0, 2);
            this.fldKind.SetColumnSpan(this.rdoLength, 2);
            // 
            // rdoM2
            // 
            this.rdoM2.AutoSize = true;
            this.rdoM2.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.rdoM2.Size = new System.Drawing.Size(112, 19);
            this.rdoM2.Text = "Diện tích (m²)";
            this.rdoM2.UseVisualStyleBackColor = true;
            this.rdoM2.TabIndex = 0;
            // 
            // rdoHa
            // 
            this.rdoHa.AutoSize = true;
            this.rdoHa.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.rdoHa.Size = new System.Drawing.Size(112, 19);
            this.rdoHa.Text = "Diện tích (ha)";
            this.rdoHa.TabStop = true;
            this.rdoHa.Checked = true;
            this.rdoHa.UseVisualStyleBackColor = true;
            this.rdoHa.TabIndex = 1;
            // 
            // rdoLength
            // 
            this.rdoLength.AutoSize = true;
            this.rdoLength.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.rdoLength.Size = new System.Drawing.Size(245, 19);
            this.rdoLength.Text = "Chiều dài (m) – lớp đường / tuyến";
            this.rdoLength.UseVisualStyleBackColor = true;
            this.rdoLength.TabIndex = 2;
            // 
            // pnlSelect
            // 
            this.pnlSelect.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSelect.Padding = new System.Windows.Forms.Padding(14, 4, 10, 0);
            this.pnlSelect.Size = new System.Drawing.Size(480, 32);
            this.pnlSelect.TabIndex = 3;
            this.pnlSelect.Controls.Add(this.chkSelectedOnly);
            // 
            // chkSelectedOnly
            // 
            this.chkSelectedOnly.AutoSize = true;
            this.chkSelectedOnly.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chkSelectedOnly.Size = new System.Drawing.Size(294, 19);
            this.chkSelectedOnly.Text = "Chỉ tính cho các đối tượng đang chọn (3)";
            this.chkSelectedOnly.UseVisualStyleBackColor = true;
            this.chkSelectedOnly.TabIndex = 0;
            // 
            // FrmCalculateGeometry
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(480, 291);
            this.Controls.Add(this.pnlSelect);
            this.Controls.Add(this.grpKind);
            this.Controls.Add(this.grpTarget);
            this.Controls.Add(this.pnlBtn);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.AcceptButton = this.btnOk;
            this.CancelButton = this.btnCancel;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Name = "FrmCalculateGeometry";
            this.Text = "Tính diện tích / chiều dài";
            this.pnlBtn.ResumeLayout(false);
            this.pnlBtn.PerformLayout();
            this.pnlBtnR.ResumeLayout(false);
            this.pnlBtnR.PerformLayout();
            this.grpTarget.ResumeLayout(false);
            this.grpTarget.PerformLayout();
            this.fldTarget.ResumeLayout(false);
            this.fldTarget.PerformLayout();
            this.grpKind.ResumeLayout(false);
            this.grpKind.PerformLayout();
            this.fldKind.ResumeLayout(false);
            this.fldKind.PerformLayout();
            this.pnlSelect.ResumeLayout(false);
            this.pnlSelect.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlBtn;
        private System.Windows.Forms.FlowLayoutPanel pnlBtnR;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.GroupBox grpTarget;
        private System.Windows.Forms.TableLayoutPanel fldTarget;
        private System.Windows.Forms.Label lbl_cboNumericField;
        private System.Windows.Forms.ComboBox cboNumericField;
        private System.Windows.Forms.GroupBox grpKind;
        private System.Windows.Forms.TableLayoutPanel fldKind;
        private System.Windows.Forms.RadioButton rdoM2;
        private System.Windows.Forms.RadioButton rdoHa;
        private System.Windows.Forms.RadioButton rdoLength;
        private System.Windows.Forms.Panel pnlSelect;
        private System.Windows.Forms.CheckBox chkSelectedOnly;
    }
}
