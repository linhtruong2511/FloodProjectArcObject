namespace FloodProject.Forms
{
    partial class FrmSplash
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
            this.pnlBanner = new System.Windows.Forms.Panel();
            this.lblCurrentName = new System.Windows.Forms.Label();
            this.pnlStatus = new System.Windows.Forms.Panel();
            this.fldLicense = new System.Windows.Forms.TableLayoutPanel();
            this.lbl_lblLicense = new System.Windows.Forms.Label();
            this.lblLicense = new System.Windows.Forms.Label();
            this.lbl_lblSA = new System.Windows.Forms.Label();
            this.lblSA = new System.Windows.Forms.Label();
            this.lbl_lblVersion = new System.Windows.Forms.Label();
            this.lblVersion = new System.Windows.Forms.Label();
            this.lblError = new System.Windows.Forms.Label();
            this.pnlProgress = new System.Windows.Forms.Panel();
            this.prgSplash = new System.Windows.Forms.ProgressBar();
            this.pnlBtnError = new System.Windows.Forms.Panel();
            this.pnlBtnErrorR = new System.Windows.Forms.FlowLayoutPanel();
            this.btnRetry = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.pnlBanner.SuspendLayout();
            this.pnlStatus.SuspendLayout();
            this.fldLicense.SuspendLayout();
            this.pnlProgress.SuspendLayout();
            this.pnlBtnError.SuspendLayout();
            this.pnlBtnErrorR.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlBanner
            // 
            this.pnlBanner.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBanner.BackColor = System.Drawing.Color.FromArgb(31, 78, 121);
            this.pnlBanner.Size = new System.Drawing.Size(520, 110);
            this.pnlBanner.TabIndex = 0;
            this.pnlBanner.Controls.Add(this.lblCurrentName);
            // 
            // lblCurrentName
            // 
            this.lblCurrentName.AutoSize = false;
            this.lblCurrentName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCurrentName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblCurrentName.ForeColor = System.Drawing.Color.White;
            this.lblCurrentName.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblCurrentName.Size = new System.Drawing.Size(520, 345);
            this.lblCurrentName.Text = "HỆ THỐNG GIS LỰA CHỌN VỊ TRÍ TRẠM CỨU HỘ LŨ LỤT";
            this.lblCurrentName.TabIndex = 0;
            // 
            // pnlStatus
            // 
            this.pnlStatus.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlStatus.Size = new System.Drawing.Size(520, 150);
            this.pnlStatus.TabIndex = 1;
            this.pnlStatus.Controls.Add(this.lblError);
            this.pnlStatus.Controls.Add(this.fldLicense);
            // 
            // fldLicense
            // 
            this.fldLicense.Dock = System.Windows.Forms.DockStyle.Top;
            this.fldLicense.ColumnCount = 2;
            this.fldLicense.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 140F));
            this.fldLicense.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.fldLicense.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.fldLicense.RowCount = 3;
            this.fldLicense.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.fldLicense.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.fldLicense.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.fldLicense.Size = new System.Drawing.Size(400, 106);
            this.fldLicense.TabIndex = 0;
            this.fldLicense.Controls.Add(this.lbl_lblLicense, 0, 0);
            this.fldLicense.Controls.Add(this.lblLicense, 1, 0);
            this.fldLicense.Controls.Add(this.lbl_lblSA, 0, 1);
            this.fldLicense.Controls.Add(this.lblSA, 1, 1);
            this.fldLicense.Controls.Add(this.lbl_lblVersion, 0, 2);
            this.fldLicense.Controls.Add(this.lblVersion, 1, 2);
            // 
            // lbl_lblLicense
            // 
            this.lbl_lblLicense.AutoSize = true;
            this.lbl_lblLicense.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_lblLicense.Size = new System.Drawing.Size(40, 15);
            this.lbl_lblLicense.Text = "Giấy phép ArcGIS";
            this.lbl_lblLicense.TabIndex = 0;
            // 
            // lblLicense
            // 
            this.lblLicense.AutoSize = true;
            this.lblLicense.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblLicense.ForeColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this.lblLicense.Size = new System.Drawing.Size(40, 15);
            this.lblLicense.Text = "Đã khởi tạo (Advanced)";
            this.lblLicense.TabIndex = 1;
            // 
            // lbl_lblSA
            // 
            this.lbl_lblSA.AutoSize = true;
            this.lbl_lblSA.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_lblSA.Size = new System.Drawing.Size(40, 15);
            this.lbl_lblSA.Text = "Spatial Analyst";
            this.lbl_lblSA.TabIndex = 2;
            // 
            // lblSA
            // 
            this.lblSA.AutoSize = true;
            this.lblSA.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblSA.ForeColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this.lblSA.Size = new System.Drawing.Size(40, 15);
            this.lblSA.Text = "Đã cấp phép";
            this.lblSA.TabIndex = 3;
            // 
            // lbl_lblVersion
            // 
            this.lbl_lblVersion.AutoSize = true;
            this.lbl_lblVersion.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_lblVersion.Size = new System.Drawing.Size(40, 15);
            this.lbl_lblVersion.Text = "Phiên bản";
            this.lbl_lblVersion.TabIndex = 4;
            // 
            // lblVersion
            // 
            this.lblVersion.AutoSize = true;
            this.lblVersion.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblVersion.Size = new System.Drawing.Size(40, 15);
            this.lblVersion.Text = "ArcObjects SDK 10.8 · .NET Framework 4.7.2";
            this.lblVersion.TabIndex = 5;
            // 
            // lblError
            // 
            this.lblError.AutoSize = false;
            this.lblError.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblError.ForeColor = System.Drawing.Color.FromArgb(198, 40, 40);
            this.lblError.Size = new System.Drawing.Size(520, 36);
            this.lblError.Text = "Không có giấy phép ArcGIS khả dụng (Engine/Basic/Standard/Advanced). Ứng dụng sẽ đóng lại.";
            this.lblError.TabIndex = 1;
            // 
            // pnlProgress
            // 
            this.pnlProgress.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlProgress.Size = new System.Drawing.Size(520, 345);
            this.pnlProgress.TabIndex = 2;
            this.pnlProgress.Controls.Add(this.pnlBtnError);
            this.pnlProgress.Controls.Add(this.prgSplash);
            // 
            // prgSplash
            // 
            this.prgSplash.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.prgSplash.Size = new System.Drawing.Size(200, 20);
            this.prgSplash.Value = 100;
            this.prgSplash.TabIndex = 0;
            // 
            // pnlBtnError
            // 
            this.pnlBtnError.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBtnError.Size = new System.Drawing.Size(520, 40);
            this.pnlBtnError.TabIndex = 1;
            this.pnlBtnError.Controls.Add(this.pnlBtnErrorR);
            // 
            // pnlBtnErrorR
            // 
            this.pnlBtnErrorR.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBtnErrorR.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.pnlBtnErrorR.WrapContents = false;
            this.pnlBtnErrorR.Padding = new System.Windows.Forms.Padding(0, 8, 8, 0);
            this.pnlBtnErrorR.Size = new System.Drawing.Size(300, 27);
            this.pnlBtnErrorR.TabIndex = 0;
            this.pnlBtnErrorR.Controls.Add(this.btnExit);
            this.pnlBtnErrorR.Controls.Add(this.btnRetry);
            // 
            // btnRetry
            // 
            this.btnRetry.Size = new System.Drawing.Size(88, 28);
            this.btnRetry.Text = "Thử lại";
            this.btnRetry.DialogResult = System.Windows.Forms.DialogResult.Retry;
            this.btnRetry.UseVisualStyleBackColor = true;
            this.btnRetry.TabIndex = 0;
            // 
            // btnExit
            // 
            this.btnExit.Size = new System.Drawing.Size(88, 28);
            this.btnExit.Text = "Thoát";
            this.btnExit.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.TabIndex = 1;
            // 
            // FrmSplash
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(520, 345);
            this.Controls.Add(this.pnlProgress);
            this.Controls.Add(this.pnlStatus);
            this.Controls.Add(this.pnlBanner);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FrmSplash";
            this.Text = "Khởi động";
            this.pnlBanner.ResumeLayout(false);
            this.pnlBanner.PerformLayout();
            this.pnlStatus.ResumeLayout(false);
            this.pnlStatus.PerformLayout();
            this.fldLicense.ResumeLayout(false);
            this.fldLicense.PerformLayout();
            this.pnlProgress.ResumeLayout(false);
            this.pnlProgress.PerformLayout();
            this.pnlBtnError.ResumeLayout(false);
            this.pnlBtnError.PerformLayout();
            this.pnlBtnErrorR.ResumeLayout(false);
            this.pnlBtnErrorR.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlBanner;
        private System.Windows.Forms.Label lblCurrentName;
        private System.Windows.Forms.Panel pnlStatus;
        private System.Windows.Forms.TableLayoutPanel fldLicense;
        private System.Windows.Forms.Label lbl_lblLicense;
        private System.Windows.Forms.Label lblLicense;
        private System.Windows.Forms.Label lbl_lblSA;
        private System.Windows.Forms.Label lblSA;
        private System.Windows.Forms.Label lbl_lblVersion;
        private System.Windows.Forms.Label lblVersion;
        private System.Windows.Forms.Label lblError;
        private System.Windows.Forms.Panel pnlProgress;
        private System.Windows.Forms.ProgressBar prgSplash;
        private System.Windows.Forms.Panel pnlBtnError;
        private System.Windows.Forms.FlowLayoutPanel pnlBtnErrorR;
        private System.Windows.Forms.Button btnRetry;
        private System.Windows.Forms.Button btnExit;
    }
}
