namespace FloodProject.Forms
{
    partial class FrmCriteriaManager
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
            this.toolCriteria = new System.Windows.Forms.ToolStrip();
            this.statusCriteria = new System.Windows.Forms.StatusStrip();
            this.pnlBtn = new System.Windows.Forms.Panel();
            this.pnlBtnR = new System.Windows.Forms.FlowLayoutPanel();
            this.btnClose = new System.Windows.Forms.Button();
            this.dgvCriteria = new System.Windows.Forms.DataGridView();
            this.dgvCriteria_Code = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvCriteria_Name = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvCriteria_Layer = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvCriteria_Type = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvCriteria_Direction = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvCriteria_Standardization = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tbAdd = new System.Windows.Forms.ToolStripButton();
            this.tbEdit = new System.Windows.Forms.ToolStripButton();
            this.tbDelete = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.tbEnvironment = new System.Windows.Forms.ToolStripButton();
            this.tbWeights = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.tbOpenScenario = new System.Windows.Forms.ToolStripButton();
            this.tbSaveScenario = new System.Windows.Forms.ToolStripButton();
            this.slScenario = new System.Windows.Forms.ToolStripStatusLabel();
            this.slCount = new System.Windows.Forms.ToolStripStatusLabel();
            this.slNeedCalc = new System.Windows.Forms.ToolStripStatusLabel();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCriteria)).BeginInit();
            this.toolCriteria.SuspendLayout();
            this.statusCriteria.SuspendLayout();
            this.pnlBtn.SuspendLayout();
            this.pnlBtnR.SuspendLayout();
            this.SuspendLayout();
            // 
            // toolCriteria
            // 
            this.toolCriteria.Dock = System.Windows.Forms.DockStyle.Top;
            this.toolCriteria.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.toolCriteria.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tbAdd,
            this.tbEdit,
            this.tbDelete,
            this.toolStripSeparator1,
            this.tbEnvironment,
            this.tbWeights,
            this.toolStripSeparator2,
            this.tbOpenScenario,
            this.tbSaveScenario});
            this.toolCriteria.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.toolCriteria.Size = new System.Drawing.Size(300, 25);
            this.toolCriteria.Text = "toolCriteria";
            // 
            // statusCriteria
            // 
            this.statusCriteria.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.statusCriteria.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusCriteria.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.slScenario,
            this.slCount,
            this.slNeedCalc});
            this.statusCriteria.Size = new System.Drawing.Size(300, 22);
            this.statusCriteria.Text = "statusCriteria";
            // 
            // pnlBtn
            // 
            this.pnlBtn.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBtn.Size = new System.Drawing.Size(980, 46);
            this.pnlBtn.TabIndex = 2;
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
            this.pnlBtnR.Controls.Add(this.btnClose);
            // 
            // btnClose
            // 
            this.btnClose.Size = new System.Drawing.Size(88, 28);
            this.btnClose.Text = "Đóng";
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.TabIndex = 0;
            // 
            // dgvCriteria
            // 
            this.dgvCriteria.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCriteria.AllowUserToAddRows = false;
            this.dgvCriteria.AllowUserToDeleteRows = false;
            this.dgvCriteria.AllowUserToResizeRows = false;
            this.dgvCriteria.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCriteria.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvCriteria.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCriteria.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dgvCriteria_Code,
            this.dgvCriteria_Name,
            this.dgvCriteria_Layer,
            this.dgvCriteria_Type,
            this.dgvCriteria_Direction,
            this.dgvCriteria_Standardization});
            this.dgvCriteria.ReadOnly = true;
            this.dgvCriteria.RowHeadersVisible = false;
            this.dgvCriteria.RowTemplate.Height = 23;
            this.dgvCriteria.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCriteria.Size = new System.Drawing.Size(980, 560);
            this.dgvCriteria.TabIndex = 3;
            // 
            // dgvCriteria_Code
            // 
            this.dgvCriteria_Code.HeaderText = "Mã";
            this.dgvCriteria_Code.Name = "dgvCriteria_Code";
            this.dgvCriteria_Code.FillWeight = 50.0F;
            // 
            // dgvCriteria_Name
            // 
            this.dgvCriteria_Name.HeaderText = "Tên tiêu chí";
            this.dgvCriteria_Name.Name = "dgvCriteria_Name";
            this.dgvCriteria_Name.FillWeight = 230.0F;
            // 
            // dgvCriteria_Layer
            // 
            this.dgvCriteria_Layer.HeaderText = "Lớp nguồn";
            this.dgvCriteria_Layer.Name = "dgvCriteria_Layer";
            this.dgvCriteria_Layer.FillWeight = 110.0F;
            // 
            // dgvCriteria_Type
            // 
            this.dgvCriteria_Type.HeaderText = "Loại";
            this.dgvCriteria_Type.Name = "dgvCriteria_Type";
            this.dgvCriteria_Type.FillWeight = 80.0F;
            // 
            // dgvCriteria_Direction
            // 
            this.dgvCriteria_Direction.HeaderText = "Chiều tác động";
            this.dgvCriteria_Direction.Name = "dgvCriteria_Direction";
            this.dgvCriteria_Direction.FillWeight = 140.0F;
            // 
            // dgvCriteria_Standardization
            // 
            this.dgvCriteria_Standardization.HeaderText = "Phương pháp chuẩn hóa";
            this.dgvCriteria_Standardization.Name = "dgvCriteria_Standardization";
            this.dgvCriteria_Standardization.FillWeight = 170.0F;
            // 
            // tbAdd
            // 
            this.tbAdd.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.ImageAndText;
            this.tbAdd.Size = new System.Drawing.Size(40, 22);
            this.tbAdd.Text = "Thêm tiêu chí";
            this.tbAdd.ToolTipText = "Thêm tiêu chí mới";
            // 
            // tbEdit
            // 
            this.tbEdit.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.ImageAndText;
            this.tbEdit.Size = new System.Drawing.Size(40, 22);
            this.tbEdit.Text = "Sửa";
            this.tbEdit.ToolTipText = "Sửa tiêu chí đang chọn";
            // 
            // tbDelete
            // 
            this.tbDelete.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.ImageAndText;
            this.tbDelete.Size = new System.Drawing.Size(40, 22);
            this.tbDelete.Text = "Xóa";
            this.tbDelete.ToolTipText = "Xóa tiêu chí đang chọn";
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 25);
            // 
            // tbEnvironment
            // 
            this.tbEnvironment.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.ImageAndText;
            this.tbEnvironment.Size = new System.Drawing.Size(40, 22);
            this.tbEnvironment.Text = "Môi trường phân tích…";
            this.tbEnvironment.ToolTipText = "Thiết lập môi trường phân tích raster (UC11.2)";
            // 
            // tbWeights
            // 
            this.tbWeights.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.ImageAndText;
            this.tbWeights.Size = new System.Drawing.Size(40, 22);
            this.tbWeights.Text = "Xác định trọng số (AHP)…";
            this.tbWeights.ToolTipText = "Chuyển sang UC12";
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Size = new System.Drawing.Size(6, 25);
            // 
            // tbOpenScenario
            // 
            this.tbOpenScenario.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.ImageAndText;
            this.tbOpenScenario.Size = new System.Drawing.Size(40, 22);
            this.tbOpenScenario.Text = "Mở kịch bản…";
            this.tbOpenScenario.ToolTipText = "Mở tệp kịch bản JSON/XML";
            // 
            // tbSaveScenario
            // 
            this.tbSaveScenario.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.ImageAndText;
            this.tbSaveScenario.Size = new System.Drawing.Size(40, 22);
            this.tbSaveScenario.Text = "Lưu kịch bản…";
            this.tbSaveScenario.ToolTipText = "Lưu kịch bản JSON/XML";
            // 
            // slScenario
            // 
            this.slScenario.AutoSize = false;
            this.slScenario.Size = new System.Drawing.Size(190, 17);
            this.slScenario.Text = "Kịch bản: KB01 – Cơ sở";
            this.slScenario.BorderSides = ((System.Windows.Forms.ToolStripStatusLabelBorderSides)(((System.Windows.Forms.ToolStripStatusLabelBorderSides.Left | System.Windows.Forms.ToolStripStatusLabelBorderSides.Right))));
            this.slScenario.BorderStyle = System.Windows.Forms.Border3DStyle.Etched;
            // 
            // slCount
            // 
            this.slCount.Size = new System.Drawing.Size(60, 17);
            this.slCount.Spring = true;
            this.slCount.Text = "5 nhân tố · 4 ràng buộc";
            // 
            // slNeedCalc
            // 
            this.slNeedCalc.AutoSize = false;
            this.slNeedCalc.Size = new System.Drawing.Size(210, 17);
            this.slNeedCalc.Text = "⚠ Cần tính lại trọng số (UC12)";
            this.slNeedCalc.BorderSides = ((System.Windows.Forms.ToolStripStatusLabelBorderSides)(((System.Windows.Forms.ToolStripStatusLabelBorderSides.Left | System.Windows.Forms.ToolStripStatusLabelBorderSides.Right))));
            this.slNeedCalc.BorderStyle = System.Windows.Forms.Border3DStyle.Etched;
            // 
            // FrmCriteriaManager
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(980, 560);
            this.Controls.Add(this.dgvCriteria);
            this.Controls.Add(this.pnlBtn);
            this.Controls.Add(this.statusCriteria);
            this.Controls.Add(this.toolCriteria);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Name = "FrmCriteriaManager";
            this.Text = "Quản lý bộ tiêu chí – KB01 Cơ sở";
            this.toolCriteria.ResumeLayout(false);
            this.toolCriteria.PerformLayout();
            this.statusCriteria.ResumeLayout(false);
            this.statusCriteria.PerformLayout();
            this.pnlBtn.ResumeLayout(false);
            this.pnlBtn.PerformLayout();
            this.pnlBtnR.ResumeLayout(false);
            this.pnlBtnR.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCriteria)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ToolStrip toolCriteria;
        private System.Windows.Forms.StatusStrip statusCriteria;
        private System.Windows.Forms.Panel pnlBtn;
        private System.Windows.Forms.FlowLayoutPanel pnlBtnR;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.DataGridView dgvCriteria;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvCriteria_Code;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvCriteria_Name;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvCriteria_Layer;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvCriteria_Type;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvCriteria_Direction;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvCriteria_Standardization;
        private System.Windows.Forms.ToolStripButton tbAdd;
        private System.Windows.Forms.ToolStripButton tbEdit;
        private System.Windows.Forms.ToolStripButton tbDelete;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripButton tbEnvironment;
        private System.Windows.Forms.ToolStripButton tbWeights;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripButton tbOpenScenario;
        private System.Windows.Forms.ToolStripButton tbSaveScenario;
        private System.Windows.Forms.ToolStripStatusLabel slScenario;
        private System.Windows.Forms.ToolStripStatusLabel slCount;
        private System.Windows.Forms.ToolStripStatusLabel slNeedCalc;
    }
}
