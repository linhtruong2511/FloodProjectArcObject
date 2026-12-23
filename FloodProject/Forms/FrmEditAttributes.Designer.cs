namespace FloodProject.Forms
{
    partial class FrmEditAttributes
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
            this.lblError = new System.Windows.Forms.Label();
            this.fldAttributes = new System.Windows.Forms.TableLayoutPanel();
            this.lbl_txtObjectId = new System.Windows.Forms.Label();
            this.txtObjectId = new System.Windows.Forms.TextBox();
            this.lbl_txtCommuneCode = new System.Windows.Forms.Label();
            this.txtCommuneCode = new System.Windows.Forms.TextBox();
            this.lbl_txtCommuneName = new System.Windows.Forms.Label();
            this.txtCommuneName = new System.Windows.Forms.TextBox();
            this.lbl_cboLandUse = new System.Windows.Forms.Label();
            this.cboLandUse = new System.Windows.Forms.ComboBox();
            this.lbl_numHouseholds = new System.Windows.Forms.Label();
            this.numHouseholds = new System.Windows.Forms.NumericUpDown();
            this.lbl_numArea = new System.Windows.Forms.Label();
            this.numArea = new System.Windows.Forms.NumericUpDown();
            this.lbl_txtNote = new System.Windows.Forms.Label();
            this.txtNote = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.numHouseholds)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numArea)).BeginInit();
            this.pnlBtn.SuspendLayout();
            this.pnlBtnR.SuspendLayout();
            this.fldAttributes.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlBtn
            // 
            this.pnlBtn.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBtn.Size = new System.Drawing.Size(520, 46);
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
            // lblError
            // 
            this.lblError.AutoSize = false;
            this.lblError.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblError.ForeColor = System.Drawing.Color.FromArgb(198, 40, 40);
            this.lblError.Size = new System.Drawing.Size(520, 26);
            this.lblError.Text = "⚠ Số hộ (SoHo) phải là số nguyên từ 0 đến 100000.";
            this.lblError.TabIndex = 1;
            // 
            // fldAttributes
            // 
            this.fldAttributes.Dock = System.Windows.Forms.DockStyle.Top;
            this.fldAttributes.ColumnCount = 2;
            this.fldAttributes.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 110F));
            this.fldAttributes.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.fldAttributes.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.fldAttributes.RowCount = 7;
            this.fldAttributes.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldAttributes.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldAttributes.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldAttributes.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldAttributes.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldAttributes.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldAttributes.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 68F));
            this.fldAttributes.Size = new System.Drawing.Size(400, 270);
            this.fldAttributes.TabIndex = 2;
            this.fldAttributes.Controls.Add(this.lbl_txtObjectId, 0, 0);
            this.fldAttributes.Controls.Add(this.txtObjectId, 1, 0);
            this.fldAttributes.Controls.Add(this.lbl_txtCommuneCode, 0, 1);
            this.fldAttributes.Controls.Add(this.txtCommuneCode, 1, 1);
            this.fldAttributes.Controls.Add(this.lbl_txtCommuneName, 0, 2);
            this.fldAttributes.Controls.Add(this.txtCommuneName, 1, 2);
            this.fldAttributes.Controls.Add(this.lbl_cboLandUse, 0, 3);
            this.fldAttributes.Controls.Add(this.cboLandUse, 1, 3);
            this.fldAttributes.Controls.Add(this.lbl_numHouseholds, 0, 4);
            this.fldAttributes.Controls.Add(this.numHouseholds, 1, 4);
            this.fldAttributes.Controls.Add(this.lbl_numArea, 0, 5);
            this.fldAttributes.Controls.Add(this.numArea, 1, 5);
            this.fldAttributes.Controls.Add(this.lbl_txtNote, 0, 6);
            this.fldAttributes.Controls.Add(this.txtNote, 1, 6);
            // 
            // lbl_txtObjectId
            // 
            this.lbl_txtObjectId.AutoSize = true;
            this.lbl_txtObjectId.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_txtObjectId.Size = new System.Drawing.Size(40, 15);
            this.lbl_txtObjectId.Text = "OBJECTID";
            this.lbl_txtObjectId.TabIndex = 0;
            // 
            // txtObjectId
            // 
            this.txtObjectId.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtObjectId.ReadOnly = true;
            this.txtObjectId.Size = new System.Drawing.Size(100, 23);
            this.txtObjectId.Text = "15";
            this.txtObjectId.TabIndex = 1;
            // 
            // lbl_txtCommuneCode
            // 
            this.lbl_txtCommuneCode.AutoSize = true;
            this.lbl_txtCommuneCode.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_txtCommuneCode.Size = new System.Drawing.Size(40, 15);
            this.lbl_txtCommuneCode.Text = "Mã xã *";
            this.lbl_txtCommuneCode.TabIndex = 2;
            // 
            // txtCommuneCode
            // 
            this.txtCommuneCode.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtCommuneCode.Size = new System.Drawing.Size(100, 23);
            this.txtCommuneCode.Text = "X015";
            this.txtCommuneCode.TabIndex = 3;
            // 
            // lbl_txtCommuneName
            // 
            this.lbl_txtCommuneName.AutoSize = true;
            this.lbl_txtCommuneName.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_txtCommuneName.Size = new System.Drawing.Size(40, 15);
            this.lbl_txtCommuneName.Text = "Tên xã *";
            this.lbl_txtCommuneName.TabIndex = 4;
            // 
            // txtCommuneName
            // 
            this.txtCommuneName.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtCommuneName.Size = new System.Drawing.Size(100, 23);
            this.txtCommuneName.Text = "Đan Phượng";
            this.txtCommuneName.TabIndex = 5;
            // 
            // lbl_cboLandUse
            // 
            this.lbl_cboLandUse.AutoSize = true;
            this.lbl_cboLandUse.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_cboLandUse.Size = new System.Drawing.Size(40, 15);
            this.lbl_cboLandUse.Text = "Loại đất";
            this.lbl_cboLandUse.TabIndex = 6;
            // 
            // cboLandUse
            // 
            this.cboLandUse.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cboLandUse.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLandUse.FormattingEnabled = true;
            this.cboLandUse.Items.AddRange(new object[] {
            "Đất ở",
            "Đất nông nghiệp",
            "Đất rừng",
            "Mặt nước"});
            this.cboLandUse.SelectedIndex = 0;
            this.cboLandUse.Size = new System.Drawing.Size(121, 23);
            this.cboLandUse.TabIndex = 7;
            // 
            // lbl_numHouseholds
            // 
            this.lbl_numHouseholds.AutoSize = true;
            this.lbl_numHouseholds.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_numHouseholds.Size = new System.Drawing.Size(40, 15);
            this.lbl_numHouseholds.Text = "Số hộ";
            this.lbl_numHouseholds.TabIndex = 8;
            // 
            // numHouseholds
            // 
            this.numHouseholds.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.numHouseholds.Maximum = new decimal(new int[] {1000000, 0, 0, 0});
            this.numHouseholds.Minimum = new decimal(new int[] {0, 0, 0, 0});
            this.numHouseholds.Size = new System.Drawing.Size(120, 23);
            this.numHouseholds.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numHouseholds.Value = new decimal(new int[] {0, 0, 0, 0});
            this.numHouseholds.TabIndex = 9;
            // 
            // lbl_numArea
            // 
            this.lbl_numArea.AutoSize = true;
            this.lbl_numArea.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_numArea.Size = new System.Drawing.Size(40, 15);
            this.lbl_numArea.Text = "Diện tích (ha)";
            this.lbl_numArea.TabIndex = 10;
            // 
            // numArea
            // 
            this.numArea.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.numArea.DecimalPlaces = 2;
            this.numArea.Maximum = new decimal(new int[] {100000, 0, 0, 0});
            this.numArea.Minimum = new decimal(new int[] {0, 0, 0, 0});
            this.numArea.Size = new System.Drawing.Size(120, 23);
            this.numArea.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numArea.Value = new decimal(new int[] {0, 0, 0, 0});
            this.numArea.TabIndex = 11;
            // 
            // lbl_txtNote
            // 
            this.lbl_txtNote.AutoSize = true;
            this.lbl_txtNote.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_txtNote.Size = new System.Drawing.Size(40, 15);
            this.lbl_txtNote.Text = "Ghi chú";
            this.lbl_txtNote.TabIndex = 12;
            // 
            // txtNote
            // 
            this.txtNote.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtNote.Multiline = true;
            this.txtNote.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtNote.Size = new System.Drawing.Size(100, 60);
            this.txtNote.Text = "";
            this.txtNote.TabIndex = 13;
            // 
            // FrmEditAttributes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(520, 342);
            this.Controls.Add(this.fldAttributes);
            this.Controls.Add(this.lblError);
            this.Controls.Add(this.pnlBtn);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.AcceptButton = this.btnOk;
            this.CancelButton = this.btnCancel;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Name = "FrmEditAttributes";
            this.Text = "Sửa thuộc tính đối tượng";
            this.pnlBtn.ResumeLayout(false);
            this.pnlBtn.PerformLayout();
            this.pnlBtnR.ResumeLayout(false);
            this.pnlBtnR.PerformLayout();
            this.fldAttributes.ResumeLayout(false);
            this.fldAttributes.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numHouseholds)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numArea)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlBtn;
        private System.Windows.Forms.FlowLayoutPanel pnlBtnR;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label lblError;
        private System.Windows.Forms.TableLayoutPanel fldAttributes;
        private System.Windows.Forms.Label lbl_txtObjectId;
        private System.Windows.Forms.TextBox txtObjectId;
        private System.Windows.Forms.Label lbl_txtCommuneCode;
        private System.Windows.Forms.TextBox txtCommuneCode;
        private System.Windows.Forms.Label lbl_txtCommuneName;
        private System.Windows.Forms.TextBox txtCommuneName;
        private System.Windows.Forms.Label lbl_cboLandUse;
        private System.Windows.Forms.ComboBox cboLandUse;
        private System.Windows.Forms.Label lbl_numHouseholds;
        private System.Windows.Forms.NumericUpDown numHouseholds;
        private System.Windows.Forms.Label lbl_numArea;
        private System.Windows.Forms.NumericUpDown numArea;
        private System.Windows.Forms.Label lbl_txtNote;
        private System.Windows.Forms.TextBox txtNote;
    }
}
