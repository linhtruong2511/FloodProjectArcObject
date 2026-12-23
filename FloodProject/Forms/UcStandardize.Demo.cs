using System;
using System.Drawing;
using System.Windows.Forms;
using FloodProject.Forms;

namespace FloodProject.Forms
{
    // Dữ liệu mẫu + điều hướng giữa các form: CHỈ để minh họa giao diện. Xóa tệp này khi cài đặt chức năng thật.
    partial class UcStandardize
    {
        partial void DemoInit()
        {
            this.dgvCriteria.Rows.Add(new object[] { "TC01", "Khoảng cách đến đường giao thông", "Đã chuẩn hóa" });
            this.dgvCriteria.Rows.Add(new object[] { "TC02", "Khoảng cách đến biên vùng ngập", "Đã chuẩn hóa" });
            this.dgvCriteria.Rows.Add(new object[] { "TC03", "Khoảng cách đến khu dân cư", "Chưa" });
            this.dgvCriteria.Rows.Add(new object[] { "TC04", "Độ dốc địa hình", "Chưa" });
            this.dgvCriteria.Rows.Add(new object[] { "TC05", "Loại sử dụng đất", "Chưa" });
            this.dgvCriteria.Rows.Add(new object[] { "TC06", "Khoảng cách đến trạm hiện có", "Chưa" });
            this.dgvThreshold.Rows.Add(new object[] { "0", "500", "5" });
            this.dgvThreshold.Rows.Add(new object[] { "500", "1000", "4" });
            this.dgvThreshold.Rows.Add(new object[] { "1000", "2000", "3" });
            this.dgvThreshold.Rows.Add(new object[] { "2000", "5000", "2" });
            this.dgvThreshold.Rows.Add(new object[] { "5000", "∞", "1" });
        }
    }
}
