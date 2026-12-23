using System;
using System.Drawing;
using System.Windows.Forms;
using FloodProject.Forms;

namespace FloodProject.Forms
{
    // Dữ liệu mẫu + điều hướng giữa các form: CHỈ để minh họa giao diện. Xóa tệp này khi cài đặt chức năng thật.
    partial class FrmExportResult
    {
        partial void DemoInit()
        {

        }

public static FrmExportResult Create(params string[] files)
        {
            var f = new FrmExportResult();
            f.lstFiles.Items.Clear();
            f.lstFiles.Items.AddRange(files);
            return f;
        }
    }
}
