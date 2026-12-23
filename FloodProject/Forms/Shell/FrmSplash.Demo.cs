using System;
using System.Drawing;
using System.Windows.Forms;
using FloodProject.Forms;

namespace FloodProject.Forms
{
    // Dữ liệu mẫu + điều hướng giữa các form: CHỈ để minh họa giao diện. Xóa tệp này khi cài đặt chức năng thật.
    partial class FrmSplash
    {
        partial void DemoInit()
        {
            this.lblError.Visible = false;
            this.pnlBtnError.Visible = false;
        }

public static FrmSplash Create(bool isError)
        {
            var f = new FrmSplash();
            if (isError)
            {
                f.lblLicense.Text = "Chưa khởi tạo được";
                f.lblLicense.ForeColor = System.Drawing.Color.FromArgb(198, 40, 40);
                f.lblSA.Text = "Không khả dụng";
                f.lblSA.ForeColor = System.Drawing.Color.FromArgb(198, 40, 40);
                f.lblError.Visible = true;
                f.pnlBtnError.Visible = true;
                f.prgSplash.Value = 35;
            }
            return f;
        }
    }
}
