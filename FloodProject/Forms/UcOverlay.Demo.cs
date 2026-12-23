using System;
using System.Drawing;
using System.Windows.Forms;
using FloodProject.Forms;

namespace FloodProject.Forms
{
    // Dữ liệu mẫu + điều hướng giữa các form: CHỈ để minh họa giao diện. Xóa tệp này khi cài đặt chức năng thật.
    partial class UcOverlay
    {
        partial void DemoInit()
        {
            this.dgvThresholdS.Rows.Add(new object[] { "#1A9850", "Rất phù hợp", "4,00", "5,00" });
            this.dgvThresholdS.Rows.Add(new object[] { "#A6D96A", "Phù hợp", "3,00", "4,00" });
            this.dgvThresholdS.Rows.Add(new object[] { "#FEE08B", "Ít phù hợp", "2,00", "3,00" });
            this.dgvThresholdS.Rows.Add(new object[] { "#D73027", "Không phù hợp", "0,00", "2,00" });
            this.dgvArea.Rows.Add(new object[] { "#1A9850", "Rất phù hợp", "1.284,5", "4,7 %" });
            this.dgvArea.Rows.Add(new object[] { "#A6D96A", "Phù hợp", "5.920,3", "21,5 %" });
            this.dgvArea.Rows.Add(new object[] { "#FEE08B", "Ít phù hợp", "9.874,1", "35,9 %" });
            this.dgvArea.Rows.Add(new object[] { "#D73027", "Không phù hợp", "10.421,0", "37,9 %" });
            this.dgvArea.Rows.Add(new object[] { "", "Tổng", "27.499,9", "100 %" });
            this.chtArea.Series[0].Points.AddXY("Rất phù hợp", 1284.5);
            this.chtArea.Series[0].Points.AddXY("Phù hợp", 5920.3);
            this.chtArea.Series[0].Points.AddXY("Ít phù hợp", 9874.1);
            this.chtArea.Series[0].Points.AddXY("Không phù hợp", 10421.0);
            this.btnSymbology.Click += (s, e) => FormHub.ShowDialogOf<FrmRasterSymbology>(this.FindForm());
            FormHub.PaintSwatches(this.dgvThresholdS, 0);
            FormHub.PaintSwatches(this.dgvArea, 0);
        }
    }
}
