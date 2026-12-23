using System;
using System.Drawing;
using System.Windows.Forms;
using FloodProject.Forms;

namespace FloodProject.Forms
{
    // Dữ liệu mẫu + điều hướng giữa các form: CHỈ để minh họa giao diện. Xóa tệp này khi cài đặt chức năng thật.
    partial class UcCreateCriterionLayer
    {
        partial void DemoInit()
        {
            this.dgvCreate.Rows.Add(new object[] { true, "TC01", "Khoảng cách đến đường giao thông", "GiaoThong", "Khoảng cách Euclide", "—", "Hoàn tất", "Euc_GiaoThong" });
            this.dgvCreate.Rows.Add(new object[] { true, "TC02", "Khoảng cách đến biên vùng ngập lịch sử", "VungNgapLichSu", "Khoảng cách Euclide", "—", "Hoàn tất", "Euc_VungNgap" });
            this.dgvCreate.Rows.Add(new object[] { true, "TC03", "Khoảng cách đến khu dân cư", "DanCu", "Khoảng cách Euclide", "—", "Đang chạy…", "Euc_DanCu" });
            this.dgvCreate.Rows.Add(new object[] { true, "RB02", "Khoảng cách đến sông hồ", "ThuyHe", "Khoảng cách Euclide", "—", "Chờ chạy", "Euc_ThuyHe" });
            this.dgvCreate.Rows.Add(new object[] { true, "TC06", "Khoảng cách đến trạm hiện có", "CoSoHienCo", "Khoảng cách Euclide", "—", "Chờ chạy", "Euc_CoSo" });
            this.dgvCreate.Rows.Add(new object[] { true, "TC05", "Loại sử dụng đất", "SuDungDat", "Vector → Raster", "LoaiDat", "Chờ chạy", "R_SuDungDat" });
            this.dgvCreate.Rows.Add(new object[] { true, "RB01", "Vùng ngập lịch sử (ràng buộc)", "VungNgapLichSu", "Vector → Raster", "MaNgap", "Chờ chạy", "R_VungNgap" });
            this.dgvCreate.Rows.Add(new object[] { true, "RB04", "Vùng cấm (ràng buộc)", "VungCam", "Vector → Raster", "LoaiVungCam", "Lỗi: lớp nguồn rỗng – bỏ qua", "—" });
            this.dgvCreate.Rows.Add(new object[] { true, "TC04", "Độ dốc địa hình", "DEM_30m", "Độ dốc (Slope)", "Độ (°)", "Chờ chạy", "Slope_DEM" });
            this.rtbLog.Text = "[14:02:11] Kiểm tra môi trường phân tích … OK\r\n[14:02:12] Euc_GiaoThong … hoàn tất (3,4 s)\r\n" +
                "[14:02:15] Euc_VungNgap … hoàn tất (2,9 s)\r\n[14:02:18] Euc_DanCu … đang chạy\r\n" +
                "[14:02:18] CẢNH BÁO: VungCam rỗng – bỏ qua RB04";
        }
    }
}
