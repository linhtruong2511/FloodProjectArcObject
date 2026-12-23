using System;
using System.Drawing;
using System.Windows.Forms;

namespace FloodProject.Forms
{
    public partial class FrmAttributeTable : Form
    {
        public FrmAttributeTable()
        {
            InitializeComponent();
            DemoInit();
        }

        // Dữ liệu mẫu và điều hướng minh họa nằm ở FrmAttributeTable.Demo.cs (xóa tệp đó khi cài đặt chức năng thật).
        partial void DemoInit();
    }
}
