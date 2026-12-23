using System;
using System.Drawing;
using System.Windows.Forms;
using FloodProject.Forms;

namespace FloodProject.Forms
{
    // Dữ liệu mẫu + điều hướng giữa các form: CHỈ để minh họa giao diện. Xóa tệp này khi cài đặt chức năng thật.
    partial class FrmVectorSymbology
    {
        partial void DemoInit()
        {
            this.dgvSymbol.Rows.Add(new object[] { "#1A9850", "primary", "Đường cấp 1", "412" });
            this.dgvSymbol.Rows.Add(new object[] { "#91CF60", "secondary", "Đường cấp 2", "1.208" });
            this.dgvSymbol.Rows.Add(new object[] { "#FEE08B", "tertiary", "Đường cấp 3", "3.540" });
            this.dgvSymbol.Rows.Add(new object[] { "#D73027", "residential", "Đường nội thị", "9.871" });
            FormHub.PaintSwatches(this.dgvSymbol, 0);
        }
    }
}
