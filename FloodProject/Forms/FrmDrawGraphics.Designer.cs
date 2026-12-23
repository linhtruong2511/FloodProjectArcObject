namespace FloodProject.Forms
{
    partial class FrmDrawGraphics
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
            this.btnDeleteSelected = new System.Windows.Forms.Button();
            this.btnClearAll = new System.Windows.Forms.Button();
            this.pnlBtnR = new System.Windows.Forms.FlowLayoutPanel();
            this.btnClose = new System.Windows.Forms.Button();
            this.grpType = new System.Windows.Forms.GroupBox();
            this.fldType = new System.Windows.Forms.TableLayoutPanel();
            this.rdoPoint = new System.Windows.Forms.RadioButton();
            this.rdoLine = new System.Windows.Forms.RadioButton();
            this.rdoPolygon = new System.Windows.Forms.RadioButton();
            this.rdoRect = new System.Windows.Forms.RadioButton();
            this.rdoCircle = new System.Windows.Forms.RadioButton();
            this.grpStyle = new System.Windows.Forms.GroupBox();
            this.fldStyle = new System.Windows.Forms.TableLayoutPanel();
            this.lbl_btnColor = new System.Windows.Forms.Label();
            this.btnColor = new System.Windows.Forms.Button();
            this.lbl_numWidth = new System.Windows.Forms.Label();
            this.numWidth = new System.Windows.Forms.NumericUpDown();
            this.grpList = new System.Windows.Forms.GroupBox();
            this.lstGraphics = new System.Windows.Forms.ListBox();
            ((System.ComponentModel.ISupportInitialize)(this.numWidth)).BeginInit();
            this.pnlBtn.SuspendLayout();
            this.pnlBtnL.SuspendLayout();
            this.pnlBtnR.SuspendLayout();
            this.grpType.SuspendLayout();
            this.fldType.SuspendLayout();
            this.grpStyle.SuspendLayout();
            this.fldStyle.SuspendLayout();
            this.grpList.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlBtn
            // 
            this.pnlBtn.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBtn.Size = new System.Drawing.Size(330, 46);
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
            this.pnlBtnL.Size = new System.Drawing.Size(214, 27);
            this.pnlBtnL.TabIndex = 0;
            this.pnlBtnL.Controls.Add(this.btnDeleteSelected);
            this.pnlBtnL.Controls.Add(this.btnClearAll);
            // 
            // btnDeleteSelected
            // 
            this.btnDeleteSelected.Size = new System.Drawing.Size(100, 28);
            this.btnDeleteSelected.Text = "Xóa đã chọn";
            this.btnDeleteSelected.UseVisualStyleBackColor = true;
            this.btnDeleteSelected.TabIndex = 0;
            // 
            // btnClearAll
            // 
            this.btnClearAll.Size = new System.Drawing.Size(90, 28);
            this.btnClearAll.Text = "Xóa tất cả";
            this.btnClearAll.UseVisualStyleBackColor = true;
            this.btnClearAll.TabIndex = 1;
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
            // grpType
            // 
            this.grpType.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpType.Size = new System.Drawing.Size(330, 188);
            this.grpType.TabStop = false;
            this.grpType.Text = "Kiểu đồ họa";
            this.grpType.TabIndex = 1;
            this.grpType.Controls.Add(this.fldType);
            // 
            // fldType
            // 
            this.fldType.Dock = System.Windows.Forms.DockStyle.Top;
            this.fldType.ColumnCount = 2;
            this.fldType.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 130F));
            this.fldType.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.fldType.Padding = new System.Windows.Forms.Padding(10, 4, 10, 4);
            this.fldType.RowCount = 5;
            this.fldType.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.fldType.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.fldType.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.fldType.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.fldType.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.fldType.Size = new System.Drawing.Size(400, 158);
            this.fldType.TabIndex = 0;
            this.fldType.Controls.Add(this.rdoPoint, 0, 0);
            this.fldType.SetColumnSpan(this.rdoPoint, 2);
            this.fldType.Controls.Add(this.rdoLine, 0, 1);
            this.fldType.SetColumnSpan(this.rdoLine, 2);
            this.fldType.Controls.Add(this.rdoPolygon, 0, 2);
            this.fldType.SetColumnSpan(this.rdoPolygon, 2);
            this.fldType.Controls.Add(this.rdoRect, 0, 3);
            this.fldType.SetColumnSpan(this.rdoRect, 2);
            this.fldType.Controls.Add(this.rdoCircle, 0, 4);
            this.fldType.SetColumnSpan(this.rdoCircle, 2);
            // 
            // rdoPoint
            // 
            this.rdoPoint.AutoSize = true;
            this.rdoPoint.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.rdoPoint.Size = new System.Drawing.Size(42, 19);
            this.rdoPoint.Text = "Điểm";
            this.rdoPoint.UseVisualStyleBackColor = true;
            this.rdoPoint.TabIndex = 0;
            // 
            // rdoLine
            // 
            this.rdoLine.AutoSize = true;
            this.rdoLine.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.rdoLine.Size = new System.Drawing.Size(49, 19);
            this.rdoLine.Text = "Đường";
            this.rdoLine.UseVisualStyleBackColor = true;
            this.rdoLine.TabIndex = 1;
            // 
            // rdoPolygon
            // 
            this.rdoPolygon.AutoSize = true;
            this.rdoPolygon.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.rdoPolygon.Size = new System.Drawing.Size(112, 19);
            this.rdoPolygon.Text = "Vùng (đa giác)";
            this.rdoPolygon.TabStop = true;
            this.rdoPolygon.Checked = true;
            this.rdoPolygon.UseVisualStyleBackColor = true;
            this.rdoPolygon.TabIndex = 2;
            // 
            // rdoRect
            // 
            this.rdoRect.AutoSize = true;
            this.rdoRect.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.rdoRect.Size = new System.Drawing.Size(105, 19);
            this.rdoRect.Text = "Hình chữ nhật";
            this.rdoRect.UseVisualStyleBackColor = true;
            this.rdoRect.TabIndex = 3;
            // 
            // rdoCircle
            // 
            this.rdoCircle.AutoSize = true;
            this.rdoCircle.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.rdoCircle.Size = new System.Drawing.Size(77, 19);
            this.rdoCircle.Text = "Hình tròn";
            this.rdoCircle.UseVisualStyleBackColor = true;
            this.rdoCircle.TabIndex = 4;
            // 
            // grpStyle
            // 
            this.grpStyle.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpStyle.Size = new System.Drawing.Size(330, 113);
            this.grpStyle.TabStop = false;
            this.grpStyle.Text = "Hiển thị";
            this.grpStyle.TabIndex = 2;
            this.grpStyle.Controls.Add(this.fldStyle);
            // 
            // fldStyle
            // 
            this.fldStyle.Dock = System.Windows.Forms.DockStyle.Top;
            this.fldStyle.ColumnCount = 2;
            this.fldStyle.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 90F));
            this.fldStyle.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.fldStyle.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.fldStyle.RowCount = 2;
            this.fldStyle.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.fldStyle.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldStyle.Size = new System.Drawing.Size(400, 83);
            this.fldStyle.TabIndex = 0;
            this.fldStyle.Controls.Add(this.lbl_btnColor, 0, 0);
            this.fldStyle.Controls.Add(this.btnColor, 1, 0);
            this.fldStyle.Controls.Add(this.lbl_numWidth, 0, 1);
            this.fldStyle.Controls.Add(this.numWidth, 1, 1);
            // 
            // lbl_btnColor
            // 
            this.lbl_btnColor.AutoSize = true;
            this.lbl_btnColor.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_btnColor.Size = new System.Drawing.Size(40, 15);
            this.lbl_btnColor.Text = "Màu";
            this.lbl_btnColor.TabIndex = 0;
            // 
            // btnColor
            // 
            this.btnColor.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.btnColor.Size = new System.Drawing.Size(60, 28);
            this.btnColor.Text = "";
            this.btnColor.BackColor = System.Drawing.Color.FromArgb(229, 57, 53);
            this.btnColor.UseVisualStyleBackColor = false;
            this.btnColor.TabIndex = 1;
            // 
            // lbl_numWidth
            // 
            this.lbl_numWidth.AutoSize = true;
            this.lbl_numWidth.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_numWidth.Size = new System.Drawing.Size(40, 15);
            this.lbl_numWidth.Text = "Độ rộng nét";
            this.lbl_numWidth.TabIndex = 2;
            // 
            // numWidth
            // 
            this.numWidth.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.numWidth.Maximum = new decimal(new int[] {20, 0, 0, 0});
            this.numWidth.Minimum = new decimal(new int[] {1, 0, 0, 0});
            this.numWidth.Size = new System.Drawing.Size(70, 23);
            this.numWidth.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numWidth.Value = new decimal(new int[] {2, 0, 0, 0});
            this.numWidth.TabIndex = 3;
            // 
            // grpList
            // 
            this.grpList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpList.Size = new System.Drawing.Size(330, 480);
            this.grpList.TabStop = false;
            this.grpList.Text = "Đồ họa đã vẽ";
            this.grpList.TabIndex = 3;
            this.grpList.Controls.Add(this.lstGraphics);
            // 
            // lstGraphics
            // 
            this.lstGraphics.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstGraphics.FormattingEnabled = true;
            this.lstGraphics.Items.AddRange(new object[] {
            "1. Vùng – 4 đỉnh",
            "2. Tròn – bán kính 500 m",
            "3. Điểm"});
            this.lstGraphics.Size = new System.Drawing.Size(330, 480);
            this.lstGraphics.TabIndex = 0;
            // 
            // FrmDrawGraphics
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(330, 480);
            this.Controls.Add(this.grpList);
            this.Controls.Add(this.grpStyle);
            this.Controls.Add(this.grpType);
            this.Controls.Add(this.pnlBtn);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Name = "FrmDrawGraphics";
            this.Text = "Vẽ đồ họa tạm thời";
            this.pnlBtn.ResumeLayout(false);
            this.pnlBtn.PerformLayout();
            this.pnlBtnL.ResumeLayout(false);
            this.pnlBtnL.PerformLayout();
            this.pnlBtnR.ResumeLayout(false);
            this.pnlBtnR.PerformLayout();
            this.grpType.ResumeLayout(false);
            this.grpType.PerformLayout();
            this.fldType.ResumeLayout(false);
            this.fldType.PerformLayout();
            this.grpStyle.ResumeLayout(false);
            this.grpStyle.PerformLayout();
            this.fldStyle.ResumeLayout(false);
            this.fldStyle.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numWidth)).EndInit();
            this.grpList.ResumeLayout(false);
            this.grpList.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlBtn;
        private System.Windows.Forms.FlowLayoutPanel pnlBtnL;
        private System.Windows.Forms.Button btnDeleteSelected;
        private System.Windows.Forms.Button btnClearAll;
        private System.Windows.Forms.FlowLayoutPanel pnlBtnR;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.GroupBox grpType;
        private System.Windows.Forms.TableLayoutPanel fldType;
        private System.Windows.Forms.RadioButton rdoPoint;
        private System.Windows.Forms.RadioButton rdoLine;
        private System.Windows.Forms.RadioButton rdoPolygon;
        private System.Windows.Forms.RadioButton rdoRect;
        private System.Windows.Forms.RadioButton rdoCircle;
        private System.Windows.Forms.GroupBox grpStyle;
        private System.Windows.Forms.TableLayoutPanel fldStyle;
        private System.Windows.Forms.Label lbl_btnColor;
        private System.Windows.Forms.Button btnColor;
        private System.Windows.Forms.Label lbl_numWidth;
        private System.Windows.Forms.NumericUpDown numWidth;
        private System.Windows.Forms.GroupBox grpList;
        private System.Windows.Forms.ListBox lstGraphics;
    }
}
