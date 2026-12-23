namespace FloodProject.Forms
{
    partial class UcOverlay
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chtDienTich_area = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend chtDienTich_legend = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series chtDienTich_s0 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.pnlBtn = new System.Windows.Forms.Panel();
            this.pnlBtnL = new System.Windows.Forms.FlowLayoutPanel();
            this.btnSymbology = new System.Windows.Forms.Button();
            this.pnlBtnR = new System.Windows.Forms.FlowLayoutPanel();
            this.btnRun = new System.Windows.Forms.Button();
            this.btnViewMap = new System.Windows.Forms.Button();
            this.grpCheck = new System.Windows.Forms.GroupBox();
            this.fldCheck = new System.Windows.Forms.TableLayoutPanel();
            this.lblK1 = new System.Windows.Forms.Label();
            this.lblK2 = new System.Windows.Forms.Label();
            this.lblK3 = new System.Windows.Forms.Label();
            this.splitRank = new System.Windows.Forms.SplitContainer();
            this.pnlLeft = new System.Windows.Forms.Panel();
            this.grpFormula = new System.Windows.Forms.GroupBox();
            this.fldFormula = new System.Windows.Forms.TableLayoutPanel();
            this.lblFormula = new System.Windows.Forms.Label();
            this.lbl_txtW = new System.Windows.Forms.Label();
            this.txtW = new System.Windows.Forms.TextBox();
            this.grpThresholdS = new System.Windows.Forms.GroupBox();
            this.dgvThresholdS = new System.Windows.Forms.DataGridView();
            this.dgvThresholdS_Color = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvThresholdS_Level = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvThresholdS_From = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvThresholdS_To = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.splitKQ = new System.Windows.Forms.SplitContainer();
            this.grpArea = new System.Windows.Forms.GroupBox();
            this.dgvArea = new System.Windows.Forms.DataGridView();
            this.dgvArea_Color = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvArea_Level = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvArea_Area = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvArea_Pct = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.grpChart = new System.Windows.Forms.GroupBox();
            this.chtArea = new System.Windows.Forms.DataVisualization.Charting.Chart();
            ((System.ComponentModel.ISupportInitialize)(this.splitRank)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvThresholdS)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitKQ)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvArea)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chtArea)).BeginInit();
            this.pnlBtn.SuspendLayout();
            this.pnlBtnL.SuspendLayout();
            this.pnlBtnR.SuspendLayout();
            this.grpCheck.SuspendLayout();
            this.fldCheck.SuspendLayout();
            this.splitRank.Panel1.SuspendLayout();
            this.splitRank.Panel2.SuspendLayout();
            this.splitRank.SuspendLayout();
            this.pnlLeft.SuspendLayout();
            this.grpFormula.SuspendLayout();
            this.fldFormula.SuspendLayout();
            this.grpThresholdS.SuspendLayout();
            this.splitKQ.Panel1.SuspendLayout();
            this.splitKQ.Panel2.SuspendLayout();
            this.splitKQ.SuspendLayout();
            this.grpArea.SuspendLayout();
            this.grpChart.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlBtn
            // 
            this.pnlBtn.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBtn.Size = new System.Drawing.Size(1060, 46);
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
            this.pnlBtnL.Size = new System.Drawing.Size(178, 27);
            this.pnlBtnL.TabIndex = 0;
            this.pnlBtnL.Controls.Add(this.btnSymbology);
            // 
            // btnSymbology
            // 
            this.btnSymbology.Size = new System.Drawing.Size(160, 28);
            this.btnSymbology.Text = "Chỉnh hiển thị raster…";
            this.btnSymbology.UseVisualStyleBackColor = true;
            this.btnSymbology.TabIndex = 0;
            // 
            // pnlBtnR
            // 
            this.pnlBtnR.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBtnR.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.pnlBtnR.WrapContents = false;
            this.pnlBtnR.Padding = new System.Windows.Forms.Padding(0, 8, 8, 0);
            this.pnlBtnR.Size = new System.Drawing.Size(300, 27);
            this.pnlBtnR.TabIndex = 1;
            this.pnlBtnR.Controls.Add(this.btnViewMap);
            this.pnlBtnR.Controls.Add(this.btnRun);
            // 
            // btnRun
            // 
            this.btnRun.Size = new System.Drawing.Size(88, 28);
            this.btnRun.Text = "Chạy";
            this.btnRun.UseVisualStyleBackColor = true;
            this.btnRun.TabIndex = 0;
            // 
            // btnViewMap
            // 
            this.btnViewMap.Size = new System.Drawing.Size(130, 28);
            this.btnViewMap.Text = "Xem trên bản đồ";
            this.btnViewMap.UseVisualStyleBackColor = true;
            this.btnViewMap.TabIndex = 1;
            // 
            // grpCheck
            // 
            this.grpCheck.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpCheck.Size = new System.Drawing.Size(1060, 128);
            this.grpCheck.TabStop = false;
            this.grpCheck.Text = "Kiểm tra đầu vào";
            this.grpCheck.TabIndex = 1;
            this.grpCheck.Controls.Add(this.fldCheck);
            // 
            // fldCheck
            // 
            this.fldCheck.Dock = System.Windows.Forms.DockStyle.Top;
            this.fldCheck.ColumnCount = 2;
            this.fldCheck.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 130F));
            this.fldCheck.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.fldCheck.Padding = new System.Windows.Forms.Padding(10, 4, 10, 4);
            this.fldCheck.RowCount = 3;
            this.fldCheck.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.fldCheck.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.fldCheck.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.fldCheck.Size = new System.Drawing.Size(400, 98);
            this.fldCheck.TabIndex = 0;
            this.fldCheck.Controls.Add(this.lblK1, 0, 0);
            this.fldCheck.SetColumnSpan(this.lblK1, 2);
            this.fldCheck.Controls.Add(this.lblK2, 0, 1);
            this.fldCheck.SetColumnSpan(this.lblK2, 2);
            this.fldCheck.Controls.Add(this.lblK3, 0, 2);
            this.fldCheck.SetColumnSpan(this.lblK3, 2);
            // 
            // lblK1
            // 
            this.lblK1.AutoSize = true;
            this.lblK1.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblK1.ForeColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this.lblK1.Size = new System.Drawing.Size(40, 15);
            this.lblK1.Text = "✔ 6 lớp tiêu chí chuẩn hóa cùng phạm vi, kích thước ô 30 m, EPSG:3405, căn lưới";
            this.lblK1.TabIndex = 0;
            // 
            // lblK2
            // 
            this.lblK2.AutoSize = true;
            this.lblK2.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblK2.ForeColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this.lblK2.Size = new System.Drawing.Size(40, 15);
            this.lblK2.Text = "✔ Lớp ràng buộc tổng hợp C_total đã tạo";
            this.lblK2.TabIndex = 1;
            // 
            // lblK3
            // 
            this.lblK3.AutoSize = true;
            this.lblK3.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblK3.ForeColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this.lblK3.Size = new System.Drawing.Size(40, 15);
            this.lblK3.Text = "✔ Trọng số đã áp dụng, CR = 0,005 < 0,10";
            this.lblK3.TabIndex = 2;
            // 
            // splitRank
            // 
            this.splitRank.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitRank.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitRank.Size = new System.Drawing.Size(1060, 560);
            this.splitRank.SplitterDistance = 430;
            this.splitRank.TabIndex = 2;
            this.splitRank.Panel1.Controls.Add(this.pnlLeft);
            this.splitRank.Panel2.Controls.Add(this.splitKQ);
            // 
            // pnlLeft
            // 
            this.pnlLeft.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlLeft.Size = new System.Drawing.Size(1060, 560);
            this.pnlLeft.TabIndex = 0;
            this.pnlLeft.Controls.Add(this.grpThresholdS);
            this.pnlLeft.Controls.Add(this.grpFormula);
            // 
            // grpFormula
            // 
            this.grpFormula.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpFormula.Size = new System.Drawing.Size(1060, 107);
            this.grpFormula.TabStop = false;
            this.grpFormula.Text = "Công thức";
            this.grpFormula.TabIndex = 0;
            this.grpFormula.Controls.Add(this.fldFormula);
            // 
            // fldFormula
            // 
            this.fldFormula.Dock = System.Windows.Forms.DockStyle.Top;
            this.fldFormula.ColumnCount = 2;
            this.fldFormula.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 80F));
            this.fldFormula.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.fldFormula.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.fldFormula.RowCount = 2;
            this.fldFormula.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.fldFormula.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldFormula.Size = new System.Drawing.Size(400, 77);
            this.fldFormula.TabIndex = 0;
            this.fldFormula.Controls.Add(this.lblFormula, 0, 0);
            this.fldFormula.SetColumnSpan(this.lblFormula, 2);
            this.fldFormula.Controls.Add(this.lbl_txtW, 0, 1);
            this.fldFormula.Controls.Add(this.txtW, 1, 1);
            // 
            // lblFormula
            // 
            this.lblFormula.AutoSize = true;
            this.lblFormula.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblFormula.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblFormula.Size = new System.Drawing.Size(40, 15);
            this.lblFormula.Text = "S = (Σ wᵢ · xᵢ) × Π cⱼ";
            this.lblFormula.TabIndex = 0;
            // 
            // lbl_txtW
            // 
            this.lbl_txtW.AutoSize = true;
            this.lbl_txtW.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_txtW.Size = new System.Drawing.Size(40, 15);
            this.lbl_txtW.Text = "Trọng số";
            this.lbl_txtW.TabIndex = 1;
            // 
            // txtW
            // 
            this.txtW.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtW.ReadOnly = true;
            this.txtW.Size = new System.Drawing.Size(100, 23);
            this.txtW.Text = "0,255 · 0,244 · 0,233 · 0,128 · 0,074 · 0,065";
            this.txtW.TabIndex = 2;
            // 
            // grpThresholdS
            // 
            this.grpThresholdS.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpThresholdS.Size = new System.Drawing.Size(1060, 560);
            this.grpThresholdS.TabStop = false;
            this.grpThresholdS.Text = "Ngưỡng phân mức S (mặc định chia đều)";
            this.grpThresholdS.TabIndex = 1;
            this.grpThresholdS.Controls.Add(this.dgvThresholdS);
            // 
            // dgvThresholdS
            // 
            this.dgvThresholdS.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvThresholdS.AllowUserToAddRows = false;
            this.dgvThresholdS.AllowUserToDeleteRows = false;
            this.dgvThresholdS.AllowUserToResizeRows = false;
            this.dgvThresholdS.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvThresholdS.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvThresholdS.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvThresholdS.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dgvThresholdS_Color,
            this.dgvThresholdS_Level,
            this.dgvThresholdS_From,
            this.dgvThresholdS_To});
            this.dgvThresholdS.RowHeadersVisible = false;
            this.dgvThresholdS.RowTemplate.Height = 23;
            this.dgvThresholdS.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvThresholdS.Size = new System.Drawing.Size(1060, 560);
            this.dgvThresholdS.TabIndex = 0;
            // 
            // dgvThresholdS_Color
            // 
            this.dgvThresholdS_Color.HeaderText = "Màu";
            this.dgvThresholdS_Color.Name = "dgvThresholdS_Color";
            this.dgvThresholdS_Color.FillWeight = 25.0F;
            // 
            // dgvThresholdS_Level
            // 
            this.dgvThresholdS_Level.HeaderText = "Mức";
            this.dgvThresholdS_Level.Name = "dgvThresholdS_Level";
            this.dgvThresholdS_Level.FillWeight = 100.0F;
            // 
            // dgvThresholdS_From
            // 
            this.dgvThresholdS_From.HeaderText = "Từ";
            this.dgvThresholdS_From.Name = "dgvThresholdS_From";
            this.dgvThresholdS_From.FillWeight = 45.0F;
            // 
            // dgvThresholdS_To
            // 
            this.dgvThresholdS_To.HeaderText = "Đến";
            this.dgvThresholdS_To.Name = "dgvThresholdS_To";
            this.dgvThresholdS_To.FillWeight = 45.0F;
            // 
            // splitKQ
            // 
            this.splitKQ.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitKQ.Orientation = System.Windows.Forms.Orientation.Horizontal;
            this.splitKQ.Size = new System.Drawing.Size(1060, 560);
            this.splitKQ.SplitterDistance = 215;
            this.splitKQ.TabIndex = 1;
            this.splitKQ.Panel1.Controls.Add(this.grpArea);
            this.splitKQ.Panel2.Controls.Add(this.grpChart);
            // 
            // grpArea
            // 
            this.grpArea.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpArea.Size = new System.Drawing.Size(1060, 560);
            this.grpArea.TabStop = false;
            this.grpArea.Text = "Thống kê diện tích theo mức";
            this.grpArea.TabIndex = 0;
            this.grpArea.Controls.Add(this.dgvArea);
            // 
            // dgvArea
            // 
            this.dgvArea.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvArea.AllowUserToAddRows = false;
            this.dgvArea.AllowUserToDeleteRows = false;
            this.dgvArea.AllowUserToResizeRows = false;
            this.dgvArea.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvArea.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvArea.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvArea.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dgvArea_Color,
            this.dgvArea_Level,
            this.dgvArea_Area,
            this.dgvArea_Pct});
            this.dgvArea.ReadOnly = true;
            this.dgvArea.RowHeadersVisible = false;
            this.dgvArea.RowTemplate.Height = 23;
            this.dgvArea.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvArea.Size = new System.Drawing.Size(1060, 560);
            this.dgvArea.TabIndex = 0;
            // 
            // dgvArea_Color
            // 
            this.dgvArea_Color.HeaderText = "Màu";
            this.dgvArea_Color.Name = "dgvArea_Color";
            this.dgvArea_Color.FillWeight = 25.0F;
            // 
            // dgvArea_Level
            // 
            this.dgvArea_Level.HeaderText = "Mức thích nghi";
            this.dgvArea_Level.Name = "dgvArea_Level";
            this.dgvArea_Level.FillWeight = 120.0F;
            // 
            // dgvArea_Area
            // 
            this.dgvArea_Area.HeaderText = "Diện tích (ha)";
            this.dgvArea_Area.Name = "dgvArea_Area";
            this.dgvArea_Area.FillWeight = 80.0F;
            // 
            // dgvArea_Pct
            // 
            this.dgvArea_Pct.HeaderText = "Tỷ lệ %";
            this.dgvArea_Pct.Name = "dgvArea_Pct";
            this.dgvArea_Pct.FillWeight = 60.0F;
            // 
            // grpChart
            // 
            this.grpChart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpChart.Size = new System.Drawing.Size(1060, 560);
            this.grpChart.TabStop = false;
            this.grpChart.Text = "Biểu đồ diện tích";
            this.grpChart.TabIndex = 1;
            this.grpChart.Controls.Add(this.chtArea);
            // 
            // chtArea
            // 
            this.chtArea.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chtArea.Size = new System.Drawing.Size(1060, 560);
            this.chtArea.TabIndex = 0;
            chtDienTich_area.Name = "ChartArea1";
            this.chtArea.ChartAreas.Add(chtDienTich_area);
            chtDienTich_legend.Name = "Legend1";
            this.chtArea.Legends.Add(chtDienTich_legend);
            chtDienTich_s0.ChartArea = "ChartArea1";
            chtDienTich_s0.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Column;
            chtDienTich_s0.Legend = "Legend1";
            chtDienTich_s0.Name = "Diện tích (ha)";
            this.chtArea.Series.Add(chtDienTich_s0);
            // 
            // UcOverlay
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Size = new System.Drawing.Size(1060, 560);
            this.Controls.Add(this.splitRank);
            this.Controls.Add(this.grpCheck);
            this.Controls.Add(this.pnlBtn);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "UcOverlay";
            this.pnlBtn.ResumeLayout(false);
            this.pnlBtn.PerformLayout();
            this.pnlBtnL.ResumeLayout(false);
            this.pnlBtnL.PerformLayout();
            this.pnlBtnR.ResumeLayout(false);
            this.pnlBtnR.PerformLayout();
            this.grpCheck.ResumeLayout(false);
            this.grpCheck.PerformLayout();
            this.fldCheck.ResumeLayout(false);
            this.fldCheck.PerformLayout();
            this.splitRank.Panel1.ResumeLayout(false);
            this.splitRank.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitRank)).EndInit();
            this.splitRank.ResumeLayout(false);
            this.splitRank.PerformLayout();
            this.pnlLeft.ResumeLayout(false);
            this.pnlLeft.PerformLayout();
            this.grpFormula.ResumeLayout(false);
            this.grpFormula.PerformLayout();
            this.fldFormula.ResumeLayout(false);
            this.fldFormula.PerformLayout();
            this.grpThresholdS.ResumeLayout(false);
            this.grpThresholdS.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvThresholdS)).EndInit();
            this.splitKQ.Panel1.ResumeLayout(false);
            this.splitKQ.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitKQ)).EndInit();
            this.splitKQ.ResumeLayout(false);
            this.splitKQ.PerformLayout();
            this.grpArea.ResumeLayout(false);
            this.grpArea.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvArea)).EndInit();
            this.grpChart.ResumeLayout(false);
            this.grpChart.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chtArea)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlBtn;
        private System.Windows.Forms.FlowLayoutPanel pnlBtnL;
        private System.Windows.Forms.Button btnSymbology;
        private System.Windows.Forms.FlowLayoutPanel pnlBtnR;
        private System.Windows.Forms.Button btnRun;
        private System.Windows.Forms.Button btnViewMap;
        private System.Windows.Forms.GroupBox grpCheck;
        private System.Windows.Forms.TableLayoutPanel fldCheck;
        private System.Windows.Forms.Label lblK1;
        private System.Windows.Forms.Label lblK2;
        private System.Windows.Forms.Label lblK3;
        private System.Windows.Forms.SplitContainer splitRank;
        private System.Windows.Forms.Panel pnlLeft;
        private System.Windows.Forms.GroupBox grpFormula;
        private System.Windows.Forms.TableLayoutPanel fldFormula;
        private System.Windows.Forms.Label lblFormula;
        private System.Windows.Forms.Label lbl_txtW;
        private System.Windows.Forms.TextBox txtW;
        private System.Windows.Forms.GroupBox grpThresholdS;
        private System.Windows.Forms.DataGridView dgvThresholdS;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvThresholdS_Color;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvThresholdS_Level;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvThresholdS_From;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvThresholdS_To;
        private System.Windows.Forms.SplitContainer splitKQ;
        private System.Windows.Forms.GroupBox grpArea;
        private System.Windows.Forms.DataGridView dgvArea;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvArea_Color;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvArea_Level;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvArea_Area;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvArea_Pct;
        private System.Windows.Forms.GroupBox grpChart;
        private System.Windows.Forms.DataVisualization.Charting.Chart chtArea;
    }
}
