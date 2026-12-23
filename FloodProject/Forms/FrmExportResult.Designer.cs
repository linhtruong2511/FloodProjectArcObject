namespace FloodProject.Forms
{
    partial class FrmExportResult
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
            this.btnOpenFolder = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.lblSuccess = new System.Windows.Forms.Label();
            this.pnlList = new System.Windows.Forms.Panel();
            this.lstFiles = new System.Windows.Forms.ListBox();
            this.pnlBtn.SuspendLayout();
            this.pnlBtnR.SuspendLayout();
            this.pnlList.SuspendLayout();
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
            this.pnlBtnR.Controls.Add(this.btnClose);
            this.pnlBtnR.Controls.Add(this.btnOpenFolder);
            // 
            // btnOpenFolder
            // 
            this.btnOpenFolder.Size = new System.Drawing.Size(110, 28);
            this.btnOpenFolder.Text = "Mở thư mục";
            this.btnOpenFolder.UseVisualStyleBackColor = true;
            this.btnOpenFolder.TabIndex = 0;
            // 
            // btnClose
            // 
            this.btnClose.Size = new System.Drawing.Size(88, 28);
            this.btnClose.Text = "Đóng";
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.TabIndex = 1;
            // 
            // lblSuccess
            // 
            this.lblSuccess.AutoSize = false;
            this.lblSuccess.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblSuccess.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblSuccess.ForeColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this.lblSuccess.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSuccess.Size = new System.Drawing.Size(520, 34);
            this.lblSuccess.Text = "✔ Xuất thành công. Các tệp đã tạo:";
            this.lblSuccess.TabIndex = 1;
            // 
            // pnlList
            // 
            this.pnlList.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlList.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.pnlList.Size = new System.Drawing.Size(520, 130);
            this.pnlList.TabIndex = 2;
            this.pnlList.Controls.Add(this.lstFiles);
            // 
            // lstFiles
            // 
            this.lstFiles.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstFiles.FormattingEnabled = true;
            this.lstFiles.Items.AddRange(new object[] {
            "BangXepHang_KB01.xlsx"});
            this.lstFiles.Size = new System.Drawing.Size(520, 210);
            this.lstFiles.TabIndex = 0;
            // 
            // FrmExportResult
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(520, 210);
            this.Controls.Add(this.pnlList);
            this.Controls.Add(this.lblSuccess);
            this.Controls.Add(this.pnlBtn);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.AcceptButton = this.btnClose;
            this.CancelButton = this.btnClose;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Name = "FrmExportResult";
            this.Text = "Kết quả xuất";
            this.pnlBtn.ResumeLayout(false);
            this.pnlBtn.PerformLayout();
            this.pnlBtnR.ResumeLayout(false);
            this.pnlBtnR.PerformLayout();
            this.pnlList.ResumeLayout(false);
            this.pnlList.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlBtn;
        private System.Windows.Forms.FlowLayoutPanel pnlBtnR;
        private System.Windows.Forms.Button btnOpenFolder;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label lblSuccess;
        private System.Windows.Forms.Panel pnlList;
        private System.Windows.Forms.ListBox lstFiles;
    }
}
