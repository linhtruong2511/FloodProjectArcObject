namespace FloodProject.Forms
{
    partial class FrmSaveScenario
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
            this.fldScenario = new System.Windows.Forms.TableLayoutPanel();
            this.lbl_txtName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lbl_txtCode = new System.Windows.Forms.Label();
            this.txtCode = new System.Windows.Forms.TextBox();
            this.lbl_rdoJsonFlow = new System.Windows.Forms.Label();
            this.rdoJsonFlow = new System.Windows.Forms.FlowLayoutPanel();
            this.rdoJson = new System.Windows.Forms.RadioButton();
            this.rdoXml = new System.Windows.Forms.RadioButton();
            this.lbl_txtFileFlow = new System.Windows.Forms.Label();
            this.txtFileFlow = new System.Windows.Forms.FlowLayoutPanel();
            this.txtFile = new System.Windows.Forms.TextBox();
            this.btnBrowse = new System.Windows.Forms.Button();
            this.grpSummary = new System.Windows.Forms.GroupBox();
            this.fldSummary = new System.Windows.Forms.TableLayoutPanel();
            this.lbl_txtCriteriaCount = new System.Windows.Forms.Label();
            this.txtCriteriaCount = new System.Windows.Forms.TextBox();
            this.lbl_txtEnv = new System.Windows.Forms.Label();
            this.txtEnv = new System.Windows.Forms.TextBox();
            this.lbl_txtCR = new System.Windows.Forms.Label();
            this.txtCR = new System.Windows.Forms.TextBox();
            this.pnlBtn.SuspendLayout();
            this.pnlBtnR.SuspendLayout();
            this.fldScenario.SuspendLayout();
            this.rdoJsonFlow.SuspendLayout();
            this.txtFileFlow.SuspendLayout();
            this.grpSummary.SuspendLayout();
            this.fldSummary.SuspendLayout();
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
            this.btnOk.Text = "Lưu";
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
            // fldScenario
            // 
            this.fldScenario.Dock = System.Windows.Forms.DockStyle.Top;
            this.fldScenario.ColumnCount = 2;
            this.fldScenario.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 110F));
            this.fldScenario.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.fldScenario.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.fldScenario.RowCount = 4;
            this.fldScenario.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldScenario.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldScenario.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 37F));
            this.fldScenario.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.fldScenario.Size = new System.Drawing.Size(400, 157);
            this.fldScenario.TabIndex = 1;
            this.fldScenario.Controls.Add(this.lbl_txtName, 0, 0);
            this.fldScenario.Controls.Add(this.txtName, 1, 0);
            this.fldScenario.Controls.Add(this.lbl_txtCode, 0, 1);
            this.fldScenario.Controls.Add(this.txtCode, 1, 1);
            this.fldScenario.Controls.Add(this.lbl_rdoJsonFlow, 0, 2);
            this.fldScenario.Controls.Add(this.rdoJsonFlow, 1, 2);
            this.fldScenario.Controls.Add(this.lbl_txtFileFlow, 0, 3);
            this.fldScenario.Controls.Add(this.txtFileFlow, 1, 3);
            // 
            // lbl_txtName
            // 
            this.lbl_txtName.AutoSize = true;
            this.lbl_txtName.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_txtName.Size = new System.Drawing.Size(40, 15);
            this.lbl_txtName.Text = "Tên kịch bản *";
            this.lbl_txtName.TabIndex = 0;
            // 
            // txtName
            // 
            this.txtName.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtName.Size = new System.Drawing.Size(100, 23);
            this.txtName.Text = "KB01 – Cơ sở";
            this.txtName.TabIndex = 1;
            // 
            // lbl_txtCode
            // 
            this.lbl_txtCode.AutoSize = true;
            this.lbl_txtCode.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_txtCode.Size = new System.Drawing.Size(40, 15);
            this.lbl_txtCode.Text = "Mã kịch bản *";
            this.lbl_txtCode.TabIndex = 2;
            // 
            // txtCode
            // 
            this.txtCode.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.txtCode.Size = new System.Drawing.Size(140, 23);
            this.txtCode.Text = "KB01";
            this.txtCode.TabIndex = 3;
            // 
            // lbl_rdoJsonFlow
            // 
            this.lbl_rdoJsonFlow.AutoSize = true;
            this.lbl_rdoJsonFlow.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_rdoJsonFlow.Size = new System.Drawing.Size(40, 15);
            this.lbl_rdoJsonFlow.Text = "Định dạng";
            this.lbl_rdoJsonFlow.TabIndex = 4;
            // 
            // rdoJsonFlow
            // 
            this.rdoJsonFlow.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.rdoJsonFlow.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
            this.rdoJsonFlow.WrapContents = false;
            this.rdoJsonFlow.Size = new System.Drawing.Size(300, 29);
            this.rdoJsonFlow.TabIndex = 5;
            this.rdoJsonFlow.Controls.Add(this.rdoJson);
            this.rdoJsonFlow.Controls.Add(this.rdoXml);
            // 
            // rdoJson
            // 
            this.rdoJson.AutoSize = true;
            this.rdoJson.Size = new System.Drawing.Size(42, 19);
            this.rdoJson.Text = "JSON";
            this.rdoJson.TabStop = true;
            this.rdoJson.Checked = true;
            this.rdoJson.UseVisualStyleBackColor = true;
            this.rdoJson.TabIndex = 0;
            // 
            // rdoXml
            // 
            this.rdoXml.AutoSize = true;
            this.rdoXml.Size = new System.Drawing.Size(40, 19);
            this.rdoXml.Text = "XML";
            this.rdoXml.UseVisualStyleBackColor = true;
            this.rdoXml.TabIndex = 1;
            // 
            // lbl_txtFileFlow
            // 
            this.lbl_txtFileFlow.AutoSize = true;
            this.lbl_txtFileFlow.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_txtFileFlow.Size = new System.Drawing.Size(40, 15);
            this.lbl_txtFileFlow.Text = "Nơi lưu *";
            this.lbl_txtFileFlow.TabIndex = 6;
            // 
            // txtFileFlow
            // 
            this.txtFileFlow.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtFileFlow.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
            this.txtFileFlow.WrapContents = false;
            this.txtFileFlow.Size = new System.Drawing.Size(300, 34);
            this.txtFileFlow.TabIndex = 7;
            this.txtFileFlow.Controls.Add(this.txtFile);
            this.txtFileFlow.Controls.Add(this.btnBrowse);
            // 
            // txtFile
            // 
            this.txtFile.Size = new System.Drawing.Size(340, 23);
            this.txtFile.Text = "D:\\CuuHoLu\\KichBan\\KB01.json";
            this.txtFile.TabIndex = 0;
            // 
            // btnBrowse
            // 
            this.btnBrowse.Size = new System.Drawing.Size(80, 28);
            this.btnBrowse.Text = "Duyệt…";
            this.btnBrowse.UseVisualStyleBackColor = true;
            this.btnBrowse.TabIndex = 1;
            // 
            // grpSummary
            // 
            this.grpSummary.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpSummary.Size = new System.Drawing.Size(600, 139);
            this.grpSummary.TabStop = false;
            this.grpSummary.Text = "Nội dung sẽ lưu";
            this.grpSummary.TabIndex = 2;
            this.grpSummary.Controls.Add(this.fldSummary);
            // 
            // fldSummary
            // 
            this.fldSummary.Dock = System.Windows.Forms.DockStyle.Top;
            this.fldSummary.ColumnCount = 2;
            this.fldSummary.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 110F));
            this.fldSummary.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.fldSummary.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.fldSummary.RowCount = 3;
            this.fldSummary.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldSummary.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldSummary.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldSummary.Size = new System.Drawing.Size(400, 109);
            this.fldSummary.TabIndex = 0;
            this.fldSummary.Controls.Add(this.lbl_txtCriteriaCount, 0, 0);
            this.fldSummary.Controls.Add(this.txtCriteriaCount, 1, 0);
            this.fldSummary.Controls.Add(this.lbl_txtEnv, 0, 1);
            this.fldSummary.Controls.Add(this.txtEnv, 1, 1);
            this.fldSummary.Controls.Add(this.lbl_txtCR, 0, 2);
            this.fldSummary.Controls.Add(this.txtCR, 1, 2);
            // 
            // lbl_txtCriteriaCount
            // 
            this.lbl_txtCriteriaCount.AutoSize = true;
            this.lbl_txtCriteriaCount.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_txtCriteriaCount.Size = new System.Drawing.Size(40, 15);
            this.lbl_txtCriteriaCount.Text = "Tiêu chí";
            this.lbl_txtCriteriaCount.TabIndex = 0;
            // 
            // txtCriteriaCount
            // 
            this.txtCriteriaCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtCriteriaCount.ReadOnly = true;
            this.txtCriteriaCount.Size = new System.Drawing.Size(100, 23);
            this.txtCriteriaCount.Text = "6 nhân tố + 4 ràng buộc";
            this.txtCriteriaCount.TabIndex = 1;
            // 
            // lbl_txtEnv
            // 
            this.lbl_txtEnv.AutoSize = true;
            this.lbl_txtEnv.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_txtEnv.Size = new System.Drawing.Size(40, 15);
            this.lbl_txtEnv.Text = "Môi trường";
            this.lbl_txtEnv.TabIndex = 2;
            // 
            // txtEnv
            // 
            this.txtEnv.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtEnv.ReadOnly = true;
            this.txtEnv.Size = new System.Drawing.Size(100, 23);
            this.txtEnv.Text = "RanhGioiNghienCuu · 30 m · EPSG:3405";
            this.txtEnv.TabIndex = 3;
            // 
            // lbl_txtCR
            // 
            this.lbl_txtCR.AutoSize = true;
            this.lbl_txtCR.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_txtCR.Size = new System.Drawing.Size(40, 15);
            this.lbl_txtCR.Text = "Trọng số / CR";
            this.lbl_txtCR.TabIndex = 4;
            // 
            // txtCR
            // 
            this.txtCR.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtCR.ReadOnly = true;
            this.txtCR.Size = new System.Drawing.Size(100, 23);
            this.txtCR.Text = "Đã áp dụng · CR = 0,005 (nhất quán)";
            this.txtCR.TabIndex = 5;
            // 
            // FrmSaveScenario
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(600, 342);
            this.Controls.Add(this.grpSummary);
            this.Controls.Add(this.fldScenario);
            this.Controls.Add(this.pnlBtn);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.AcceptButton = this.btnOk;
            this.CancelButton = this.btnCancel;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Name = "FrmSaveScenario";
            this.Text = "Lưu kịch bản";
            this.pnlBtn.ResumeLayout(false);
            this.pnlBtn.PerformLayout();
            this.pnlBtnR.ResumeLayout(false);
            this.pnlBtnR.PerformLayout();
            this.fldScenario.ResumeLayout(false);
            this.fldScenario.PerformLayout();
            this.rdoJsonFlow.ResumeLayout(false);
            this.rdoJsonFlow.PerformLayout();
            this.txtFileFlow.ResumeLayout(false);
            this.txtFileFlow.PerformLayout();
            this.grpSummary.ResumeLayout(false);
            this.grpSummary.PerformLayout();
            this.fldSummary.ResumeLayout(false);
            this.fldSummary.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlBtn;
        private System.Windows.Forms.FlowLayoutPanel pnlBtnR;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.TableLayoutPanel fldScenario;
        private System.Windows.Forms.Label lbl_txtName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lbl_txtCode;
        private System.Windows.Forms.TextBox txtCode;
        private System.Windows.Forms.Label lbl_rdoJsonFlow;
        private System.Windows.Forms.FlowLayoutPanel rdoJsonFlow;
        private System.Windows.Forms.RadioButton rdoJson;
        private System.Windows.Forms.RadioButton rdoXml;
        private System.Windows.Forms.Label lbl_txtFileFlow;
        private System.Windows.Forms.FlowLayoutPanel txtFileFlow;
        private System.Windows.Forms.TextBox txtFile;
        private System.Windows.Forms.Button btnBrowse;
        private System.Windows.Forms.GroupBox grpSummary;
        private System.Windows.Forms.TableLayoutPanel fldSummary;
        private System.Windows.Forms.Label lbl_txtCriteriaCount;
        private System.Windows.Forms.TextBox txtCriteriaCount;
        private System.Windows.Forms.Label lbl_txtEnv;
        private System.Windows.Forms.TextBox txtEnv;
        private System.Windows.Forms.Label lbl_txtCR;
        private System.Windows.Forms.TextBox txtCR;
    }
}
