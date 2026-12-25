using System.IO;
using System.Windows.Forms;
using FloodProject.Services;
using FloodProject.Utils;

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
    /// điều hướng minh họa ở FrmMain.Demo.cs. Các chức năng thật được tách theo use case:
    /// FrmMain.Document.cs (UC01), FrmMain.Navigation.cs (UC02.1), FrmMain.Status.cs (UC02.2),
    /// FrmMain.Layers.cs (UC03.1), FrmMain.Toc.cs (UC03.2, UC03.3).
    /// </summary>
    public partial class FrmMain : Form
    {
        private const string AppTitlePrefix = "Hệ thống GIS lựa chọn vị trí trạm cứu hộ lũ lụt";

        public FrmMain()
        {
            InitializeComponent();
            this.axTOCControl1.SetBuddyControl(this.axMapControl1);
            DemoInit();
            SetRole(Role.CanBoQuanLy);

            this.FormClosing += FrmMain_FormClosing;
            InitializeDocumentState();
            InitializeNavigation();
            InitializeStatusDisplay();
            InitializeLayers();
            InitializeToc();
            InitializeQuery();
            InitializeSurvey();
            InitializeEditing();
            InitializeLayout();
            InitializeProblem();
            InitializeAnalysis();
            UpdateWindowTitle();
            UpdateDocumentStatus("Sẵn sàng");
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

        private void UpdateWindowTitle()
        {
            string docName = string.IsNullOrEmpty(_currentMxdPath)
                ? "Bản đồ mới"
                : Path.GetFileName(_currentMxdPath);
            this.Text = AppTitlePrefix + " – " + docName + (_isDirty ? " *" : "");
        }

        private void UpdateDocumentStatus(string message)
        {
            if (!string.IsNullOrEmpty(message))
            {
                this.slMessage.Text = message;
            }
            this.slCRS.Text = MapDocumentService.GetSpatialReferenceLabel(this.axMapControl1.Map);
            UpdateUnitDisplay();
            UpdateScaleDisplay(force: false);
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape && !this.txtScale.Focused && TryCancelNavigationMode())
            {
                return true;
            }
            if (keyData == Keys.Delete && TryHandleEditDeleteKey())
            {
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void FrmMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing || e.CloseReason == CloseReason.ApplicationExitCall)
            {
                if (!ConfirmEndEditingIfActive("Thoát ứng dụng"))
                {
                    e.Cancel = true;
                    return;
                }
                if (!ConfirmSaveIfDirty("Thoát ứng dụng"))
                {
                    e.Cancel = true;
                    return;
                }
            }

            DisposeDocumentEvents();
            DisposeEditing();
            DisposeSurvey();
            DisposeNavigation();
            DisposeStatusDisplay();
            DisposeToc();
            DisposeQuery();
        }
    }
}
