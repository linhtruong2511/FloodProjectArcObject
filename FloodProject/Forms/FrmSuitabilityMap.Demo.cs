using System;
using System.Drawing;
using System.Windows.Forms;
using FloodProject.Forms;

namespace FloodProject.Forms
{
    // Dữ liệu mẫu + điều hướng giữa các form: CHỈ để minh họa giao diện. Xóa tệp này khi cài đặt chức năng thật.
    partial class FrmSuitabilityMap
    {
        partial void DemoInit()
        {
            this.btnWeights.Click += (s, e) => FormHub.ShowDialogOf<FrmAhpWeights>(this);
        }

public static FrmSuitabilityMap Create(int tab)
        {
            var f = new FrmSuitabilityMap();
            f.tabSteps.SelectedIndex = tab;
            return f;
        }
    }
}
