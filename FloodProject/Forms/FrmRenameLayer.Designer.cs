namespace FloodProject.Forms
{
    partial class FrmRenameLayer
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
            this.fldName = new System.Windows.Forms.TableLayoutPanel();
            this.lbl_txtOldName = new System.Windows.Forms.Label();
            this.txtOldName = new System.Windows.Forms.TextBox();
            this.lbl_txtNewName = new System.Windows.Forms.Label();
            this.txtNewName = new System.Windows.Forms.TextBox();
            this.pnlBtn.SuspendLayout();
            this.pnlBtnR.SuspendLayout();
            this.fldName.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlBtn
            // 
            this.pnlBtn.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBtn.Size = new System.Drawing.Size(420, 46);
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
            this.btnOk.Text = "Đổi tên";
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
            // fldName
            // 
            this.fldName.Dock = System.Windows.Forms.DockStyle.Top;
            this.fldName.ColumnCount = 2;
            this.fldName.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 110F));
            this.fldName.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.fldName.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.fldName.RowCount = 2;
            this.fldName.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldName.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldName.Size = new System.Drawing.Size(400, 78);
            this.fldName.TabIndex = 1;
            this.fldName.Controls.Add(this.lbl_txtOldName, 0, 0);
            this.fldName.Controls.Add(this.txtOldName, 1, 0);
            this.fldName.Controls.Add(this.lbl_txtNewName, 0, 1);
            this.fldName.Controls.Add(this.txtNewName, 1, 1);
            // 
            // lbl_txtOldName
            // 
            this.lbl_txtOldName.AutoSize = true;
            this.lbl_txtOldName.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_txtOldName.Size = new System.Drawing.Size(40, 15);
            this.lbl_txtOldName.Text = "Tên hiện tại";
            this.lbl_txtOldName.TabIndex = 0;
            // 
            // txtOldName
            // 
            this.txtOldName.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtOldName.ReadOnly = true;
            this.txtOldName.Size = new System.Drawing.Size(100, 23);
            this.txtOldName.Text = "GiaoThong";
            this.txtOldName.TabIndex = 1;
            // 
            // lbl_txtNewName
            // 
            this.lbl_txtNewName.AutoSize = true;
            this.lbl_txtNewName.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_txtNewName.Size = new System.Drawing.Size(40, 15);
            this.lbl_txtNewName.Text = "Tên lớp mới *";
            this.lbl_txtNewName.TabIndex = 2;
            // 
            // txtNewName
            // 
            this.txtNewName.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtNewName.Size = new System.Drawing.Size(100, 23);
            this.txtNewName.Text = "Đường giao thông";
            this.txtNewName.TabIndex = 3;
            // 
            // FrmRenameLayer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(420, 124);
            this.Controls.Add(this.fldName);
            this.Controls.Add(this.pnlBtn);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.AcceptButton = this.btnOk;
            this.CancelButton = this.btnCancel;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Name = "FrmRenameLayer";
            this.Text = "Đổi tên lớp";
            this.pnlBtn.ResumeLayout(false);
            this.pnlBtn.PerformLayout();
            this.pnlBtnR.ResumeLayout(false);
            this.pnlBtnR.PerformLayout();
            this.fldName.ResumeLayout(false);
            this.fldName.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlBtn;
        private System.Windows.Forms.FlowLayoutPanel pnlBtnR;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.TableLayoutPanel fldName;
        private System.Windows.Forms.Label lbl_txtOldName;
        private System.Windows.Forms.TextBox txtOldName;
        private System.Windows.Forms.Label lbl_txtNewName;
        private System.Windows.Forms.TextBox txtNewName;
    }
}
