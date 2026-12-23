using System;
using System.Drawing;
using System.Windows.Forms;
using FloodProject.Forms;

namespace FloodProject.Forms
{
    // Dữ liệu mẫu + điều hướng giữa các form: CHỈ để minh họa giao diện. Xóa tệp này khi cài đặt chức năng thật.
    partial class FrmAttributeTable
    {
        partial void DemoInit()
        {
            this.dgvTable.Rows.Add(new object[] { 1, "X001", "Hồng Hà", "Đất ở", 412, 128.4, 1.2 });
            this.dgvTable.Rows.Add(new object[] { 2, "X002", "Thượng Cát", "Đất nông nghiệp", 288, 305.12, 0.8 });
            this.dgvTable.Rows.Add(new object[] { 3, "X003", "Liên Mạc", "Đất ở", 97, 88.76, 2.1 });
            this.dgvTable.Rows.Add(new object[] { 4, "X004", "Cổ Nhuế", "Đất ở", 530, 142.9, 1.5 });
            this.dgvTable.Rows.Add(new object[] { 5, "X005", "Phúc Thọ", "Đất rừng", 61, 410.55, 0.3 });
            this.dgvTable.Rows.Add(new object[] { 6, "X006", "Tam Hiệp", "Đất nông nghiệp", 175, 260.04, 1.9 });
            this.dgvTable.Rows.Add(new object[] { 7, "X007", "Vạn Phúc", "Mặt nước", 20, 75.3, 3.4 });
            this.dgvTable.Rows.Add(new object[] { 8, "X008", "Sơn Đồng", "Đất ở", 344, 119.67, 0.9 });
            this.tbAddField.Click += (s, e) => FormHub.ShowDialogOf<FrmAddField>(this);
            this.tbCalcGeometry.Click += (s, e) => FormHub.ShowDialogOf<FrmCalculateGeometry>(this);
            this.tbExport.Click += (s, e) => FormHub.ShowDialogOf<FrmExportTable>(this);
            this.tbEditForm.Click += (s, e) => FormHub.ShowDialogForm(FrmEditAttributes.Create(false), this);
            this.tbDeleteField.Click += (s, e) => MessageBox.Show(this, "Xóa trường 'DoSauTB_m' khỏi lớp DanCu? Thao tác không thể hoàn tác.", "Xóa trường", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            this.tbSelectAll.Image = AppIcons.Get("SelectionSelectAll");
            this.tbClearSelection.Image = AppIcons.Get("SelectionClearSelected");
            this.tbZoomIn.Image = AppIcons.Get("SelectionZoomToSelected");
            this.tbAddField.Image = AppIcons.Get("GenericAddGreen");
            this.tbDeleteField.Image = AppIcons.Get("GenericDeleteRed");
            this.tbCalcGeometry.Image = AppIcons.Get("GenericCalculator");
            this.tbEditForm.Image = AppIcons.Get("AttributesWindow");
            this.tbSave.Image = AppIcons.Get("EditingSaveEdits");
            this.tbCancel.Image = AppIcons.Get("EditUndo");
            this.tbExport.Image = AppIcons.Get("ExcelXLSFile");
            this.dgvTable.Rows[0].Selected = true;
            this.dgvTable.Rows[1].Selected = true;
            this.dgvTable.Rows[2].Cells["dgvTable_Households"].Style.BackColor = Color.MistyRose;   // minh họa ô sai miền giá trị (UC05.3 – 1a)
            this.dgvTable.Rows[2].Cells["dgvTable_Households"].ErrorText = "Số hộ phải là số nguyên từ 0 đến 100000";
            this.dgvTable.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) this.tbEditForm.PerformClick(); };
        }
    }
}
