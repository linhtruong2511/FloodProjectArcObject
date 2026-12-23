using System;
using System.Drawing;
using System.Windows.Forms;
using FloodProject.Forms;

namespace FloodProject.Forms
{
    // Dữ liệu mẫu + điều hướng giữa các form: CHỈ để minh họa giao diện. Xóa tệp này khi cài đặt chức năng thật.
    partial class FrmAddData
    {
        partial void DemoInit()
        {
            this.lvLayers.Items.Add(new System.Windows.Forms.ListViewItem(new string[] { "GiaoThong", "Polyline", "VN-2000 / UTM 48N (EPSG:3405)" }) { Checked = true });
            this.lvLayers.Items.Add(new System.Windows.Forms.ListViewItem(new string[] { "ThuyHe", "Polyline", "VN-2000 / UTM 48N (EPSG:3405)" }) { Checked = true });
            this.lvLayers.Items.Add(new System.Windows.Forms.ListViewItem(new string[] { "DanCu", "Polygon", "VN-2000 / UTM 48N (EPSG:3405)" }) { Checked = true });
            this.lvLayers.Items.Add(new System.Windows.Forms.ListViewItem(new string[] { "VungNgapLichSu", "Polygon", "VN-2000 / UTM 48N (EPSG:3405)" }));
            this.lvLayers.Items.Add(new System.Windows.Forms.ListViewItem(new string[] { "RanhGioiNghienCuu", "Polygon", "VN-2000 / UTM 48N (EPSG:3405)" }));
            this.lvLayers.Items.Add(new System.Windows.Forms.ListViewItem(new string[] { "CoSoHienCo", "Point", "VN-2000 (EPSG:4756)" }));
            this.txtSource.Text = @"D:\CuuHoLu\CuuHoLu_Nen.gdb";
        }

public static FrmAddData Create(bool raster)
        {
            var f = new FrmAddData();
            f.rdoVector.Checked = !raster;
            f.rdoRaster.Checked = raster;
            f.Text = raster ? "Thêm dữ liệu Raster" : "Thêm dữ liệu Vector";
            if (raster)
            {
                f.cboSourceType.SelectedIndex = 2;
                f.lvLayers.Items.Clear();
                f.lvLayers.Items.Add(new ListViewItem(new string[] { "DEM_30m", "Raster (Float32)", "VN-2000 / UTM 48N (EPSG:3405)" }) { Checked = true });
                f.lvLayers.Items.Add(new ListViewItem(new string[] { "DoDoc", "Raster (Float32)", "VN-2000 / UTM 48N (EPSG:3405)" }));
            }
            return f;
        }
    }
}
