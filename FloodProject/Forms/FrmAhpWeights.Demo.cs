using System;
using System.Drawing;
using System.Windows.Forms;
using FloodProject.Forms;

namespace FloodProject.Forms
{
    // Dữ liệu mẫu + điều hướng giữa các form: CHỈ để minh họa giao diện. Xóa tệp này khi cài đặt chức năng thật.
    partial class FrmAhpWeights
    {
        partial void DemoInit()
        {
            this.dgvWeights.Rows.Add(new object[] { "TC01 Khoảng cách đến đường giao thông", "0,255", "25,5%" });
            this.dgvWeights.Rows.Add(new object[] { "TC02 Khoảng cách đến biên vùng ngập", "0,244", "24,4%" });
            this.dgvWeights.Rows.Add(new object[] { "TC03 Khoảng cách đến khu dân cư", "0,233", "23,3%" });
            this.dgvWeights.Rows.Add(new object[] { "TC04 Độ dốc địa hình", "0,128", "12,8%" });
            this.dgvWeights.Rows.Add(new object[] { "TC05 Loại sử dụng đất", "0,074", "7,4%" });
            this.dgvWeights.Rows.Add(new object[] { "TC06 Khoảng cách đến trạm hiện có", "0,065", "6,5%" });
            this.dgvDirect.Rows.Add(new object[] { "TC01 Khoảng cách đến đường giao thông", "0,30" });
            this.dgvDirect.Rows.Add(new object[] { "TC02 Khoảng cách đến biên vùng ngập", "0,25" });
            this.dgvDirect.Rows.Add(new object[] { "TC03 Khoảng cách đến khu dân cư", "0,20" });
            this.dgvDirect.Rows.Add(new object[] { "TC04 Độ dốc địa hình", "0,12" });
            this.dgvDirect.Rows.Add(new object[] { "TC05 Loại sử dụng đất", "0,08" });
            this.dgvDirect.Rows.Add(new object[] { "TC06 Khoảng cách đến trạm hiện có", "0,05" });
            BuildMatrix(new string[][] { new string[] { "", "1", "1", "2", "3", "5" }, new string[] { "", "", "1", "2", "3", "4" }, new string[] { "", "", "", "2", "3", "3" }, new string[] { "", "", "", "", "2", "2" }, new string[] { "", "", "", "", "", "1" }, new string[] { "", "", "", "", "", "" } });
            this.lblConflict.Visible = false;
        }

private static readonly string[] SaatyScale = new string[] { "1/9", "1/8", "1/7", "1/6", "1/5", "1/4", "1/3", "1/2", "1", "2", "3", "4", "5", "6", "7", "8", "9" };
        private static readonly string[] Names = new string[] { "Đường GT", "Vùng ngập", "Dân cư", "Độ dốc", "Sử dụng đất", "Trạm hiện có" };

        private static string Inverse(string v)
        {
            if (v == "1") return "1";
            if (v.StartsWith("1/")) return v.Substring(2);
            return "1/" + v;
        }

        /// <summary>Dựng ma trận: tam giác trên = combobox thang Saaty, đường chéo = 1, tam giác dưới = 1/aij (chỉ đọc).</summary>
        private void BuildMatrix(string[][] upper)
        {
            var g = this.dgvMatrix;
            g.Rows.Clear();
            var grey = Color.FromArgb(235, 235, 235);
            for (int i = 0; i < Names.Length; i++)
            {
                g.Rows.Add();
                var row = g.Rows[i];
                row.Cells[0].Value = Names[i];
                row.Cells[0].Style.BackColor = grey;
                row.Cells[0].Style.Font = new Font(g.Font, FontStyle.Bold);
                for (int j = 0; j < Names.Length; j++)
                {
                    if (j > i)
                    {
                        var cb = new DataGridViewComboBoxCell();
                        cb.Items.AddRange(SaatyScale);
                        cb.Value = upper[i][j];
                        row.Cells[j + 1] = cb;
                    }
                    else
                    {
                        var c = row.Cells[j + 1];
                        c.Value = j == i ? "1" : Inverse(upper[j][i]);
                        c.ReadOnly = true;
                        c.Style.BackColor = grey;
                        c.Style.ForeColor = Color.Gray;
                    }
                }
            }
        }

        /// <summary>Trạng thái CR ≥ 0,10 (ma trận không nhất quán): chặn Áp dụng, hiện cặp mâu thuẫn nhất.</summary>
        public static FrmAhpWeights Create(bool isInconsistent)
        {
            var f = new FrmAhpWeights();
            if (isInconsistent)
            {
                f.BuildMatrix(new string[][] { new string[] { "", "1", "1", "9", "1/3", "5" }, new string[] { "", "", "1", "2", "3", "4" }, new string[] { "", "", "", "2", "3", "1/5" }, new string[] { "", "", "", "", "2", "2" }, new string[] { "", "", "", "", "", "1" }, new string[] { "", "", "", "", "", "" } });
                f.dgvWeights.Rows.Clear();
                f.dgvWeights.Rows.Add(new object[] { "TC01 Khoảng cách đến đường giao thông", "0,262", "26,2%" });
                f.dgvWeights.Rows.Add(new object[] { "TC02 Khoảng cách đến biên vùng ngập", "0,209", "20,9%" });
                f.dgvWeights.Rows.Add(new object[] { "TC03 Khoảng cách đến khu dân cư", "0,148", "14,8%" });
                f.dgvWeights.Rows.Add(new object[] { "TC04 Độ dốc địa hình", "0,101", "10,1%" });
                f.dgvWeights.Rows.Add(new object[] { "TC05 Loại sử dụng đất", "0,143", "14,3%" });
                f.dgvWeights.Rows.Add(new object[] { "TC06 Khoảng cách đến trạm hiện có", "0,137", "13,7%" });
                f.txtLamda.Text = "8,615";
                f.txtCI.Text = "0,523";
                f.txtCR.Text = "0,422";
                f.lblConclusion.Text = "CR = 0,422 ≥ 0,10 → KHÔNG nhất quán: chặn Áp dụng, cần điều chỉnh.";
                f.lblConclusion.ForeColor = Color.FromArgb(198, 40, 40);
                f.txtCR.BackColor = Color.MistyRose;
                f.lblConflict.Text = "Cặp mâu thuẫn nhất (KK): Đường GT so với Sử dụng đất (a = 1/3, lệch ×5,5 so với tỷ số trọng số). Hãy xem lại cặp này.";
                f.lblConflict.Visible = true;
                f.btnApply.Enabled = false;
            }
            return f;
        }
    }
}
