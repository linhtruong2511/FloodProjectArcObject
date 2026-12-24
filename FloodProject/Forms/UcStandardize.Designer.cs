namespace FloodProject.Forms
{
    partial class UcStandardize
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
            this.btnApply = new System.Windows.Forms.Button();
            this.btnPreview = new System.Windows.Forms.Button();
            this.pnlBtnL = new System.Windows.Forms.FlowLayoutPanel();
            this.btnAll = new System.Windows.Forms.Button();
            this.splitStandard = new System.Windows.Forms.SplitContainer();
            this.grpList = new System.Windows.Forms.GroupBox();
            this.dgvCriteria = new System.Windows.Forms.DataGridView();
            this.dgvCriteria_Code = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvCriteria_Name = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvCriteria_Status = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlRight = new System.Windows.Forms.Panel();
            this.splitPreview = new System.Windows.Forms.SplitContainer();
            this.grpTable = new System.Windows.Forms.GroupBox();
            this.dgvThreshold = new System.Windows.Forms.DataGridView();
            this.dgvThreshold_From = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvThreshold_To = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvThreshold_Score = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.grpView = new System.Windows.Forms.GroupBox();
            this.picView = new System.Windows.Forms.Panel();
            this.picViewLbl = new System.Windows.Forms.Label();
            this.fldStandard = new System.Windows.Forms.TableLayoutPanel();
            this.lbl_cboCriterion = new System.Windows.Forms.Label();
            this.cboCriterion = new System.Windows.Forms.ComboBox();
            this.lbl_txtMethod = new System.Windows.Forms.Label();
            this.txtMethod = new System.Windows.Forms.TextBox();
            this.lbl_txtDirection = new System.Windows.Forms.Label();
            this.txtDirection = new System.Windows.Forms.TextBox();
            this.lbl_cboScaleBar = new System.Windows.Forms.Label();
            this.cboScaleBar = new System.Windows.Forms.ComboBox();
            this.lbl_txtResult = new System.Windows.Forms.Label();
            this.txtResult = new System.Windows.Forms.TextBox();
            this.pnlBtn.SuspendLayout();
            this.pnlBtnR.SuspendLayout();
            this.pnlBtnL.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitStandard)).BeginInit();
            this.splitStandard.Panel1.SuspendLayout();
            this.splitStandard.Panel2.SuspendLayout();
            this.splitStandard.SuspendLayout();
            this.grpList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCriteria)).BeginInit();
            this.pnlRight.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitPreview)).BeginInit();
            this.splitPreview.Panel1.SuspendLayout();
            this.splitPreview.Panel2.SuspendLayout();
            this.splitPreview.SuspendLayout();
            this.grpTable.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvThreshold)).BeginInit();
            this.grpView.SuspendLayout();
            this.picView.SuspendLayout();
            this.fldStandard.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlBtn
            // 
            this.pnlBtn.Controls.Add(this.pnlBtnR);
            this.pnlBtn.Controls.Add(this.pnlBtnL);
            this.pnlBtn.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBtn.Location = new System.Drawing.Point(0, 514);
            this.pnlBtn.Name = "pnlBtn";
            this.pnlBtn.Size = new System.Drawing.Size(1060, 46);
            this.pnlBtn.TabIndex = 0;
            // 
            // pnlBtnR
            // 
            this.pnlBtnR.Controls.Add(this.btnApply);
            this.pnlBtnR.Controls.Add(this.btnPreview);
            this.pnlBtnR.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBtnR.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.pnlBtnR.Location = new System.Drawing.Point(148, 0);
            this.pnlBtnR.Name = "pnlBtnR";
            this.pnlBtnR.Padding = new System.Windows.Forms.Padding(0, 8, 8, 0);
            this.pnlBtnR.Size = new System.Drawing.Size(912, 46);
            this.pnlBtnR.TabIndex = 1;
            this.pnlBtnR.WrapContents = false;
            // 
            // btnApply
            // 
            this.btnApply.Location = new System.Drawing.Point(813, 11);
            this.btnApply.Name = "btnApply";
            this.btnApply.Size = new System.Drawing.Size(88, 28);
            this.btnApply.TabIndex = 1;
            this.btnApply.Text = "Áp dụng";
            this.btnApply.UseVisualStyleBackColor = true;
            // 
            // btnPreview
            // 
            this.btnPreview.Location = new System.Drawing.Point(719, 11);
            this.btnPreview.Name = "btnPreview";
            this.btnPreview.Size = new System.Drawing.Size(88, 28);
            this.btnPreview.TabIndex = 0;
            this.btnPreview.Text = "Xem trước";
            this.btnPreview.UseVisualStyleBackColor = true;
            // 
            // pnlBtnL
            // 
            this.pnlBtnL.Controls.Add(this.btnAll);
            this.pnlBtnL.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlBtnL.Location = new System.Drawing.Point(0, 0);
            this.pnlBtnL.Name = "pnlBtnL";
            this.pnlBtnL.Padding = new System.Windows.Forms.Padding(8, 8, 0, 0);
            this.pnlBtnL.Size = new System.Drawing.Size(148, 46);
            this.pnlBtnL.TabIndex = 0;
            this.pnlBtnL.WrapContents = false;
            // 
            // btnAll
            // 
            this.btnAll.Location = new System.Drawing.Point(11, 11);
            this.btnAll.Name = "btnAll";
            this.btnAll.Size = new System.Drawing.Size(130, 28);
            this.btnAll.TabIndex = 0;
            this.btnAll.Text = "Chuẩn hóa tất cả";
            this.btnAll.UseVisualStyleBackColor = true;
            // 
            // splitStandard
            // 
            this.splitStandard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitStandard.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitStandard.Location = new System.Drawing.Point(0, 0);
            this.splitStandard.Name = "splitStandard";
            // 
            // splitStandard.Panel1
            // 
            this.splitStandard.Panel1.Controls.Add(this.grpList);
            // 
            // splitStandard.Panel2
            // 
            this.splitStandard.Panel2.Controls.Add(this.pnlRight);
            this.splitStandard.Size = new System.Drawing.Size(1060, 514);
            this.splitStandard.SplitterDistance = 330;
            this.splitStandard.TabIndex = 1;
            // 
            // grpList
            // 
            this.grpList.Controls.Add(this.dgvCriteria);
            this.grpList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpList.Location = new System.Drawing.Point(0, 0);
            this.grpList.Name = "grpList";
            this.grpList.Size = new System.Drawing.Size(330, 514);
            this.grpList.TabIndex = 0;
            this.grpList.TabStop = false;
            this.grpList.Text = "Tiêu chí nhân tố";
            // 
            // dgvCriteria
            // 
            this.dgvCriteria.AllowUserToAddRows = false;
            this.dgvCriteria.AllowUserToDeleteRows = false;
            this.dgvCriteria.AllowUserToResizeRows = false;
            this.dgvCriteria.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCriteria.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvCriteria.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCriteria.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dgvCriteria_Code,
            this.dgvCriteria_Name,
            this.dgvCriteria_Status});
            this.dgvCriteria.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCriteria.Location = new System.Drawing.Point(3, 19);
            this.dgvCriteria.Name = "dgvCriteria";
            this.dgvCriteria.ReadOnly = true;
            this.dgvCriteria.RowHeadersVisible = false;
            this.dgvCriteria.RowTemplate.Height = 23;
            this.dgvCriteria.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCriteria.Size = new System.Drawing.Size(324, 492);
            this.dgvCriteria.TabIndex = 0;
            // 
            // dgvCriteria_Code
            // 
            this.dgvCriteria_Code.FillWeight = 40F;
            this.dgvCriteria_Code.HeaderText = "Mã";
            this.dgvCriteria_Code.Name = "dgvCriteria_Code";
            this.dgvCriteria_Code.ReadOnly = true;
            // 
            // dgvCriteria_Name
            // 
            this.dgvCriteria_Name.FillWeight = 150F;
            this.dgvCriteria_Name.HeaderText = "Tiêu chí";
            this.dgvCriteria_Name.Name = "dgvCriteria_Name";
            this.dgvCriteria_Name.ReadOnly = true;
            // 
            // dgvCriteria_Status
            // 
            this.dgvCriteria_Status.FillWeight = 80F;
            this.dgvCriteria_Status.HeaderText = "Trạng thái";
            this.dgvCriteria_Status.Name = "dgvCriteria_Status";
            this.dgvCriteria_Status.ReadOnly = true;
            // 
            // pnlRight
            // 
            this.pnlRight.Controls.Add(this.splitPreview);
            this.pnlRight.Controls.Add(this.fldStandard);
            this.pnlRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRight.Location = new System.Drawing.Point(0, 0);
            this.pnlRight.Name = "pnlRight";
            this.pnlRight.Size = new System.Drawing.Size(726, 514);
            this.pnlRight.TabIndex = 1;
            // 
            // splitPreview
            // 
            this.splitPreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitPreview.Location = new System.Drawing.Point(0, 109);
            this.splitPreview.Name = "splitPreview";
            // 
            // splitPreview.Panel1
            // 
            this.splitPreview.Panel1.Controls.Add(this.grpTable);
            // 
            // splitPreview.Panel2
            // 
            this.splitPreview.Panel2.Controls.Add(this.grpView);
            this.splitPreview.Size = new System.Drawing.Size(726, 405);
            this.splitPreview.SplitterDistance = 205;
            this.splitPreview.TabIndex = 1;
            // 
            // grpTable
            // 
            this.grpTable.Controls.Add(this.dgvThreshold);
            this.grpTable.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpTable.Location = new System.Drawing.Point(0, 0);
            this.grpTable.Name = "grpTable";
            this.grpTable.Size = new System.Drawing.Size(205, 405);
            this.grpTable.TabIndex = 0;
            this.grpTable.TabStop = false;
            this.grpTable.Text = "Bảng phân loại (chỉnh nếu cần)";
            // 
            // dgvThreshold
            // 
            this.dgvThreshold.AllowUserToAddRows = false;
            this.dgvThreshold.AllowUserToDeleteRows = false;
            this.dgvThreshold.AllowUserToResizeRows = false;
            this.dgvThreshold.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvThreshold.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvThreshold.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvThreshold.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dgvThreshold_From,
            this.dgvThreshold_To,
            this.dgvThreshold_Score});
            this.dgvThreshold.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvThreshold.Location = new System.Drawing.Point(3, 19);
            this.dgvThreshold.Name = "dgvThreshold";
            this.dgvThreshold.RowHeadersVisible = false;
            this.dgvThreshold.RowTemplate.Height = 23;
            this.dgvThreshold.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvThreshold.Size = new System.Drawing.Size(199, 383);
            this.dgvThreshold.TabIndex = 0;
            // 
            // dgvThreshold_From
            // 
            this.dgvThreshold_From.FillWeight = 80F;
            this.dgvThreshold_From.HeaderText = "Từ (m)";
            this.dgvThreshold_From.Name = "dgvThreshold_From";
            // 
            // dgvThreshold_To
            // 
            this.dgvThreshold_To.FillWeight = 80F;
            this.dgvThreshold_To.HeaderText = "Đến (m)";
            this.dgvThreshold_To.Name = "dgvThreshold_To";
            // 
            // dgvThreshold_Score
            // 
            this.dgvThreshold_Score.FillWeight = 60F;
            this.dgvThreshold_Score.HeaderText = "Điểm";
            this.dgvThreshold_Score.Name = "dgvThreshold_Score";
            // 
            // grpView
            // 
            this.grpView.Controls.Add(this.picView);
            this.grpView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpView.Location = new System.Drawing.Point(0, 0);
            this.grpView.Name = "grpView";
            this.grpView.Size = new System.Drawing.Size(517, 405);
            this.grpView.TabIndex = 1;
            this.grpView.TabStop = false;
            this.grpView.Text = "Xem trước";
            // 
            // picView
            // 
            this.picView.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(240)))));
            this.picView.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picView.Controls.Add(this.picViewLbl);
            this.picView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picView.Location = new System.Drawing.Point(3, 19);
            this.picView.Name = "picView";
            this.picView.Size = new System.Drawing.Size(511, 383);
            this.picView.TabIndex = 0;
            // 
            // picViewLbl
            // 
            this.picViewLbl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picViewLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(122)))), ((int)(((byte)(122)))), ((int)(((byte)(122)))));
            this.picViewLbl.Location = new System.Drawing.Point(0, 0);
            this.picViewLbl.Name = "picViewLbl";
            this.picViewLbl.Size = new System.Drawing.Size(509, 381);
            this.picViewLbl.TabIndex = 0;
            this.picViewLbl.Text = "Xem trước lớp N_GiaoThong\r\n(thang 1 – 5)";
            this.picViewLbl.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // fldStandard
            // 
            this.fldStandard.ColumnCount = 4;
            this.fldStandard.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.fldStandard.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.fldStandard.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 110F));
            this.fldStandard.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.fldStandard.Controls.Add(this.lbl_cboCriterion, 0, 0);
            this.fldStandard.Controls.Add(this.cboCriterion, 1, 0);
            this.fldStandard.Controls.Add(this.lbl_txtMethod, 0, 1);
            this.fldStandard.Controls.Add(this.txtMethod, 1, 1);
            this.fldStandard.Controls.Add(this.lbl_txtDirection, 2, 1);
            this.fldStandard.Controls.Add(this.txtDirection, 3, 1);
            this.fldStandard.Controls.Add(this.lbl_cboScaleBar, 0, 2);
            this.fldStandard.Controls.Add(this.cboScaleBar, 1, 2);
            this.fldStandard.Controls.Add(this.lbl_txtResult, 2, 2);
            this.fldStandard.Controls.Add(this.txtResult, 3, 2);
            this.fldStandard.Dock = System.Windows.Forms.DockStyle.Top;
            this.fldStandard.Location = new System.Drawing.Point(0, 0);
            this.fldStandard.Name = "fldStandard";
            this.fldStandard.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.fldStandard.RowCount = 3;
            this.fldStandard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldStandard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldStandard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldStandard.Size = new System.Drawing.Size(726, 109);
            this.fldStandard.TabIndex = 0;
            // 
            // lbl_cboCriterion
            // 
            this.lbl_cboCriterion.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_cboCriterion.AutoSize = true;
            this.lbl_cboCriterion.Location = new System.Drawing.Point(13, 16);
            this.lbl_cboCriterion.Name = "lbl_cboCriterion";
            this.lbl_cboCriterion.Size = new System.Drawing.Size(57, 15);
            this.lbl_cboCriterion.TabIndex = 0;
            this.lbl_cboCriterion.Text = "Tiêu chí *";
            // 
            // cboCriterion
            // 
            this.cboCriterion.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.fldStandard.SetColumnSpan(this.cboCriterion, 3);
            this.cboCriterion.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCriterion.FormattingEnabled = true;
            this.cboCriterion.Items.AddRange(new object[] {
            "TC01 Khoảng cách đến đường giao thông",
            "TC02 Khoảng cách đến biên vùng ngập",
            "TC03 Khoảng cách đến khu dân cư",
            "TC04 Độ dốc địa hình",
            "TC05 Loại sử dụng đất",
            "TC06 Khoảng cách đến trạm hiện có"});
            this.cboCriterion.Location = new System.Drawing.Point(113, 13);
            this.cboCriterion.Name = "cboCriterion";
            this.cboCriterion.Size = new System.Drawing.Size(600, 23);
            this.cboCriterion.TabIndex = 1;
            // 
            // lbl_txtMethod
            // 
            this.lbl_txtMethod.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_txtMethod.AutoSize = true;
            this.lbl_txtMethod.Location = new System.Drawing.Point(13, 47);
            this.lbl_txtMethod.Name = "lbl_txtMethod";
            this.lbl_txtMethod.Size = new System.Drawing.Size(79, 15);
            this.lbl_txtMethod.TabIndex = 2;
            this.lbl_txtMethod.Text = "Phương pháp";
            // 
            // txtMethod
            // 
            this.txtMethod.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtMethod.Location = new System.Drawing.Point(113, 43);
            this.txtMethod.Name = "txtMethod";
            this.txtMethod.ReadOnly = true;
            this.txtMethod.Size = new System.Drawing.Size(242, 23);
            this.txtMethod.TabIndex = 3;
            this.txtMethod.Text = "Phân loại lại theo bảng ngưỡng (Reclassify)";
            // 
            // lbl_txtDirection
            // 
            this.lbl_txtDirection.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_txtDirection.AutoSize = true;
            this.lbl_txtDirection.Location = new System.Drawing.Point(361, 47);
            this.lbl_txtDirection.Name = "lbl_txtDirection";
            this.lbl_txtDirection.Size = new System.Drawing.Size(88, 15);
            this.lbl_txtDirection.TabIndex = 4;
            this.lbl_txtDirection.Text = "Chiều tác động";
            // 
            // txtDirection
            // 
            this.txtDirection.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtDirection.Location = new System.Drawing.Point(471, 43);
            this.txtDirection.Name = "txtDirection";
            this.txtDirection.ReadOnly = true;
            this.txtDirection.Size = new System.Drawing.Size(242, 23);
            this.txtDirection.TabIndex = 5;
            this.txtDirection.Text = "Hại (càng gần càng tốt)";
            // 
            // lbl_cboScaleBar
            // 
            this.lbl_cboScaleBar.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_cboScaleBar.AutoSize = true;
            this.lbl_cboScaleBar.Location = new System.Drawing.Point(13, 78);
            this.lbl_cboScaleBar.Name = "lbl_cboScaleBar";
            this.lbl_cboScaleBar.Size = new System.Drawing.Size(71, 15);
            this.lbl_cboScaleBar.TabIndex = 6;
            this.lbl_cboScaleBar.Text = "Thang điểm";
            // 
            // cboScaleBar
            // 
            this.cboScaleBar.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.cboScaleBar.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboScaleBar.FormattingEnabled = true;
            this.cboScaleBar.Items.AddRange(new object[] {
            "1 – 5",
            "0 – 1"});
            this.cboScaleBar.Location = new System.Drawing.Point(113, 75);
            this.cboScaleBar.Name = "cboScaleBar";
            this.cboScaleBar.Size = new System.Drawing.Size(100, 23);
            this.cboScaleBar.TabIndex = 7;
            // 
            // lbl_txtResult
            // 
            this.lbl_txtResult.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_txtResult.AutoSize = true;
            this.lbl_txtResult.Location = new System.Drawing.Point(361, 78);
            this.lbl_txtResult.Name = "lbl_txtResult";
            this.lbl_txtResult.Size = new System.Drawing.Size(69, 15);
            this.lbl_txtResult.TabIndex = 8;
            this.lbl_txtResult.Text = "Lớp kết quả";
            // 
            // txtResult
            // 
            this.txtResult.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtResult.Location = new System.Drawing.Point(471, 74);
            this.txtResult.Name = "txtResult";
            this.txtResult.ReadOnly = true;
            this.txtResult.Size = new System.Drawing.Size(242, 23);
            this.txtResult.TabIndex = 9;
            this.txtResult.Text = "N_GiaoThong";
            // 
            // UcStandardize
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.splitStandard);
            this.Controls.Add(this.pnlBtn);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "UcStandardize";
            this.Size = new System.Drawing.Size(1060, 560);
            this.pnlBtn.ResumeLayout(false);
            this.pnlBtnR.ResumeLayout(false);
            this.pnlBtnL.ResumeLayout(false);
            this.splitStandard.Panel1.ResumeLayout(false);
            this.splitStandard.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitStandard)).EndInit();
            this.splitStandard.ResumeLayout(false);
            this.grpList.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCriteria)).EndInit();
            this.pnlRight.ResumeLayout(false);
            this.splitPreview.Panel1.ResumeLayout(false);
            this.splitPreview.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitPreview)).EndInit();
            this.splitPreview.ResumeLayout(false);
            this.grpTable.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvThreshold)).EndInit();
            this.grpView.ResumeLayout(false);
            this.picView.ResumeLayout(false);
            this.fldStandard.ResumeLayout(false);
            this.fldStandard.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlBtn;
        private System.Windows.Forms.FlowLayoutPanel pnlBtnL;
        private System.Windows.Forms.Button btnAll;
        private System.Windows.Forms.FlowLayoutPanel pnlBtnR;
        private System.Windows.Forms.Button btnPreview;
        private System.Windows.Forms.Button btnApply;
        private System.Windows.Forms.SplitContainer splitStandard;
        private System.Windows.Forms.GroupBox grpList;
        private System.Windows.Forms.DataGridView dgvCriteria;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvCriteria_Code;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvCriteria_Name;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvCriteria_Status;
        private System.Windows.Forms.Panel pnlRight;
        private System.Windows.Forms.TableLayoutPanel fldStandard;
        private System.Windows.Forms.Label lbl_cboCriterion;
        private System.Windows.Forms.ComboBox cboCriterion;
        private System.Windows.Forms.Label lbl_txtMethod;
        private System.Windows.Forms.TextBox txtMethod;
        private System.Windows.Forms.Label lbl_txtDirection;
        private System.Windows.Forms.TextBox txtDirection;
        private System.Windows.Forms.Label lbl_cboScaleBar;
        private System.Windows.Forms.ComboBox cboScaleBar;
        private System.Windows.Forms.Label lbl_txtResult;
        private System.Windows.Forms.TextBox txtResult;
        private System.Windows.Forms.SplitContainer splitPreview;
        private System.Windows.Forms.GroupBox grpTable;
        private System.Windows.Forms.DataGridView dgvThreshold;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvThreshold_From;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvThreshold_To;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvThreshold_Score;
        private System.Windows.Forms.GroupBox grpView;
        private System.Windows.Forms.Panel picView;
        private System.Windows.Forms.Label picViewLbl;
    }
}
