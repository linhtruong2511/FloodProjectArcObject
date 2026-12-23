using System;
using System.Drawing;
using System.Windows.Forms;
using FloodProject.Forms;

namespace FloodProject.Forms
{
    // Dữ liệu mẫu + điều hướng giữa các form: CHỈ để minh họa giao diện. Xóa tệp này khi cài đặt chức năng thật.
    partial class FrmEditAttributes
    {
        partial void DemoInit()
        {
            this.lblError.Visible = false;
            this.txtObjectId.TabStop = false;
        }

public static FrmEditAttributes Create(bool isNewFeature)
        {
            var f = new FrmEditAttributes();
            f.Text = isNewFeature ? "Nhập thuộc tính đối tượng mới" : "Sửa thuộc tính đối tượng (OBJECTID = 15)";
            if (isNewFeature)
            {
                f.txtObjectId.Text = "(tự sinh)";
                f.txtCommuneCode.Text = "";
                f.txtCommuneName.Text = "";
                f.numHouseholds.Value = 0;
                f.numArea.Value = 0;
            }
            else
            {
                f.numHouseholds.Value = 230;
                f.numArea.Value = 96.4m;
                f.txtCommuneCode.BackColor = System.Drawing.Color.MistyRose;
                f.lblError.Text = "⚠ Giá trị ngoài miền cho phép ở trường được tô đỏ.";
                f.lblError.Visible = true;
            }
            return f;
        }
    }
}
