# Thiết kế: Bộ giao diện WinForms cho ứng dụng GIS chọn vị trí trạm cứu hộ lũ lụt

Ngày: 2026-11-26 · Trạng thái: **đã được người dùng duyệt** · Nguồn yêu cầu: `SRS_GIS_v4.docx`

## 1. Ý định và lý do
SRS có 17 use case (42 chức năng NT-xx / RQ-xx) nhưng mục 3.4 "Thiết kế giao diện" còn trống.
Cần dựng **toàn bộ giao diện** (chưa cài đặt chức năng) phủ hết use case, kể cả use case con
UC01.1 … UC09.4 và các mục bổ sung (KK), rồi viết **báo cáo thiết kế giao diện dạng `.md`**
để dán vào mục 3.4 của SRS.

## 2. Mục tiêu / Không mục tiêu / Phản mục tiêu
**Mục tiêu**
- Mỗi use case và use case con có ít nhất một form hoặc vùng giao diện tương ứng, mở được từ menu.
- Mỗi trường "Dữ liệu đầu vào" trong SRS có control tương ứng trên form.
- Báo cáo `.md` mô tả từng form, có ma trận UC × form và đối chiếu đủ 42 NT/RQ.

**Không mục tiêu**
- Không cài đặt xử lý GIS/phân tích (AHP, Map Algebra, truy vấn, biên tập, xuất tệp …).
- Không thiết kế dữ liệu (Chương 2 SRS chưa có) và không viết kiểm thử.

**Phản mục tiêu**
- Giao diện "đẹp" nhưng thiếu một use case/sub-use case nào.
- Form không mở được trong Visual Studio Designer.

## 3. Ràng buộc
- Dự án có sẵn: `FloodProject` (WinForms, .NET Framework 4.7.2, ArcGIS Engine 10.8, csproj kiểu cũ liệt kê `Compile Include` từng file).
- Máy có ArcGIS Desktop 10.8, Developer Kit, VS 2022 (MSBuild). Baseline build sạch.
- Ngôn ngữ giao diện: tiếng Việt, đúng thuật ngữ SRS (Tệp, Bài toán, Phân tích, Báo cáo …).
- SRS: chức năng ACT-02 (UC11–UC17) **không hiển thị** với ACT-01.

## 4. Các hướng đã cân nhắc
| Hướng | Đánh đổi | Kết luận |
|---|---|---|
| **A. WinForms chuẩn Designer trong `FloodProject`** | Khớp dự án + Ax controls; mở được bằng Designer; chụp ảnh từ app thật | **Được chọn** |
| B. WPF | Phải dựng lại nền, không dùng được Ax controls | Loại |
| C. Mockup web / Figma | Không chạy cùng dự án, lệch công nghệ, tốn công chuyển đổi | Loại |

## 5. Quyết định (người dùng duyệt)
- **Cửa sổ chính** `FrmMain` (cải tạo `Form1`): menu Tệp | Bản đồ | Dữ liệu | Truy vấn | Biên tập | Bài toán | Phân tích | Báo cáo | Trợ giúp; thanh công cụ; TOC + menu chuột phải; tab Bản đồ / Trang in; thanh Biên tập; StatusStrip (tọa độ, đơn vị, ô tỷ lệ 1:n, vai trò).
- **Khoảng 40 form + 4 UserControl**, ánh xạ UC → form như bảng sau:

| UC | Form / giao diện |
|---|---|
| 01 | `FrmMain` (menu Tệp), `FrmKhoiDong` (giấy phép – bổ sung) |
| 02 | Thanh công cụ + StatusStrip trong `FrmMain`, `FrmBanDoTongQuan` (KK) |
| 03 | `FrmThemDuLieu`, `FrmCanhBaoCRS`, `FrmDoiTenLop`, `FrmTyLeHienThi`, `FrmThongTinLop` |
| 04 | `FrmKyHieuVector`, `FrmNhanLop`, `FrmKyHieuRaster` |
| 05 | `FrmBangThuocTinh`, `FrmThemTruong`, `FrmTinhHinhHoc`, `FrmSuaThuocTinh` |
| 06 | `FrmTruyVanThuocTinh`, `FrmTruyVanKhongGian` (chế độ Vị trí / Kết hợp), `FrmThongKe`, `FrmKetQuaTruyVan` (bổ sung) |
| 07 | `FrmXuatBang`, `FrmKetQuaXuat` (bổ sung) |
| 08 | `FrmIdentify`, `FrmVeDoHoa`, `FrmDoDac` |
| 09 | Thanh Biên tập trong `FrmMain`, `FrmBatDauBienTap`, `FrmPhepToanHinhHoc`; dùng lại `FrmSuaThuocTinh` |
| 10 | Tab Trang in, `FrmThietLapTrangIn`, `FrmXuatBanDo` |
| 11 | `FrmQuanLyTieuChi`, `FrmTieuChi`, `FrmMoiTruongPhanTich`, `FrmLuuKichBan`, `FrmMoKichBan` |
| 12 | `FrmTrongSoAHP` |
| 13 | `FrmBanDoThichNghi` (4 tab = 4 UserControl: tạo lớp / chuẩn hóa / ràng buộc / chồng xếp) |
| 14 | `FrmLuaChonPhuongAn` |
| 15 | `FrmSoSanhKichBan` (2 tab: so sánh / độ nhạy) |
| 16 | `FrmPhamViPhucVu` |
| 17 | `FrmXuatBaoCao` |

- **Hành vi**: menu/nút mở đúng form; nút xử lý chưa làm gì; bảng/combobox có **dữ liệu mẫu** (ghi rõ trong báo cáo).
- **Logic tối thiểu duy nhất**: (1) gắn giấy phép ArcGIS trong `Program.cs` để Ax controls nạp được; (2) ô chuyển vai trò trên StatusStrip ẩn/hiện menu Bài toán / Phân tích / Báo cáo.
- **Phần bổ sung ngoài SRS** (đánh dấu trong báo cáo): `FrmKhoiDong`, `FrmKetQuaTruyVan`, `FrmKetQuaXuat`, ô chuyển vai trò.
- **Báo cáo**: `BaoCao_ThietKeGiaoDien.md` ở thư mục gốc; đánh số 3.4.x, Hình 3.x; mỗi form có UC/chức năng phủ, mục đích, bảng control (từ "dữ liệu đầu vào"), nút & sự kiện, thông báo lỗi tiếng Việt theo luồng thay thế, ảnh chụp từ ứng dụng (`docs/screenshots/`); cuối báo cáo có ma trận UC × form và bảng đối chiếu 42 NT/RQ.
- **Kiểm tra**: build bằng MSBuild, chạy app, mở từng form để chụp ảnh, đối chiếu tự động danh sách UC/sub-UC với form đã dựng.

## 6. Để người xây dựng quyết định
Bố cục chi tiết từng form, kích thước, tên control, nội dung dữ liệu mẫu, cách sinh file Designer
(viết tay hay bằng script), cách chụp ảnh (DrawToBitmap hoặc CopyFromScreen).
