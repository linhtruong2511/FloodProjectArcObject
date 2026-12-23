using System;
using System.Windows.Forms;
using FloodProject.Services;
using FloodProject.Utils;

namespace FloodProject.Forms
{
    /// <summary>
    /// Hộp thoại đổi tên hiển thị của lớp trên TOC (UC03.2 / NT-08).
    /// </summary>
    public partial class FrmRenameLayer : Form
    {
        public string NewLayerName { get; private set; }

        public FrmRenameLayer()
        {
            InitializeComponent();
            this.btnOk.DialogResult = DialogResult.None;
            this.btnOk.Click += btnOk_Click;
            this.Shown += FrmRenameLayer_Shown;
        }

        public FrmRenameLayer(string currentName)
            : this()
        {
            string safeName = currentName ?? string.Empty;
            this.txtOldName.Text = safeName;
            this.txtNewName.Text = safeName;
        }

        private void FrmRenameLayer_Shown(object sender, EventArgs e)
        {
            this.txtNewName.Focus();
            this.txtNewName.SelectAll();
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            string newName = (this.txtNewName.Text ?? string.Empty).Trim();
            if (newName.Length == 0)
            {
                MessageHelper.Warn(this, TocLayerService.EmptyNameError, "Đổi tên lớp");
                this.txtNewName.Focus();
                this.txtNewName.SelectAll();
                return;
            }

            NewLayerName = newName;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
