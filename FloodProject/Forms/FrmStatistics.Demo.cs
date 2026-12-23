using System;
using System.Drawing;
using System.Windows.Forms;
using FloodProject.Forms;

namespace FloodProject.Forms
{
    // Dữ liệu mẫu + điều hướng giữa các form: CHỈ để minh họa giao diện. Xóa tệp này khi cài đặt chức năng thật.
    partial class FrmStatistics
    {
        partial void DemoInit()
        {
            this.dgvResult.Rows.Add(new object[] { "X001", "1.480", "1.776,0", "1,20", "0,10", "3,80", "0,62" });
            this.dgvResult.Rows.Add(new object[] { "X002", "1.204", "963,2", "0,80", "0,05", "2,90", "0,48" });
            this.dgvResult.Rows.Add(new object[] { "X003", 618, "1.297,8", "2,10", "0,40", "5,20", "0,95" });
            this.dgvResult.Rows.Add(new object[] { "X004", 902, "1.353,0", "1,50", "0,20", "4,10", "0,71" });
            this.dgvResult.Rows.Add(new object[] { "Toàn lớp", "12.458", "14.949,6", "1,20", "0,05", "5,20", "0,84" });
            this.btnExport.Click += (s, e) => FormHub.ShowDialogOf<FrmExportTable>(this);
        }
    }
}
