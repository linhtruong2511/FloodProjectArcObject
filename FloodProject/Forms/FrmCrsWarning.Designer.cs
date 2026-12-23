namespace FloodProject.Forms
{
    partial class FrmCrsWarning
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
            this.lblWarning = new System.Windows.Forms.Label();
            this.pnlList = new System.Windows.Forms.Panel();
            this.lvMismatch = new System.Windows.Forms.ListView();
            this.lvMismatch_Layer = new System.Windows.Forms.ColumnHeader();
            this.lvMismatch_LayerCrs = new System.Windows.Forms.ColumnHeader();
            this.lvMismatch_MapCrs = new System.Windows.Forms.ColumnHeader();
            this.pnlEmpty = new System.Windows.Forms.Panel();
            this.chkDontRemind = new System.Windows.Forms.CheckBox();
            this.pnlBtn.SuspendLayout();
            this.pnlBtnR.SuspendLayout();
            this.pnlList.SuspendLayout();
            this.pnlEmpty.SuspendLayout();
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
            this.pnlBtnR.Controls.Add(this.btnOk);
            // 
            // btnOk
            // 
            this.btnOk.Size = new System.Drawing.Size(88, 28);
            this.btnOk.Text = "Đã hiểu";
            this.btnOk.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnOk.UseVisualStyleBackColor = true;
            this.btnOk.TabIndex = 0;
            // 
            // lblWarning
            // 
            this.lblWarning.AutoSize = false;
            this.lblWarning.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblWarning.ForeColor = System.Drawing.Color.FromArgb(178, 106, 0);
            this.lblWarning.Size = new System.Drawing.Size(600, 48);
            this.lblWarning.Text = "⚠ Các lớp sau khác hệ tọa độ với bản đồ hiện tại. Lớp vẫn được thêm vào bản đồ, nhưng cần chiếu lại về hệ tọa độ phẳng trước khi phân tích raster.";
            this.lblWarning.TabIndex = 1;
            // 
            // pnlList
            // 
            this.pnlList.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlList.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.pnlList.Size = new System.Drawing.Size(600, 140);
            this.pnlList.TabIndex = 2;
            this.pnlList.Controls.Add(this.lvMismatch);
            // 
            // lvMismatch
            // 
            this.lvMismatch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvMismatch.CheckBoxes = false;
            this.lvMismatch.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.lvMismatch_Layer,
            this.lvMismatch_LayerCrs,
            this.lvMismatch_MapCrs});
            this.lvMismatch.FullRowSelect = true;
            this.lvMismatch.GridLines = true;
            this.lvMismatch.HideSelection = false;
            this.lvMismatch.Size = new System.Drawing.Size(600, 266);
            this.lvMismatch.UseCompatibleStateImageBehavior = false;
            this.lvMismatch.View = System.Windows.Forms.View.Details;
            this.lvMismatch.TabIndex = 0;
            // 
            // lvMismatch_Layer
            // 
            this.lvMismatch_Layer.Text = "Lớp";
            this.lvMismatch_Layer.Width = 150;
            // 
            // lvMismatch_LayerCrs
            // 
            this.lvMismatch_LayerCrs.Text = "Hệ tọa độ của lớp";
            this.lvMismatch_LayerCrs.Width = 220;
            // 
            // lvMismatch_MapCrs
            // 
            this.lvMismatch_MapCrs.Text = "Hệ tọa độ bản đồ";
            this.lvMismatch_MapCrs.Width = 220;
            // 
            // pnlEmpty
            // 
            this.pnlEmpty.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlEmpty.Padding = new System.Windows.Forms.Padding(10, 4, 10, 0);
            this.pnlEmpty.Size = new System.Drawing.Size(600, 32);
            this.pnlEmpty.TabIndex = 3;
            this.pnlEmpty.Controls.Add(this.chkDontRemind);
            // 
            // chkDontRemind
            // 
            this.chkDontRemind.AutoSize = true;
            this.chkDontRemind.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chkDontRemind.Size = new System.Drawing.Size(287, 19);
            this.chkDontRemind.Text = "Không nhắc lại trong phiên làm việc này";
            this.chkDontRemind.UseVisualStyleBackColor = true;
            this.chkDontRemind.TabIndex = 0;
            // 
            // FrmCrsWarning
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(600, 266);
            this.Controls.Add(this.pnlEmpty);
            this.Controls.Add(this.pnlList);
            this.Controls.Add(this.lblWarning);
            this.Controls.Add(this.pnlBtn);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.AcceptButton = this.btnOk;
            this.CancelButton = this.btnOk;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Name = "FrmCrsWarning";
            this.Text = "Cảnh báo hệ tọa độ";
            this.pnlBtn.ResumeLayout(false);
            this.pnlBtn.PerformLayout();
            this.pnlBtnR.ResumeLayout(false);
            this.pnlBtnR.PerformLayout();
            this.pnlList.ResumeLayout(false);
            this.pnlList.PerformLayout();
            this.pnlEmpty.ResumeLayout(false);
            this.pnlEmpty.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlBtn;
        private System.Windows.Forms.FlowLayoutPanel pnlBtnR;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.Label lblWarning;
        private System.Windows.Forms.Panel pnlList;
        private System.Windows.Forms.ListView lvMismatch;
        private System.Windows.Forms.ColumnHeader lvMismatch_Layer;
        private System.Windows.Forms.ColumnHeader lvMismatch_LayerCrs;
        private System.Windows.Forms.ColumnHeader lvMismatch_MapCrs;
        private System.Windows.Forms.Panel pnlEmpty;
        private System.Windows.Forms.CheckBox chkDontRemind;
    }
}
