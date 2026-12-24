namespace FloodProject.Forms
{
    partial class FrmGeometryOperations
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
            this.grpOperation = new System.Windows.Forms.GroupBox();
            this.fldOperation = new System.Windows.Forms.TableLayoutPanel();
            this.lbl_cboOperation = new System.Windows.Forms.Label();
            this.cboOperation = new System.Windows.Forms.ComboBox();
            this.lbl_cboA = new System.Windows.Forms.Label();
            this.cboA = new System.Windows.Forms.ComboBox();
            this.lbl_cboB = new System.Windows.Forms.Label();
            this.cboB = new System.Windows.Forms.ComboBox();
            this.lblSelectedCount = new System.Windows.Forms.Label();
            this.grpParam = new System.Windows.Forms.GroupBox();
            this.fldParam = new System.Windows.Forms.TableLayoutPanel();
            this.lbl_numBuffer = new System.Windows.Forms.Label();
            this.numBuffer = new System.Windows.Forms.NumericUpDown();
            this.lbl_txtClipLineFlow = new System.Windows.Forms.Label();
            this.txtClipLineFlow = new System.Windows.Forms.FlowLayoutPanel();
            this.txtClipLine = new System.Windows.Forms.TextBox();
            this.btnDrawClipLine = new System.Windows.Forms.Button();
            this.grpSave = new System.Windows.Forms.GroupBox();
            this.fldSave = new System.Windows.Forms.TableLayoutPanel();
            this.rdoGraphics = new System.Windows.Forms.RadioButton();
            this.rdoNewLayer = new System.Windows.Forms.RadioButton();
            this.lbl_txtNewLayer = new System.Windows.Forms.Label();
            this.txtNewLayer = new System.Windows.Forms.TextBox();
            this.pnlBtn.SuspendLayout();
            this.pnlBtnR.SuspendLayout();
            this.grpOperation.SuspendLayout();
            this.fldOperation.SuspendLayout();
            this.grpParam.SuspendLayout();
            this.fldParam.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numBuffer)).BeginInit();
            this.txtClipLineFlow.SuspendLayout();
            this.grpSave.SuspendLayout();
            this.fldSave.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlBtn
            // 
            this.pnlBtn.Controls.Add(this.pnlBtnR);
            this.pnlBtn.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBtn.Location = new System.Drawing.Point(0, 425);
            this.pnlBtn.Name = "pnlBtn";
            this.pnlBtn.Size = new System.Drawing.Size(560, 46);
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
            this.pnlBtnR.Size = new System.Drawing.Size(560, 46);
            this.pnlBtnR.TabIndex = 0;
            this.pnlBtnR.WrapContents = false;
            // 
            // btnCancel
            // 
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(461, 11);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(88, 28);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "Đóng";
            this.btnCancel.UseVisualStyleBackColor = true;
            // 
            // btnOk
            // 
            this.btnOk.Location = new System.Drawing.Point(367, 11);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(88, 28);
            this.btnOk.TabIndex = 0;
            this.btnOk.Text = "Thực hiện";
            this.btnOk.UseVisualStyleBackColor = true;
            // 
            // grpOperation
            // 
            this.grpOperation.Controls.Add(this.fldOperation);
            this.grpOperation.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpOperation.Location = new System.Drawing.Point(0, 0);
            this.grpOperation.Name = "grpOperation";
            this.grpOperation.Size = new System.Drawing.Size(560, 169);
            this.grpOperation.TabIndex = 1;
            this.grpOperation.TabStop = false;
            this.grpOperation.Text = "Phép toán và đối tượng đầu vào";
            // 
            // fldOperation
            // 
            this.fldOperation.ColumnCount = 2;
            this.fldOperation.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.fldOperation.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.fldOperation.Controls.Add(this.lbl_cboOperation, 0, 0);
            this.fldOperation.Controls.Add(this.cboOperation, 1, 0);
            this.fldOperation.Controls.Add(this.lbl_cboA, 0, 1);
            this.fldOperation.Controls.Add(this.cboA, 1, 1);
            this.fldOperation.Controls.Add(this.lbl_cboB, 0, 2);
            this.fldOperation.Controls.Add(this.cboB, 1, 2);
            this.fldOperation.Controls.Add(this.lblSelectedCount, 0, 3);
            this.fldOperation.Dock = System.Windows.Forms.DockStyle.Top;
            this.fldOperation.Location = new System.Drawing.Point(3, 19);
            this.fldOperation.Name = "fldOperation";
            this.fldOperation.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.fldOperation.RowCount = 4;
            this.fldOperation.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldOperation.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldOperation.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldOperation.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.fldOperation.Size = new System.Drawing.Size(554, 139);
            this.fldOperation.TabIndex = 0;
            // 
            // lbl_cboOperation
            // 
            this.lbl_cboOperation.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_cboOperation.AutoSize = true;
            this.lbl_cboOperation.Location = new System.Drawing.Point(13, 16);
            this.lbl_cboOperation.Name = "lbl_cboOperation";
            this.lbl_cboOperation.Size = new System.Drawing.Size(69, 15);
            this.lbl_cboOperation.TabIndex = 0;
            this.lbl_cboOperation.Text = "Phép toán *";
            // 
            // cboOperation
            // 
            this.cboOperation.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cboOperation.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboOperation.FormattingEnabled = true;
            this.cboOperation.Items.AddRange(new object[] {
            "Buffer",
            "Intersect",
            "Union",
            "Difference",
            "Cut"});
            this.cboOperation.Location = new System.Drawing.Point(113, 13);
            this.cboOperation.Name = "cboOperation";
            this.cboOperation.Size = new System.Drawing.Size(428, 23);
            this.cboOperation.TabIndex = 1;
            // 
            // lbl_cboA
            // 
            this.lbl_cboA.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_cboA.AutoSize = true;
            this.lbl_cboA.Location = new System.Drawing.Point(13, 47);
            this.lbl_cboA.Name = "lbl_cboA";
            this.lbl_cboA.Size = new System.Drawing.Size(79, 15);
            this.lbl_cboA.TabIndex = 2;
            this.lbl_cboA.Text = "Đối tượng A *";
            // 
            // cboA
            // 
            this.cboA.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cboA.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboA.FormattingEnabled = true;
            this.cboA.Items.AddRange(new object[] {
            "VungNgapLichSu (đang chọn: 1)",
            "ThuyHe (đang chọn: 2)"});
            this.cboA.Location = new System.Drawing.Point(113, 44);
            this.cboA.Name = "cboA";
            this.cboA.Size = new System.Drawing.Size(428, 23);
            this.cboA.TabIndex = 3;
            // 
            // lbl_cboB
            // 
            this.lbl_cboB.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_cboB.AutoSize = true;
            this.lbl_cboB.Location = new System.Drawing.Point(13, 78);
            this.lbl_cboB.Name = "lbl_cboB";
            this.lbl_cboB.Size = new System.Drawing.Size(70, 15);
            this.lbl_cboB.TabIndex = 4;
            this.lbl_cboB.Text = "Đối tượng B";
            // 
            // cboB
            // 
            this.cboB.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cboB.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboB.FormattingEnabled = true;
            this.cboB.Items.AddRange(new object[] {
            "RanhGioiNghienCuu (đang chọn: 1)",
            "ThuyHe (đang chọn: 2)"});
            this.cboB.Location = new System.Drawing.Point(113, 75);
            this.cboB.Name = "cboB";
            this.cboB.Size = new System.Drawing.Size(428, 23);
            this.cboB.TabIndex = 5;
            // 
            // lblSelectedCount
            // 
            this.fldOperation.SetColumnSpan(this.lblSelectedCount, 2);
            this.lblSelectedCount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSelectedCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(102)))), ((int)(((byte)(102)))), ((int)(((byte)(102)))));
            this.lblSelectedCount.Location = new System.Drawing.Point(13, 101);
            this.lblSelectedCount.Name = "lblSelectedCount";
            this.lblSelectedCount.Size = new System.Drawing.Size(528, 30);
            this.lblSelectedCount.TabIndex = 6;
            this.lblSelectedCount.Text = "Đã chọn 2 đối tượng (Intersect, Union, Difference cần ít nhất 2).";
            // 
            // grpParam
            // 
            this.grpParam.Controls.Add(this.fldParam);
            this.grpParam.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpParam.Location = new System.Drawing.Point(0, 169);
            this.grpParam.Name = "grpParam";
            this.grpParam.Size = new System.Drawing.Size(560, 119);
            this.grpParam.TabIndex = 2;
            this.grpParam.TabStop = false;
            this.grpParam.Text = "Tham số";
            // 
            // fldParam
            // 
            this.fldParam.ColumnCount = 2;
            this.fldParam.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 140F));
            this.fldParam.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.fldParam.Controls.Add(this.lbl_numBuffer, 0, 0);
            this.fldParam.Controls.Add(this.numBuffer, 1, 0);
            this.fldParam.Controls.Add(this.lbl_txtClipLineFlow, 0, 1);
            this.fldParam.Controls.Add(this.txtClipLineFlow, 1, 1);
            this.fldParam.Dock = System.Windows.Forms.DockStyle.Top;
            this.fldParam.Location = new System.Drawing.Point(3, 19);
            this.fldParam.Name = "fldParam";
            this.fldParam.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.fldParam.RowCount = 2;
            this.fldParam.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldParam.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.fldParam.Size = new System.Drawing.Size(554, 89);
            this.fldParam.TabIndex = 0;
            // 
            // lbl_numBuffer
            // 
            this.lbl_numBuffer.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_numBuffer.AutoSize = true;
            this.lbl_numBuffer.Location = new System.Drawing.Point(13, 16);
            this.lbl_numBuffer.Name = "lbl_numBuffer";
            this.lbl_numBuffer.Size = new System.Drawing.Size(133, 15);
            this.lbl_numBuffer.TabIndex = 0;
            this.lbl_numBuffer.Text = "Khoảng cách đệm (m) *";
            // 
            // numBuffer
            // 
            this.numBuffer.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.numBuffer.DecimalPlaces = 1;
            this.numBuffer.Location = new System.Drawing.Point(153, 12);
            this.numBuffer.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.numBuffer.Name = "numBuffer";
            this.numBuffer.Size = new System.Drawing.Size(110, 23);
            this.numBuffer.TabIndex = 1;
            this.numBuffer.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numBuffer.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            // 
            // lbl_txtClipLineFlow
            // 
            this.lbl_txtClipLineFlow.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_txtClipLineFlow.AutoSize = true;
            this.lbl_txtClipLineFlow.Location = new System.Drawing.Point(13, 52);
            this.lbl_txtClipLineFlow.Name = "lbl_txtClipLineFlow";
            this.lbl_txtClipLineFlow.Size = new System.Drawing.Size(62, 15);
            this.lbl_txtClipLineFlow.TabIndex = 2;
            this.lbl_txtClipLineFlow.Text = "Đường cắt";
            // 
            // txtClipLineFlow
            // 
            this.txtClipLineFlow.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtClipLineFlow.Controls.Add(this.txtClipLine);
            this.txtClipLineFlow.Controls.Add(this.btnDrawClipLine);
            this.txtClipLineFlow.Location = new System.Drawing.Point(153, 43);
            this.txtClipLineFlow.Name = "txtClipLineFlow";
            this.txtClipLineFlow.Size = new System.Drawing.Size(388, 34);
            this.txtClipLineFlow.TabIndex = 3;
            this.txtClipLineFlow.WrapContents = false;
            // 
            // txtClipLine
            // 
            this.txtClipLine.Location = new System.Drawing.Point(3, 3);
            this.txtClipLine.Name = "txtClipLine";
            this.txtClipLine.ReadOnly = true;
            this.txtClipLine.Size = new System.Drawing.Size(200, 23);
            this.txtClipLine.TabIndex = 0;
            this.txtClipLine.Text = "(chưa vẽ)";
            // 
            // btnDrawClipLine
            // 
            this.btnDrawClipLine.Location = new System.Drawing.Point(209, 3);
            this.btnDrawClipLine.Name = "btnDrawClipLine";
            this.btnDrawClipLine.Size = new System.Drawing.Size(110, 28);
            this.btnDrawClipLine.TabIndex = 1;
            this.btnDrawClipLine.Text = "Vẽ đường cắt";
            this.btnDrawClipLine.UseVisualStyleBackColor = true;
            // 
            // grpSave
            // 
            this.grpSave.Controls.Add(this.fldSave);
            this.grpSave.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpSave.Location = new System.Drawing.Point(0, 288);
            this.grpSave.Name = "grpSave";
            this.grpSave.Size = new System.Drawing.Size(560, 137);
            this.grpSave.TabIndex = 3;
            this.grpSave.TabStop = false;
            this.grpSave.Text = "Cách lưu kết quả";
            // 
            // fldSave
            // 
            this.fldSave.ColumnCount = 2;
            this.fldSave.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.fldSave.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.fldSave.Controls.Add(this.rdoGraphics, 0, 0);
            this.fldSave.Controls.Add(this.rdoNewLayer, 0, 1);
            this.fldSave.Controls.Add(this.lbl_txtNewLayer, 0, 2);
            this.fldSave.Controls.Add(this.txtNewLayer, 1, 2);
            this.fldSave.Dock = System.Windows.Forms.DockStyle.Top;
            this.fldSave.Location = new System.Drawing.Point(3, 19);
            this.fldSave.Name = "fldSave";
            this.fldSave.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.fldSave.RowCount = 3;
            this.fldSave.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.fldSave.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.fldSave.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldSave.Size = new System.Drawing.Size(554, 107);
            this.fldSave.TabIndex = 0;
            // 
            // rdoGraphics
            // 
            this.rdoGraphics.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.rdoGraphics.AutoSize = true;
            this.fldSave.SetColumnSpan(this.rdoGraphics, 2);
            this.rdoGraphics.Location = new System.Drawing.Point(13, 13);
            this.rdoGraphics.Name = "rdoGraphics";
            this.rdoGraphics.Size = new System.Drawing.Size(185, 19);
            this.rdoGraphics.TabIndex = 0;
            this.rdoGraphics.Text = "Hiển thị dạng đồ họa tạm thời";
            this.rdoGraphics.UseVisualStyleBackColor = true;
            // 
            // rdoNewLayer
            // 
            this.rdoNewLayer.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.rdoNewLayer.AutoSize = true;
            this.rdoNewLayer.Checked = true;
            this.fldSave.SetColumnSpan(this.rdoNewLayer, 2);
            this.rdoNewLayer.Location = new System.Drawing.Point(13, 43);
            this.rdoNewLayer.Name = "rdoNewLayer";
            this.rdoNewLayer.Size = new System.Drawing.Size(102, 19);
            this.rdoNewLayer.TabIndex = 1;
            this.rdoNewLayer.TabStop = true;
            this.rdoNewLayer.Text = "Lưu ra lớp mới";
            this.rdoNewLayer.UseVisualStyleBackColor = true;
            // 
            // lbl_txtNewLayer
            // 
            this.lbl_txtNewLayer.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_txtNewLayer.AutoSize = true;
            this.lbl_txtNewLayer.Location = new System.Drawing.Point(13, 76);
            this.lbl_txtNewLayer.Name = "lbl_txtNewLayer";
            this.lbl_txtNewLayer.Size = new System.Drawing.Size(70, 15);
            this.lbl_txtNewLayer.TabIndex = 2;
            this.lbl_txtNewLayer.Text = "Tên lớp mới";
            // 
            // txtNewLayer
            // 
            this.txtNewLayer.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtNewLayer.Location = new System.Drawing.Point(113, 72);
            this.txtNewLayer.Name = "txtNewLayer";
            this.txtNewLayer.Size = new System.Drawing.Size(428, 23);
            this.txtNewLayer.TabIndex = 3;
            this.txtNewLayer.Text = "HanhLangSong_100m";
            // 
            // FrmGeometryOperations
            // 
            this.AcceptButton = this.btnOk;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(560, 471);
            this.Controls.Add(this.grpSave);
            this.Controls.Add(this.grpParam);
            this.Controls.Add(this.grpOperation);
            this.Controls.Add(this.pnlBtn);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmGeometryOperations";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Phép toán hình học";
            this.pnlBtn.ResumeLayout(false);
            this.pnlBtnR.ResumeLayout(false);
            this.grpOperation.ResumeLayout(false);
            this.fldOperation.ResumeLayout(false);
            this.fldOperation.PerformLayout();
            this.grpParam.ResumeLayout(false);
            this.fldParam.ResumeLayout(false);
            this.fldParam.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numBuffer)).EndInit();
            this.txtClipLineFlow.ResumeLayout(false);
            this.txtClipLineFlow.PerformLayout();
            this.grpSave.ResumeLayout(false);
            this.fldSave.ResumeLayout(false);
            this.fldSave.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlBtn;
        private System.Windows.Forms.FlowLayoutPanel pnlBtnR;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.GroupBox grpOperation;
        private System.Windows.Forms.TableLayoutPanel fldOperation;
        private System.Windows.Forms.Label lbl_cboOperation;
        private System.Windows.Forms.ComboBox cboOperation;
        private System.Windows.Forms.Label lbl_cboA;
        private System.Windows.Forms.ComboBox cboA;
        private System.Windows.Forms.Label lbl_cboB;
        private System.Windows.Forms.ComboBox cboB;
        private System.Windows.Forms.Label lblSelectedCount;
        private System.Windows.Forms.GroupBox grpParam;
        private System.Windows.Forms.TableLayoutPanel fldParam;
        private System.Windows.Forms.Label lbl_numBuffer;
        private System.Windows.Forms.NumericUpDown numBuffer;
        private System.Windows.Forms.Label lbl_txtClipLineFlow;
        private System.Windows.Forms.FlowLayoutPanel txtClipLineFlow;
        private System.Windows.Forms.TextBox txtClipLine;
        private System.Windows.Forms.Button btnDrawClipLine;
        private System.Windows.Forms.GroupBox grpSave;
        private System.Windows.Forms.TableLayoutPanel fldSave;
        private System.Windows.Forms.RadioButton rdoGraphics;
        private System.Windows.Forms.RadioButton rdoNewLayer;
        private System.Windows.Forms.Label lbl_txtNewLayer;
        private System.Windows.Forms.TextBox txtNewLayer;
    }
}
