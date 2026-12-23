using System;
using System.Drawing;
using System.Windows.Forms;
using FloodProject.Forms;

namespace FloodProject.Forms
{
    // Dữ liệu mẫu + điều hướng giữa các form: CHỈ để minh họa giao diện. Xóa tệp này khi cài đặt chức năng thật.
    partial class FrmCriteriaManager
    {
        partial void DemoInit()
        {
            this.dgvCriteria.Rows.Add(new object[] { "TC01", "Khoảng cách đến đường giao thông", "GiaoThong", "Nhân tố", "Hại (càng gần càng tốt)", "Phân loại lại (Reclassify)" });
            this.dgvCriteria.Rows.Add(new object[] { "TC02", "Khoảng cách đến biên vùng ngập lịch sử", "VungNgapLichSu", "Nhân tố", "Hại (càng gần càng tốt)", "Phân loại lại (Reclassify)" });
            this.dgvCriteria.Rows.Add(new object[] { "TC03", "Khoảng cách đến khu dân cư", "DanCu", "Nhân tố", "Hại (càng gần càng tốt)", "Min–Max" });
            this.dgvCriteria.Rows.Add(new object[] { "TC04", "Độ dốc địa hình", "DEM_30m", "Nhân tố", "Hại (càng thoải càng tốt)", "Phân loại lại (Reclassify)" });
            this.dgvCriteria.Rows.Add(new object[] { "TC05", "Loại sử dụng đất", "SuDungDat", "Nhân tố", "Lợi", "Phân loại lại (Reclassify)" });
            this.dgvCriteria.Rows.Add(new object[] { "TC06", "Khoảng cách đến trạm hiện có", "CoSoHienCo", "Nhân tố", "Lợi (càng xa càng bổ sung)", "Min–Max" });
            this.dgvCriteria.Rows.Add(new object[] { "RB01", "Loại trừ vùng ngập lịch sử", "VungNgapLichSu", "Ràng buộc", "—", "Nhị phân 0/1" });
            this.dgvCriteria.Rows.Add(new object[] { "RB02", "Loại trừ hành lang sông < 100 m", "ThuyHe", "Ràng buộc", "—", "Nhị phân 0/1" });
            this.dgvCriteria.Rows.Add(new object[] { "RB03", "Loại trừ độ dốc > 15°", "DEM_30m", "Ràng buộc", "—", "Nhị phân 0/1" });
            this.dgvCriteria.Rows.Add(new object[] { "RB04", "Loại trừ vùng cấm", "VungCam", "Ràng buộc", "—", "Nhị phân 0/1" });
            this.tbAdd.Click += (s, e) => FormHub.ShowDialogForm(FrmCriterion.Create(false), this);
            this.tbEdit.Click += (s, e) => FormHub.ShowDialogForm(FrmCriterion.Create(true), this);
            this.tbDelete.Click += (s, e) => MessageBox.Show(this, "Xóa tiêu chí 'TC03' và trọng số liên quan? Cần tính lại trọng số sau khi xóa.", "Xóa tiêu chí", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            this.tbEnvironment.Click += (s, e) => FormHub.ShowDialogOf<FrmAnalysisEnvironment>(this);
            this.tbWeights.Click += (s, e) => FormHub.ShowDialogOf<FrmAhpWeights>(this);
            this.tbOpenScenario.Click += (s, e) => FormHub.ShowDialogOf<FrmOpenScenario>(this);
            this.tbSaveScenario.Click += (s, e) => FormHub.ShowDialogOf<FrmSaveScenario>(this);
            this.tbAdd.Image = AppIcons.Get("GenericAddGreen");
            this.tbEdit.Image = AppIcons.Get("GenericProperties");
            this.tbDelete.Image = AppIcons.Get("GenericDeleteRed");
            this.tbEnvironment.Image = AppIcons.Get("GenericOptions");
            this.tbWeights.Image = AppIcons.Get("GenericCalculator");
            this.tbOpenScenario.Image = AppIcons.Get("GenericOpen");
            this.tbSaveScenario.Image = AppIcons.Get("GenericSave");
            this.dgvCriteria.Rows[2].Selected = true;
            this.dgvCriteria.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) this.tbEdit.PerformClick(); };
        }
    }
}
