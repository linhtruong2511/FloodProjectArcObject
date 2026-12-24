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
            this.pnlBtnR = new System.Windows.Forms.FlowLayoutPanel();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnOk = new System.Windows.Forms.Button();
            this.pnlBtnL = new System.Windows.Forms.FlowLayoutPanel();
            this.btnDefault = new System.Windows.Forms.Button();
            this.grpExtent = new System.Windows.Forms.GroupBox();
            this.fldExtent = new System.Windows.Forms.TableLayoutPanel();
            this.lbl_cboExtent = new System.Windows.Forms.Label();
            this.cboExtent = new System.Windows.Forms.ComboBox();
            this.lbl_cboMask = new System.Windows.Forms.Label();
            this.cboMask = new System.Windows.Forms.ComboBox();
            this.lbl_cboSnapRaster = new System.Windows.Forms.Label();
            this.cboSnapRaster = new System.Windows.Forms.ComboBox();
            this.lbl_numCellSize = new System.Windows.Forms.Label();
            this.numCellSize = new System.Windows.Forms.NumericUpDown();
            this.lbl_cboCRS = new System.Windows.Forms.Label();
            this.cboCRS = new System.Windows.Forms.ComboBox();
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
            this.pnlBtn.SuspendLayout();
            this.pnlBtnR.SuspendLayout();
            this.pnlBtnL.SuspendLayout();
            this.grpExtent.SuspendLayout();
            this.fldExtent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCellSize)).BeginInit();
            this.grpResult.SuspendLayout();
            this.fldResult.SuspendLayout();
            this.txtFolderFlow.SuspendLayout();
            this.grpCalc.SuspendLayout();
            this.fldCalc.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlBtn
            // 
            this.pnlBtn.Controls.Add(this.pnlBtnR);
            this.pnlBtn.Controls.Add(this.pnlBtnL);
            this.pnlBtn.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBtn.Location = new System.Drawing.Point(0, 428);
            this.pnlBtn.Name = "pnlBtn";
            this.pnlBtn.Size = new System.Drawing.Size(640, 46);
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
            this.pnlBtnR.Size = new System.Drawing.Size(534, 46);
            this.pnlBtnR.TabIndex = 1;
            this.pnlBtnR.WrapContents = false;
            // 
            // btnCancel
            // 
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(435, 11);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(88, 28);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "Đóng";
            this.btnCancel.UseVisualStyleBackColor = true;
            // 
            // btnOk
            // 
            this.btnOk.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnOk.Location = new System.Drawing.Point(341, 11);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(88, 28);
            this.btnOk.TabIndex = 0;
            this.btnOk.Text = "Áp dụng";
            this.btnOk.UseVisualStyleBackColor = true;
            // 
            // pnlBtnL
            // 
            this.pnlBtnL.Controls.Add(this.btnDefault);
            this.pnlBtnL.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlBtnL.Location = new System.Drawing.Point(0, 0);
            this.pnlBtnL.Name = "pnlBtnL";
            this.pnlBtnL.Padding = new System.Windows.Forms.Padding(8, 8, 0, 0);
            this.pnlBtnL.Size = new System.Drawing.Size(106, 46);
            this.pnlBtnL.TabIndex = 0;
            this.pnlBtnL.WrapContents = false;
            // 
            // btnDefault
            // 
            this.btnDefault.Location = new System.Drawing.Point(11, 11);
            this.btnDefault.Name = "btnDefault";
            this.btnDefault.Size = new System.Drawing.Size(88, 28);
            this.btnDefault.TabIndex = 0;
            this.btnDefault.Text = "Mặc định";
            this.btnDefault.UseVisualStyleBackColor = true;
            // 
            // grpExtent
            // 
            this.grpExtent.Controls.Add(this.fldExtent);
            this.grpExtent.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpExtent.Location = new System.Drawing.Point(0, 0);
            this.grpExtent.Name = "grpExtent";
            this.grpExtent.Size = new System.Drawing.Size(640, 201);
            this.grpExtent.TabIndex = 1;
            this.grpExtent.TabStop = false;
            this.grpExtent.Text = "Phạm vi và lưới";
            // 
            // fldExtent
            // 
            this.fldExtent.ColumnCount = 2;
            this.fldExtent.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 140F));
            this.fldExtent.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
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
            this.fldExtent.Dock = System.Windows.Forms.DockStyle.Top;
            this.fldExtent.Location = new System.Drawing.Point(3, 19);
            this.fldExtent.Name = "fldExtent";
            this.fldExtent.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.fldExtent.RowCount = 5;
            this.fldExtent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldExtent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldExtent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldExtent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldExtent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldExtent.Size = new System.Drawing.Size(634, 171);
            this.fldExtent.TabIndex = 0;
            // 
            // lbl_cboExtent
            // 
            this.lbl_cboExtent.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_cboExtent.AutoSize = true;
            this.lbl_cboExtent.Location = new System.Drawing.Point(13, 16);
            this.lbl_cboExtent.Name = "lbl_cboExtent";
            this.lbl_cboExtent.Size = new System.Drawing.Size(124, 15);
            this.lbl_cboExtent.TabIndex = 0;
            this.lbl_cboExtent.Text = "Lớp phạm vi (Extent) *";
            // 
            // cboExtent
            // 
            this.cboExtent.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cboExtent.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboExtent.FormattingEnabled = true;
            this.cboExtent.Items.AddRange(new object[] {
            "RanhGioiNghienCuu",
            "DEM_30m"});
            this.cboExtent.Location = new System.Drawing.Point(153, 13);
            this.cboExtent.Name = "cboExtent";
            this.cboExtent.Size = new System.Drawing.Size(468, 23);
            this.cboExtent.TabIndex = 1;
            // 
            // lbl_cboMask
            // 
            this.lbl_cboMask.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_cboMask.AutoSize = true;
            this.lbl_cboMask.Location = new System.Drawing.Point(13, 47);
            this.lbl_cboMask.Name = "lbl_cboMask";
            this.lbl_cboMask.Size = new System.Drawing.Size(114, 15);
            this.lbl_cboMask.TabIndex = 2;
            this.lbl_cboMask.Text = "Lớp mặt nạ (Mask) *";
            // 
            // cboMask
            // 
            this.cboMask.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cboMask.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMask.FormattingEnabled = true;
            this.cboMask.Items.AddRange(new object[] {
            "RanhGioiNghienCuu",
            "(Không dùng mặt nạ)"});
            this.cboMask.Location = new System.Drawing.Point(153, 44);
            this.cboMask.Name = "cboMask";
            this.cboMask.Size = new System.Drawing.Size(468, 23);
            this.cboMask.TabIndex = 3;
            // 
            // lbl_cboSnapRaster
            // 
            this.lbl_cboSnapRaster.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_cboSnapRaster.AutoSize = true;
            this.lbl_cboSnapRaster.Location = new System.Drawing.Point(13, 78);
            this.lbl_cboSnapRaster.Name = "lbl_cboSnapRaster";
            this.lbl_cboSnapRaster.Size = new System.Drawing.Size(121, 15);
            this.lbl_cboSnapRaster.TabIndex = 4;
            this.lbl_cboSnapRaster.Text = "Raster căn lưới (Snap)";
            // 
            // cboSnapRaster
            // 
            this.cboSnapRaster.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cboSnapRaster.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSnapRaster.FormattingEnabled = true;
            this.cboSnapRaster.Location = new System.Drawing.Point(153, 75);
            this.cboSnapRaster.Name = "cboSnapRaster";
            this.cboSnapRaster.Size = new System.Drawing.Size(468, 23);
            this.cboSnapRaster.TabIndex = 5;
            // 
            // lbl_numCellSize
            // 
            this.lbl_numCellSize.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_numCellSize.AutoSize = true;
            this.lbl_numCellSize.Location = new System.Drawing.Point(13, 109);
            this.lbl_numCellSize.Name = "lbl_numCellSize";
            this.lbl_numCellSize.Size = new System.Drawing.Size(104, 15);
            this.lbl_numCellSize.TabIndex = 4;
            this.lbl_numCellSize.Text = "Kích thước ô (m) *";
            // 
            // numCellSize
            // 
            this.numCellSize.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.numCellSize.DecimalPlaces = 1;
            this.numCellSize.Location = new System.Drawing.Point(153, 105);
            this.numCellSize.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.numCellSize.Name = "numCellSize";
            this.numCellSize.Size = new System.Drawing.Size(110, 23);
            this.numCellSize.TabIndex = 5;
            this.numCellSize.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numCellSize.Value = new decimal(new int[] {
            30,
            0,
            0,
            0});
            // 
            // lbl_cboCRS
            // 
            this.lbl_cboCRS.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_cboCRS.AutoSize = true;
            this.lbl_cboCRS.Location = new System.Drawing.Point(13, 140);
            this.lbl_cboCRS.Name = "lbl_cboCRS";
            this.lbl_cboCRS.Size = new System.Drawing.Size(67, 15);
            this.lbl_cboCRS.TabIndex = 6;
            this.lbl_cboCRS.Text = "Hệ tọa độ *";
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
            this.cboCRS.Location = new System.Drawing.Point(153, 137);
            this.cboCRS.Name = "cboCRS";
            this.cboCRS.Size = new System.Drawing.Size(468, 23);
            this.cboCRS.TabIndex = 7;
            // 
            // grpResult
            // 
            this.grpResult.Controls.Add(this.fldResult);
            this.grpResult.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpResult.Location = new System.Drawing.Point(0, 201);
            this.grpResult.Name = "grpResult";
            this.grpResult.Size = new System.Drawing.Size(640, 88);
            this.grpResult.TabIndex = 2;
            this.grpResult.TabStop = false;
            this.grpResult.Text = "Thư mục kết quả";
            // 
            // fldResult
            // 
            this.fldResult.ColumnCount = 2;
            this.fldResult.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 140F));
            this.fldResult.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.fldResult.Controls.Add(this.lbl_txtFolderFlow, 0, 0);
            this.fldResult.Controls.Add(this.txtFolderFlow, 1, 0);
            this.fldResult.Dock = System.Windows.Forms.DockStyle.Top;
            this.fldResult.Location = new System.Drawing.Point(3, 19);
            this.fldResult.Name = "fldResult";
            this.fldResult.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.fldResult.RowCount = 1;
            this.fldResult.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.fldResult.Size = new System.Drawing.Size(634, 58);
            this.fldResult.TabIndex = 0;
            // 
            // lbl_txtFolderFlow
            // 
            this.lbl_txtFolderFlow.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_txtFolderFlow.AutoSize = true;
            this.lbl_txtFolderFlow.Location = new System.Drawing.Point(13, 21);
            this.lbl_txtFolderFlow.Name = "lbl_txtFolderFlow";
            this.lbl_txtFolderFlow.Size = new System.Drawing.Size(63, 15);
            this.lbl_txtFolderFlow.TabIndex = 0;
            this.lbl_txtFolderFlow.Text = "Thư mục *";
            // 
            // txtFolderFlow
            // 
            this.txtFolderFlow.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtFolderFlow.Controls.Add(this.txtFolder);
            this.txtFolderFlow.Controls.Add(this.btnBrowse);
            this.txtFolderFlow.Location = new System.Drawing.Point(153, 12);
            this.txtFolderFlow.Name = "txtFolderFlow";
            this.txtFolderFlow.Size = new System.Drawing.Size(468, 34);
            this.txtFolderFlow.TabIndex = 1;
            this.txtFolderFlow.WrapContents = false;
            // 
            // txtFolder
            // 
            this.txtFolder.Location = new System.Drawing.Point(3, 3);
            this.txtFolder.Name = "txtFolder";
            this.txtFolder.Size = new System.Drawing.Size(330, 23);
            this.txtFolder.TabIndex = 0;
            this.txtFolder.Text = "D:\\CuuHoLu\\KetQua";
            // 
            // btnBrowse
            // 
            this.btnBrowse.Location = new System.Drawing.Point(339, 3);
            this.btnBrowse.Name = "btnBrowse";
            this.btnBrowse.Size = new System.Drawing.Size(80, 28);
            this.btnBrowse.TabIndex = 1;
            this.btnBrowse.Text = "Duyệt…";
            this.btnBrowse.UseVisualStyleBackColor = true;
            // 
            // grpCalc
            // 
            this.grpCalc.Controls.Add(this.fldCalc);
            this.grpCalc.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpCalc.Location = new System.Drawing.Point(0, 289);
            this.grpCalc.Name = "grpCalc";
            this.grpCalc.Size = new System.Drawing.Size(640, 139);
            this.grpCalc.TabIndex = 3;
            this.grpCalc.TabStop = false;
            this.grpCalc.Text = "Lưới phân tích tính được (chỉ đọc)";
            // 
            // fldCalc
            // 
            this.fldCalc.ColumnCount = 4;
            this.fldCalc.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 140F));
            this.fldCalc.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.fldCalc.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 90F));
            this.fldCalc.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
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
            this.fldCalc.Dock = System.Windows.Forms.DockStyle.Top;
            this.fldCalc.Location = new System.Drawing.Point(3, 19);
            this.fldCalc.Name = "fldCalc";
            this.fldCalc.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.fldCalc.RowCount = 3;
            this.fldCalc.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldCalc.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldCalc.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldCalc.Size = new System.Drawing.Size(634, 109);
            this.fldCalc.TabIndex = 0;
            // 
            // lbl_txtXmin
            // 
            this.lbl_txtXmin.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_txtXmin.AutoSize = true;
            this.lbl_txtXmin.Location = new System.Drawing.Point(13, 16);
            this.lbl_txtXmin.Name = "lbl_txtXmin";
            this.lbl_txtXmin.Size = new System.Drawing.Size(65, 15);
            this.lbl_txtXmin.TabIndex = 0;
            this.lbl_txtXmin.Text = "X nhỏ nhất";
            // 
            // txtXmin
            // 
            this.txtXmin.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtXmin.Location = new System.Drawing.Point(153, 12);
            this.txtXmin.Name = "txtXmin";
            this.txtXmin.ReadOnly = true;
            this.txtXmin.Size = new System.Drawing.Size(186, 23);
            this.txtXmin.TabIndex = 1;
            this.txtXmin.Text = "560.120,50";
            // 
            // lbl_txtXmax
            // 
            this.lbl_txtXmax.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_txtXmax.AutoSize = true;
            this.lbl_txtXmax.Location = new System.Drawing.Point(345, 16);
            this.lbl_txtXmax.Name = "lbl_txtXmax";
            this.lbl_txtXmax.Size = new System.Drawing.Size(61, 15);
            this.lbl_txtXmax.TabIndex = 2;
            this.lbl_txtXmax.Text = "X lớn nhất";
            // 
            // txtXmax
            // 
            this.txtXmax.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtXmax.Location = new System.Drawing.Point(435, 12);
            this.txtXmax.Name = "txtXmax";
            this.txtXmax.ReadOnly = true;
            this.txtXmax.Size = new System.Drawing.Size(186, 23);
            this.txtXmax.TabIndex = 3;
            this.txtXmax.Text = "612.884,70";
            // 
            // lbl_txtYmin
            // 
            this.lbl_txtYmin.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_txtYmin.AutoSize = true;
            this.lbl_txtYmin.Location = new System.Drawing.Point(13, 47);
            this.lbl_txtYmin.Name = "lbl_txtYmin";
            this.lbl_txtYmin.Size = new System.Drawing.Size(65, 15);
            this.lbl_txtYmin.TabIndex = 4;
            this.lbl_txtYmin.Text = "Y nhỏ nhất";
            // 
            // txtYmin
            // 
            this.txtYmin.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtYmin.Location = new System.Drawing.Point(153, 43);
            this.txtYmin.Name = "txtYmin";
            this.txtYmin.ReadOnly = true;
            this.txtYmin.Size = new System.Drawing.Size(186, 23);
            this.txtYmin.TabIndex = 5;
            this.txtYmin.Text = "2.301.004,20";
            // 
            // lbl_txtYmax
            // 
            this.lbl_txtYmax.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_txtYmax.AutoSize = true;
            this.lbl_txtYmax.Location = new System.Drawing.Point(345, 47);
            this.lbl_txtYmax.Name = "lbl_txtYmax";
            this.lbl_txtYmax.Size = new System.Drawing.Size(61, 15);
            this.lbl_txtYmax.TabIndex = 6;
            this.lbl_txtYmax.Text = "Y lớn nhất";
            // 
            // txtYmax
            // 
            this.txtYmax.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtYmax.Location = new System.Drawing.Point(435, 43);
            this.txtYmax.Name = "txtYmax";
            this.txtYmax.ReadOnly = true;
            this.txtYmax.Size = new System.Drawing.Size(186, 23);
            this.txtYmax.TabIndex = 7;
            this.txtYmax.Text = "2.350.120,90";
            // 
            // lbl_txtRowCol
            // 
            this.lbl_txtRowCol.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_txtRowCol.AutoSize = true;
            this.lbl_txtRowCol.Location = new System.Drawing.Point(13, 78);
            this.lbl_txtRowCol.Name = "lbl_txtRowCol";
            this.lbl_txtRowCol.Size = new System.Drawing.Size(81, 15);
            this.lbl_txtRowCol.TabIndex = 8;
            this.lbl_txtRowCol.Text = "Số hàng × cột";
            // 
            // txtRowCol
            // 
            this.txtRowCol.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtRowCol.Location = new System.Drawing.Point(153, 74);
            this.txtRowCol.Name = "txtRowCol";
            this.txtRowCol.ReadOnly = true;
            this.txtRowCol.Size = new System.Drawing.Size(186, 23);
            this.txtRowCol.TabIndex = 9;
            this.txtRowCol.Text = "1.640 × 1.850";
            // 
            // lbl_txtCellCount
            // 
            this.lbl_txtCellCount.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_txtCellCount.AutoSize = true;
            this.lbl_txtCellCount.Location = new System.Drawing.Point(345, 78);
            this.lbl_txtCellCount.Name = "lbl_txtCellCount";
            this.lbl_txtCellCount.Size = new System.Drawing.Size(30, 15);
            this.lbl_txtCellCount.TabIndex = 10;
            this.lbl_txtCellCount.Text = "Số ô";
            // 
            // txtCellCount
            // 
            this.txtCellCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtCellCount.Location = new System.Drawing.Point(435, 74);
            this.txtCellCount.Name = "txtCellCount";
            this.txtCellCount.ReadOnly = true;
            this.txtCellCount.Size = new System.Drawing.Size(186, 23);
            this.txtCellCount.TabIndex = 11;
            this.txtCellCount.Text = "3.034.000";
            // 
            // FrmAnalysisEnvironment
            // 
            this.AcceptButton = this.btnOk;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(640, 474);
            this.Controls.Add(this.grpCalc);
            this.Controls.Add(this.grpResult);
            this.Controls.Add(this.grpExtent);
            this.Controls.Add(this.pnlBtn);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmAnalysisEnvironment";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Môi trường phân tích Raster";
            this.pnlBtn.ResumeLayout(false);
            this.pnlBtnR.ResumeLayout(false);
            this.pnlBtnL.ResumeLayout(false);
            this.grpExtent.ResumeLayout(false);
            this.fldExtent.ResumeLayout(false);
            this.fldExtent.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCellSize)).EndInit();
            this.grpResult.ResumeLayout(false);
            this.fldResult.ResumeLayout(false);
            this.fldResult.PerformLayout();
            this.txtFolderFlow.ResumeLayout(false);
            this.txtFolderFlow.PerformLayout();
            this.grpCalc.ResumeLayout(false);
            this.fldCalc.ResumeLayout(false);
            this.fldCalc.PerformLayout();
            this.ResumeLayout(false);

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
