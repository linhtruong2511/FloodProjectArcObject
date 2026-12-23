namespace FloodProject.Forms
{
    partial class FrmAhpWeights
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
            this.btnReset = new System.Windows.Forms.Button();
            this.pnlBtnR = new System.Windows.Forms.FlowLayoutPanel();
            this.btnCalculate = new System.Windows.Forms.Button();
            this.btnApply = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.pnlScaleBar = new System.Windows.Forms.Panel();
            this.lblScaleBar = new System.Windows.Forms.Label();
            this.tabAHP = new System.Windows.Forms.TabControl();
            this.tpMatrix = new System.Windows.Forms.TabPage();
            this.splitAHP = new System.Windows.Forms.SplitContainer();
            this.grpMatrix = new System.Windows.Forms.GroupBox();
            this.dgvMatrix = new System.Windows.Forms.DataGridView();
            this.dgvMatrix_Criterion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvMatrix_C1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvMatrix_C2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvMatrix_C3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvMatrix_C4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvMatrix_C5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvMatrix_C6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.splitResult = new System.Windows.Forms.SplitContainer();
            this.grpWeights = new System.Windows.Forms.GroupBox();
            this.dgvWeights = new System.Windows.Forms.DataGridView();
            this.dgvWeights_CriterionName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvWeights_W = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvWeights_Pct = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.grpCR = new System.Windows.Forms.GroupBox();
            this.fldCR = new System.Windows.Forms.TableLayoutPanel();
            this.lbl_txtLamda = new System.Windows.Forms.Label();
            this.txtLamda = new System.Windows.Forms.TextBox();
            this.lbl_txtCI = new System.Windows.Forms.Label();
            this.txtCI = new System.Windows.Forms.TextBox();
            this.lbl_txtRI = new System.Windows.Forms.Label();
            this.txtRI = new System.Windows.Forms.TextBox();
            this.lbl_txtCR = new System.Windows.Forms.Label();
            this.txtCR = new System.Windows.Forms.TextBox();
            this.lblConclusion = new System.Windows.Forms.Label();
            this.lblConflict = new System.Windows.Forms.Label();
            this.tpDirect = new System.Windows.Forms.TabPage();
            this.pnlTotalStatus = new System.Windows.Forms.Panel();
            this.lblTotal = new System.Windows.Forms.Label();
            this.lblStatusHint = new System.Windows.Forms.Label();
            this.dgvDirect = new System.Windows.Forms.DataGridView();
            this.dgvDirect_Criterion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvDirect_W = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.splitAHP)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMatrix)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitResult)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvWeights)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDirect)).BeginInit();
            this.pnlBtn.SuspendLayout();
            this.pnlBtnL.SuspendLayout();
            this.pnlBtnR.SuspendLayout();
            this.pnlScaleBar.SuspendLayout();
            this.tabAHP.SuspendLayout();
            this.tpMatrix.SuspendLayout();
            this.splitAHP.Panel1.SuspendLayout();
            this.splitAHP.Panel2.SuspendLayout();
            this.splitAHP.SuspendLayout();
            this.grpMatrix.SuspendLayout();
            this.splitResult.Panel1.SuspendLayout();
            this.splitResult.Panel2.SuspendLayout();
            this.splitResult.SuspendLayout();
            this.grpWeights.SuspendLayout();
            this.grpCR.SuspendLayout();
            this.fldCR.SuspendLayout();
            this.tpDirect.SuspendLayout();
            this.pnlTotalStatus.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlBtn
            // 
            this.pnlBtn.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBtn.Size = new System.Drawing.Size(1060, 48);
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
            this.pnlBtnL.Size = new System.Drawing.Size(106, 27);
            this.pnlBtnL.TabIndex = 0;
            this.pnlBtnL.Controls.Add(this.btnReset);
            // 
            // btnReset
            // 
            this.btnReset.Size = new System.Drawing.Size(88, 28);
            this.btnReset.Text = "Đặt lại";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.TabIndex = 0;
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
            this.pnlBtnR.Controls.Add(this.btnApply);
            this.pnlBtnR.Controls.Add(this.btnCalculate);
            // 
            // btnCalculate
            // 
            this.btnCalculate.Size = new System.Drawing.Size(88, 28);
            this.btnCalculate.Text = "Tính";
            this.btnCalculate.UseVisualStyleBackColor = true;
            this.btnCalculate.TabIndex = 0;
            // 
            // btnApply
            // 
            this.btnApply.Size = new System.Drawing.Size(88, 28);
            this.btnApply.Text = "Áp dụng";
            this.btnApply.UseVisualStyleBackColor = true;
            this.btnApply.TabIndex = 1;
            // 
            // btnClose
            // 
            this.btnClose.Size = new System.Drawing.Size(88, 28);
            this.btnClose.Text = "Đóng";
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.TabIndex = 2;
            // 
            // pnlScaleBar
            // 
            this.pnlScaleBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlScaleBar.Size = new System.Drawing.Size(1060, 48);
            this.pnlScaleBar.TabIndex = 1;
            this.pnlScaleBar.Controls.Add(this.lblScaleBar);
            // 
            // lblScaleBar
            // 
            this.lblScaleBar.AutoSize = false;
            this.lblScaleBar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblScaleBar.Margin = new System.Windows.Forms.Padding(10, 4, 10, 0);
            this.lblScaleBar.ForeColor = System.Drawing.Color.FromArgb(102, 102, 102);
            this.lblScaleBar.Size = new System.Drawing.Size(1060, 680);
            this.lblScaleBar.Text = "Thang Saaty: 1 = như nhau · 3 = hơi quan trọng hơn · 5 = quan trọng hơn · 7 = rất quan trọng hơn · 9 = cực kỳ quan trọng hơn · 2, 4, 6, 8 = giá trị trung gian · nghịch đảo 1/aij khi so ngược lại. Chỉ nhập nửa tam giác trên (ô trắng).";
            this.lblScaleBar.TabIndex = 0;
            // 
            // tabAHP
            // 
            this.tabAHP.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabAHP.SelectedIndex = 0;
            this.tabAHP.Size = new System.Drawing.Size(1060, 680);
            this.tabAHP.TabIndex = 2;
            this.tabAHP.Controls.Add(this.tpMatrix);
            this.tabAHP.Controls.Add(this.tpDirect);
            // 
            // tpMatrix
            // 
            this.tpMatrix.Padding = new System.Windows.Forms.Padding(8, 8, 8, 8);
            this.tpMatrix.Size = new System.Drawing.Size(200, 100);
            this.tpMatrix.Text = "Ma trận so sánh cặp (AHP)";
            this.tpMatrix.UseVisualStyleBackColor = true;
            this.tpMatrix.Controls.Add(this.splitAHP);
            // 
            // splitAHP
            // 
            this.splitAHP.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitAHP.Orientation = System.Windows.Forms.Orientation.Horizontal;
            this.splitAHP.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitAHP.Size = new System.Drawing.Size(1060, 680);
            this.splitAHP.SplitterDistance = 215;
            this.splitAHP.TabIndex = 0;
            this.splitAHP.Panel1.Controls.Add(this.grpMatrix);
            this.splitAHP.Panel2.Controls.Add(this.splitResult);
            // 
            // grpMatrix
            // 
            this.grpMatrix.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpMatrix.Size = new System.Drawing.Size(1060, 680);
            this.grpMatrix.TabStop = false;
            this.grpMatrix.Text = "Ma trận so sánh cặp aij – 6 tiêu chí nhân tố";
            this.grpMatrix.TabIndex = 0;
            this.grpMatrix.Controls.Add(this.dgvMatrix);
            // 
            // dgvMatrix
            // 
            this.dgvMatrix.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvMatrix.AllowUserToAddRows = false;
            this.dgvMatrix.AllowUserToDeleteRows = false;
            this.dgvMatrix.AllowUserToResizeRows = false;
            this.dgvMatrix.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMatrix.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvMatrix.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMatrix.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dgvMatrix_Criterion,
            this.dgvMatrix_C1,
            this.dgvMatrix_C2,
            this.dgvMatrix_C3,
            this.dgvMatrix_C4,
            this.dgvMatrix_C5,
            this.dgvMatrix_C6});
            this.dgvMatrix.RowHeadersVisible = false;
            this.dgvMatrix.RowTemplate.Height = 23;
            this.dgvMatrix.Size = new System.Drawing.Size(1060, 680);
            this.dgvMatrix.TabIndex = 0;
            // 
            // dgvMatrix_Criterion
            // 
            this.dgvMatrix_Criterion.HeaderText = "Tiêu chí";
            this.dgvMatrix_Criterion.Name = "dgvMatrix_Criterion";
            this.dgvMatrix_Criterion.ReadOnly = true;
            this.dgvMatrix_Criterion.FillWeight = 110.0F;
            // 
            // dgvMatrix_C1
            // 
            this.dgvMatrix_C1.HeaderText = "Đường GT";
            this.dgvMatrix_C1.Name = "dgvMatrix_C1";
            this.dgvMatrix_C1.FillWeight = 70.0F;
            // 
            // dgvMatrix_C2
            // 
            this.dgvMatrix_C2.HeaderText = "Vùng ngập";
            this.dgvMatrix_C2.Name = "dgvMatrix_C2";
            this.dgvMatrix_C2.FillWeight = 70.0F;
            // 
            // dgvMatrix_C3
            // 
            this.dgvMatrix_C3.HeaderText = "Dân cư";
            this.dgvMatrix_C3.Name = "dgvMatrix_C3";
            this.dgvMatrix_C3.FillWeight = 70.0F;
            // 
            // dgvMatrix_C4
            // 
            this.dgvMatrix_C4.HeaderText = "Độ dốc";
            this.dgvMatrix_C4.Name = "dgvMatrix_C4";
            this.dgvMatrix_C4.FillWeight = 70.0F;
            // 
            // dgvMatrix_C5
            // 
            this.dgvMatrix_C5.HeaderText = "Sử dụng đất";
            this.dgvMatrix_C5.Name = "dgvMatrix_C5";
            this.dgvMatrix_C5.FillWeight = 70.0F;
            // 
            // dgvMatrix_C6
            // 
            this.dgvMatrix_C6.HeaderText = "Trạm hiện có";
            this.dgvMatrix_C6.Name = "dgvMatrix_C6";
            this.dgvMatrix_C6.FillWeight = 70.0F;
            // 
            // splitResult
            // 
            this.splitResult.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitResult.Size = new System.Drawing.Size(1060, 680);
            this.splitResult.SplitterDistance = 500;
            this.splitResult.TabIndex = 1;
            this.splitResult.Panel1.Controls.Add(this.grpWeights);
            this.splitResult.Panel2.Controls.Add(this.grpCR);
            // 
            // grpWeights
            // 
            this.grpWeights.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpWeights.Size = new System.Drawing.Size(1060, 680);
            this.grpWeights.TabStop = false;
            this.grpWeights.Text = "Vector trọng số wi";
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
            this.dgvWeights_CriterionName,
            this.dgvWeights_W,
            this.dgvWeights_Pct});
            this.dgvWeights.ReadOnly = true;
            this.dgvWeights.RowHeadersVisible = false;
            this.dgvWeights.RowTemplate.Height = 23;
            this.dgvWeights.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvWeights.Size = new System.Drawing.Size(1060, 680);
            this.dgvWeights.TabIndex = 0;
            // 
            // dgvWeights_CriterionName
            // 
            this.dgvWeights_CriterionName.HeaderText = "Tiêu chí";
            this.dgvWeights_CriterionName.Name = "dgvWeights_CriterionName";
            this.dgvWeights_CriterionName.FillWeight = 230.0F;
            // 
            // dgvWeights_W
            // 
            this.dgvWeights_W.HeaderText = "Trọng số wi";
            this.dgvWeights_W.Name = "dgvWeights_W";
            this.dgvWeights_W.FillWeight = 70.0F;
            // 
            // dgvWeights_Pct
            // 
            this.dgvWeights_Pct.HeaderText = "%";
            this.dgvWeights_Pct.Name = "dgvWeights_Pct";
            this.dgvWeights_Pct.FillWeight = 45.0F;
            // 
            // grpCR
            // 
            this.grpCR.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpCR.Size = new System.Drawing.Size(1060, 680);
            this.grpCR.TabStop = false;
            this.grpCR.Text = "Kiểm tra tính nhất quán";
            this.grpCR.TabIndex = 1;
            this.grpCR.Controls.Add(this.fldCR);
            // 
            // fldCR
            // 
            this.fldCR.Dock = System.Windows.Forms.DockStyle.Top;
            this.fldCR.ColumnCount = 4;
            this.fldCR.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 90F));
            this.fldCR.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.fldCR.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 110F));
            this.fldCR.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.fldCR.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.fldCR.RowCount = 4;
            this.fldCR.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldCR.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldCR.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.fldCR.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.fldCR.Size = new System.Drawing.Size(400, 168);
            this.fldCR.TabIndex = 0;
            this.fldCR.Controls.Add(this.lbl_txtLamda, 0, 0);
            this.fldCR.Controls.Add(this.txtLamda, 1, 0);
            this.fldCR.Controls.Add(this.lbl_txtCI, 2, 0);
            this.fldCR.Controls.Add(this.txtCI, 3, 0);
            this.fldCR.Controls.Add(this.lbl_txtRI, 0, 1);
            this.fldCR.Controls.Add(this.txtRI, 1, 1);
            this.fldCR.Controls.Add(this.lbl_txtCR, 2, 1);
            this.fldCR.Controls.Add(this.txtCR, 3, 1);
            this.fldCR.Controls.Add(this.lblConclusion, 0, 2);
            this.fldCR.SetColumnSpan(this.lblConclusion, 4);
            this.fldCR.Controls.Add(this.lblConflict, 0, 3);
            this.fldCR.SetColumnSpan(this.lblConflict, 4);
            // 
            // lbl_txtLamda
            // 
            this.lbl_txtLamda.AutoSize = true;
            this.lbl_txtLamda.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_txtLamda.Size = new System.Drawing.Size(40, 15);
            this.lbl_txtLamda.Text = "λmax";
            this.lbl_txtLamda.TabIndex = 0;
            // 
            // txtLamda
            // 
            this.txtLamda.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.txtLamda.ReadOnly = true;
            this.txtLamda.Size = new System.Drawing.Size(90, 23);
            this.txtLamda.Text = "6,031";
            this.txtLamda.TabIndex = 1;
            // 
            // lbl_txtCI
            // 
            this.lbl_txtCI.AutoSize = true;
            this.lbl_txtCI.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_txtCI.Size = new System.Drawing.Size(40, 15);
            this.lbl_txtCI.Text = "CI";
            this.lbl_txtCI.TabIndex = 2;
            // 
            // txtCI
            // 
            this.txtCI.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.txtCI.ReadOnly = true;
            this.txtCI.Size = new System.Drawing.Size(90, 23);
            this.txtCI.Text = "0,006";
            this.txtCI.TabIndex = 3;
            // 
            // lbl_txtRI
            // 
            this.lbl_txtRI.AutoSize = true;
            this.lbl_txtRI.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_txtRI.Size = new System.Drawing.Size(40, 15);
            this.lbl_txtRI.Text = "RI (n = 6)";
            this.lbl_txtRI.TabIndex = 4;
            // 
            // txtRI
            // 
            this.txtRI.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.txtRI.ReadOnly = true;
            this.txtRI.Size = new System.Drawing.Size(90, 23);
            this.txtRI.Text = "1,24";
            this.txtRI.TabIndex = 5;
            // 
            // lbl_txtCR
            // 
            this.lbl_txtCR.AutoSize = true;
            this.lbl_txtCR.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_txtCR.Size = new System.Drawing.Size(40, 15);
            this.lbl_txtCR.Text = "CR = CI / RI";
            this.lbl_txtCR.TabIndex = 6;
            // 
            // txtCR
            // 
            this.txtCR.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.txtCR.ReadOnly = true;
            this.txtCR.Size = new System.Drawing.Size(90, 23);
            this.txtCR.Text = "0,005";
            this.txtCR.TabIndex = 7;
            // 
            // lblConclusion
            // 
            this.lblConclusion.AutoSize = false;
            this.lblConclusion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblConclusion.ForeColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this.lblConclusion.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblConclusion.Size = new System.Drawing.Size(1060, 34);
            this.lblConclusion.Text = "CR = 0,005 < 0,10 → Ma trận nhất quán, được phép Áp dụng.";
            this.lblConclusion.TabIndex = 8;
            // 
            // lblConflict
            // 
            this.lblConflict.AutoSize = false;
            this.lblConflict.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblConflict.ForeColor = System.Drawing.Color.FromArgb(198, 40, 40);
            this.lblConflict.Size = new System.Drawing.Size(1060, 44);
            this.lblConflict.Text = "Cặp mâu thuẫn nhất (KK): Đường GT so với Trạm hiện có (a = 5, lệch ×1,3 so với tỷ số trọng số). Hãy xem lại cặp này.";
            this.lblConflict.TabIndex = 9;
            // 
            // tpDirect
            // 
            this.tpDirect.Padding = new System.Windows.Forms.Padding(8, 8, 8, 8);
            this.tpDirect.Size = new System.Drawing.Size(200, 100);
            this.tpDirect.Text = "Nhập trọng số trực tiếp";
            this.tpDirect.UseVisualStyleBackColor = true;
            this.tpDirect.Controls.Add(this.dgvDirect);
            this.tpDirect.Controls.Add(this.lblStatusHint);
            this.tpDirect.Controls.Add(this.pnlTotalStatus);
            // 
            // pnlTotalStatus
            // 
            this.pnlTotalStatus.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlTotalStatus.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.pnlTotalStatus.Size = new System.Drawing.Size(1060, 34);
            this.pnlTotalStatus.TabIndex = 0;
            this.pnlTotalStatus.Controls.Add(this.lblTotal);
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = false;
            this.lblTotal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTotal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTotal.ForeColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTotal.Size = new System.Drawing.Size(1060, 680);
            this.lblTotal.Text = "Σ wi = 1,00  ✓ (hợp lệ: 0 ≤ wi ≤ 1 và Σwi = 1)";
            this.lblTotal.TabIndex = 0;
            // 
            // lblStatusHint
            // 
            this.lblStatusHint.AutoSize = false;
            this.lblStatusHint.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblStatusHint.Margin = new System.Windows.Forms.Padding(10, 6, 0, 0);
            this.lblStatusHint.ForeColor = System.Drawing.Color.FromArgb(102, 102, 102);
            this.lblStatusHint.Size = new System.Drawing.Size(1060, 28);
            this.lblStatusHint.Text = "Dùng khi đã có trọng số từ chuyên gia, không cần ma trận so sánh cặp. Σwi phải bằng 1.";
            this.lblStatusHint.TabIndex = 1;
            // 
            // dgvDirect
            // 
            this.dgvDirect.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvDirect.AllowUserToAddRows = false;
            this.dgvDirect.AllowUserToDeleteRows = false;
            this.dgvDirect.AllowUserToResizeRows = false;
            this.dgvDirect.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDirect.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvDirect.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDirect.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dgvDirect_Criterion,
            this.dgvDirect_W});
            this.dgvDirect.RowHeadersVisible = false;
            this.dgvDirect.RowTemplate.Height = 23;
            this.dgvDirect.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDirect.Size = new System.Drawing.Size(1060, 680);
            this.dgvDirect.TabIndex = 2;
            // 
            // dgvDirect_Criterion
            // 
            this.dgvDirect_Criterion.HeaderText = "Tiêu chí";
            this.dgvDirect_Criterion.Name = "dgvDirect_Criterion";
            this.dgvDirect_Criterion.ReadOnly = true;
            this.dgvDirect_Criterion.FillWeight = 300.0F;
            // 
            // dgvDirect_W
            // 
            this.dgvDirect_W.HeaderText = "Trọng số wi (0 – 1)";
            this.dgvDirect_W.Name = "dgvDirect_W";
            this.dgvDirect_W.FillWeight = 100.0F;
            // 
            // FrmAhpWeights
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1060, 680);
            this.Controls.Add(this.tabAHP);
            this.Controls.Add(this.pnlScaleBar);
            this.Controls.Add(this.pnlBtn);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.CancelButton = this.btnClose;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Name = "FrmAhpWeights";
            this.Text = "Xác định trọng số – Phương pháp AHP (Saaty)";
            this.pnlBtn.ResumeLayout(false);
            this.pnlBtn.PerformLayout();
            this.pnlBtnL.ResumeLayout(false);
            this.pnlBtnL.PerformLayout();
            this.pnlBtnR.ResumeLayout(false);
            this.pnlBtnR.PerformLayout();
            this.pnlScaleBar.ResumeLayout(false);
            this.pnlScaleBar.PerformLayout();
            this.tabAHP.ResumeLayout(false);
            this.tabAHP.PerformLayout();
            this.tpMatrix.ResumeLayout(false);
            this.tpMatrix.PerformLayout();
            this.splitAHP.Panel1.ResumeLayout(false);
            this.splitAHP.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitAHP)).EndInit();
            this.splitAHP.ResumeLayout(false);
            this.splitAHP.PerformLayout();
            this.grpMatrix.ResumeLayout(false);
            this.grpMatrix.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMatrix)).EndInit();
            this.splitResult.Panel1.ResumeLayout(false);
            this.splitResult.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitResult)).EndInit();
            this.splitResult.ResumeLayout(false);
            this.splitResult.PerformLayout();
            this.grpWeights.ResumeLayout(false);
            this.grpWeights.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvWeights)).EndInit();
            this.grpCR.ResumeLayout(false);
            this.grpCR.PerformLayout();
            this.fldCR.ResumeLayout(false);
            this.fldCR.PerformLayout();
            this.tpDirect.ResumeLayout(false);
            this.tpDirect.PerformLayout();
            this.pnlTotalStatus.ResumeLayout(false);
            this.pnlTotalStatus.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDirect)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlBtn;
        private System.Windows.Forms.FlowLayoutPanel pnlBtnL;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.FlowLayoutPanel pnlBtnR;
        private System.Windows.Forms.Button btnCalculate;
        private System.Windows.Forms.Button btnApply;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Panel pnlScaleBar;
        private System.Windows.Forms.Label lblScaleBar;
        private System.Windows.Forms.TabControl tabAHP;
        private System.Windows.Forms.TabPage tpMatrix;
        private System.Windows.Forms.SplitContainer splitAHP;
        private System.Windows.Forms.GroupBox grpMatrix;
        private System.Windows.Forms.DataGridView dgvMatrix;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvMatrix_Criterion;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvMatrix_C1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvMatrix_C2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvMatrix_C3;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvMatrix_C4;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvMatrix_C5;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvMatrix_C6;
        private System.Windows.Forms.SplitContainer splitResult;
        private System.Windows.Forms.GroupBox grpWeights;
        private System.Windows.Forms.DataGridView dgvWeights;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvWeights_CriterionName;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvWeights_W;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvWeights_Pct;
        private System.Windows.Forms.GroupBox grpCR;
        private System.Windows.Forms.TableLayoutPanel fldCR;
        private System.Windows.Forms.Label lbl_txtLamda;
        private System.Windows.Forms.TextBox txtLamda;
        private System.Windows.Forms.Label lbl_txtCI;
        private System.Windows.Forms.TextBox txtCI;
        private System.Windows.Forms.Label lbl_txtRI;
        private System.Windows.Forms.TextBox txtRI;
        private System.Windows.Forms.Label lbl_txtCR;
        private System.Windows.Forms.TextBox txtCR;
        private System.Windows.Forms.Label lblConclusion;
        private System.Windows.Forms.Label lblConflict;
        private System.Windows.Forms.TabPage tpDirect;
        private System.Windows.Forms.Panel pnlTotalStatus;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label lblStatusHint;
        private System.Windows.Forms.DataGridView dgvDirect;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvDirect_Criterion;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvDirect_W;
    }
}
