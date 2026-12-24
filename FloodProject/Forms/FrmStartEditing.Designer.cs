namespace FloodProject.Forms
{
    partial class FrmStartEditing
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
            this.grpWs = new System.Windows.Forms.GroupBox();
            this.fldWs = new System.Windows.Forms.TableLayoutPanel();
            this.lbl_cboWorkspace = new System.Windows.Forms.Label();
            this.cboWorkspace = new System.Windows.Forms.ComboBox();
            this.grpLayer = new System.Windows.Forms.GroupBox();
            this.lvLayers = new System.Windows.Forms.ListView();
            this.lvLayers_Name = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lvLayers_Geometry = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lvLayers_Status = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.pnlBtn.SuspendLayout();
            this.pnlBtnR.SuspendLayout();
            this.grpWs.SuspendLayout();
            this.fldWs.SuspendLayout();
            this.grpLayer.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlBtn
            // 
            this.pnlBtn.Controls.Add(this.pnlBtnR);
            this.pnlBtn.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBtn.Location = new System.Drawing.Point(0, 257);
            this.pnlBtn.Name = "pnlBtn";
            this.pnlBtn.Size = new System.Drawing.Size(540, 46);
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
            this.pnlBtnR.Size = new System.Drawing.Size(540, 46);
            this.pnlBtnR.TabIndex = 0;
            this.pnlBtnR.WrapContents = false;
            // 
            // btnCancel
            // 
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(441, 11);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(88, 28);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "Hủy";
            this.btnCancel.UseVisualStyleBackColor = true;
            // 
            // btnOk
            // 
            this.btnOk.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnOk.Location = new System.Drawing.Point(293, 11);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(142, 28);
            this.btnOk.TabIndex = 0;
            this.btnOk.Text = "Bắt đầu biên tập";
            this.btnOk.UseVisualStyleBackColor = true;
            // 
            // grpWs
            // 
            this.grpWs.Controls.Add(this.fldWs);
            this.grpWs.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpWs.Location = new System.Drawing.Point(0, 0);
            this.grpWs.Name = "grpWs";
            this.grpWs.Size = new System.Drawing.Size(540, 77);
            this.grpWs.TabIndex = 1;
            this.grpWs.TabStop = false;
            this.grpWs.Text = "Workspace";
            // 
            // fldWs
            // 
            this.fldWs.ColumnCount = 2;
            this.fldWs.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 90F));
            this.fldWs.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.fldWs.Controls.Add(this.lbl_cboWorkspace, 0, 0);
            this.fldWs.Controls.Add(this.cboWorkspace, 1, 0);
            this.fldWs.Dock = System.Windows.Forms.DockStyle.Top;
            this.fldWs.Location = new System.Drawing.Point(3, 19);
            this.fldWs.Name = "fldWs";
            this.fldWs.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.fldWs.RowCount = 1;
            this.fldWs.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldWs.Size = new System.Drawing.Size(534, 47);
            this.fldWs.TabIndex = 0;
            // 
            // lbl_cboWorkspace
            // 
            this.lbl_cboWorkspace.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_cboWorkspace.AutoSize = true;
            this.lbl_cboWorkspace.Location = new System.Drawing.Point(13, 16);
            this.lbl_cboWorkspace.Name = "lbl_cboWorkspace";
            this.lbl_cboWorkspace.Size = new System.Drawing.Size(73, 15);
            this.lbl_cboWorkspace.TabIndex = 0;
            this.lbl_cboWorkspace.Text = "Workspace *";
            // 
            // cboWorkspace
            // 
            this.cboWorkspace.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cboWorkspace.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboWorkspace.FormattingEnabled = true;
            this.cboWorkspace.Items.AddRange(new object[] {
            "D:\\CuuHoLu\\CuuHoLu_KetQua.gdb",
            "D:\\CuuHoLu\\CuuHoLu_Nen.gdb",
            "D:\\CuuHoLu\\Shapefile"});
            this.cboWorkspace.Location = new System.Drawing.Point(103, 13);
            this.cboWorkspace.Name = "cboWorkspace";
            this.cboWorkspace.Size = new System.Drawing.Size(418, 23);
            this.cboWorkspace.TabIndex = 1;
            // 
            // grpLayer
            // 
            this.grpLayer.Controls.Add(this.lvLayers);
            this.grpLayer.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpLayer.Location = new System.Drawing.Point(0, 77);
            this.grpLayer.Name = "grpLayer";
            this.grpLayer.Size = new System.Drawing.Size(540, 180);
            this.grpLayer.TabIndex = 2;
            this.grpLayer.TabStop = false;
            this.grpLayer.Text = "Lớp có thể biên tập";
            // 
            // lvLayers
            // 
            this.lvLayers.CheckBoxes = true;
            this.lvLayers.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.lvLayers_Name,
            this.lvLayers_Geometry,
            this.lvLayers_Status});
            this.lvLayers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvLayers.FullRowSelect = true;
            this.lvLayers.GridLines = true;
            this.lvLayers.HideSelection = false;
            this.lvLayers.Location = new System.Drawing.Point(3, 19);
            this.lvLayers.Name = "lvLayers";
            this.lvLayers.Size = new System.Drawing.Size(534, 158);
            this.lvLayers.TabIndex = 0;
            this.lvLayers.UseCompatibleStateImageBehavior = false;
            this.lvLayers.View = System.Windows.Forms.View.Details;
            // 
            // lvLayers_Name
            // 
            this.lvLayers_Name.Text = "Lớp";
            this.lvLayers_Name.Width = 150;
            // 
            // lvLayers_Geometry
            // 
            this.lvLayers_Geometry.Text = "Hình học";
            this.lvLayers_Geometry.Width = 80;
            // 
            // lvLayers_Status
            // 
            this.lvLayers_Status.Text = "Trạng thái";
            this.lvLayers_Status.Width = 170;
            // 
            // FrmStartEditing
            // 
            this.AcceptButton = this.btnOk;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(540, 303);
            this.Controls.Add(this.grpLayer);
            this.Controls.Add(this.grpWs);
            this.Controls.Add(this.pnlBtn);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmStartEditing";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Bắt đầu biên tập";
            this.pnlBtn.ResumeLayout(false);
            this.pnlBtnR.ResumeLayout(false);
            this.grpWs.ResumeLayout(false);
            this.fldWs.ResumeLayout(false);
            this.fldWs.PerformLayout();
            this.grpLayer.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlBtn;
        private System.Windows.Forms.FlowLayoutPanel pnlBtnR;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.GroupBox grpWs;
        private System.Windows.Forms.TableLayoutPanel fldWs;
        private System.Windows.Forms.Label lbl_cboWorkspace;
        private System.Windows.Forms.ComboBox cboWorkspace;
        private System.Windows.Forms.GroupBox grpLayer;
        private System.Windows.Forms.ListView lvLayers;
        private System.Windows.Forms.ColumnHeader lvLayers_Name;
        private System.Windows.Forms.ColumnHeader lvLayers_Geometry;
        private System.Windows.Forms.ColumnHeader lvLayers_Status;
    }
}
