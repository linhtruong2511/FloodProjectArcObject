namespace FloodProject.Forms
{
    partial class FrmLayerInfo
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
            this.grpGeneral = new System.Windows.Forms.GroupBox();
            this.fldGeneral = new System.Windows.Forms.TableLayoutPanel();
            this.lbl_txtName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lbl_txtSource = new System.Windows.Forms.Label();
            this.txtSource = new System.Windows.Forms.TextBox();
            this.grpVector = new System.Windows.Forms.GroupBox();
            this.fldVector = new System.Windows.Forms.TableLayoutPanel();
            this.lbl_txtGeometry = new System.Windows.Forms.Label();
            this.txtGeometry = new System.Windows.Forms.TextBox();
            this.lbl_txtFeatureCount = new System.Windows.Forms.Label();
            this.txtFeatureCount = new System.Windows.Forms.TextBox();
            this.lbl_txtXmin = new System.Windows.Forms.Label();
            this.txtXmin = new System.Windows.Forms.TextBox();
            this.lbl_txtXmax = new System.Windows.Forms.Label();
            this.txtXmax = new System.Windows.Forms.TextBox();
            this.lbl_txtYmin = new System.Windows.Forms.Label();
            this.txtYmin = new System.Windows.Forms.TextBox();
            this.lbl_txtYmax = new System.Windows.Forms.Label();
            this.txtYmax = new System.Windows.Forms.TextBox();
            this.grpRaster = new System.Windows.Forms.GroupBox();
            this.fldRaster = new System.Windows.Forms.TableLayoutPanel();
            this.lbl_txtRow = new System.Windows.Forms.Label();
            this.txtRow = new System.Windows.Forms.TextBox();
            this.lbl_txtCol = new System.Windows.Forms.Label();
            this.txtCol = new System.Windows.Forms.TextBox();
            this.lbl_txtCellSize = new System.Windows.Forms.Label();
            this.txtCellSize = new System.Windows.Forms.TextBox();
            this.lbl_txtNoData = new System.Windows.Forms.Label();
            this.txtNoData = new System.Windows.Forms.TextBox();
            this.lbl_txtType = new System.Windows.Forms.Label();
            this.txtType = new System.Windows.Forms.TextBox();
            this.lbl_txtUnit = new System.Windows.Forms.Label();
            this.txtUnit = new System.Windows.Forms.TextBox();
            this.grpCRS = new System.Windows.Forms.GroupBox();
            this.fldCRS = new System.Windows.Forms.TableLayoutPanel();
            this.lbl_txtCRS = new System.Windows.Forms.Label();
            this.txtCRS = new System.Windows.Forms.TextBox();
            this.lbl_txtCRSBD = new System.Windows.Forms.Label();
            this.txtCRSBD = new System.Windows.Forms.TextBox();
            this.lblCrsWarning = new System.Windows.Forms.Label();
            this.pnlBtn.SuspendLayout();
            this.pnlBtnR.SuspendLayout();
            this.grpGeneral.SuspendLayout();
            this.fldGeneral.SuspendLayout();
            this.grpVector.SuspendLayout();
            this.fldVector.SuspendLayout();
            this.grpRaster.SuspendLayout();
            this.fldRaster.SuspendLayout();
            this.grpCRS.SuspendLayout();
            this.fldCRS.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlBtn
            // 
            this.pnlBtn.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBtn.Size = new System.Drawing.Size(560, 46);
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
            this.btnOk.Text = "Đóng";
            this.btnOk.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnOk.UseVisualStyleBackColor = true;
            this.btnOk.TabIndex = 0;
            // 
            // grpGeneral
            // 
            this.grpGeneral.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpGeneral.Size = new System.Drawing.Size(560, 108);
            this.grpGeneral.TabStop = false;
            this.grpGeneral.Text = "Thông tin chung";
            this.grpGeneral.TabIndex = 1;
            this.grpGeneral.Controls.Add(this.fldGeneral);
            // 
            // fldGeneral
            // 
            this.fldGeneral.Dock = System.Windows.Forms.DockStyle.Top;
            this.fldGeneral.ColumnCount = 2;
            this.fldGeneral.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.fldGeneral.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.fldGeneral.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.fldGeneral.RowCount = 2;
            this.fldGeneral.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldGeneral.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldGeneral.Size = new System.Drawing.Size(400, 78);
            this.fldGeneral.TabIndex = 0;
            this.fldGeneral.Controls.Add(this.lbl_txtName, 0, 0);
            this.fldGeneral.Controls.Add(this.txtName, 1, 0);
            this.fldGeneral.Controls.Add(this.lbl_txtSource, 0, 1);
            this.fldGeneral.Controls.Add(this.txtSource, 1, 1);
            // 
            // lbl_txtName
            // 
            this.lbl_txtName.AutoSize = true;
            this.lbl_txtName.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_txtName.Size = new System.Drawing.Size(40, 15);
            this.lbl_txtName.Text = "Tên lớp";
            this.lbl_txtName.TabIndex = 0;
            // 
            // txtName
            // 
            this.txtName.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtName.ReadOnly = true;
            this.txtName.Size = new System.Drawing.Size(100, 23);
            this.txtName.Text = "DanCu";
            this.txtName.TabIndex = 1;
            // 
            // lbl_txtSource
            // 
            this.lbl_txtSource.AutoSize = true;
            this.lbl_txtSource.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_txtSource.Size = new System.Drawing.Size(40, 15);
            this.lbl_txtSource.Text = "Nguồn dữ liệu";
            this.lbl_txtSource.TabIndex = 2;
            // 
            // txtSource
            // 
            this.txtSource.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSource.ReadOnly = true;
            this.txtSource.Size = new System.Drawing.Size(100, 23);
            this.txtSource.Text = "D:\\CuuHoLu\\CuuHoLu_Nen.gdb\\DanCu";
            this.txtSource.TabIndex = 3;
            // 
            // grpVector
            // 
            this.grpVector.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpVector.Size = new System.Drawing.Size(560, 170);
            this.grpVector.TabStop = false;
            this.grpVector.Text = "Lớp vector";
            this.grpVector.TabIndex = 2;
            this.grpVector.Controls.Add(this.fldVector);
            // 
            // fldVector
            // 
            this.fldVector.Dock = System.Windows.Forms.DockStyle.Top;
            this.fldVector.ColumnCount = 4;
            this.fldVector.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.fldVector.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.fldVector.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.fldVector.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.fldVector.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.fldVector.RowCount = 4;
            this.fldVector.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldVector.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldVector.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldVector.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldVector.Size = new System.Drawing.Size(400, 140);
            this.fldVector.TabIndex = 0;
            this.fldVector.Controls.Add(this.lbl_txtGeometry, 0, 0);
            this.fldVector.Controls.Add(this.txtGeometry, 1, 0);
            this.fldVector.SetColumnSpan(this.txtGeometry, 3);
            this.fldVector.Controls.Add(this.lbl_txtFeatureCount, 0, 1);
            this.fldVector.Controls.Add(this.txtFeatureCount, 1, 1);
            this.fldVector.SetColumnSpan(this.txtFeatureCount, 3);
            this.fldVector.Controls.Add(this.lbl_txtXmin, 0, 2);
            this.fldVector.Controls.Add(this.txtXmin, 1, 2);
            this.fldVector.Controls.Add(this.lbl_txtXmax, 2, 2);
            this.fldVector.Controls.Add(this.txtXmax, 3, 2);
            this.fldVector.Controls.Add(this.lbl_txtYmin, 0, 3);
            this.fldVector.Controls.Add(this.txtYmin, 1, 3);
            this.fldVector.Controls.Add(this.lbl_txtYmax, 2, 3);
            this.fldVector.Controls.Add(this.txtYmax, 3, 3);
            // 
            // lbl_txtGeometry
            // 
            this.lbl_txtGeometry.AutoSize = true;
            this.lbl_txtGeometry.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_txtGeometry.Size = new System.Drawing.Size(40, 15);
            this.lbl_txtGeometry.Text = "Loại hình học";
            this.lbl_txtGeometry.TabIndex = 0;
            // 
            // txtGeometry
            // 
            this.txtGeometry.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtGeometry.ReadOnly = true;
            this.txtGeometry.Size = new System.Drawing.Size(100, 23);
            this.txtGeometry.Text = "Polygon (đa giác)";
            this.txtGeometry.TabIndex = 1;
            // 
            // lbl_txtFeatureCount
            // 
            this.lbl_txtFeatureCount.AutoSize = true;
            this.lbl_txtFeatureCount.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_txtFeatureCount.Size = new System.Drawing.Size(40, 15);
            this.lbl_txtFeatureCount.Text = "Số đối tượng";
            this.lbl_txtFeatureCount.TabIndex = 2;
            // 
            // txtFeatureCount
            // 
            this.txtFeatureCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtFeatureCount.ReadOnly = true;
            this.txtFeatureCount.Size = new System.Drawing.Size(100, 23);
            this.txtFeatureCount.Text = "12.458";
            this.txtFeatureCount.TabIndex = 3;
            // 
            // lbl_txtXmin
            // 
            this.lbl_txtXmin.AutoSize = true;
            this.lbl_txtXmin.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_txtXmin.Size = new System.Drawing.Size(40, 15);
            this.lbl_txtXmin.Text = "X nhỏ nhất";
            this.lbl_txtXmin.TabIndex = 4;
            // 
            // txtXmin
            // 
            this.txtXmin.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtXmin.ReadOnly = true;
            this.txtXmin.Size = new System.Drawing.Size(100, 23);
            this.txtXmin.Text = "560120,50";
            this.txtXmin.TabIndex = 5;
            // 
            // lbl_txtXmax
            // 
            this.lbl_txtXmax.AutoSize = true;
            this.lbl_txtXmax.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_txtXmax.Size = new System.Drawing.Size(40, 15);
            this.lbl_txtXmax.Text = "X lớn nhất";
            this.lbl_txtXmax.TabIndex = 6;
            // 
            // txtXmax
            // 
            this.txtXmax.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtXmax.ReadOnly = true;
            this.txtXmax.Size = new System.Drawing.Size(100, 23);
            this.txtXmax.Text = "612884,70";
            this.txtXmax.TabIndex = 7;
            // 
            // lbl_txtYmin
            // 
            this.lbl_txtYmin.AutoSize = true;
            this.lbl_txtYmin.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_txtYmin.Size = new System.Drawing.Size(40, 15);
            this.lbl_txtYmin.Text = "Y nhỏ nhất";
            this.lbl_txtYmin.TabIndex = 8;
            // 
            // txtYmin
            // 
            this.txtYmin.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtYmin.ReadOnly = true;
            this.txtYmin.Size = new System.Drawing.Size(100, 23);
            this.txtYmin.Text = "2301004,20";
            this.txtYmin.TabIndex = 9;
            // 
            // lbl_txtYmax
            // 
            this.lbl_txtYmax.AutoSize = true;
            this.lbl_txtYmax.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_txtYmax.Size = new System.Drawing.Size(40, 15);
            this.lbl_txtYmax.Text = "Y lớn nhất";
            this.lbl_txtYmax.TabIndex = 10;
            // 
            // txtYmax
            // 
            this.txtYmax.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtYmax.ReadOnly = true;
            this.txtYmax.Size = new System.Drawing.Size(100, 23);
            this.txtYmax.Text = "2350120,90";
            this.txtYmax.TabIndex = 11;
            // 
            // grpRaster
            // 
            this.grpRaster.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpRaster.Size = new System.Drawing.Size(560, 139);
            this.grpRaster.TabStop = false;
            this.grpRaster.Text = "Lớp raster";
            this.grpRaster.TabIndex = 3;
            this.grpRaster.Controls.Add(this.fldRaster);
            // 
            // fldRaster
            // 
            this.fldRaster.Dock = System.Windows.Forms.DockStyle.Top;
            this.fldRaster.ColumnCount = 4;
            this.fldRaster.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.fldRaster.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.fldRaster.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.fldRaster.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.fldRaster.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.fldRaster.RowCount = 3;
            this.fldRaster.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldRaster.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldRaster.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldRaster.Size = new System.Drawing.Size(400, 109);
            this.fldRaster.TabIndex = 0;
            this.fldRaster.Controls.Add(this.lbl_txtRow, 0, 0);
            this.fldRaster.Controls.Add(this.txtRow, 1, 0);
            this.fldRaster.Controls.Add(this.lbl_txtCol, 2, 0);
            this.fldRaster.Controls.Add(this.txtCol, 3, 0);
            this.fldRaster.Controls.Add(this.lbl_txtCellSize, 0, 1);
            this.fldRaster.Controls.Add(this.txtCellSize, 1, 1);
            this.fldRaster.Controls.Add(this.lbl_txtNoData, 2, 1);
            this.fldRaster.Controls.Add(this.txtNoData, 3, 1);
            this.fldRaster.Controls.Add(this.lbl_txtType, 0, 2);
            this.fldRaster.Controls.Add(this.txtType, 1, 2);
            this.fldRaster.Controls.Add(this.lbl_txtUnit, 2, 2);
            this.fldRaster.Controls.Add(this.txtUnit, 3, 2);
            // 
            // lbl_txtRow
            // 
            this.lbl_txtRow.AutoSize = true;
            this.lbl_txtRow.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_txtRow.Size = new System.Drawing.Size(40, 15);
            this.lbl_txtRow.Text = "Số hàng";
            this.lbl_txtRow.TabIndex = 0;
            // 
            // txtRow
            // 
            this.txtRow.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtRow.ReadOnly = true;
            this.txtRow.Size = new System.Drawing.Size(100, 23);
            this.txtRow.Text = "1.640";
            this.txtRow.TabIndex = 1;
            // 
            // lbl_txtCol
            // 
            this.lbl_txtCol.AutoSize = true;
            this.lbl_txtCol.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_txtCol.Size = new System.Drawing.Size(40, 15);
            this.lbl_txtCol.Text = "Số cột";
            this.lbl_txtCol.TabIndex = 2;
            // 
            // txtCol
            // 
            this.txtCol.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtCol.ReadOnly = true;
            this.txtCol.Size = new System.Drawing.Size(100, 23);
            this.txtCol.Text = "1.850";
            this.txtCol.TabIndex = 3;
            // 
            // lbl_txtCellSize
            // 
            this.lbl_txtCellSize.AutoSize = true;
            this.lbl_txtCellSize.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_txtCellSize.Size = new System.Drawing.Size(40, 15);
            this.lbl_txtCellSize.Text = "Kích thước ô";
            this.lbl_txtCellSize.TabIndex = 4;
            // 
            // txtCellSize
            // 
            this.txtCellSize.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtCellSize.ReadOnly = true;
            this.txtCellSize.Size = new System.Drawing.Size(100, 23);
            this.txtCellSize.Text = "30 × 30 m";
            this.txtCellSize.TabIndex = 5;
            // 
            // lbl_txtNoData
            // 
            this.lbl_txtNoData.AutoSize = true;
            this.lbl_txtNoData.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_txtNoData.Size = new System.Drawing.Size(40, 15);
            this.lbl_txtNoData.Text = "Giá trị NoData";
            this.lbl_txtNoData.TabIndex = 6;
            // 
            // txtNoData
            // 
            this.txtNoData.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtNoData.ReadOnly = true;
            this.txtNoData.Size = new System.Drawing.Size(100, 23);
            this.txtNoData.Text = "-9999";
            this.txtNoData.TabIndex = 7;
            // 
            // lbl_txtType
            // 
            this.lbl_txtType.AutoSize = true;
            this.lbl_txtType.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_txtType.Size = new System.Drawing.Size(40, 15);
            this.lbl_txtType.Text = "Kiểu điểm ảnh";
            this.lbl_txtType.TabIndex = 8;
            // 
            // txtType
            // 
            this.txtType.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtType.ReadOnly = true;
            this.txtType.Size = new System.Drawing.Size(100, 23);
            this.txtType.Text = "Float32, 1 băng";
            this.txtType.TabIndex = 9;
            // 
            // lbl_txtUnit
            // 
            this.lbl_txtUnit.AutoSize = true;
            this.lbl_txtUnit.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_txtUnit.Size = new System.Drawing.Size(40, 15);
            this.lbl_txtUnit.Text = "Đơn vị";
            this.lbl_txtUnit.TabIndex = 10;
            // 
            // txtUnit
            // 
            this.txtUnit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtUnit.ReadOnly = true;
            this.txtUnit.Size = new System.Drawing.Size(100, 23);
            this.txtUnit.Text = "Mét";
            this.txtUnit.TabIndex = 11;
            // 
            // grpCRS
            // 
            this.grpCRS.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpCRS.Size = new System.Drawing.Size(560, 138);
            this.grpCRS.TabStop = false;
            this.grpCRS.Text = "Hệ tọa độ";
            this.grpCRS.TabIndex = 4;
            this.grpCRS.Controls.Add(this.fldCRS);
            // 
            // fldCRS
            // 
            this.fldCRS.Dock = System.Windows.Forms.DockStyle.Top;
            this.fldCRS.ColumnCount = 2;
            this.fldCRS.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 140F));
            this.fldCRS.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.fldCRS.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.fldCRS.RowCount = 3;
            this.fldCRS.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldCRS.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldCRS.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.fldCRS.Size = new System.Drawing.Size(400, 108);
            this.fldCRS.TabIndex = 0;
            this.fldCRS.Controls.Add(this.lbl_txtCRS, 0, 0);
            this.fldCRS.Controls.Add(this.txtCRS, 1, 0);
            this.fldCRS.Controls.Add(this.lbl_txtCRSBD, 0, 1);
            this.fldCRS.Controls.Add(this.txtCRSBD, 1, 1);
            this.fldCRS.Controls.Add(this.lblCrsWarning, 0, 2);
            this.fldCRS.SetColumnSpan(this.lblCrsWarning, 2);
            // 
            // lbl_txtCRS
            // 
            this.lbl_txtCRS.AutoSize = true;
            this.lbl_txtCRS.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_txtCRS.Size = new System.Drawing.Size(40, 15);
            this.lbl_txtCRS.Text = "Hệ tọa độ lớp";
            this.lbl_txtCRS.TabIndex = 0;
            // 
            // txtCRS
            // 
            this.txtCRS.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtCRS.ReadOnly = true;
            this.txtCRS.Size = new System.Drawing.Size(100, 23);
            this.txtCRS.Text = "VN-2000 / UTM 48N (EPSG:3405)";
            this.txtCRS.TabIndex = 1;
            // 
            // lbl_txtCRSBD
            // 
            this.lbl_txtCRSBD.AutoSize = true;
            this.lbl_txtCRSBD.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_txtCRSBD.Size = new System.Drawing.Size(40, 15);
            this.lbl_txtCRSBD.Text = "Hệ tọa độ bản đồ";
            this.lbl_txtCRSBD.TabIndex = 2;
            // 
            // txtCRSBD
            // 
            this.txtCRSBD.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtCRSBD.ReadOnly = true;
            this.txtCRSBD.Size = new System.Drawing.Size(100, 23);
            this.txtCRSBD.Text = "VN-2000 / UTM 48N (EPSG:3405)";
            this.txtCRSBD.TabIndex = 3;
            // 
            // lblCrsWarning
            // 
            this.lblCrsWarning.AutoSize = true;
            this.lblCrsWarning.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblCrsWarning.ForeColor = System.Drawing.Color.FromArgb(178, 106, 0);
            this.lblCrsWarning.Size = new System.Drawing.Size(40, 15);
            this.lblCrsWarning.Text = "⚠ Lớp khác hệ tọa độ với bản đồ.";
            this.lblCrsWarning.TabIndex = 4;
            // 
            // FrmLayerInfo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(560, 560);
            this.Controls.Add(this.grpCRS);
            this.Controls.Add(this.grpRaster);
            this.Controls.Add(this.grpVector);
            this.Controls.Add(this.grpGeneral);
            this.Controls.Add(this.pnlBtn);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.AcceptButton = this.btnOk;
            this.CancelButton = this.btnOk;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Name = "FrmLayerInfo";
            this.Text = "Thuộc tính lớp";
            this.pnlBtn.ResumeLayout(false);
            this.pnlBtn.PerformLayout();
            this.pnlBtnR.ResumeLayout(false);
            this.pnlBtnR.PerformLayout();
            this.grpGeneral.ResumeLayout(false);
            this.grpGeneral.PerformLayout();
            this.fldGeneral.ResumeLayout(false);
            this.fldGeneral.PerformLayout();
            this.grpVector.ResumeLayout(false);
            this.grpVector.PerformLayout();
            this.fldVector.ResumeLayout(false);
            this.fldVector.PerformLayout();
            this.grpRaster.ResumeLayout(false);
            this.grpRaster.PerformLayout();
            this.fldRaster.ResumeLayout(false);
            this.fldRaster.PerformLayout();
            this.grpCRS.ResumeLayout(false);
            this.grpCRS.PerformLayout();
            this.fldCRS.ResumeLayout(false);
            this.fldCRS.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlBtn;
        private System.Windows.Forms.FlowLayoutPanel pnlBtnR;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.GroupBox grpGeneral;
        private System.Windows.Forms.TableLayoutPanel fldGeneral;
        private System.Windows.Forms.Label lbl_txtName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lbl_txtSource;
        private System.Windows.Forms.TextBox txtSource;
        private System.Windows.Forms.GroupBox grpVector;
        private System.Windows.Forms.TableLayoutPanel fldVector;
        private System.Windows.Forms.Label lbl_txtGeometry;
        private System.Windows.Forms.TextBox txtGeometry;
        private System.Windows.Forms.Label lbl_txtFeatureCount;
        private System.Windows.Forms.TextBox txtFeatureCount;
        private System.Windows.Forms.Label lbl_txtXmin;
        private System.Windows.Forms.TextBox txtXmin;
        private System.Windows.Forms.Label lbl_txtXmax;
        private System.Windows.Forms.TextBox txtXmax;
        private System.Windows.Forms.Label lbl_txtYmin;
        private System.Windows.Forms.TextBox txtYmin;
        private System.Windows.Forms.Label lbl_txtYmax;
        private System.Windows.Forms.TextBox txtYmax;
        private System.Windows.Forms.GroupBox grpRaster;
        private System.Windows.Forms.TableLayoutPanel fldRaster;
        private System.Windows.Forms.Label lbl_txtRow;
        private System.Windows.Forms.TextBox txtRow;
        private System.Windows.Forms.Label lbl_txtCol;
        private System.Windows.Forms.TextBox txtCol;
        private System.Windows.Forms.Label lbl_txtCellSize;
        private System.Windows.Forms.TextBox txtCellSize;
        private System.Windows.Forms.Label lbl_txtNoData;
        private System.Windows.Forms.TextBox txtNoData;
        private System.Windows.Forms.Label lbl_txtType;
        private System.Windows.Forms.TextBox txtType;
        private System.Windows.Forms.Label lbl_txtUnit;
        private System.Windows.Forms.TextBox txtUnit;
        private System.Windows.Forms.GroupBox grpCRS;
        private System.Windows.Forms.TableLayoutPanel fldCRS;
        private System.Windows.Forms.Label lbl_txtCRS;
        private System.Windows.Forms.TextBox txtCRS;
        private System.Windows.Forms.Label lbl_txtCRSBD;
        private System.Windows.Forms.TextBox txtCRSBD;
        private System.Windows.Forms.Label lblCrsWarning;
    }
}
