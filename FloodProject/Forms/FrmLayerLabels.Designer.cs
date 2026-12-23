namespace FloodProject.Forms
{
    partial class FrmLayerLabels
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
            this.pnlEnable = new System.Windows.Forms.Panel();
            this.chkEnableLabels = new System.Windows.Forms.CheckBox();
            this.grpLabel = new System.Windows.Forms.GroupBox();
            this.fldLabel = new System.Windows.Forms.TableLayoutPanel();
            this.lbl_cboLabelField = new System.Windows.Forms.Label();
            this.cboLabelField = new System.Windows.Forms.ComboBox();
            this.lbl_cboFont = new System.Windows.Forms.Label();
            this.cboFont = new System.Windows.Forms.ComboBox();
            this.lbl_numFontSize = new System.Windows.Forms.Label();
            this.numFontSize = new System.Windows.Forms.NumericUpDown();
            this.lbl_chkBoldFlow = new System.Windows.Forms.Label();
            this.chkBoldFlow = new System.Windows.Forms.FlowLayoutPanel();
            this.chkBold = new System.Windows.Forms.CheckBox();
            this.chkItalic = new System.Windows.Forms.CheckBox();
            this.lbl_btnTextColorFlow = new System.Windows.Forms.Label();
            this.btnTextColorFlow = new System.Windows.Forms.FlowLayoutPanel();
            this.btnTextColor = new System.Windows.Forms.Button();
            this.grpPreview = new System.Windows.Forms.GroupBox();
            this.picPreview = new System.Windows.Forms.Panel();
            this.picPreviewLbl = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.numFontSize)).BeginInit();
            this.pnlBtn.SuspendLayout();
            this.pnlBtnR.SuspendLayout();
            this.pnlEnable.SuspendLayout();
            this.grpLabel.SuspendLayout();
            this.fldLabel.SuspendLayout();
            this.chkBoldFlow.SuspendLayout();
            this.btnTextColorFlow.SuspendLayout();
            this.grpPreview.SuspendLayout();
            this.picPreview.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlBtn
            // 
            this.pnlBtn.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBtn.Size = new System.Drawing.Size(520, 46);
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
            this.btnOk.Text = "Áp dụng";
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
            // pnlEnable
            // 
            this.pnlEnable.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlEnable.Padding = new System.Windows.Forms.Padding(14, 6, 10, 0);
            this.pnlEnable.Size = new System.Drawing.Size(520, 34);
            this.pnlEnable.TabIndex = 1;
            this.pnlEnable.Controls.Add(this.chkEnableLabels);
            // 
            // chkEnableLabels
            // 
            this.chkEnableLabels.AutoSize = true;
            this.chkEnableLabels.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chkEnableLabels.Size = new System.Drawing.Size(189, 19);
            this.chkEnableLabels.Text = "Hiển thị nhãn cho lớp này";
            this.chkEnableLabels.Checked = true;
            this.chkEnableLabels.UseVisualStyleBackColor = true;
            this.chkEnableLabels.TabIndex = 0;
            // 
            // grpLabel
            // 
            this.grpLabel.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpLabel.Size = new System.Drawing.Size(520, 187);
            this.grpLabel.TabStop = false;
            this.grpLabel.Text = "Thiết lập nhãn";
            this.grpLabel.TabIndex = 2;
            this.grpLabel.Controls.Add(this.fldLabel);
            // 
            // fldLabel
            // 
            this.fldLabel.Dock = System.Windows.Forms.DockStyle.Top;
            this.fldLabel.ColumnCount = 4;
            this.fldLabel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.fldLabel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.fldLabel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            this.fldLabel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.fldLabel.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.fldLabel.RowCount = 4;
            this.fldLabel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldLabel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldLabel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 37F));
            this.fldLabel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.fldLabel.Size = new System.Drawing.Size(400, 157);
            this.fldLabel.TabIndex = 0;
            this.fldLabel.Controls.Add(this.lbl_cboLabelField, 0, 0);
            this.fldLabel.Controls.Add(this.cboLabelField, 1, 0);
            this.fldLabel.SetColumnSpan(this.cboLabelField, 3);
            this.fldLabel.Controls.Add(this.lbl_cboFont, 0, 1);
            this.fldLabel.Controls.Add(this.cboFont, 1, 1);
            this.fldLabel.SetColumnSpan(this.cboFont, 3);
            this.fldLabel.Controls.Add(this.lbl_numFontSize, 0, 2);
            this.fldLabel.Controls.Add(this.numFontSize, 1, 2);
            this.fldLabel.Controls.Add(this.lbl_chkBoldFlow, 2, 2);
            this.fldLabel.Controls.Add(this.chkBoldFlow, 3, 2);
            this.fldLabel.Controls.Add(this.lbl_btnTextColorFlow, 0, 3);
            this.fldLabel.Controls.Add(this.btnTextColorFlow, 1, 3);
            this.fldLabel.SetColumnSpan(this.btnTextColorFlow, 3);
            // 
            // lbl_cboLabelField
            // 
            this.lbl_cboLabelField.AutoSize = true;
            this.lbl_cboLabelField.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_cboLabelField.Size = new System.Drawing.Size(40, 15);
            this.lbl_cboLabelField.Text = "Trường nhãn *";
            this.lbl_cboLabelField.TabIndex = 0;
            // 
            // cboLabelField
            // 
            this.cboLabelField.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cboLabelField.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLabelField.FormattingEnabled = true;
            this.cboLabelField.Items.AddRange(new object[] {
            "TenXa",
            "TenDuong",
            "MaPhuongAn"});
            this.cboLabelField.SelectedIndex = 0;
            this.cboLabelField.Size = new System.Drawing.Size(121, 23);
            this.cboLabelField.TabIndex = 1;
            // 
            // lbl_cboFont
            // 
            this.lbl_cboFont.AutoSize = true;
            this.lbl_cboFont.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_cboFont.Size = new System.Drawing.Size(40, 15);
            this.lbl_cboFont.Text = "Phông chữ";
            this.lbl_cboFont.TabIndex = 2;
            // 
            // cboFont
            // 
            this.cboFont.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cboFont.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFont.FormattingEnabled = true;
            this.cboFont.Items.AddRange(new object[] {
            "Times New Roman",
            "Arial",
            "Segoe UI",
            "Tahoma"});
            this.cboFont.SelectedIndex = 0;
            this.cboFont.Size = new System.Drawing.Size(121, 23);
            this.cboFont.TabIndex = 3;
            // 
            // lbl_numFontSize
            // 
            this.lbl_numFontSize.AutoSize = true;
            this.lbl_numFontSize.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_numFontSize.Size = new System.Drawing.Size(40, 15);
            this.lbl_numFontSize.Text = "Cỡ chữ";
            this.lbl_numFontSize.TabIndex = 4;
            // 
            // numFontSize
            // 
            this.numFontSize.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.numFontSize.Maximum = new decimal(new int[] {72, 0, 0, 0});
            this.numFontSize.Minimum = new decimal(new int[] {6, 0, 0, 0});
            this.numFontSize.Size = new System.Drawing.Size(80, 23);
            this.numFontSize.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numFontSize.Value = new decimal(new int[] {10, 0, 0, 0});
            this.numFontSize.TabIndex = 5;
            // 
            // lbl_chkBoldFlow
            // 
            this.lbl_chkBoldFlow.AutoSize = true;
            this.lbl_chkBoldFlow.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_chkBoldFlow.Size = new System.Drawing.Size(40, 15);
            this.lbl_chkBoldFlow.Text = "Kiểu";
            this.lbl_chkBoldFlow.TabIndex = 6;
            // 
            // chkBoldFlow
            // 
            this.chkBoldFlow.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.chkBoldFlow.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
            this.chkBoldFlow.WrapContents = false;
            this.chkBoldFlow.Size = new System.Drawing.Size(300, 29);
            this.chkBoldFlow.TabIndex = 7;
            this.chkBoldFlow.Controls.Add(this.chkBold);
            this.chkBoldFlow.Controls.Add(this.chkItalic);
            // 
            // chkBold
            // 
            this.chkBold.AutoSize = true;
            this.chkBold.Size = new System.Drawing.Size(40, 19);
            this.chkBold.Text = "Đậm";
            this.chkBold.UseVisualStyleBackColor = true;
            this.chkBold.TabIndex = 0;
            // 
            // chkItalic
            // 
            this.chkItalic.AutoSize = true;
            this.chkItalic.Size = new System.Drawing.Size(63, 19);
            this.chkItalic.Text = "Nghiêng";
            this.chkItalic.UseVisualStyleBackColor = true;
            this.chkItalic.TabIndex = 1;
            // 
            // lbl_btnTextColorFlow
            // 
            this.lbl_btnTextColorFlow.AutoSize = true;
            this.lbl_btnTextColorFlow.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_btnTextColorFlow.Size = new System.Drawing.Size(40, 15);
            this.lbl_btnTextColorFlow.Text = "Màu chữ";
            this.lbl_btnTextColorFlow.TabIndex = 8;
            // 
            // btnTextColorFlow
            // 
            this.btnTextColorFlow.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btnTextColorFlow.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
            this.btnTextColorFlow.WrapContents = false;
            this.btnTextColorFlow.Size = new System.Drawing.Size(300, 34);
            this.btnTextColorFlow.TabIndex = 9;
            this.btnTextColorFlow.Controls.Add(this.btnTextColor);
            // 
            // btnTextColor
            // 
            this.btnTextColor.Size = new System.Drawing.Size(60, 28);
            this.btnTextColor.Text = "";
            this.btnTextColor.BackColor = System.Drawing.Color.Black;
            this.btnTextColor.UseVisualStyleBackColor = false;
            this.btnTextColor.TabIndex = 0;
            // 
            // grpPreview
            // 
            this.grpPreview.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpPreview.Size = new System.Drawing.Size(520, 110);
            this.grpPreview.TabStop = false;
            this.grpPreview.Text = "Xem trước";
            this.grpPreview.TabIndex = 3;
            this.grpPreview.Controls.Add(this.picPreview);
            // 
            // picPreview
            // 
            this.picPreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picPreview.BackColor = System.Drawing.Color.FromArgb(245, 245, 240);
            this.picPreview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picPreview.Size = new System.Drawing.Size(520, 377);
            this.picPreview.TabIndex = 0;
            this.picPreview.Controls.Add(this.picPreviewLbl);
            // 
            // picPreviewLbl
            // 
            this.picPreviewLbl.AutoSize = false;
            this.picPreviewLbl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picPreviewLbl.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.picPreviewLbl.ForeColor = System.Drawing.Color.FromArgb(122, 122, 122);
            this.picPreviewLbl.Size = new System.Drawing.Size(520, 377);
            this.picPreviewLbl.Text = "Xã Hồng Hà · Xã Thượng Cát · Đường Quốc lộ 70";
            this.picPreviewLbl.TabIndex = 0;
            // 
            // FrmLayerLabels
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(520, 377);
            this.Controls.Add(this.grpPreview);
            this.Controls.Add(this.grpLabel);
            this.Controls.Add(this.pnlEnable);
            this.Controls.Add(this.pnlBtn);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.AcceptButton = this.btnOk;
            this.CancelButton = this.btnCancel;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Name = "FrmLayerLabels";
            this.Text = "Ghi nhãn đối tượng";
            this.pnlBtn.ResumeLayout(false);
            this.pnlBtn.PerformLayout();
            this.pnlBtnR.ResumeLayout(false);
            this.pnlBtnR.PerformLayout();
            this.pnlEnable.ResumeLayout(false);
            this.pnlEnable.PerformLayout();
            this.grpLabel.ResumeLayout(false);
            this.grpLabel.PerformLayout();
            this.fldLabel.ResumeLayout(false);
            this.fldLabel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numFontSize)).EndInit();
            this.chkBoldFlow.ResumeLayout(false);
            this.chkBoldFlow.PerformLayout();
            this.btnTextColorFlow.ResumeLayout(false);
            this.btnTextColorFlow.PerformLayout();
            this.grpPreview.ResumeLayout(false);
            this.grpPreview.PerformLayout();
            this.picPreview.ResumeLayout(false);
            this.picPreview.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlBtn;
        private System.Windows.Forms.FlowLayoutPanel pnlBtnR;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Panel pnlEnable;
        private System.Windows.Forms.CheckBox chkEnableLabels;
        private System.Windows.Forms.GroupBox grpLabel;
        private System.Windows.Forms.TableLayoutPanel fldLabel;
        private System.Windows.Forms.Label lbl_cboLabelField;
        private System.Windows.Forms.ComboBox cboLabelField;
        private System.Windows.Forms.Label lbl_cboFont;
        private System.Windows.Forms.ComboBox cboFont;
        private System.Windows.Forms.Label lbl_numFontSize;
        private System.Windows.Forms.NumericUpDown numFontSize;
        private System.Windows.Forms.Label lbl_chkBoldFlow;
        private System.Windows.Forms.FlowLayoutPanel chkBoldFlow;
        private System.Windows.Forms.CheckBox chkBold;
        private System.Windows.Forms.CheckBox chkItalic;
        private System.Windows.Forms.Label lbl_btnTextColorFlow;
        private System.Windows.Forms.FlowLayoutPanel btnTextColorFlow;
        private System.Windows.Forms.Button btnTextColor;
        private System.Windows.Forms.GroupBox grpPreview;
        private System.Windows.Forms.Panel picPreview;
        private System.Windows.Forms.Label picPreviewLbl;
    }
}
