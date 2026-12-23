namespace FloodProject.Forms
{
    partial class FrmAddData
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
            this.grpKind = new System.Windows.Forms.GroupBox();
            this.fldKind = new System.Windows.Forms.TableLayoutPanel();
            this.rdoVector = new System.Windows.Forms.RadioButton();
            this.rdoRaster = new System.Windows.Forms.RadioButton();
            this.grpSource = new System.Windows.Forms.GroupBox();
            this.fldSource = new System.Windows.Forms.TableLayoutPanel();
            this.lbl_txtSourceFlow = new System.Windows.Forms.Label();
            this.txtSourceFlow = new System.Windows.Forms.FlowLayoutPanel();
            this.txtSource = new System.Windows.Forms.TextBox();
            this.btnBrowse = new System.Windows.Forms.Button();
            this.lbl_cboSourceType = new System.Windows.Forms.Label();
            this.cboSourceType = new System.Windows.Forms.ComboBox();
            this.grpLayer = new System.Windows.Forms.GroupBox();
            this.lvLayers = new System.Windows.Forms.ListView();
            this.lvLayers_Name = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lvLayers_Type = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lvLop_CRS = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.pnlBtn.SuspendLayout();
            this.pnlBtnR.SuspendLayout();
            this.grpKind.SuspendLayout();
            this.fldKind.SuspendLayout();
            this.grpSource.SuspendLayout();
            this.fldSource.SuspendLayout();
            this.txtSourceFlow.SuspendLayout();
            this.grpLayer.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlBtn
            // 
            this.pnlBtn.Controls.Add(this.pnlBtnR);
            this.pnlBtn.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBtn.Location = new System.Drawing.Point(0, 415);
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
            this.pnlBtnR.Location = new System.Drawing.Point(0, 0);
            this.pnlBtnR.Name = "pnlBtnR";
            this.pnlBtnR.Padding = new System.Windows.Forms.Padding(0, 8, 8, 0);
            this.pnlBtnR.Size = new System.Drawing.Size(640, 46);
            this.pnlBtnR.TabIndex = 0;
            this.pnlBtnR.WrapContents = false;
            // 
            // btnCancel
            // 
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(541, 11);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(88, 28);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "Hủy";
            this.btnCancel.UseVisualStyleBackColor = true;
            // 
            // btnOk
            // 
            this.btnOk.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnOk.Location = new System.Drawing.Point(447, 11);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(88, 28);
            this.btnOk.TabIndex = 0;
            this.btnOk.Text = "Thêm";
            this.btnOk.UseVisualStyleBackColor = true;
            // 
            // grpKind
            // 
            this.grpKind.Controls.Add(this.fldKind);
            this.grpKind.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpKind.Location = new System.Drawing.Point(0, 0);
            this.grpKind.Name = "grpKind";
            this.grpKind.Size = new System.Drawing.Size(640, 106);
            this.grpKind.TabIndex = 1;
            this.grpKind.TabStop = false;
            this.grpKind.Text = "Loại dữ liệu";
            // 
            // fldKind
            // 
            this.fldKind.ColumnCount = 2;
            this.fldKind.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 130F));
            this.fldKind.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.fldKind.Controls.Add(this.rdoVector, 0, 0);
            this.fldKind.Controls.Add(this.rdoRaster, 0, 1);
            this.fldKind.Dock = System.Windows.Forms.DockStyle.Top;
            this.fldKind.Location = new System.Drawing.Point(3, 19);
            this.fldKind.Name = "fldKind";
            this.fldKind.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.fldKind.RowCount = 2;
            this.fldKind.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.fldKind.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.fldKind.Size = new System.Drawing.Size(634, 76);
            this.fldKind.TabIndex = 0;
            // 
            // rdoVector
            // 
            this.rdoVector.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.rdoVector.AutoSize = true;
            this.rdoVector.Checked = true;
            this.fldKind.SetColumnSpan(this.rdoVector, 2);
            this.rdoVector.Location = new System.Drawing.Point(13, 13);
            this.rdoVector.Name = "rdoVector";
            this.rdoVector.Size = new System.Drawing.Size(276, 19);
            this.rdoVector.TabIndex = 0;
            this.rdoVector.TabStop = true;
            this.rdoVector.Text = "Vector (Shapefile .shp, Feature Class trong .gdb)";
            this.rdoVector.UseVisualStyleBackColor = true;
            // 
            // rdoRaster
            // 
            this.rdoRaster.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.rdoRaster.AutoSize = true;
            this.fldKind.SetColumnSpan(this.rdoRaster, 2);
            this.rdoRaster.Location = new System.Drawing.Point(13, 43);
            this.rdoRaster.Name = "rdoRaster";
            this.rdoRaster.Size = new System.Drawing.Size(250, 19);
            this.rdoRaster.TabIndex = 1;
            this.rdoRaster.Text = "Raster (GeoTIFF, Raster Dataset trong .gdb)";
            this.rdoRaster.UseVisualStyleBackColor = true;
            // 
            // grpSource
            // 
            this.grpSource.Controls.Add(this.fldSource);
            this.grpSource.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpSource.Location = new System.Drawing.Point(0, 106);
            this.grpSource.Name = "grpSource";
            this.grpSource.Size = new System.Drawing.Size(640, 119);
            this.grpSource.TabIndex = 2;
            this.grpSource.TabStop = false;
            this.grpSource.Text = "Nguồn dữ liệu";
            // 
            // fldSource
            // 
            this.fldSource.ColumnCount = 2;
            this.fldSource.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.fldSource.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.fldSource.Controls.Add(this.lbl_txtSourceFlow, 0, 0);
            this.fldSource.Controls.Add(this.txtSourceFlow, 1, 0);
            this.fldSource.Controls.Add(this.lbl_cboSourceType, 0, 1);
            this.fldSource.Controls.Add(this.cboSourceType, 1, 1);
            this.fldSource.Dock = System.Windows.Forms.DockStyle.Top;
            this.fldSource.Location = new System.Drawing.Point(3, 19);
            this.fldSource.Name = "fldSource";
            this.fldSource.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.fldSource.RowCount = 2;
            this.fldSource.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.fldSource.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldSource.Size = new System.Drawing.Size(634, 89);
            this.fldSource.TabIndex = 0;
            // 
            // lbl_txtSourceFlow
            // 
            this.lbl_txtSourceFlow.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_txtSourceFlow.AutoSize = true;
            this.lbl_txtSourceFlow.Location = new System.Drawing.Point(13, 21);
            this.lbl_txtSourceFlow.Name = "lbl_txtSourceFlow";
            this.lbl_txtSourceFlow.Size = new System.Drawing.Size(91, 15);
            this.lbl_txtSourceFlow.TabIndex = 0;
            this.lbl_txtSourceFlow.Text = "Nguồn dữ liệu *";
            // 
            // txtSourceFlow
            // 
            this.txtSourceFlow.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSourceFlow.Controls.Add(this.txtSource);
            this.txtSourceFlow.Controls.Add(this.btnBrowse);
            this.txtSourceFlow.Location = new System.Drawing.Point(133, 12);
            this.txtSourceFlow.Name = "txtSourceFlow";
            this.txtSourceFlow.Size = new System.Drawing.Size(488, 34);
            this.txtSourceFlow.TabIndex = 1;
            this.txtSourceFlow.WrapContents = false;
            // 
            // txtSource
            // 
            this.txtSource.Location = new System.Drawing.Point(3, 3);
            this.txtSource.Name = "txtSource";
            this.txtSource.Size = new System.Drawing.Size(360, 23);
            this.txtSource.TabIndex = 0;
            // 
            // btnBrowse
            // 
            this.btnBrowse.Location = new System.Drawing.Point(369, 3);
            this.btnBrowse.Name = "btnBrowse";
            this.btnBrowse.Size = new System.Drawing.Size(90, 28);
            this.btnBrowse.TabIndex = 1;
            this.btnBrowse.Text = "Duyệt…";
            this.btnBrowse.UseVisualStyleBackColor = true;
            // 
            // lbl_cboSourceType
            // 
            this.lbl_cboSourceType.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_cboSourceType.AutoSize = true;
            this.lbl_cboSourceType.Location = new System.Drawing.Point(13, 58);
            this.lbl_cboSourceType.Name = "lbl_cboSourceType";
            this.lbl_cboSourceType.Size = new System.Drawing.Size(68, 15);
            this.lbl_cboSourceType.TabIndex = 2;
            this.lbl_cboSourceType.Text = "Kiểu nguồn";
            // 
            // cboSourceType
            // 
            this.cboSourceType.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cboSourceType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSourceType.FormattingEnabled = true;
            this.cboSourceType.Items.AddRange(new object[] {
            "Shapefile (.shp)",
            "Lớp trong File Geodatabase (.gdb)",
            "GeoTIFF (.tif)",
            "Raster Dataset trong File Geodatabase"});
            this.cboSourceType.Location = new System.Drawing.Point(133, 55);
            this.cboSourceType.Name = "cboSourceType";
            this.cboSourceType.Size = new System.Drawing.Size(488, 23);
            this.cboSourceType.TabIndex = 3;
            // 
            // grpLayer
            // 
            this.grpLayer.Controls.Add(this.lvLayers);
            this.grpLayer.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpLayer.Location = new System.Drawing.Point(0, 225);
            this.grpLayer.Name = "grpLayer";
            this.grpLayer.Size = new System.Drawing.Size(640, 190);
            this.grpLayer.TabIndex = 3;
            this.grpLayer.TabStop = false;
            this.grpLayer.Text = "Các lớp có trong nguồn (chọn lớp cần thêm)";
            // 
            // lvLayers
            // 
            this.lvLayers.CheckBoxes = true;
            this.lvLayers.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.lvLayers_Name,
            this.lvLayers_Type,
            this.lvLop_CRS});
            this.lvLayers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvLayers.FullRowSelect = true;
            this.lvLayers.GridLines = true;
            this.lvLayers.HideSelection = false;
            this.lvLayers.Location = new System.Drawing.Point(3, 19);
            this.lvLayers.Name = "lvLayers";
            this.lvLayers.Size = new System.Drawing.Size(634, 168);
            this.lvLayers.TabIndex = 0;
            this.lvLayers.UseCompatibleStateImageBehavior = false;
            this.lvLayers.View = System.Windows.Forms.View.Details;
            // 
            // lvLayers_Name
            // 
            this.lvLayers_Name.Text = "Tên lớp";
            this.lvLayers_Name.Width = 170;
            // 
            // lvLayers_Type
            // 
            this.lvLayers_Type.Text = "Loại";
            this.lvLayers_Type.Width = 90;
            // 
            // lvLop_CRS
            // 
            this.lvLop_CRS.Text = "Hệ tọa độ";
            this.lvLop_CRS.Width = 250;
            // 
            // FrmAddData
            // 
            this.AcceptButton = this.btnOk;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(640, 461);
            this.Controls.Add(this.grpLayer);
            this.Controls.Add(this.grpSource);
            this.Controls.Add(this.grpKind);
            this.Controls.Add(this.pnlBtn);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmAddData";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Thêm dữ liệu";
            this.pnlBtn.ResumeLayout(false);
            this.pnlBtnR.ResumeLayout(false);
            this.grpKind.ResumeLayout(false);
            this.fldKind.ResumeLayout(false);
            this.fldKind.PerformLayout();
            this.grpSource.ResumeLayout(false);
            this.fldSource.ResumeLayout(false);
            this.fldSource.PerformLayout();
            this.txtSourceFlow.ResumeLayout(false);
            this.txtSourceFlow.PerformLayout();
            this.grpLayer.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlBtn;
        private System.Windows.Forms.FlowLayoutPanel pnlBtnR;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.GroupBox grpKind;
        private System.Windows.Forms.TableLayoutPanel fldKind;
        private System.Windows.Forms.RadioButton rdoVector;
        private System.Windows.Forms.RadioButton rdoRaster;
        private System.Windows.Forms.GroupBox grpSource;
        private System.Windows.Forms.TableLayoutPanel fldSource;
        private System.Windows.Forms.Label lbl_txtSourceFlow;
        private System.Windows.Forms.FlowLayoutPanel txtSourceFlow;
        private System.Windows.Forms.TextBox txtSource;
        private System.Windows.Forms.Button btnBrowse;
        private System.Windows.Forms.Label lbl_cboSourceType;
        private System.Windows.Forms.ComboBox cboSourceType;
        private System.Windows.Forms.GroupBox grpLayer;
        private System.Windows.Forms.ListView lvLayers;
        private System.Windows.Forms.ColumnHeader lvLayers_Name;
        private System.Windows.Forms.ColumnHeader lvLayers_Type;
        private System.Windows.Forms.ColumnHeader lvLop_CRS;
    }
}
