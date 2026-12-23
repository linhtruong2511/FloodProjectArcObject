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
            this.pnlBtnL = new System.Windows.Forms.FlowLayoutPanel();
            this.btnAll = new System.Windows.Forms.Button();
            this.pnlBtnR = new System.Windows.Forms.FlowLayoutPanel();
            this.btnPreview = new System.Windows.Forms.Button();
            this.btnApply = new System.Windows.Forms.Button();
            this.splitStandard = new System.Windows.Forms.SplitContainer();
            this.grpList = new System.Windows.Forms.GroupBox();
            this.dgvCriteria = new System.Windows.Forms.DataGridView();
            this.dgvCriteria_Code = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvCriteria_Name = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvCriteria_Status = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlRight = new System.Windows.Forms.Panel();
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
            this.splitPreview = new System.Windows.Forms.SplitContainer();
            this.grpTable = new System.Windows.Forms.GroupBox();
            this.dgvThreshold = new System.Windows.Forms.DataGridView();
            this.dgvThreshold_From = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvThreshold_To = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvThreshold_Score = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.grpView = new System.Windows.Forms.GroupBox();
            this.picView = new System.Windows.Forms.Panel();
            this.picViewLbl = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.splitStandard)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCriteria)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitPreview)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvThreshold)).BeginInit();
            this.pnlBtn.SuspendLayout();
            this.pnlBtnL.SuspendLayout();
            this.pnlBtnR.SuspendLayout();
            this.splitStandard.Panel1.SuspendLayout();
            this.splitStandard.Panel2.SuspendLayout();
            this.splitStandard.SuspendLayout();
            this.grpList.SuspendLayout();
            this.pnlRight.SuspendLayout();
            this.fldStandard.SuspendLayout();
            this.splitPreview.Panel1.SuspendLayout();
            this.splitPreview.Panel2.SuspendLayout();
            this.splitPreview.SuspendLayout();
            this.grpTable.SuspendLayout();
            this.grpView.SuspendLayout();
            this.picView.SuspendLayout();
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
            this.pnlBtnL.Size = new System.Drawing.Size(148, 27);
            this.pnlBtnL.TabIndex = 0;
            this.pnlBtnL.Controls.Add(this.btnAll);
            // 
            // btnAll
            // 
            this.btnAll.Size = new System.Drawing.Size(130, 28);
            this.btnAll.Text = "Chuẩn hóa tất cả";
            this.btnAll.UseVisualStyleBackColor = true;
            this.btnAll.TabIndex = 0;
            // 
            // pnlBtnR
            // 
            this.pnlBtnR.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBtnR.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.pnlBtnR.WrapContents = false;
            this.pnlBtnR.Padding = new System.Windows.Forms.Padding(0, 8, 8, 0);
            this.pnlBtnR.Size = new System.Drawing.Size(300, 27);
            this.pnlBtnR.TabIndex = 1;
            this.pnlBtnR.Controls.Add(this.btnApply);
            this.pnlBtnR.Controls.Add(this.btnPreview);
            // 
            // btnPreview
            // 
            this.btnPreview.Size = new System.Drawing.Size(88, 28);
            this.btnPreview.Text = "Xem trước";
            this.btnPreview.UseVisualStyleBackColor = true;
            this.btnPreview.TabIndex = 0;
            // 
            // btnApply
            // 
            this.btnApply.Size = new System.Drawing.Size(88, 28);
            this.btnApply.Text = "Áp dụng";
            this.btnApply.UseVisualStyleBackColor = true;
            this.btnApply.TabIndex = 1;
            // 
            // splitStandard
            // 
            this.splitStandard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitStandard.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitStandard.Size = new System.Drawing.Size(1060, 560);
            this.splitStandard.SplitterDistance = 330;
            this.splitStandard.TabIndex = 1;
            this.splitStandard.Panel1.Controls.Add(this.grpList);
            this.splitStandard.Panel2.Controls.Add(this.pnlRight);
            // 
            // grpList
            // 
            this.grpList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpList.Size = new System.Drawing.Size(1060, 560);
            this.grpList.TabStop = false;
            this.grpList.Text = "Tiêu chí nhân tố";
            this.grpList.TabIndex = 0;
            this.grpList.Controls.Add(this.dgvCriteria);
            // 
            // dgvCriteria
            // 
            this.dgvCriteria.Dock = System.Windows.Forms.DockStyle.Fill;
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
            this.dgvCriteria.ReadOnly = true;
            this.dgvCriteria.RowHeadersVisible = false;
            this.dgvCriteria.RowTemplate.Height = 23;
            this.dgvCriteria.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCriteria.Size = new System.Drawing.Size(1060, 560);
            this.dgvCriteria.TabIndex = 0;
            // 
            // dgvCriteria_Code
            // 
            this.dgvCriteria_Code.HeaderText = "Mã";
            this.dgvCriteria_Code.Name = "dgvCriteria_Code";
            this.dgvCriteria_Code.FillWeight = 40.0F;
            // 
            // dgvCriteria_Name
            // 
            this.dgvCriteria_Name.HeaderText = "Tiêu chí";
            this.dgvCriteria_Name.Name = "dgvCriteria_Name";
            this.dgvCriteria_Name.FillWeight = 150.0F;
            // 
            // dgvCriteria_Status
            // 
            this.dgvCriteria_Status.HeaderText = "Trạng thái";
            this.dgvCriteria_Status.Name = "dgvCriteria_Status";
            this.dgvCriteria_Status.FillWeight = 80.0F;
            // 
            // pnlRight
            // 
            this.pnlRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRight.Size = new System.Drawing.Size(1060, 560);
            this.pnlRight.TabIndex = 1;
            this.pnlRight.Controls.Add(this.splitPreview);
            this.pnlRight.Controls.Add(this.fldStandard);
            // 
            // fldStandard
            // 
            this.fldStandard.Dock = System.Windows.Forms.DockStyle.Top;
            this.fldStandard.ColumnCount = 4;
            this.fldStandard.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.fldStandard.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.fldStandard.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 110F));
            this.fldStandard.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.fldStandard.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.fldStandard.RowCount = 3;
            this.fldStandard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldStandard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldStandard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldStandard.Size = new System.Drawing.Size(400, 109);
            this.fldStandard.TabIndex = 0;
            this.fldStandard.Controls.Add(this.lbl_cboCriterion, 0, 0);
            this.fldStandard.Controls.Add(this.cboCriterion, 1, 0);
            this.fldStandard.SetColumnSpan(this.cboCriterion, 3);
            this.fldStandard.Controls.Add(this.lbl_txtMethod, 0, 1);
            this.fldStandard.Controls.Add(this.txtMethod, 1, 1);
            this.fldStandard.Controls.Add(this.lbl_txtDirection, 2, 1);
            this.fldStandard.Controls.Add(this.txtDirection, 3, 1);
            this.fldStandard.Controls.Add(this.lbl_cboScaleBar, 0, 2);
            this.fldStandard.Controls.Add(this.cboScaleBar, 1, 2);
            this.fldStandard.Controls.Add(this.lbl_txtResult, 2, 2);
            this.fldStandard.Controls.Add(this.txtResult, 3, 2);
            // 
            // lbl_cboCriterion
            // 
            this.lbl_cboCriterion.AutoSize = true;
            this.lbl_cboCriterion.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_cboCriterion.Size = new System.Drawing.Size(40, 15);
            this.lbl_cboCriterion.Text = "Tiêu chí *";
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
            // lbl_txtMethod
            // 
            this.lbl_txtMethod.AutoSize = true;
            this.lbl_txtMethod.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_txtMethod.Size = new System.Drawing.Size(40, 15);
            this.lbl_txtMethod.Text = "Phương pháp";
            this.lbl_txtMethod.TabIndex = 2;
            // 
            // txtMethod
            // 
            this.txtMethod.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtMethod.ReadOnly = true;
            this.txtMethod.Size = new System.Drawing.Size(100, 23);
            this.txtMethod.Text = "Phân loại lại theo bảng ngưỡng (Reclassify)";
            this.txtMethod.TabIndex = 3;
            // 
            // lbl_txtDirection
            // 
            this.lbl_txtDirection.AutoSize = true;
            this.lbl_txtDirection.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_txtDirection.Size = new System.Drawing.Size(40, 15);
            this.lbl_txtDirection.Text = "Chiều tác động";
            this.lbl_txtDirection.TabIndex = 4;
            // 
            // txtDirection
            // 
            this.txtDirection.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtDirection.ReadOnly = true;
            this.txtDirection.Size = new System.Drawing.Size(100, 23);
            this.txtDirection.Text = "Hại (càng gần càng tốt)";
            this.txtDirection.TabIndex = 5;
            // 
            // lbl_cboScaleBar
            // 
            this.lbl_cboScaleBar.AutoSize = true;
            this.lbl_cboScaleBar.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_cboScaleBar.Size = new System.Drawing.Size(40, 15);
            this.lbl_cboScaleBar.Text = "Thang điểm";
            this.lbl_cboScaleBar.TabIndex = 6;
            // 
            // cboScaleBar
            // 
            this.cboScaleBar.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.cboScaleBar.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboScaleBar.FormattingEnabled = true;
            this.cboScaleBar.Items.AddRange(new object[] {
            "1 – 5",
            "0 – 1"});
            this.cboScaleBar.SelectedIndex = 0;
            this.cboScaleBar.Size = new System.Drawing.Size(100, 23);
            this.cboScaleBar.TabIndex = 7;
            // 
            // lbl_txtResult
            // 
            this.lbl_txtResult.AutoSize = true;
            this.lbl_txtResult.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_txtResult.Size = new System.Drawing.Size(40, 15);
            this.lbl_txtResult.Text = "Lớp kết quả";
            this.lbl_txtResult.TabIndex = 8;
            // 
            // txtResult
            // 
            this.txtResult.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtResult.ReadOnly = true;
            this.txtResult.Size = new System.Drawing.Size(100, 23);
            this.txtResult.Text = "N_GiaoThong";
            this.txtResult.TabIndex = 9;
            // 
            // splitPreview
            // 
            this.splitPreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitPreview.Size = new System.Drawing.Size(1060, 560);
            this.splitPreview.SplitterDistance = 300;
            this.splitPreview.TabIndex = 1;
            this.splitPreview.Panel1.Controls.Add(this.grpTable);
            this.splitPreview.Panel2.Controls.Add(this.grpView);
            // 
            // grpTable
            // 
            this.grpTable.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpTable.Size = new System.Drawing.Size(1060, 560);
            this.grpTable.TabStop = false;
            this.grpTable.Text = "Bảng phân loại (chỉnh nếu cần)";
            this.grpTable.TabIndex = 0;
            this.grpTable.Controls.Add(this.dgvThreshold);
            // 
            // dgvThreshold
            // 
            this.dgvThreshold.Dock = System.Windows.Forms.DockStyle.Fill;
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
            this.dgvThreshold.RowHeadersVisible = false;
            this.dgvThreshold.RowTemplate.Height = 23;
            this.dgvThreshold.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvThreshold.Size = new System.Drawing.Size(1060, 560);
            this.dgvThreshold.TabIndex = 0;
            // 
            // dgvThreshold_From
            // 
            this.dgvThreshold_From.HeaderText = "Từ (m)";
            this.dgvThreshold_From.Name = "dgvThreshold_From";
            this.dgvThreshold_From.FillWeight = 80.0F;
            // 
            // dgvThreshold_To
            // 
            this.dgvThreshold_To.HeaderText = "Đến (m)";
            this.dgvThreshold_To.Name = "dgvThreshold_To";
            this.dgvThreshold_To.FillWeight = 80.0F;
            // 
            // dgvThreshold_Score
            // 
            this.dgvThreshold_Score.HeaderText = "Điểm";
            this.dgvThreshold_Score.Name = "dgvThreshold_Score";
            this.dgvThreshold_Score.FillWeight = 60.0F;
            // 
            // grpView
            // 
            this.grpView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpView.Size = new System.Drawing.Size(1060, 560);
            this.grpView.TabStop = false;
            this.grpView.Text = "Xem trước";
            this.grpView.TabIndex = 1;
            this.grpView.Controls.Add(this.picView);
            // 
            // picView
            // 
            this.picView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picView.BackColor = System.Drawing.Color.FromArgb(245, 245, 240);
            this.picView.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picView.Size = new System.Drawing.Size(1060, 560);
            this.picView.TabIndex = 0;
            this.picView.Controls.Add(this.picViewLbl);
            // 
            // picViewLbl
            // 
            this.picViewLbl.AutoSize = false;
            this.picViewLbl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picViewLbl.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.picViewLbl.ForeColor = System.Drawing.Color.FromArgb(122, 122, 122);
            this.picViewLbl.Size = new System.Drawing.Size(1060, 560);
            this.picViewLbl.Text = "Xem trước lớp N_GiaoThong\r\n(thang 1 – 5)";
            this.picViewLbl.TabIndex = 0;
            // 
            // UcStandardize
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Size = new System.Drawing.Size(1060, 560);
            this.Controls.Add(this.splitStandard);
            this.Controls.Add(this.pnlBtn);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "UcStandardize";
            this.pnlBtn.ResumeLayout(false);
            this.pnlBtn.PerformLayout();
            this.pnlBtnL.ResumeLayout(false);
            this.pnlBtnL.PerformLayout();
            this.pnlBtnR.ResumeLayout(false);
            this.pnlBtnR.PerformLayout();
            this.splitStandard.Panel1.ResumeLayout(false);
            this.splitStandard.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitStandard)).EndInit();
            this.splitStandard.ResumeLayout(false);
            this.splitStandard.PerformLayout();
            this.grpList.ResumeLayout(false);
            this.grpList.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCriteria)).EndInit();
            this.pnlRight.ResumeLayout(false);
            this.pnlRight.PerformLayout();
            this.fldStandard.ResumeLayout(false);
            this.fldStandard.PerformLayout();
            this.splitPreview.Panel1.ResumeLayout(false);
            this.splitPreview.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitPreview)).EndInit();
            this.splitPreview.ResumeLayout(false);
            this.splitPreview.PerformLayout();
            this.grpTable.ResumeLayout(false);
            this.grpTable.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvThreshold)).EndInit();
            this.grpView.ResumeLayout(false);
            this.grpView.PerformLayout();
            this.picView.ResumeLayout(false);
            this.picView.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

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
