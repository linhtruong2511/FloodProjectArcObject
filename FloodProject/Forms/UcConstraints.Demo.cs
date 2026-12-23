using System;
using System.Drawing;
using System.Windows.Forms;
using FloodProject.Forms;

namespace FloodProject.Forms
{
    // Dữ liệu mẫu + điều hướng giữa các form: CHỈ để minh họa giao diện. Xóa tệp này khi cài đặt chức năng thật.
    partial class UcConstraints
    {
        partial void DemoInit()
        {
            this.dgvConstraints.Rows.Add(new object[] { true, "RB01", "Vùng ngập lịch sử", "VungNgapLichSu", "Nằm trong vùng ngập lịch sử", "Đã tạo" });
            this.dgvConstraints.Rows.Add(new object[] { true, "RB02", "Hành lang sông < 100 m", "ThuyHe", "Khoảng cách tới sông < 100 m", "Đã tạo" });
            this.dgvConstraints.Rows.Add(new object[] { true, "RB03", "Độ dốc > 15°", "DEM_30m", "Độ dốc > 15°", "Đã tạo" });
            this.dgvConstraints.Rows.Add(new object[] { true, "RB04", "Vùng cấm", "VungCam", "Nằm trong vùng cấm", "Chờ tạo" });
            this.lblWarning.Visible = false;
        }
    }
}
