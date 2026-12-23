using System;
using System.Drawing;
using System.Windows.Forms;
using FloodProject.Forms;

namespace FloodProject.Forms
{
    // Dữ liệu mẫu + điều hướng giữa các form: CHỈ để minh họa giao diện. Xóa tệp này khi cài đặt chức năng thật.
    partial class FrmAttributeQuery
    {
        partial void DemoInit()
        {
            this.btnExport.Click += (s, e) => FormHub.ShowDialogOf<FrmExportTable>(this);
            this.btnResults.Click += (s, e) => FormHub.ShowWindow<FrmQueryResult>(this);
            this.lstFields.SelectedIndex = 3;
            this.cboLayer.SelectedIndex = 0;
            this.cboMode.SelectedIndex = 0;
        }
    }
}
