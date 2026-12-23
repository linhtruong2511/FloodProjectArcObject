namespace FloodProject.Forms
{
    partial class FrmExportReport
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
            this.btnSelectAll = new System.Windows.Forms.Button();
            this.btnClearSelection = new System.Windows.Forms.Button();
            this.pnlBtnR = new System.Windows.Forms.FlowLayoutPanel();
            this.btnExport = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.prgExport = new System.Windows.Forms.ProgressBar();
            this.grpTarget = new System.Windows.Forms.GroupBox();
            this.fldTarget = new System.Windows.Forms.TableLayoutPanel();
            this.lbl_cboOption = new System.Windows.Forms.Label();
            this.cboOption = new System.Windows.Forms.ComboBox();
            this.lbl_txtFolderFlow = new System.Windows.Forms.Label();
            this.txtFolderFlow = new System.Windows.Forms.FlowLayoutPanel();
            this.txtFolder = new System.Windows.Forms.TextBox();
            this.btnBrowse = new System.Windows.Forms.Button();
            this.grpComponents = new System.Windows.Forms.GroupBox();
            this.dgvComponents = new System.Windows.Forms.DataGridView();
            this.dgvComponents_Export = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.dgvComponents_Item = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvComponents_Format = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvComponents_File = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvComponents_Status = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvComponents)).BeginInit();
            this.pnlBtn.SuspendLayout();
            this.pnlBtnL.SuspendLayout();
            this.pnlBtnR.SuspendLayout();
            this.grpTarget.SuspendLayout();
            this.fldTarget.SuspendLayout();
            this.txtFolderFlow.SuspendLayout();
            this.grpComponents.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlBtn
            // 
            this.pnlBtn.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBtn.Size = new System.Drawing.Size(820, 46);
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
            this.pnlBtnL.Controls.Add(this.btnSelectAll);
            this.pnlBtnL.Controls.Add(this.btnClearSelection);
            // 
            // btnSelectAll
            // 
            this.btnSelectAll.Size = new System.Drawing.Size(100, 28);
            this.btnSelectAll.Text = "Chọn tất cả";
            this.btnSelectAll.UseVisualStyleBackColor = true;
            this.btnSelectAll.TabIndex = 0;
            // 
            // btnClearSelection
            // 
            this.btnClearSelection.Size = new System.Drawing.Size(90, 28);
            this.btnClearSelection.Text = "Bỏ chọn";
            this.btnClearSelection.UseVisualStyleBackColor = true;
            this.btnClearSelection.TabIndex = 1;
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
            this.pnlBtnR.Controls.Add(this.btnExport);
            // 
            // btnExport
            // 
            this.btnExport.Size = new System.Drawing.Size(88, 28);
            this.btnExport.Text = "Xuất";
            this.btnExport.UseVisualStyleBackColor = true;
            this.btnExport.TabIndex = 0;
            // 
            // btnClose
            // 
            this.btnClose.Size = new System.Drawing.Size(88, 28);
            this.btnClose.Text = "Đóng";
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.TabIndex = 1;
            // 
            // prgExport
            // 
            this.prgExport.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.prgExport.Size = new System.Drawing.Size(200, 20);
            this.prgExport.Value = 0;
            this.prgExport.TabIndex = 1;
            // 
            // grpTarget
            // 
            this.grpTarget.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpTarget.Size = new System.Drawing.Size(820, 119);
            this.grpTarget.TabStop = false;
            this.grpTarget.Text = "Phương án và thư mục lưu";
            this.grpTarget.TabIndex = 2;
            this.grpTarget.Controls.Add(this.fldTarget);
            // 
            // fldTarget
            // 
            this.fldTarget.Dock = System.Windows.Forms.DockStyle.Top;
            this.fldTarget.ColumnCount = 2;
            this.fldTarget.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 140F));
            this.fldTarget.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.fldTarget.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.fldTarget.RowCount = 2;
            this.fldTarget.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldTarget.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.fldTarget.Size = new System.Drawing.Size(400, 89);
            this.fldTarget.TabIndex = 0;
            this.fldTarget.Controls.Add(this.lbl_cboOption, 0, 0);
            this.fldTarget.Controls.Add(this.cboOption, 1, 0);
            this.fldTarget.Controls.Add(this.lbl_txtFolderFlow, 0, 1);
            this.fldTarget.Controls.Add(this.txtFolderFlow, 1, 1);
            // 
            // lbl_cboOption
            // 
            this.lbl_cboOption.AutoSize = true;
            this.lbl_cboOption.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_cboOption.Size = new System.Drawing.Size(40, 15);
            this.lbl_cboOption.Text = "Phương án được chọn *";
            this.lbl_cboOption.TabIndex = 0;
            // 
            // cboOption
            // 
            this.cboOption.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cboOption.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboOption.FormattingEnabled = true;
            this.cboOption.Items.AddRange(new object[] {
            "PA03 – hạng 1 (4,62)",
            "PA07 – hạng 2 (4,55)",
            "PA01 – hạng 3 (4,48)",
            "PA05 – hạng 4 (4,41)",
            "PA02 – hạng 5 (4,36)"});
            this.cboOption.SelectedIndex = 0;
            this.cboOption.Size = new System.Drawing.Size(121, 23);
            this.cboOption.TabIndex = 1;
            // 
            // lbl_txtFolderFlow
            // 
            this.lbl_txtFolderFlow.AutoSize = true;
            this.lbl_txtFolderFlow.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_txtFolderFlow.Size = new System.Drawing.Size(40, 15);
            this.lbl_txtFolderFlow.Text = "Thư mục lưu *";
            this.lbl_txtFolderFlow.TabIndex = 2;
            // 
            // txtFolderFlow
            // 
            this.txtFolderFlow.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtFolderFlow.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
            this.txtFolderFlow.WrapContents = false;
            this.txtFolderFlow.Size = new System.Drawing.Size(300, 34);
            this.txtFolderFlow.TabIndex = 3;
            this.txtFolderFlow.Controls.Add(this.txtFolder);
            this.txtFolderFlow.Controls.Add(this.btnBrowse);
            // 
            // txtFolder
            // 
            this.txtFolder.Size = new System.Drawing.Size(420, 23);
            this.txtFolder.Text = "D:\\CuuHoLu\\BaoCao";
            this.txtFolder.TabIndex = 0;
            // 
            // btnBrowse
            // 
            this.btnBrowse.Size = new System.Drawing.Size(80, 28);
            this.btnBrowse.Text = "Duyệt…";
            this.btnBrowse.UseVisualStyleBackColor = true;
            this.btnBrowse.TabIndex = 1;
            // 
            // grpComponents
            // 
            this.grpComponents.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpComponents.Size = new System.Drawing.Size(820, 620);
            this.grpComponents.TabStop = false;
            this.grpComponents.Text = "Thành phần báo cáo (chọn ít nhất 1)";
            this.grpComponents.TabIndex = 3;
            this.grpComponents.Controls.Add(this.dgvComponents);
            // 
            // dgvComponents
            // 
            this.dgvComponents.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvComponents.AllowUserToAddRows = false;
            this.dgvComponents.AllowUserToDeleteRows = false;
            this.dgvComponents.AllowUserToResizeRows = false;
            this.dgvComponents.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvComponents.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvComponents.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvComponents.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dgvComponents_Export,
            this.dgvComponents_Item,
            this.dgvComponents_Format,
            this.dgvComponents_File,
            this.dgvComponents_Status});
            this.dgvComponents.RowHeadersVisible = false;
            this.dgvComponents.RowTemplate.Height = 23;
            this.dgvComponents.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvComponents.Size = new System.Drawing.Size(820, 620);
            this.dgvComponents.TabIndex = 0;
            // 
            // dgvComponents_Export
            // 
            this.dgvComponents_Export.HeaderText = "Xuất";
            this.dgvComponents_Export.Name = "dgvComponents_Export";
            this.dgvComponents_Export.FillWeight = 35.0F;
            // 
            // dgvComponents_Item
            // 
            this.dgvComponents_Item.HeaderText = "Thành phần";
            this.dgvComponents_Item.Name = "dgvComponents_Item";
            this.dgvComponents_Item.FillWeight = 220.0F;
            // 
            // dgvComponents_Format
            // 
            this.dgvComponents_Format.HeaderText = "Định dạng";
            this.dgvComponents_Format.Name = "dgvComponents_Format";
            this.dgvComponents_Format.FillWeight = 90.0F;
            // 
            // dgvComponents_File
            // 
            this.dgvComponents_File.HeaderText = "Tệp đầu ra";
            this.dgvComponents_File.Name = "dgvComponents_File";
            this.dgvComponents_File.FillWeight = 190.0F;
            // 
            // dgvComponents_Status
            // 
            this.dgvComponents_Status.HeaderText = "Trạng thái";
            this.dgvComponents_Status.Name = "dgvComponents_Status";
            this.dgvComponents_Status.FillWeight = 170.0F;
            // 
            // FrmExportReport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(820, 620);
            this.Controls.Add(this.grpComponents);
            this.Controls.Add(this.grpTarget);
            this.Controls.Add(this.prgExport);
            this.Controls.Add(this.pnlBtn);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.AcceptButton = this.btnExport;
            this.CancelButton = this.btnClose;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Name = "FrmExportReport";
            this.Text = "Xuất báo cáo quyết định";
            this.pnlBtn.ResumeLayout(false);
            this.pnlBtn.PerformLayout();
            this.pnlBtnL.ResumeLayout(false);
            this.pnlBtnL.PerformLayout();
            this.pnlBtnR.ResumeLayout(false);
            this.pnlBtnR.PerformLayout();
            this.grpTarget.ResumeLayout(false);
            this.grpTarget.PerformLayout();
            this.fldTarget.ResumeLayout(false);
            this.fldTarget.PerformLayout();
            this.txtFolderFlow.ResumeLayout(false);
            this.txtFolderFlow.PerformLayout();
            this.grpComponents.ResumeLayout(false);
            this.grpComponents.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvComponents)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlBtn;
        private System.Windows.Forms.FlowLayoutPanel pnlBtnL;
        private System.Windows.Forms.Button btnSelectAll;
        private System.Windows.Forms.Button btnClearSelection;
        private System.Windows.Forms.FlowLayoutPanel pnlBtnR;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.ProgressBar prgExport;
        private System.Windows.Forms.GroupBox grpTarget;
        private System.Windows.Forms.TableLayoutPanel fldTarget;
        private System.Windows.Forms.Label lbl_cboOption;
        private System.Windows.Forms.ComboBox cboOption;
        private System.Windows.Forms.Label lbl_txtFolderFlow;
        private System.Windows.Forms.FlowLayoutPanel txtFolderFlow;
        private System.Windows.Forms.TextBox txtFolder;
        private System.Windows.Forms.Button btnBrowse;
        private System.Windows.Forms.GroupBox grpComponents;
        private System.Windows.Forms.DataGridView dgvComponents;
        private System.Windows.Forms.DataGridViewCheckBoxColumn dgvComponents_Export;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvComponents_Item;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvComponents_Format;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvComponents_File;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvComponents_Status;
    }
}
