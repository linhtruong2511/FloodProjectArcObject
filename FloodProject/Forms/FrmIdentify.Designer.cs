namespace FloodProject.Forms
{
    partial class FrmIdentify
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
            this.fldExtent = new System.Windows.Forms.TableLayoutPanel();
            this.lbl_cboScope = new System.Windows.Forms.Label();
            this.cboScope = new System.Windows.Forms.ComboBox();
            this.chkFlash = new System.Windows.Forms.CheckBox();
            this.statusId = new System.Windows.Forms.StatusStrip();
            this.splitId = new System.Windows.Forms.SplitContainer();
            this.grpList = new System.Windows.Forms.GroupBox();
            this.tvFeatures = new System.Windows.Forms.TreeView();
            this.grpStatus = new System.Windows.Forms.GroupBox();
            this.dgvAttributes = new System.Windows.Forms.DataGridView();
            this.dgvAttributes_Field = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvAttributes_Value = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.slResult = new System.Windows.Forms.ToolStripStatusLabel();
            ((System.ComponentModel.ISupportInitialize)(this.splitId)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAttributes)).BeginInit();
            this.fldExtent.SuspendLayout();
            this.statusId.SuspendLayout();
            this.splitId.Panel1.SuspendLayout();
            this.splitId.Panel2.SuspendLayout();
            this.splitId.SuspendLayout();
            this.grpList.SuspendLayout();
            this.grpStatus.SuspendLayout();
            this.SuspendLayout();
            // 
            // fldExtent
            // 
            this.fldExtent.Dock = System.Windows.Forms.DockStyle.Top;
            this.fldExtent.ColumnCount = 2;
            this.fldExtent.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 90F));
            this.fldExtent.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.fldExtent.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.fldExtent.RowCount = 2;
            this.fldExtent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldExtent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.fldExtent.Size = new System.Drawing.Size(400, 77);
            this.fldExtent.TabIndex = 0;
            this.fldExtent.Controls.Add(this.lbl_cboScope, 0, 0);
            this.fldExtent.Controls.Add(this.cboScope, 1, 0);
            this.fldExtent.Controls.Add(this.chkFlash, 0, 1);
            this.fldExtent.SetColumnSpan(this.chkFlash, 2);
            // 
            // lbl_cboScope
            // 
            this.lbl_cboScope.AutoSize = true;
            this.lbl_cboScope.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_cboScope.Size = new System.Drawing.Size(40, 15);
            this.lbl_cboScope.Text = "Phạm vi *";
            this.lbl_cboScope.TabIndex = 0;
            // 
            // cboScope
            // 
            this.cboScope.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cboScope.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboScope.FormattingEnabled = true;
            this.cboScope.Items.AddRange(new object[] {
            "Lớp đang chọn",
            "Tất cả các lớp"});
            this.cboScope.SelectedIndex = 1;
            this.cboScope.Size = new System.Drawing.Size(121, 23);
            this.cboScope.TabIndex = 1;
            // 
            // chkFlash
            // 
            this.chkFlash.AutoSize = true;
            this.chkFlash.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.chkFlash.Size = new System.Drawing.Size(231, 19);
            this.chkFlash.Text = "Nhấp nháy đối tượng trên bản đồ";
            this.chkFlash.Checked = true;
            this.chkFlash.UseVisualStyleBackColor = true;
            this.chkFlash.TabIndex = 2;
            // 
            // statusId
            // 
            this.statusId.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.statusId.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusId.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.slResult});
            this.statusId.Size = new System.Drawing.Size(300, 22);
            this.statusId.Text = "statusId";
            // 
            // splitId
            // 
            this.splitId.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitId.Orientation = System.Windows.Forms.Orientation.Horizontal;
            this.splitId.Size = new System.Drawing.Size(440, 600);
            this.splitId.SplitterDistance = 190;
            this.splitId.TabIndex = 2;
            this.splitId.Panel1.Controls.Add(this.grpList);
            this.splitId.Panel2.Controls.Add(this.grpStatus);
            // 
            // grpList
            // 
            this.grpList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpList.Size = new System.Drawing.Size(440, 600);
            this.grpList.TabStop = false;
            this.grpList.Text = "Đối tượng tìm thấy";
            this.grpList.TabIndex = 0;
            this.grpList.Controls.Add(this.tvFeatures);
            // 
            // tvFeatures
            // 
            this.tvFeatures.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tvFeatures.HideSelection = false;
            this.tvFeatures.Size = new System.Drawing.Size(440, 600);
            this.tvFeatures.TabIndex = 0;
            // 
            // grpStatus
            // 
            this.grpStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpStatus.Size = new System.Drawing.Size(440, 600);
            this.grpStatus.TabStop = false;
            this.grpStatus.Text = "Thuộc tính";
            this.grpStatus.TabIndex = 1;
            this.grpStatus.Controls.Add(this.dgvAttributes);
            // 
            // dgvAttributes
            // 
            this.dgvAttributes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvAttributes.AllowUserToAddRows = false;
            this.dgvAttributes.AllowUserToDeleteRows = false;
            this.dgvAttributes.AllowUserToResizeRows = false;
            this.dgvAttributes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAttributes.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvAttributes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAttributes.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dgvAttributes_Field,
            this.dgvAttributes_Value});
            this.dgvAttributes.ReadOnly = true;
            this.dgvAttributes.RowHeadersVisible = false;
            this.dgvAttributes.RowTemplate.Height = 23;
            this.dgvAttributes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAttributes.Size = new System.Drawing.Size(440, 600);
            this.dgvAttributes.TabIndex = 0;
            // 
            // dgvAttributes_Field
            // 
            this.dgvAttributes_Field.HeaderText = "Trường";
            this.dgvAttributes_Field.Name = "dgvAttributes_Field";
            this.dgvAttributes_Field.FillWeight = 40.0F;
            // 
            // dgvAttributes_Value
            // 
            this.dgvAttributes_Value.HeaderText = "Giá trị";
            this.dgvAttributes_Value.Name = "dgvAttributes_Value";
            this.dgvAttributes_Value.FillWeight = 60.0F;
            // 
            // slResult
            // 
            this.slResult.Size = new System.Drawing.Size(60, 17);
            this.slResult.Spring = true;
            this.slResult.Text = "3 đối tượng tại (585421.5 ; 2325410.4)";
            // 
            // FrmIdentify
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(440, 600);
            this.Controls.Add(this.splitId);
            this.Controls.Add(this.statusId);
            this.Controls.Add(this.fldExtent);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Name = "FrmIdentify";
            this.Text = "Xem thông tin đối tượng (Identify)";
            this.fldExtent.ResumeLayout(false);
            this.fldExtent.PerformLayout();
            this.statusId.ResumeLayout(false);
            this.statusId.PerformLayout();
            this.splitId.Panel1.ResumeLayout(false);
            this.splitId.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitId)).EndInit();
            this.splitId.ResumeLayout(false);
            this.splitId.PerformLayout();
            this.grpList.ResumeLayout(false);
            this.grpList.PerformLayout();
            this.grpStatus.ResumeLayout(false);
            this.grpStatus.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAttributes)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel fldExtent;
        private System.Windows.Forms.Label lbl_cboScope;
        private System.Windows.Forms.ComboBox cboScope;
        private System.Windows.Forms.CheckBox chkFlash;
        private System.Windows.Forms.StatusStrip statusId;
        private System.Windows.Forms.SplitContainer splitId;
        private System.Windows.Forms.GroupBox grpList;
        private System.Windows.Forms.TreeView tvFeatures;
        private System.Windows.Forms.GroupBox grpStatus;
        private System.Windows.Forms.DataGridView dgvAttributes;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvAttributes_Field;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvAttributes_Value;
        private System.Windows.Forms.ToolStripStatusLabel slResult;
    }
}
