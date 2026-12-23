namespace FloodProject.Forms
{
    partial class FrmExportMap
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
            this.fldExport = new System.Windows.Forms.TableLayoutPanel();
            this.lbl_cboFormat = new System.Windows.Forms.Label();
            this.cboFormat = new System.Windows.Forms.ComboBox();
            this.lbl_numDpi = new System.Windows.Forms.Label();
            this.numDpi = new System.Windows.Forms.NumericUpDown();
            this.lbl_txtFileFlow = new System.Windows.Forms.Label();
            this.txtFileFlow = new System.Windows.Forms.FlowLayoutPanel();
            this.txtFile = new System.Windows.Forms.TextBox();
            this.btnBrowse = new System.Windows.Forms.Button();
            this.lblHint = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.numDpi)).BeginInit();
            this.pnlBtn.SuspendLayout();
            this.pnlBtnR.SuspendLayout();
            this.fldExport.SuspendLayout();
            this.txtFileFlow.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlBtn
            // 
            this.pnlBtn.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBtn.Size = new System.Drawing.Size(560, 46);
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
            this.btnOk.Text = "Xuất";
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
            // fldExport
            // 
            this.fldExport.Dock = System.Windows.Forms.DockStyle.Top;
            this.fldExport.ColumnCount = 2;
            this.fldExport.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 130F));
            this.fldExport.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.fldExport.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.fldExport.RowCount = 4;
            this.fldExport.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldExport.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldExport.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.fldExport.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.fldExport.Size = new System.Drawing.Size(400, 150);
            this.fldExport.TabIndex = 1;
            this.fldExport.Controls.Add(this.lbl_cboFormat, 0, 0);
            this.fldExport.Controls.Add(this.cboFormat, 1, 0);
            this.fldExport.Controls.Add(this.lbl_numDpi, 0, 1);
            this.fldExport.Controls.Add(this.numDpi, 1, 1);
            this.fldExport.Controls.Add(this.lbl_txtFileFlow, 0, 2);
            this.fldExport.Controls.Add(this.txtFileFlow, 1, 2);
            this.fldExport.Controls.Add(this.lblHint, 0, 3);
            this.fldExport.SetColumnSpan(this.lblHint, 2);
            // 
            // lbl_cboFormat
            // 
            this.lbl_cboFormat.AutoSize = true;
            this.lbl_cboFormat.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_cboFormat.Size = new System.Drawing.Size(40, 15);
            this.lbl_cboFormat.Text = "Định dạng xuất *";
            this.lbl_cboFormat.TabIndex = 0;
            // 
            // cboFormat
            // 
            this.cboFormat.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.cboFormat.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFormat.FormattingEnabled = true;
            this.cboFormat.Items.AddRange(new object[] {
            "PNG",
            "JPG",
            "PDF"});
            this.cboFormat.SelectedIndex = 2;
            this.cboFormat.Size = new System.Drawing.Size(120, 23);
            this.cboFormat.TabIndex = 1;
            // 
            // lbl_numDpi
            // 
            this.lbl_numDpi.AutoSize = true;
            this.lbl_numDpi.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_numDpi.Size = new System.Drawing.Size(40, 15);
            this.lbl_numDpi.Text = "Độ phân giải (dpi) *";
            this.lbl_numDpi.TabIndex = 2;
            // 
            // numDpi
            // 
            this.numDpi.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.numDpi.Maximum = new decimal(new int[] {600, 0, 0, 0});
            this.numDpi.Minimum = new decimal(new int[] {72, 0, 0, 0});
            this.numDpi.Size = new System.Drawing.Size(100, 23);
            this.numDpi.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numDpi.Value = new decimal(new int[] {300, 0, 0, 0});
            this.numDpi.TabIndex = 3;
            // 
            // lbl_txtFileFlow
            // 
            this.lbl_txtFileFlow.AutoSize = true;
            this.lbl_txtFileFlow.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_txtFileFlow.Size = new System.Drawing.Size(40, 15);
            this.lbl_txtFileFlow.Text = "Tệp đích *";
            this.lbl_txtFileFlow.TabIndex = 4;
            // 
            // txtFileFlow
            // 
            this.txtFileFlow.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtFileFlow.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
            this.txtFileFlow.WrapContents = false;
            this.txtFileFlow.Size = new System.Drawing.Size(300, 34);
            this.txtFileFlow.TabIndex = 5;
            this.txtFileFlow.Controls.Add(this.txtFile);
            this.txtFileFlow.Controls.Add(this.btnBrowse);
            // 
            // txtFile
            // 
            this.txtFile.Size = new System.Drawing.Size(290, 23);
            this.txtFile.Text = "BanDoThichNghi_KB01.pdf";
            this.txtFile.TabIndex = 0;
            // 
            // btnBrowse
            // 
            this.btnBrowse.Size = new System.Drawing.Size(80, 28);
            this.btnBrowse.Text = "Duyệt…";
            this.btnBrowse.UseVisualStyleBackColor = true;
            this.btnBrowse.TabIndex = 1;
            // 
            // lblHint
            // 
            this.lblHint.AutoSize = false;
            this.lblHint.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblHint.ForeColor = System.Drawing.Color.FromArgb(102, 102, 102);
            this.lblHint.Size = new System.Drawing.Size(560, 20);
            this.lblHint.Text = "Độ phân giải chỉ áp dụng cho PNG / JPG.";
            this.lblHint.TabIndex = 6;
            // 
            // FrmExportMap
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(560, 196);
            this.Controls.Add(this.fldExport);
            this.Controls.Add(this.pnlBtn);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.AcceptButton = this.btnOk;
            this.CancelButton = this.btnCancel;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Name = "FrmExportMap";
            this.Text = "Xuất bản đồ";
            this.pnlBtn.ResumeLayout(false);
            this.pnlBtn.PerformLayout();
            this.pnlBtnR.ResumeLayout(false);
            this.pnlBtnR.PerformLayout();
            this.fldExport.ResumeLayout(false);
            this.fldExport.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numDpi)).EndInit();
            this.txtFileFlow.ResumeLayout(false);
            this.txtFileFlow.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlBtn;
        private System.Windows.Forms.FlowLayoutPanel pnlBtnR;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.TableLayoutPanel fldExport;
        private System.Windows.Forms.Label lbl_cboFormat;
        private System.Windows.Forms.ComboBox cboFormat;
        private System.Windows.Forms.Label lbl_numDpi;
        private System.Windows.Forms.NumericUpDown numDpi;
        private System.Windows.Forms.Label lbl_txtFileFlow;
        private System.Windows.Forms.FlowLayoutPanel txtFileFlow;
        private System.Windows.Forms.TextBox txtFile;
        private System.Windows.Forms.Button btnBrowse;
        private System.Windows.Forms.Label lblHint;
    }
}
