namespace FloodProject.Forms
{
    partial class FrmScaleVisibility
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
            this.grpScale = new System.Windows.Forms.GroupBox();
            this.fldScale = new System.Windows.Forms.TableLayoutPanel();
            this.rdoAllScales = new System.Windows.Forms.RadioButton();
            this.rdoRange = new System.Windows.Forms.RadioButton();
            this.lbl_numMin = new System.Windows.Forms.Label();
            this.numMin = new System.Windows.Forms.NumericUpDown();
            this.lbl_numMax = new System.Windows.Forms.Label();
            this.numMax = new System.Windows.Forms.NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)(this.numMin)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMax)).BeginInit();
            this.pnlBtn.SuspendLayout();
            this.pnlBtnR.SuspendLayout();
            this.grpScale.SuspendLayout();
            this.fldScale.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlBtn
            // 
            this.pnlBtn.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBtn.Size = new System.Drawing.Size(460, 46);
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
            this.btnOk.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnOk.UseVisualStyleBackColor = true;
            this.btnOk.TabIndex = 0;
            // 
            // btnCancel
            // 
            this.btnCancel.Size = new System.Drawing.Size(88, 28);
            this.btnCancel.Text = "Hủy";
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.TabIndex = 1;
            // 
            // grpScale
            // 
            this.grpScale.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpScale.Size = new System.Drawing.Size(460, 168);
            this.grpScale.TabStop = false;
            this.grpScale.Text = "Phạm vi tỷ lệ hiển thị";
            this.grpScale.TabIndex = 1;
            this.grpScale.Controls.Add(this.fldScale);
            // 
            // fldScale
            // 
            this.fldScale.Dock = System.Windows.Forms.DockStyle.Top;
            this.fldScale.ColumnCount = 2;
            this.fldScale.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 170F));
            this.fldScale.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.fldScale.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.fldScale.RowCount = 4;
            this.fldScale.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.fldScale.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.fldScale.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldScale.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldScale.Size = new System.Drawing.Size(400, 138);
            this.fldScale.TabIndex = 0;
            this.fldScale.Controls.Add(this.rdoAllScales, 0, 0);
            this.fldScale.SetColumnSpan(this.rdoAllScales, 2);
            this.fldScale.Controls.Add(this.rdoRange, 0, 1);
            this.fldScale.SetColumnSpan(this.rdoRange, 2);
            this.fldScale.Controls.Add(this.lbl_numMin, 0, 2);
            this.fldScale.Controls.Add(this.numMin, 1, 2);
            this.fldScale.Controls.Add(this.lbl_numMax, 0, 3);
            this.fldScale.Controls.Add(this.numMax, 1, 3);
            // 
            // rdoAllScales
            // 
            this.rdoAllScales.AutoSize = true;
            this.rdoAllScales.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.rdoAllScales.Size = new System.Drawing.Size(154, 19);
            this.rdoAllScales.Text = "Hiển thị ở mọi tỷ lệ";
            this.rdoAllScales.UseVisualStyleBackColor = true;
            this.rdoAllScales.TabIndex = 0;
            // 
            // rdoRange
            // 
            this.rdoRange.AutoSize = true;
            this.rdoRange.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.rdoRange.Size = new System.Drawing.Size(231, 19);
            this.rdoRange.Text = "Chỉ hiển thị trong khoảng tỷ lệ";
            this.rdoRange.TabStop = true;
            this.rdoRange.Checked = true;
            this.rdoRange.UseVisualStyleBackColor = true;
            this.rdoRange.TabIndex = 1;
            // 
            // lbl_numMin
            // 
            this.lbl_numMin.AutoSize = true;
            this.lbl_numMin.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_numMin.Size = new System.Drawing.Size(40, 15);
            this.lbl_numMin.Text = "Tối thiểu (xa nhất)  1 :";
            this.lbl_numMin.TabIndex = 2;
            // 
            // numMin
            // 
            this.numMin.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.numMin.Maximum = new decimal(new int[] {100000000, 0, 0, 0});
            this.numMin.Minimum = new decimal(new int[] {1, 0, 0, 0});
            this.numMin.Size = new System.Drawing.Size(140, 23);
            this.numMin.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numMin.Value = new decimal(new int[] {100000, 0, 0, 0});
            this.numMin.TabIndex = 3;
            // 
            // lbl_numMax
            // 
            this.lbl_numMax.AutoSize = true;
            this.lbl_numMax.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_numMax.Size = new System.Drawing.Size(40, 15);
            this.lbl_numMax.Text = "Tối đa (gần nhất)  1 :";
            this.lbl_numMax.TabIndex = 4;
            // 
            // numMax
            // 
            this.numMax.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.numMax.Maximum = new decimal(new int[] {100000000, 0, 0, 0});
            this.numMax.Minimum = new decimal(new int[] {1, 0, 0, 0});
            this.numMax.Size = new System.Drawing.Size(140, 23);
            this.numMax.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numMax.Value = new decimal(new int[] {5000, 0, 0, 0});
            this.numMax.TabIndex = 5;
            // 
            // FrmScaleVisibility
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(460, 214);
            this.Controls.Add(this.grpScale);
            this.Controls.Add(this.pnlBtn);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.AcceptButton = this.btnOk;
            this.CancelButton = this.btnCancel;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Name = "FrmScaleVisibility";
            this.Text = "Tỷ lệ hiển thị của lớp";
            this.pnlBtn.ResumeLayout(false);
            this.pnlBtn.PerformLayout();
            this.pnlBtnR.ResumeLayout(false);
            this.pnlBtnR.PerformLayout();
            this.grpScale.ResumeLayout(false);
            this.grpScale.PerformLayout();
            this.fldScale.ResumeLayout(false);
            this.fldScale.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numMin)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMax)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlBtn;
        private System.Windows.Forms.FlowLayoutPanel pnlBtnR;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.GroupBox grpScale;
        private System.Windows.Forms.TableLayoutPanel fldScale;
        private System.Windows.Forms.RadioButton rdoAllScales;
        private System.Windows.Forms.RadioButton rdoRange;
        private System.Windows.Forms.Label lbl_numMin;
        private System.Windows.Forms.NumericUpDown numMin;
        private System.Windows.Forms.Label lbl_numMax;
        private System.Windows.Forms.NumericUpDown numMax;
    }
}
