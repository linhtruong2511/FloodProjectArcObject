namespace FloodProject.Forms
{
    partial class FrmVectorSymbology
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
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnOk = new System.Windows.Forms.Button();
            this.pnlBtnL = new System.Windows.Forms.FlowLayoutPanel();
            this.btnReset = new System.Windows.Forms.Button();
            this.grpType = new System.Windows.Forms.GroupBox();
            this.fldType = new System.Windows.Forms.TableLayoutPanel();
            this.rdoSingleFlow = new System.Windows.Forms.FlowLayoutPanel();
            this.rdoSingle = new System.Windows.Forms.RadioButton();
            this.rdoUniqueValue = new System.Windows.Forms.RadioButton();
            this.rdoGraduated = new System.Windows.Forms.RadioButton();
            this.grpSettings = new System.Windows.Forms.GroupBox();
            this.fldSettings = new System.Windows.Forms.TableLayoutPanel();
            this.lbl_cboField = new System.Windows.Forms.Label();
            this.cboField = new System.Windows.Forms.ComboBox();
            this.lbl_numClasses = new System.Windows.Forms.Label();
            this.numClasses = new System.Windows.Forms.NumericUpDown();
            this.lbl_cboMethod = new System.Windows.Forms.Label();
            this.cboMethod = new System.Windows.Forms.ComboBox();
            this.lbl_cboColorRamp = new System.Windows.Forms.Label();
            this.cboColorRamp = new System.Windows.Forms.ComboBox();
            this.lbl_btnColorFlow = new System.Windows.Forms.Label();
            this.btnColorFlow = new System.Windows.Forms.FlowLayoutPanel();
            this.btnColor = new System.Windows.Forms.Button();
            this.lblHas = new System.Windows.Forms.Label();
            this.numSize = new System.Windows.Forms.NumericUpDown();
            this.grpPreview = new System.Windows.Forms.GroupBox();
            this.dgvSymbol = new System.Windows.Forms.DataGridView();
            this.dgvSymbol_Color = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvSymbol_Value = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvSymbol_Label = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvSymbol_FeatureCount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlBtn.SuspendLayout();
            this.pnlBtnR.SuspendLayout();
            this.pnlBtnL.SuspendLayout();
            this.grpType.SuspendLayout();
            this.fldType.SuspendLayout();
            this.rdoSingleFlow.SuspendLayout();
            this.grpSettings.SuspendLayout();
            this.fldSettings.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numClasses)).BeginInit();
            this.btnColorFlow.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSize)).BeginInit();
            this.grpPreview.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSymbol)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlBtn
            // 
            this.pnlBtn.Controls.Add(this.pnlBtnR);
            this.pnlBtn.Controls.Add(this.pnlBtnL);
            this.pnlBtn.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBtn.Location = new System.Drawing.Point(0, 464);
            this.pnlBtn.Name = "pnlBtn";
            this.pnlBtn.Size = new System.Drawing.Size(700, 46);
            this.pnlBtn.TabIndex = 0;
            // 
            // pnlBtnR
            // 
            this.pnlBtnR.Controls.Add(this.btnCancel);
            this.pnlBtnR.Controls.Add(this.btnOk);
            this.pnlBtnR.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBtnR.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.pnlBtnR.Location = new System.Drawing.Point(106, 0);
            this.pnlBtnR.Name = "pnlBtnR";
            this.pnlBtnR.Padding = new System.Windows.Forms.Padding(0, 8, 8, 0);
            this.pnlBtnR.Size = new System.Drawing.Size(594, 46);
            this.pnlBtnR.TabIndex = 1;
            this.pnlBtnR.WrapContents = false;
            // 
            // btnCancel
            // 
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(495, 11);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(88, 28);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "Đóng";
            this.btnCancel.UseVisualStyleBackColor = true;
            // 
            // btnOk
            // 
            this.btnOk.Location = new System.Drawing.Point(401, 11);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(88, 28);
            this.btnOk.TabIndex = 0;
            this.btnOk.Text = "Áp dụng";
            this.btnOk.UseVisualStyleBackColor = true;
            // 
            // pnlBtnL
            // 
            this.pnlBtnL.Controls.Add(this.btnReset);
            this.pnlBtnL.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlBtnL.Location = new System.Drawing.Point(0, 0);
            this.pnlBtnL.Name = "pnlBtnL";
            this.pnlBtnL.Padding = new System.Windows.Forms.Padding(8, 8, 0, 0);
            this.pnlBtnL.Size = new System.Drawing.Size(106, 46);
            this.pnlBtnL.TabIndex = 0;
            this.pnlBtnL.WrapContents = false;
            // 
            // btnReset
            // 
            this.btnReset.Location = new System.Drawing.Point(11, 11);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(88, 28);
            this.btnReset.TabIndex = 0;
            this.btnReset.Text = "Đặt lại";
            this.btnReset.UseVisualStyleBackColor = true;
            // 
            // grpType
            // 
            this.grpType.Controls.Add(this.fldType);
            this.grpType.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpType.Location = new System.Drawing.Point(0, 0);
            this.grpType.Name = "grpType";
            this.grpType.Size = new System.Drawing.Size(700, 83);
            this.grpType.TabIndex = 1;
            this.grpType.TabStop = false;
            this.grpType.Text = "Kiểu ký hiệu";
            // 
            // fldType
            // 
            this.fldType.ColumnCount = 2;
            this.fldType.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 130F));
            this.fldType.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.fldType.Controls.Add(this.rdoSingleFlow, 0, 0);
            this.fldType.Dock = System.Windows.Forms.DockStyle.Top;
            this.fldType.Location = new System.Drawing.Point(3, 19);
            this.fldType.Name = "fldType";
            this.fldType.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.fldType.RowCount = 1;
            this.fldType.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 37F));
            this.fldType.Size = new System.Drawing.Size(694, 53);
            this.fldType.TabIndex = 0;
            // 
            // rdoSingleFlow
            // 
            this.rdoSingleFlow.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.fldType.SetColumnSpan(this.rdoSingleFlow, 2);
            this.rdoSingleFlow.Controls.Add(this.rdoSingle);
            this.rdoSingleFlow.Controls.Add(this.rdoUniqueValue);
            this.rdoSingleFlow.Controls.Add(this.rdoGraduated);
            this.rdoSingleFlow.Location = new System.Drawing.Point(13, 12);
            this.rdoSingleFlow.Name = "rdoSingleFlow";
            this.rdoSingleFlow.Size = new System.Drawing.Size(668, 29);
            this.rdoSingleFlow.TabIndex = 0;
            this.rdoSingleFlow.WrapContents = false;
            // 
            // rdoSingle
            // 
            this.rdoSingle.AutoSize = true;
            this.rdoSingle.Location = new System.Drawing.Point(3, 3);
            this.rdoSingle.Name = "rdoSingle";
            this.rdoSingle.Size = new System.Drawing.Size(134, 19);
            this.rdoSingle.TabIndex = 0;
            this.rdoSingle.Text = "Ký hiệu đơn (Simple)";
            this.rdoSingle.UseVisualStyleBackColor = true;
            // 
            // rdoUniqueValue
            // 
            this.rdoUniqueValue.AutoSize = true;
            this.rdoUniqueValue.Checked = true;
            this.rdoUniqueValue.Location = new System.Drawing.Point(143, 3);
            this.rdoUniqueValue.Name = "rdoUniqueValue";
            this.rdoUniqueValue.Size = new System.Drawing.Size(186, 19);
            this.rdoUniqueValue.TabIndex = 1;
            this.rdoUniqueValue.TabStop = true;
            this.rdoUniqueValue.Text = "Giá trị duy nhất (Unique Value)";
            this.rdoUniqueValue.UseVisualStyleBackColor = true;
            // 
            // rdoGraduated
            // 
            this.rdoGraduated.AutoSize = true;
            this.rdoGraduated.Location = new System.Drawing.Point(335, 3);
            this.rdoGraduated.Name = "rdoGraduated";
            this.rdoGraduated.Size = new System.Drawing.Size(149, 19);
            this.rdoGraduated.TabIndex = 2;
            this.rdoGraduated.Text = "Phân cấp (Class Breaks)";
            this.rdoGraduated.UseVisualStyleBackColor = true;
            // 
            // grpSettings
            // 
            this.grpSettings.Controls.Add(this.fldSettings);
            this.grpSettings.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpSettings.Location = new System.Drawing.Point(0, 83);
            this.grpSettings.Name = "grpSettings";
            this.grpSettings.Size = new System.Drawing.Size(700, 181);
            this.grpSettings.TabIndex = 2;
            this.grpSettings.TabStop = false;
            this.grpSettings.Text = "Thiết lập";
            // 
            // fldSettings
            // 
            this.fldSettings.ColumnCount = 4;
            this.fldSettings.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 130F));
            this.fldSettings.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.fldSettings.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 110F));
            this.fldSettings.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.fldSettings.Controls.Add(this.lbl_cboField, 0, 0);
            this.fldSettings.Controls.Add(this.cboField, 1, 0);
            this.fldSettings.Controls.Add(this.lbl_numClasses, 0, 1);
            this.fldSettings.Controls.Add(this.numClasses, 1, 1);
            this.fldSettings.Controls.Add(this.lbl_cboMethod, 2, 1);
            this.fldSettings.Controls.Add(this.cboMethod, 3, 1);
            this.fldSettings.Controls.Add(this.lbl_cboColorRamp, 0, 2);
            this.fldSettings.Controls.Add(this.cboColorRamp, 1, 2);
            this.fldSettings.Controls.Add(this.lbl_btnColorFlow, 0, 3);
            this.fldSettings.Controls.Add(this.btnColorFlow, 1, 3);
            this.fldSettings.Dock = System.Windows.Forms.DockStyle.Top;
            this.fldSettings.Location = new System.Drawing.Point(3, 19);
            this.fldSettings.Name = "fldSettings";
            this.fldSettings.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.fldSettings.RowCount = 4;
            this.fldSettings.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldSettings.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldSettings.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldSettings.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.fldSettings.Size = new System.Drawing.Size(694, 151);
            this.fldSettings.TabIndex = 0;
            // 
            // lbl_cboField
            // 
            this.lbl_cboField.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_cboField.AutoSize = true;
            this.lbl_cboField.Location = new System.Drawing.Point(13, 16);
            this.lbl_cboField.Name = "lbl_cboField";
            this.lbl_cboField.Size = new System.Drawing.Size(94, 15);
            this.lbl_cboField.TabIndex = 0;
            this.lbl_cboField.Text = "Trường ký hiệu *";
            // 
            // cboField
            // 
            this.cboField.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.fldSettings.SetColumnSpan(this.cboField, 3);
            this.cboField.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboField.FormattingEnabled = true;
            this.cboField.Items.AddRange(new object[] {
            "LoaiDuong",
            "LoaiDat",
            "DienTichNgap_ha",
            "DanSo"});
            this.cboField.Location = new System.Drawing.Point(143, 13);
            this.cboField.Name = "cboField";
            this.cboField.Size = new System.Drawing.Size(538, 23);
            this.cboField.TabIndex = 1;
            // 
            // lbl_numClasses
            // 
            this.lbl_numClasses.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_numClasses.AutoSize = true;
            this.lbl_numClasses.Location = new System.Drawing.Point(13, 47);
            this.lbl_numClasses.Name = "lbl_numClasses";
            this.lbl_numClasses.Size = new System.Drawing.Size(48, 15);
            this.lbl_numClasses.TabIndex = 2;
            this.lbl_numClasses.Text = "Số lớp *";
            // 
            // numClasses
            // 
            this.numClasses.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.numClasses.Location = new System.Drawing.Point(143, 43);
            this.numClasses.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.numClasses.Minimum = new decimal(new int[] {
            2,
            0,
            0,
            0});
            this.numClasses.Name = "numClasses";
            this.numClasses.Size = new System.Drawing.Size(80, 23);
            this.numClasses.TabIndex = 3;
            this.numClasses.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numClasses.Value = new decimal(new int[] {
            4,
            0,
            0,
            0});
            // 
            // lbl_cboMethod
            // 
            this.lbl_cboMethod.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_cboMethod.AutoSize = true;
            this.lbl_cboMethod.Location = new System.Drawing.Point(360, 47);
            this.lbl_cboMethod.Name = "lbl_cboMethod";
            this.lbl_cboMethod.Size = new System.Drawing.Size(79, 15);
            this.lbl_cboMethod.TabIndex = 4;
            this.lbl_cboMethod.Text = "Phương pháp";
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
            this.cboMethod.Location = new System.Drawing.Point(470, 44);
            this.cboMethod.Name = "cboMethod";
            this.cboMethod.Size = new System.Drawing.Size(211, 23);
            this.cboMethod.TabIndex = 5;
            // 
            // lbl_cboColorRamp
            // 
            this.lbl_cboColorRamp.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_cboColorRamp.AutoSize = true;
            this.lbl_cboColorRamp.Location = new System.Drawing.Point(13, 78);
            this.lbl_cboColorRamp.Name = "lbl_cboColorRamp";
            this.lbl_cboColorRamp.Size = new System.Drawing.Size(61, 15);
            this.lbl_cboColorRamp.TabIndex = 6;
            this.lbl_cboColorRamp.Text = "Bảng màu";
            // 
            // cboColorRamp
            // 
            this.cboColorRamp.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.fldSettings.SetColumnSpan(this.cboColorRamp, 3);
            this.cboColorRamp.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboColorRamp.FormattingEnabled = true;
            this.cboColorRamp.Items.AddRange(new object[] {
            "Xanh lục → Đỏ",
            "Xanh dương → Đỏ",
            "Cam",
            "Xám"});
            this.cboColorRamp.Location = new System.Drawing.Point(143, 75);
            this.cboColorRamp.Name = "cboColorRamp";
            this.cboColorRamp.Size = new System.Drawing.Size(538, 23);
            this.cboColorRamp.TabIndex = 7;
            // 
            // lbl_btnColorFlow
            // 
            this.lbl_btnColorFlow.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_btnColorFlow.AutoSize = true;
            this.lbl_btnColorFlow.Location = new System.Drawing.Point(13, 114);
            this.lbl_btnColorFlow.Name = "lbl_btnColorFlow";
            this.lbl_btnColorFlow.Size = new System.Drawing.Size(120, 15);
            this.lbl_btnColorFlow.TabIndex = 8;
            this.lbl_btnColorFlow.Text = "Màu / cỡ ký hiệu đơn";
            // 
            // btnColorFlow
            // 
            this.btnColorFlow.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.fldSettings.SetColumnSpan(this.btnColorFlow, 3);
            this.btnColorFlow.Controls.Add(this.btnColor);
            this.btnColorFlow.Controls.Add(this.lblHas);
            this.btnColorFlow.Controls.Add(this.numSize);
            this.btnColorFlow.Location = new System.Drawing.Point(143, 105);
            this.btnColorFlow.Name = "btnColorFlow";
            this.btnColorFlow.Size = new System.Drawing.Size(538, 34);
            this.btnColorFlow.TabIndex = 9;
            this.btnColorFlow.WrapContents = false;
            // 
            // btnColor
            // 
            this.btnColor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(117)))), ((int)(((byte)(182)))));
            this.btnColor.Location = new System.Drawing.Point(3, 3);
            this.btnColor.Name = "btnColor";
            this.btnColor.Size = new System.Drawing.Size(60, 28);
            this.btnColor.TabIndex = 0;
            this.btnColor.UseVisualStyleBackColor = false;
            // 
            // lblHas
            // 
            this.lblHas.AutoSize = true;
            this.lblHas.Location = new System.Drawing.Point(69, 6);
            this.lblHas.Margin = new System.Windows.Forms.Padding(3, 6, 3, 0);
            this.lblHas.Name = "lblHas";
            this.lblHas.Size = new System.Drawing.Size(127, 15);
            this.lblHas.TabIndex = 1;
            this.lblHas.Text = "Độ rộng nét / cỡ điểm:";
            // 
            // numSize
            // 
            this.numSize.Location = new System.Drawing.Point(202, 3);
            this.numSize.Maximum = new decimal(new int[] {
            40,
            0,
            0,
            0});
            this.numSize.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numSize.Name = "numSize";
            this.numSize.Size = new System.Drawing.Size(70, 23);
            this.numSize.TabIndex = 2;
            this.numSize.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numSize.Value = new decimal(new int[] {
            2,
            0,
            0,
            0});
            // 
            // grpPreview
            // 
            this.grpPreview.Controls.Add(this.dgvSymbol);
            this.grpPreview.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpPreview.Location = new System.Drawing.Point(0, 264);
            this.grpPreview.Name = "grpPreview";
            this.grpPreview.Size = new System.Drawing.Size(700, 200);
            this.grpPreview.TabIndex = 3;
            this.grpPreview.TabStop = false;
            this.grpPreview.Text = "Xem trước danh sách ký hiệu";
            // 
            // dgvSymbol
            // 
            this.dgvSymbol.AllowUserToAddRows = false;
            this.dgvSymbol.AllowUserToDeleteRows = false;
            this.dgvSymbol.AllowUserToResizeRows = false;
            this.dgvSymbol.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSymbol.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvSymbol.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSymbol.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dgvSymbol_Color,
            this.dgvSymbol_Value,
            this.dgvSymbol_Label,
            this.dgvSymbol_FeatureCount});
            this.dgvSymbol.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSymbol.Location = new System.Drawing.Point(3, 19);
            this.dgvSymbol.Name = "dgvSymbol";
            this.dgvSymbol.ReadOnly = true;
            this.dgvSymbol.RowHeadersVisible = false;
            this.dgvSymbol.RowTemplate.Height = 23;
            this.dgvSymbol.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSymbol.Size = new System.Drawing.Size(694, 178);
            this.dgvSymbol.TabIndex = 0;
            // 
            // dgvSymbol_Color
            // 
            this.dgvSymbol_Color.FillWeight = 25F;
            this.dgvSymbol_Color.HeaderText = "Màu";
            this.dgvSymbol_Color.Name = "dgvSymbol_Color";
            this.dgvSymbol_Color.ReadOnly = true;
            // 
            // dgvSymbol_Value
            // 
            this.dgvSymbol_Value.HeaderText = "Giá trị / khoảng";
            this.dgvSymbol_Value.Name = "dgvSymbol_Value";
            this.dgvSymbol_Value.ReadOnly = true;
            // 
            // dgvSymbol_Label
            // 
            this.dgvSymbol_Label.HeaderText = "Nhãn";
            this.dgvSymbol_Label.Name = "dgvSymbol_Label";
            this.dgvSymbol_Label.ReadOnly = true;
            // 
            // dgvSymbol_FeatureCount
            // 
            this.dgvSymbol_FeatureCount.FillWeight = 60F;
            this.dgvSymbol_FeatureCount.HeaderText = "Số đối tượng";
            this.dgvSymbol_FeatureCount.Name = "dgvSymbol_FeatureCount";
            this.dgvSymbol_FeatureCount.ReadOnly = true;
            // 
            // FrmVectorSymbology
            // 
            this.AcceptButton = this.btnOk;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(700, 510);
            this.Controls.Add(this.grpPreview);
            this.Controls.Add(this.grpSettings);
            this.Controls.Add(this.grpType);
            this.Controls.Add(this.pnlBtn);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmVectorSymbology";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Ký hiệu lớp vector";
            this.pnlBtn.ResumeLayout(false);
            this.pnlBtnR.ResumeLayout(false);
            this.pnlBtnL.ResumeLayout(false);
            this.grpType.ResumeLayout(false);
            this.fldType.ResumeLayout(false);
            this.rdoSingleFlow.ResumeLayout(false);
            this.rdoSingleFlow.PerformLayout();
            this.grpSettings.ResumeLayout(false);
            this.fldSettings.ResumeLayout(false);
            this.fldSettings.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numClasses)).EndInit();
            this.btnColorFlow.ResumeLayout(false);
            this.btnColorFlow.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSize)).EndInit();
            this.grpPreview.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSymbol)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlBtn;
        private System.Windows.Forms.FlowLayoutPanel pnlBtnL;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.FlowLayoutPanel pnlBtnR;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.GroupBox grpType;
        private System.Windows.Forms.TableLayoutPanel fldType;
        private System.Windows.Forms.FlowLayoutPanel rdoSingleFlow;
        private System.Windows.Forms.RadioButton rdoSingle;
        private System.Windows.Forms.RadioButton rdoUniqueValue;
        private System.Windows.Forms.RadioButton rdoGraduated;
        private System.Windows.Forms.GroupBox grpSettings;
        private System.Windows.Forms.TableLayoutPanel fldSettings;
        private System.Windows.Forms.Label lbl_cboField;
        private System.Windows.Forms.ComboBox cboField;
        private System.Windows.Forms.Label lbl_numClasses;
        private System.Windows.Forms.NumericUpDown numClasses;
        private System.Windows.Forms.Label lbl_cboMethod;
        private System.Windows.Forms.ComboBox cboMethod;
        private System.Windows.Forms.Label lbl_cboColorRamp;
        private System.Windows.Forms.ComboBox cboColorRamp;
        private System.Windows.Forms.Label lbl_btnColorFlow;
        private System.Windows.Forms.FlowLayoutPanel btnColorFlow;
        private System.Windows.Forms.Button btnColor;
        private System.Windows.Forms.Label lblHas;
        private System.Windows.Forms.NumericUpDown numSize;
        private System.Windows.Forms.GroupBox grpPreview;
        private System.Windows.Forms.DataGridView dgvSymbol;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvSymbol_Color;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvSymbol_Value;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvSymbol_Label;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvSymbol_FeatureCount;
    }
}
