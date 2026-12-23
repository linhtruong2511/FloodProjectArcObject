namespace FloodProject.Forms
{
    partial class FrmSuitabilityMap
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
            this.btnWeights = new System.Windows.Forms.Button();
            this.pnlBtnR = new System.Windows.Forms.FlowLayoutPanel();
            this.btnClose = new System.Windows.Forms.Button();
            this.pnlScenario = new System.Windows.Forms.Panel();
            this.lblScenario = new System.Windows.Forms.Label();
            this.tabSteps = new System.Windows.Forms.TabControl();
            this.tpCreate = new System.Windows.Forms.TabPage();
            this.ucCreateCriterionLayer = new FloodProject.Forms.UcCreateCriterionLayer();
            this.tpStandard = new System.Windows.Forms.TabPage();
            this.ucStandardize = new FloodProject.Forms.UcStandardize();
            this.tpConstraints = new System.Windows.Forms.TabPage();
            this.ucConstraints = new FloodProject.Forms.UcConstraints();
            this.tpOverlay = new System.Windows.Forms.TabPage();
            this.ucOverlay = new FloodProject.Forms.UcOverlay();
            this.pnlBtn.SuspendLayout();
            this.pnlBtnL.SuspendLayout();
            this.pnlBtnR.SuspendLayout();
            this.pnlScenario.SuspendLayout();
            this.tabSteps.SuspendLayout();
            this.tpCreate.SuspendLayout();
            this.tpStandard.SuspendLayout();
            this.tpConstraints.SuspendLayout();
            this.tpOverlay.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlBtn
            // 
            this.pnlBtn.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBtn.Size = new System.Drawing.Size(1100, 46);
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
            this.pnlBtnL.Size = new System.Drawing.Size(168, 27);
            this.pnlBtnL.TabIndex = 0;
            this.pnlBtnL.Controls.Add(this.btnWeights);
            // 
            // btnWeights
            // 
            this.btnWeights.Size = new System.Drawing.Size(150, 28);
            this.btnWeights.Text = "Xác định trọng số…";
            this.btnWeights.UseVisualStyleBackColor = true;
            this.btnWeights.TabIndex = 0;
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
            // 
            // btnClose
            // 
            this.btnClose.Size = new System.Drawing.Size(88, 28);
            this.btnClose.Text = "Đóng";
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.TabIndex = 0;
            // 
            // pnlScenario
            // 
            this.pnlScenario.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlScenario.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.pnlScenario.Size = new System.Drawing.Size(1100, 36);
            this.pnlScenario.TabIndex = 1;
            this.pnlScenario.Controls.Add(this.lblScenario);
            // 
            // lblScenario
            // 
            this.lblScenario.AutoSize = false;
            this.lblScenario.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblScenario.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblScenario.ForeColor = System.Drawing.Color.FromArgb(31, 78, 121);
            this.lblScenario.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblScenario.Size = new System.Drawing.Size(1100, 680);
            this.lblScenario.Text = "Kịch bản: KB01 – Cơ sở   ·   Môi trường: RanhGioiNghienCuu, 30 m, EPSG:3405   ·   Trọng số: đã áp dụng, CR = 0,005 (nhất quán)";
            this.lblScenario.TabIndex = 0;
            // 
            // tabSteps
            // 
            this.tabSteps.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabSteps.SelectedIndex = 0;
            this.tabSteps.Size = new System.Drawing.Size(1100, 680);
            this.tabSteps.TabIndex = 2;
            this.tabSteps.Controls.Add(this.tpCreate);
            this.tabSteps.Controls.Add(this.tpStandard);
            this.tabSteps.Controls.Add(this.tpConstraints);
            this.tabSteps.Controls.Add(this.tpOverlay);
            // 
            // tpCreate
            // 
            this.tpCreate.Padding = new System.Windows.Forms.Padding(8, 8, 8, 8);
            this.tpCreate.Size = new System.Drawing.Size(200, 100);
            this.tpCreate.Text = "1. Tạo lớp tiêu chí";
            this.tpCreate.UseVisualStyleBackColor = true;
            this.tpCreate.Controls.Add(this.ucCreateCriterionLayer);
            // 
            // ucCreateCriterionLayer
            // 
            this.ucCreateCriterionLayer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ucCreateCriterionLayer.Size = new System.Drawing.Size(1100, 680);
            this.ucCreateCriterionLayer.TabIndex = 0;
            // 
            // tpStandard
            // 
            this.tpStandard.Padding = new System.Windows.Forms.Padding(8, 8, 8, 8);
            this.tpStandard.Size = new System.Drawing.Size(200, 100);
            this.tpStandard.Text = "2. Chuẩn hóa";
            this.tpStandard.UseVisualStyleBackColor = true;
            this.tpStandard.Controls.Add(this.ucStandardize);
            // 
            // ucStandardize
            // 
            this.ucStandardize.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ucStandardize.Size = new System.Drawing.Size(1100, 680);
            this.ucStandardize.TabIndex = 0;
            // 
            // tpConstraints
            // 
            this.tpConstraints.Padding = new System.Windows.Forms.Padding(8, 8, 8, 8);
            this.tpConstraints.Size = new System.Drawing.Size(200, 100);
            this.tpConstraints.Text = "3. Ràng buộc";
            this.tpConstraints.UseVisualStyleBackColor = true;
            this.tpConstraints.Controls.Add(this.ucConstraints);
            // 
            // ucConstraints
            // 
            this.ucConstraints.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ucConstraints.Size = new System.Drawing.Size(1100, 680);
            this.ucConstraints.TabIndex = 0;
            // 
            // tpOverlay
            // 
            this.tpOverlay.Padding = new System.Windows.Forms.Padding(8, 8, 8, 8);
            this.tpOverlay.Size = new System.Drawing.Size(200, 100);
            this.tpOverlay.Text = "4. Chồng xếp & bản đồ thích nghi";
            this.tpOverlay.UseVisualStyleBackColor = true;
            this.tpOverlay.Controls.Add(this.ucOverlay);
            // 
            // ucOverlay
            // 
            this.ucOverlay.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ucOverlay.Size = new System.Drawing.Size(1100, 680);
            this.ucOverlay.TabIndex = 0;
            // 
            // FrmSuitabilityMap
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 680);
            this.Controls.Add(this.tabSteps);
            this.Controls.Add(this.pnlScenario);
            this.Controls.Add(this.pnlBtn);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Name = "FrmSuitabilityMap";
            this.Text = "Xây dựng bản đồ thích nghi";
            this.pnlBtn.ResumeLayout(false);
            this.pnlBtn.PerformLayout();
            this.pnlBtnL.ResumeLayout(false);
            this.pnlBtnL.PerformLayout();
            this.pnlBtnR.ResumeLayout(false);
            this.pnlBtnR.PerformLayout();
            this.pnlScenario.ResumeLayout(false);
            this.pnlScenario.PerformLayout();
            this.tabSteps.ResumeLayout(false);
            this.tabSteps.PerformLayout();
            this.tpCreate.ResumeLayout(false);
            this.tpCreate.PerformLayout();
            this.tpStandard.ResumeLayout(false);
            this.tpStandard.PerformLayout();
            this.tpConstraints.ResumeLayout(false);
            this.tpConstraints.PerformLayout();
            this.tpOverlay.ResumeLayout(false);
            this.tpOverlay.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlBtn;
        private System.Windows.Forms.FlowLayoutPanel pnlBtnL;
        private System.Windows.Forms.Button btnWeights;
        private System.Windows.Forms.FlowLayoutPanel pnlBtnR;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Panel pnlScenario;
        private System.Windows.Forms.Label lblScenario;
        private System.Windows.Forms.TabControl tabSteps;
        private System.Windows.Forms.TabPage tpCreate;
        private FloodProject.Forms.UcCreateCriterionLayer ucCreateCriterionLayer;
        private System.Windows.Forms.TabPage tpStandard;
        private FloodProject.Forms.UcStandardize ucStandardize;
        private System.Windows.Forms.TabPage tpConstraints;
        private FloodProject.Forms.UcConstraints ucConstraints;
        private System.Windows.Forms.TabPage tpOverlay;
        private FloodProject.Forms.UcOverlay ucOverlay;
    }
}
