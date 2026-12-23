using System;
using System.Drawing;
using System.Windows.Forms;
using FloodProject.Forms;

namespace FloodProject.Forms
{
    // Dữ liệu mẫu + điều hướng giữa các form: CHỈ để minh họa giao diện. Xóa tệp này khi cài đặt chức năng thật.
    partial class FrmServiceArea
    {
        partial void DemoInit()
        {
            this.dgvResult.Rows.Add(new object[] { "Diện tích vùng phục vụ (ha)", "1.256,6", "2.841,3", "+ 812,4 (+28,6 %)" });
            this.dgvResult.Rows.Add(new object[] { "Số nhà dân được ứng cứu", "1.248", "5.930", "+ 674" });
            this.dgvResult.Rows.Add(new object[] { "Dân số được ứng cứu (người)", "4.870", "22.410", "+ 2.610" });
            this.dgvResult.Rows.Add(new object[] { "Vùng đệm / mạng đường", "Buffer 2.000 m", "Buffer 2.000 m", "—" });
            this.btnExport.Click += (s, e) => FormHub.ShowDialogOf<FrmExportTable>(this);
            this.lblWarning.Visible = false;
        }
    }
}
