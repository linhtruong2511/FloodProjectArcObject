using System;
using System.Drawing;
using System.Windows.Forms;
using FloodProject.Forms;

namespace FloodProject.Forms
{
    // Dữ liệu mẫu + điều hướng giữa các form: CHỈ để minh họa giao diện. Xóa tệp này khi cài đặt chức năng thật.
    partial class FrmExportReport
    {
        partial void DemoInit()
        {
            this.dgvComponents.Rows.Add(new object[] { true, "Bảng bộ tiêu chí", "Excel (.xlsx)", "BoTieuChi.xlsx", "Sẵn sàng" });
            this.dgvComponents.Rows.Add(new object[] { true, "Ma trận so sánh cặp AHP", "Excel (.xlsx)", "MaTranAHP.xlsx", "Sẵn sàng" });
            this.dgvComponents.Rows.Add(new object[] { true, "Vector trọng số và chỉ số CR", "Excel (.xlsx)", "TrongSo_CR.xlsx", "Sẵn sàng" });
            this.dgvComponents.Rows.Add(new object[] { true, "Bảng thống kê diện tích thích nghi", "Excel (.xlsx)", "DienTichThichNghi.xlsx", "Sẵn sàng" });
            this.dgvComponents.Rows.Add(new object[] { true, "Bảng xếp hạng phương án", "Excel (.xlsx)", "BangXepHang.xlsx", "Sẵn sàng" });
            this.dgvComponents.Rows.Add(new object[] { true, "Bản đồ thích nghi", "PDF", "BanDoThichNghi.pdf", "Sẵn sàng" });
            this.dgvComponents.Rows.Add(new object[] { true, "Bản đồ phương án được chọn", "PDF", "BanDoPhuongAn_PA03.pdf", "Sẵn sàng" });
            this.dgvComponents.Rows.Add(new object[] { false, "Bảng phạm vi phục vụ (KK)", "Excel (.xlsx)", "PhamViPhucVu.xlsx", "Thiếu: chưa chạy UC16 – Xác định phạm vi phục vụ" });
            this.btnExport.Click += (s, e) => FormHub.ShowDialogForm(FrmExportResult.Create("BoTieuChi.xlsx", "MaTranAHP.xlsx", "TrongSo_CR.xlsx", "DienTichThichNghi.xlsx", "BangXepHang.xlsx", "BanDoThichNghi.pdf", "BanDoPhuongAn_PA03.pdf"), this);
            this.dgvComponents.Rows[7].DefaultCellStyle.ForeColor = Color.Firebrick;
            this.dgvComponents.Rows[7].Cells[0].ReadOnly = true;
        }
    }
}
