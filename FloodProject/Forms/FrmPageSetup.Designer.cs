namespace FloodProject.Forms
{
    partial class FrmPageSetup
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
            this.btnOk = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.grpTitle = new System.Windows.Forms.GroupBox();
            this.fldTitle = new System.Windows.Forms.TableLayoutPanel();
            this.lbl_txtTitle = new System.Windows.Forms.Label();
            this.txtTitle = new System.Windows.Forms.TextBox();
            this.lbl_numTitleSize = new System.Windows.Forms.Label();
            this.numTitleSize = new System.Windows.Forms.NumericUpDown();
            this.grpPage = new System.Windows.Forms.GroupBox();
            this.fldPage = new System.Windows.Forms.TableLayoutPanel();
            this.lbl_cboPaperSize = new System.Windows.Forms.Label();
            this.cboPaperSize = new System.Windows.Forms.ComboBox();
            this.lbl_rdoLandscapeFlow = new System.Windows.Forms.Label();
            this.rdoLandscapeFlow = new System.Windows.Forms.FlowLayoutPanel();
            this.rdoLandscape = new System.Windows.Forms.RadioButton();
            this.rdoPortrait = new System.Windows.Forms.RadioButton();
            this.grpComponents = new System.Windows.Forms.GroupBox();
            this.fldComponents = new System.Windows.Forms.TableLayoutPanel();
            this.chkLegend = new System.Windows.Forms.CheckBox();
            this.chkScaleBarFlow = new System.Windows.Forms.FlowLayoutPanel();
            this.chkScaleBar = new System.Windows.Forms.CheckBox();
            this.cboScale = new System.Windows.Forms.ComboBox();
            this.chkNorthArrowFlow = new System.Windows.Forms.FlowLayoutPanel();
            this.chkNorthArrow = new System.Windows.Forms.CheckBox();
            this.cboNorthArrow = new System.Windows.Forms.ComboBox();
            this.grpPreview = new System.Windows.Forms.GroupBox();
            this.picPage = new System.Windows.Forms.Panel();
            this.picPageLbl = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.numTitleSize)).BeginInit();
            this.pnlBtn.SuspendLayout();
            this.pnlBtnR.SuspendLayout();
            this.grpTitle.SuspendLayout();
            this.fldTitle.SuspendLayout();
            this.grpPage.SuspendLayout();
            this.fldPage.SuspendLayout();
            this.rdoLandscapeFlow.SuspendLayout();
            this.grpComponents.SuspendLayout();
            this.fldComponents.SuspendLayout();
            this.chkScaleBarFlow.SuspendLayout();
            this.chkNorthArrowFlow.SuspendLayout();
            this.grpPreview.SuspendLayout();
            this.picPage.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlBtn
            // 
            this.pnlBtn.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBtn.Size = new System.Drawing.Size(600, 46);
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
            this.pnlBtnR.Controls.Add(this.btnCancel);
            this.pnlBtnR.Controls.Add(this.btnOk);
            // 
            // btnOk
            // 
            this.btnOk.Size = new System.Drawing.Size(88, 28);
            this.btnOk.Text = "Áp dụng";
            this.btnOk.UseVisualStyleBackColor = true;
            this.btnOk.TabIndex = 0;
            // 
            // btnCancel
            // 
            this.btnCancel.Size = new System.Drawing.Size(88, 28);
            this.btnCancel.Text = "Đóng";
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.TabIndex = 1;
            // 
            // grpTitle
            // 
            this.grpTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpTitle.Size = new System.Drawing.Size(600, 108);
            this.grpTitle.TabStop = false;
            this.grpTitle.Text = "Tiêu đề";
            this.grpTitle.TabIndex = 1;
            this.grpTitle.Controls.Add(this.fldTitle);
            // 
            // fldTitle
            // 
            this.fldTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.fldTitle.ColumnCount = 2;
            this.fldTitle.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 110F));
            this.fldTitle.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.fldTitle.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.fldTitle.RowCount = 2;
            this.fldTitle.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldTitle.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldTitle.Size = new System.Drawing.Size(400, 78);
            this.fldTitle.TabIndex = 0;
            this.fldTitle.Controls.Add(this.lbl_txtTitle, 0, 0);
            this.fldTitle.Controls.Add(this.txtTitle, 1, 0);
            this.fldTitle.Controls.Add(this.lbl_numTitleSize, 0, 1);
            this.fldTitle.Controls.Add(this.numTitleSize, 1, 1);
            // 
            // lbl_txtTitle
            // 
            this.lbl_txtTitle.AutoSize = true;
            this.lbl_txtTitle.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_txtTitle.Size = new System.Drawing.Size(40, 15);
            this.lbl_txtTitle.Text = "Tiêu đề bản đồ *";
            this.lbl_txtTitle.TabIndex = 0;
            // 
            // txtTitle
            // 
            this.txtTitle.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTitle.Size = new System.Drawing.Size(100, 23);
            this.txtTitle.Text = "Bản đồ thích nghi vị trí trạm cứu hộ – KB01";
            this.txtTitle.TabIndex = 1;
            // 
            // lbl_numTitleSize
            // 
            this.lbl_numTitleSize.AutoSize = true;
            this.lbl_numTitleSize.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_numTitleSize.Size = new System.Drawing.Size(40, 15);
            this.lbl_numTitleSize.Text = "Cỡ chữ";
            this.lbl_numTitleSize.TabIndex = 2;
            // 
            // numTitleSize
            // 
            this.numTitleSize.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.numTitleSize.Maximum = new decimal(new int[] {72, 0, 0, 0});
            this.numTitleSize.Minimum = new decimal(new int[] {8, 0, 0, 0});
            this.numTitleSize.Size = new System.Drawing.Size(80, 23);
            this.numTitleSize.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numTitleSize.Value = new decimal(new int[] {18, 0, 0, 0});
            this.numTitleSize.TabIndex = 3;
            // 
            // grpPage
            // 
            this.grpPage.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpPage.Size = new System.Drawing.Size(600, 83);
            this.grpPage.TabStop = false;
            this.grpPage.Text = "Trang giấy";
            this.grpPage.TabIndex = 2;
            this.grpPage.Controls.Add(this.fldPage);
            // 
            // fldPage
            // 
            this.fldPage.Dock = System.Windows.Forms.DockStyle.Top;
            this.fldPage.ColumnCount = 4;
            this.fldPage.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 90F));
            this.fldPage.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.fldPage.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 70F));
            this.fldPage.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.fldPage.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.fldPage.RowCount = 1;
            this.fldPage.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 37F));
            this.fldPage.Size = new System.Drawing.Size(400, 53);
            this.fldPage.TabIndex = 0;
            this.fldPage.Controls.Add(this.lbl_cboPaperSize, 0, 0);
            this.fldPage.Controls.Add(this.cboPaperSize, 1, 0);
            this.fldPage.Controls.Add(this.lbl_rdoLandscapeFlow, 2, 0);
            this.fldPage.Controls.Add(this.rdoLandscapeFlow, 3, 0);
            // 
            // lbl_cboPaperSize
            // 
            this.lbl_cboPaperSize.AutoSize = true;
            this.lbl_cboPaperSize.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_cboPaperSize.Size = new System.Drawing.Size(40, 15);
            this.lbl_cboPaperSize.Text = "Khổ giấy";
            this.lbl_cboPaperSize.TabIndex = 0;
            // 
            // cboPaperSize
            // 
            this.cboPaperSize.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.cboPaperSize.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPaperSize.FormattingEnabled = true;
            this.cboPaperSize.Items.AddRange(new object[] {
            "A4",
            "A3",
            "A2"});
            this.cboPaperSize.SelectedIndex = 0;
            this.cboPaperSize.Size = new System.Drawing.Size(100, 23);
            this.cboPaperSize.TabIndex = 1;
            // 
            // lbl_rdoLandscapeFlow
            // 
            this.lbl_rdoLandscapeFlow.AutoSize = true;
            this.lbl_rdoLandscapeFlow.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_rdoLandscapeFlow.Size = new System.Drawing.Size(40, 15);
            this.lbl_rdoLandscapeFlow.Text = "Hướng";
            this.lbl_rdoLandscapeFlow.TabIndex = 2;
            // 
            // rdoLandscapeFlow
            // 
            this.rdoLandscapeFlow.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.rdoLandscapeFlow.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
            this.rdoLandscapeFlow.WrapContents = false;
            this.rdoLandscapeFlow.Size = new System.Drawing.Size(300, 29);
            this.rdoLandscapeFlow.TabIndex = 3;
            this.rdoLandscapeFlow.Controls.Add(this.rdoLandscape);
            this.rdoLandscapeFlow.Controls.Add(this.rdoPortrait);
            // 
            // rdoLandscape
            // 
            this.rdoLandscape.AutoSize = true;
            this.rdoLandscape.Size = new System.Drawing.Size(49, 19);
            this.rdoLandscape.Text = "Ngang";
            this.rdoLandscape.TabStop = true;
            this.rdoLandscape.Checked = true;
            this.rdoLandscape.UseVisualStyleBackColor = true;
            this.rdoLandscape.TabIndex = 0;
            // 
            // rdoPortrait
            // 
            this.rdoPortrait.AutoSize = true;
            this.rdoPortrait.Size = new System.Drawing.Size(40, 19);
            this.rdoPortrait.Text = "Dọc";
            this.rdoPortrait.UseVisualStyleBackColor = true;
            this.rdoPortrait.TabIndex = 1;
            // 
            // grpComponents
            // 
            this.grpComponents.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpComponents.Size = new System.Drawing.Size(600, 150);
            this.grpComponents.TabStop = false;
            this.grpComponents.Text = "Thành phần bản đồ";
            this.grpComponents.TabIndex = 3;
            this.grpComponents.Controls.Add(this.fldComponents);
            // 
            // fldComponents
            // 
            this.fldComponents.Dock = System.Windows.Forms.DockStyle.Top;
            this.fldComponents.ColumnCount = 2;
            this.fldComponents.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 130F));
            this.fldComponents.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.fldComponents.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.fldComponents.RowCount = 3;
            this.fldComponents.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.fldComponents.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 37F));
            this.fldComponents.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 37F));
            this.fldComponents.Size = new System.Drawing.Size(400, 120);
            this.fldComponents.TabIndex = 0;
            this.fldComponents.Controls.Add(this.chkLegend, 0, 0);
            this.fldComponents.SetColumnSpan(this.chkLegend, 2);
            this.fldComponents.Controls.Add(this.chkScaleBarFlow, 0, 1);
            this.fldComponents.SetColumnSpan(this.chkScaleBarFlow, 2);
            this.fldComponents.Controls.Add(this.chkNorthArrowFlow, 0, 2);
            this.fldComponents.SetColumnSpan(this.chkNorthArrowFlow, 2);
            // 
            // chkLegend
            // 
            this.chkLegend.AutoSize = true;
            this.chkLegend.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.chkLegend.Size = new System.Drawing.Size(133, 19);
            this.chkLegend.Text = "Chú giải (Legend)";
            this.chkLegend.Checked = true;
            this.chkLegend.UseVisualStyleBackColor = true;
            this.chkLegend.TabIndex = 0;
            // 
            // chkScaleBarFlow
            // 
            this.chkScaleBarFlow.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.chkScaleBarFlow.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
            this.chkScaleBarFlow.WrapContents = false;
            this.chkScaleBarFlow.Size = new System.Drawing.Size(300, 29);
            this.chkScaleBarFlow.TabIndex = 1;
            this.chkScaleBarFlow.Controls.Add(this.chkScaleBar);
            this.chkScaleBarFlow.Controls.Add(this.cboScale);
            // 
            // chkScaleBar
            // 
            this.chkScaleBar.AutoSize = true;
            this.chkScaleBar.Size = new System.Drawing.Size(168, 19);
            this.chkScaleBar.Text = "Thước tỷ lệ (ScaleBar)";
            this.chkScaleBar.Checked = true;
            this.chkScaleBar.UseVisualStyleBackColor = true;
            this.chkScaleBar.TabIndex = 0;
            // 
            // cboScale
            // 
            this.cboScale.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboScale.FormattingEnabled = true;
            this.cboScale.Items.AddRange(new object[] {
            "Đường chia khoảng",
            "Thanh đơn",
            "Số tỷ lệ 1:n"});
            this.cboScale.SelectedIndex = 0;
            this.cboScale.Size = new System.Drawing.Size(170, 23);
            this.cboScale.TabIndex = 1;
            // 
            // chkNorthArrowFlow
            // 
            this.chkNorthArrowFlow.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.chkNorthArrowFlow.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
            this.chkNorthArrowFlow.WrapContents = false;
            this.chkNorthArrowFlow.Size = new System.Drawing.Size(300, 29);
            this.chkNorthArrowFlow.TabIndex = 2;
            this.chkNorthArrowFlow.Controls.Add(this.chkNorthArrow);
            this.chkNorthArrowFlow.Controls.Add(this.cboNorthArrow);
            // 
            // chkNorthArrow
            // 
            this.chkNorthArrow.AutoSize = true;
            this.chkNorthArrow.Size = new System.Drawing.Size(182, 19);
            this.chkNorthArrow.Text = "Mũi tên Bắc (NorthArrow)";
            this.chkNorthArrow.Checked = true;
            this.chkNorthArrow.UseVisualStyleBackColor = true;
            this.chkNorthArrow.TabIndex = 0;
            // 
            // cboNorthArrow
            // 
            this.cboNorthArrow.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboNorthArrow.FormattingEnabled = true;
            this.cboNorthArrow.Items.AddRange(new object[] {
            "Kiểu 1",
            "Kiểu 2",
            "Kiểu 3"});
            this.cboNorthArrow.SelectedIndex = 0;
            this.cboNorthArrow.Size = new System.Drawing.Size(100, 23);
            this.cboNorthArrow.TabIndex = 1;
            // 
            // grpPreview
            // 
            this.grpPreview.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpPreview.Size = new System.Drawing.Size(600, 120);
            this.grpPreview.TabStop = false;
            this.grpPreview.Text = "Xem trước trang in";
            this.grpPreview.TabIndex = 4;
            this.grpPreview.Controls.Add(this.picPage);
            // 
            // picPage
            // 
            this.picPage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picPage.BackColor = System.Drawing.Color.FromArgb(245, 245, 240);
            this.picPage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picPage.Size = new System.Drawing.Size(600, 507);
            this.picPage.TabIndex = 0;
            this.picPage.Controls.Add(this.picPageLbl);
            // 
            // picPageLbl
            // 
            this.picPageLbl.AutoSize = false;
            this.picPageLbl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picPageLbl.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.picPageLbl.ForeColor = System.Drawing.Color.FromArgb(122, 122, 122);
            this.picPageLbl.Size = new System.Drawing.Size(600, 507);
            this.picPageLbl.Text = "Trang A4 ngang: tiêu đề · khung bản đồ · chú giải · thước tỷ lệ · mũi tên Bắc";
            this.picPageLbl.TabIndex = 0;
            // 
            // FrmPageSetup
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(600, 507);
            this.Controls.Add(this.grpPreview);
            this.Controls.Add(this.grpComponents);
            this.Controls.Add(this.grpPage);
            this.Controls.Add(this.grpTitle);
            this.Controls.Add(this.pnlBtn);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.AcceptButton = this.btnOk;
            this.CancelButton = this.btnCancel;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Name = "FrmPageSetup";
            this.Text = "Thiết lập trang in";
            this.pnlBtn.ResumeLayout(false);
            this.pnlBtn.PerformLayout();
            this.pnlBtnR.ResumeLayout(false);
            this.pnlBtnR.PerformLayout();
            this.grpTitle.ResumeLayout(false);
            this.grpTitle.PerformLayout();
            this.fldTitle.ResumeLayout(false);
            this.fldTitle.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numTitleSize)).EndInit();
            this.grpPage.ResumeLayout(false);
            this.grpPage.PerformLayout();
            this.fldPage.ResumeLayout(false);
            this.fldPage.PerformLayout();
            this.rdoLandscapeFlow.ResumeLayout(false);
            this.rdoLandscapeFlow.PerformLayout();
            this.grpComponents.ResumeLayout(false);
            this.grpComponents.PerformLayout();
            this.fldComponents.ResumeLayout(false);
            this.fldComponents.PerformLayout();
            this.chkScaleBarFlow.ResumeLayout(false);
            this.chkScaleBarFlow.PerformLayout();
            this.chkNorthArrowFlow.ResumeLayout(false);
            this.chkNorthArrowFlow.PerformLayout();
            this.grpPreview.ResumeLayout(false);
            this.grpPreview.PerformLayout();
            this.picPage.ResumeLayout(false);
            this.picPage.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlBtn;
        private System.Windows.Forms.FlowLayoutPanel pnlBtnR;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.GroupBox grpTitle;
        private System.Windows.Forms.TableLayoutPanel fldTitle;
        private System.Windows.Forms.Label lbl_txtTitle;
        private System.Windows.Forms.TextBox txtTitle;
        private System.Windows.Forms.Label lbl_numTitleSize;
        private System.Windows.Forms.NumericUpDown numTitleSize;
        private System.Windows.Forms.GroupBox grpPage;
        private System.Windows.Forms.TableLayoutPanel fldPage;
        private System.Windows.Forms.Label lbl_cboPaperSize;
        private System.Windows.Forms.ComboBox cboPaperSize;
        private System.Windows.Forms.Label lbl_rdoLandscapeFlow;
        private System.Windows.Forms.FlowLayoutPanel rdoLandscapeFlow;
        private System.Windows.Forms.RadioButton rdoLandscape;
        private System.Windows.Forms.RadioButton rdoPortrait;
        private System.Windows.Forms.GroupBox grpComponents;
        private System.Windows.Forms.TableLayoutPanel fldComponents;
        private System.Windows.Forms.CheckBox chkLegend;
        private System.Windows.Forms.FlowLayoutPanel chkScaleBarFlow;
        private System.Windows.Forms.CheckBox chkScaleBar;
        private System.Windows.Forms.ComboBox cboScale;
        private System.Windows.Forms.FlowLayoutPanel chkNorthArrowFlow;
        private System.Windows.Forms.CheckBox chkNorthArrow;
        private System.Windows.Forms.ComboBox cboNorthArrow;
        private System.Windows.Forms.GroupBox grpPreview;
        private System.Windows.Forms.Panel picPage;
        private System.Windows.Forms.Label picPageLbl;
    }
}
