namespace FloodProject.Forms
{
    partial class FrmExportTable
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
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancelBtn = new System.Windows.Forms.Button();
            this.grpExtent = new System.Windows.Forms.GroupBox();
            this.fldExtent = new System.Windows.Forms.TableLayoutPanel();
            this.rdoAllFlow = new System.Windows.Forms.FlowLayoutPanel();
            this.rdoAll = new System.Windows.Forms.RadioButton();
            this.rdoSelected = new System.Windows.Forms.RadioButton();
            this.grpFile = new System.Windows.Forms.GroupBox();
            this.fldFile = new System.Windows.Forms.TableLayoutPanel();
            this.lbl_cboFormat = new System.Windows.Forms.Label();
            this.cboFormat = new System.Windows.Forms.ComboBox();
            this.lbl_txtOutputFileFlow = new System.Windows.Forms.Label();
            this.txtOutputFileFlow = new System.Windows.Forms.FlowLayoutPanel();
            this.txtOutputFile = new System.Windows.Forms.TextBox();
            this.btnBrowse = new System.Windows.Forms.Button();
            this.pnlBtn.SuspendLayout();
            this.pnlBtnR.SuspendLayout();
            this.grpExtent.SuspendLayout();
            this.fldExtent.SuspendLayout();
            this.rdoAllFlow.SuspendLayout();
            this.grpFile.SuspendLayout();
            this.fldFile.SuspendLayout();
            this.txtOutputFileFlow.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlBtn
            // 
            this.pnlBtn.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBtn.Size = new System.Drawing.Size(540, 46);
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
            this.pnlBtnR.Controls.Add(this.btnCancelBtn);
            this.pnlBtnR.Controls.Add(this.btnSave);
            // 
            // btnSave
            // 
            this.btnSave.Size = new System.Drawing.Size(88, 28);
            this.btnSave.Text = "Lưu";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.TabIndex = 0;
            // 
            // btnCancelBtn
            // 
            this.btnCancelBtn.Size = new System.Drawing.Size(88, 28);
            this.btnCancelBtn.Text = "Hủy";
            this.btnCancelBtn.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancelBtn.UseVisualStyleBackColor = true;
            this.btnCancelBtn.TabIndex = 1;
            // 
            // grpExtent
            // 
            this.grpExtent.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpExtent.Size = new System.Drawing.Size(540, 83);
            this.grpExtent.TabStop = false;
            this.grpExtent.Text = "Phạm vi xuất";
            this.grpExtent.TabIndex = 1;
            this.grpExtent.Controls.Add(this.fldExtent);
            // 
            // fldExtent
            // 
            this.fldExtent.Dock = System.Windows.Forms.DockStyle.Top;
            this.fldExtent.ColumnCount = 2;
            this.fldExtent.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 130F));
            this.fldExtent.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.fldExtent.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.fldExtent.RowCount = 1;
            this.fldExtent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 37F));
            this.fldExtent.Size = new System.Drawing.Size(400, 53);
            this.fldExtent.TabIndex = 0;
            this.fldExtent.Controls.Add(this.rdoAllFlow, 0, 0);
            this.fldExtent.SetColumnSpan(this.rdoAllFlow, 2);
            // 
            // rdoAllFlow
            // 
            this.rdoAllFlow.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.rdoAllFlow.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
            this.rdoAllFlow.WrapContents = false;
            this.rdoAllFlow.Size = new System.Drawing.Size(300, 29);
            this.rdoAllFlow.TabIndex = 0;
            this.rdoAllFlow.Controls.Add(this.rdoAll);
            this.rdoAllFlow.Controls.Add(this.rdoSelected);
            // 
            // rdoAll
            // 
            this.rdoAll.AutoSize = true;
            this.rdoAll.Size = new System.Drawing.Size(182, 19);
            this.rdoAll.Text = "Toàn bộ (12.458 bản ghi)";
            this.rdoAll.TabStop = true;
            this.rdoAll.Checked = true;
            this.rdoAll.UseVisualStyleBackColor = true;
            this.rdoAll.TabIndex = 0;
            // 
            // rdoSelected
            // 
            this.rdoSelected.AutoSize = true;
            this.rdoSelected.Size = new System.Drawing.Size(161, 19);
            this.rdoSelected.Text = "Bản ghi đang chọn (3)";
            this.rdoSelected.UseVisualStyleBackColor = true;
            this.rdoSelected.TabIndex = 1;
            // 
            // grpFile
            // 
            this.grpFile.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpFile.Size = new System.Drawing.Size(540, 119);
            this.grpFile.TabStop = false;
            this.grpFile.Text = "Định dạng và nơi lưu";
            this.grpFile.TabIndex = 2;
            this.grpFile.Controls.Add(this.fldFile);
            // 
            // fldFile
            // 
            this.fldFile.Dock = System.Windows.Forms.DockStyle.Top;
            this.fldFile.ColumnCount = 2;
            this.fldFile.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.fldFile.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.fldFile.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.fldFile.RowCount = 2;
            this.fldFile.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldFile.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.fldFile.Size = new System.Drawing.Size(400, 89);
            this.fldFile.TabIndex = 0;
            this.fldFile.Controls.Add(this.lbl_cboFormat, 0, 0);
            this.fldFile.Controls.Add(this.cboFormat, 1, 0);
            this.fldFile.Controls.Add(this.lbl_txtOutputFileFlow, 0, 1);
            this.fldFile.Controls.Add(this.txtOutputFileFlow, 1, 1);
            // 
            // lbl_cboFormat
            // 
            this.lbl_cboFormat.AutoSize = true;
            this.lbl_cboFormat.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_cboFormat.Size = new System.Drawing.Size(40, 15);
            this.lbl_cboFormat.Text = "Định dạng *";
            this.lbl_cboFormat.TabIndex = 0;
            // 
            // cboFormat
            // 
            this.cboFormat.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.cboFormat.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFormat.FormattingEnabled = true;
            this.cboFormat.Items.AddRange(new object[] {
            "CSV (UTF-8)",
            "Excel (.xlsx)"});
            this.cboFormat.SelectedIndex = 1;
            this.cboFormat.Size = new System.Drawing.Size(200, 23);
            this.cboFormat.TabIndex = 1;
            // 
            // lbl_txtOutputFileFlow
            // 
            this.lbl_txtOutputFileFlow.AutoSize = true;
            this.lbl_txtOutputFileFlow.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_txtOutputFileFlow.Size = new System.Drawing.Size(40, 15);
            this.lbl_txtOutputFileFlow.Text = "Tệp đích *";
            this.lbl_txtOutputFileFlow.TabIndex = 2;
            // 
            // txtOutputFileFlow
            // 
            this.txtOutputFileFlow.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtOutputFileFlow.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
            this.txtOutputFileFlow.WrapContents = false;
            this.txtOutputFileFlow.Size = new System.Drawing.Size(300, 34);
            this.txtOutputFileFlow.TabIndex = 3;
            this.txtOutputFileFlow.Controls.Add(this.txtOutputFile);
            this.txtOutputFileFlow.Controls.Add(this.btnBrowse);
            // 
            // txtOutputFile
            // 
            this.txtOutputFile.Size = new System.Drawing.Size(300, 23);
            this.txtOutputFile.Text = "BangXepHang_KB01.xlsx";
            this.txtOutputFile.TabIndex = 0;
            // 
            // btnBrowse
            // 
            this.btnBrowse.Size = new System.Drawing.Size(80, 28);
            this.btnBrowse.Text = "Duyệt…";
            this.btnBrowse.UseVisualStyleBackColor = true;
            this.btnBrowse.TabIndex = 1;
            // 
            // FrmExportTable
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(540, 248);
            this.Controls.Add(this.grpFile);
            this.Controls.Add(this.grpExtent);
            this.Controls.Add(this.pnlBtn);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.AcceptButton = this.btnSave;
            this.CancelButton = this.btnCancelBtn;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Name = "FrmExportTable";
            this.Text = "Xuất bảng ra CSV / Excel";
            this.pnlBtn.ResumeLayout(false);
            this.pnlBtn.PerformLayout();
            this.pnlBtnR.ResumeLayout(false);
            this.pnlBtnR.PerformLayout();
            this.grpExtent.ResumeLayout(false);
            this.grpExtent.PerformLayout();
            this.fldExtent.ResumeLayout(false);
            this.fldExtent.PerformLayout();
            this.rdoAllFlow.ResumeLayout(false);
            this.rdoAllFlow.PerformLayout();
            this.grpFile.ResumeLayout(false);
            this.grpFile.PerformLayout();
            this.fldFile.ResumeLayout(false);
            this.fldFile.PerformLayout();
            this.txtOutputFileFlow.ResumeLayout(false);
            this.txtOutputFileFlow.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlBtn;
        private System.Windows.Forms.FlowLayoutPanel pnlBtnR;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancelBtn;
        private System.Windows.Forms.GroupBox grpExtent;
        private System.Windows.Forms.TableLayoutPanel fldExtent;
        private System.Windows.Forms.FlowLayoutPanel rdoAllFlow;
        private System.Windows.Forms.RadioButton rdoAll;
        private System.Windows.Forms.RadioButton rdoSelected;
        private System.Windows.Forms.GroupBox grpFile;
        private System.Windows.Forms.TableLayoutPanel fldFile;
        private System.Windows.Forms.Label lbl_cboFormat;
        private System.Windows.Forms.ComboBox cboFormat;
        private System.Windows.Forms.Label lbl_txtOutputFileFlow;
        private System.Windows.Forms.FlowLayoutPanel txtOutputFileFlow;
        private System.Windows.Forms.TextBox txtOutputFile;
        private System.Windows.Forms.Button btnBrowse;
    }
}
