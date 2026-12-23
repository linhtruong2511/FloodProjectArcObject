using System;
using System.Drawing;
using System.Windows.Forms;
using FloodProject.Forms;

namespace FloodProject.Forms
{
    // Dữ liệu mẫu + điều hướng giữa các form: CHỈ để minh họa giao diện. Xóa tệp này khi cài đặt chức năng thật.
    partial class FrmQueryResult
    {
        partial void DemoInit()
        {
            this.dgvResult.Rows.Add(new object[] { 1, "X001", "Hồng Hà", "Đất ở", 412, 128.4 });
            this.dgvResult.Rows.Add(new object[] { 4, "X004", "Cổ Nhuế", "Đất ở", 530, 142.9 });
            this.dgvResult.Rows.Add(new object[] { 8, "X008", "Sơn Đồng", "Đất ở", 344, 119.67 });
            this.dgvResult.Rows.Add(new object[] { 11, "X011", "Đại Mỗ", "Đất ở", 205, 98.21 });
            this.dgvResult.Rows.Add(new object[] { 15, "X015", "Đan Phượng", "Đất ở", 230, 96.4 });
            this.btnExport.Click += (s, e) => FormHub.ShowDialogOf<FrmExportTable>(this);
        }
    }
}
