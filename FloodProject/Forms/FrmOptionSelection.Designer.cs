namespace FloodProject.Forms
{
    partial class FrmOptionSelection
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
            this.statusPA = new System.Windows.Forms.StatusStrip();
            this.pnlBtn = new System.Windows.Forms.Panel();
            this.pnlBtnL = new System.Windows.Forms.FlowLayoutPanel();
            this.btnZoomIn = new System.Windows.Forms.Button();
            this.btnExtent = new System.Windows.Forms.Button();
            this.btnExport = new System.Windows.Forms.Button();
            this.pnlBtnR = new System.Windows.Forms.FlowLayoutPanel();
            this.btnClose = new System.Windows.Forms.Button();
            this.grpParam = new System.Windows.Forms.GroupBox();
            this.fldParam = new System.Windows.Forms.TableLayoutPanel();
            this.lbl_rdoLevelFlow = new System.Windows.Forms.Label();
            this.rdoLevelFlow = new System.Windows.Forms.FlowLayoutPanel();
            this.rdoLevel = new System.Windows.Forms.RadioButton();
            this.rdoThreshold = new System.Windows.Forms.RadioButton();
            this.numThreshold = new System.Windows.Forms.NumericUpDown();
            this.lbl_numArea = new System.Windows.Forms.Label();
            this.numArea = new System.Windows.Forms.NumericUpDown();
            this.lbl_numOptions = new System.Windows.Forms.Label();
            this.numOptions = new System.Windows.Forms.NumericUpDown();
            this.lbl_numRadius = new System.Windows.Forms.Label();
            this.numRadius = new System.Windows.Forms.NumericUpDown();
            this.pnlRun = new System.Windows.Forms.Panel();
            this.flwRun = new System.Windows.Forms.FlowLayoutPanel();
            this.btnRun = new System.Windows.Forms.Button();
            this.splitPA = new System.Windows.Forms.SplitContainer();
            this.grpRanking = new System.Windows.Forms.GroupBox();
            this.dgvRanking = new System.Windows.Forms.DataGridView();
            this.dgvRanking_Rank = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvRanking_Code = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvRanking_Area_m2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvRanking_Area_ha = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvRanking_Score = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvRanking_Distance = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvRanking_Households = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvRanking_Slope = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.grpDetail = new System.Windows.Forms.GroupBox();
            this.fldDetail = new System.Windows.Forms.TableLayoutPanel();
            this.lbl_txtCode = new System.Windows.Forms.Label();
            this.txtCode = new System.Windows.Forms.TextBox();
            this.lbl_txtAreaShort = new System.Windows.Forms.Label();
            this.txtAreaShort = new System.Windows.Forms.TextBox();
            this.lbl_txtScore = new System.Windows.Forms.Label();
            this.txtScore = new System.Windows.Forms.TextBox();
            this.lbl_txtDistance = new System.Windows.Forms.Label();
            this.txtDistance = new System.Windows.Forms.TextBox();
            this.lbl_txtHouseholds = new System.Windows.Forms.Label();
            this.txtHouseholds = new System.Windows.Forms.TextBox();
            this.lbl_txtSlope = new System.Windows.Forms.Label();
            this.txtSlope = new System.Windows.Forms.TextBox();
            this.lbl_txtCenter = new System.Windows.Forms.Label();
            this.txtCenter = new System.Windows.Forms.TextBox();
            this.picPA = new System.Windows.Forms.Panel();
            this.picPALbl = new System.Windows.Forms.Label();
            this.slResult = new System.Windows.Forms.ToolStripStatusLabel();
            this.slScenarioShort = new System.Windows.Forms.ToolStripStatusLabel();
            ((System.ComponentModel.ISupportInitialize)(this.numThreshold)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numArea)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numOptions)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numRadius)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitPA)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRanking)).BeginInit();
            this.statusPA.SuspendLayout();
            this.pnlBtn.SuspendLayout();
            this.pnlBtnL.SuspendLayout();
            this.pnlBtnR.SuspendLayout();
            this.grpParam.SuspendLayout();
            this.fldParam.SuspendLayout();
            this.rdoLevelFlow.SuspendLayout();
            this.pnlRun.SuspendLayout();
            this.flwRun.SuspendLayout();
            this.splitPA.Panel1.SuspendLayout();
            this.splitPA.Panel2.SuspendLayout();
            this.splitPA.SuspendLayout();
            this.grpRanking.SuspendLayout();
            this.grpDetail.SuspendLayout();
            this.fldDetail.SuspendLayout();
            this.picPA.SuspendLayout();
            this.SuspendLayout();
            // 
            // statusPA
            // 
            this.statusPA.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.statusPA.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusPA.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.slResult,
            this.slScenarioShort});
            this.statusPA.Size = new System.Drawing.Size(300, 22);
            this.statusPA.Text = "statusPA";
            // 
            // pnlBtn
            // 
            this.pnlBtn.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBtn.Size = new System.Drawing.Size(1140, 48);
            this.pnlBtn.TabIndex = 1;
            this.pnlBtn.Controls.Add(this.pnlBtnR);
            this.pnlBtn.Controls.Add(this.pnlBtnL);
            // 
            // pnlBtnL
            // 
            this.pnlBtnL.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlBtnL.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
            this.pnlBtnL.WrapContents = false;
            this.pnlBtnL.Padding = new System.Windows.Forms.Padding(8, 8, 0, 0);
            this.pnlBtnL.Size = new System.Drawing.Size(560, 27);
            this.pnlBtnL.TabIndex = 0;
            this.pnlBtnL.Controls.Add(this.btnZoomIn);
            this.pnlBtnL.Controls.Add(this.btnExtent);
            this.pnlBtnL.Controls.Add(this.btnExport);
            // 
            // btnZoomIn
            // 
            this.btnZoomIn.Size = new System.Drawing.Size(150, 28);
            this.btnZoomIn.Text = "Phóng tới phương án";
            this.btnZoomIn.UseVisualStyleBackColor = true;
            this.btnZoomIn.TabIndex = 0;
            // 
            // btnExtent
            // 
            this.btnExtent.Size = new System.Drawing.Size(210, 28);
            this.btnExtent.Text = "Xác định phạm vi phục vụ (KK)";
            this.btnExtent.UseVisualStyleBackColor = true;
            this.btnExtent.TabIndex = 1;
            // 
            // btnExport
            // 
            this.btnExport.Size = new System.Drawing.Size(170, 28);
            this.btnExport.Text = "Xuất bảng xếp hạng (KK)";
            this.btnExport.UseVisualStyleBackColor = true;
            this.btnExport.TabIndex = 2;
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
            // grpParam
            // 
            this.grpParam.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpParam.Size = new System.Drawing.Size(1140, 114);
            this.grpParam.TabStop = false;
            this.grpParam.Text = "Tham số trích xuất";
            this.grpParam.TabIndex = 2;
            this.grpParam.Controls.Add(this.fldParam);
            // 
            // fldParam
            // 
            this.fldParam.Dock = System.Windows.Forms.DockStyle.Top;
            this.fldParam.ColumnCount = 4;
            this.fldParam.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.fldParam.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.fldParam.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.fldParam.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.fldParam.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.fldParam.RowCount = 2;
            this.fldParam.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 37F));
            this.fldParam.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldParam.Size = new System.Drawing.Size(400, 84);
            this.fldParam.TabIndex = 0;
            this.fldParam.Controls.Add(this.lbl_rdoLevelFlow, 0, 0);
            this.fldParam.Controls.Add(this.rdoLevelFlow, 1, 0);
            this.fldParam.Controls.Add(this.lbl_numArea, 2, 0);
            this.fldParam.Controls.Add(this.numArea, 3, 0);
            this.fldParam.Controls.Add(this.lbl_numOptions, 0, 1);
            this.fldParam.Controls.Add(this.numOptions, 1, 1);
            this.fldParam.Controls.Add(this.lbl_numRadius, 2, 1);
            this.fldParam.Controls.Add(this.numRadius, 3, 1);
            // 
            // lbl_rdoLevelFlow
            // 
            this.lbl_rdoLevelFlow.AutoSize = true;
            this.lbl_rdoLevelFlow.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_rdoLevelFlow.Size = new System.Drawing.Size(40, 15);
            this.lbl_rdoLevelFlow.Text = "Mức / ngưỡng S *";
            this.lbl_rdoLevelFlow.TabIndex = 0;
            // 
            // rdoLevelFlow
            // 
            this.rdoLevelFlow.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.rdoLevelFlow.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
            this.rdoLevelFlow.WrapContents = false;
            this.rdoLevelFlow.Size = new System.Drawing.Size(300, 29);
            this.rdoLevelFlow.TabIndex = 1;
            this.rdoLevelFlow.Controls.Add(this.rdoLevel);
            this.rdoLevelFlow.Controls.Add(this.rdoThreshold);
            this.rdoLevelFlow.Controls.Add(this.numThreshold);
            // 
            // rdoLevel
            // 
            this.rdoLevel.AutoSize = true;
            this.rdoLevel.Size = new System.Drawing.Size(119, 19);
            this.rdoLevel.Text = "Mức Rất phù hợp";
            this.rdoLevel.TabStop = true;
            this.rdoLevel.Checked = true;
            this.rdoLevel.UseVisualStyleBackColor = true;
            this.rdoLevel.TabIndex = 0;
            // 
            // rdoThreshold
            // 
            this.rdoThreshold.AutoSize = true;
            this.rdoThreshold.Size = new System.Drawing.Size(40, 19);
            this.rdoThreshold.Text = "S ≥";
            this.rdoThreshold.UseVisualStyleBackColor = true;
            this.rdoThreshold.TabIndex = 1;
            // 
            // numThreshold
            // 
            this.numThreshold.DecimalPlaces = 2;
            this.numThreshold.Maximum = new decimal(new int[] {5, 0, 0, 0});
            this.numThreshold.Minimum = new decimal(new int[] {0, 0, 0, 0});
            this.numThreshold.Size = new System.Drawing.Size(80, 23);
            this.numThreshold.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numThreshold.Value = new decimal(new int[] {4, 0, 0, 0});
            this.numThreshold.TabIndex = 2;
            // 
            // lbl_numArea
            // 
            this.lbl_numArea.AutoSize = true;
            this.lbl_numArea.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_numArea.Size = new System.Drawing.Size(40, 15);
            this.lbl_numArea.Text = "Diện tích tối thiểu (m²)";
            this.lbl_numArea.TabIndex = 2;
            // 
            // numArea
            // 
            this.numArea.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.numArea.Maximum = new decimal(new int[] {100000000, 0, 0, 0});
            this.numArea.Minimum = new decimal(new int[] {1, 0, 0, 0});
            this.numArea.Size = new System.Drawing.Size(110, 23);
            this.numArea.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numArea.Value = new decimal(new int[] {5000, 0, 0, 0});
            this.numArea.TabIndex = 3;
            // 
            // lbl_numOptions
            // 
            this.lbl_numOptions.AutoSize = true;
            this.lbl_numOptions.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_numOptions.Size = new System.Drawing.Size(40, 15);
            this.lbl_numOptions.Text = "Số phương án đề xuất *";
            this.lbl_numOptions.TabIndex = 4;
            // 
            // numOptions
            // 
            this.numOptions.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.numOptions.Maximum = new decimal(new int[] {1000, 0, 0, 0});
            this.numOptions.Minimum = new decimal(new int[] {1, 0, 0, 0});
            this.numOptions.Size = new System.Drawing.Size(80, 23);
            this.numOptions.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numOptions.Value = new decimal(new int[] {5, 0, 0, 0});
            this.numOptions.TabIndex = 5;
            // 
            // lbl_numRadius
            // 
            this.lbl_numRadius.AutoSize = true;
            this.lbl_numRadius.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_numRadius.Size = new System.Drawing.Size(40, 15);
            this.lbl_numRadius.Text = "Bán kính phục vụ (m)";
            this.lbl_numRadius.TabIndex = 6;
            // 
            // numRadius
            // 
            this.numRadius.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.numRadius.Maximum = new decimal(new int[] {100000, 0, 0, 0});
            this.numRadius.Minimum = new decimal(new int[] {1, 0, 0, 0});
            this.numRadius.Size = new System.Drawing.Size(110, 23);
            this.numRadius.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numRadius.Value = new decimal(new int[] {2000, 0, 0, 0});
            this.numRadius.TabIndex = 7;
            // 
            // pnlRun
            // 
            this.pnlRun.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlRun.Size = new System.Drawing.Size(1140, 38);
            this.pnlRun.TabIndex = 3;
            this.pnlRun.Controls.Add(this.flwRun);
            // 
            // flwRun
            // 
            this.flwRun.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flwRun.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
            this.flwRun.WrapContents = false;
            this.flwRun.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.flwRun.Size = new System.Drawing.Size(300, 27);
            this.flwRun.TabIndex = 0;
            this.flwRun.Controls.Add(this.btnRun);
            // 
            // btnRun
            // 
            this.btnRun.Size = new System.Drawing.Size(140, 28);
            this.btnRun.Text = "Chạy trích xuất";
            this.btnRun.UseVisualStyleBackColor = true;
            this.btnRun.TabIndex = 0;
            // 
            // splitPA
            // 
            this.splitPA.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitPA.FixedPanel = System.Windows.Forms.FixedPanel.Panel2;
            this.splitPA.Size = new System.Drawing.Size(1140, 660);
            this.splitPA.SplitterDistance = 720;
            this.splitPA.TabIndex = 4;
            this.splitPA.Panel1.Controls.Add(this.grpRanking);
            this.splitPA.Panel2.Controls.Add(this.grpDetail);
            // 
            // grpRanking
            // 
            this.grpRanking.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpRanking.Size = new System.Drawing.Size(1140, 660);
            this.grpRanking.TabStop = false;
            this.grpRanking.Text = "Bảng xếp hạng phương án (nhấp dòng để phóng tới và làm nổi bật)";
            this.grpRanking.TabIndex = 0;
            this.grpRanking.Controls.Add(this.dgvRanking);
            // 
            // dgvRanking
            // 
            this.dgvRanking.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvRanking.AllowUserToAddRows = false;
            this.dgvRanking.AllowUserToDeleteRows = false;
            this.dgvRanking.AllowUserToResizeRows = false;
            this.dgvRanking.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRanking.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvRanking.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRanking.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dgvRanking_Rank,
            this.dgvRanking_Code,
            this.dgvRanking_Area_m2,
            this.dgvRanking_Area_ha,
            this.dgvRanking_Score,
            this.dgvRanking_Distance,
            this.dgvRanking_Households,
            this.dgvRanking_Slope});
            this.dgvRanking.ReadOnly = true;
            this.dgvRanking.RowHeadersVisible = false;
            this.dgvRanking.RowTemplate.Height = 23;
            this.dgvRanking.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRanking.Size = new System.Drawing.Size(1140, 660);
            this.dgvRanking.TabIndex = 0;
            // 
            // dgvRanking_Rank
            // 
            this.dgvRanking_Rank.HeaderText = "Hạng";
            this.dgvRanking_Rank.Name = "dgvRanking_Rank";
            this.dgvRanking_Rank.FillWeight = 40.0F;
            // 
            // dgvRanking_Code
            // 
            this.dgvRanking_Code.HeaderText = "Mã PA";
            this.dgvRanking_Code.Name = "dgvRanking_Code";
            this.dgvRanking_Code.FillWeight = 55.0F;
            // 
            // dgvRanking_Area_m2
            // 
            this.dgvRanking_Area_m2.HeaderText = "Diện tích (m²)";
            this.dgvRanking_Area_m2.Name = "dgvRanking_Area_m2";
            this.dgvRanking_Area_m2.FillWeight = 85.0F;
            // 
            // dgvRanking_Area_ha
            // 
            this.dgvRanking_Area_ha.HeaderText = "Diện tích (ha)";
            this.dgvRanking_Area_ha.Name = "dgvRanking_Area_ha";
            this.dgvRanking_Area_ha.FillWeight = 75.0F;
            // 
            // dgvRanking_Score
            // 
            this.dgvRanking_Score.HeaderText = "Điểm TN TB";
            this.dgvRanking_Score.Name = "dgvRanking_Score";
            this.dgvRanking_Score.FillWeight = 75.0F;
            // 
            // dgvRanking_Distance
            // 
            this.dgvRanking_Distance.HeaderText = "KC đường (m)";
            this.dgvRanking_Distance.Name = "dgvRanking_Distance";
            this.dgvRanking_Distance.FillWeight = 80.0F;
            // 
            // dgvRanking_Households
            // 
            this.dgvRanking_Households.HeaderText = "Số hộ / nhà trong 2.000 m";
            this.dgvRanking_Households.Name = "dgvRanking_Households";
            this.dgvRanking_Households.FillWeight = 120.0F;
            // 
            // dgvRanking_Slope
            // 
            this.dgvRanking_Slope.HeaderText = "Độ dốc TB (°)";
            this.dgvRanking_Slope.Name = "dgvRanking_Slope";
            this.dgvRanking_Slope.FillWeight = 80.0F;
            // 
            // grpDetail
            // 
            this.grpDetail.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpDetail.Size = new System.Drawing.Size(1140, 660);
            this.grpDetail.TabStop = false;
            this.grpDetail.Text = "Chi tiết phương án đang chọn";
            this.grpDetail.TabIndex = 1;
            this.grpDetail.Controls.Add(this.fldDetail);
            // 
            // fldDetail
            // 
            this.fldDetail.Dock = System.Windows.Forms.DockStyle.Top;
            this.fldDetail.ColumnCount = 2;
            this.fldDetail.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 130F));
            this.fldDetail.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.fldDetail.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.fldDetail.RowCount = 8;
            this.fldDetail.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldDetail.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldDetail.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldDetail.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldDetail.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldDetail.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldDetail.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldDetail.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 128F));
            this.fldDetail.Size = new System.Drawing.Size(400, 361);
            this.fldDetail.TabIndex = 0;
            this.fldDetail.Controls.Add(this.lbl_txtCode, 0, 0);
            this.fldDetail.Controls.Add(this.txtCode, 1, 0);
            this.fldDetail.Controls.Add(this.lbl_txtAreaShort, 0, 1);
            this.fldDetail.Controls.Add(this.txtAreaShort, 1, 1);
            this.fldDetail.Controls.Add(this.lbl_txtScore, 0, 2);
            this.fldDetail.Controls.Add(this.txtScore, 1, 2);
            this.fldDetail.Controls.Add(this.lbl_txtDistance, 0, 3);
            this.fldDetail.Controls.Add(this.txtDistance, 1, 3);
            this.fldDetail.Controls.Add(this.lbl_txtHouseholds, 0, 4);
            this.fldDetail.Controls.Add(this.txtHouseholds, 1, 4);
            this.fldDetail.Controls.Add(this.lbl_txtSlope, 0, 5);
            this.fldDetail.Controls.Add(this.txtSlope, 1, 5);
            this.fldDetail.Controls.Add(this.lbl_txtCenter, 0, 6);
            this.fldDetail.Controls.Add(this.txtCenter, 1, 6);
            this.fldDetail.Controls.Add(this.picPA, 0, 7);
            this.fldDetail.SetColumnSpan(this.picPA, 2);
            // 
            // lbl_txtCode
            // 
            this.lbl_txtCode.AutoSize = true;
            this.lbl_txtCode.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_txtCode.Size = new System.Drawing.Size(40, 15);
            this.lbl_txtCode.Text = "Mã phương án";
            this.lbl_txtCode.TabIndex = 0;
            // 
            // txtCode
            // 
            this.txtCode.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtCode.ReadOnly = true;
            this.txtCode.Size = new System.Drawing.Size(100, 23);
            this.txtCode.Text = "PA03";
            this.txtCode.TabIndex = 1;
            // 
            // lbl_txtAreaShort
            // 
            this.lbl_txtAreaShort.AutoSize = true;
            this.lbl_txtAreaShort.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_txtAreaShort.Size = new System.Drawing.Size(40, 15);
            this.lbl_txtAreaShort.Text = "Diện tích";
            this.lbl_txtAreaShort.TabIndex = 2;
            // 
            // txtAreaShort
            // 
            this.txtAreaShort.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtAreaShort.ReadOnly = true;
            this.txtAreaShort.Size = new System.Drawing.Size(100, 23);
            this.txtAreaShort.Text = "41.850 m² (4,19 ha)";
            this.txtAreaShort.TabIndex = 3;
            // 
            // lbl_txtScore
            // 
            this.lbl_txtScore.AutoSize = true;
            this.lbl_txtScore.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_txtScore.Size = new System.Drawing.Size(40, 15);
            this.lbl_txtScore.Text = "Điểm thích nghi TB";
            this.lbl_txtScore.TabIndex = 4;
            // 
            // txtScore
            // 
            this.txtScore.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtScore.ReadOnly = true;
            this.txtScore.Size = new System.Drawing.Size(100, 23);
            this.txtScore.Text = "4,62";
            this.txtScore.TabIndex = 5;
            // 
            // lbl_txtDistance
            // 
            this.lbl_txtDistance.AutoSize = true;
            this.lbl_txtDistance.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_txtDistance.Size = new System.Drawing.Size(40, 15);
            this.lbl_txtDistance.Text = "Khoảng cách đến đường";
            this.lbl_txtDistance.TabIndex = 6;
            // 
            // txtDistance
            // 
            this.txtDistance.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtDistance.ReadOnly = true;
            this.txtDistance.Size = new System.Drawing.Size(100, 23);
            this.txtDistance.Text = "85 m";
            this.txtDistance.TabIndex = 7;
            // 
            // lbl_txtHouseholds
            // 
            this.lbl_txtHouseholds.AutoSize = true;
            this.lbl_txtHouseholds.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_txtHouseholds.Size = new System.Drawing.Size(40, 15);
            this.lbl_txtHouseholds.Text = "Số hộ / nhà dân";
            this.lbl_txtHouseholds.TabIndex = 8;
            // 
            // txtHouseholds
            // 
            this.txtHouseholds.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtHouseholds.ReadOnly = true;
            this.txtHouseholds.Size = new System.Drawing.Size(100, 23);
            this.txtHouseholds.Text = "1.248 trong bán kính 2.000 m";
            this.txtHouseholds.TabIndex = 9;
            // 
            // lbl_txtSlope
            // 
            this.lbl_txtSlope.AutoSize = true;
            this.lbl_txtSlope.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_txtSlope.Size = new System.Drawing.Size(40, 15);
            this.lbl_txtSlope.Text = "Độ dốc trung bình";
            this.lbl_txtSlope.TabIndex = 10;
            // 
            // txtSlope
            // 
            this.txtSlope.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSlope.ReadOnly = true;
            this.txtSlope.Size = new System.Drawing.Size(100, 23);
            this.txtSlope.Text = "2,1°";
            this.txtSlope.TabIndex = 11;
            // 
            // lbl_txtCenter
            // 
            this.lbl_txtCenter.AutoSize = true;
            this.lbl_txtCenter.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_txtCenter.Size = new System.Drawing.Size(40, 15);
            this.lbl_txtCenter.Text = "Tâm vùng";
            this.lbl_txtCenter.TabIndex = 12;
            // 
            // txtCenter
            // 
            this.txtCenter.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtCenter.ReadOnly = true;
            this.txtCenter.Size = new System.Drawing.Size(100, 23);
            this.txtCenter.Text = "X 584.210 · Y 2.318.775";
            this.txtCenter.TabIndex = 13;
            // 
            // picPA
            // 
            this.picPA.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picPA.BackColor = System.Drawing.Color.FromArgb(245, 245, 240);
            this.picPA.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picPA.Size = new System.Drawing.Size(1140, 120);
            this.picPA.TabIndex = 14;
            this.picPA.Controls.Add(this.picPALbl);
            // 
            // picPALbl
            // 
            this.picPALbl.AutoSize = false;
            this.picPALbl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picPALbl.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.picPALbl.ForeColor = System.Drawing.Color.FromArgb(122, 122, 122);
            this.picPALbl.Size = new System.Drawing.Size(1140, 660);
            this.picPALbl.Text = "Vị trí phương án PA03\r\ntrên bản đồ thích nghi";
            this.picPALbl.TabIndex = 0;
            // 
            // slResult
            // 
            this.slResult.Size = new System.Drawing.Size(60, 17);
            this.slResult.Spring = true;
            this.slResult.Text = "Đã tạo lớp VungUngVien: 14 vùng sau lọc · hiển thị 5 phương án đầu";
            // 
            // slScenarioShort
            // 
            this.slScenarioShort.AutoSize = false;
            this.slScenarioShort.Size = new System.Drawing.Size(130, 17);
            this.slScenarioShort.Text = "KB01 – Cơ sở";
            this.slScenarioShort.BorderSides = ((System.Windows.Forms.ToolStripStatusLabelBorderSides)(((System.Windows.Forms.ToolStripStatusLabelBorderSides.Left | System.Windows.Forms.ToolStripStatusLabelBorderSides.Right))));
            this.slScenarioShort.BorderStyle = System.Windows.Forms.Border3DStyle.Etched;
            // 
            // FrmOptionSelection
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1140, 660);
            this.Controls.Add(this.splitPA);
            this.Controls.Add(this.pnlRun);
            this.Controls.Add(this.grpParam);
            this.Controls.Add(this.pnlBtn);
            this.Controls.Add(this.statusPA);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Name = "FrmOptionSelection";
            this.Text = "Lựa chọn và xếp hạng phương án";
            this.statusPA.ResumeLayout(false);
            this.statusPA.PerformLayout();
            this.pnlBtn.ResumeLayout(false);
            this.pnlBtn.PerformLayout();
            this.pnlBtnL.ResumeLayout(false);
            this.pnlBtnL.PerformLayout();
            this.pnlBtnR.ResumeLayout(false);
            this.pnlBtnR.PerformLayout();
            this.grpParam.ResumeLayout(false);
            this.grpParam.PerformLayout();
            this.fldParam.ResumeLayout(false);
            this.fldParam.PerformLayout();
            this.rdoLevelFlow.ResumeLayout(false);
            this.rdoLevelFlow.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numThreshold)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numArea)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numOptions)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numRadius)).EndInit();
            this.pnlRun.ResumeLayout(false);
            this.pnlRun.PerformLayout();
            this.flwRun.ResumeLayout(false);
            this.flwRun.PerformLayout();
            this.splitPA.Panel1.ResumeLayout(false);
            this.splitPA.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitPA)).EndInit();
            this.splitPA.ResumeLayout(false);
            this.splitPA.PerformLayout();
            this.grpRanking.ResumeLayout(false);
            this.grpRanking.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRanking)).EndInit();
            this.grpDetail.ResumeLayout(false);
            this.grpDetail.PerformLayout();
            this.fldDetail.ResumeLayout(false);
            this.fldDetail.PerformLayout();
            this.picPA.ResumeLayout(false);
            this.picPA.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.StatusStrip statusPA;
        private System.Windows.Forms.Panel pnlBtn;
        private System.Windows.Forms.FlowLayoutPanel pnlBtnL;
        private System.Windows.Forms.Button btnZoomIn;
        private System.Windows.Forms.Button btnExtent;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.FlowLayoutPanel pnlBtnR;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.GroupBox grpParam;
        private System.Windows.Forms.TableLayoutPanel fldParam;
        private System.Windows.Forms.Label lbl_rdoLevelFlow;
        private System.Windows.Forms.FlowLayoutPanel rdoLevelFlow;
        private System.Windows.Forms.RadioButton rdoLevel;
        private System.Windows.Forms.RadioButton rdoThreshold;
        private System.Windows.Forms.NumericUpDown numThreshold;
        private System.Windows.Forms.Label lbl_numArea;
        private System.Windows.Forms.NumericUpDown numArea;
        private System.Windows.Forms.Label lbl_numOptions;
        private System.Windows.Forms.NumericUpDown numOptions;
        private System.Windows.Forms.Label lbl_numRadius;
        private System.Windows.Forms.NumericUpDown numRadius;
        private System.Windows.Forms.Panel pnlRun;
        private System.Windows.Forms.FlowLayoutPanel flwRun;
        private System.Windows.Forms.Button btnRun;
        private System.Windows.Forms.SplitContainer splitPA;
        private System.Windows.Forms.GroupBox grpRanking;
        private System.Windows.Forms.DataGridView dgvRanking;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvRanking_Rank;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvRanking_Code;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvRanking_Area_m2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvRanking_Area_ha;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvRanking_Score;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvRanking_Distance;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvRanking_Households;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvRanking_Slope;
        private System.Windows.Forms.GroupBox grpDetail;
        private System.Windows.Forms.TableLayoutPanel fldDetail;
        private System.Windows.Forms.Label lbl_txtCode;
        private System.Windows.Forms.TextBox txtCode;
        private System.Windows.Forms.Label lbl_txtAreaShort;
        private System.Windows.Forms.TextBox txtAreaShort;
        private System.Windows.Forms.Label lbl_txtScore;
        private System.Windows.Forms.TextBox txtScore;
        private System.Windows.Forms.Label lbl_txtDistance;
        private System.Windows.Forms.TextBox txtDistance;
        private System.Windows.Forms.Label lbl_txtHouseholds;
        private System.Windows.Forms.TextBox txtHouseholds;
        private System.Windows.Forms.Label lbl_txtSlope;
        private System.Windows.Forms.TextBox txtSlope;
        private System.Windows.Forms.Label lbl_txtCenter;
        private System.Windows.Forms.TextBox txtCenter;
        private System.Windows.Forms.Panel picPA;
        private System.Windows.Forms.Label picPALbl;
        private System.Windows.Forms.ToolStripStatusLabel slResult;
        private System.Windows.Forms.ToolStripStatusLabel slScenarioShort;
    }
}
