using System;
using System.Drawing;
using System.Windows.Forms;
using FloodProject.Forms;

namespace FloodProject.Forms
{
    // Dữ liệu mẫu + điều hướng giữa các form: CHỈ để minh họa giao diện. Xóa tệp này khi cài đặt chức năng thật.
    partial class FrmOpenScenario
    {
        partial void DemoInit()
        {
            this.dgvError.Rows.Add(new object[] { "TC05", "SuDungDat", "Lớp nguồn không có trên bản đồ" });
            this.dgvError.Rows.Add(new object[] { "RB04", "VungCam", "Lớp nguồn không có trên bản đồ" });
        }
    }
}
