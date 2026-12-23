namespace FloodProject.Forms
{
    partial class FrmOpenScenario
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
            this.fldFile = new System.Windows.Forms.TableLayoutPanel();
            this.lbl_txtFileFlow = new System.Windows.Forms.Label();
            this.txtFileFlow = new System.Windows.Forms.FlowLayoutPanel();
            this.txtFile = new System.Windows.Forms.TextBox();
            this.btnBrowse = new System.Windows.Forms.Button();
            this.grpPreview = new System.Windows.Forms.GroupBox();
            this.fldPreview = new System.Windows.Forms.TableLayoutPanel();
            this.lbl_txtName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lbl_txtCode = new System.Windows.Forms.Label();
            this.txtCode = new System.Windows.Forms.TextBox();
            this.lbl_txtCriteriaCount = new System.Windows.Forms.Label();
            this.txtCriteriaCount = new System.Windows.Forms.TextBox();
            this.lbl_txtCR = new System.Windows.Forms.Label();
            this.txtCR = new System.Windows.Forms.TextBox();
            this.grpErrors = new System.Windows.Forms.GroupBox();
            this.dgvError = new System.Windows.Forms.DataGridView();
            this.dgvError_Code = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvError_Layer = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvError_Message = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvError)).BeginInit();
            this.pnlBtn.SuspendLayout();
            this.pnlBtnR.SuspendLayout();
            this.fldFile.SuspendLayout();
            this.txtFileFlow.SuspendLayout();
            this.grpPreview.SuspendLayout();
            this.fldPreview.SuspendLayout();
            this.grpErrors.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlBtn
            // 
            this.pnlBtn.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBtn.Size = new System.Drawing.Size(620, 46);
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
            this.btnOk.Text = "Mở";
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
            // fldFile
            // 
            this.fldFile.Dock = System.Windows.Forms.DockStyle.Top;
            this.fldFile.ColumnCount = 2;
            this.fldFile.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 110F));
            this.fldFile.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.fldFile.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.fldFile.RowCount = 1;
            this.fldFile.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.fldFile.Size = new System.Drawing.Size(400, 58);
            this.fldFile.TabIndex = 1;
            this.fldFile.Controls.Add(this.lbl_txtFileFlow, 0, 0);
            this.fldFile.Controls.Add(this.txtFileFlow, 1, 0);
            // 
            // lbl_txtFileFlow
            // 
            this.lbl_txtFileFlow.AutoSize = true;
            this.lbl_txtFileFlow.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_txtFileFlow.Size = new System.Drawing.Size(40, 15);
            this.lbl_txtFileFlow.Text = "Tệp kịch bản *";
            this.lbl_txtFileFlow.TabIndex = 0;
            // 
            // txtFileFlow
            // 
            this.txtFileFlow.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtFileFlow.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
            this.txtFileFlow.WrapContents = false;
            this.txtFileFlow.Size = new System.Drawing.Size(300, 34);
            this.txtFileFlow.TabIndex = 1;
            this.txtFileFlow.Controls.Add(this.txtFile);
            this.txtFileFlow.Controls.Add(this.btnBrowse);
            // 
            // txtFile
            // 
            this.txtFile.Size = new System.Drawing.Size(360, 23);
            this.txtFile.Text = "D:\\CuuHoLu\\KichBan\\KB02.json";
            this.txtFile.TabIndex = 0;
            // 
            // btnBrowse
            // 
            this.btnBrowse.Size = new System.Drawing.Size(80, 28);
            this.btnBrowse.Text = "Duyệt…";
            this.btnBrowse.UseVisualStyleBackColor = true;
            this.btnBrowse.TabIndex = 1;
            // 
            // grpPreview
            // 
            this.grpPreview.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpPreview.Size = new System.Drawing.Size(620, 108);
            this.grpPreview.TabStop = false;
            this.grpPreview.Text = "Nội dung kịch bản";
            this.grpPreview.TabIndex = 2;
            this.grpPreview.Controls.Add(this.fldPreview);
            // 
            // fldPreview
            // 
            this.fldPreview.Dock = System.Windows.Forms.DockStyle.Top;
            this.fldPreview.ColumnCount = 4;
            this.fldPreview.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.fldPreview.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.fldPreview.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.fldPreview.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.fldPreview.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.fldPreview.RowCount = 2;
            this.fldPreview.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldPreview.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldPreview.Size = new System.Drawing.Size(400, 78);
            this.fldPreview.TabIndex = 0;
            this.fldPreview.Controls.Add(this.lbl_txtName, 0, 0);
            this.fldPreview.Controls.Add(this.txtName, 1, 0);
            this.fldPreview.Controls.Add(this.lbl_txtCode, 2, 0);
            this.fldPreview.Controls.Add(this.txtCode, 3, 0);
            this.fldPreview.Controls.Add(this.lbl_txtCriteriaCount, 0, 1);
            this.fldPreview.Controls.Add(this.txtCriteriaCount, 1, 1);
            this.fldPreview.Controls.Add(this.lbl_txtCR, 2, 1);
            this.fldPreview.Controls.Add(this.txtCR, 3, 1);
            // 
            // lbl_txtName
            // 
            this.lbl_txtName.AutoSize = true;
            this.lbl_txtName.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_txtName.Size = new System.Drawing.Size(40, 15);
            this.lbl_txtName.Text = "Tên / Mã";
            this.lbl_txtName.TabIndex = 0;
            // 
            // txtName
            // 
            this.txtName.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtName.ReadOnly = true;
            this.txtName.Size = new System.Drawing.Size(100, 23);
            this.txtName.Text = "KB02 – Ưu tiên giao thông";
            this.txtName.TabIndex = 1;
            // 
            // lbl_txtCode
            // 
            this.lbl_txtCode.AutoSize = true;
            this.lbl_txtCode.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_txtCode.Size = new System.Drawing.Size(40, 15);
            this.lbl_txtCode.Text = "Mã";
            this.lbl_txtCode.TabIndex = 2;
            // 
            // txtCode
            // 
            this.txtCode.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtCode.ReadOnly = true;
            this.txtCode.Size = new System.Drawing.Size(100, 23);
            this.txtCode.Text = "KB02";
            this.txtCode.TabIndex = 3;
            // 
            // lbl_txtCriteriaCount
            // 
            this.lbl_txtCriteriaCount.AutoSize = true;
            this.lbl_txtCriteriaCount.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_txtCriteriaCount.Size = new System.Drawing.Size(40, 15);
            this.lbl_txtCriteriaCount.Text = "Số tiêu chí";
            this.lbl_txtCriteriaCount.TabIndex = 4;
            // 
            // txtCriteriaCount
            // 
            this.txtCriteriaCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtCriteriaCount.ReadOnly = true;
            this.txtCriteriaCount.Size = new System.Drawing.Size(100, 23);
            this.txtCriteriaCount.Text = "6 nhân tố + 4 ràng buộc";
            this.txtCriteriaCount.TabIndex = 5;
            // 
            // lbl_txtCR
            // 
            this.lbl_txtCR.AutoSize = true;
            this.lbl_txtCR.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_txtCR.Size = new System.Drawing.Size(40, 15);
            this.lbl_txtCR.Text = "CR";
            this.lbl_txtCR.TabIndex = 6;
            // 
            // txtCR
            // 
            this.txtCR.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtCR.ReadOnly = true;
            this.txtCR.Size = new System.Drawing.Size(100, 23);
            this.txtCR.Text = "0,061";
            this.txtCR.TabIndex = 7;
            // 
            // grpErrors
            // 
            this.grpErrors.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpErrors.Size = new System.Drawing.Size(620, 130);
            this.grpErrors.TabStop = false;
            this.grpErrors.Text = "Tiêu chí lỗi (không nạp được)";
            this.grpErrors.TabIndex = 3;
            this.grpErrors.Controls.Add(this.dgvError);
            // 
            // dgvError
            // 
            this.dgvError.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvError.AllowUserToAddRows = false;
            this.dgvError.AllowUserToDeleteRows = false;
            this.dgvError.AllowUserToResizeRows = false;
            this.dgvError.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvError.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvError.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvError.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dgvError_Code,
            this.dgvError_Layer,
            this.dgvError_Message});
            this.dgvError.ReadOnly = true;
            this.dgvError.RowHeadersVisible = false;
            this.dgvError.RowTemplate.Height = 23;
            this.dgvError.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvError.Size = new System.Drawing.Size(620, 342);
            this.dgvError.TabIndex = 0;
            // 
            // dgvError_Code
            // 
            this.dgvError_Code.HeaderText = "Tiêu chí";
            this.dgvError_Code.Name = "dgvError_Code";
            this.dgvError_Code.FillWeight = 60.0F;
            // 
            // dgvError_Layer
            // 
            this.dgvError_Layer.HeaderText = "Lớp nguồn";
            this.dgvError_Layer.Name = "dgvError_Layer";
            this.dgvError_Layer.FillWeight = 120.0F;
            // 
            // dgvError_Message
            // 
            this.dgvError_Message.HeaderText = "Lỗi";
            this.dgvError_Message.Name = "dgvError_Message";
            this.dgvError_Message.FillWeight = 260.0F;
            // 
            // FrmOpenScenario
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(620, 342);
            this.Controls.Add(this.grpErrors);
            this.Controls.Add(this.grpPreview);
            this.Controls.Add(this.fldFile);
            this.Controls.Add(this.pnlBtn);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.AcceptButton = this.btnOk;
            this.CancelButton = this.btnCancel;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Name = "FrmOpenScenario";
            this.Text = "Mở kịch bản";
            this.pnlBtn.ResumeLayout(false);
            this.pnlBtn.PerformLayout();
            this.pnlBtnR.ResumeLayout(false);
            this.pnlBtnR.PerformLayout();
            this.fldFile.ResumeLayout(false);
            this.fldFile.PerformLayout();
            this.txtFileFlow.ResumeLayout(false);
            this.txtFileFlow.PerformLayout();
            this.grpPreview.ResumeLayout(false);
            this.grpPreview.PerformLayout();
            this.fldPreview.ResumeLayout(false);
            this.fldPreview.PerformLayout();
            this.grpErrors.ResumeLayout(false);
            this.grpErrors.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvError)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlBtn;
        private System.Windows.Forms.FlowLayoutPanel pnlBtnR;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.TableLayoutPanel fldFile;
        private System.Windows.Forms.Label lbl_txtFileFlow;
        private System.Windows.Forms.FlowLayoutPanel txtFileFlow;
        private System.Windows.Forms.TextBox txtFile;
        private System.Windows.Forms.Button btnBrowse;
        private System.Windows.Forms.GroupBox grpPreview;
        private System.Windows.Forms.TableLayoutPanel fldPreview;
        private System.Windows.Forms.Label lbl_txtName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lbl_txtCode;
        private System.Windows.Forms.TextBox txtCode;
        private System.Windows.Forms.Label lbl_txtCriteriaCount;
        private System.Windows.Forms.TextBox txtCriteriaCount;
        private System.Windows.Forms.Label lbl_txtCR;
        private System.Windows.Forms.TextBox txtCR;
        private System.Windows.Forms.GroupBox grpErrors;
        private System.Windows.Forms.DataGridView dgvError;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvError_Code;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvError_Layer;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvError_Message;
    }
}
