using System;
using System.Drawing;
using System.Windows.Forms;
using FloodProject.Forms;

namespace FloodProject
{
    /// <summary>Vai trò người dùng (SRS: ACT-01, ACT-02). ACT-02 kế thừa toàn bộ chức năng ACT-01.</summary>
    public enum Role
    {
        ChuyenVienGIS,
        CanBoQuanLy
    }

    /// <summary>
    /// Cửa sổ chính. Giao diện nằm ở FrmMain.Designer.cs (sinh từ tools/uigen),
    /// điều hướng minh họa ở FrmMain.Demo.cs. Tệp này là phần viết tay.
    /// </summary>
    public partial class FrmMain : Form
    {
        public FrmMain()
        {
            InitializeComponent();
            this.axTOCControl1.SetBuddyControl(this.axMapControl1);
            DemoInit();
            SetRole(Role.CanBoQuanLy);
        }

        partial void DemoInit();

        public Role CurrentRole { get; private set; }

        /// <summary>Chuyển vai trò: ACT-01 không thấy menu Bài toán / Phân tích / Báo cáo (UC11 – UC17).</summary>
        public void SetRole(Role role)
        {
            CurrentRole = role;
            bool manager = role == Role.CanBoQuanLy;
            this.mnuProblem.Visible = manager;
            this.mnuAnalysis.Visible = manager;
            this.mnuReport.Visible = manager;
            this.mnuRoleGis.Checked = !manager;
            this.mnuRoleManager.Checked = manager;
            this.sdRole.Text = "Vai trò: " + (manager ? "Cán bộ quản lý" : "Chuyên viên GIS");
        }

        // ---- thông báo / hộp thoại chuẩn dùng để minh họa các luồng của SRS ----
        private void Info(string text)
        {
            MessageBox.Show(this, text, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private DialogResult Ask(string text, string caption, MessageBoxButtons buttons)
        {
            return MessageBox.Show(this, text, caption, buttons, MessageBoxIcon.Question);
        }

        private void AskSaveBeforeNew()
        {
            Ask("Bản đồ hiện tại có thay đổi chưa lưu. Bạn có muốn lưu không?", "Bản đồ mới", MessageBoxButtons.YesNoCancel);
        }

        private void AskEndEditing()
        {
            Ask("Còn thay đổi chưa lưu. Bạn có muốn lưu trước khi kết thúc phiên biên tập không?",
                "Kết thúc biên tập", MessageBoxButtons.YesNoCancel);
        }

        private void OpenMxdDialog()
        {
            using (var dlg = new OpenFileDialog())
            {
                dlg.Title = "Mở tài liệu bản đồ";
                dlg.Filter = "Tài liệu bản đồ ArcMap (*.mxd)|*.mxd";
                dlg.ShowDialog(this);
            }
        }

        private void SaveMxd(bool saveAs)
        {
            using (var dlg = new SaveFileDialog())
            {
                dlg.Title = saveAs ? "Lưu thành" : "Lưu tài liệu bản đồ";
                dlg.Filter = "Tài liệu bản đồ ArcMap (*.mxd)|*.mxd";
                dlg.OverwritePrompt = true;
                dlg.ShowDialog(this);
            }
        }

        private void axTOCControl1_OnMouseDown(object sender, ESRI.ArcGIS.Controls.ITOCControlEvents_OnMouseDownEvent e)
        {
            if (e.button == 2)
            {
                this.ctxToc.Show(Cursor.Position);
            }
        }
    }
}
