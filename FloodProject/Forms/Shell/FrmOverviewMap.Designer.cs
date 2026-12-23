namespace FloodProject.Forms
{
    partial class FrmOverviewMap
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
            this.lblHint = new System.Windows.Forms.Label();
            this.pnlStatus = new System.Windows.Forms.Panel();
            this.lblExtent = new System.Windows.Forms.Label();
            this.axOverview = new ESRI.ArcGIS.Controls.AxMapControl();
            ((System.ComponentModel.ISupportInitialize)(this.axOverview)).BeginInit();
            this.pnlStatus.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblHint
            // 
            this.lblHint.AutoSize = false;
            this.lblHint.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblHint.ForeColor = System.Drawing.Color.FromArgb(102, 102, 102);
            this.lblHint.Size = new System.Drawing.Size(360, 36);
            this.lblHint.Text = "Khung đỏ = phạm vi đang xem trên bản đồ chính. Kéo khung hoặc nhấp chuột để dịch bản đồ.";
            this.lblHint.TabIndex = 0;
            // 
            // pnlStatus
            // 
            this.pnlStatus.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlStatus.Size = new System.Drawing.Size(360, 24);
            this.pnlStatus.TabIndex = 1;
            this.pnlStatus.Controls.Add(this.lblExtent);
            // 
            // lblExtent
            // 
            this.lblExtent.AutoSize = false;
            this.lblExtent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblExtent.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblExtent.Size = new System.Drawing.Size(360, 330);
            this.lblExtent.Text = "Phạm vi: toàn cảnh · Tỷ lệ 1:250000";
            this.lblExtent.TabIndex = 0;
            // 
            // axOverview
            // 
            this.axOverview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.axOverview.Size = new System.Drawing.Size(360, 330);
            this.axOverview.TabIndex = 2;
            // 
            // FrmOverviewMap
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(360, 330);
            this.Controls.Add(this.axOverview);
            this.Controls.Add(this.pnlStatus);
            this.Controls.Add(this.lblHint);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Name = "FrmOverviewMap";
            this.Text = "Bản đồ tổng quan";
            this.pnlStatus.ResumeLayout(false);
            this.pnlStatus.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.axOverview)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.Panel pnlStatus;
        private System.Windows.Forms.Label lblExtent;
        private ESRI.ArcGIS.Controls.AxMapControl axOverview;
    }
}
