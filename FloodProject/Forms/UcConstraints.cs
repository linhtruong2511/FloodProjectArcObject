using System;
using System.Drawing;
using System.Windows.Forms;

namespace FloodProject.Forms
{
    public partial class UcConstraints : UserControl
    {
        public UcConstraints()
        {
            InitializeComponent();
            DemoInit();
        }

        // Dữ liệu mẫu và điều hướng minh họa nằm ở UcConstraints.Demo.cs (xóa tệp đó khi cài đặt chức năng thật).
        partial void DemoInit();
    }
}
