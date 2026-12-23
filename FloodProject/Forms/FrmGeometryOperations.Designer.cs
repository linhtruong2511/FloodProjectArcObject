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
            this.btnOk = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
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
            ((System.ComponentModel.ISupportInitialize)(this.numBuffer)).BeginInit();
            this.pnlBtn.SuspendLayout();
            this.pnlBtnR.SuspendLayout();
            this.grpOperation.SuspendLayout();
            this.fldOperation.SuspendLayout();
            this.grpParam.SuspendLayout();
            this.fldParam.SuspendLayout();
            this.txtClipLineFlow.SuspendLayout();
            this.grpSave.SuspendLayout();
            this.fldSave.SuspendLayout();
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
            this.pnlBtnR.Controls.Add(this.btnCancel);
            this.pnlBtnR.Controls.Add(this.btnOk);
            // 
            // btnOk
            // 
            this.btnOk.Size = new System.Drawing.Size(88, 28);
            this.btnOk.Text = "Thực hiện";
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
            // grpOperation
            // 
            this.grpOperation.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpOperation.Size = new System.Drawing.Size(560, 169);
            this.grpOperation.TabStop = false;
            this.grpOperation.Text = "Phép toán và đối tượng đầu vào";
            this.grpOperation.TabIndex = 1;
            this.grpOperation.Controls.Add(this.fldOperation);
            // 
            // fldOperation
            // 
            this.fldOperation.Dock = System.Windows.Forms.DockStyle.Top;
            this.fldOperation.ColumnCount = 2;
            this.fldOperation.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.fldOperation.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.fldOperation.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.fldOperation.RowCount = 4;
            this.fldOperation.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldOperation.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldOperation.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldOperation.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.fldOperation.Size = new System.Drawing.Size(400, 139);
            this.fldOperation.TabIndex = 0;
            this.fldOperation.Controls.Add(this.lbl_cboOperation, 0, 0);
            this.fldOperation.Controls.Add(this.cboOperation, 1, 0);
            this.fldOperation.Controls.Add(this.lbl_cboA, 0, 1);
            this.fldOperation.Controls.Add(this.cboA, 1, 1);
            this.fldOperation.Controls.Add(this.lbl_cboB, 0, 2);
            this.fldOperation.Controls.Add(this.cboB, 1, 2);
            this.fldOperation.Controls.Add(this.lblSelectedCount, 0, 3);
            this.fldOperation.SetColumnSpan(this.lblSelectedCount, 2);
            // 
            // lbl_cboOperation
            // 
            this.lbl_cboOperation.AutoSize = true;
            this.lbl_cboOperation.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_cboOperation.Size = new System.Drawing.Size(40, 15);
            this.lbl_cboOperation.Text = "Phép toán *";
            this.lbl_cboOperation.TabIndex = 0;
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
            this.cboOperation.SelectedIndex = 0;
            this.cboOperation.Size = new System.Drawing.Size(121, 23);
            this.cboOperation.TabIndex = 1;
            // 
            // lbl_cboA
            // 
            this.lbl_cboA.AutoSize = true;
            this.lbl_cboA.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_cboA.Size = new System.Drawing.Size(40, 15);
            this.lbl_cboA.Text = "Đối tượng A *";
            this.lbl_cboA.TabIndex = 2;
            // 
            // cboA
            // 
            this.cboA.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cboA.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboA.FormattingEnabled = true;
            this.cboA.Items.AddRange(new object[] {
            "VungNgapLichSu (đang chọn: 1)",
            "ThuyHe (đang chọn: 2)"});
            this.cboA.SelectedIndex = 0;
            this.cboA.Size = new System.Drawing.Size(121, 23);
            this.cboA.TabIndex = 3;
            // 
            // lbl_cboB
            // 
            this.lbl_cboB.AutoSize = true;
            this.lbl_cboB.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_cboB.Size = new System.Drawing.Size(40, 15);
            this.lbl_cboB.Text = "Đối tượng B";
            this.lbl_cboB.TabIndex = 4;
            // 
            // cboB
            // 
            this.cboB.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cboB.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboB.FormattingEnabled = true;
            this.cboB.Items.AddRange(new object[] {
            "RanhGioiNghienCuu (đang chọn: 1)",
            "ThuyHe (đang chọn: 2)"});
            this.cboB.SelectedIndex = 0;
            this.cboB.Size = new System.Drawing.Size(121, 23);
            this.cboB.TabIndex = 5;
            // 
            // lblSelectedCount
            // 
            this.lblSelectedCount.AutoSize = false;
            this.lblSelectedCount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSelectedCount.ForeColor = System.Drawing.Color.FromArgb(102, 102, 102);
            this.lblSelectedCount.Size = new System.Drawing.Size(560, 20);
            this.lblSelectedCount.Text = "Đã chọn 2 đối tượng (Intersect, Union, Difference cần ít nhất 2).";
            this.lblSelectedCount.TabIndex = 6;
            // 
            // grpParam
            // 
            this.grpParam.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpParam.Size = new System.Drawing.Size(560, 119);
            this.grpParam.TabStop = false;
            this.grpParam.Text = "Tham số";
            this.grpParam.TabIndex = 2;
            this.grpParam.Controls.Add(this.fldParam);
            // 
            // fldParam
            // 
            this.fldParam.Dock = System.Windows.Forms.DockStyle.Top;
            this.fldParam.ColumnCount = 2;
            this.fldParam.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 140F));
            this.fldParam.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.fldParam.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.fldParam.RowCount = 2;
            this.fldParam.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldParam.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.fldParam.Size = new System.Drawing.Size(400, 89);
            this.fldParam.TabIndex = 0;
            this.fldParam.Controls.Add(this.lbl_numBuffer, 0, 0);
            this.fldParam.Controls.Add(this.numBuffer, 1, 0);
            this.fldParam.Controls.Add(this.lbl_txtClipLineFlow, 0, 1);
            this.fldParam.Controls.Add(this.txtClipLineFlow, 1, 1);
            // 
            // lbl_numBuffer
            // 
            this.lbl_numBuffer.AutoSize = true;
            this.lbl_numBuffer.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_numBuffer.Size = new System.Drawing.Size(40, 15);
            this.lbl_numBuffer.Text = "Khoảng cách đệm (m) *";
            this.lbl_numBuffer.TabIndex = 0;
            // 
            // numBuffer
            // 
            this.numBuffer.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.numBuffer.DecimalPlaces = 1;
            this.numBuffer.Maximum = new decimal(new int[] {100000, 0, 0, 0});
            this.numBuffer.Minimum = new decimal(new int[] {0, 0, 0, 0});
            this.numBuffer.Size = new System.Drawing.Size(110, 23);
            this.numBuffer.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numBuffer.Value = new decimal(new int[] {100, 0, 0, 0});
            this.numBuffer.TabIndex = 1;
            // 
            // lbl_txtClipLineFlow
            // 
            this.lbl_txtClipLineFlow.AutoSize = true;
            this.lbl_txtClipLineFlow.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_txtClipLineFlow.Size = new System.Drawing.Size(40, 15);
            this.lbl_txtClipLineFlow.Text = "Đường cắt";
            this.lbl_txtClipLineFlow.TabIndex = 2;
            // 
            // txtClipLineFlow
            // 
            this.txtClipLineFlow.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtClipLineFlow.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
            this.txtClipLineFlow.WrapContents = false;
            this.txtClipLineFlow.Size = new System.Drawing.Size(300, 34);
            this.txtClipLineFlow.TabIndex = 3;
            this.txtClipLineFlow.Controls.Add(this.txtClipLine);
            this.txtClipLineFlow.Controls.Add(this.btnDrawClipLine);
            // 
            // txtClipLine
            // 
            this.txtClipLine.ReadOnly = true;
            this.txtClipLine.Size = new System.Drawing.Size(200, 23);
            this.txtClipLine.Text = "(chưa vẽ)";
            this.txtClipLine.TabIndex = 0;
            // 
            // btnDrawClipLine
            // 
            this.btnDrawClipLine.Size = new System.Drawing.Size(110, 28);
            this.btnDrawClipLine.Text = "Vẽ đường cắt";
            this.btnDrawClipLine.UseVisualStyleBackColor = true;
            this.btnDrawClipLine.TabIndex = 1;
            // 
            // grpSave
            // 
            this.grpSave.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpSave.Size = new System.Drawing.Size(560, 137);
            this.grpSave.TabStop = false;
            this.grpSave.Text = "Cách lưu kết quả";
            this.grpSave.TabIndex = 3;
            this.grpSave.Controls.Add(this.fldSave);
            // 
            // fldSave
            // 
            this.fldSave.Dock = System.Windows.Forms.DockStyle.Top;
            this.fldSave.ColumnCount = 2;
            this.fldSave.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.fldSave.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.fldSave.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.fldSave.RowCount = 3;
            this.fldSave.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.fldSave.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.fldSave.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.fldSave.Size = new System.Drawing.Size(400, 107);
            this.fldSave.TabIndex = 0;
            this.fldSave.Controls.Add(this.rdoGraphics, 0, 0);
            this.fldSave.SetColumnSpan(this.rdoGraphics, 2);
            this.fldSave.Controls.Add(this.rdoNewLayer, 0, 1);
            this.fldSave.SetColumnSpan(this.rdoNewLayer, 2);
            this.fldSave.Controls.Add(this.lbl_txtNewLayer, 0, 2);
            this.fldSave.Controls.Add(this.txtNewLayer, 1, 2);
            // 
            // rdoGraphics
            // 
            this.rdoGraphics.AutoSize = true;
            this.rdoGraphics.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.rdoGraphics.Size = new System.Drawing.Size(217, 19);
            this.rdoGraphics.Text = "Hiển thị dạng đồ họa tạm thời";
            this.rdoGraphics.UseVisualStyleBackColor = true;
            this.rdoGraphics.TabIndex = 0;
            // 
            // rdoNewLayer
            // 
            this.rdoNewLayer.AutoSize = true;
            this.rdoNewLayer.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.rdoNewLayer.Size = new System.Drawing.Size(112, 19);
            this.rdoNewLayer.Text = "Lưu ra lớp mới";
            this.rdoNewLayer.TabStop = true;
            this.rdoNewLayer.Checked = true;
            this.rdoNewLayer.UseVisualStyleBackColor = true;
            this.rdoNewLayer.TabIndex = 1;
            // 
            // lbl_txtNewLayer
            // 
            this.lbl_txtNewLayer.AutoSize = true;
            this.lbl_txtNewLayer.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_txtNewLayer.Size = new System.Drawing.Size(40, 15);
            this.lbl_txtNewLayer.Text = "Tên lớp mới";
            this.lbl_txtNewLayer.TabIndex = 2;
            // 
            // txtNewLayer
            // 
            this.txtNewLayer.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtNewLayer.Size = new System.Drawing.Size(100, 23);
            this.txtNewLayer.Text = "HanhLangSong_100m";
            this.txtNewLayer.TabIndex = 3;
            // 
            // FrmGeometryOperations
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(560, 471);
            this.Controls.Add(this.grpSave);
            this.Controls.Add(this.grpParam);
            this.Controls.Add(this.grpOperation);
            this.Controls.Add(this.pnlBtn);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.AcceptButton = this.btnOk;
            this.CancelButton = this.btnCancel;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Name = "FrmGeometryOperations";
            this.Text = "Phép toán hình học";
            this.pnlBtn.ResumeLayout(false);
            this.pnlBtn.PerformLayout();
            this.pnlBtnR.ResumeLayout(false);
            this.pnlBtnR.PerformLayout();
            this.grpOperation.ResumeLayout(false);
            this.grpOperation.PerformLayout();
            this.fldOperation.ResumeLayout(false);
            this.fldOperation.PerformLayout();
            this.grpParam.ResumeLayout(false);
            this.grpParam.PerformLayout();
            this.fldParam.ResumeLayout(false);
            this.fldParam.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numBuffer)).EndInit();
            this.txtClipLineFlow.ResumeLayout(false);
            this.txtClipLineFlow.PerformLayout();
            this.grpSave.ResumeLayout(false);
            this.grpSave.PerformLayout();
            this.fldSave.ResumeLayout(false);
            this.fldSave.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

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
