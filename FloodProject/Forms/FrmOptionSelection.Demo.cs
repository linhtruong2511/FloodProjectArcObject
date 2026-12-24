using System;
using System.Drawing;
using System.Windows.Forms;
using FloodProject.Forms;
using FloodProject.Services;

namespace FloodProject.Forms
{
    // Dữ liệu mẫu + điều hướng giữa các form: CHỈ để minh họa giao diện. Xóa tệp này khi cài đặt chức năng thật.
    partial class FrmOptionSelection
    {
        partial void DemoInit()
        {
            this.dgvRanking.Rows.Add(new object[] { 1, "PA03", "41.850", "4,19", "4,62", "85", "1.248", "2,1" });
            this.dgvRanking.Rows.Add(new object[] { 2, "PA07", "36.200", "3,62", "4,55", "140", "1.103", "2,8" });
            this.dgvRanking.Rows.Add(new object[] { 3, "PA01", "28.900", "2,89", "4,48", "210", "962", "3,4" });
            this.dgvRanking.Rows.Add(new object[] { 4, "PA05", "22.350", "2,24", "4,41", "95", "887", "1,9" });
            this.dgvRanking.Rows.Add(new object[] { 5, "PA02", "17.600", "1,76", "4,36", "320", "1.015", "4,5" });
            this.btnExtent.Click += (s, e) => FormHub.ShowDialogOf<FrmServiceArea>(this);
            this.btnExport.Click += (s, e) => FrmExportTable.ShowExportDialog(
                this,
                TableExportSource.FromDataGridView(
                    this.dgvRanking,
                    "BangXepHang_KB01",
                    "BangXepHang",
                    "Bảng xếp hạng phương án"));
            this.dgvRanking.Rows[0].Selected = true;
        }
    }
}
