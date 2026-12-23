# Bộ giao diện WinForms GIS cứu hộ lũ lụt – Kế hoạch thực hiện

> **For agentic workers:** REQUIRED SUB-SKILL: superpowers:executing-plans (chọn chạy tại chỗ). Các bước dùng checkbox `- [ ]`.

**Goal:** Dựng ~40 form WinForms (chỉ giao diện) phủ 17 use case / 40 đơn vị use case con của SRS, rồi sinh báo cáo `BaoCao_ThietKeGiaoDien.md` có ảnh chụp, ma trận UC × form.

**Architecture:** Một bộ sinh mã Python (`tools/uigen`) mô tả mỗi form bằng DSL gọn (container + control + metadata `covers`/`purpose`/`messages`) và phát ra 3 file C# cho mỗi form: `X.cs` (tạo một lần, của người dùng), `X.Designer.cs` (sinh lại được, mở được trong VS Designer), `X.Demo.cs` (dữ liệu mẫu + điều hướng giữa form). Cùng một nguồn spec sinh ra cả code, bảng đối chiếu phủ use case và báo cáo `.md`.

**Tech Stack:** C# WinForms .NET Framework 4.7.2, ArcGIS Engine 10.8 (Ax controls), MSBuild 2022, Python 3.12 (stdlib), PowerShell 5.1 (chụp ảnh).

**Spec:** `docs/superpowers/specs/2026-11-26-giao-dien-gis-design.md` · Nguồn: `SRS_GIS_v4.docx`

## Global Constraints
- WinForms, `TargetFrameworkVersion v4.7.2`, ArcGIS 10.8; csproj kiểu cũ → mọi file mới phải có `<Compile Include>` (bộ sinh tự vá giữa hai dòng đánh dấu `<!-- UIGEN:BEGIN/END -->`).
- Giao diện tiếng Việt có dấu; file `.cs` ghi UTF-8 **có BOM**. Font form: `Segoe UI, 9pt`.
- ACT-02 (UC11–UC17: menu Bài toán, Phân tích, Báo cáo) **ẩn** khi vai trò là Chuyên viên GIS (ACT-01).
- Giá trị mẫu lấy đúng SRS: CellSize `30`, `EPSG:3405`, lớp `RanhGioiNghienCuu`, `VungNgapLichSu`, `GiaoThong`, `ThuyHe`, `DanCu`, `CoSoHienCo`, `SuDungDat`, `VungCam`; bán kính phục vụ `2000`; diện tích tối thiểu `5000`; ngưỡng CR `0,10`; thang Saaty 1/9…9; 4 mức: Rất phù hợp / Phù hợp / Ít phù hợp / Không phù hợp; biến thiên ±10%, ±20%.
- Mọi nút xử lý để trống; chỉ có điều hướng giữa form (ghi trong `X.Demo.cs`). Logic duy nhất: gắn giấy phép ArcGIS và ô chuyển vai trò.
- Thư mục không phải git repo: bỏ bước commit.

## Review Focus
1. Máy không có giấy phép ArcGIS → hiện thông báo tiếng Việt rồi thoát, không văng exception thô.
2. Chữ có dấu hiển thị đúng ở mọi form (BOM, không vỡ mã).
3. Form không tràn màn hình 1366×768; co giãn cửa sổ không làm mất nút (Anchor/Dock đúng).
4. Chuyển vai trò ACT-01 ↔ ACT-02 ẩn/hiện đủ menu và nút, hai chiều.
5. Chạy lại bộ sinh không ghi đè `X.cs` đã sửa tay; mở tool window (Identify, Đo đạc, Vẽ, Tổng quan) hai lần không tạo bản sao.

---

### Task 1: Bộ sinh mã + giấy phép + kiểm tra phủ use case
**Files:**
- Create: `tools/uigen/dsl.py`, `emit.py`, `build.py`, `check_coverage.py`, `forms/__init__.py`, `forms/smoke.py`
- Create: `FloodProject/LicenseInitializer.cs`; Modify: `FloodProject/Program.cs`, `FloodProject/FloodProject.csproj` (thêm cặp `UIGEN` + tham chiếu `System.Windows.Forms.DataVisualization`)

**Interfaces:**
- Produces (`dsl.py`): `FormSpec(name, text, size, root, covers, purpose, group, messages=[], nav={}, accept=None, cancel=None, kind="form")`; container `Panel(name, dock, children, size=None)`, `Group(name, text, children)`, `Fields(name, rows, cols=2)`, `Row(label, ctrl, req=False, note="")`, `Flow(name, children)`, `Tabs(name, pages)`, `Split(name, orient, dist, a, b)`; leaf `Label, Text, Combo, Num, Check, Radio, Btn, Grid, ListV, Tree, ListBox, CheckList, Picture, Progress, Track, Rich, Chart, Ax`; strips `Menu, Tool, Status, Ctx`.
- Produces (`emit.py`): `emit_designer(spec) -> str`, `emit_code(spec) -> str`, `emit_demo(spec) -> str`.
- Produces (`build.py`): `python tools/uigen/build.py` ghi file vào `FloodProject/Forms/<group>/`, vá csproj, chạy kiểm tra phủ, in lỗi nếu thiếu; `X.cs` chỉ tạo khi chưa tồn tại.
- Produces (`LicenseInitializer.cs`): `public static class LicenseInitializer { public static bool TryInit(out string error); public static void Shutdown(); }`

- [ ] **Step 1: Viết `check_coverage.py` (test)** – đọc `SRS_GIS_v4.docx` bằng `zipfile`, trích tập kỳ vọng: 40 đơn vị UC (UC01.1…UC09.4 và 6 UC đơn UC07, UC10, UC12, UC14, UC16, UC17) + NT-01…NT-29 + RQ-01…RQ-13; so với hợp `covers` của mọi `FormSpec`; thoát mã 1 và liệt kê mục thiếu.
- [ ] **Step 2: Chạy, thấy FAIL** – `python tools/uigen/check_coverage.py` → "thiếu 40 UC, 42 chức năng".
- [ ] **Step 3: Cài `dsl.py` + `emit.py` + `build.py`** – emit đúng khuôn Designer (khai báo field, `new`, thuộc tính, `SuspendLayout/ResumeLayout`, `ISupportInitialize` cho Grid/Num/Track/Picture/Split/Ax/Chart, `Controls.Add` theo thứ tự z-order: Fill thêm trước, container ngoài cùng thêm sau); `Fields` phát `TableLayoutPanel` 2 cột (nhãn AutoSize, ô Fill); font `Segoe UI, 9pt`; `AutoScaleMode.Font`.
- [ ] **Step 4: `forms/smoke.py`** – một form thử (`FrmThu`) có đủ loại control; `build.py` sinh, `MSBuild` build sạch.
- [ ] **Step 5: `LicenseInitializer.TryInit`** – `RuntimeManager.Bind(ProductCode.EngineOrDesktop)`, rồi `AoInitialize` thử lần lượt Engine/Basic/Standard/Advanced + Spatial Analyst; `Program.Main` gọi, lỗi thì `MessageBox` tiếng Việt và thoát. Chạy `FloodProject.exe` mở được `FrmThu` → PASS; xóa `smoke.py`/`FrmThu`.
- [ ] **Step 6: Xác minh** – `MSBuild FloodProject.sln` exit 0; `check_coverage.py` vẫn FAIL (chưa có form thật) và báo đúng số lượng.

### Task 2: Cửa sổ chính, vai trò, khởi động, tổng quan (UC01, UC02)
**Files:** Rename `Form1.*` → `FrmMain.*` (giữ `FrmMain.resx` cho OcxState của TOC/Map); Create `forms/shell.py` (sinh `FrmMain.Designer.cs`, `FrmKhoiDong`, `FrmBanDoTongQuan`), `FloodProject/Forms/Shell/FormHub.cs`.
**Interfaces:**
- Produces: `FormHub.ShowTool<T>(Form owner) where T : Form` (mở/đưa lên một bản duy nhất cho tool window); `FormHub.ShowDialogOf<T>(Form owner)`; `FrmMain.SetRole(Role role)` với `enum Role { ChuyenVienGIS, CanBoQuanLy }`; `FrmMain.OpenToolbarOf(...)` không cần.
- Menu: Tệp (Mới, Mở, Lưu, Lưu thành, Thoát) | Bản đồ (Phóng to, Thu nhỏ, Pan, Toàn cảnh, Phóng tới lớp, Quay lại, Tiến tới, Bản đồ tổng quan) | Dữ liệu (Thêm dữ liệu → Vector/Raster) | Truy vấn (Theo thuộc tính, Theo vị trí, Kết hợp, Thống kê, Chọn theo hình vẽ) | Biên tập (Bắt đầu, Lưu, Kết thúc, Hủy, Undo, Redo, Phép toán hình học) | **Bài toán** (Quản lý tiêu chí, Môi trường phân tích, Mở/Lưu kịch bản, Xác định trọng số) | **Phân tích** (Xây dựng bản đồ thích nghi, Lựa chọn phương án, So sánh kịch bản, Phân tích độ nhạy) | **Báo cáo** (Xuất báo cáo quyết định) | Trợ giúp.
- StatusStrip: tọa độ X/Y, đơn vị bản đồ, ô tỷ lệ `1:` (`ToolStripTextBox`), vai trò (`ToolStripDropDownButton`).

- [ ] **Step 1:** thêm `covers` UC01.1–.3, UC02.1–.3, NT-01…05 vào spec; `check_coverage.py` giảm số thiếu tương ứng (FAIL còn lại).
- [ ] **Step 2:** sinh `FrmMain.Designer.cs` (Ax TOC + Map + PageLayout trong `TabControl` Bản đồ / Trang in; `ToolStrip` điều hướng + `ToolStrip` Biên tập + `ToolStrip` Chọn theo hình vẽ; `ContextMenuStrip` của TOC: Bật/tắt, Đổi tên, Xóa, Tỷ lệ hiển thị, Phóng tới lớp, Ký hiệu, Nhãn, Mở bảng thuộc tính, Thuộc tính).
- [ ] **Step 3:** `FrmMain.cs` + `FrmMain.Demo.cs`: nối menu → form qua `FormHub`, `SetRole` ẩn/hiện `mnuBaiToan`, `mnuPhanTich`, `mnuBaoCao` và `Visible` các nút liên quan; mặc định `CanBoQuanLy`.
- [ ] **Step 4:** build; chạy app; kiểm tra bằng tay cửa sổ chính mở được, đổi vai trò ẩn đủ ba menu và hiện lại.

### Task 3: Nhóm lớp & hiển thị (UC03, UC04)
**Files:** Create `forms/uc03_04.py` → `FrmThemDuLieu, FrmCanhBaoCRS, FrmDoiTenLop, FrmTyLeHienThi, FrmThongTinLop, FrmKyHieuVector, FrmNhanLop, FrmKyHieuRaster`.
- [ ] **Step 1:** khai báo `covers` (UC03.1–.3, UC04.1–.3, NT-06…12) → check_coverage giảm tương ứng.
- [ ] **Step 2:** mỗi form có đủ control theo bảng "dữ liệu đầu vào" (Kiểu ký hiệu radio; Trường ký hiệu combobox; Số lớp 2–10; Trường nhãn; Phông/cỡ 6–72/màu; Độ trong suốt 0–100; Tỷ lệ tối thiểu/tối đa; Tên lớp; Nguồn dữ liệu) và `messages` lấy nguyên văn từ luồng thay thế.
- [ ] **Step 3:** `python tools/uigen/build.py` + MSBuild exit 0; mở từng form từ menu/TOC.

### Task 4: Thuộc tính, truy vấn, xuất bảng (UC05, UC06, UC07)
**Files:** Create `forms/uc05_07.py` → `FrmBangThuocTinh, FrmThemTruong, FrmTinhHinhHoc, FrmSuaThuocTinh, FrmTruyVanThuocTinh, FrmTruyVanKhongGian, FrmThongKe, FrmKetQuaTruyVan, FrmXuatBang, FrmKetQuaXuat`.
**Interfaces:** `FrmTruyVanKhongGian(bool ketHop)`; `FrmKetQuaXuat(IEnumerable<string> files)`; `FrmXuatBang` được `FrmBangThuocTinh`, `FrmKetQuaTruyVan`, `FrmLuaChonPhuongAn` mở (nav).
- [ ] **Step 1:** `covers` (UC05.1–.3, UC06.1–.3, UC07, NT-13…19, NT-27, NT-28); check_coverage giảm.
- [ ] **Step 2:** `FrmBangThuocTinh`: toolbar, DataGridView 3 cột mẫu + phân trang (Trước/Sau/Trang/Cỡ trang 1000), CheckBox "Chỉ hiện bản ghi đang chọn", StatusStrip "x/N bản ghi · y đã chọn"; `FrmTruyVanThuocTinh`: lớp, trường, toán tử, "Lấy giá trị duy nhất", ô biểu thức, chế độ chọn 4 giá trị, Kiểm tra/Áp dụng/Xóa/Xuất kết quả.
- [ ] **Step 3:** build + mở các form; `FrmTruyVanKhongGian` hai chế độ khác nhau về nhóm biểu thức thuộc tính.

### Task 5: Khảo sát, biên tập, trang in (UC08, UC09, UC10)
**Files:** Create `forms/uc08_10.py` → `FrmIdentify, FrmVeDoHoa, FrmDoDac, FrmBatDauBienTap, FrmPhepToanHinhHoc, FrmThietLapTrangIn, FrmXuatBanDo`.
- [ ] **Step 1:** `covers` (UC08.1–.3, UC09.1–.4, UC10, NT-20…26, NT-29).
- [ ] **Step 2:** Identify/Vẽ/Đo là tool window không modal qua `FormHub.ShowTool`; phép toán hình học có nhóm tham số đổi theo phép toán (Buffer: khoảng cách; Cut: đường cắt); xuất bản đồ: PNG/JPG/PDF + DPI 72–600.
- [ ] **Step 3:** build + kiểm tra mở hai lần tool window chỉ có một bản.

### Task 6: Thiết lập bài toán & AHP (UC11, UC12)
**Files:** Create `forms/uc11_12.py` → `FrmQuanLyTieuChi, FrmTieuChi, FrmMoiTruongPhanTich, FrmLuuKichBan, FrmMoKichBan, FrmTrongSoAHP`.
- [ ] **Step 1:** `covers` (UC11.1–.3, UC12, RQ-01, RQ-02, RQ-07).
- [ ] **Step 2:** `FrmTrongSoAHP`: ma trận 6×6 mẫu (ô tam giác trên là ComboBox thang Saaty, đường chéo = 1, tam giác dưới chỉ đọc 1/aij), tab "Nhập trọng số trực tiếp", khối kết quả (wi, λmax, CI, RI, CR; nhãn màu xanh/đỏ), nhãn cặp mâu thuẫn nhất (KK), nút Tính/Áp dụng (vô hiệu khi CR ≥ 0,10)/Đặt lại.
- [ ] **Step 3:** `FrmTieuChi`: Loại (Ràng buộc/Nhân tố), Chiều tác động (Lợi/Hại), Phương pháp, bảng ngưỡng (Từ, Đến, Điểm 1–5); `FrmMoiTruongPhanTich` mặc định Extent `RanhGioiNghienCuu`, 30, `EPSG:3405`.
- [ ] **Step 4:** build + mở form.

### Task 7: Bản đồ thích nghi & xếp hạng (UC13, UC14)
**Files:** Create `forms/uc13_14.py` → `FrmBanDoThichNghi` (+ UserControl `UcTaoLopTieuChi, UcChuanHoa, UcRangBuoc, UcChongXep`), `FrmLuaChonPhuongAn`.
- [ ] **Step 1:** `covers` (UC13.1–.4, UC14, RQ-03…06, RQ-08…10).
- [ ] **Step 2:** bốn UserControl trong `TabControl` có thanh bước; `UcChongXep` có bảng ngưỡng 4 mức, bảng diện tích/% và `Chart` cột; `FrmLuaChonPhuongAn`: nhóm tham số (radio Mức/Ngưỡng S + số, diện tích tối thiểu 5000, số phương án 5, bán kính 2000), lưới xếp hạng 5 dòng mẫu, panel chi tiết, nút `Xác định phạm vi phục vụ` (→ `FrmPhamViPhucVu`), `Xuất bảng xếp hạng` (→ `FrmXuatBang`).
- [ ] **Step 3:** build + mở form.

### Task 8: So sánh, phạm vi phục vụ, báo cáo (UC15, UC16, UC17)
**Files:** Create `forms/uc15_17.py` → `FrmSoSanhKichBan, FrmPhamViPhucVu, FrmXuatBaoCao`.
- [ ] **Step 1:** `covers` (UC15.1–.2, UC16, UC17, RQ-11…13) → `check_coverage.py` **PASS** (mọi UC và 42 chức năng được phủ).
- [ ] **Step 2:** `FrmSoSanhKichBan` 2 tab (CheckedListBox kịch bản có cột trạng thái; combobox tiêu chí chính; CheckedListBox -20/-10/+10/+20%; lưới kết quả + nhãn kết luận); `FrmXuatBaoCao`: CheckedListBox thành phần (8 mục mặc định chọn hết) kèm cột trạng thái "Sẵn sàng/Thiếu", combobox phương án, thư mục lưu.
- [ ] **Step 3:** build + mở form.

### Task 9: Chụp ảnh, kiểm thử tổng, báo cáo
**Files:** Create `tools/shots/shots.ps1`, `tools/uigen/report.py`; Output `BaoCao_ThietKeGiaoDien.md`, `docs/screenshots/*.png`.
- [ ] **Step 1 (test):** `shots.ps1 -SmokeOnly` nạp `FloodProject.exe`, tạo từng form trong danh sách `build.py --list`, `Show()`, đợi, `Close()`; thất bại nếu có form ném exception.
- [ ] **Step 2:** chạy → PASS cho đủ form; `shots.ps1` chụp `CopyFromScreen` từng form → `docs/screenshots/<Form>.png` (FrmMain chụp ở cả hai vai trò).
- [ ] **Step 3:** `report.py` sinh `BaoCao_ThietKeGiaoDien.md`: mục 3.4.1 Nguyên tắc chung (font, màu, bố cục, vai trò, phần bổ sung), 3.4.2 Cửa sổ chính, 3.4.3… từng nhóm UC (mỗi form: use case & chức năng, mục đích, ảnh, bảng control, nút & sự kiện, thông báo lỗi), ma trận UC × form, đối chiếu 42 NT/RQ, phần dữ liệu mẫu & phạm vi chưa làm.
- [ ] **Step 4 (xác minh cuối):** `check_coverage.py` PASS; `MSBuild` exit 0 không cảnh báo mới; mở từng ảnh chụp xem có form trống/vỡ chữ; đọc lại báo cáo đối chiếu SRS; kiểm tra Review Focus 1–5 bằng tay.
