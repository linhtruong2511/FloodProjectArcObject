using System;
using System.Drawing;
using System.Windows.Forms;

namespace FloodProject.Forms
{
    public partial class FrmRenameLayer : Form
    {
        public FrmRenameLayer()
        {
            InitializeComponent();
            DemoInit();
        }

        // Dữ liệu mẫu và điều hướng minh họa nằm ở FrmRenameLayer.Demo.cs (xóa tệp đó khi cài đặt chức năng thật).
        partial void DemoInit();
    }
}
