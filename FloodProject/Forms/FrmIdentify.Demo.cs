using System;
using System.Drawing;
using System.Windows.Forms;
using FloodProject.Forms;

namespace FloodProject.Forms
{
    // Dữ liệu mẫu + điều hướng giữa các form: CHỈ để minh họa giao diện. Xóa tệp này khi cài đặt chức năng thật.
    partial class FrmIdentify
    {
        partial void DemoInit()
        {
            var nd1 = this.tvFeatures.Nodes.Add("DanCu");
            var nd2 = nd1.Nodes.Add("Xã Hồng Hà (OBJECTID 1)");
            var nd3 = this.tvFeatures.Nodes.Add("VungNgapLichSu");
            var nd4 = nd3.Nodes.Add("Ngập Yagi 09/2024 (OBJECTID 7)");
            var nd5 = this.tvFeatures.Nodes.Add("GiaoThong");
            var nd6 = nd5.Nodes.Add("Quốc lộ 70 (OBJECTID 112)");
            this.tvFeatures.ExpandAll();
            this.dgvAttributes.Rows.Add(new object[] { "OBJECTID", "1" });
            this.dgvAttributes.Rows.Add(new object[] { "MaXa", "X001" });
            this.dgvAttributes.Rows.Add(new object[] { "TenXa", "Hồng Hà" });
            this.dgvAttributes.Rows.Add(new object[] { "LoaiDat", "Đất ở" });
            this.dgvAttributes.Rows.Add(new object[] { "SoHo", "412" });
            this.dgvAttributes.Rows.Add(new object[] { "DienTich_ha", "128,40" });
            this.dgvAttributes.Rows.Add(new object[] { "DoSauTB_m", "1,2" });
        }
    }
}
