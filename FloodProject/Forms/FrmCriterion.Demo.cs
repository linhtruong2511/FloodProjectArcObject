using System;
using System.Drawing;
using System.Windows.Forms;
using FloodProject.Forms;

namespace FloodProject.Forms
{
    // Dữ liệu mẫu + điều hướng giữa các form: CHỈ để minh họa giao diện. Xóa tệp này khi cài đặt chức năng thật.
    partial class FrmCriterion
    {
        partial void DemoInit()
        {
            this.dgvThreshold.Rows.Add(new object[] { "0", "500", "5" });
            this.dgvThreshold.Rows.Add(new object[] { "500", "1000", "4" });
            this.dgvThreshold.Rows.Add(new object[] { "1000", "2000", "3" });
            this.dgvThreshold.Rows.Add(new object[] { "2000", "5000", "2" });
            this.dgvThreshold.Rows.Add(new object[] { "5000", "∞", "1" });
        }

public static FrmCriterion Create(bool isEdit)
        {
            var f = new FrmCriterion();
            f.Text = isEdit ? "Sửa tiêu chí – TC01" : "Thêm tiêu chí";
            if (!isEdit)
            {
                f.txtCode.Text = "";
                f.txtName.Text = "";
                f.dgvThreshold.Rows.Clear();
            }
            return f;
        }
    }
}
