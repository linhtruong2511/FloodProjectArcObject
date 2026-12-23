namespace FloodProject.Forms
{
    partial class FrmRasterSymbology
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
            this.grpType = new System.Windows.Forms.GroupBox();
            this.fldType = new System.Windows.Forms.TableLayoutPanel();
            this.rdoStretchFlow = new System.Windows.Forms.FlowLayoutPanel();
            this.rdoStretch = new System.Windows.Forms.RadioButton();
            this.rdoClassify = new System.Windows.Forms.RadioButton();
            this.grpSettings = new System.Windows.Forms.GroupBox();
            this.fldSettings = new System.Windows.Forms.TableLayoutPanel();
            this.lbl_cboColorPalette = new System.Windows.Forms.Label();
            this.cboColorPalette = new System.Windows.Forms.ComboBox();
            this.lbl_numClasses = new System.Windows.Forms.Label();
            this.numClasses = new System.Windows.Forms.NumericUpDown();
            this.lbl_cboMethod = new System.Windows.Forms.Label();
            this.cboMethod = new System.Windows.Forms.ComboBox();
            this.lbl_numOpacity = new System.Windows.Forms.Label();
            this.numOpacity = new System.Windows.Forms.NumericUpDown();
            this.trkOpacity = new System.Windows.Forms.TrackBar();
            this.grpPreview = new System.Windows.Forms.GroupBox();
            this.dgvClassify = new System.Windows.Forms.DataGridView();
            this.dgvClassify_Color = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvClassify_From = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvClassify_To = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvClassify_Label = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.numClasses)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numOpacity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trkOpacity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvClassify)).BeginInit();
            this.pnlBtn.SuspendLayout();
            this.pnlBtnR.SuspendLayout();
            this.grpType.SuspendLayout();
            this.fldType.SuspendLayout();
            this.rdoStretchFlow.SuspendLayout();
            this.grpSettings.SuspendLayout();
            this.fldSettings.SuspendLayout();
            this.grpPreview.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlBtn
            // 
            this.pnlBtn.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBtn.Size = new System.Drawing.Size(700, 46);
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
            this.btnOk.UseVisualStyleBackColor = true;
            this.btnOk.TabIndex = 0;
            // 
            // btnCancel
            // 
            this.btnCancel.Size = new System.Drawing.Size(88, 28);
            this.btnCancel.Text = "Đóng";
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.TabIndex = 1;
            // 
            // grpType
            // 
            this.grpType.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpType.Size = new System.Drawing.Size(700, 83);
            this.grpType.TabStop = false;
            this.grpType.Text = "Kiểu hiển thị";
            this.grpType.TabIndex = 1;
            this.grpType.Controls.Add(this.fldType);
            // 
            // fldType
            // 
            this.fldType.Dock = System.Windows.Forms.DockStyle.Top;
            this.fldType.ColumnCount = 2;
            this.fldType.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 130F));
            this.fldType.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.fldType.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.fldType.RowCount = 1;
            this.fldType.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 37F));
            this.fldType.Size = new System.Drawing.Size(400, 53);
            this.fldType.TabIndex = 0;
            this.fldType.Controls.Add(this.rdoStretchFlow, 0, 0);
            this.fldType.SetColumnSpan(this.rdoStretchFlow, 2);
            // 
            // rdoStretchFlow
            // 
            this.rdoStretchFlow.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.rdoStretchFlow.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
            this.rdoStretchFlow.WrapContents = false;
            this.rdoStretchFlow.Size = new System.Drawing.Size(300, 29);
            this.rdoStretchFlow.TabIndex = 0;
            this.rdoStretchFlow.Controls.Add(this.rdoStretch);
            this.rdoStretchFlow.Controls.Add(this.rdoClassify);
            // 
            // rdoStretch
            // 
            this.rdoStretch.AutoSize = true;
            this.rdoStretch.Size = new System.Drawing.Size(329, 19);
            this.rdoStretch.Text = "Kéo giãn (Stretch) – DEM, khoảng cách Euclide";
            this.rdoStretch.UseVisualStyleBackColor = true;
            this.rdoStretch.TabIndex = 0;
            // 
            // rdoClassify
            // 
            this.rdoClassify.AutoSize = true;
            this.rdoClassify.Size = new System.Drawing.Size(287, 19);
            this.rdoClassify.Text = "Phân lớp (Classify) – bản đồ thích nghi";
            this.rdoClassify.TabStop = true;
            this.rdoClassify.Checked = true;
            this.rdoClassify.UseVisualStyleBackColor = true;
            this.rdoClassify.TabIndex = 1;
            // 
            // grpSettings
            // 
            this.grpSettings.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpSettings.Size = new System.Drawing.Size(700, 189);
            this.grpSettings.TabStop = false;
            this.grpSettings.Text = "Thiết lập";
            this.grpSettings.TabIndex = 2;
            this.grpSettings.Controls.Add(this.fldSettings);
            // 
            // fldSettings
            // 
            this.fldSettings.Dock = System.Windows.Forms.DockStyle.Top;
            this.fldSettings.ColumnCount = 4;
            this.fldSettings.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 130F));
            this.fldSettings.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.fldSettings.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 110F));
            this.fldSettings.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.fldSettings.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.fldSettings.RowCount = 4;
            this.fldSettings.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldSettings.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldSettings.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldSettings.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.fldSettings.Size = new System.Drawing.Size(400, 159);
            this.fldSettings.TabIndex = 0;
            this.fldSettings.Controls.Add(this.lbl_cboColorPalette, 0, 0);
            this.fldSettings.Controls.Add(this.cboColorPalette, 1, 0);
            this.fldSettings.SetColumnSpan(this.cboColorPalette, 3);
            this.fldSettings.Controls.Add(this.lbl_numClasses, 0, 1);
            this.fldSettings.Controls.Add(this.numClasses, 1, 1);
            this.fldSettings.Controls.Add(this.lbl_cboMethod, 2, 1);
            this.fldSettings.Controls.Add(this.cboMethod, 3, 1);
            this.fldSettings.Controls.Add(this.lbl_numOpacity, 0, 2);
            this.fldSettings.Controls.Add(this.numOpacity, 1, 2);
            this.fldSettings.SetColumnSpan(this.numOpacity, 3);
            this.fldSettings.Controls.Add(this.trkOpacity, 0, 3);
            this.fldSettings.SetColumnSpan(this.trkOpacity, 4);
            // 
            // lbl_cboColorPalette
            // 
            this.lbl_cboColorPalette.AutoSize = true;
            this.lbl_cboColorPalette.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_cboColorPalette.Size = new System.Drawing.Size(40, 15);
            this.lbl_cboColorPalette.Text = "Dải màu *";
            this.lbl_cboColorPalette.TabIndex = 0;
            // 
            // cboColorPalette
            // 
            this.cboColorPalette.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cboColorPalette.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboColorPalette.FormattingEnabled = true;
            this.cboColorPalette.Items.AddRange(new object[] {
            "Xanh lục → Vàng → Đỏ",
            "Địa hình",
            "Xám",
            "Cầu vồng"});
            this.cboColorPalette.SelectedIndex = 0;
            this.cboColorPalette.Size = new System.Drawing.Size(121, 23);
            this.cboColorPalette.TabIndex = 1;
            // 
            // lbl_numClasses
            // 
            this.lbl_numClasses.AutoSize = true;
            this.lbl_numClasses.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_numClasses.Size = new System.Drawing.Size(40, 15);
            this.lbl_numClasses.Text = "Số lớp *";
            this.lbl_numClasses.TabIndex = 2;
            // 
            // numClasses
            // 
            this.numClasses.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.numClasses.Maximum = new decimal(new int[] {10, 0, 0, 0});
            this.numClasses.Minimum = new decimal(new int[] {2, 0, 0, 0});
            this.numClasses.Size = new System.Drawing.Size(80, 23);
            this.numClasses.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numClasses.Value = new decimal(new int[] {4, 0, 0, 0});
            this.numClasses.TabIndex = 3;
            // 
            // lbl_cboMethod
            // 
            this.lbl_cboMethod.AutoSize = true;
            this.lbl_cboMethod.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_cboMethod.Size = new System.Drawing.Size(40, 15);
            this.lbl_cboMethod.Text = "Phương pháp";
            this.lbl_cboMethod.TabIndex = 4;
            // 
            // cboMethod
            // 
            this.cboMethod.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cboMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMethod.FormattingEnabled = true;
            this.cboMethod.Items.AddRange(new object[] {
            "Khoảng đều",
            "Quantile",
            "Natural Breaks (Jenks)"});
            this.cboMethod.SelectedIndex = 0;
            this.cboMethod.Size = new System.Drawing.Size(121, 23);
            this.cboMethod.TabIndex = 5;
            // 
            // lbl_numOpacity
            // 
            this.lbl_numOpacity.AutoSize = true;
            this.lbl_numOpacity.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_numOpacity.Size = new System.Drawing.Size(40, 15);
            this.lbl_numOpacity.Text = "Độ trong suốt (%)";
            this.lbl_numOpacity.TabIndex = 6;
            // 
            // numOpacity
            // 
            this.numOpacity.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.numOpacity.Maximum = new decimal(new int[] {100, 0, 0, 0});
            this.numOpacity.Minimum = new decimal(new int[] {0, 0, 0, 0});
            this.numOpacity.Size = new System.Drawing.Size(80, 23);
            this.numOpacity.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numOpacity.Value = new decimal(new int[] {30, 0, 0, 0});
            this.numOpacity.TabIndex = 7;
            // 
            // trkOpacity
            // 
            this.trkOpacity.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.trkOpacity.Maximum = 100;
            this.trkOpacity.Minimum = 0;
            this.trkOpacity.Size = new System.Drawing.Size(200, 45);
            this.trkOpacity.TickFrequency = 10;
            this.trkOpacity.Value = 30;
            this.trkOpacity.TabIndex = 8;
            // 
            // grpPreview
            // 
            this.grpPreview.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpPreview.Size = new System.Drawing.Size(700, 190);
            this.grpPreview.TabStop = false;
            this.grpPreview.Text = "Xem trước";
            this.grpPreview.TabIndex = 3;
            this.grpPreview.Controls.Add(this.dgvClassify);
            // 
            // dgvClassify
            // 
            this.dgvClassify.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvClassify.AllowUserToAddRows = false;
            this.dgvClassify.AllowUserToDeleteRows = false;
            this.dgvClassify.AllowUserToResizeRows = false;
            this.dgvClassify.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvClassify.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvClassify.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvClassify.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dgvClassify_Color,
            this.dgvClassify_From,
            this.dgvClassify_To,
            this.dgvClassify_Label});
            this.dgvClassify.RowHeadersVisible = false;
            this.dgvClassify.RowTemplate.Height = 23;
            this.dgvClassify.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvClassify.Size = new System.Drawing.Size(700, 508);
            this.dgvClassify.TabIndex = 0;
            // 
            // dgvClassify_Color
            // 
            this.dgvClassify_Color.HeaderText = "Màu";
            this.dgvClassify_Color.Name = "dgvClassify_Color";
            this.dgvClassify_Color.FillWeight = 25.0F;
            // 
            // dgvClassify_From
            // 
            this.dgvClassify_From.HeaderText = "Từ";
            this.dgvClassify_From.Name = "dgvClassify_From";
            this.dgvClassify_From.FillWeight = 60.0F;
            // 
            // dgvClassify_To
            // 
            this.dgvClassify_To.HeaderText = "Đến";
            this.dgvClassify_To.Name = "dgvClassify_To";
            this.dgvClassify_To.FillWeight = 60.0F;
            // 
            // dgvClassify_Label
            // 
            this.dgvClassify_Label.HeaderText = "Nhãn";
            this.dgvClassify_Label.Name = "dgvClassify_Label";
            this.dgvClassify_Label.FillWeight = 100.0F;
            // 
            // FrmRasterSymbology
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(700, 508);
            this.Controls.Add(this.grpPreview);
            this.Controls.Add(this.grpSettings);
            this.Controls.Add(this.grpType);
            this.Controls.Add(this.pnlBtn);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.AcceptButton = this.btnOk;
            this.CancelButton = this.btnCancel;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Name = "FrmRasterSymbology";
            this.Text = "Hiển thị lớp raster";
            this.pnlBtn.ResumeLayout(false);
            this.pnlBtn.PerformLayout();
            this.pnlBtnR.ResumeLayout(false);
            this.pnlBtnR.PerformLayout();
            this.grpType.ResumeLayout(false);
            this.grpType.PerformLayout();
            this.fldType.ResumeLayout(false);
            this.fldType.PerformLayout();
            this.rdoStretchFlow.ResumeLayout(false);
            this.rdoStretchFlow.PerformLayout();
            this.grpSettings.ResumeLayout(false);
            this.grpSettings.PerformLayout();
            this.fldSettings.ResumeLayout(false);
            this.fldSettings.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numClasses)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numOpacity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trkOpacity)).EndInit();
            this.grpPreview.ResumeLayout(false);
            this.grpPreview.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvClassify)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlBtn;
        private System.Windows.Forms.FlowLayoutPanel pnlBtnR;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.GroupBox grpType;
        private System.Windows.Forms.TableLayoutPanel fldType;
        private System.Windows.Forms.FlowLayoutPanel rdoStretchFlow;
        private System.Windows.Forms.RadioButton rdoStretch;
        private System.Windows.Forms.RadioButton rdoClassify;
        private System.Windows.Forms.GroupBox grpSettings;
        private System.Windows.Forms.TableLayoutPanel fldSettings;
        private System.Windows.Forms.Label lbl_cboColorPalette;
        private System.Windows.Forms.ComboBox cboColorPalette;
        private System.Windows.Forms.Label lbl_numClasses;
        private System.Windows.Forms.NumericUpDown numClasses;
        private System.Windows.Forms.Label lbl_cboMethod;
        private System.Windows.Forms.ComboBox cboMethod;
        private System.Windows.Forms.Label lbl_numOpacity;
        private System.Windows.Forms.NumericUpDown numOpacity;
        private System.Windows.Forms.TrackBar trkOpacity;
        private System.Windows.Forms.GroupBox grpPreview;
        private System.Windows.Forms.DataGridView dgvClassify;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvClassify_Color;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvClassify_From;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvClassify_To;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvClassify_Label;
    }
}
