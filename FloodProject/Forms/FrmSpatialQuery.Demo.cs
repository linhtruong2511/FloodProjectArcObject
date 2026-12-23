using System;
using System.Drawing;
using System.Windows.Forms;
using FloodProject.Forms;

namespace FloodProject.Forms
{
    // Dữ liệu mẫu + điều hướng giữa các form: CHỈ để minh họa giao diện. Xóa tệp này khi cài đặt chức năng thật.
    partial class FrmSpatialQuery
    {
        partial void DemoInit()
        {
            this.btnExport.Click += (s, e) => FormHub.ShowDialogOf<FrmExportTable>(this);
            this.btnBuildExpression.Click += (s, e) => FormHub.ShowTool<FrmAttributeQuery>(this);
        }

public static FrmSpatialQuery Create(bool isCombined)
        {
            var f = new FrmSpatialQuery();
            f.Text = isCombined ? "Truy vấn kết hợp (thuộc tính + vị trí)" : "Truy vấn theo vị trí";
            if (!isCombined)
            {
                f.grpAttributes.Visible = false;
                f.lblResult.Text = "Kết quả: 52 đối tượng DanCu cách VungNgapLichSu ≤ 1.000 m";
                f.ClientSize = new System.Drawing.Size(f.ClientSize.Width, f.ClientSize.Height - f.grpAttributes.Height);
            }
            return f;
        }
    }
}
