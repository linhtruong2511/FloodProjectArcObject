using System;
using System.Drawing;
using System.Windows.Forms;
using FloodProject.Forms;

namespace FloodProject.Forms
{
    // Dữ liệu mẫu + điều hướng giữa các form: CHỈ để minh họa giao diện. Xóa tệp này khi cài đặt chức năng thật.
    partial class FrmCrsWarning
    {
        partial void DemoInit()
        {
            this.lvMismatch.Items.Add(new System.Windows.Forms.ListViewItem(new string[] { "CoSoHienCo", "VN-2000 (EPSG:4756)", "VN-2000 / UTM 48N (EPSG:3405)" }));
            this.lvMismatch.Items.Add(new System.Windows.Forms.ListViewItem(new string[] { "DanCu_OSM", "WGS 84 (EPSG:4326)", "VN-2000 / UTM 48N (EPSG:3405)" }));
        }
    }
}
