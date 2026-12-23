namespace FloodProject.Forms
{
    partial class FrmCompareScenarios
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chtSoSanh_area = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend chtSoSanh_legend = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series chtSoSanh_s0 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Series chtSoSanh_s1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Series chtSoSanh_s2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.pnlBtn = new System.Windows.Forms.Panel();
            this.pnlBtnL = new System.Windows.Forms.FlowLayoutPanel();
            this.btnExport = new System.Windows.Forms.Button();
            this.pnlBtnR = new System.Windows.Forms.FlowLayoutPanel();
            this.btnClose = new System.Windows.Forms.Button();
            this.tabCompare = new System.Windows.Forms.TabControl();
            this.tpCompare = new System.Windows.Forms.TabPage();
            this.grpSelect = new System.Windows.Forms.GroupBox();
            this.lvScenarios = new System.Windows.Forms.ListView();
            this.lvScenarios_Name = new System.Windows.Forms.ColumnHeader();
            this.lvScenarios_Code = new System.Windows.Forms.ColumnHeader();
            this.lvScenarios_Suitability = new System.Windows.Forms.ColumnHeader();
            this.lvScenarios_Ranking = new System.Windows.Forms.ColumnHeader();
            this.pnlRun = new System.Windows.Forms.Panel();
            this.flwRun = new System.Windows.Forms.FlowLayoutPanel();
            this.btnCompare = new System.Windows.Forms.Button();
            this.splitCompare = new System.Windows.Forms.SplitContainer();
            this.pnlLeft = new System.Windows.Forms.Panel();
            this.grpArea = new System.Windows.Forms.GroupBox();
            this.dgvArea = new System.Windows.Forms.DataGridView();
            this.dgvArea_Level = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvArea_SC01 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvArea_SC02 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvArea_SC03 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.grpChart = new System.Windows.Forms.GroupBox();
            this.chtCompare = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.grpRank = new System.Windows.Forms.GroupBox();
            this.dgvRank = new System.Windows.Forms.DataGridView();
            this.dgvRank_Option = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvRank_SC01 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvRank_SC02 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvRank_SC03 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvRank_Change = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tpSensitivity = new System.Windows.Forms.TabPage();
            this.grpParam = new System.Windows.Forms.GroupBox();
            this.fldSensitivity = new System.Windows.Forms.TableLayoutPanel();
            this.lbl_cboCriterion = new System.Windows.Forms.Label();
            this.cboCriterion = new System.Windows.Forms.ComboBox();
            this.lbl_flwLevel = new System.Windows.Forms.Label();
            this.flwLevel = new System.Windows.Forms.FlowLayoutPanel();
            this.chkM20 = new System.Windows.Forms.CheckBox();
            this.chkM10 = new System.Windows.Forms.CheckBox();
            this.chkP10 = new System.Windows.Forms.CheckBox();
            this.chkP20 = new System.Windows.Forms.CheckBox();
            this.btnRunSensitivity = new System.Windows.Forms.Button();
            this.splitSens = new System.Windows.Forms.SplitContainer();
            this.grpWeights = new System.Windows.Forms.GroupBox();
            this.dgvWeights = new System.Windows.Forms.DataGridView();
            this.dgvWeights_Criterion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvWeights_Base = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvWeights_M20 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvWeights_M10 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvWeights_P10 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvWeights_P20 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.grpRankSens = new System.Windows.Forms.GroupBox();
            this.dgvRankSens = new System.Windows.Forms.DataGridView();
            this.dgvRankSens_Option = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvRankSens_Base = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvRankSens_M20 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvRankSens_M10 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvRankSens_P10 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvRankSens_P20 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.grpConclusion = new System.Windows.Forms.GroupBox();
            this.pnlConclusion = new System.Windows.Forms.Panel();
            this.lblConclusion = new System.Windows.Forms.Label();
            this.lblNote = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.splitCompare)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvArea)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chtCompare)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRank)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitSens)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvWeights)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRankSens)).BeginInit();
            this.pnlBtn.SuspendLayout();
            this.pnlBtnL.SuspendLayout();
            this.pnlBtnR.SuspendLayout();
            this.tabCompare.SuspendLayout();
            this.tpCompare.SuspendLayout();
            this.grpSelect.SuspendLayout();
            this.pnlRun.SuspendLayout();
            this.flwRun.SuspendLayout();
            this.splitCompare.Panel1.SuspendLayout();
            this.splitCompare.Panel2.SuspendLayout();
            this.splitCompare.SuspendLayout();
            this.pnlLeft.SuspendLayout();
            this.grpArea.SuspendLayout();
            this.grpChart.SuspendLayout();
            this.grpRank.SuspendLayout();
            this.tpSensitivity.SuspendLayout();
            this.grpParam.SuspendLayout();
            this.fldSensitivity.SuspendLayout();
            this.flwLevel.SuspendLayout();
            this.splitSens.Panel1.SuspendLayout();
            this.splitSens.Panel2.SuspendLayout();
            this.splitSens.SuspendLayout();
            this.grpWeights.SuspendLayout();
            this.grpRankSens.SuspendLayout();
            this.grpConclusion.SuspendLayout();
            this.pnlConclusion.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlBtn
            // 
            this.pnlBtn.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBtn.Size = new System.Drawing.Size(1040, 46);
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
            this.pnlBtnL.Size = new System.Drawing.Size(138, 27);
            this.pnlBtnL.TabIndex = 0;
            this.pnlBtnL.Controls.Add(this.btnExport);
            // 
            // btnExport
            // 
            this.btnExport.Size = new System.Drawing.Size(120, 28);
            this.btnExport.Text = "Xuất bảng (KK)";
            this.btnExport.UseVisualStyleBackColor = true;
            this.btnExport.TabIndex = 0;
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
            // tabCompare
            // 
            this.tabCompare.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabCompare.SelectedIndex = 0;
            this.tabCompare.Size = new System.Drawing.Size(1040, 680);
            this.tabCompare.TabIndex = 1;
            this.tabCompare.Controls.Add(this.tpCompare);
            this.tabCompare.Controls.Add(this.tpSensitivity);
            // 
            // tpCompare
            // 
            this.tpCompare.Padding = new System.Windows.Forms.Padding(8, 8, 8, 8);
            this.tpCompare.Size = new System.Drawing.Size(200, 100);
            this.tpCompare.Text = "So sánh kịch bản";
            this.tpCompare.UseVisualStyleBackColor = true;
            this.tpCompare.Controls.Add(this.splitCompare);
            this.tpCompare.Controls.Add(this.pnlRun);
            this.tpCompare.Controls.Add(this.grpSelect);
            // 
            // grpSelect
            // 
            this.grpSelect.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpSelect.Size = new System.Drawing.Size(1040, 140);
            this.grpSelect.TabStop = false;
            this.grpSelect.Text = "Chọn kịch bản cần so sánh (tối thiểu 2)";
            this.grpSelect.TabIndex = 0;
            this.grpSelect.Controls.Add(this.lvScenarios);
            // 
            // lvScenarios
            // 
            this.lvScenarios.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvScenarios.CheckBoxes = true;
            this.lvScenarios.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.lvScenarios_Name,
            this.lvScenarios_Code,
            this.lvScenarios_Suitability,
            this.lvScenarios_Ranking});
            this.lvScenarios.FullRowSelect = true;
            this.lvScenarios.GridLines = true;
            this.lvScenarios.HideSelection = false;
            this.lvScenarios.Size = new System.Drawing.Size(1040, 680);
            this.lvScenarios.UseCompatibleStateImageBehavior = false;
            this.lvScenarios.View = System.Windows.Forms.View.Details;
            this.lvScenarios.TabIndex = 0;
            // 
            // lvScenarios_Name
            // 
            this.lvScenarios_Name.Text = "Kịch bản";
            this.lvScenarios_Name.Width = 240;
            // 
            // lvScenarios_Code
            // 
            this.lvScenarios_Code.Text = "Mã";
            this.lvScenarios_Code.Width = 60;
            // 
            // lvScenarios_Suitability
            // 
            this.lvScenarios_Suitability.Text = "Bản đồ thích nghi";
            this.lvScenarios_Suitability.Width = 140;
            // 
            // lvScenarios_Ranking
            // 
            this.lvScenarios_Ranking.Text = "Bảng xếp hạng";
            this.lvScenarios_Ranking.Width = 240;
            // 
            // pnlRun
            // 
            this.pnlRun.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlRun.Size = new System.Drawing.Size(1040, 38);
            this.pnlRun.TabIndex = 1;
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
            this.flwRun.Controls.Add(this.btnCompare);
            // 
            // btnCompare
            // 
            this.btnCompare.Size = new System.Drawing.Size(110, 28);
            this.btnCompare.Text = "So sánh";
            this.btnCompare.UseVisualStyleBackColor = true;
            this.btnCompare.TabIndex = 0;
            // 
            // splitCompare
            // 
            this.splitCompare.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitCompare.Size = new System.Drawing.Size(1040, 680);
            this.splitCompare.SplitterDistance = 520;
            this.splitCompare.TabIndex = 2;
            this.splitCompare.Panel1.Controls.Add(this.pnlLeft);
            this.splitCompare.Panel2.Controls.Add(this.grpRank);
            // 
            // pnlLeft
            // 
            this.pnlLeft.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlLeft.Size = new System.Drawing.Size(1040, 680);
            this.pnlLeft.TabIndex = 0;
            this.pnlLeft.Controls.Add(this.grpChart);
            this.pnlLeft.Controls.Add(this.grpArea);
            // 
            // grpArea
            // 
            this.grpArea.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpArea.Size = new System.Drawing.Size(1040, 165);
            this.grpArea.TabStop = false;
            this.grpArea.Text = "Diện tích từng mức thích nghi (ha)";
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
            this.dgvArea_Level,
            this.dgvArea_SC01,
            this.dgvArea_SC02,
            this.dgvArea_SC03});
            this.dgvArea.ReadOnly = true;
            this.dgvArea.RowHeadersVisible = false;
            this.dgvArea.RowTemplate.Height = 23;
            this.dgvArea.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvArea.Size = new System.Drawing.Size(1040, 680);
            this.dgvArea.TabIndex = 0;
            // 
            // dgvArea_Level
            // 
            this.dgvArea_Level.HeaderText = "Mức thích nghi";
            this.dgvArea_Level.Name = "dgvArea_Level";
            this.dgvArea_Level.FillWeight = 110.0F;
            // 
            // dgvArea_SC01
            // 
            this.dgvArea_SC01.HeaderText = "KB01 Cơ sở";
            this.dgvArea_SC01.Name = "dgvArea_SC01";
            this.dgvArea_SC01.FillWeight = 80.0F;
            // 
            // dgvArea_SC02
            // 
            this.dgvArea_SC02.HeaderText = "KB02 Ưu tiên GT";
            this.dgvArea_SC02.Name = "dgvArea_SC02";
            this.dgvArea_SC02.FillWeight = 90.0F;
            // 
            // dgvArea_SC03
            // 
            this.dgvArea_SC03.HeaderText = "KB03 Ưu tiên dân cư";
            this.dgvArea_SC03.Name = "dgvArea_SC03";
            this.dgvArea_SC03.FillWeight = 100.0F;
            // 
            // grpChart
            // 
            this.grpChart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpChart.Size = new System.Drawing.Size(1040, 680);
            this.grpChart.TabStop = false;
            this.grpChart.Text = "Biểu đồ";
            this.grpChart.TabIndex = 1;
            this.grpChart.Controls.Add(this.chtCompare);
            // 
            // chtCompare
            // 
            this.chtCompare.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chtCompare.Size = new System.Drawing.Size(1040, 680);
            this.chtCompare.TabIndex = 0;
            chtSoSanh_area.Name = "ChartArea1";
            this.chtCompare.ChartAreas.Add(chtSoSanh_area);
            chtSoSanh_legend.Name = "Legend1";
            this.chtCompare.Legends.Add(chtSoSanh_legend);
            chtSoSanh_s0.ChartArea = "ChartArea1";
            chtSoSanh_s0.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Column;
            chtSoSanh_s0.Legend = "Legend1";
            chtSoSanh_s0.Name = "KB01 Cơ sở";
            this.chtCompare.Series.Add(chtSoSanh_s0);
            chtSoSanh_s1.ChartArea = "ChartArea1";
            chtSoSanh_s1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Column;
            chtSoSanh_s1.Legend = "Legend1";
            chtSoSanh_s1.Name = "KB02 Ưu tiên GT";
            this.chtCompare.Series.Add(chtSoSanh_s1);
            chtSoSanh_s2.ChartArea = "ChartArea1";
            chtSoSanh_s2.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Column;
            chtSoSanh_s2.Legend = "Legend1";
            chtSoSanh_s2.Name = "KB03 Ưu tiên dân cư";
            this.chtCompare.Series.Add(chtSoSanh_s2);
            // 
            // grpRank
            // 
            this.grpRank.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpRank.Size = new System.Drawing.Size(1040, 680);
            this.grpRank.TabStop = false;
            this.grpRank.Text = "Thứ hạng phương án giữa các kịch bản";
            this.grpRank.TabIndex = 1;
            this.grpRank.Controls.Add(this.dgvRank);
            // 
            // dgvRank
            // 
            this.dgvRank.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvRank.AllowUserToAddRows = false;
            this.dgvRank.AllowUserToDeleteRows = false;
            this.dgvRank.AllowUserToResizeRows = false;
            this.dgvRank.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRank.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvRank.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRank.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dgvRank_Option,
            this.dgvRank_SC01,
            this.dgvRank_SC02,
            this.dgvRank_SC03,
            this.dgvRank_Change});
            this.dgvRank.ReadOnly = true;
            this.dgvRank.RowHeadersVisible = false;
            this.dgvRank.RowTemplate.Height = 23;
            this.dgvRank.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRank.Size = new System.Drawing.Size(1040, 680);
            this.dgvRank.TabIndex = 0;
            // 
            // dgvRank_Option
            // 
            this.dgvRank_Option.HeaderText = "Phương án";
            this.dgvRank_Option.Name = "dgvRank_Option";
            this.dgvRank_Option.FillWeight = 75.0F;
            // 
            // dgvRank_SC01
            // 
            this.dgvRank_SC01.HeaderText = "KB01";
            this.dgvRank_SC01.Name = "dgvRank_SC01";
            this.dgvRank_SC01.FillWeight = 50.0F;
            // 
            // dgvRank_SC02
            // 
            this.dgvRank_SC02.HeaderText = "KB02";
            this.dgvRank_SC02.Name = "dgvRank_SC02";
            this.dgvRank_SC02.FillWeight = 50.0F;
            // 
            // dgvRank_SC03
            // 
            this.dgvRank_SC03.HeaderText = "KB03";
            this.dgvRank_SC03.Name = "dgvRank_SC03";
            this.dgvRank_SC03.FillWeight = 50.0F;
            // 
            // dgvRank_Change
            // 
            this.dgvRank_Change.HeaderText = "Biến động";
            this.dgvRank_Change.Name = "dgvRank_Change";
            this.dgvRank_Change.FillWeight = 110.0F;
            // 
            // tpSensitivity
            // 
            this.tpSensitivity.Padding = new System.Windows.Forms.Padding(8, 8, 8, 8);
            this.tpSensitivity.Size = new System.Drawing.Size(200, 100);
            this.tpSensitivity.Text = "Phân tích độ nhạy";
            this.tpSensitivity.UseVisualStyleBackColor = true;
            this.tpSensitivity.Controls.Add(this.grpConclusion);
            this.tpSensitivity.Controls.Add(this.splitSens);
            this.tpSensitivity.Controls.Add(this.grpParam);
            // 
            // grpParam
            // 
            this.grpParam.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpParam.Size = new System.Drawing.Size(1040, 121);
            this.grpParam.TabStop = false;
            this.grpParam.Text = "Tham số phân tích";
            this.grpParam.TabIndex = 0;
            this.grpParam.Controls.Add(this.fldSensitivity);
            // 
            // fldSensitivity
            // 
            this.fldSensitivity.Dock = System.Windows.Forms.DockStyle.Top;
            this.fldSensitivity.ColumnCount = 2;
            this.fldSensitivity.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.fldSensitivity.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.fldSensitivity.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.fldSensitivity.RowCount = 2;
            this.fldSensitivity.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldSensitivity.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.fldSensitivity.Size = new System.Drawing.Size(400, 91);
            this.fldSensitivity.TabIndex = 0;
            this.fldSensitivity.Controls.Add(this.lbl_cboCriterion, 0, 0);
            this.fldSensitivity.Controls.Add(this.cboCriterion, 1, 0);
            this.fldSensitivity.Controls.Add(this.lbl_flwLevel, 0, 1);
            this.fldSensitivity.Controls.Add(this.flwLevel, 1, 1);
            // 
            // lbl_cboCriterion
            // 
            this.lbl_cboCriterion.AutoSize = true;
            this.lbl_cboCriterion.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_cboCriterion.Size = new System.Drawing.Size(40, 15);
            this.lbl_cboCriterion.Text = "Tiêu chí chính *";
            this.lbl_cboCriterion.TabIndex = 0;
            // 
            // cboCriterion
            // 
            this.cboCriterion.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cboCriterion.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCriterion.FormattingEnabled = true;
            this.cboCriterion.Items.AddRange(new object[] {
            "TC01 Khoảng cách đến đường giao thông",
            "TC02 Khoảng cách đến biên vùng ngập",
            "TC03 Khoảng cách đến khu dân cư",
            "TC04 Độ dốc địa hình",
            "TC05 Loại sử dụng đất",
            "TC06 Khoảng cách đến trạm hiện có"});
            this.cboCriterion.SelectedIndex = 0;
            this.cboCriterion.Size = new System.Drawing.Size(121, 23);
            this.cboCriterion.TabIndex = 1;
            // 
            // lbl_flwLevel
            // 
            this.lbl_flwLevel.AutoSize = true;
            this.lbl_flwLevel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_flwLevel.Size = new System.Drawing.Size(40, 15);
            this.lbl_flwLevel.Text = "Mức biến thiên *";
            this.lbl_flwLevel.TabIndex = 2;
            // 
            // flwLevel
            // 
            this.flwLevel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.flwLevel.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
            this.flwLevel.WrapContents = false;
            this.flwLevel.Size = new System.Drawing.Size(300, 36);
            this.flwLevel.TabIndex = 3;
            this.flwLevel.Controls.Add(this.chkM20);
            this.flwLevel.Controls.Add(this.chkM10);
            this.flwLevel.Controls.Add(this.chkP10);
            this.flwLevel.Controls.Add(this.chkP20);
            this.flwLevel.Controls.Add(this.btnRunSensitivity);
            // 
            // chkM20
            // 
            this.chkM20.AutoSize = true;
            this.chkM20.Size = new System.Drawing.Size(49, 19);
            this.chkM20.Text = "−20 %";
            this.chkM20.Checked = true;
            this.chkM20.UseVisualStyleBackColor = true;
            this.chkM20.TabIndex = 0;
            // 
            // chkM10
            // 
            this.chkM10.AutoSize = true;
            this.chkM10.Size = new System.Drawing.Size(49, 19);
            this.chkM10.Text = "−10 %";
            this.chkM10.Checked = true;
            this.chkM10.UseVisualStyleBackColor = true;
            this.chkM10.TabIndex = 1;
            // 
            // chkP10
            // 
            this.chkP10.AutoSize = true;
            this.chkP10.Size = new System.Drawing.Size(49, 19);
            this.chkP10.Text = "+10 %";
            this.chkP10.Checked = true;
            this.chkP10.UseVisualStyleBackColor = true;
            this.chkP10.TabIndex = 2;
            // 
            // chkP20
            // 
            this.chkP20.AutoSize = true;
            this.chkP20.Size = new System.Drawing.Size(49, 19);
            this.chkP20.Text = "+20 %";
            this.chkP20.Checked = true;
            this.chkP20.UseVisualStyleBackColor = true;
            this.chkP20.TabIndex = 3;
            // 
            // btnRunSensitivity
            // 
            this.btnRunSensitivity.Size = new System.Drawing.Size(90, 28);
            this.btnRunSensitivity.Text = "Chạy";
            this.btnRunSensitivity.UseVisualStyleBackColor = true;
            this.btnRunSensitivity.TabIndex = 4;
            // 
            // splitSens
            // 
            this.splitSens.Dock = System.Windows.Forms.DockStyle.Top;
            this.splitSens.Size = new System.Drawing.Size(1040, 250);
            this.splitSens.SplitterDistance = 460;
            this.splitSens.TabIndex = 1;
            this.splitSens.Panel1.Controls.Add(this.grpWeights);
            this.splitSens.Panel2.Controls.Add(this.grpRankSens);
            // 
            // grpWeights
            // 
            this.grpWeights.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpWeights.Size = new System.Drawing.Size(1040, 680);
            this.grpWeights.TabStop = false;
            this.grpWeights.Text = "Trọng số sau biến thiên (đã chuẩn hóa lại, Σ = 1)";
            this.grpWeights.TabIndex = 0;
            this.grpWeights.Controls.Add(this.dgvWeights);
            // 
            // dgvWeights
            // 
            this.dgvWeights.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvWeights.AllowUserToAddRows = false;
            this.dgvWeights.AllowUserToDeleteRows = false;
            this.dgvWeights.AllowUserToResizeRows = false;
            this.dgvWeights.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvWeights.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvWeights.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvWeights.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dgvWeights_Criterion,
            this.dgvWeights_Base,
            this.dgvWeights_M20,
            this.dgvWeights_M10,
            this.dgvWeights_P10,
            this.dgvWeights_P20});
            this.dgvWeights.ReadOnly = true;
            this.dgvWeights.RowHeadersVisible = false;
            this.dgvWeights.RowTemplate.Height = 23;
            this.dgvWeights.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvWeights.Size = new System.Drawing.Size(1040, 680);
            this.dgvWeights.TabIndex = 0;
            // 
            // dgvWeights_Criterion
            // 
            this.dgvWeights_Criterion.HeaderText = "Tiêu chí";
            this.dgvWeights_Criterion.Name = "dgvWeights_Criterion";
            this.dgvWeights_Criterion.FillWeight = 170.0F;
            // 
            // dgvWeights_Base
            // 
            this.dgvWeights_Base.HeaderText = "Gốc";
            this.dgvWeights_Base.Name = "dgvWeights_Base";
            this.dgvWeights_Base.FillWeight = 55.0F;
            // 
            // dgvWeights_M20
            // 
            this.dgvWeights_M20.HeaderText = "−20 %";
            this.dgvWeights_M20.Name = "dgvWeights_M20";
            this.dgvWeights_M20.FillWeight = 55.0F;
            // 
            // dgvWeights_M10
            // 
            this.dgvWeights_M10.HeaderText = "−10 %";
            this.dgvWeights_M10.Name = "dgvWeights_M10";
            this.dgvWeights_M10.FillWeight = 55.0F;
            // 
            // dgvWeights_P10
            // 
            this.dgvWeights_P10.HeaderText = "+10 %";
            this.dgvWeights_P10.Name = "dgvWeights_P10";
            this.dgvWeights_P10.FillWeight = 55.0F;
            // 
            // dgvWeights_P20
            // 
            this.dgvWeights_P20.HeaderText = "+20 %";
            this.dgvWeights_P20.Name = "dgvWeights_P20";
            this.dgvWeights_P20.FillWeight = 55.0F;
            // 
            // grpRankSens
            // 
            this.grpRankSens.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpRankSens.Size = new System.Drawing.Size(1040, 680);
            this.grpRankSens.TabStop = false;
            this.grpRankSens.Text = "Thay đổi thứ hạng phương án";
            this.grpRankSens.TabIndex = 1;
            this.grpRankSens.Controls.Add(this.dgvRankSens);
            // 
            // dgvRankSens
            // 
            this.dgvRankSens.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvRankSens.AllowUserToAddRows = false;
            this.dgvRankSens.AllowUserToDeleteRows = false;
            this.dgvRankSens.AllowUserToResizeRows = false;
            this.dgvRankSens.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRankSens.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvRankSens.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRankSens.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dgvRankSens_Option,
            this.dgvRankSens_Base,
            this.dgvRankSens_M20,
            this.dgvRankSens_M10,
            this.dgvRankSens_P10,
            this.dgvRankSens_P20});
            this.dgvRankSens.ReadOnly = true;
            this.dgvRankSens.RowHeadersVisible = false;
            this.dgvRankSens.RowTemplate.Height = 23;
            this.dgvRankSens.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRankSens.Size = new System.Drawing.Size(1040, 680);
            this.dgvRankSens.TabIndex = 0;
            // 
            // dgvRankSens_Option
            // 
            this.dgvRankSens_Option.HeaderText = "Phương án";
            this.dgvRankSens_Option.Name = "dgvRankSens_Option";
            this.dgvRankSens_Option.FillWeight = 75.0F;
            // 
            // dgvRankSens_Base
            // 
            this.dgvRankSens_Base.HeaderText = "Gốc";
            this.dgvRankSens_Base.Name = "dgvRankSens_Base";
            this.dgvRankSens_Base.FillWeight = 50.0F;
            // 
            // dgvRankSens_M20
            // 
            this.dgvRankSens_M20.HeaderText = "−20 %";
            this.dgvRankSens_M20.Name = "dgvRankSens_M20";
            this.dgvRankSens_M20.FillWeight = 55.0F;
            // 
            // dgvRankSens_M10
            // 
            this.dgvRankSens_M10.HeaderText = "−10 %";
            this.dgvRankSens_M10.Name = "dgvRankSens_M10";
            this.dgvRankSens_M10.FillWeight = 55.0F;
            // 
            // dgvRankSens_P10
            // 
            this.dgvRankSens_P10.HeaderText = "+10 %";
            this.dgvRankSens_P10.Name = "dgvRankSens_P10";
            this.dgvRankSens_P10.FillWeight = 55.0F;
            // 
            // dgvRankSens_P20
            // 
            this.dgvRankSens_P20.HeaderText = "+20 %";
            this.dgvRankSens_P20.Name = "dgvRankSens_P20";
            this.dgvRankSens_P20.FillWeight = 55.0F;
            // 
            // grpConclusion
            // 
            this.grpConclusion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpConclusion.Size = new System.Drawing.Size(1040, 680);
            this.grpConclusion.TabStop = false;
            this.grpConclusion.Text = "Kết luận";
            this.grpConclusion.TabIndex = 2;
            this.grpConclusion.Controls.Add(this.lblNote);
            this.grpConclusion.Controls.Add(this.pnlConclusion);
            // 
            // pnlConclusion
            // 
            this.pnlConclusion.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlConclusion.Padding = new System.Windows.Forms.Padding(8, 4, 8, 0);
            this.pnlConclusion.Size = new System.Drawing.Size(1040, 52);
            this.pnlConclusion.TabIndex = 0;
            this.pnlConclusion.Controls.Add(this.lblConclusion);
            // 
            // lblConclusion
            // 
            this.lblConclusion.AutoSize = false;
            this.lblConclusion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblConclusion.ForeColor = System.Drawing.Color.FromArgb(31, 78, 121);
            this.lblConclusion.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblConclusion.Size = new System.Drawing.Size(1040, 680);
            this.lblConclusion.Text = "PA03 (hạng 1) giữ hạng 1 ở 3/4 mức biến thiên; mất hạng 1 ở mức −20 % (PA07 lên hạng 1). Kết luận: phương án số 1 tương đối vững.";
            this.lblConclusion.TabIndex = 0;
            // 
            // lblNote
            // 
            this.lblNote.AutoSize = false;
            this.lblNote.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblNote.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lblNote.ForeColor = System.Drawing.Color.FromArgb(102, 102, 102);
            this.lblNote.Size = new System.Drawing.Size(1040, 680);
            this.lblNote.Text = "Mức nào làm trọng số tiêu chí chính < 0 hoặc > 1 sẽ bị bỏ và ghi chú tại đây. Lần này: không có mức nào bị bỏ.";
            this.lblNote.TabIndex = 1;
            // 
            // FrmCompareScenarios
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1040, 680);
            this.Controls.Add(this.tabCompare);
            this.Controls.Add(this.pnlBtn);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Name = "FrmCompareScenarios";
            this.Text = "So sánh kịch bản và phân tích độ nhạy";
            this.pnlBtn.ResumeLayout(false);
            this.pnlBtn.PerformLayout();
            this.pnlBtnL.ResumeLayout(false);
            this.pnlBtnL.PerformLayout();
            this.pnlBtnR.ResumeLayout(false);
            this.pnlBtnR.PerformLayout();
            this.tabCompare.ResumeLayout(false);
            this.tabCompare.PerformLayout();
            this.tpCompare.ResumeLayout(false);
            this.tpCompare.PerformLayout();
            this.grpSelect.ResumeLayout(false);
            this.grpSelect.PerformLayout();
            this.pnlRun.ResumeLayout(false);
            this.pnlRun.PerformLayout();
            this.flwRun.ResumeLayout(false);
            this.flwRun.PerformLayout();
            this.splitCompare.Panel1.ResumeLayout(false);
            this.splitCompare.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitCompare)).EndInit();
            this.splitCompare.ResumeLayout(false);
            this.splitCompare.PerformLayout();
            this.pnlLeft.ResumeLayout(false);
            this.pnlLeft.PerformLayout();
            this.grpArea.ResumeLayout(false);
            this.grpArea.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvArea)).EndInit();
            this.grpChart.ResumeLayout(false);
            this.grpChart.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chtCompare)).EndInit();
            this.grpRank.ResumeLayout(false);
            this.grpRank.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRank)).EndInit();
            this.tpSensitivity.ResumeLayout(false);
            this.tpSensitivity.PerformLayout();
            this.grpParam.ResumeLayout(false);
            this.grpParam.PerformLayout();
            this.fldSensitivity.ResumeLayout(false);
            this.fldSensitivity.PerformLayout();
            this.flwLevel.ResumeLayout(false);
            this.flwLevel.PerformLayout();
            this.splitSens.Panel1.ResumeLayout(false);
            this.splitSens.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitSens)).EndInit();
            this.splitSens.ResumeLayout(false);
            this.splitSens.PerformLayout();
            this.grpWeights.ResumeLayout(false);
            this.grpWeights.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvWeights)).EndInit();
            this.grpRankSens.ResumeLayout(false);
            this.grpRankSens.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRankSens)).EndInit();
            this.grpConclusion.ResumeLayout(false);
            this.grpConclusion.PerformLayout();
            this.pnlConclusion.ResumeLayout(false);
            this.pnlConclusion.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlBtn;
        private System.Windows.Forms.FlowLayoutPanel pnlBtnL;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.FlowLayoutPanel pnlBtnR;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.TabControl tabCompare;
        private System.Windows.Forms.TabPage tpCompare;
        private System.Windows.Forms.GroupBox grpSelect;
        private System.Windows.Forms.ListView lvScenarios;
        private System.Windows.Forms.ColumnHeader lvScenarios_Name;
        private System.Windows.Forms.ColumnHeader lvScenarios_Code;
        private System.Windows.Forms.ColumnHeader lvScenarios_Suitability;
        private System.Windows.Forms.ColumnHeader lvScenarios_Ranking;
        private System.Windows.Forms.Panel pnlRun;
        private System.Windows.Forms.FlowLayoutPanel flwRun;
        private System.Windows.Forms.Button btnCompare;
        private System.Windows.Forms.SplitContainer splitCompare;
        private System.Windows.Forms.Panel pnlLeft;
        private System.Windows.Forms.GroupBox grpArea;
        private System.Windows.Forms.DataGridView dgvArea;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvArea_Level;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvArea_SC01;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvArea_SC02;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvArea_SC03;
        private System.Windows.Forms.GroupBox grpChart;
        private System.Windows.Forms.DataVisualization.Charting.Chart chtCompare;
        private System.Windows.Forms.GroupBox grpRank;
        private System.Windows.Forms.DataGridView dgvRank;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvRank_Option;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvRank_SC01;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvRank_SC02;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvRank_SC03;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvRank_Change;
        private System.Windows.Forms.TabPage tpSensitivity;
        private System.Windows.Forms.GroupBox grpParam;
        private System.Windows.Forms.TableLayoutPanel fldSensitivity;
        private System.Windows.Forms.Label lbl_cboCriterion;
        private System.Windows.Forms.ComboBox cboCriterion;
        private System.Windows.Forms.Label lbl_flwLevel;
        private System.Windows.Forms.FlowLayoutPanel flwLevel;
        private System.Windows.Forms.CheckBox chkM20;
        private System.Windows.Forms.CheckBox chkM10;
        private System.Windows.Forms.CheckBox chkP10;
        private System.Windows.Forms.CheckBox chkP20;
        private System.Windows.Forms.Button btnRunSensitivity;
        private System.Windows.Forms.SplitContainer splitSens;
        private System.Windows.Forms.GroupBox grpWeights;
        private System.Windows.Forms.DataGridView dgvWeights;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvWeights_Criterion;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvWeights_Base;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvWeights_M20;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvWeights_M10;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvWeights_P10;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvWeights_P20;
        private System.Windows.Forms.GroupBox grpRankSens;
        private System.Windows.Forms.DataGridView dgvRankSens;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvRankSens_Option;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvRankSens_Base;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvRankSens_M20;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvRankSens_M10;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvRankSens_P10;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvRankSens_P20;
        private System.Windows.Forms.GroupBox grpConclusion;
        private System.Windows.Forms.Panel pnlConclusion;
        private System.Windows.Forms.Label lblConclusion;
        private System.Windows.Forms.Label lblNote;
    }
}
