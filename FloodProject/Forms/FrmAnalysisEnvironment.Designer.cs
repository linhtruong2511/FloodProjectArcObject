namespace FloodProject.Forms
{
    partial class FrmAnalysisEnvironment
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
            this.btnDefault = new System.Windows.Forms.Button();
            this.pnlBtnR = new System.Windows.Forms.FlowLayoutPanel();
            this.btnOk = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.grpExtent = new System.Windows.Forms.GroupBox();
            this.fldExtent = new System.Windows.Forms.TableLayoutPanel();
            this.lbl_cboExtent = new System.Windows.Forms.Label();
            this.cboExtent = new System.Windows.Forms.ComboBox();
            this.lbl_cboMask = new System.Windows.Forms.Label();
            this.cboMask = new System.Windows.Forms.ComboBox();
            this.lbl_numCellSize = new System.Windows.Forms.Label();
            this.numCellSize = new System.Windows.Forms.NumericUpDown();
            this.lbl_cboCRS = new System.Windows.Forms.Label();
            this.cboCRS = new System.Windows.Forms.ComboBox();
            this.lbl_cboSnapRaster = new System.Windows.Forms.Label();
            this.cboSnapRaster = new System.Windows.Forms.ComboBox();
            this.grpResult = new System.Windows.Forms.GroupBox();
            this.fldResult = new System.Windows.Forms.TableLayoutPanel();
            this.lbl_txtFolderFlow = new System.Windows.Forms.Label();
            this.txtFolderFlow = new System.Windows.Forms.FlowLayoutPanel();
            this.txtFolder = new System.Windows.Forms.TextBox();
            this.btnBrowse = new System.Windows.Forms.Button();
            this.grpCalc = new System.Windows.Forms.GroupBox();
            this.fldCalc = new System.Windows.Forms.TableLayoutPanel();
            this.lbl_txtXmin = new System.Windows.Forms.Label();
            this.txtXmin = new System.Windows.Forms.TextBox();
            this.lbl_txtXmax = new System.Windows.Forms.Label();
            this.txtXmax = new System.Windows.Forms.TextBox();
            this.lbl_txtYmin = new System.Windows.Forms.Label();
            this.txtYmin = new System.Windows.Forms.TextBox();
            this.lbl_txtYmax = new System.Windows.Forms.Label();
            this.txtYmax = new System.Windows.Forms.TextBox();
            this.lbl_txtRowCol = new System.Windows.Forms.Label();
            this.txtRowCol = new System.Windows.Forms.TextBox();
            this.lbl_txtCellCount = new System.Windows.Forms.Label();
            this.txtCellCount = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.numCellSize)).BeginInit();
            this.pnlBtn.SuspendLayout();
            this.pnlBtnL.SuspendLayout();
            this.pnlBtnR.SuspendLayout();
            this.grpExtent.SuspendLayout();
            this.fldExtent.SuspendLayout();
            this.grpResult.SuspendLayout();
            this.fldResult.SuspendLayout();
            this.txtFolderFlow.SuspendLayout();
            this.grpCalc.SuspendLayout();
            this.fldCalc.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlBtn
            // 
            this.pnlBtn.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBtn.Size = new System.Drawing.Size(640, 46);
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
            this.pnlBtnL.Size = new System.Drawing.Size(106, 27);
            this.pnlBtnL.TabIndex = 0;
            this.pnlBtnL.Controls.Add(this.btnDefault);
            // 
            // btnDefault
            // 
            this.btnDefault.Size = new System.Drawing.Size(88, 28);
            this.btnDefault.Text = "Mặc định";
            this.btnDefault.UseVisualStyleBackColor = true;
            this.btnDefault.TabIndex = 0;
            // 
            // pnlBtnR
            // 
            this.pnlBtnR.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBtnR.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.pnlBtnR.WrapContents = false;
            this.pnlBtnR.Padding = new System.Windows.Forms.Padding(0, 8, 8, 0);
            this.pnlBtnR.Size = new System.Drawing.Size(300, 27);
            this.pnlBtnR.TabIndex = 1;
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
            this.btnCancel.Text = "Đóng";
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.TabIndex = 1;
            // 
            // grpExtent
            // 
            this.grpExtent.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpExtent.Size = new System.Drawing.Size(640, 201);
            this.grpExtent.TabStop = false;
            this.grpExtent.Text = "Phạm vi và lưới";
            this.grpExtent.TabIndex = 1;
            this.grpExtent.Controls.Add(this.fldExtent);
            // 
            // fldExtent
            // 
            this.fldExtent.Dock = System.Windows.Forms.DockStyle.Top;
            this.fldExtent.ColumnCount = 2;
            this.fldExtent.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 140F));
            this.fldExtent.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.fldExtent.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.fldExtent.RowCount = 5;
            this.fldExtent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldExtent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldExtent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldExtent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldExtent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldExtent.Size = new System.Drawing.Size(400, 171);
            this.fldExtent.TabIndex = 0;
            this.fldExtent.Controls.Add(this.lbl_cboExtent, 0, 0);
            this.fldExtent.Controls.Add(this.cboExtent, 1, 0);
            this.fldExtent.Controls.Add(this.lbl_cboMask, 0, 1);
            this.fldExtent.Controls.Add(this.cboMask, 1, 1);
            this.fldExtent.Controls.Add(this.lbl_cboSnapRaster, 0, 2);
            this.fldExtent.Controls.Add(this.cboSnapRaster, 1, 2);
            this.fldExtent.Controls.Add(this.lbl_numCellSize, 0, 3);
            this.fldExtent.Controls.Add(this.numCellSize, 1, 3);
            this.fldExtent.Controls.Add(this.lbl_cboCRS, 0, 4);
            this.fldExtent.Controls.Add(this.cboCRS, 1, 4);
            // 
            // lbl_cboExtent
            // 
            this.lbl_cboExtent.AutoSize = true;
            this.lbl_cboExtent.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_cboExtent.Size = new System.Drawing.Size(40, 15);
            this.lbl_cboExtent.Text = "Lớp phạm vi (Extent) *";
            this.lbl_cboExtent.TabIndex = 0;
            // 
            // cboExtent
            // 
            this.cboExtent.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cboExtent.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboExtent.FormattingEnabled = true;
            this.cboExtent.Items.AddRange(new object[] {
            "RanhGioiNghienCuu",
            "DEM_30m"});
            this.cboExtent.SelectedIndex = 0;
            this.cboExtent.Size = new System.Drawing.Size(121, 23);
            this.cboExtent.TabIndex = 1;
            // 
            // lbl_cboMask
            // 
            this.lbl_cboMask.AutoSize = true;
            this.lbl_cboMask.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_cboMask.Size = new System.Drawing.Size(40, 15);
            this.lbl_cboMask.Text = "Lớp mặt nạ (Mask) *";
            this.lbl_cboMask.TabIndex = 2;
            // 
            // cboMask
            // 
            this.cboMask.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cboMask.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMask.FormattingEnabled = true;
            this.cboMask.Items.AddRange(new object[] {
            "RanhGioiNghienCuu",
            "(Không dùng mặt nạ)"});
            this.cboMask.SelectedIndex = 0;
            this.cboMask.Size = new System.Drawing.Size(121, 23);
            this.cboMask.TabIndex = 3;
            // 
            // lbl_cboSnapRaster
            // 
            this.lbl_cboSnapRaster.AutoSize = true;
            this.lbl_cboSnapRaster.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_cboSnapRaster.Size = new System.Drawing.Size(40, 15);
            this.lbl_cboSnapRaster.Text = "Raster căn lưới (Snap)";
            this.lbl_cboSnapRaster.TabIndex = 4;
            // 
            // cboSnapRaster
            // 
            this.cboSnapRaster.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cboSnapRaster.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSnapRaster.FormattingEnabled = true;
            this.cboSnapRaster.Size = new System.Drawing.Size(121, 23);
            this.cboSnapRaster.TabIndex = 5;
            // 
            // lbl_numCellSize
            // 
            this.lbl_numCellSize.AutoSize = true;
            this.lbl_numCellSize.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_numCellSize.Size = new System.Drawing.Size(40, 15);
            this.lbl_numCellSize.Text = "Kích thước ô (m) *";
            this.lbl_numCellSize.TabIndex = 4;
            // 
            // numCellSize
            // 
            this.numCellSize.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.numCellSize.DecimalPlaces = 1;
            this.numCellSize.Maximum = new decimal(new int[] {10000, 0, 0, 0});
            this.numCellSize.Minimum = new decimal(new int[] {0, 0, 0, 0});
            this.numCellSize.Size = new System.Drawing.Size(110, 23);
            this.numCellSize.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numCellSize.Value = new decimal(new int[] {30, 0, 0, 0});
            this.numCellSize.TabIndex = 5;
            // 
            // lbl_cboCRS
            // 
            this.lbl_cboCRS.AutoSize = true;
            this.lbl_cboCRS.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_cboCRS.Size = new System.Drawing.Size(40, 15);
            this.lbl_cboCRS.Text = "Hệ tọa độ *";
            this.lbl_cboCRS.TabIndex = 6;
            // 
            // cboCRS
            // 
            this.cboCRS.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cboCRS.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCRS.FormattingEnabled = true;
            this.cboCRS.Items.AddRange(new object[] {
            "VN-2000 / UTM 48N (EPSG:3405)",
            "VN-2000 / UTM 49N (EPSG:3406)",
            "WGS 84 / UTM 48N (EPSG:32648)",
            "WGS 84 (EPSG:4326) – hệ địa lý, không dùng được"});
            this.cboCRS.SelectedIndex = 0;
            this.cboCRS.Size = new System.Drawing.Size(121, 23);
            this.cboCRS.TabIndex = 7;
            // 
            // grpResult
            // 
            this.grpResult.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpResult.Size = new System.Drawing.Size(640, 88);
            this.grpResult.TabStop = false;
            this.grpResult.Text = "Thư mục kết quả";
            this.grpResult.TabIndex = 2;
            this.grpResult.Controls.Add(this.fldResult);
            // 
            // fldResult
            // 
            this.fldResult.Dock = System.Windows.Forms.DockStyle.Top;
            this.fldResult.ColumnCount = 2;
            this.fldResult.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 140F));
            this.fldResult.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.fldResult.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.fldResult.RowCount = 1;
            this.fldResult.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.fldResult.Size = new System.Drawing.Size(400, 58);
            this.fldResult.TabIndex = 0;
            this.fldResult.Controls.Add(this.lbl_txtFolderFlow, 0, 0);
            this.fldResult.Controls.Add(this.txtFolderFlow, 1, 0);
            // 
            // lbl_txtFolderFlow
            // 
            this.lbl_txtFolderFlow.AutoSize = true;
            this.lbl_txtFolderFlow.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_txtFolderFlow.Size = new System.Drawing.Size(40, 15);
            this.lbl_txtFolderFlow.Text = "Thư mục *";
            this.lbl_txtFolderFlow.TabIndex = 0;
            // 
            // txtFolderFlow
            // 
            this.txtFolderFlow.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtFolderFlow.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
            this.txtFolderFlow.WrapContents = false;
            this.txtFolderFlow.Size = new System.Drawing.Size(300, 34);
            this.txtFolderFlow.TabIndex = 1;
            this.txtFolderFlow.Controls.Add(this.txtFolder);
            this.txtFolderFlow.Controls.Add(this.btnBrowse);
            // 
            // txtFolder
            // 
            this.txtFolder.Size = new System.Drawing.Size(330, 23);
            this.txtFolder.Text = "D:\\CuuHoLu\\KetQua";
            this.txtFolder.TabIndex = 0;
            // 
            // btnBrowse
            // 
            this.btnBrowse.Size = new System.Drawing.Size(80, 28);
            this.btnBrowse.Text = "Duyệt…";
            this.btnBrowse.UseVisualStyleBackColor = true;
            this.btnBrowse.TabIndex = 1;
            // 
            // grpCalc
            // 
            this.grpCalc.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpCalc.Size = new System.Drawing.Size(640, 139);
            this.grpCalc.TabStop = false;
            this.grpCalc.Text = "Lưới phân tích tính được (chỉ đọc)";
            this.grpCalc.TabIndex = 3;
            this.grpCalc.Controls.Add(this.fldCalc);
            // 
            // fldCalc
            // 
            this.fldCalc.Dock = System.Windows.Forms.DockStyle.Top;
            this.fldCalc.ColumnCount = 4;
            this.fldCalc.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 140F));
            this.fldCalc.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.fldCalc.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 90F));
            this.fldCalc.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.fldCalc.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.fldCalc.RowCount = 3;
            this.fldCalc.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldCalc.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldCalc.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldCalc.Size = new System.Drawing.Size(400, 109);
            this.fldCalc.TabIndex = 0;
            this.fldCalc.Controls.Add(this.lbl_txtXmin, 0, 0);
            this.fldCalc.Controls.Add(this.txtXmin, 1, 0);
            this.fldCalc.Controls.Add(this.lbl_txtXmax, 2, 0);
            this.fldCalc.Controls.Add(this.txtXmax, 3, 0);
            this.fldCalc.Controls.Add(this.lbl_txtYmin, 0, 1);
            this.fldCalc.Controls.Add(this.txtYmin, 1, 1);
            this.fldCalc.Controls.Add(this.lbl_txtYmax, 2, 1);
            this.fldCalc.Controls.Add(this.txtYmax, 3, 1);
            this.fldCalc.Controls.Add(this.lbl_txtRowCol, 0, 2);
            this.fldCalc.Controls.Add(this.txtRowCol, 1, 2);
            this.fldCalc.Controls.Add(this.lbl_txtCellCount, 2, 2);
            this.fldCalc.Controls.Add(this.txtCellCount, 3, 2);
            // 
            // lbl_txtXmin
            // 
            this.lbl_txtXmin.AutoSize = true;
            this.lbl_txtXmin.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_txtXmin.Size = new System.Drawing.Size(40, 15);
            this.lbl_txtXmin.Text = "X nhỏ nhất";
            this.lbl_txtXmin.TabIndex = 0;
            // 
            // txtXmin
            // 
            this.txtXmin.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtXmin.ReadOnly = true;
            this.txtXmin.Size = new System.Drawing.Size(100, 23);
            this.txtXmin.Text = "560.120,50";
            this.txtXmin.TabIndex = 1;
            // 
            // lbl_txtXmax
            // 
            this.lbl_txtXmax.AutoSize = true;
            this.lbl_txtXmax.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_txtXmax.Size = new System.Drawing.Size(40, 15);
            this.lbl_txtXmax.Text = "X lớn nhất";
            this.lbl_txtXmax.TabIndex = 2;
            // 
            // txtXmax
            // 
            this.txtXmax.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtXmax.ReadOnly = true;
            this.txtXmax.Size = new System.Drawing.Size(100, 23);
            this.txtXmax.Text = "612.884,70";
            this.txtXmax.TabIndex = 3;
            // 
            // lbl_txtYmin
            // 
            this.lbl_txtYmin.AutoSize = true;
            this.lbl_txtYmin.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_txtYmin.Size = new System.Drawing.Size(40, 15);
            this.lbl_txtYmin.Text = "Y nhỏ nhất";
            this.lbl_txtYmin.TabIndex = 4;
            // 
            // txtYmin
            // 
            this.txtYmin.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtYmin.ReadOnly = true;
            this.txtYmin.Size = new System.Drawing.Size(100, 23);
            this.txtYmin.Text = "2.301.004,20";
            this.txtYmin.TabIndex = 5;
            // 
            // lbl_txtYmax
            // 
            this.lbl_txtYmax.AutoSize = true;
            this.lbl_txtYmax.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_txtYmax.Size = new System.Drawing.Size(40, 15);
            this.lbl_txtYmax.Text = "Y lớn nhất";
            this.lbl_txtYmax.TabIndex = 6;
            // 
            // txtYmax
            // 
            this.txtYmax.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtYmax.ReadOnly = true;
            this.txtYmax.Size = new System.Drawing.Size(100, 23);
            this.txtYmax.Text = "2.350.120,90";
            this.txtYmax.TabIndex = 7;
            // 
            // lbl_txtRowCol
            // 
            this.lbl_txtRowCol.AutoSize = true;
            this.lbl_txtRowCol.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_txtRowCol.Size = new System.Drawing.Size(40, 15);
            this.lbl_txtRowCol.Text = "Số hàng × cột";
            this.lbl_txtRowCol.TabIndex = 8;
            // 
            // txtRowCol
            // 
            this.txtRowCol.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtRowCol.ReadOnly = true;
            this.txtRowCol.Size = new System.Drawing.Size(100, 23);
            this.txtRowCol.Text = "1.640 × 1.850";
            this.txtRowCol.TabIndex = 9;
            // 
            // lbl_txtCellCount
            // 
            this.lbl_txtCellCount.AutoSize = true;
            this.lbl_txtCellCount.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_txtCellCount.Size = new System.Drawing.Size(40, 15);
            this.lbl_txtCellCount.Text = "Số ô";
            this.lbl_txtCellCount.TabIndex = 10;
            // 
            // txtCellCount
            // 
            this.txtCellCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtCellCount.ReadOnly = true;
            this.txtCellCount.Size = new System.Drawing.Size(100, 23);
            this.txtCellCount.Text = "3.034.000";
            this.txtCellCount.TabIndex = 11;
            // 
            // FrmAnalysisEnvironment
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(640, 474);
            this.Controls.Add(this.grpCalc);
            this.Controls.Add(this.grpResult);
            this.Controls.Add(this.grpExtent);
            this.Controls.Add(this.pnlBtn);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.AcceptButton = this.btnOk;
            this.CancelButton = this.btnCancel;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Name = "FrmAnalysisEnvironment";
            this.Text = "Môi trường phân tích Raster";
            this.pnlBtn.ResumeLayout(false);
            this.pnlBtn.PerformLayout();
            this.pnlBtnL.ResumeLayout(false);
            this.pnlBtnL.PerformLayout();
            this.pnlBtnR.ResumeLayout(false);
            this.pnlBtnR.PerformLayout();
            this.grpExtent.ResumeLayout(false);
            this.grpExtent.PerformLayout();
            this.fldExtent.ResumeLayout(false);
            this.fldExtent.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCellSize)).EndInit();
            this.grpResult.ResumeLayout(false);
            this.grpResult.PerformLayout();
            this.fldResult.ResumeLayout(false);
            this.fldResult.PerformLayout();
            this.txtFolderFlow.ResumeLayout(false);
            this.txtFolderFlow.PerformLayout();
            this.grpCalc.ResumeLayout(false);
            this.grpCalc.PerformLayout();
            this.fldCalc.ResumeLayout(false);
            this.fldCalc.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlBtn;
        private System.Windows.Forms.FlowLayoutPanel pnlBtnL;
        private System.Windows.Forms.Button btnDefault;
        private System.Windows.Forms.FlowLayoutPanel pnlBtnR;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.GroupBox grpExtent;
        private System.Windows.Forms.TableLayoutPanel fldExtent;
        private System.Windows.Forms.Label lbl_cboExtent;
        private System.Windows.Forms.ComboBox cboExtent;
        private System.Windows.Forms.Label lbl_cboMask;
        private System.Windows.Forms.ComboBox cboMask;
        private System.Windows.Forms.Label lbl_numCellSize;
        private System.Windows.Forms.NumericUpDown numCellSize;
        private System.Windows.Forms.Label lbl_cboCRS;
        private System.Windows.Forms.ComboBox cboCRS;
        private System.Windows.Forms.Label lbl_cboSnapRaster;
        private System.Windows.Forms.ComboBox cboSnapRaster;
        private System.Windows.Forms.GroupBox grpResult;
        private System.Windows.Forms.TableLayoutPanel fldResult;
        private System.Windows.Forms.Label lbl_txtFolderFlow;
        private System.Windows.Forms.FlowLayoutPanel txtFolderFlow;
        private System.Windows.Forms.TextBox txtFolder;
        private System.Windows.Forms.Button btnBrowse;
        private System.Windows.Forms.GroupBox grpCalc;
        private System.Windows.Forms.TableLayoutPanel fldCalc;
        private System.Windows.Forms.Label lbl_txtXmin;
        private System.Windows.Forms.TextBox txtXmin;
        private System.Windows.Forms.Label lbl_txtXmax;
        private System.Windows.Forms.TextBox txtXmax;
        private System.Windows.Forms.Label lbl_txtYmin;
        private System.Windows.Forms.TextBox txtYmin;
        private System.Windows.Forms.Label lbl_txtYmax;
        private System.Windows.Forms.TextBox txtYmax;
        private System.Windows.Forms.Label lbl_txtRowCol;
        private System.Windows.Forms.TextBox txtRowCol;
        private System.Windows.Forms.Label lbl_txtCellCount;
        private System.Windows.Forms.TextBox txtCellCount;
    }
}
