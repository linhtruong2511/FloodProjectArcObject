using System;
using System.Drawing;
using System.Windows.Forms;
using FloodProject.Forms;

namespace FloodProject.Forms
{
    // Dữ liệu mẫu + điều hướng giữa các form: CHỈ để minh họa giao diện. Xóa tệp này khi cài đặt chức năng thật.
    partial class FrmCompareScenarios
    {
        partial void DemoInit()
        {
            this.lvScenarios.Items.Add(new System.Windows.Forms.ListViewItem(new string[] { "KB01 – Cơ sở", "KB01", "Đã có", "Đã có" }) { Checked = true });
            this.lvScenarios.Items.Add(new System.Windows.Forms.ListViewItem(new string[] { "KB02 – Ưu tiên giao thông", "KB02", "Đã có", "Đã có" }) { Checked = true });
            this.lvScenarios.Items.Add(new System.Windows.Forms.ListViewItem(new string[] { "KB03 – Ưu tiên dân cư", "KB03", "Chưa có", "Chưa có – sẽ chạy UC13 + UC14 (include)" }) { Checked = true });
            this.dgvArea.Rows.Add(new object[] { "Rất phù hợp", "1.284,5", "1.402,7", "1.119,8" });
            this.dgvArea.Rows.Add(new object[] { "Phù hợp", "5.920,3", "6.101,4", "5.640,2" });
            this.dgvArea.Rows.Add(new object[] { "Ít phù hợp", "9.874,1", "9.455,9", "10.230,6" });
            this.dgvArea.Rows.Add(new object[] { "Không phù hợp", "10.421,0", "10.539,9", "10.509,3" });
            this.chtCompare.Series[0].Points.AddXY("Rất phù hợp", 1284.5);
            this.chtCompare.Series[0].Points.AddXY("Phù hợp", 5920.3);
            this.chtCompare.Series[0].Points.AddXY("Ít phù hợp", 9874.1);
            this.chtCompare.Series[0].Points.AddXY("Không phù hợp", 10421.0);
            this.chtCompare.Series[1].Points.AddXY("Rất phù hợp", 1402.7);
            this.chtCompare.Series[1].Points.AddXY("Phù hợp", 6101.4);
            this.chtCompare.Series[1].Points.AddXY("Ít phù hợp", 9455.9);
            this.chtCompare.Series[1].Points.AddXY("Không phù hợp", 10539.9);
            this.chtCompare.Series[2].Points.AddXY("Rất phù hợp", 1119.8);
            this.chtCompare.Series[2].Points.AddXY("Phù hợp", 5640.2);
            this.chtCompare.Series[2].Points.AddXY("Ít phù hợp", 10230.6);
            this.chtCompare.Series[2].Points.AddXY("Không phù hợp", 10509.3);
            this.dgvRank.Rows.Add(new object[] { "PA03", 1, 2, 1, "↓1 ở KB02" });
            this.dgvRank.Rows.Add(new object[] { "PA07", 2, 1, 3, "↑1 ở KB02, ↓1 ở KB03" });
            this.dgvRank.Rows.Add(new object[] { "PA01", 3, 3, 2, "↑1 ở KB03" });
            this.dgvRank.Rows.Add(new object[] { "PA05", 4, 5, 4, "↓1 ở KB02" });
            this.dgvRank.Rows.Add(new object[] { "PA02", 5, 4, 5, "↑1 ở KB02" });
            this.dgvWeights.Rows.Add(new object[] { "TC01 Khoảng cách đến đường GT (chính)", "0,255", "0,204", "0,230", "0,281", "0,306" });
            this.dgvWeights.Rows.Add(new object[] { "TC02 Khoảng cách đến biên vùng ngập", "0,244", "0,261", "0,252", "0,236", "0,227" });
            this.dgvWeights.Rows.Add(new object[] { "TC03 Khoảng cách đến khu dân cư", "0,233", "0,249", "0,241", "0,225", "0,217" });
            this.dgvWeights.Rows.Add(new object[] { "TC04 Độ dốc địa hình", "0,128", "0,137", "0,132", "0,124", "0,119" });
            this.dgvWeights.Rows.Add(new object[] { "TC05 Loại sử dụng đất", "0,074", "0,079", "0,077", "0,071", "0,069" });
            this.dgvWeights.Rows.Add(new object[] { "TC06 Khoảng cách đến trạm hiện có", "0,065", "0,069", "0,067", "0,063", "0,061" });
            this.dgvRankSens.Rows.Add(new object[] { "PA03", 1, 2, 1, 1, 1 });
            this.dgvRankSens.Rows.Add(new object[] { "PA07", 2, 1, 2, 2, 2 });
            this.dgvRankSens.Rows.Add(new object[] { "PA01", 3, 3, 3, 3, 4 });
            this.dgvRankSens.Rows.Add(new object[] { "PA05", 4, 4, 4, 4, 3 });
            this.dgvRankSens.Rows.Add(new object[] { "PA02", 5, 5, 5, 5, 5 });
            this.btnExport.Click += (s, e) => FormHub.ShowDialogOf<FrmExportTable>(this);
            this.dgvRankSens.Rows[0].Cells[2].Style.BackColor = Color.MistyRose;   // PA03 mất hạng 1 ở −20 %
        }

public static FrmCompareScenarios Create(int tab)
        {
            var f = new FrmCompareScenarios();
            f.tabCompare.SelectedIndex = tab;
            return f;
        }
    }
}
