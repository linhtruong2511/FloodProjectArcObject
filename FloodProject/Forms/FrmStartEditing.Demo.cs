using System;
using System.Drawing;
using System.Windows.Forms;
using FloodProject.Forms;

namespace FloodProject.Forms
{
    // Dữ liệu mẫu + điều hướng giữa các form: CHỈ để minh họa giao diện. Xóa tệp này khi cài đặt chức năng thật.
    partial class FrmStartEditing
    {
        partial void DemoInit()
        {
            this.lvLayers.Items.Add(new System.Windows.Forms.ListViewItem(new string[] { "VungUngVien", "Polygon", "Có thể ghi" }) { Checked = true });
            this.lvLayers.Items.Add(new System.Windows.Forms.ListViewItem(new string[] { "VungCam", "Polygon", "Có thể ghi" }) { Checked = true });
            this.lvLayers.Items.Add(new System.Windows.Forms.ListViewItem(new string[] { "CoSoHienCo", "Point", "Có thể ghi" }));
            this.lvLayers.Items.Add(new System.Windows.Forms.ListViewItem(new string[] { "GiaoThong", "Polyline", "Chỉ đọc" }));
            this.lvLayers.Items.Add(new System.Windows.Forms.ListViewItem(new string[] { "DanCu", "Polygon", "Đang bị khóa bởi người dùng khác" }));
            this.lvLayers.Items[3].ForeColor = Color.Gray;
            this.lvLayers.Items[4].ForeColor = Color.Gray;
        }
    }
}
