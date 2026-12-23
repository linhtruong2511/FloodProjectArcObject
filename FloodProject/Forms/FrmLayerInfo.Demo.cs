using System;
using System.Drawing;
using System.Windows.Forms;
using FloodProject.Forms;

namespace FloodProject.Forms
{
    // Dữ liệu mẫu + điều hướng giữa các form: CHỈ để minh họa giao diện. Xóa tệp này khi cài đặt chức năng thật.
    partial class FrmLayerInfo
    {
        partial void DemoInit()
        {
            this.lblCrsWarning.Visible = false;
        }

public static FrmLayerInfo Create(bool raster)
        {
            var f = new FrmLayerInfo();
            f.grpVector.Visible = !raster;
            f.grpRaster.Visible = raster;
            f.Text = raster ? "Thuộc tính lớp raster" : "Thuộc tính lớp vector";
            if (raster)
            {
                f.txtName.Text = "DEM_30m";
                f.txtSource.Text = @"D:\CuuHoLu\CuuHoLu_Nen.gdb\DEM_30m";
                f.ClientSize = new System.Drawing.Size(f.ClientSize.Width, f.ClientSize.Height - f.grpVector.Height);
            }
            else
            {
                f.ClientSize = new System.Drawing.Size(f.ClientSize.Width, f.ClientSize.Height - f.grpRaster.Height);
            }
            return f;
        }
    }
}
