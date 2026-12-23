using System;
using System.Drawing;
using System.Windows.Forms;
using FloodProject.Forms;

namespace FloodProject.Forms
{
    // Dữ liệu mẫu + điều hướng giữa các form: CHỈ để minh họa giao diện. Xóa tệp này khi cài đặt chức năng thật.
    partial class FrmRasterSymbology
    {
        partial void DemoInit()
        {
            this.dgvClassify.Rows.Add(new object[] { "#D73027", "0,00", "2,00", "Không phù hợp" });
            this.dgvClassify.Rows.Add(new object[] { "#FEE08B", "2,00", "3,00", "Ít phù hợp" });
            this.dgvClassify.Rows.Add(new object[] { "#A6D96A", "3,00", "4,00", "Phù hợp" });
            this.dgvClassify.Rows.Add(new object[] { "#1A9850", "4,00", "5,00", "Rất phù hợp" });
            FormHub.PaintSwatches(this.dgvClassify, 0);
        }
    }
}
