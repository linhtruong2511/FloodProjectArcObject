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
            this.btnOk = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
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
            this.lvLayers_Name = new System.Windows.Forms.ColumnHeader();
            this.lvLayers_Type = new System.Windows.Forms.ColumnHeader();
            this.lvLop_CRS = new System.Windows.Forms.ColumnHeader();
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
            this.pnlBtn.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBtn.Size = new System.Drawing.Size(640, 46);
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
            this.btnOk.Text = "Thêm";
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
            // grpKind
            // 
            this.grpKind.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpKind.Size = new System.Drawing.Size(640, 106);
            this.grpKind.TabStop = false;
            this.grpKind.Text = "Loại dữ liệu";
            this.grpKind.TabIndex = 1;
            this.grpKind.Controls.Add(this.fldKind);
            // 
            // fldKind
            // 
            this.fldKind.Dock = System.Windows.Forms.DockStyle.Top;
            this.fldKind.ColumnCount = 2;
            this.fldKind.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 130F));
            this.fldKind.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.fldKind.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.fldKind.RowCount = 2;
            this.fldKind.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.fldKind.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.fldKind.Size = new System.Drawing.Size(400, 76);
            this.fldKind.TabIndex = 0;
            this.fldKind.Controls.Add(this.rdoVector, 0, 0);
            this.fldKind.SetColumnSpan(this.rdoVector, 2);
            this.fldKind.Controls.Add(this.rdoRaster, 0, 1);
            this.fldKind.SetColumnSpan(this.rdoRaster, 2);
            // 
            // rdoVector
            // 
            this.rdoVector.AutoSize = true;
            this.rdoVector.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.rdoVector.Size = new System.Drawing.Size(357, 19);
            this.rdoVector.Text = "Vector (Shapefile .shp, Feature Class trong .gdb)";
            this.rdoVector.TabStop = true;
            this.rdoVector.Checked = true;
            this.rdoVector.UseVisualStyleBackColor = true;
            this.rdoVector.TabIndex = 0;
            // 
            // rdoRaster
            // 
            this.rdoRaster.AutoSize = true;
            this.rdoRaster.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.rdoRaster.Size = new System.Drawing.Size(315, 19);
            this.rdoRaster.Text = "Raster (GeoTIFF, Raster Dataset trong .gdb)";
            this.rdoRaster.UseVisualStyleBackColor = true;
            this.rdoRaster.TabIndex = 1;
            // 
            // grpSource
            // 
            this.grpSource.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpSource.Size = new System.Drawing.Size(640, 119);
            this.grpSource.TabStop = false;
            this.grpSource.Text = "Nguồn dữ liệu";
            this.grpSource.TabIndex = 2;
            this.grpSource.Controls.Add(this.fldSource);
            // 
            // fldSource
            // 
            this.fldSource.Dock = System.Windows.Forms.DockStyle.Top;
            this.fldSource.ColumnCount = 2;
            this.fldSource.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.fldSource.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.fldSource.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.fldSource.RowCount = 2;
            this.fldSource.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.fldSource.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldSource.Size = new System.Drawing.Size(400, 89);
            this.fldSource.TabIndex = 0;
            this.fldSource.Controls.Add(this.lbl_txtSourceFlow, 0, 0);
            this.fldSource.Controls.Add(this.txtSourceFlow, 1, 0);
            this.fldSource.Controls.Add(this.lbl_cboSourceType, 0, 1);
            this.fldSource.Controls.Add(this.cboSourceType, 1, 1);
            // 
            // lbl_txtSourceFlow
            // 
            this.lbl_txtSourceFlow.AutoSize = true;
            this.lbl_txtSourceFlow.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_txtSourceFlow.Size = new System.Drawing.Size(40, 15);
            this.lbl_txtSourceFlow.Text = "Nguồn dữ liệu *";
            this.lbl_txtSourceFlow.TabIndex = 0;
            // 
            // txtSourceFlow
            // 
            this.txtSourceFlow.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSourceFlow.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
            this.txtSourceFlow.WrapContents = false;
            this.txtSourceFlow.Size = new System.Drawing.Size(300, 34);
            this.txtSourceFlow.TabIndex = 1;
            this.txtSourceFlow.Controls.Add(this.txtSource);
            this.txtSourceFlow.Controls.Add(this.btnBrowse);
            // 
            // txtSource
            // 
            this.txtSource.Size = new System.Drawing.Size(360, 23);
            this.txtSource.Text = "";
            this.txtSource.TabIndex = 0;
            // 
            // btnBrowse
            // 
            this.btnBrowse.Size = new System.Drawing.Size(90, 28);
            this.btnBrowse.Text = "Duyệt…";
            this.btnBrowse.UseVisualStyleBackColor = true;
            this.btnBrowse.TabIndex = 1;
            // 
            // lbl_cboSourceType
            // 
            this.lbl_cboSourceType.AutoSize = true;
            this.lbl_cboSourceType.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_cboSourceType.Size = new System.Drawing.Size(40, 15);
            this.lbl_cboSourceType.Text = "Kiểu nguồn";
            this.lbl_cboSourceType.TabIndex = 2;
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
            this.cboSourceType.SelectedIndex = 0;
            this.cboSourceType.Size = new System.Drawing.Size(121, 23);
            this.cboSourceType.TabIndex = 3;
            // 
            // grpLayer
            // 
            this.grpLayer.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpLayer.Size = new System.Drawing.Size(640, 190);
            this.grpLayer.TabStop = false;
            this.grpLayer.Text = "Các lớp có trong nguồn (chọn lớp cần thêm)";
            this.grpLayer.TabIndex = 3;
            this.grpLayer.Controls.Add(this.lvLayers);
            // 
            // lvLayers
            // 
            this.lvLayers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvLayers.CheckBoxes = true;
            this.lvLayers.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.lvLayers_Name,
            this.lvLayers_Type,
            this.lvLop_CRS});
            this.lvLayers.FullRowSelect = true;
            this.lvLayers.GridLines = true;
            this.lvLayers.HideSelection = false;
            this.lvLayers.Size = new System.Drawing.Size(640, 461);
            this.lvLayers.UseCompatibleStateImageBehavior = false;
            this.lvLayers.View = System.Windows.Forms.View.Details;
            this.lvLayers.TabIndex = 0;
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
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(640, 461);
            this.Controls.Add(this.grpLayer);
            this.Controls.Add(this.grpSource);
            this.Controls.Add(this.grpKind);
            this.Controls.Add(this.pnlBtn);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.AcceptButton = this.btnOk;
            this.CancelButton = this.btnCancel;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Name = "FrmAddData";
            this.Text = "Thêm dữ liệu";
            this.pnlBtn.ResumeLayout(false);
            this.pnlBtn.PerformLayout();
            this.pnlBtnR.ResumeLayout(false);
            this.pnlBtnR.PerformLayout();
            this.grpKind.ResumeLayout(false);
            this.grpKind.PerformLayout();
            this.fldKind.ResumeLayout(false);
            this.fldKind.PerformLayout();
            this.grpSource.ResumeLayout(false);
            this.grpSource.PerformLayout();
            this.fldSource.ResumeLayout(false);
            this.fldSource.PerformLayout();
            this.txtSourceFlow.ResumeLayout(false);
            this.txtSourceFlow.PerformLayout();
            this.grpLayer.ResumeLayout(false);
            this.grpLayer.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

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
