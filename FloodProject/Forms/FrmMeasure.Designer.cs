namespace FloodProject.Forms
{
    partial class FrmMeasure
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
            this.btnClose = new System.Windows.Forms.Button();
            this.pnlBtnL = new System.Windows.Forms.FlowLayoutPanel();
            this.btnDelete = new System.Windows.Forms.Button();
            this.lblGuide = new System.Windows.Forms.Label();
            this.grpTools = new System.Windows.Forms.GroupBox();
            this.fldTools = new System.Windows.Forms.TableLayoutPanel();
            this.rdoDistance = new System.Windows.Forms.RadioButton();
            this.rdoArea = new System.Windows.Forms.RadioButton();
            this.grpUnit = new System.Windows.Forms.GroupBox();
            this.fldUnit = new System.Windows.Forms.TableLayoutPanel();
            this.lbl_cboLengthUnit = new System.Windows.Forms.Label();
            this.cboLengthUnit = new System.Windows.Forms.ComboBox();
            this.lbl_cboAreaUnit = new System.Windows.Forms.Label();
            this.cboAreaUnit = new System.Windows.Forms.ComboBox();
            this.grpResult = new System.Windows.Forms.GroupBox();
            this.fldResult = new System.Windows.Forms.TableLayoutPanel();
            this.lbl_txtLastSegment = new System.Windows.Forms.Label();
            this.txtLastSegment = new System.Windows.Forms.TextBox();
            this.lbl_txtTotalLength = new System.Windows.Forms.Label();
            this.txtTotalLength = new System.Windows.Forms.TextBox();
            this.lbl_txtArea = new System.Windows.Forms.Label();
            this.txtArea = new System.Windows.Forms.TextBox();
            this.pnlBtn.SuspendLayout();
            this.pnlBtnR.SuspendLayout();
            this.pnlBtnL.SuspendLayout();
            this.grpTools.SuspendLayout();
            this.fldTools.SuspendLayout();
            this.grpUnit.SuspendLayout();
            this.fldUnit.SuspendLayout();
            this.grpResult.SuspendLayout();
            this.fldResult.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlBtn
            // 
            this.pnlBtn.Controls.Add(this.pnlBtnR);
            this.pnlBtn.Controls.Add(this.pnlBtnL);
            this.pnlBtn.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBtn.Location = new System.Drawing.Point(0, 424);
            this.pnlBtn.Name = "pnlBtn";
            this.pnlBtn.Size = new System.Drawing.Size(360, 46);
            this.pnlBtn.TabIndex = 0;
            // 
            // pnlBtnR
            // 
            this.pnlBtnR.Controls.Add(this.btnClose);
            this.pnlBtnR.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBtnR.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.pnlBtnR.Location = new System.Drawing.Point(118, 0);
            this.pnlBtnR.Name = "pnlBtnR";
            this.pnlBtnR.Padding = new System.Windows.Forms.Padding(0, 8, 8, 0);
            this.pnlBtnR.Size = new System.Drawing.Size(242, 46);
            this.pnlBtnR.TabIndex = 1;
            this.pnlBtnR.WrapContents = false;
            // 
            // btnClose
            // 
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.Location = new System.Drawing.Point(143, 11);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(88, 28);
            this.btnClose.TabIndex = 0;
            this.btnClose.Text = "Đóng";
            this.btnClose.UseVisualStyleBackColor = true;
            // 
            // pnlBtnL
            // 
            this.pnlBtnL.Controls.Add(this.btnDelete);
            this.pnlBtnL.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlBtnL.Location = new System.Drawing.Point(0, 0);
            this.pnlBtnL.Name = "pnlBtnL";
            this.pnlBtnL.Padding = new System.Windows.Forms.Padding(8, 8, 0, 0);
            this.pnlBtnL.Size = new System.Drawing.Size(118, 46);
            this.pnlBtnL.TabIndex = 0;
            this.pnlBtnL.WrapContents = false;
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(11, 11);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(100, 28);
            this.btnDelete.TabIndex = 0;
            this.btnDelete.Text = "Xóa kết quả";
            this.btnDelete.UseVisualStyleBackColor = true;
            // 
            // lblGuide
            // 
            this.lblGuide.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblGuide.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(102)))), ((int)(((byte)(102)))), ((int)(((byte)(102)))));
            this.lblGuide.Location = new System.Drawing.Point(0, 0);
            this.lblGuide.Margin = new System.Windows.Forms.Padding(10, 4, 0, 0);
            this.lblGuide.Name = "lblGuide";
            this.lblGuide.Size = new System.Drawing.Size(360, 26);
            this.lblGuide.TabIndex = 1;
            this.lblGuide.Text = "Nhấp các điểm trên bản đồ; nhấp đúp để kết thúc.";
            // 
            // grpTools
            // 
            this.grpTools.Controls.Add(this.fldTools);
            this.grpTools.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpTools.Location = new System.Drawing.Point(0, 26);
            this.grpTools.Name = "grpTools";
            this.grpTools.Size = new System.Drawing.Size(360, 98);
            this.grpTools.TabIndex = 2;
            this.grpTools.TabStop = false;
            this.grpTools.Text = "Công cụ đo";
            // 
            // fldTools
            // 
            this.fldTools.ColumnCount = 2;
            this.fldTools.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 130F));
            this.fldTools.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.fldTools.Controls.Add(this.rdoDistance, 0, 0);
            this.fldTools.Controls.Add(this.rdoArea, 0, 1);
            this.fldTools.Dock = System.Windows.Forms.DockStyle.Top;
            this.fldTools.Location = new System.Drawing.Point(3, 19);
            this.fldTools.Name = "fldTools";
            this.fldTools.Padding = new System.Windows.Forms.Padding(10, 4, 10, 4);
            this.fldTools.RowCount = 2;
            this.fldTools.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.fldTools.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.fldTools.Size = new System.Drawing.Size(354, 68);
            this.fldTools.TabIndex = 0;
            // 
            // rdoDistance
            // 
            this.rdoDistance.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.rdoDistance.AutoSize = true;
            this.rdoDistance.Checked = true;
            this.fldTools.SetColumnSpan(this.rdoDistance, 2);
            this.rdoDistance.Location = new System.Drawing.Point(13, 9);
            this.rdoDistance.Name = "rdoDistance";
            this.rdoDistance.Size = new System.Drawing.Size(203, 19);
            this.rdoDistance.TabIndex = 0;
            this.rdoDistance.TabStop = true;
            this.rdoDistance.Text = "Đo khoảng cách / chiều dài tuyến";
            this.rdoDistance.UseVisualStyleBackColor = true;
            // 
            // rdoArea
            // 
            this.rdoArea.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.rdoArea.AutoSize = true;
            this.fldTools.SetColumnSpan(this.rdoArea, 2);
            this.rdoArea.Location = new System.Drawing.Point(13, 39);
            this.rdoArea.Name = "rdoArea";
            this.rdoArea.Size = new System.Drawing.Size(89, 19);
            this.rdoArea.TabIndex = 1;
            this.rdoArea.Text = "Đo diện tích";
            this.rdoArea.UseVisualStyleBackColor = true;
            // 
            // grpUnit
            // 
            this.grpUnit.Controls.Add(this.fldUnit);
            this.grpUnit.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpUnit.Location = new System.Drawing.Point(0, 124);
            this.grpUnit.Name = "grpUnit";
            this.grpUnit.Size = new System.Drawing.Size(360, 108);
            this.grpUnit.TabIndex = 3;
            this.grpUnit.TabStop = false;
            this.grpUnit.Text = "Đơn vị";
            // 
            // fldUnit
            // 
            this.fldUnit.ColumnCount = 2;
            this.fldUnit.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 90F));
            this.fldUnit.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.fldUnit.Controls.Add(this.lbl_cboLengthUnit, 0, 0);
            this.fldUnit.Controls.Add(this.cboLengthUnit, 1, 0);
            this.fldUnit.Controls.Add(this.lbl_cboAreaUnit, 0, 1);
            this.fldUnit.Controls.Add(this.cboAreaUnit, 1, 1);
            this.fldUnit.Dock = System.Windows.Forms.DockStyle.Top;
            this.fldUnit.Location = new System.Drawing.Point(3, 19);
            this.fldUnit.Name = "fldUnit";
            this.fldUnit.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.fldUnit.RowCount = 2;
            this.fldUnit.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldUnit.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldUnit.Size = new System.Drawing.Size(354, 78);
            this.fldUnit.TabIndex = 0;
            // 
            // lbl_cboLengthUnit
            // 
            this.lbl_cboLengthUnit.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_cboLengthUnit.AutoSize = true;
            this.lbl_cboLengthUnit.Location = new System.Drawing.Point(13, 16);
            this.lbl_cboLengthUnit.Name = "lbl_cboLengthUnit";
            this.lbl_cboLengthUnit.Size = new System.Drawing.Size(65, 15);
            this.lbl_cboLengthUnit.TabIndex = 0;
            this.lbl_cboLengthUnit.Text = "Chiều dài *";
            // 
            // cboLengthUnit
            // 
            this.cboLengthUnit.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.cboLengthUnit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLengthUnit.FormattingEnabled = true;
            this.cboLengthUnit.Items.AddRange(new object[] {
            "m",
            "km"});
            this.cboLengthUnit.Location = new System.Drawing.Point(103, 13);
            this.cboLengthUnit.Name = "cboLengthUnit";
            this.cboLengthUnit.Size = new System.Drawing.Size(100, 23);
            this.cboLengthUnit.TabIndex = 1;
            // 
            // lbl_cboAreaUnit
            // 
            this.lbl_cboAreaUnit.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_cboAreaUnit.AutoSize = true;
            this.lbl_cboAreaUnit.Location = new System.Drawing.Point(13, 47);
            this.lbl_cboAreaUnit.Name = "lbl_cboAreaUnit";
            this.lbl_cboAreaUnit.Size = new System.Drawing.Size(62, 15);
            this.lbl_cboAreaUnit.TabIndex = 2;
            this.lbl_cboAreaUnit.Text = "Diện tích *";
            // 
            // cboAreaUnit
            // 
            this.cboAreaUnit.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.cboAreaUnit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboAreaUnit.FormattingEnabled = true;
            this.cboAreaUnit.Items.AddRange(new object[] {
            "m²",
            "ha"});
            this.cboAreaUnit.Location = new System.Drawing.Point(103, 44);
            this.cboAreaUnit.Name = "cboAreaUnit";
            this.cboAreaUnit.Size = new System.Drawing.Size(100, 23);
            this.cboAreaUnit.TabIndex = 3;
            // 
            // grpResult
            // 
            this.grpResult.Controls.Add(this.fldResult);
            this.grpResult.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpResult.Location = new System.Drawing.Point(0, 232);
            this.grpResult.Name = "grpResult";
            this.grpResult.Size = new System.Drawing.Size(360, 139);
            this.grpResult.TabIndex = 4;
            this.grpResult.TabStop = false;
            this.grpResult.Text = "Kết quả";
            // 
            // fldResult
            // 
            this.fldResult.ColumnCount = 2;
            this.fldResult.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.fldResult.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.fldResult.Controls.Add(this.lbl_txtLastSegment, 0, 0);
            this.fldResult.Controls.Add(this.txtLastSegment, 1, 0);
            this.fldResult.Controls.Add(this.lbl_txtTotalLength, 0, 1);
            this.fldResult.Controls.Add(this.txtTotalLength, 1, 1);
            this.fldResult.Controls.Add(this.lbl_txtArea, 0, 2);
            this.fldResult.Controls.Add(this.txtArea, 1, 2);
            this.fldResult.Dock = System.Windows.Forms.DockStyle.Top;
            this.fldResult.Location = new System.Drawing.Point(3, 19);
            this.fldResult.Name = "fldResult";
            this.fldResult.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.fldResult.RowCount = 3;
            this.fldResult.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldResult.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldResult.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldResult.Size = new System.Drawing.Size(354, 109);
            this.fldResult.TabIndex = 0;
            // 
            // lbl_txtLastSegment
            // 
            this.lbl_txtLastSegment.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_txtLastSegment.AutoSize = true;
            this.lbl_txtLastSegment.Location = new System.Drawing.Point(13, 16);
            this.lbl_txtLastSegment.Name = "lbl_txtLastSegment";
            this.lbl_txtLastSegment.Size = new System.Drawing.Size(61, 15);
            this.lbl_txtLastSegment.TabIndex = 0;
            this.lbl_txtLastSegment.Text = "Đoạn cuối";
            // 
            // txtLastSegment
            // 
            this.txtLastSegment.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtLastSegment.Location = new System.Drawing.Point(113, 12);
            this.txtLastSegment.Name = "txtLastSegment";
            this.txtLastSegment.ReadOnly = true;
            this.txtLastSegment.Size = new System.Drawing.Size(228, 23);
            this.txtLastSegment.TabIndex = 1;
            this.txtLastSegment.Text = "0,15 km";
            // 
            // lbl_txtTotalLength
            // 
            this.lbl_txtTotalLength.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_txtTotalLength.AutoSize = true;
            this.lbl_txtTotalLength.Location = new System.Drawing.Point(13, 47);
            this.lbl_txtTotalLength.Name = "lbl_txtTotalLength";
            this.lbl_txtTotalLength.Size = new System.Drawing.Size(86, 15);
            this.lbl_txtTotalLength.TabIndex = 2;
            this.lbl_txtTotalLength.Text = "Tổng chiều dài";
            // 
            // txtTotalLength
            // 
            this.txtTotalLength.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTotalLength.Location = new System.Drawing.Point(113, 43);
            this.txtTotalLength.Name = "txtTotalLength";
            this.txtTotalLength.ReadOnly = true;
            this.txtTotalLength.Size = new System.Drawing.Size(228, 23);
            this.txtTotalLength.TabIndex = 3;
            this.txtTotalLength.Text = "1,28 km";
            // 
            // lbl_txtArea
            // 
            this.lbl_txtArea.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_txtArea.AutoSize = true;
            this.lbl_txtArea.Location = new System.Drawing.Point(13, 78);
            this.lbl_txtArea.Name = "lbl_txtArea";
            this.lbl_txtArea.Size = new System.Drawing.Size(54, 15);
            this.lbl_txtArea.TabIndex = 4;
            this.lbl_txtArea.Text = "Diện tích";
            // 
            // txtArea
            // 
            this.txtArea.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtArea.Location = new System.Drawing.Point(113, 74);
            this.txtArea.Name = "txtArea";
            this.txtArea.ReadOnly = true;
            this.txtArea.Size = new System.Drawing.Size(228, 23);
            this.txtArea.TabIndex = 5;
            this.txtArea.Text = "12,48 ha";
            // 
            // FrmMeasure
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(360, 470);
            this.Controls.Add(this.grpResult);
            this.Controls.Add(this.grpUnit);
            this.Controls.Add(this.grpTools);
            this.Controls.Add(this.lblGuide);
            this.Controls.Add(this.pnlBtn);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
            this.Name = "FrmMeasure";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Đo khoảng cách và diện tích";
            this.pnlBtn.ResumeLayout(false);
            this.pnlBtnR.ResumeLayout(false);
            this.pnlBtnL.ResumeLayout(false);
            this.grpTools.ResumeLayout(false);
            this.fldTools.ResumeLayout(false);
            this.fldTools.PerformLayout();
            this.grpUnit.ResumeLayout(false);
            this.fldUnit.ResumeLayout(false);
            this.fldUnit.PerformLayout();
            this.grpResult.ResumeLayout(false);
            this.fldResult.ResumeLayout(false);
            this.fldResult.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlBtn;
        private System.Windows.Forms.FlowLayoutPanel pnlBtnL;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.FlowLayoutPanel pnlBtnR;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label lblGuide;
        private System.Windows.Forms.GroupBox grpTools;
        private System.Windows.Forms.TableLayoutPanel fldTools;
        private System.Windows.Forms.RadioButton rdoDistance;
        private System.Windows.Forms.RadioButton rdoArea;
        private System.Windows.Forms.GroupBox grpUnit;
        private System.Windows.Forms.TableLayoutPanel fldUnit;
        private System.Windows.Forms.Label lbl_cboLengthUnit;
        private System.Windows.Forms.ComboBox cboLengthUnit;
        private System.Windows.Forms.Label lbl_cboAreaUnit;
        private System.Windows.Forms.ComboBox cboAreaUnit;
        private System.Windows.Forms.GroupBox grpResult;
        private System.Windows.Forms.TableLayoutPanel fldResult;
        private System.Windows.Forms.Label lbl_txtLastSegment;
        private System.Windows.Forms.TextBox txtLastSegment;
        private System.Windows.Forms.Label lbl_txtTotalLength;
        private System.Windows.Forms.TextBox txtTotalLength;
        private System.Windows.Forms.Label lbl_txtArea;
        private System.Windows.Forms.TextBox txtArea;
    }
}
