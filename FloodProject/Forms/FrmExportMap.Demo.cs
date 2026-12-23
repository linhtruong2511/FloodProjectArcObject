using System;
using System.Drawing;
using System.Windows.Forms;
using FloodProject.Forms;

namespace FloodProject.Forms
{
    // Dữ liệu mẫu + điều hướng giữa các form: CHỈ để minh họa giao diện. Xóa tệp này khi cài đặt chức năng thật.
    partial class FrmExportMap
    {
        partial void DemoInit()
        {
            this.btnOk.Click += (s, e) => FormHub.ShowDialogOf<FrmExportResult>(this);
        }
    }
}
