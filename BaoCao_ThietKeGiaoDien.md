# 3.4. THIẾT KẾ GIAO DIỆN

> Báo cáo thiết kế giao diện của **Hệ thống GIS hỗ trợ lựa chọn vị trí trạm cứu hộ lũ lụt** (SRS_GIS_v4). Nội dung đánh số 3.4.x và Hình 3.x để có thể đưa thẳng vào mục 3.4 của SRS.  
> Bản này mô tả **39 form + 4 UserControl WinForms** đã dựng trong dự án `FloodProject`, phủ **17/17 use case, 34/34 use case con và 42/42 chức năng** (NT-01…NT-29, RQ-01…RQ-13). Giao diện đã dựng đầy đủ nhưng **chưa cài đặt chức năng xử lý** – các nút chưa thực hiện nghiệp vụ; dữ liệu trong bảng là dữ liệu mẫu.

## 3.4.1. Nguyên tắc thiết kế chung

### a) Nền tảng và cấu trúc mã

| Hạng mục | Quyết định |
|---|---|
| Công nghệ | Windows Forms, .NET Framework 4.7.2, ArcObjects SDK / ArcGIS Engine 10.8 (`AxMapControl`, `AxTOCControl`, `AxPageLayoutControl`). Dự án build **x86** vì ArcGIS Desktop 10.8 là 32-bit. |
| Giấy phép (NT-01) | `LicenseInitializer.TryInit` gắn ArcGIS + Spatial Analyst trước khi tạo Ax control; `FrmKhoiDong` báo tiến trình / lỗi (nút Thử lại, Thoát). |
| Tổ chức mã | Mỗi form gồm `X.cs` (của người dùng, tạo một lần), `X.Designer.cs` (sinh, mở được bằng Visual Studio Designer) và `X.Demo.cs` (dữ liệu mẫu + điều hướng giữa form; xóa tệp này khi cài đặt chức năng thật). |
| Điều hướng | `FormHub.ShowDialogOf<T>` (modal), `ShowTool<T>` (cửa sổ công cụ, chỉ một bản), `ShowWindow<T>`, `ShowForm`. |
| Bộ sinh | `tools/uigen` (Python): mô tả form bằng DSL gọn, sinh mã C#, kiểm tra phủ use case với SRS và sinh báo cáo này. `tools/shots` (PowerShell): mở từng form để kiểm thử khói và chụp ảnh. |

### b) Quy ước hiển thị

| Quy ước | Ý nghĩa |
|---|---|
| Font | Segoe UI 9 pt cho mọi form; `AutoScaleMode.Font` để co giãn theo DPI. |
| Bố cục hộp thoại | Nhãn bên trái – ô nhập bên phải (TableLayoutPanel), nhóm bằng GroupBox; **nút chính ở góc phải dưới**, nút phụ ở góc trái dưới; có `AcceptButton` (Enter) và `CancelButton` (Esc). |
| Dấu `*` cạnh nhãn | Trường bắt buộc (theo cột "Bắt buộc" của bảng Dữ liệu đầu vào trong SRS). |
| Ô nền xám | Chỉ đọc / tự tính (ví dụ nửa dưới ma trận AHP, thông tin lớp). |
| Ô nền hồng nhạt, chữ đỏ | Giá trị không hợp lệ, kèm thông báo lỗi tại ô (UC05.3, UC11.1 …). |
| Chữ xanh lục / cam / đỏ | Thành công / cảnh báo / lỗi (CR < 0,10, cảnh báo CRS, lỗi giấy phép). |
| Hậu tố (KK) | Chức năng khuyến khích, bổ sung của nhóm (NT-05, NT-19, NT-29, RQ-11, RQ-12). |
| Thông báo lỗi | Tiếng Việt, lấy nguyên văn từ "Luồng sự kiện thay thế" của đặc tả use case; liệt kê ở mục "Thông báo và luồng thay thế" của từng form. |

### c) Kiểu form

| Kiểu | Mô tả | Số lượng | Form |
|---|---|---|---|
| main | Cửa sổ chính của ứng dụng | 1 | FrmMain |
| dialog | Hộp thoại modal (ShowDialog) | 24 | FrmKhoiDong, FrmThemDuLieu, FrmCanhBaoCRS, FrmDoiTenLop, FrmTyLeHienThi, FrmThongTinLop, FrmKyHieuVector, FrmNhanLop, FrmKyHieuRaster, FrmThemTruong, FrmTinhHinhHoc, FrmSuaThuocTinh, FrmXuatBang, FrmKetQuaXuat, FrmBatDauBienTap, FrmPhepToanHinhHoc, FrmThietLapTrangIn, FrmXuatBanDo, FrmTieuChi, FrmMoiTruongPhanTich, FrmLuuKichBan, FrmMoKichBan, FrmPhamViPhucVu, FrmXuatBaoCao |
| tool | Cửa sổ công cụ không modal – chỉ mở một bản | 8 | FrmBanDoTongQuan, FrmTruyVanThuocTinh, FrmTruyVanKhongGian, FrmThongKe, FrmIdentify, FrmVeDoHoa, FrmDoDac, FrmLuaChonPhuongAn |
| window | Cửa sổ không modal | 6 | FrmBangThuocTinh, FrmKetQuaTruyVan, FrmQuanLyTieuChi, FrmTrongSoAHP, FrmBanDoThichNghi, FrmSoSanhKichBan |
| usercontrol | UserControl (một tab của FrmBanDoThichNghi) | 4 | UcTaoLopTieuChi, UcChuanHoa, UcRangBuoc, UcChongXep |

### d) Phân quyền theo tác nhân

Cán bộ quản lý (ACT-02) kế thừa toàn bộ use case của Chuyên viên GIS (ACT-01). UC11 – UC17 chỉ hiện với ACT-02: ba menu **Bài toán**, **Phân tích**, **Báo cáo** được ẩn khi vai trò là ACT-01 (chi tiết ở 3.4.2).

### e) Phần bổ sung ngoài SRS (đã đánh dấu)

| Thành phần | Lý do |
|---|---|
| `FrmKhoiDong` | SRS giao NT-01 cho hệ thống tự thực hiện nhưng cần màn hình thể hiện trạng thái và lỗi giấy phép. |
| `FrmKetQuaTruyVan` | UC06 bước 4b "Xuất kết quả" cần một bảng kết quả truy vấn làm điểm xuất phát cho UC07. |
| `FrmKetQuaXuat` | UC07 bước 3, UC10 bước 4, UC17 bước 4 đều có "thông báo xuất thành công / liệt kê tệp đã tạo". |
| Ô chuyển vai trò (`sdVaiTro`) | SRS không có đăng nhập nhưng UC11 – UC17 yêu cầu ẩn với ACT-01; ô này chỉ để minh họa hai giao diện. |
| `ToolStrip` thay `AxToolbarControl` | Nút có icon (lấy từ thư mục `Icons` của ArcGIS Desktop, nhúng trong exe qua `AppIcons`), tooltip tiếng Việt và dễ đối chiếu với SRS: thanh điều hướng / biên tập chỉ hiện icon, các thanh còn lại hiện icon + chữ; vẫn giữ `AxMapControl`, `AxTOCControl`, `AxPageLayoutControl`. |


## 3.4.2. Cửa sổ chính (FrmMain)

**Mục đích.** Cửa sổ chính: menu Tệp/Bản đồ/Dữ liệu/Truy vấn/Công cụ/Biên tập/Bài toán/Phân tích/Báo cáo, thanh công cụ điều hướng và biên tập, TOC + menu chuột phải, vùng bản đồ / trang in, StatusStrip tọa độ - tỷ lệ - vai trò.

| Thuộc tính | Giá trị |
|---|---|
| Use case / chức năng phủ | UC01.1, UC01.2, UC01.3, UC02.1, UC02.2, NT-01, NT-02, NT-03, NT-04, UC10, NT-29, UC09.1, UC09.2, UC09.3, NT-23, NT-24, NT-25 |
| Kích thước thiết kế | 1280 × 700 px (vùng làm việc) |
| Mã nguồn | `FloodProject/FrmMain.cs` (viết tay), `FrmMain.Designer.cs`, `FrmMain.Demo.cs` (sinh), `FrmMain.resx` (trạng thái Ax control) |
| Control chính | `menuMain`, `toolNav`, `toolEdit`, `statusMain`, `splitMain` (TOC \| tab Bản đồ / Trang in), `axTOCControl1`, `axMapControl1`, `axPageLayoutControl1`, `ctxToc` |

<p align="center"><img src="docs/screenshots/FrmMain_CanBoQuanLy.png" width="900" alt="Cửa sổ chính – vai trò Cán bộ quản lý (ACT-02)"></p>
<p align="center"><i>Hình 3.2. Cửa sổ chính – vai trò Cán bộ quản lý (ACT-02)</i></p>

<p align="center"><img src="docs/screenshots/FrmMain_ChuyenVienGIS.png" width="900" alt="Cửa sổ chính – vai trò Chuyên viên GIS (ACT-01): ẩn menu Bài toán / Phân tích / Báo cáo"></p>
<p align="center"><i>Hình 3.3. Cửa sổ chính – vai trò Chuyên viên GIS (ACT-01): ẩn menu Bài toán / Phân tích / Báo cáo</i></p>

<p align="center"><img src="docs/screenshots/FrmMain_TrangIn.png" width="900" alt="Cửa sổ chính – tab Trang in (UC10)"></p>
<p align="center"><i>Hình 3.4. Cửa sổ chính – tab Trang in (UC10)</i></p>

<p align="center"><img src="docs/screenshots/FrmMain_MenuTOC.png" width="900" alt="Menu chuột phải trên TOC (UC03, UC04, UC05)"></p>
<p align="center"><i>Hình 3.5. Menu chuột phải trên TOC (UC03, UC04, UC05)</i></p>

### Bố cục

| Vùng | Control | Nội dung |
|---|---|---|
| Menu | `menuMain` | Tệp · Bản đồ · Dữ liệu · Truy vấn · Công cụ · Biên tập · **Bài toán · Phân tích · Báo cáo (chỉ ACT-02)** · Trợ giúp |
| Thanh công cụ điều hướng | `toolNav` | Mới / Mở / Lưu · Phóng to / Thu nhỏ / Pan / Toàn cảnh / Phóng tới lớp / Trước / Sau · Identify / Đo đạc / Vẽ · Chọn ▾ · Thêm dữ liệu ▾ · Tổng quan (KK) |
| Thanh công cụ Biên tập | `toolEdit` | Bắt đầu / Lưu / Kết thúc / Hủy phiên · Hoàn tác / Làm lại · Lớp đích · Tạo điểm / đường / vùng · Chọn / Di chuyển / Sửa đỉnh / Xóa · Phép toán hình học |
| Bảng nội dung | `axTOCControl1` (`AxTOCControl`) | TOC; chuột phải hiện `ctxToc` (13 mục: bật/tắt, đổi tên, xóa, tỷ lệ, phóng tới lớp, ký hiệu, nhãn, bảng thuộc tính, thuộc tính) |
| Vùng bản đồ | `tabMain` › `tpBanDo` › `axMapControl1` (`AxMapControl`) | Bản đồ chính (NT-03, NT-20 …) |
| Trang in (KK) | `tabMain` › `tpTrangIn`: `toolLayout` + `axPageLayoutControl1` (`AxPageLayoutControl`) | Bố cục tiêu đề, chú giải, thước tỷ lệ, mũi tên Bắc, xuất bản đồ (UC10) |
| Thanh trạng thái | `statusMain` | Tọa độ con trỏ (`slToaDo`) · đơn vị bản đồ (`slDonVi`) · **ô tỷ lệ 1:n nhập được** (`txtTyLe`) · thông báo · hệ tọa độ · **ô chuyển vai trò** (`sdVaiTro`) |

### Menu và hành vi minh họa

| Mục menu | Tên control | Mở / hiển thị |
|---|---|---|
| Tệp | mnuTep | — |
| Tệp › Mới | mnuMoi | (hộp thoại thông báo / xác nhận chuẩn) |
| Tệp › Mở… | mnuMo | (hộp thoại chọn / lưu tệp .mxd chuẩn của Windows) |
| Tệp › Lưu | mnuLuu | (hộp thoại chọn / lưu tệp .mxd chuẩn của Windows) |
| Tệp › Lưu thành… | mnuLuuThanh | (hộp thoại chọn / lưu tệp .mxd chuẩn của Windows) |
| Tệp › Thoát | mnuThoat | (đóng cửa sổ) |
| Bản đồ | mnuBanDo | — |
| Bản đồ › Phóng to | mnuPhongTo | (thao tác trên bản đồ – chưa cài đặt) |
| Bản đồ › Thu nhỏ | mnuThuNho | (thao tác trên bản đồ – chưa cài đặt) |
| Bản đồ › Dịch chuyển (Pan) | mnuPan | (thao tác trên bản đồ – chưa cài đặt) |
| Bản đồ › Toàn cảnh | mnuToanCanh | (thao tác trên bản đồ – chưa cài đặt) |
| Bản đồ › Phóng tới lớp đang chọn | mnuPhongToiLop | (hộp thoại thông báo / xác nhận chuẩn) |
| Bản đồ › Phạm vi trước | mnuQuayLai | (thao tác trên bản đồ – chưa cài đặt) |
| Bản đồ › Phạm vi sau | mnuTienToi | (thao tác trên bản đồ – chưa cài đặt) |
| Bản đồ › Bản đồ tổng quan (KK) | mnuTongQuan | FrmBanDoTongQuan |
| Dữ liệu | mnuDuLieu | — |
| Dữ liệu › Thêm dữ liệu Vector… | mnuThemVector | FrmThemDuLieu |
| Dữ liệu › Thêm dữ liệu Raster… | mnuThemRaster | FrmThemDuLieu |
| Truy vấn | mnuTruyVan | — |
| Truy vấn › Theo thuộc tính… | mnuTVThuocTinh | FrmTruyVanThuocTinh |
| Truy vấn › Theo vị trí… | mnuTVViTri | FrmTruyVanKhongGian |
| Truy vấn › Kết hợp thuộc tính + vị trí… | mnuTVKetHop | FrmTruyVanKhongGian |
| Truy vấn › Thống kê… | mnuThongKe | FrmThongKe |
| Truy vấn › Chọn theo hình vẽ | mnuChonHinh | — |
| Truy vấn › Chọn theo hình vẽ › Theo điểm | mnuChonDiem | (thao tác trên bản đồ – chưa cài đặt) |
| Truy vấn › Chọn theo hình vẽ › Theo hình chữ nhật | mnuChonChuNhat | (thao tác trên bản đồ – chưa cài đặt) |
| Truy vấn › Chọn theo hình vẽ › Theo đa giác | mnuChonDaGiac | (thao tác trên bản đồ – chưa cài đặt) |
| Truy vấn › Bỏ chọn tất cả | mnuBoChon | (thao tác trên bản đồ – chưa cài đặt) |
| Công cụ | mnuCongCu | — |
| Công cụ › Xem thông tin đối tượng (Identify) | mnuIdentify | FrmIdentify |
| Công cụ › Vẽ đồ họa tạm thời… | mnuVeDoHoa | FrmVeDoHoa |
| Công cụ › Đo khoảng cách / diện tích… | mnuDoDac | FrmDoDac |
| Công cụ › Chế độ Bản đồ | mnuTabBanDo | (chuyển tab Bản đồ ↔ Trang in) |
| Công cụ › Chế độ Trang in (KK) | mnuTabTrangIn | (chuyển tab Bản đồ ↔ Trang in) |
| Biên tập | mnuBienTap | — |
| Biên tập › Bắt đầu biên tập… | mnuBatDauBT | FrmBatDauBienTap |
| Biên tập › Lưu biên tập | mnuLuuBT | (thao tác trên bản đồ – chưa cài đặt) |
| Biên tập › Kết thúc biên tập | mnuKetThucBT | (hộp thoại thông báo / xác nhận chuẩn) |
| Biên tập › Hủy phiên biên tập | mnuHuyBT | (hộp thoại thông báo / xác nhận chuẩn) |
| Biên tập › Hoàn tác (Undo) | mnuUndo | (thao tác trên bản đồ – chưa cài đặt) |
| Biên tập › Làm lại (Redo) | mnuRedo | (thao tác trên bản đồ – chưa cài đặt) |
| Biên tập › Phép toán hình học… | mnuPhepToan | FrmPhepToanHinhHoc |
| Bài toán | mnuBaiToan | — |
| Bài toán › Quản lý tiêu chí… | mnuQuanLyTieuChi | FrmQuanLyTieuChi |
| Bài toán › Môi trường phân tích… | mnuMoiTruong | FrmMoiTruongPhanTich |
| Bài toán › Mở kịch bản… | mnuMoKichBan | FrmMoKichBan |
| Bài toán › Lưu kịch bản… | mnuLuuKichBan | FrmLuuKichBan |
| Bài toán › Xác định trọng số (AHP)… | mnuTrongSo | FrmTrongSoAHP |
| Phân tích | mnuPhanTich | — |
| Phân tích › Xây dựng bản đồ thích nghi… | mnuThichNghi | FrmBanDoThichNghi |
| Phân tích › Lựa chọn phương án… | mnuLuaChonPA | FrmLuaChonPhuongAn |
| Phân tích › So sánh kịch bản (KK)… | mnuSoSanhKB | FrmSoSanhKichBan |
| Phân tích › Phân tích độ nhạy (KK)… | mnuDoNhay | FrmSoSanhKichBan |
| Báo cáo | mnuBaoCao | — |
| Báo cáo › Xuất báo cáo quyết định… | mnuXuatBaoCao | FrmXuatBaoCao |
| Trợ giúp | mnuTroGiup | — |
| Trợ giúp › Giới thiệu | mnuGioiThieu | (hộp thoại thông báo / xác nhận chuẩn) |

### Thanh công cụ

| Thanh | Nút | Tooltip | Mở / hiển thị |
|---|---|---|---|
| toolNav | Mới | Tạo bản đồ mới (Ctrl+N) | (hộp thoại thông báo / xác nhận chuẩn) |
| toolNav | Mở | Mở tài liệu bản đồ .mxd (Ctrl+O) | (hộp thoại chọn / lưu tệp .mxd chuẩn của Windows) |
| toolNav | Lưu | Lưu tài liệu bản đồ (Ctrl+S) | (hộp thoại chọn / lưu tệp .mxd chuẩn của Windows) |
| toolNav | Phóng to | Phóng to (nhấp hoặc kéo khung chữ nhật) | (công cụ thao tác trên bản đồ – chưa cài đặt) |
| toolNav | Thu nhỏ | Thu nhỏ | (công cụ thao tác trên bản đồ – chưa cài đặt) |
| toolNav | Pan | Dịch chuyển bản đồ | (công cụ thao tác trên bản đồ – chưa cài đặt) |
| toolNav | Toàn cảnh | Xem toàn bộ phạm vi (Full Extent) | (công cụ thao tác trên bản đồ – chưa cài đặt) |
| toolNav | Phóng tới lớp | Phóng tới lớp đang chọn trên TOC | (hộp thoại thông báo / xác nhận chuẩn) |
| toolNav | ◀ Trước | Quay lại phạm vi trước | (công cụ thao tác trên bản đồ – chưa cài đặt) |
| toolNav | Sau ▶ | Tiến tới phạm vi sau | (công cụ thao tác trên bản đồ – chưa cài đặt) |
| toolNav | Identify | Xem thông tin đối tượng | FrmIdentify |
| toolNav | Đo đạc | Đo khoảng cách / diện tích | FrmDoDac |
| toolNav | Vẽ đồ họa | Vẽ đồ họa tạm thời | FrmVeDoHoa |
| toolNav | Chọn | Chọn đối tượng theo hình vẽ | (công cụ thao tác trên bản đồ – chưa cài đặt) |
| toolNav | Thêm dữ liệu | Thêm lớp dữ liệu | (công cụ thao tác trên bản đồ – chưa cài đặt) |
| toolNav | Thêm dữ liệu › Vector (.shp, .gdb)… |  | FrmThemDuLieu |
| toolNav | Thêm dữ liệu › Raster (GeoTIFF, .gdb)… |  | FrmThemDuLieu |
| toolNav | Tổng quan | Mở cửa sổ bản đồ tổng quan (KK) | FrmBanDoTongQuan |
| toolEdit | Bắt đầu | Bắt đầu phiên biên tập | FrmBatDauBienTap |
| toolEdit | Lưu | Lưu biên tập | (công cụ thao tác trên bản đồ – chưa cài đặt) |
| toolEdit | Kết thúc | Kết thúc phiên biên tập | (hộp thoại thông báo / xác nhận chuẩn) |
| toolEdit | Hủy phiên | Hủy phiên biên tập | (hộp thoại thông báo / xác nhận chuẩn) |
| toolEdit | Hoàn tác | Undo | (công cụ thao tác trên bản đồ – chưa cài đặt) |
| toolEdit | Làm lại | Redo | (công cụ thao tác trên bản đồ – chưa cài đặt) |
| toolEdit | Tạo điểm | Số hóa điểm (trạm cứu hộ) | FrmSuaThuocTinh |
| toolEdit | Tạo đường | Số hóa đường (tuyến tiếp cận) | FrmSuaThuocTinh |
| toolEdit | Tạo vùng | Số hóa vùng (vùng cấm / vùng ứng viên) | FrmSuaThuocTinh |
| toolEdit | Chọn | Chọn đối tượng | (công cụ thao tác trên bản đồ – chưa cài đặt) |
| toolEdit | Di chuyển | Di chuyển đối tượng | (công cụ thao tác trên bản đồ – chưa cài đặt) |
| toolEdit | Sửa đỉnh | Thêm / xóa / di chuyển đỉnh | (công cụ thao tác trên bản đồ – chưa cài đặt) |
| toolEdit | Xóa | Xóa đối tượng | (hộp thoại thông báo / xác nhận chuẩn) |
| toolEdit | Phép toán hình học… | Buffer, Intersect, Union, Difference, Cut | FrmPhepToanHinhHoc |

### Menu chuột phải trên TOC (`ctxToc`)

| Mục | Tên control | Mở / hiển thị |
|---|---|---|
| Bật / tắt hiển thị | mnuTocBatTat | (bật/tắt hiển thị – chưa cài đặt) |
| Đổi tên… | mnuTocDoiTen | FrmDoiTenLop |
| Xóa lớp khỏi bản đồ | mnuTocXoa | (hộp thoại thông báo / xác nhận chuẩn) |
| Tỷ lệ hiển thị… | mnuTocTyLe | FrmTyLeHienThi |
| Phóng tới lớp | mnuTocPhongToi | (hộp thoại thông báo / xác nhận chuẩn) |
| Ký hiệu lớp vector… | mnuTocKyHieuV | FrmKyHieuVector |
| Ký hiệu lớp raster… | mnuTocKyHieuR | FrmKyHieuRaster |
| Nhãn… | mnuTocNhan | FrmNhanLop |
| Mở bảng thuộc tính | mnuTocBangTT | FrmBangThuocTinh |
| Thuộc tính lớp vector… | mnuTocThuocTinhV | FrmThongTinLop |
| Thuộc tính lớp raster… | mnuTocThuocTinhR | FrmThongTinLop |

### Vai trò (ACT-01 / ACT-02)

SRS chỉ ghi "với Chuyên viên GIS, chức năng này không hiển thị" (UC11 – UC17) và không có use case đăng nhập. Để xem được cả hai giao diện, thanh trạng thái có **ô chuyển vai trò** (`sdVaiTro`, *bổ sung ngoài SRS*, chỉ phục vụ minh họa). `FrmMain.SetRole(Role)` ẩn / hiện ba menu `mnuBaiToan`, `mnuPhanTich`, `mnuBaoCao` (tương ứng UC11 – UC17) và đồng bộ dấu chọn của hai mục vai trò. Mặc định khi mở: Cán bộ quản lý.

### Thông báo và hộp thoại chuẩn trong cửa sổ chính

| Tình huống (use case) | Hộp thoại | Nội dung |
|---|---|---|
| UC01.1 – Tạo bản đồ mới khi có thay đổi chưa lưu | MessageBox Có / Không / Hủy | Bản đồ hiện tại có thay đổi chưa lưu. Bạn có muốn lưu không? |
| UC01.2 – Mở tài liệu bản đồ | OpenFileDialog, bộ lọc `*.mxd` | Tài liệu bản đồ ArcMap (*.mxd) |
| UC01.3 – Lưu / Lưu thành | SaveFileDialog, bộ lọc `*.mxd`, hỏi ghi đè | Tài liệu bản đồ ArcMap (*.mxd) |
| UC02.1 – Phóng tới lớp khi chưa chọn lớp | MessageBox | Hãy chọn một lớp trên TOC |
| UC03.2 – Xóa lớp khỏi bản đồ | MessageBox Có / Không | Gỡ lớp khỏi bản đồ? Dữ liệu nguồn sẽ không bị xóa. |
| UC09.1 – Kết thúc biên tập khi còn thay đổi | MessageBox Có / Không / Hủy | Còn thay đổi chưa lưu. Bạn có muốn lưu trước khi kết thúc phiên biên tập không? |
| UC09.1 – Hủy phiên biên tập | MessageBox Có / Không | Hủy phiên biên tập? Mọi thay đổi chưa lưu sẽ bị bỏ. |
| UC09.3 – Xóa đối tượng | MessageBox Có / Không (tiếng Việt) | Bạn có chắc muốn xóa đối tượng đã chọn không? |

**Tiêu đề cửa sổ**: `Hệ thống GIS lựa chọn vị trí trạm cứu hộ lũ lụt – <tên tệp .mxd | Bản đồ mới>` (UC01).

## 3.4.3. UC01 – Quản lý tài liệu bản đồ

| Tác nhân | Chức năng bao phủ | Quan hệ |
|---|---|---|
| ACT-01 | NT-01, NT-02 | – |

**Giao diện thực hiện từng use case con**

| Mã | Use case con | Form / giao diện |
|---|---|---|
| UC01.1 | Tạo bản đồ mới | FrmMain |
| UC01.2 | Mở tài liệu bản đồ | FrmMain |
| UC01.3 | Lưu và lưu thành tệp khác | FrmMain |

Giao diện UC01 gồm menu **Tệp** và thanh công cụ Mới / Mở / Lưu trong `FrmMain` (xem 3.4.2), các hộp thoại chuẩn của Windows (mở / lưu tệp `.mxd`, hỏi lưu) và `FrmKhoiDong` cho NT-01.

#### FrmKhoiDong – Khởi động

| Thuộc tính | Giá trị |
|---|---|
| Kiểu | Hộp thoại modal (ShowDialog) · **bổ sung ngoài SRS** |
| Use case / chức năng phủ | NT-01 |
| Kích thước thiết kế | 520 × 345 px (vùng làm việc) |
| Mã nguồn | `FloodProject/Forms/Shell/FrmKhoiDong.cs` (+ `.Designer.cs`, `.Demo.cs`) |

**Mục đích.** Màn hình khởi động: báo tiến trình khởi tạo giấy phép ArcGIS + Spatial Analyst (NT-01) và hiển thị lỗi khi không có giấy phép.

<p align="center"><img src="docs/screenshots/FrmKhoiDong_DangKhoiTao.png" width="536" alt="FrmKhoiDong – đang khởi tạo"></p>
<p align="center"><i>Hình 3.6. FrmKhoiDong – đang khởi tạo</i></p>

<p align="center"><img src="docs/screenshots/FrmKhoiDong_Loi.png" width="536" alt="FrmKhoiDong – khi lỗi giấy phép"></p>
<p align="center"><i>Hình 3.7. FrmKhoiDong – khi lỗi giấy phép</i></p>

**Nút lệnh**

| Nút | Tên control | Hành vi khi cài đặt chức năng |
|---|---|---|
| Thử lại | btnThuLai | Thử khởi tạo lại giấy phép |
| Thoát | btnThoat | Đóng ứng dụng |

**Thông báo và luồng thay thế** (lấy từ đặc tả use case)

| Vị trí | Nội dung thông báo / hành vi |
|---|---|
| Lỗi giấy phép | Không có giấy phép ArcGIS khả dụng (Engine/Basic/Standard/Advanced). |

## 3.4.4. UC02 – Điều hướng bản đồ

| Tác nhân | Chức năng bao phủ | Quan hệ |
|---|---|---|
| ACT-01 | NT-03, NT-04, NT-05 (KK) | – |

**Giao diện thực hiện từng use case con**

| Mã | Use case con | Form / giao diện |
|---|---|---|
| UC02.1 | Phóng to, thu nhỏ, dịch chuyển, toàn cảnh | FrmMain |
| UC02.2 | Xem tọa độ và đặt tỷ lệ bản đồ | FrmMain |
| UC02.3 | Dùng bản đồ tổng quan – KK | FrmBanDoTongQuan |

UC02.1 và UC02.2 nằm trong `FrmMain`: các nút Phóng to / Thu nhỏ / Pan / Toàn cảnh / Phóng tới lớp / Trước / Sau trên `toolNav` (nút Trước / Sau bị vô hiệu khi chưa có phạm vi trước – luồng 1b) và StatusStrip hiển thị tọa độ, đơn vị, ô tỷ lệ 1:n nhập được (giá trị không phải số nguyên dương → thông báo lỗi và khôi phục tỷ lệ cũ – luồng 2a). UC02.3 dùng `FrmBanDoTongQuan` bên dưới.

#### FrmBanDoTongQuan – Bản đồ tổng quan

| Thuộc tính | Giá trị |
|---|---|
| Kiểu | Cửa sổ công cụ không modal – chỉ mở một bản |
| Use case / chức năng phủ | UC02.3, NT-05 |
| Kích thước thiết kế | 360 × 330 px (vùng làm việc) |
| Mã nguồn | `FloodProject/Forms/Shell/FrmBanDoTongQuan.cs` (+ `.Designer.cs`, `.Demo.cs`) |
| Mở từ | FrmMain › Bản đồ › Bản đồ tổng quan (KK); FrmMain › Tổng quan |

**Mục đích.** Cửa sổ bản đồ tổng quan (KK): toàn cảnh dự án, khung chữ nhật đỏ là phạm vi đang xem; kéo khung hoặc nhấp để dịch bản đồ chính.

<p align="center"><img src="docs/screenshots/FrmBanDoTongQuan.png" width="376" alt="FrmBanDoTongQuan"></p>
<p align="center"><i>Hình 3.8. FrmBanDoTongQuan</i></p>

## 3.4.5. UC03 – Quản lý lớp dữ liệu

| Tác nhân | Chức năng bao phủ | Quan hệ |
|---|---|---|
| ACT-01 | NT-06, NT-07, NT-08, NT-12 | – |

**Giao diện thực hiện từng use case con**

| Mã | Use case con | Form / giao diện |
|---|---|---|
| UC03.1 | Thêm lớp vector hoặc raster | FrmThemDuLieu, FrmCanhBaoCRS |
| UC03.2 | Quản lý lớp trên TOC | FrmDoiTenLop, FrmTyLeHienThi |
| UC03.3 | Xem thông tin lớp | FrmThongTinLop |

#### FrmThemDuLieu – Thêm dữ liệu

| Thuộc tính | Giá trị |
|---|---|
| Kiểu | Hộp thoại modal (ShowDialog) |
| Use case / chức năng phủ | UC03.1, NT-06, NT-07 |
| Kích thước thiết kế | 640 × 461 px (vùng làm việc) |
| Mã nguồn | `FloodProject/Forms/UC03_04/FrmThemDuLieu.cs` (+ `.Designer.cs`, `.Demo.cs`) |
| Mở từ | FrmMain › Dữ liệu › Thêm dữ liệu Vector…; FrmMain › Thêm dữ liệu › Vector (.shp, .gdb)…; FrmMain › Dữ liệu › Thêm dữ liệu Raster…; FrmMain › Thêm dữ liệu › Raster (GeoTIFF, .gdb)… |

**Mục đích.** Chọn nguồn dữ liệu Vector (.shp, lớp trong .gdb) hoặc Raster (GeoTIFF, Raster Dataset trong .gdb) để thêm vào bản đồ và TOC.

<p align="center"><img src="docs/screenshots/FrmThemDuLieu_Vector.png" width="656" alt="FrmThemDuLieu – lớp vector"></p>
<p align="center"><i>Hình 3.9. FrmThemDuLieu – lớp vector</i></p>

<p align="center"><img src="docs/screenshots/FrmThemDuLieu_Raster.png" width="656" alt="FrmThemDuLieu – lớp raster"></p>
<p align="center"><i>Hình 3.10. FrmThemDuLieu – lớp raster</i></p>

**Trường dữ liệu và control** (dấu * = bắt buộc; lấy theo bảng "Dữ liệu đầu vào" của SRS)

| STT | Trường | Control | Tên control | Bắt buộc | Điều kiện hợp lệ / ví dụ |
|---|---|---|---|---|---|
| 1 | Vector (Shapefile .shp, Feature Class trong .gdb) | RadioButton | rdoVector | Không |  |
| 2 | Raster (GeoTIFF, Raster Dataset trong .gdb) | RadioButton | rdoRaster | Không |  |
| 3 | Nguồn dữ liệu | TextBox + Button | txtNguon, btnDuyet | Có | .shp, lớp trong .gdb, GeoTIFF hoặc Raster Dataset. VD: GiaoThong trong CuuHoLu_Nen.gdb |
| 4 | Kiểu nguồn | ComboBox: Shapefile (.shp) / Lớp trong File Geodatabase (.gdb) / GeoTIFF (.tif) / Raster Dataset trong File Geodatabase | cboKieuNguon | Không | Lọc hộp thoại chọn dữ liệu |

**Lưới, danh sách, biểu đồ**

| Tên control | Loại | Cột / nội dung | Ghi chú |
|---|---|---|---|
| lvLop | ListView | Tên lớp; Loại; Hệ tọa độ | Danh sách lớp tìm thấy trong nguồn; tick để thêm |

**Nút lệnh**

| Nút | Tên control | Hành vi khi cài đặt chức năng |
|---|---|---|
| Thêm | btnOk | Kiểm tra nguồn hợp lệ, thêm lớp vào bản đồ và TOC, so sánh hệ tọa độ (NT-06, NT-07, NT-12) |
| Hủy | btnCancel | Hủy, không thêm lớp |
| Duyệt… | btnDuyet | Mở hộp thoại chọn nguồn dữ liệu |

**Thông báo và luồng thay thế** (lấy từ đặc tả use case)

| Vị trí | Nội dung thông báo / hành vi |
|---|---|
| Bước 2a | Không đọc được nguồn dữ liệu đã chọn. Vui lòng chọn tệp .shp, lớp trong .gdb, GeoTIFF hoặc Raster Dataset hợp lệ. |
| Bước 3a | Lớp khác hệ tọa độ với bản đồ: hiển thị hộp thoại Cảnh báo hệ tọa độ (FrmCanhBaoCRS), vẫn thêm lớp. |

#### FrmCanhBaoCRS – Cảnh báo hệ tọa độ

| Thuộc tính | Giá trị |
|---|---|
| Kiểu | Hộp thoại modal (ShowDialog) |
| Use case / chức năng phủ | UC03.1, NT-12 |
| Kích thước thiết kế | 600 × 266 px (vùng làm việc) |
| Mã nguồn | `FloodProject/Forms/UC03_04/FrmCanhBaoCRS.cs` (+ `.Designer.cs`, `.Demo.cs`) |

**Mục đích.** Tự động cảnh báo khi lớp vừa thêm khác hệ tọa độ với bản đồ / các lớp hiện có; lớp vẫn được thêm.

<p align="center"><img src="docs/screenshots/FrmCanhBaoCRS.png" width="616" alt="FrmCanhBaoCRS"></p>
<p align="center"><i>Hình 3.11. FrmCanhBaoCRS</i></p>

**Trường dữ liệu và control** (dấu * = bắt buộc; lấy theo bảng "Dữ liệu đầu vào" của SRS)

| STT | Trường | Control | Tên control | Bắt buộc | Điều kiện hợp lệ / ví dụ |
|---|---|---|---|---|---|
| 1 | Không nhắc lại trong phiên làm việc này | CheckBox | chkKhongNhac | — |  |

**Lưới, danh sách, biểu đồ**

| Tên control | Loại | Cột / nội dung | Ghi chú |
|---|---|---|---|
| lvKhac | ListView | Lớp; Hệ tọa độ của lớp; Hệ tọa độ bản đồ | Danh sách lớp khác hệ tọa độ |

**Nút lệnh**

| Nút | Tên control | Hành vi khi cài đặt chức năng |
|---|---|---|
| Đã hiểu | btnOk | Đóng cảnh báo |

**Thông báo và luồng thay thế** (lấy từ đặc tả use case)

| Vị trí | Nội dung thông báo / hành vi |
|---|---|
| Nội dung | Các lớp sau khác hệ tọa độ với bản đồ hiện tại. Lớp vẫn được thêm, nhưng cần chiếu lại về hệ phẳng trước khi phân tích. |

#### FrmDoiTenLop – Đổi tên lớp

| Thuộc tính | Giá trị |
|---|---|
| Kiểu | Hộp thoại modal (ShowDialog) |
| Use case / chức năng phủ | UC03.2, NT-08 |
| Kích thước thiết kế | 420 × 124 px (vùng làm việc) |
| Mã nguồn | `FloodProject/Forms/UC03_04/FrmDoiTenLop.cs` (+ `.Designer.cs`, `.Demo.cs`) |
| Mở từ | FrmMain › Đổi tên… |

**Mục đích.** Đổi tên hiển thị của lớp trên TOC (không đổi tên dữ liệu nguồn).

<p align="center"><img src="docs/screenshots/FrmDoiTenLop.png" width="436" alt="FrmDoiTenLop"></p>
<p align="center"><i>Hình 3.12. FrmDoiTenLop</i></p>

**Trường dữ liệu và control** (dấu * = bắt buộc; lấy theo bảng "Dữ liệu đầu vào" của SRS)

| STT | Trường | Control | Tên control | Bắt buộc | Điều kiện hợp lệ / ví dụ |
|---|---|---|---|---|---|
| 1 | Tên hiện tại | TextBox (chỉ đọc) | txtTenCu | Không |  |
| 2 | Tên lớp mới | TextBox | txtTenMoi | Có | Không rỗng. VD: Đường giao thông |

**Nút lệnh**

| Nút | Tên control | Hành vi khi cài đặt chức năng |
|---|---|---|
| Đổi tên | btnOk | Đổi tên lớp trên TOC và vẽ lại chú giải |
| Hủy | btnCancel | Hủy, giữ tên cũ |

**Thông báo và luồng thay thế** (lấy từ đặc tả use case)

| Vị trí | Nội dung thông báo / hành vi |
|---|---|
| Kiểm tra | Tên lớp không được để trống. |

#### FrmTyLeHienThi – Tỷ lệ hiển thị của lớp

| Thuộc tính | Giá trị |
|---|---|
| Kiểu | Hộp thoại modal (ShowDialog) |
| Use case / chức năng phủ | UC03.2, NT-08 |
| Kích thước thiết kế | 460 × 214 px (vùng làm việc) |
| Mã nguồn | `FloodProject/Forms/UC03_04/FrmTyLeHienThi.cs` (+ `.Designer.cs`, `.Demo.cs`) |
| Mở từ | FrmMain › Tỷ lệ hiển thị… |

**Mục đích.** Đặt tỷ lệ hiển thị tối thiểu / tối đa của lớp trên bản đồ.

<p align="center"><img src="docs/screenshots/FrmTyLeHienThi.png" width="476" alt="FrmTyLeHienThi"></p>
<p align="center"><i>Hình 3.13. FrmTyLeHienThi</i></p>

**Trường dữ liệu và control** (dấu * = bắt buộc; lấy theo bảng "Dữ liệu đầu vào" của SRS)

| STT | Trường | Control | Tên control | Bắt buộc | Điều kiện hợp lệ / ví dụ |
|---|---|---|---|---|---|
| 1 | Hiển thị ở mọi tỷ lệ | RadioButton | rdoMoiTyLe | Không |  |
| 2 | Chỉ hiển thị trong khoảng tỷ lệ | RadioButton | rdoKhoang | Không |  |
| 3 | Tối thiểu (xa nhất)  1 : | NumericUpDown (1–100000000) | numToiThieu | Không | Số nguyên dương; tối thiểu ≥ tối đa theo mẫu số 1:n. VD: 1:100000 |
| 4 | Tối đa (gần nhất)  1 : | NumericUpDown (1–100000000) | numToiDa | Không | Số nguyên dương. VD: 1:5000 |

**Nút lệnh**

| Nút | Tên control | Hành vi khi cài đặt chức năng |
|---|---|---|
| Áp dụng | btnOk | Kiểm tra tối thiểu ≥ tối đa theo mẫu số, lưu và vẽ lại |
| Hủy | btnCancel | Hủy |

**Thông báo và luồng thay thế** (lấy từ đặc tả use case)

| Vị trí | Nội dung thông báo / hành vi |
|---|---|
| Bước 2b | Tỷ lệ tối thiểu phải lớn hơn hoặc bằng tỷ lệ tối đa (theo mẫu số 1:n). Không lưu thay đổi. |

#### FrmThongTinLop – Thuộc tính lớp

| Thuộc tính | Giá trị |
|---|---|
| Kiểu | Hộp thoại modal (ShowDialog) |
| Use case / chức năng phủ | UC03.3, NT-12 |
| Kích thước thiết kế | 560 × 560 px (vùng làm việc) |
| Mã nguồn | `FloodProject/Forms/UC03_04/FrmThongTinLop.cs` (+ `.Designer.cs`, `.Demo.cs`) |
| Mở từ | FrmMain › Thuộc tính lớp vector…; FrmMain › Thuộc tính lớp raster… |

**Mục đích.** Hiển thị thông tin lớp: loại hình học, số đối tượng, phạm vi, hệ tọa độ (vector); số hàng, cột, kích thước ô, NoData (raster).

<p align="center"><img src="docs/screenshots/FrmThongTinLop_Vector.png" width="576" alt="FrmThongTinLop – lớp vector"></p>
<p align="center"><i>Hình 3.14. FrmThongTinLop – lớp vector</i></p>

<p align="center"><img src="docs/screenshots/FrmThongTinLop_Raster.png" width="576" alt="FrmThongTinLop – lớp raster"></p>
<p align="center"><i>Hình 3.15. FrmThongTinLop – lớp raster</i></p>

**Trường dữ liệu và control** (dấu * = bắt buộc; lấy theo bảng "Dữ liệu đầu vào" của SRS)

| STT | Trường | Control | Tên control | Bắt buộc | Điều kiện hợp lệ / ví dụ |
|---|---|---|---|---|---|
| 1 | Tên lớp | TextBox (chỉ đọc) | txtTen | Không |  |
| 2 | Nguồn dữ liệu | TextBox (chỉ đọc) | txtNguon | Không |  |
| 3 | Loại hình học | TextBox (chỉ đọc) | txtHinhHoc | Không |  |
| 4 | Số đối tượng | TextBox (chỉ đọc) | txtSoDT | Không |  |
| 5 | X nhỏ nhất | TextBox (chỉ đọc) | txtXmin | Không |  |
| 6 | X lớn nhất | TextBox (chỉ đọc) | txtXmax | Không |  |
| 7 | Y nhỏ nhất | TextBox (chỉ đọc) | txtYmin | Không |  |
| 8 | Y lớn nhất | TextBox (chỉ đọc) | txtYmax | Không |  |
| 9 | Số hàng | TextBox (chỉ đọc) | txtHang | Không |  |
| 10 | Số cột | TextBox (chỉ đọc) | txtCot | Không |  |
| 11 | Kích thước ô | TextBox (chỉ đọc) | txtOLuoi | Không |  |
| 12 | Giá trị NoData | TextBox (chỉ đọc) | txtNoData | Không |  |
| 13 | Kiểu điểm ảnh | TextBox (chỉ đọc) | txtKieu | Không |  |
| 14 | Đơn vị | TextBox (chỉ đọc) | txtDonVi | Không |  |
| 15 | Hệ tọa độ lớp | TextBox (chỉ đọc) | txtCRS | Không |  |
| 16 | Hệ tọa độ bản đồ | TextBox (chỉ đọc) | txtCRSBD | Không |  |

**Nút lệnh**

| Nút | Tên control | Hành vi khi cài đặt chức năng |
|---|---|---|
| Đóng | btnOk | Đóng cửa sổ |

**Thông báo và luồng thay thế** (lấy từ đặc tả use case)

| Vị trí | Nội dung thông báo / hành vi |
|---|---|
| Cảnh báo | Lớp khác hệ tọa độ với bản đồ — hiển thị dòng cảnh báo màu cam ở cuối form. |

## 3.4.6. UC04 – Thiết lập hiển thị lớp

| Tác nhân | Chức năng bao phủ | Quan hệ |
|---|---|---|
| ACT-01 | NT-09, NT-10, NT-11 | – |

**Giao diện thực hiện từng use case con**

| Mã | Use case con | Form / giao diện |
|---|---|---|
| UC04.1 | Thiết lập ký hiệu lớp vector | FrmKyHieuVector |
| UC04.2 | Ghi nhãn đối tượng | FrmNhanLop |
| UC04.3 | Hiển thị lớp raster | FrmKyHieuRaster |

#### FrmKyHieuVector – Ký hiệu lớp vector

| Thuộc tính | Giá trị |
|---|---|
| Kiểu | Hộp thoại modal (ShowDialog) |
| Use case / chức năng phủ | UC04.1, NT-09 |
| Kích thước thiết kế | 700 × 510 px (vùng làm việc) |
| Mã nguồn | `FloodProject/Forms/UC03_04/FrmKyHieuVector.cs` (+ `.Designer.cs`, `.Demo.cs`) |
| Mở từ | FrmMain › Ký hiệu lớp vector… |

**Mục đích.** Thiết lập ký hiệu lớp vector: Ký hiệu đơn, Giá trị duy nhất (loại đất, cấp đường OSM) hoặc Phân cấp (diện tích ngập, dân số).

<p align="center"><img src="docs/screenshots/FrmKyHieuVector.png" width="716" alt="FrmKyHieuVector"></p>
<p align="center"><i>Hình 3.16. FrmKyHieuVector</i></p>

**Trường dữ liệu và control** (dấu * = bắt buộc; lấy theo bảng "Dữ liệu đầu vào" của SRS)

| STT | Trường | Control | Tên control | Bắt buộc | Điều kiện hợp lệ / ví dụ |
|---|---|---|---|---|---|
| 1 | Ký hiệu đơn (Simple) / Giá trị duy nhất (Unique Value) / Phân cấp (Class Breaks) | Nhóm RadioButton: Ký hiệu đơn (Simple) / Giá trị duy nhất (Unique Value) / Phân cấp (Class Breaks) | rdoDon, rdoGiaTri, rdoPhanCap | Không | Đơn / Giá trị duy nhất / Phân cấp |
| 2 | Trường ký hiệu | ComboBox: LoaiDuong / LoaiDat / DienTichNgap_ha / DanSo | cboTruong | Có | Trường của lớp; Phân cấp chỉ nhận trường số; không bắt buộc với Ký hiệu đơn. VD: LoaiDuong |
| 3 | Số lớp | NumericUpDown (2–10) | numSoLop | Có | Số nguyên 2–10 (đề xuất); chỉ với Phân cấp |
| 4 | Phương pháp | ComboBox: Khoảng đều / Quantile / Natural Breaks (Jenks) | cboPhuongPhap | Không | Số nguyên 2–10 (đề xuất); chỉ với Phân cấp |
| 5 | Bảng màu | ComboBox: Xanh lục → Đỏ / Xanh dương → Đỏ / Cam / Xám | cboBangMau | Không |  |
| 6 | Màu / cỡ ký hiệu đơn | Button chọn màu (Color picker) + NumericUpDown (1–40) | btnMau, numCo | Không |  |

**Lưới, danh sách, biểu đồ**

| Tên control | Loại | Cột / nội dung | Ghi chú |
|---|---|---|---|
| dgvKyHieu | DataGridView | Màu; Giá trị / khoảng; Nhãn; Số đối tượng | Danh sách ký hiệu theo kiểu đã chọn |

**Nút lệnh**

| Nút | Tên control | Hành vi khi cài đặt chức năng |
|---|---|---|
| Đặt lại | btnDatLai | Khôi phục ký hiệu mặc định |
| Áp dụng | btnOk | Vẽ lại lớp theo ký hiệu mới và cập nhật chú giải trên TOC (NT-09) |
| Đóng | btnCancel | Đóng hộp thoại, không áp dụng |

**Thông báo và luồng thay thế** (lấy từ đặc tả use case)

| Vị trí | Nội dung thông báo / hành vi |
|---|---|
| Bước 2a | Kiểu Phân cấp chỉ nhận trường số. Vui lòng chọn trường số (ví dụ: DienTichNgap, DanSo). |

#### FrmNhanLop – Ghi nhãn đối tượng

| Thuộc tính | Giá trị |
|---|---|
| Kiểu | Hộp thoại modal (ShowDialog) |
| Use case / chức năng phủ | UC04.2, NT-10 |
| Kích thước thiết kế | 520 × 377 px (vùng làm việc) |
| Mã nguồn | `FloodProject/Forms/UC03_04/FrmNhanLop.cs` (+ `.Designer.cs`, `.Demo.cs`) |
| Mở từ | FrmMain › Nhãn… |

**Mục đích.** Bật/tắt nhãn theo trường được chọn (tên xã, tên đường, mã phương án trạm cứu hộ); tùy chỉnh phông chữ, cỡ chữ, màu sắc.

<p align="center"><img src="docs/screenshots/FrmNhanLop.png" width="536" alt="FrmNhanLop"></p>
<p align="center"><i>Hình 3.17. FrmNhanLop</i></p>

**Trường dữ liệu và control** (dấu * = bắt buộc; lấy theo bảng "Dữ liệu đầu vào" của SRS)

| STT | Trường | Control | Tên control | Bắt buộc | Điều kiện hợp lệ / ví dụ |
|---|---|---|---|---|---|
| 1 | Trường nhãn | ComboBox: TenXa / TenDuong / MaPhuongAn | cboTruongNhan | Có | Trường của lớp, bắt buộc khi bật nhãn. VD: TenXa |
| 2 | Phông chữ | ComboBox: Times New Roman / Arial / Segoe UI / Tahoma | cboPhong | Không | Không bắt buộc. VD: Times New Roman |
| 3 | Cỡ chữ | NumericUpDown (6–72) | numCoChu | Không | Cỡ chữ 6–72 (đề xuất) |
| 4 | Kiểu | CheckBox + CheckBox | chkDam, chkNghieng | Không | Cỡ chữ 6–72 (đề xuất) |
| 5 | Màu chữ | Button chọn màu (Color picker) | btnMauChu | Không | Không bắt buộc. VD: đen |
| 6 | Hiển thị nhãn cho lớp này | CheckBox | chkBatNhan | — |  |

**Lưới, danh sách, biểu đồ**

| Tên control | Loại | Cột / nội dung | Ghi chú |
|---|---|---|---|
| picXemTruoc | Vùng xem trước (placeholder) |  |  |

**Nút lệnh**

| Nút | Tên control | Hành vi khi cài đặt chức năng |
|---|---|---|
| Áp dụng | btnOk | Hiển thị nhãn trên bản đồ (NT-10) |
| Đóng | btnCancel | Đóng hộp thoại, không áp dụng |

**Thông báo và luồng thay thế** (lấy từ đặc tả use case)

| Vị trí | Nội dung thông báo / hành vi |
|---|---|
| Bước 2a | Tắt nhãn: ẩn nhãn của lớp trên bản đồ. |

#### FrmKyHieuRaster – Hiển thị lớp raster

| Thuộc tính | Giá trị |
|---|---|
| Kiểu | Hộp thoại modal (ShowDialog) |
| Use case / chức năng phủ | UC04.3, NT-11 |
| Kích thước thiết kế | 700 × 508 px (vùng làm việc) |
| Mã nguồn | `FloodProject/Forms/UC03_04/FrmKyHieuRaster.cs` (+ `.Designer.cs`, `.Demo.cs`) |
| Mở từ | FrmMain › Ký hiệu lớp raster…; UcChongXep › Chỉnh hiển thị raster… |

**Mục đích.** Hiển thị raster dạng Kéo giãn theo dải màu (Stretch: DEM, khoảng cách Euclide) hoặc Phân lớp màu theo khoảng giá trị (Classify: bản đồ thích nghi), chỉnh độ trong suốt.

<p align="center"><img src="docs/screenshots/FrmKyHieuRaster.png" width="716" alt="FrmKyHieuRaster"></p>
<p align="center"><i>Hình 3.18. FrmKyHieuRaster</i></p>

**Trường dữ liệu và control** (dấu * = bắt buộc; lấy theo bảng "Dữ liệu đầu vào" của SRS)

| STT | Trường | Control | Tên control | Bắt buộc | Điều kiện hợp lệ / ví dụ |
|---|---|---|---|---|---|
| 1 | Kéo giãn (Stretch) – DEM, khoảng cách Euclide / Phân lớp (Classify) – bản đồ thích nghi | Nhóm RadioButton: Kéo giãn (Stretch) – DEM, khoảng cách Euclide / Phân lớp (Classify) – bản đồ thích nghi | rdoStretch, rdoClassify | Không | Stretch / Classify |
| 2 | Dải màu | ComboBox: Xanh lục → Vàng → Đỏ / Địa hình / Xám / Cầu vồng | cboDaiMau | Có |  |
| 3 | Số lớp | NumericUpDown (2–10) | numSoLop | Có | Số nguyên 2–10 (đề xuất), chỉ với Classify |
| 4 | Phương pháp | ComboBox: Khoảng đều / Quantile / Natural Breaks (Jenks) | cboPhuongPhap | Không | Số nguyên 2–10 (đề xuất), chỉ với Classify |
| 5 | Độ trong suốt (%) | NumericUpDown (0–100) | numTrongSuot | Không | 0–100 (%). VD: 30 |

**Lưới, danh sách, biểu đồ**

| Tên control | Loại | Cột / nội dung | Ghi chú |
|---|---|---|---|
| dgvPhanLop | DataGridView | Màu; Từ; Đến; Nhãn | Bảng khoảng giá trị / màu khi phân lớp |

**Nút lệnh**

| Nút | Tên control | Hành vi khi cài đặt chức năng |
|---|---|---|
| Áp dụng | btnOk | Vẽ lại lớp raster (NT-11) |
| Đóng | btnCancel | Đóng hộp thoại, không áp dụng |

**Thông báo và luồng thay thế** (lấy từ đặc tả use case)

| Vị trí | Nội dung thông báo / hành vi |
|---|---|
| Bước 2a | Độ trong suốt phải nằm trong khoảng 0–100 (%). |

## 3.4.7. UC05 – Quản lý dữ liệu thuộc tính

| Tác nhân | Chức năng bao phủ | Quan hệ |
|---|---|---|
| ACT-01 | NT-13, NT-14, NT-15, NT-16 | Được UC07 mở rộng |

**Giao diện thực hiện từng use case con**

| Mã | Use case con | Form / giao diện |
|---|---|---|
| UC05.1 | Xem bảng thuộc tính và liên kết Bảng – Bản đồ | FrmBangThuocTinh |
| UC05.2 | Quản lý trường thuộc tính | FrmBangThuocTinh, FrmThemTruong, FrmTinhHinhHoc |
| UC05.3 | Chỉnh sửa dữ liệu thuộc tính | FrmBangThuocTinh, FrmSuaThuocTinh |

#### FrmBangThuocTinh – Bảng thuộc tính – DanCu

| Thuộc tính | Giá trị |
|---|---|
| Kiểu | Cửa sổ không modal |
| Use case / chức năng phủ | UC05.1, UC05.2, UC05.3, NT-13, NT-14, NT-15, NT-16 |
| Kích thước thiết kế | 1000 × 620 px (vùng làm việc) |
| Mã nguồn | `FloodProject/Forms/UC05_07/FrmBangThuocTinh.cs` (+ `.Designer.cs`, `.Demo.cs`) |
| Mở từ | FrmMain › Mở bảng thuộc tính |

**Mục đích.** Xem bảng thuộc tính của lớp trên DataGridView (phân trang với lớp > 10.000 bản ghi), liên kết hai chiều bảng – bản đồ, quản lý trường (thêm, xóa, tính diện tích / chiều dài) và chỉnh sửa giá trị thuộc tính.

<p align="center"><img src="docs/screenshots/FrmBangThuocTinh.png" width="900" alt="FrmBangThuocTinh"></p>
<p align="center"><i>Hình 3.19. FrmBangThuocTinh</i></p>

**Trường dữ liệu và control** (dấu * = bắt buộc; lấy theo bảng "Dữ liệu đầu vào" của SRS)

| STT | Trường | Control | Tên control | Bắt buộc | Điều kiện hợp lệ / ví dụ |
|---|---|---|---|---|---|
| 1 | numTrang | NumericUpDown (1–13) | numTrang | — |  |
| 2 | cboCoTrang | ComboBox: 500 / 1000 / 5000 | cboCoTrang | — |  |
| 3 | Chỉ hiện bản ghi đang chọn | CheckBox | chkChiChon | — |  |
| 4 | Giá trị thuộc tính | Ô của dgvBang: TextBox, hoặc ComboBox với trường có miền giá trị (domain) | dgvBang | Theo trường | Đúng kiểu; thuộc domain nếu có. VD: LoaiDat = Đất ở |

**Lưới, danh sách, biểu đồ**

| Tên control | Loại | Cột / nội dung | Ghi chú |
|---|---|---|---|
| dgvBang | DataGridView | OBJECTID; MaXa; TenXa; LoaiDat (combo); SoHo; DienTich_ha; DoSauTB_m | Bảng thuộc tính; chọn dòng ↔ chọn đối tượng trên bản đồ (hai chiều) |

**Nút lệnh**

| Nút | Tên control | Hành vi khi cài đặt chức năng |
|---|---|---|
| ◀◀ | btnDau | Trang đầu |
| ◀ | btnTruoc | Trang trước |
| ▶ | btnSau | Trang sau |
| ▶▶ | btnCuoi | Trang cuối |
| Chọn tất cả | tbChonTatCa | Chọn toàn bộ bản ghi |
| Bỏ chọn | tbBoChon | Bỏ chọn tất cả |
| Phóng tới | tbPhongTo | Phóng tới các đối tượng đang chọn |
| Thêm trường | tbThemTruong | Thêm trường thuộc tính mới |
| Xóa trường | tbXoaTruong | Xóa trường đang chọn |
| Tính hình học | tbTinhHinhHoc | Tự động tính diện tích (m², ha) / chiều dài (m) từ hình học |
| Sửa Form | tbSuaForm | Sửa thuộc tính đối tượng đang chọn trên Form |
| Lưu | tbLuu | Ghi thay đổi vào dữ liệu |
| Hủy | tbHuy | Khôi phục giá trị cũ |
| Xuất bảng (KK) | tbXuat | Xuất bảng ra CSV / Excel |

**Điều hướng minh họa** (đã nối sẵn để xem giao diện; chưa có xử lý nghiệp vụ)

| Điều khiển | Tên control | Mở / hiển thị |
|---|---|---|
| Thêm trường | tbThemTruong | FrmThemTruong |
| Tính hình học | tbTinhHinhHoc | FrmTinhHinhHoc |
| Xuất bảng (KK) | tbXuat | FrmXuatBang |
| Sửa Form | tbSuaForm | FrmSuaThuocTinh |
| Xóa trường | tbXoaTruong | (hộp thoại thông báo / xác nhận chuẩn) |

**Thông báo và luồng thay thế** (lấy từ đặc tả use case)

| Vị trí | Nội dung thông báo / hành vi |
|---|---|
| UC05.1 – 1a | Lớp không có bản ghi: hiển thị bảng rỗng kèm thông báo "Lớp này chưa có bản ghi". |
| UC05.2 – 2b | Xóa trường: hỏi xác nhận; trường hệ thống (OBJECTID, Shape) không được xóa. |
| UC05.3 – 1a | Giá trị sai kiểu, rỗng ở trường bắt buộc hoặc ngoài miền giá trị: tô đỏ ô, báo lỗi, không cho lưu. |

#### FrmThemTruong – Thêm trường thuộc tính

| Thuộc tính | Giá trị |
|---|---|
| Kiểu | Hộp thoại modal (ShowDialog) |
| Use case / chức năng phủ | UC05.2, NT-15 |
| Kích thước thiết kế | 440 × 185 px (vùng làm việc) |
| Mã nguồn | `FloodProject/Forms/UC05_07/FrmThemTruong.cs` (+ `.Designer.cs`, `.Demo.cs`) |
| Mở từ | FrmBangThuocTinh › Thêm trường |

**Mục đích.** Thêm trường mới vào bảng thuộc tính: tên, kiểu dữ liệu, độ dài (với kiểu Text).

<p align="center"><img src="docs/screenshots/FrmThemTruong.png" width="456" alt="FrmThemTruong"></p>
<p align="center"><i>Hình 3.20. FrmThemTruong</i></p>

**Trường dữ liệu và control** (dấu * = bắt buộc; lấy theo bảng "Dữ liệu đầu vào" của SRS)

| STT | Trường | Control | Tên control | Bắt buộc | Điều kiện hợp lệ / ví dụ |
|---|---|---|---|---|---|
| 1 | Tên trường | TextBox | txtTen | Có | Bắt đầu bằng chữ cái, không dấu, không khoảng trắng, không trùng, ≤ 64 ký tự. VD: DienTich_ha |
| 2 | Kiểu dữ liệu | ComboBox: 6 giá trị | cboKieu | Có | Short, Long, Float, Double, Text, Date. VD: Double |
| 3 | Độ dài | NumericUpDown (1–255) | numDoDai | Có | Bắt buộc với kiểu Text: số nguyên 1–255. VD: 100 |

**Nút lệnh**

| Nút | Tên control | Hành vi khi cài đặt chức năng |
|---|---|---|
| Lưu | btnOk | Kiểm tra tên hợp lệ, không trùng; thêm trường vào lớp |
| Hủy | btnCancel | Hủy |

**Thông báo và luồng thay thế** (lấy từ đặc tả use case)

| Vị trí | Nội dung thông báo / hành vi |
|---|---|
| Bước 2a | Tên trường trùng hoặc sai quy tắc: phải bắt đầu bằng chữ cái, không dấu, không khoảng trắng, không trùng, tối đa 64 ký tự. |

#### FrmTinhHinhHoc – Tính diện tích / chiều dài

| Thuộc tính | Giá trị |
|---|---|
| Kiểu | Hộp thoại modal (ShowDialog) |
| Use case / chức năng phủ | UC05.2, NT-15 |
| Kích thước thiết kế | 480 × 291 px (vùng làm việc) |
| Mã nguồn | `FloodProject/Forms/UC05_07/FrmTinhHinhHoc.cs` (+ `.Designer.cs`, `.Demo.cs`) |
| Mở từ | FrmBangThuocTinh › Tính hình học |

**Mục đích.** Tự động tính giá trị trường số từ hình học: diện tích (m², ha) hoặc chiều dài (m).

<p align="center"><img src="docs/screenshots/FrmTinhHinhHoc.png" width="496" alt="FrmTinhHinhHoc"></p>
<p align="center"><i>Hình 3.21. FrmTinhHinhHoc</i></p>

**Trường dữ liệu và control** (dấu * = bắt buộc; lấy theo bảng "Dữ liệu đầu vào" của SRS)

| STT | Trường | Control | Tên control | Bắt buộc | Điều kiện hợp lệ / ví dụ |
|---|---|---|---|---|---|
| 1 | Trường số | ComboBox: DienTich_ha / DienTich_m2 / ChieuDai_m | cboTruongSo | Có | Chỉ liệt kê trường số của lớp |
| 2 | Diện tích (m²) | RadioButton | rdoM2 | Không |  |
| 3 | Diện tích (ha) | RadioButton | rdoHa | Không |  |
| 4 | Chiều dài (m) – lớp đường / tuyến | RadioButton | rdoChieuDai | Không |  |
| 5 | Chỉ tính cho các đối tượng đang chọn (3) | CheckBox | chkChiChon | — |  |

**Nút lệnh**

| Nút | Tên control | Hành vi khi cài đặt chức năng |
|---|---|---|
| Tính | btnOk | Ghi kết quả vào trường số đã chọn |
| Đóng | btnCancel | Đóng hộp thoại, không áp dụng |

**Thông báo và luồng thay thế** (lấy từ đặc tả use case)

| Vị trí | Nội dung thông báo / hành vi |
|---|---|
| Bước 3a | Lớp điểm không có diện tích / chiều dài: không áp dụng. |

#### FrmSuaThuocTinh – Sửa thuộc tính đối tượng

| Thuộc tính | Giá trị |
|---|---|
| Kiểu | Hộp thoại modal (ShowDialog) |
| Use case / chức năng phủ | UC05.3, UC09.2, NT-16, NT-24 |
| Kích thước thiết kế | 520 × 342 px (vùng làm việc) |
| Mã nguồn | `FloodProject/Forms/UC05_07/FrmSuaThuocTinh.cs` (+ `.Designer.cs`, `.Demo.cs`) |
| Mở từ | FrmMain › Tạo điểm; FrmMain › Tạo đường; FrmMain › Tạo vùng; FrmBangThuocTinh › Sửa Form |

**Mục đích.** Form nhập / sửa thuộc tính của một đối tượng: dùng để sửa giá trị (UC05.3) và hiển thị ngay sau khi số hóa đối tượng mới (UC09.2); kiểm tra kiểu dữ liệu, trường bắt buộc, miền giá trị (CodedValueDomain / RangeDomain).

<p align="center"><img src="docs/screenshots/FrmSuaThuocTinh_Sua.png" width="536" alt="FrmSuaThuocTinh – chế độ sửa"></p>
<p align="center"><i>Hình 3.22. FrmSuaThuocTinh – chế độ sửa</i></p>

<p align="center"><img src="docs/screenshots/FrmSuaThuocTinh_Moi.png" width="536" alt="FrmSuaThuocTinh – chế độ tạo mới"></p>
<p align="center"><i>Hình 3.23. FrmSuaThuocTinh – chế độ tạo mới</i></p>

**Trường dữ liệu và control** (dấu * = bắt buộc; lấy theo bảng "Dữ liệu đầu vào" của SRS)

| STT | Trường | Control | Tên control | Bắt buộc | Điều kiện hợp lệ / ví dụ |
|---|---|---|---|---|---|
| 1 | OBJECTID | TextBox (chỉ đọc) | txtObjectId | Không | Trường hệ thống, chỉ đọc |
| 2 | Mã xã | TextBox | txtMaXa | Có | Trường bắt buộc, đúng kiểu Text |
| 3 | Tên xã | TextBox | txtTenXa | Có |  |
| 4 | Loại đất | ComboBox: Đất ở / Đất nông nghiệp / Đất rừng / Mặt nước | cboLoaiDat | Không | Trường có miền giá trị (CodedValueDomain) → Combobox |
| 5 | Số hộ | NumericUpDown (0–1000000) | numSoHo | Không | RangeDomain 0–100000. VD: LoaiVungCam = QuanSu |
| 6 | Diện tích (ha) | NumericUpDown (0–100000) | numDienTich | Không | Tự tính từ hình học |
| 7 | Ghi chú | TextBox, nhiều dòng | txtGhiChu | Không |  |

**Nút lệnh**

| Nút | Tên control | Hành vi khi cài đặt chức năng |
|---|---|---|
| Lưu | btnOk | Kiểm tra thuộc tính; ghi thay đổi hoặc thêm đối tượng vào phiên biên tập |
| Hủy | btnCancel | Khôi phục giá trị cũ / bỏ đối tượng vừa vẽ |

**Thông báo và luồng thay thế** (lấy từ đặc tả use case)

| Vị trí | Nội dung thông báo / hành vi |
|---|---|
| UC05.3 – 1a | Giá trị sai kiểu, rỗng ở trường bắt buộc hoặc ngoài miền giá trị: tô đỏ ô, báo lỗi tại trường sai, không cho lưu. |
| UC09.2 – 3b | Nhấn Hủy: bỏ đối tượng vừa vẽ. |

## 3.4.8. UC06 – Truy vấn và thống kê dữ liệu

| Tác nhân | Chức năng bao phủ | Quan hệ |
|---|---|---|
| ACT-01 | NT-17, NT-18, NT-27, NT-28 | Được UC07 mở rộng |

**Giao diện thực hiện từng use case con**

| Mã | Use case con | Form / giao diện |
|---|---|---|
| UC06.1 | Truy vấn thuộc tính | FrmTruyVanThuocTinh, FrmKetQuaTruyVan |
| UC06.2 | Truy vấn không gian và truy vấn kết hợp | FrmTruyVanKhongGian, FrmKetQuaTruyVan |
| UC06.3 | Thống kê thuộc tính | FrmThongKe |

#### FrmTruyVanThuocTinh – Truy vấn theo thuộc tính

| Thuộc tính | Giá trị |
|---|---|
| Kiểu | Cửa sổ công cụ không modal – chỉ mở một bản |
| Use case / chức năng phủ | UC06.1, NT-17 |
| Kích thước thiết kế | 720 × 620 px (vùng làm việc) |
| Mã nguồn | `FloodProject/Forms/UC05_07/FrmTruyVanThuocTinh.cs` (+ `.Designer.cs`, `.Demo.cs`) |
| Mở từ | FrmMain › Truy vấn › Theo thuộc tính…; FrmTruyVanKhongGian › Trình tạo biểu thức… |

**Mục đích.** Trình tạo biểu thức SQL: chọn lớp, trường, toán tử, lấy danh sách giá trị duy nhất; kiểm tra cú pháp; 4 chế độ chọn (mới, thêm vào, bớt đi, chọn trong tập đang chọn).

<p align="center"><img src="docs/screenshots/FrmTruyVanThuocTinh.png" width="736" alt="FrmTruyVanThuocTinh"></p>
<p align="center"><i>Hình 3.24. FrmTruyVanThuocTinh</i></p>

**Trường dữ liệu và control** (dấu * = bắt buộc; lấy theo bảng "Dữ liệu đầu vào" của SRS)

| STT | Trường | Control | Tên control | Bắt buộc | Điều kiện hợp lệ / ví dụ |
|---|---|---|---|---|---|
| 1 | Lớp | ComboBox: DanCu / GiaoThong / VungNgapLichSu / SuDungDat | cboLop | Có | Lớp vector trên bản đồ; chế độ chọn: Mới / Thêm vào / Bớt đi / Chọn trong tập đang chọn |
| 2 | Chế độ chọn | ComboBox: Chọn mới / Thêm vào tập chọn / Bớt khỏi tập chọn / Chọn trong tập đang chọn | cboCheDo | Không | Lớp vector trên bản đồ; chế độ chọn: Mới / Thêm vào / Bớt đi / Chọn trong tập đang chọn |
| 3 | SoHo > 100 AND LoaiDat = 'Đất ở' | TextBox, nhiều dòng | txtBieuThuc | — |  |

**Lưới, danh sách, biểu đồ**

| Tên control | Loại | Cột / nội dung | Ghi chú |
|---|---|---|---|
| lstTruong | ListBox |  |  |
| lstGiaTri | ListBox |  |  |

**Nút lệnh**

| Nút | Tên control | Hành vi khi cài đặt chức năng |
|---|---|---|
| Kiểm tra | btnKiemTra | Báo biểu thức đúng hoặc chỉ ra lỗi cú pháp |
| Xóa | btnXoa | Xóa biểu thức |
| Bảng kết quả… | btnKetQua | Mở bảng kết quả truy vấn |
| Xuất kết quả (KK) | btnXuat | Chuyển sang UC07 – Xuất bảng ra CSV/Excel |
| Áp dụng | btnApDung | Kiểm tra cú pháp, chọn đối tượng theo chế độ, làm nổi bật và hiển thị số bản ghi |
| Đóng | btnDong | Đóng cửa sổ |
| Lấy giá trị duy nhất | btnLayGiaTri | Lấy danh sách giá trị duy nhất của trường đang chọn |
| = | btnOpEq | — |
| <> | btnOpNe | — |
| > | btnOpGt | — |
| >= | btnOpGe | — |
| < | btnOpLt | — |
| <= | btnOpLe | — |
| LIKE | btnOpLike | — |
| AND | btnOpAnd | — |
| OR | btnOpOr | — |
| NOT | btnOpNot | — |
| IN | btnOpIn | — |
| IS NULL | btnOpNull | — |

**Điều hướng minh họa** (đã nối sẵn để xem giao diện; chưa có xử lý nghiệp vụ)

| Điều khiển | Tên control | Mở / hiển thị |
|---|---|---|
| Xuất kết quả (KK) | btnXuat | FrmXuatBang |
| Bảng kết quả… | btnKetQua | FrmKetQuaTruyVan |

**Thông báo và luồng thay thế** (lấy từ đặc tả use case)

| Vị trí | Nội dung thông báo / hành vi |
|---|---|
| Bước 3b | Biểu thức sai cú pháp: thông báo lỗi tại vị trí sai, quay lại bước 2. |
| Bước 4a | Không có bản ghi thỏa mãn: "Không tìm thấy đối tượng". |
| Bước 3a | Nhấn Kiểm tra: "Biểu thức hợp lệ" hoặc chỉ ra lỗi cú pháp. |

#### FrmTruyVanKhongGian – Truy vấn theo vị trí

| Thuộc tính | Giá trị |
|---|---|
| Kiểu | Cửa sổ công cụ không modal – chỉ mở một bản |
| Use case / chức năng phủ | UC06.2, NT-27, NT-28 |
| Kích thước thiết kế | 560 × 393 px (vùng làm việc) |
| Mã nguồn | `FloodProject/Forms/UC05_07/FrmTruyVanKhongGian.cs` (+ `.Designer.cs`, `.Demo.cs`) |
| Mở từ | FrmMain › Truy vấn › Theo vị trí…; FrmMain › Truy vấn › Kết hợp thuộc tính + vị trí… |

**Mục đích.** Chọn đối tượng theo quan hệ không gian giữa hai lớp (giao nhau, nằm trong, chứa, tiếp giáp, trong khoảng cách d) và – ở chế độ Kết hợp – đồng thời theo điều kiện thuộc tính (WhereClause + Geometry trong một lần truy vấn).

<p align="center"><img src="docs/screenshots/FrmTruyVanKhongGian_ViTri.png" width="576" alt="FrmTruyVanKhongGian – truy vấn theo vị trí"></p>
<p align="center"><i>Hình 3.25. FrmTruyVanKhongGian – truy vấn theo vị trí</i></p>

<p align="center"><img src="docs/screenshots/FrmTruyVanKhongGian_KetHop.png" width="576" alt="FrmTruyVanKhongGian – truy vấn kết hợp"></p>
<p align="center"><i>Hình 3.26. FrmTruyVanKhongGian – truy vấn kết hợp</i></p>

**Trường dữ liệu và control** (dấu * = bắt buộc; lấy theo bảng "Dữ liệu đầu vào" của SRS)

| STT | Trường | Control | Tên control | Bắt buộc | Điều kiện hợp lệ / ví dụ |
|---|---|---|---|---|---|
| 1 | Lớp đích | ComboBox: DanCu / GiaoThong / CoSoHienCo | cboDich | Có | Lớp vector trên bản đồ. VD: DanCu |
| 2 | Quan hệ | ComboBox: Giao nhau / Nằm trong / Chứa / Tiếp giáp / Trong khoảng cách | cboQuanHe | Có | Giao nhau / Nằm trong / Chứa / Tiếp giáp / Trong khoảng cách |
| 3 | Lớp nguồn | ComboBox: VungNgapLichSu / ThuyHe / RanhGioiNghienCuu | cboNguon | Có | Lớp vector trên bản đồ. VD: VungNgapLichSu |
| 4 | Khoảng cách d (m) | NumericUpDown (0–1000000) | numD | Có | Bắt buộc với "Trong khoảng cách": số thực > 0, đơn vị m. VD: 1000 |
| 5 | Chế độ chọn | ComboBox: Chọn mới / Thêm vào tập chọn / Bớt khỏi tập chọn / Chọn trong tập đang chọn | cboCheDo | Có |  |
| 6 | SoHo > 100 | TextBox, nhiều dòng | txtBieuThuc | — |  |

**Nút lệnh**

| Nút | Tên control | Hành vi khi cài đặt chức năng |
|---|---|---|
| Xuất kết quả (KK) | btnXuat | Chuyển sang UC07 – Xuất bảng ra CSV/Excel |
| Áp dụng | btnApDung | Thực hiện truy vấn, làm nổi bật kết quả, hiển thị số đối tượng |
| Đóng | btnDong | Đóng cửa sổ |
| Trình tạo biểu thức… | btnTaoBieuThuc | Mở trình tạo biểu thức SQL (UC06.1) |

**Điều hướng minh họa** (đã nối sẵn để xem giao diện; chưa có xử lý nghiệp vụ)

| Điều khiển | Tên control | Mở / hiển thị |
|---|---|---|
| Xuất kết quả (KK) | btnXuat | FrmXuatBang |
| Trình tạo biểu thức… | btnTaoBieuThuc | FrmTruyVanThuocTinh |

**Thông báo và luồng thay thế** (lấy từ đặc tả use case)

| Vị trí | Nội dung thông báo / hành vi |
|---|---|
| Bước 2a | Chọn quan hệ "Trong khoảng cách" nhưng chưa nhập d hoặc d ≤ 0: thông báo lỗi. |
| Bước 4a | Không có kết quả: "Không tìm thấy đối tượng". |

#### FrmThongKe – Thống kê thuộc tính

| Thuộc tính | Giá trị |
|---|---|
| Kiểu | Cửa sổ công cụ không modal – chỉ mở một bản |
| Use case / chức năng phủ | UC06.3, NT-18 |
| Kích thước thiết kế | 700 × 560 px (vùng làm việc) |
| Mã nguồn | `FloodProject/Forms/UC05_07/FrmThongKe.cs` (+ `.Designer.cs`, `.Demo.cs`) |
| Mở từ | FrmMain › Truy vấn › Thống kê… |

**Mục đích.** Thống kê số lượng, tổng, trung bình, nhỏ nhất, lớn nhất, độ lệch chuẩn của trường số (diện tích ngập, độ sâu ngập, số dân) trên toàn lớp hoặc tập chọn, nhóm theo trường.

<p align="center"><img src="docs/screenshots/FrmThongKe.png" width="716" alt="FrmThongKe"></p>
<p align="center"><i>Hình 3.27. FrmThongKe</i></p>

**Trường dữ liệu và control** (dấu * = bắt buộc; lấy theo bảng "Dữ liệu đầu vào" của SRS)

| STT | Trường | Control | Tên control | Bắt buộc | Điều kiện hợp lệ / ví dụ |
|---|---|---|---|---|---|
| 1 | Lớp | ComboBox: DanCu / VungNgapLichSu / SuDungDat | cboLop | Có | Trường thống kê phải là trường số. VD: DoSauTB_m |
| 2 | Trường số | ComboBox: DoSauTB_m / DienTich_ha / SoHo | cboTruong | Không | Trường thống kê phải là trường số. VD: DoSauTB_m |
| 3 | Phạm vi | Nhóm RadioButton: Toàn lớp / Tập đang chọn | rdoToanLop, rdoTapChon | Có | Toàn lớp / Tập chọn; trường nhóm không bắt buộc. VD: nhóm theo MaXa |
| 4 | Trường nhóm | ComboBox: (Không nhóm) / MaXa / LoaiDat | cboNhom | Không | Toàn lớp / Tập chọn; trường nhóm không bắt buộc. VD: nhóm theo MaXa |

**Lưới, danh sách, biểu đồ**

| Tên control | Loại | Cột / nội dung | Ghi chú |
|---|---|---|---|
| dgvKetQua | DataGridView | Nhóm (MaXa); Số lượng; Tổng; Trung bình; Nhỏ nhất; Lớn nhất; Độ lệch chuẩn | Kết quả thống kê, theo nhóm nếu có |

**Nút lệnh**

| Nút | Tên control | Hành vi khi cài đặt chức năng |
|---|---|---|
| Xuất bảng (KK) | btnXuat | Chuyển sang UC07 |
| Thống kê | btnThongKe | Tính số lượng, tổng, trung bình, nhỏ nhất, lớn nhất, độ lệch chuẩn, theo nhóm nếu có |
| Đóng | btnDong | Đóng form |

**Điều hướng minh họa** (đã nối sẵn để xem giao diện; chưa có xử lý nghiệp vụ)

| Điều khiển | Tên control | Mở / hiển thị |
|---|---|---|
| Xuất bảng (KK) | btnXuat | FrmXuatBang |

**Thông báo và luồng thay thế** (lấy từ đặc tả use case)

| Vị trí | Nội dung thông báo / hành vi |
|---|---|
| Bước 2a | Lớp không có trường số: thông báo không thể thống kê. |
| Bước 3a | Chọn phạm vi tập chọn khi chưa chọn đối tượng nào: thông báo, đề nghị thống kê toàn lớp. |

#### FrmKetQuaTruyVan – Kết quả truy vấn

| Thuộc tính | Giá trị |
|---|---|
| Kiểu | Cửa sổ không modal · **bổ sung ngoài SRS** |
| Use case / chức năng phủ | UC06.1, UC06.2 |
| Kích thước thiết kế | 820 × 480 px (vùng làm việc) |
| Mã nguồn | `FloodProject/Forms/UC05_07/FrmKetQuaTruyVan.cs` (+ `.Designer.cs`, `.Demo.cs`) |
| Mở từ | FrmTruyVanThuocTinh › Bảng kết quả… |

**Mục đích.** Bảng kết quả truy vấn (bổ sung ngoài SRS, là điểm xuất phát của bước 4b “Xuất kết quả” ở UC06 → UC07): liệt kê các đối tượng được chọn, phóng tới đối tượng, xuất bảng.

<p align="center"><img src="docs/screenshots/FrmKetQuaTruyVan.png" width="836" alt="FrmKetQuaTruyVan"></p>
<p align="center"><i>Hình 3.28. FrmKetQuaTruyVan</i></p>

**Lưới, danh sách, biểu đồ**

| Tên control | Loại | Cột / nội dung | Ghi chú |
|---|---|---|---|
| dgvKetQua | DataGridView | OBJECTID; MaXa; TenXa; LoaiDat; SoHo; DienTich_ha | Các đối tượng được chọn; nhấp dòng để phóng tới |

**Nút lệnh**

| Nút | Tên control | Hành vi khi cài đặt chức năng |
|---|---|---|
| Phóng tới tất cả | btnPhongToi | Phóng bản đồ tới các đối tượng trong kết quả |
| Xuất kết quả (KK) | btnXuat | Chuyển sang UC07 |
| Đóng | btnDong | Đóng form |

**Điều hướng minh họa** (đã nối sẵn để xem giao diện; chưa có xử lý nghiệp vụ)

| Điều khiển | Tên control | Mở / hiển thị |
|---|---|---|
| Xuất kết quả (KK) | btnXuat | FrmXuatBang |

**Thông báo và luồng thay thế** (lấy từ đặc tả use case)

| Vị trí | Nội dung thông báo / hành vi |
|---|---|
| Bước 4a | Không tìm thấy đối tượng: hiển thị bảng rỗng kèm thông báo. |

## 3.4.9. UC07 – Xuất bảng ra CSV/Excel (KK)

| Tác nhân | Chức năng bao phủ | Quan hệ |
|---|---|---|
| ACT-01 | NT-19 (KK) | «extend» UC05, UC06, UC14; được UC17 «include» |

**Giao diện thực hiện từng use case con**

| Mã | Use case con | Form / giao diện |
|---|---|---|
| UC07 | Xuất bảng ra CSV/Excel (KK) | FrmXuatBang, FrmKetQuaXuat |

#### FrmXuatBang – Xuất bảng ra CSV / Excel

| Thuộc tính | Giá trị |
|---|---|
| Kiểu | Hộp thoại modal (ShowDialog) |
| Use case / chức năng phủ | UC07, NT-19 |
| Kích thước thiết kế | 540 × 248 px (vùng làm việc) |
| Mã nguồn | `FloodProject/Forms/UC05_07/FrmXuatBang.cs` (+ `.Designer.cs`, `.Demo.cs`) |
| Mở từ | FrmBangThuocTinh › Xuất bảng (KK); FrmTruyVanThuocTinh › Xuất kết quả (KK); FrmTruyVanKhongGian › Xuất kết quả (KK); FrmThongKe › Xuất bảng (KK) |

**Mục đích.** Xuất toàn bộ bảng thuộc tính, kết quả truy vấn hoặc bảng xếp hạng phương án ra tệp CSV (UTF-8) / Excel (.xlsx), giữ tiếng Việt có dấu.

<p align="center"><img src="docs/screenshots/FrmXuatBang.png" width="556" alt="FrmXuatBang"></p>
<p align="center"><i>Hình 3.29. FrmXuatBang</i></p>

**Trường dữ liệu và control** (dấu * = bắt buộc; lấy theo bảng "Dữ liệu đầu vào" của SRS)

| STT | Trường | Control | Tên control | Bắt buộc | Điều kiện hợp lệ / ví dụ |
|---|---|---|---|---|---|
| 1 | Toàn bộ (12.458 bản ghi) / Bản ghi đang chọn (3) | Nhóm RadioButton: Toàn bộ (12.458 bản ghi) / Bản ghi đang chọn (3) | rdoToanBo, rdoDangChon | Không | Toàn bộ / Bản ghi đang chọn |
| 2 | Định dạng | ComboBox: CSV (UTF-8) / Excel (.xlsx) | cboDinhDang | Có | CSV (UTF-8) / Excel (.xlsx). VD: Excel (.xlsx) |
| 3 | Tệp đích | TextBox + Button | txtTepDich, btnDuyet | Có | Đường dẫn ghi được; đuôi tệp đúng định dạng. VD: BangXepHang_KB01.xlsx |

**Nút lệnh**

| Nút | Tên control | Hành vi khi cài đặt chức năng |
|---|---|---|
| Lưu | btnLuu | Ghi tệp CSV/Excel UTF-8, sau đó hiển thị thông báo xuất thành công |
| Hủy | btnHuy | Quay về màn hình gốc, không xuất |
| Duyệt… | btnDuyet | Chọn nơi lưu (hộp thoại lưu tệp) |

**Điều hướng minh họa** (đã nối sẵn để xem giao diện; chưa có xử lý nghiệp vụ)

| Điều khiển | Tên control | Mở / hiển thị |
|---|---|---|
| Lưu | btnLuu | FrmKetQuaXuat |

**Thông báo và luồng thay thế** (lấy từ đặc tả use case)

| Vị trí | Nội dung thông báo / hành vi |
|---|---|
| Bước 2a | Chọn "Bản ghi đang chọn" khi chưa chọn bản ghi nào: thông báo, đề nghị xuất toàn bộ. |
| Bước 2b | Tệp đang mở bởi chương trình khác hoặc không ghi được: thông báo lỗi, quay lại bước 2. |
| Bước 3 | Xuất thành công: thông báo, cho phép mở thư mục chứa tệp (FrmKetQuaXuat). |

#### FrmKetQuaXuat – Kết quả xuất

| Thuộc tính | Giá trị |
|---|---|
| Kiểu | Hộp thoại modal (ShowDialog) · **bổ sung ngoài SRS** |
| Use case / chức năng phủ | UC07, UC10, UC17 |
| Kích thước thiết kế | 520 × 210 px (vùng làm việc) |
| Mã nguồn | `FloodProject/Forms/UC05_07/FrmKetQuaXuat.cs` (+ `.Designer.cs`, `.Demo.cs`) |
| Mở từ | FrmXuatBang › Lưu; FrmXuatBanDo › Xuất; FrmXuatBaoCao › Xuất |

**Mục đích.** Thông báo xuất thành công và liệt kê các tệp đã tạo; cho phép mở thư mục chứa tệp (dùng chung cho UC07, UC10, UC17).

<p align="center"><img src="docs/screenshots/FrmKetQuaXuat.png" width="536" alt="FrmKetQuaXuat"></p>
<p align="center"><i>Hình 3.30. FrmKetQuaXuat</i></p>

**Lưới, danh sách, biểu đồ**

| Tên control | Loại | Cột / nội dung | Ghi chú |
|---|---|---|---|
| lstTep | ListBox |  |  |

**Nút lệnh**

| Nút | Tên control | Hành vi khi cài đặt chức năng |
|---|---|---|
| Mở thư mục | btnMoThuMuc | Mở thư mục chứa tệp trong Windows Explorer |
| Đóng | btnDong | Đóng form |

**Thông báo và luồng thay thế** (lấy từ đặc tả use case)

| Vị trí | Nội dung thông báo / hành vi |
|---|---|
| Nội dung | Đã xuất thành công. Các tệp đã tạo được liệt kê bên dưới. |

## 3.4.10. UC08 – Khảo sát và đo đạc trên bản đồ

| Tác nhân | Chức năng bao phủ | Quan hệ |
|---|---|---|
| ACT-01 | NT-20, NT-21, NT-22 | – |

**Giao diện thực hiện từng use case con**

| Mã | Use case con | Form / giao diện |
|---|---|---|
| UC08.1 | Xem thông tin đối tượng | FrmIdentify |
| UC08.2 | Vẽ đồ họa tạm thời | FrmVeDoHoa |
| UC08.3 | Đo khoảng cách và diện tích | FrmDoDac |

#### FrmIdentify – Xem thông tin đối tượng (Identify)

| Thuộc tính | Giá trị |
|---|---|
| Kiểu | Cửa sổ công cụ không modal – chỉ mở một bản |
| Use case / chức năng phủ | UC08.1, NT-20 |
| Kích thước thiết kế | 440 × 600 px (vùng làm việc) |
| Mã nguồn | `FloodProject/Forms/UC08_10/FrmIdentify.cs` (+ `.Designer.cs`, `.Demo.cs`) |
| Mở từ | FrmMain › Công cụ › Xem thông tin đối tượng (Identify); FrmMain › Identify |

**Mục đích.** Nhấp lên bản đồ để xem toàn bộ thuộc tính các đối tượng tại vị trí đó (theo lớp đang chọn hoặc tất cả các lớp); đối tượng được nhấp nháy trên bản đồ.

<p align="center"><img src="docs/screenshots/FrmIdentify.png" width="456" alt="FrmIdentify"></p>
<p align="center"><i>Hình 3.31. FrmIdentify</i></p>

**Trường dữ liệu và control** (dấu * = bắt buộc; lấy theo bảng "Dữ liệu đầu vào" của SRS)

| STT | Trường | Control | Tên control | Bắt buộc | Điều kiện hợp lệ / ví dụ |
|---|---|---|---|---|---|
| 1 | Phạm vi | ComboBox: Lớp đang chọn / Tất cả các lớp | cboPhamVi | Có | Lớp đang chọn / Tất cả các lớp. VD: Tất cả các lớp |
| 2 | Nhấp nháy đối tượng trên bản đồ | CheckBox | chkNhapNhay | Không |  |

**Lưới, danh sách, biểu đồ**

| Tên control | Loại | Cột / nội dung | Ghi chú |
|---|---|---|---|
| tvDoiTuong | TreeView |  |  |
| dgvThuocTinh | DataGridView | Trường; Giá trị | Toàn bộ thuộc tính của đối tượng đang chọn trong cây |

**Thông báo và luồng thay thế** (lấy từ đặc tả use case)

| Vị trí | Nội dung thông báo / hành vi |
|---|---|
| Bước 2a | Không có đối tượng tại vị trí nhấp: thông báo "Không có đối tượng". |

#### FrmVeDoHoa – Vẽ đồ họa tạm thời

| Thuộc tính | Giá trị |
|---|---|
| Kiểu | Cửa sổ công cụ không modal – chỉ mở một bản |
| Use case / chức năng phủ | UC08.2, NT-21 |
| Kích thước thiết kế | 330 × 480 px (vùng làm việc) |
| Mã nguồn | `FloodProject/Forms/UC08_10/FrmVeDoHoa.cs` (+ `.Designer.cs`, `.Demo.cs`) |
| Mở từ | FrmMain › Công cụ › Vẽ đồ họa tạm thời…; FrmMain › Vẽ đồ họa |

**Mục đích.** Vẽ điểm, đường, vùng, hình chữ nhật, hình tròn bằng chuột làm đồ họa đánh dấu tạm thời trên bản đồ; xóa một phần hoặc toàn bộ đồ họa (chỉ tồn tại trong phiên làm việc).

<p align="center"><img src="docs/screenshots/FrmVeDoHoa.png" width="346" alt="FrmVeDoHoa"></p>
<p align="center"><i>Hình 3.32. FrmVeDoHoa</i></p>

**Trường dữ liệu và control** (dấu * = bắt buộc; lấy theo bảng "Dữ liệu đầu vào" của SRS)

| STT | Trường | Control | Tên control | Bắt buộc | Điều kiện hợp lệ / ví dụ |
|---|---|---|---|---|---|
| 1 | Điểm | RadioButton | rdoDiem | Không |  |
| 2 | Đường | RadioButton | rdoDuong | Không |  |
| 3 | Vùng (đa giác) | RadioButton | rdoVung | Không |  |
| 4 | Hình chữ nhật | RadioButton | rdoChuNhat | Không |  |
| 5 | Hình tròn | RadioButton | rdoTron | Không |  |
| 6 | Màu | Button chọn màu (Color picker) | btnMau | Không |  |
| 7 | Độ rộng nét | NumericUpDown (1–20) | numNet | Không |  |

**Lưới, danh sách, biểu đồ**

| Tên control | Loại | Cột / nội dung | Ghi chú |
|---|---|---|---|
| lstDoHoa | ListBox |  |  |

**Nút lệnh**

| Nút | Tên control | Hành vi khi cài đặt chức năng |
|---|---|---|
| Xóa đã chọn | btnXoaChon | Xóa đồ họa đang chọn trong danh sách |
| Xóa tất cả | btnXoaTatCa | Xóa toàn bộ đồ họa tạm thời |
| Đóng | btnDong | Đóng form |

**Thông báo và luồng thay thế** (lấy từ đặc tả use case)

| Vị trí | Nội dung thông báo / hành vi |
|---|---|
| Hậu điều kiện | Đồ họa tạm thời chỉ tồn tại trong phiên làm việc, không ghi vào dữ liệu. |

#### FrmDoDac – Đo khoảng cách và diện tích

| Thuộc tính | Giá trị |
|---|---|
| Kiểu | Cửa sổ công cụ không modal – chỉ mở một bản |
| Use case / chức năng phủ | UC08.3, NT-22 |
| Kích thước thiết kế | 360 × 470 px (vùng làm việc) |
| Mã nguồn | `FloodProject/Forms/UC08_10/FrmDoDac.cs` (+ `.Designer.cs`, `.Demo.cs`) |
| Mở từ | FrmMain › Công cụ › Đo khoảng cách / diện tích…; FrmMain › Đo đạc |

**Mục đích.** Đo khoảng cách hai điểm, chiều dài tuyến cơ động cứu hộ, diện tích vùng ngập / vùng ứng viên vẽ trên bản đồ; chuyển đổi linh hoạt đơn vị (m, km, m², ha).

<p align="center"><img src="docs/screenshots/FrmDoDac.png" width="376" alt="FrmDoDac"></p>
<p align="center"><i>Hình 3.33. FrmDoDac</i></p>

**Trường dữ liệu và control** (dấu * = bắt buộc; lấy theo bảng "Dữ liệu đầu vào" của SRS)

| STT | Trường | Control | Tên control | Bắt buộc | Điều kiện hợp lệ / ví dụ |
|---|---|---|---|---|---|
| 1 | Đo khoảng cách / chiều dài tuyến | RadioButton | rdoKhoangCach | Không |  |
| 2 | Đo diện tích | RadioButton | rdoDienTich | Không |  |
| 3 | Chiều dài | ComboBox: m / km | cboDonViDai | Có | m, km (khoảng cách). VD: km |
| 4 | Diện tích | ComboBox: m² / ha | cboDonViDT | Có | m², ha (diện tích). VD: ha |
| 5 | Đoạn cuối | TextBox (chỉ đọc) | txtDoanCuoi | Không |  |
| 6 | Tổng chiều dài | TextBox (chỉ đọc) | txtTongDai | Không |  |
| 7 | Diện tích | TextBox (chỉ đọc) | txtDienTich | Không |  |

**Nút lệnh**

| Nút | Tên control | Hành vi khi cài đặt chức năng |
|---|---|---|
| Xóa kết quả | btnXoa | Xóa các điểm và kết quả đo |
| Đóng | btnDong | Đóng form |

**Thông báo và luồng thay thế** (lấy từ đặc tả use case)

| Vị trí | Nội dung thông báo / hành vi |
|---|---|
| Bước 2a | Đo diện tích với ít hơn 3 điểm: thông báo cần ít nhất 3 điểm. |

## 3.4.11. UC09 – Biên tập dữ liệu không gian

| Tác nhân | Chức năng bao phủ | Quan hệ |
|---|---|---|
| ACT-01 | NT-23, NT-24, NT-25, NT-26 | – |

**Giao diện thực hiện từng use case con**

| Mã | Use case con | Form / giao diện |
|---|---|---|
| UC09.1 | Quản lý phiên biên tập | FrmMain, FrmBatDauBienTap |
| UC09.2 | Tạo đối tượng không gian mới | FrmMain, FrmSuaThuocTinh |
| UC09.3 | Chỉnh sửa hình học và xóa đối tượng | FrmMain |
| UC09.4 | Thực hiện phép toán hình học | FrmPhepToanHinhHoc |

UC09.1 và UC09.3 nằm chủ yếu trong thanh Biên tập `toolEdit` của `FrmMain` (Bắt đầu / Lưu / Kết thúc / Hủy, Hoàn tác / Làm lại, Chọn / Di chuyển / Sửa đỉnh / Xóa) cùng các hộp thoại xác nhận bằng tiếng Việt; UC09.2 mở `FrmSuaThuocTinh` (chế độ tạo mới) ngay sau khi số hóa; UC09.4 dùng `FrmPhepToanHinhHoc`.

#### FrmBatDauBienTap – Bắt đầu biên tập

| Thuộc tính | Giá trị |
|---|---|
| Kiểu | Hộp thoại modal (ShowDialog) |
| Use case / chức năng phủ | UC09.1, NT-23 |
| Kích thước thiết kế | 540 × 303 px (vùng làm việc) |
| Mã nguồn | `FloodProject/Forms/UC08_10/FrmBatDauBienTap.cs` (+ `.Designer.cs`, `.Demo.cs`) |
| Mở từ | FrmMain › Biên tập › Bắt đầu biên tập…; FrmMain › Bắt đầu |

**Mục đích.** Chọn Workspace / lớp cần biên tập để mở phiên biên tập; các công cụ biên tập trên thanh Biên tập được kích hoạt.

<p align="center"><img src="docs/screenshots/FrmBatDauBienTap.png" width="556" alt="FrmBatDauBienTap"></p>
<p align="center"><i>Hình 3.34. FrmBatDauBienTap</i></p>

**Trường dữ liệu và control** (dấu * = bắt buộc; lấy theo bảng "Dữ liệu đầu vào" của SRS)

| STT | Trường | Control | Tên control | Bắt buộc | Điều kiện hợp lệ / ví dụ |
|---|---|---|---|---|---|
| 1 | Workspace | ComboBox: D:\CuuHoLu\CuuHoLu_KetQua.gdb / D:\CuuHoLu\CuuHoLu_Nen.gdb / D:\CuuHoLu\Shapefile | cboWorkspace | Có | Workspace chứa lớp vector có thể ghi |

**Lưới, danh sách, biểu đồ**

| Tên control | Loại | Cột / nội dung | Ghi chú |
|---|---|---|---|
| lvLop | ListView | Lớp; Hình học; Trạng thái | Chọn lớp để biên tập; lớp chỉ đọc / bị khóa không chọn được |

**Nút lệnh**

| Nút | Tên control | Hành vi khi cài đặt chức năng |
|---|---|---|
| Bắt đầu biên tập | btnOk | Mở phiên biên tập trên Workspace/lớp đã chọn (NT-23) |
| Hủy | btnCancel | Không mở phiên |

**Thông báo và luồng thay thế** (lấy từ đặc tả use case)

| Vị trí | Nội dung thông báo / hành vi |
|---|---|
| Bước 1a | Lớp chỉ đọc hoặc đang bị khóa: thông báo không thể biên tập. |
| Bước 3a | Kết thúc khi còn thay đổi chưa lưu: hỏi "Bạn có muốn lưu không?" – Có: lưu; Không: hủy thay đổi; Hủy: tiếp tục phiên. |
| Bước 3b | Hủy phiên biên tập: bỏ toàn bộ thay đổi chưa lưu, đóng phiên. |

#### FrmPhepToanHinhHoc – Phép toán hình học

| Thuộc tính | Giá trị |
|---|---|
| Kiểu | Hộp thoại modal (ShowDialog) |
| Use case / chức năng phủ | UC09.4, NT-26 |
| Kích thước thiết kế | 560 × 471 px (vùng làm việc) |
| Mã nguồn | `FloodProject/Forms/UC08_10/FrmPhepToanHinhHoc.cs` (+ `.Designer.cs`, `.Demo.cs`) |
| Mở từ | FrmMain › Biên tập › Phép toán hình học…; FrmMain › Phép toán hình học… |

**Mục đích.** Thực hiện Buffer (hành lang sông / đường), Intersect, Union, Difference (khử mặt nước), Cut trên các đối tượng đã chọn; kết quả hiển thị dạng đồ họa hoặc lưu ra lớp mới.

<p align="center"><img src="docs/screenshots/FrmPhepToanHinhHoc.png" width="576" alt="FrmPhepToanHinhHoc"></p>
<p align="center"><i>Hình 3.35. FrmPhepToanHinhHoc</i></p>

**Trường dữ liệu và control** (dấu * = bắt buộc; lấy theo bảng "Dữ liệu đầu vào" của SRS)

| STT | Trường | Control | Tên control | Bắt buộc | Điều kiện hợp lệ / ví dụ |
|---|---|---|---|---|---|
| 1 | Phép toán | ComboBox: Buffer / Intersect / Union / Difference / Cut | cboPhepToan | Có | Buffer / Intersect / Union / Difference / Cut |
| 2 | Đối tượng A | ComboBox: VungNgapLichSu (đang chọn: 1) / ThuyHe (đang chọn: 2) | cboA | Có | Đối tượng đang chọn trên bản đồ |
| 3 | Đối tượng B | ComboBox: RanhGioiNghienCuu (đang chọn: 1) / ThuyHe (đang chọn: 2) | cboB | Không | Bắt buộc với Intersect, Union, Difference |
| 4 | Khoảng cách đệm (m) | NumericUpDown (0–100000) | numDem | Có | Bắt buộc với Buffer: số thực > 0, đơn vị m. VD: 100 |
| 5 | Đường cắt | TextBox (chỉ đọc) + Button | txtDuongCat, btnVeDuongCat | Không | Chỉ dùng với phép toán Cut |
| 6 | Hiển thị dạng đồ họa tạm thời | RadioButton | rdoDoHoa | Không |  |
| 7 | Lưu ra lớp mới | RadioButton | rdoLopMoi | Không |  |
| 8 | Tên lớp mới | TextBox | txtLopMoi | Không | Bắt buộc khi chọn Lớp mới. VD: HanhLangSong_100m |

**Nút lệnh**

| Nút | Tên control | Hành vi khi cài đặt chức năng |
|---|---|---|
| Thực hiện | btnOk | Thực hiện phép toán; hiển thị đồ họa hoặc lưu ra lớp mới và thêm vào bản đồ (NT-26) |
| Đóng | btnCancel | Đóng hộp thoại, không áp dụng |
| Vẽ đường cắt | btnVeDuongCat | Vẽ đường cắt trên bản đồ (với Cut) |

**Thông báo và luồng thay thế** (lấy từ đặc tả use case)

| Vị trí | Nội dung thông báo / hành vi |
|---|---|
| Bước 1a | Số đối tượng chọn không đủ cho phép toán (Intersect, Union, Difference cần ít nhất 2): thông báo lỗi. |
| Bước 3a | Kết quả rỗng (hai đối tượng không giao nhau): thông báo, không tạo lớp. |

*Giao diện dùng chung phủ UC09 nhưng được mô tả ở mục khác: FrmSuaThuocTinh.*

## 3.4.12. UC10 – Trình bày và xuất bản đồ chuyên đề (KK)

| Tác nhân | Chức năng bao phủ | Quan hệ |
|---|---|---|
| ACT-01 | NT-29 (KK) | Được UC17 «include» |

**Giao diện thực hiện từng use case con**

| Mã | Use case con | Form / giao diện |
|---|---|---|
| UC10 | Trình bày và xuất bản đồ chuyên đề (KK) | FrmMain, FrmKetQuaXuat, FrmThietLapTrangIn, FrmXuatBanDo |

UC10 dùng tab **Trang in** của `FrmMain` (xem 3.4.2) cùng hai hộp thoại bên dưới.

#### FrmThietLapTrangIn – Thiết lập trang in

| Thuộc tính | Giá trị |
|---|---|
| Kiểu | Hộp thoại modal (ShowDialog) |
| Use case / chức năng phủ | UC10, NT-29 |
| Kích thước thiết kế | 600 × 507 px (vùng làm việc) |
| Mã nguồn | `FloodProject/Forms/UC08_10/FrmThietLapTrangIn.cs` (+ `.Designer.cs`, `.Demo.cs`) |
| Mở từ | FrmMain › Thiết lập trang in…; FrmMain › Tiêu đề; FrmMain › Chú giải; FrmMain › Thước tỷ lệ |

**Mục đích.** Thêm hoặc chỉnh tiêu đề, chú giải (Legend), thước tỷ lệ (ScaleBar), mũi tên chỉ hướng Bắc (NorthArrow), khổ giấy và hướng trang cho bố cục trang in.

<p align="center"><img src="docs/screenshots/FrmThietLapTrangIn.png" width="616" alt="FrmThietLapTrangIn"></p>
<p align="center"><i>Hình 3.36. FrmThietLapTrangIn</i></p>

**Trường dữ liệu và control** (dấu * = bắt buộc; lấy theo bảng "Dữ liệu đầu vào" của SRS)

| STT | Trường | Control | Tên control | Bắt buộc | Điều kiện hợp lệ / ví dụ |
|---|---|---|---|---|---|
| 1 | Tiêu đề bản đồ | TextBox | txtTieuDe | Có | Không rỗng, tối đa 200 ký tự (đề xuất). VD: Bản đồ thích nghi vị trí trạm cứu hộ – KB01 |
| 2 | Cỡ chữ | NumericUpDown (8–72) | numCoTieuDe | Không |  |
| 3 | Khổ giấy | ComboBox: A4 / A3 / A2 | cboKhoGiay | Không |  |
| 4 | Hướng | Nhóm RadioButton: Ngang / Dọc | rdoNgang, rdoDoc | Không |  |
| 5 | Chú giải (Legend) | CheckBox | chkChuGiai | Không |  |
| 6 | Thước tỷ lệ (ScaleBar) | CheckBox + ComboBox: Đường chia khoảng / Thanh đơn / Số tỷ lệ 1:n | chkThuocTyLe, cboThuocTyLe | Không |  |
| 7 | Mũi tên Bắc (NorthArrow) | CheckBox + ComboBox: Kiểu 1 / Kiểu 2 / Kiểu 3 | chkMuiTenBac, cboMuiTen | Không |  |

**Lưới, danh sách, biểu đồ**

| Tên control | Loại | Cột / nội dung | Ghi chú |
|---|---|---|---|
| picTrang | Vùng xem trước (placeholder) |  |  |

**Nút lệnh**

| Nút | Tên control | Hành vi khi cài đặt chức năng |
|---|---|---|
| Áp dụng | btnOk | Cập nhật bố cục trang in (NT-29) |
| Đóng | btnCancel | Đóng hộp thoại, không áp dụng |

**Thông báo và luồng thay thế** (lấy từ đặc tả use case)

| Vị trí | Nội dung thông báo / hành vi |
|---|---|
| Dữ liệu vào | Tiêu đề bản đồ không rỗng, tối đa 200 ký tự (đề xuất). |

#### FrmXuatBanDo – Xuất bản đồ

| Thuộc tính | Giá trị |
|---|---|
| Kiểu | Hộp thoại modal (ShowDialog) |
| Use case / chức năng phủ | UC10, NT-29 |
| Kích thước thiết kế | 560 × 196 px (vùng làm việc) |
| Mã nguồn | `FloodProject/Forms/UC08_10/FrmXuatBanDo.cs` (+ `.Designer.cs`, `.Demo.cs`) |
| Mở từ | FrmMain › Xuất bản đồ… |

**Mục đích.** Xuất trang in ra ảnh PNG/JPG hoặc PDF với độ phân giải chọn trước.

<p align="center"><img src="docs/screenshots/FrmXuatBanDo.png" width="576" alt="FrmXuatBanDo"></p>
<p align="center"><i>Hình 3.37. FrmXuatBanDo</i></p>

**Trường dữ liệu và control** (dấu * = bắt buộc; lấy theo bảng "Dữ liệu đầu vào" của SRS)

| STT | Trường | Control | Tên control | Bắt buộc | Điều kiện hợp lệ / ví dụ |
|---|---|---|---|---|---|
| 1 | Định dạng xuất | ComboBox: PNG / JPG / PDF | cboDinhDang | Có | PNG / JPG / PDF. VD: PDF |
| 2 | Độ phân giải (dpi) | NumericUpDown (72–600) | numDpi | Có | Bắt buộc với PNG/JPG: 72–600 dpi (đề xuất). VD: 300 |
| 3 | Tệp đích | TextBox + Button | txtTep, btnDuyet | Có | Đường dẫn ghi được. VD: BanDoThichNghi_KB01.pdf |

**Nút lệnh**

| Nút | Tên control | Hành vi khi cài đặt chức năng |
|---|---|---|
| Xuất | btnOk | Xuất trang in ra tệp ảnh / PDF |
| Hủy | btnCancel | Không xuất, giữ bố cục |
| Duyệt… | btnDuyet | Mở hộp thoại chọn tệp / thư mục |

**Điều hướng minh họa** (đã nối sẵn để xem giao diện; chưa có xử lý nghiệp vụ)

| Điều khiển | Tên control | Mở / hiển thị |
|---|---|---|
| Xuất | btnOk | FrmKetQuaXuat |

**Thông báo và luồng thay thế** (lấy từ đặc tả use case)

| Vị trí | Nội dung thông báo / hành vi |
|---|---|
| Bước 3a | Không ghi được tệp: thông báo lỗi, quay lại bước 3. |
| Bước 4 | Xuất thành công: thông báo (FrmKetQuaXuat). |

*Giao diện dùng chung phủ UC10 nhưng được mô tả ở mục khác: FrmKetQuaXuat.*

## 3.4.13. UC11 – Thiết lập bài toán

| Tác nhân | Chức năng bao phủ | Quan hệ |
|---|---|---|
| ACT-02 | RQ-01, RQ-02 | – |

**Giao diện thực hiện từng use case con**

| Mã | Use case con | Form / giao diện |
|---|---|---|
| UC11.1 | Quản lý danh mục tiêu chí | FrmQuanLyTieuChi, FrmTieuChi |
| UC11.2 | Thiết lập môi trường phân tích | FrmMoiTruongPhanTich |
| UC11.3 | Lưu và mở kịch bản | FrmLuuKichBan, FrmMoKichBan |

#### FrmQuanLyTieuChi – Quản lý bộ tiêu chí – KB01 Cơ sở

| Thuộc tính | Giá trị |
|---|---|
| Kiểu | Cửa sổ không modal |
| Use case / chức năng phủ | UC11.1, RQ-01 |
| Kích thước thiết kế | 980 × 560 px (vùng làm việc) |
| Mã nguồn | `FloodProject/Forms/UC11_12/FrmQuanLyTieuChi.cs` (+ `.Designer.cs`, `.Demo.cs`) |
| Mở từ | FrmMain › Bài toán › Quản lý tiêu chí… |

**Mục đích.** Tạo, sửa, xóa danh mục tiêu chí lựa chọn vị trí trạm cứu hộ (mã, tên, lớp nguồn, loại ràng buộc / nhân tố, chiều tác động lợi / hại, phương pháp chuẩn hóa, bảng ngưỡng); lưu / mở kịch bản XML / JSON.

<p align="center"><img src="docs/screenshots/FrmQuanLyTieuChi.png" width="900" alt="FrmQuanLyTieuChi"></p>
<p align="center"><i>Hình 3.38. FrmQuanLyTieuChi</i></p>

**Trường dữ liệu và control** (dấu * = bắt buộc; lấy theo bảng "Dữ liệu đầu vào" của SRS)

| STT | Trường | Control | Tên control | Bắt buộc | Điều kiện hợp lệ / ví dụ |
|---|---|---|---|---|---|
| 1 | Bảng ngưỡng | Bảng nhập (DataGridView, cột Từ / Đến / Điểm) | dgvNguong | Có (với Phân loại lại) | Khoảng liên tục, không chồng lấn; điểm 1–5. VD: 0–500 m → 5 |

**Lưới, danh sách, biểu đồ**

| Tên control | Loại | Cột / nội dung | Ghi chú |
|---|---|---|---|
| dgvTieuChi | DataGridView | Mã; Tên tiêu chí; Lớp nguồn; Loại; Chiều tác động; Phương pháp chuẩn hóa | Danh sách tiêu chí của kịch bản hiện tại |

**Nút lệnh**

| Nút | Tên control | Hành vi khi cài đặt chức năng |
|---|---|---|
| Đóng | btnDong | Đóng form |
| Thêm tiêu chí | tbThem | Thêm tiêu chí mới |
| Sửa | tbSua | Sửa tiêu chí đang chọn |
| Xóa | tbXoa | Xóa tiêu chí đang chọn |
| Môi trường phân tích… | tbMoiTruong | Thiết lập môi trường phân tích raster (UC11.2) |
| Xác định trọng số (AHP)… | tbTrongSo | Chuyển sang UC12 |
| Mở kịch bản… | tbMoKB | Mở tệp kịch bản JSON/XML |
| Lưu kịch bản… | tbLuuKB | Lưu kịch bản JSON/XML |

**Điều hướng minh họa** (đã nối sẵn để xem giao diện; chưa có xử lý nghiệp vụ)

| Điều khiển | Tên control | Mở / hiển thị |
|---|---|---|
| Thêm tiêu chí | tbThem | FrmTieuChi |
| Sửa | tbSua | FrmTieuChi |
| Xóa | tbXoa | (hộp thoại thông báo / xác nhận chuẩn) |
| Môi trường phân tích… | tbMoiTruong | FrmMoiTruongPhanTich |
| Xác định trọng số (AHP)… | tbTrongSo | FrmTrongSoAHP |
| Mở kịch bản… | tbMoKB | FrmMoKichBan |
| Lưu kịch bản… | tbLuuKB | FrmLuuKichBan |

**Thông báo và luồng thay thế** (lấy từ đặc tả use case)

| Vị trí | Nội dung thông báo / hành vi |
|---|---|
| Bước 2a | Mã tiêu chí trùng hoặc thiếu trường bắt buộc: thông báo lỗi, quay lại bước 2. |
| Bước 2c | Xóa tiêu chí: hỏi xác nhận; đồng ý thì xóa tiêu chí và trọng số liên quan, đánh dấu cần tính lại trọng số (UC12). |

#### FrmTieuChi – Thêm tiêu chí

| Thuộc tính | Giá trị |
|---|---|
| Kiểu | Hộp thoại modal (ShowDialog) |
| Use case / chức năng phủ | UC11.1, RQ-01 |
| Kích thước thiết kế | 680 × 452 px (vùng làm việc) |
| Mã nguồn | `FloodProject/Forms/UC11_12/FrmTieuChi.cs` (+ `.Designer.cs`, `.Demo.cs`) |
| Mở từ | FrmQuanLyTieuChi › Thêm tiêu chí; FrmQuanLyTieuChi › Sửa |

**Mục đích.** Nhập / sửa một tiêu chí: mã, tên, lớp nguồn, loại (Ràng buộc / Nhân tố), chiều tác động (Lợi / Hại), phương pháp chuẩn hóa và bảng ngưỡng.

<p align="center"><img src="docs/screenshots/FrmTieuChi_Sua.png" width="696" alt="FrmTieuChi – chế độ sửa"></p>
<p align="center"><i>Hình 3.39. FrmTieuChi – chế độ sửa</i></p>

**Trường dữ liệu và control** (dấu * = bắt buộc; lấy theo bảng "Dữ liệu đầu vào" của SRS)

| STT | Trường | Control | Tên control | Bắt buộc | Điều kiện hợp lệ / ví dụ |
|---|---|---|---|---|---|
| 1 | Mã tiêu chí | TextBox | txtMa | Có | Mã duy nhất trong kịch bản. VD: TC01 \| Lớp nguồn: lớp có trên bản đồ. VD: GiaoThong |
| 2 | Lớp nguồn | ComboBox: 8 giá trị | cboLop | Không | Mã duy nhất trong kịch bản. VD: TC01 \| Lớp nguồn: lớp có trên bản đồ. VD: GiaoThong |
| 3 | Tên tiêu chí | TextBox | txtTen | Có | Không rỗng. VD: Khoảng cách đến đường giao thông |
| 4 | Loại tiêu chí | Nhóm RadioButton: Nhân tố / Ràng buộc | rdoNhanTo, rdoRangBuoc | Có | Ràng buộc / Nhân tố \| Chiều tác động bắt buộc với nhân tố: Lợi (Benefit) / Hại (Cost). VD: Hại (càng gần càng tốt) |
| 5 | Chiều tác động | Nhóm RadioButton: Lợi (Benefit) / Hại (Cost) | rdoLoi, rdoHai | Không | Ràng buộc / Nhân tố \| Chiều tác động bắt buộc với nhân tố: Lợi (Benefit) / Hại (Cost). VD: Hại (càng gần càng tốt) |
| 6 | Chuẩn hóa | ComboBox: Phân loại lại theo bảng ngưỡng (Reclassify) / Chuẩn hóa tuyến tính Min–Max | cboChuanHoa | Có | Bắt buộc với nhân tố. VD: Phân loại lại |

**Lưới, danh sách, biểu đồ**

| Tên control | Loại | Cột / nội dung | Ghi chú |
|---|---|---|---|
| dgvNguong | DataGridView | Từ (m); Đến (m); Điểm (1–5) | Khoảng liên tục, không chồng lấn; điểm 1–5. VD: 0–500 m → 5 |

**Nút lệnh**

| Nút | Tên control | Hành vi khi cài đặt chức năng |
|---|---|---|
| Lưu | btnOk | Kiểm tra dữ liệu hợp lệ và cập nhật danh sách tiêu chí (RQ-01) |
| Hủy | btnCancel | Hủy |
| Thêm dòng | btnThemDong | Thêm dòng ngưỡng |
| Xóa dòng | btnXoaDong | Xóa dòng ngưỡng đang chọn |

**Thông báo và luồng thay thế** (lấy từ đặc tả use case)

| Vị trí | Nội dung thông báo / hành vi |
|---|---|
| Bước 2a | Mã tiêu chí trùng hoặc thiếu trường bắt buộc: thông báo lỗi, quay lại bước 2. |
| Bước 2b | Bảng ngưỡng chồng lấn hoặc bỏ sót khoảng giá trị: thông báo lỗi tại dòng sai (dòng được tô đỏ). |

#### FrmMoiTruongPhanTich – Môi trường phân tích Raster

| Thuộc tính | Giá trị |
|---|---|
| Kiểu | Hộp thoại modal (ShowDialog) |
| Use case / chức năng phủ | UC11.2, RQ-02 |
| Kích thước thiết kế | 640 × 443 px (vùng làm việc) |
| Mã nguồn | `FloodProject/Forms/UC11_12/FrmMoiTruongPhanTich.cs` (+ `.Designer.cs`, `.Demo.cs`) |
| Mở từ | FrmMain › Bài toán › Môi trường phân tích…; FrmQuanLyTieuChi › Môi trường phân tích… |

**Mục đích.** Thiết lập phạm vi phân tích (Extent theo lớp RanhGioiNghienCuu), kích thước ô lưới (30 m đồng bộ DEM), hệ tọa độ phẳng (EPSG:3405), mặt nạ (Mask) và thư mục kết quả dùng chung cho mọi lớp tiêu chí.

<p align="center"><img src="docs/screenshots/FrmMoiTruongPhanTich.png" width="656" alt="FrmMoiTruongPhanTich"></p>
<p align="center"><i>Hình 3.40. FrmMoiTruongPhanTich</i></p>

**Trường dữ liệu và control** (dấu * = bắt buộc; lấy theo bảng "Dữ liệu đầu vào" của SRS)

| STT | Trường | Control | Tên control | Bắt buộc | Điều kiện hợp lệ / ví dụ |
|---|---|---|---|---|---|
| 1 | Lớp phạm vi (Extent) | ComboBox: RanhGioiNghienCuu / DEM_30m | cboExtent | Có | Lớp polygon. VD: RanhGioiNghienCuu |
| 2 | Lớp mặt nạ (Mask) | ComboBox: RanhGioiNghienCuu / (Không dùng mặt nạ) | cboMask | Có | Lớp polygon. VD: RanhGioiNghienCuu |
| 3 | Kích thước ô (m) | NumericUpDown (0–10000) | numCellSize | Có | Số thực > 0 (m); đồng bộ DEM = 30. VD: 30 |
| 4 | Hệ tọa độ | ComboBox: VN-2000 / UTM 48N (EPSG:3405) / VN-2000 / UTM 49N (EPSG:3406) / WGS 84 / UTM 48N (EPSG:32648) / WGS 84 (EPSG:4326) – hệ địa lý, không dùng được | cboCRS | Có | Hệ tọa độ phẳng. VD: VN-2000 / UTM 48N (EPSG:3405) |
| 5 | Thư mục | TextBox + Button | txtThuMuc, btnDuyet | Có | Thư mục ghi được. VD: D:\CuuHoLu\KetQua |
| 6 | X nhỏ nhất | TextBox (chỉ đọc) | txtXmin | Không |  |
| 7 | X lớn nhất | TextBox (chỉ đọc) | txtXmax | Không |  |
| 8 | Y nhỏ nhất | TextBox (chỉ đọc) | txtYmin | Không |  |
| 9 | Y lớn nhất | TextBox (chỉ đọc) | txtYmax | Không |  |
| 10 | Số hàng × cột | TextBox (chỉ đọc) | txtHangCot | Không |  |
| 11 | Số ô | TextBox (chỉ đọc) | txtSoO | Không |  |

**Nút lệnh**

| Nút | Tên control | Hành vi khi cài đặt chức năng |
|---|---|---|
| Mặc định | btnMacDinh | Extent theo RanhGioiNghienCuu, CellSize 30 m, EPSG:3405 |
| Áp dụng | btnOk | Lưu môi trường vào kịch bản, dùng chung cho mọi lớp tiêu chí (RQ-02) |
| Đóng | btnCancel | Đóng hộp thoại, không áp dụng |
| Duyệt… | btnDuyet | Chọn thư mục kết quả |

**Thông báo và luồng thay thế** (lấy từ đặc tả use case)

| Vị trí | Nội dung thông báo / hành vi |
|---|---|
| Bước 2a | Kích thước ô ≤ 0 hoặc thư mục kết quả không ghi được: thông báo lỗi. |
| Bước 2b | Hệ tọa độ không phải hệ phẳng: cảnh báo, yêu cầu chọn hệ phẳng. |

#### FrmLuuKichBan – Lưu kịch bản

| Thuộc tính | Giá trị |
|---|---|
| Kiểu | Hộp thoại modal (ShowDialog) |
| Use case / chức năng phủ | UC11.3, RQ-01 |
| Kích thước thiết kế | 600 × 342 px (vùng làm việc) |
| Mã nguồn | `FloodProject/Forms/UC11_12/FrmLuuKichBan.cs` (+ `.Designer.cs`, `.Demo.cs`) |
| Mở từ | FrmMain › Bài toán › Lưu kịch bản…; FrmQuanLyTieuChi › Lưu kịch bản… |

**Mục đích.** Lưu bộ tiêu chí, tham số chuẩn hóa, môi trường phân tích, trọng số và CR thành tệp kịch bản JSON / XML.

<p align="center"><img src="docs/screenshots/FrmLuuKichBan.png" width="616" alt="FrmLuuKichBan"></p>
<p align="center"><i>Hình 3.41. FrmLuuKichBan</i></p>

**Trường dữ liệu và control** (dấu * = bắt buộc; lấy theo bảng "Dữ liệu đầu vào" của SRS)

| STT | Trường | Control | Tên control | Bắt buộc | Điều kiện hợp lệ / ví dụ |
|---|---|---|---|---|---|
| 1 | Tên kịch bản | TextBox | txtTen | Có | Không rỗng. VD: KB01 – Cơ sở |
| 2 | Mã kịch bản | TextBox | txtMa | Có | Không trùng. VD: KB01 |
| 3 | Định dạng | Nhóm RadioButton: JSON / XML | rdoJson, rdoXml | Không |  |
| 4 | Nơi lưu | TextBox + Button | txtTep, btnDuyet | Có | Đường dẫn ghi được |
| 5 | Tiêu chí | TextBox (chỉ đọc) | txtSoTC | Không |  |
| 6 | Môi trường | TextBox (chỉ đọc) | txtMT | Không |  |
| 7 | Trọng số / CR | TextBox (chỉ đọc) | txtCR | Không |  |

**Nút lệnh**

| Nút | Tên control | Hành vi khi cài đặt chức năng |
|---|---|---|
| Lưu | btnOk | Ghi tệp JSON/XML gồm danh mục tiêu chí, tham số chuẩn hóa, môi trường, trọng số và CR |
| Hủy | btnCancel | Đóng hộp thoại, không áp dụng |
| Duyệt… | btnDuyet | Mở hộp thoại chọn tệp / thư mục |

**Thông báo và luồng thay thế** (lấy từ đặc tả use case)

| Vị trí | Nội dung thông báo / hành vi |
|---|---|
| Bước 1a | Kịch bản có trọng số với CR ≥ 0,10: cho lưu nhưng đánh dấu "chưa nhất quán", không cho dùng ở UC13 (đề xuất). |

#### FrmMoKichBan – Mở kịch bản

| Thuộc tính | Giá trị |
|---|---|
| Kiểu | Hộp thoại modal (ShowDialog) |
| Use case / chức năng phủ | UC11.3, RQ-01 |
| Kích thước thiết kế | 620 × 342 px (vùng làm việc) |
| Mã nguồn | `FloodProject/Forms/UC11_12/FrmMoKichBan.cs` (+ `.Designer.cs`, `.Demo.cs`) |
| Mở từ | FrmMain › Bài toán › Mở kịch bản…; FrmQuanLyTieuChi › Mở kịch bản… |

**Mục đích.** Chọn tệp kịch bản (JSON/XML), xem trước nội dung, kiểm tra cấu trúc và lớp nguồn rồi nạp tiêu chí, môi trường, trọng số.

<p align="center"><img src="docs/screenshots/FrmMoKichBan.png" width="636" alt="FrmMoKichBan"></p>
<p align="center"><i>Hình 3.42. FrmMoKichBan</i></p>

**Trường dữ liệu và control** (dấu * = bắt buộc; lấy theo bảng "Dữ liệu đầu vào" của SRS)

| STT | Trường | Control | Tên control | Bắt buộc | Điều kiện hợp lệ / ví dụ |
|---|---|---|---|---|---|
| 1 | Tệp kịch bản | TextBox + Button | txtTep, btnDuyet | Có | Tệp JSON/XML tồn tại và đọc được |
| 2 | Tên / Mã | TextBox (chỉ đọc) | txtTen | Không |  |
| 3 | Mã | TextBox (chỉ đọc) | txtMa | Không |  |
| 4 | Số tiêu chí | TextBox (chỉ đọc) | txtSoTC | Không |  |
| 5 | CR | TextBox (chỉ đọc) | txtCR | Không |  |

**Lưới, danh sách, biểu đồ**

| Tên control | Loại | Cột / nội dung | Ghi chú |
|---|---|---|---|
| dgvLoi | DataGridView | Tiêu chí; Lớp nguồn; Lỗi | Danh sách tiêu chí lỗi khi mở kịch bản |

**Nút lệnh**

| Nút | Tên control | Hành vi khi cài đặt chức năng |
|---|---|---|
| Mở | btnOk | Đọc tệp, kiểm tra cấu trúc, nạp tiêu chí, môi trường, trọng số |
| Hủy | btnCancel | Đóng hộp thoại, không áp dụng |
| Duyệt… | btnDuyet | Mở hộp thoại chọn tệp / thư mục |

**Thông báo và luồng thay thế** (lấy từ đặc tả use case)

| Vị trí | Nội dung thông báo / hành vi |
|---|---|
| Bước 2a | Tệp sai cấu trúc hoặc lớp nguồn không có trên bản đồ: thông báo lỗi, liệt kê tiêu chí lỗi (bảng bên dưới). |

## 3.4.14. UC12 – Xác định trọng số AHP

| Tác nhân | Chức năng bao phủ | Quan hệ |
|---|---|---|
| ACT-02 | RQ-07 | – |

**Giao diện thực hiện từng use case con**

| Mã | Use case con | Form / giao diện |
|---|---|---|
| UC12 | Xác định trọng số AHP | FrmTrongSoAHP |

#### FrmTrongSoAHP – Xác định trọng số – Phương pháp AHP (Saaty)

| Thuộc tính | Giá trị |
|---|---|
| Kiểu | Cửa sổ không modal |
| Use case / chức năng phủ | UC12, RQ-07 |
| Kích thước thiết kế | 1060 × 680 px (vùng làm việc) |
| Mã nguồn | `FloodProject/Forms/UC11_12/FrmTrongSoAHP.cs` (+ `.Designer.cs`, `.Demo.cs`) |
| Mở từ | FrmMain › Bài toán › Xác định trọng số (AHP)…; FrmQuanLyTieuChi › Xác định trọng số (AHP)…; FrmBanDoThichNghi › Xác định trọng số… |

**Mục đích.** Ma trận so sánh cặp theo thang Saaty 1–9 (chỉ nhập nửa tam giác trên; đường chéo = 1, nửa dưới = 1/aij tự điền); tính vector trọng số wi, λmax, CI, CR; cảnh báo và chặn áp dụng khi CR ≥ 0,10, chỉ ra cặp mâu thuẫn nhất (KK); hỗ trợ nhập trọng số trực tiếp (Σwi = 1).

<p align="center"><img src="docs/screenshots/FrmTrongSoAHP_NhatQuan.png" width="900" alt="FrmTrongSoAHP – CR < 0,10 (nhất quán, cho phép Áp dụng)"></p>
<p align="center"><i>Hình 3.43. FrmTrongSoAHP – CR < 0,10 (nhất quán, cho phép Áp dụng)</i></p>

<p align="center"><img src="docs/screenshots/FrmTrongSoAHP_KhongNhatQuan.png" width="900" alt="FrmTrongSoAHP – CR ≥ 0,10 (không nhất quán, chặn Áp dụng)"></p>
<p align="center"><i>Hình 3.44. FrmTrongSoAHP – CR ≥ 0,10 (không nhất quán, chặn Áp dụng)</i></p>

**Trường dữ liệu và control** (dấu * = bắt buộc; lấy theo bảng "Dữ liệu đầu vào" của SRS)

| STT | Trường | Control | Tên control | Bắt buộc | Điều kiện hợp lệ / ví dụ |
|---|---|---|---|---|---|
| 1 | λmax | TextBox (chỉ đọc) | txtLamda | Không |  |
| 2 | CI | TextBox (chỉ đọc) | txtCI | Không |  |
| 3 | RI (n = 6) | TextBox (chỉ đọc) | txtRI | Không |  |
| 4 | CR = CI / RI | TextBox (chỉ đọc) | txtCR | Không |  |
| 5 | Giá trị so sánh cặp aij | Combobox thang Saaty (ô tam giác trên của dgvMaTran) | dgvMaTran | Có (với AHP) | Một trong 1/9, 1/8, …, 1, …, 8, 9. VD: a(Đường, Dân cư) = 3 |
| 6 | Trọng số trực tiếp wi | Ô nhập số (cột wi của dgvTrucTiep) | dgvTrucTiep | Có (khi nhập trực tiếp) | 0 ≤ wi ≤ 1; Σwi = 1. VD: 0,35 |

**Lưới, danh sách, biểu đồ**

| Tên control | Loại | Cột / nội dung | Ghi chú |
|---|---|---|---|
| dgvMaTran | DataGridView | Tiêu chí; Đường GT; Vùng ngập; Dân cư; Độ dốc; Sử dụng đất; Trạm hiện có | Ô tam giác trên: combobox thang Saaty; đường chéo = 1; tam giác dưới = 1/aij (chỉ đọc) |
| dgvTrongSo | DataGridView | Tiêu chí; Trọng số wi; % | Vector trọng số theo AHP |
| dgvTrucTiep | DataGridView | Tiêu chí; Trọng số wi (0 – 1) | Nhập wi cho từng tiêu chí nhân tố; Σwi = 1 |

**Nút lệnh**

| Nút | Tên control | Hành vi khi cài đặt chức năng |
|---|---|---|
| Đặt lại | btnDatLai | Đưa toàn bộ ô về 1 (Như nhau) |
| Tính | btnTinh | Tính vector trọng số wi, λmax, CI, CR (dùng bảng RI theo số tiêu chí) |
| Áp dụng | btnApDung | Lưu trọng số và CR vào kịch bản hiện tại; vô hiệu khi CR ≥ 0,10 |
| Đóng | btnDong | Đóng form |

**Thông báo và luồng thay thế** (lấy từ đặc tả use case)

| Vị trí | Nội dung thông báo / hành vi |
|---|---|
| Bước 2a | Giá trị ngoài thang Saaty (1/9–9): thông báo lỗi tại ô. |
| Bước 3a | Còn ô chưa nhập: thông báo, đánh dấu ô thiếu. |
| Bước 4a | CR ≥ 0,10: cảnh báo không nhất quán, chỉ ra cặp so sánh mâu thuẫn nhất (KK), vô hiệu nút Áp dụng; quay lại bước 2. |
| Luồng 1a | Nhập trọng số trực tiếp: Σwi phải bằng 1, sai thì thông báo lỗi. |

## 3.4.15. UC13 – Xây dựng bản đồ thích nghi

| Tác nhân | Chức năng bao phủ | Quan hệ |
|---|---|---|
| ACT-02 | RQ-03, RQ-04, RQ-05, RQ-06, RQ-08 | Được UC15 «include» |

**Giao diện thực hiện từng use case con**

| Mã | Use case con | Form / giao diện |
|---|---|---|
| UC13.1 | Tạo lớp tiêu chí | UcTaoLopTieuChi, FrmBanDoThichNghi |
| UC13.2 | Chuẩn hóa tiêu chí | UcChuanHoa, FrmBanDoThichNghi |
| UC13.3 | Tạo lớp ràng buộc tổng hợp | UcRangBuoc, FrmBanDoThichNghi |
| UC13.4 | Chồng xếp và lập bản đồ thích nghi | UcChongXep, FrmBanDoThichNghi |

#### FrmBanDoThichNghi – Xây dựng bản đồ thích nghi

| Thuộc tính | Giá trị |
|---|---|
| Kiểu | Cửa sổ không modal |
| Use case / chức năng phủ | UC13.1, UC13.2, UC13.3, UC13.4, RQ-03, RQ-04, RQ-05, RQ-06, RQ-08 |
| Kích thước thiết kế | 1100 × 680 px (vùng làm việc) |
| Mã nguồn | `FloodProject/Forms/UC13_14/FrmBanDoThichNghi.cs` (+ `.Designer.cs`, `.Demo.cs`) |
| Mở từ | FrmMain › Phân tích › Xây dựng bản đồ thích nghi… |

**Mục đích.** Quy trình 4 bước xây dựng bản đồ thích nghi (KB2): tạo lớp tiêu chí → chuẩn hóa → tạo ràng buộc → chồng xếp có trọng số và thống kê diện tích. Mỗi bước là một tab (UserControl).

<p align="center"><img src="docs/screenshots/FrmBanDoThichNghi_Buoc1.png" width="900" alt="FrmBanDoThichNghi – bước 1 – Tạo lớp tiêu chí"></p>
<p align="center"><i>Hình 3.45. FrmBanDoThichNghi – bước 1 – Tạo lớp tiêu chí</i></p>

<p align="center"><img src="docs/screenshots/FrmBanDoThichNghi_Buoc2.png" width="900" alt="FrmBanDoThichNghi – bước 2 – Chuẩn hóa"></p>
<p align="center"><i>Hình 3.46. FrmBanDoThichNghi – bước 2 – Chuẩn hóa</i></p>

<p align="center"><img src="docs/screenshots/FrmBanDoThichNghi_Buoc3.png" width="900" alt="FrmBanDoThichNghi – bước 3 – Ràng buộc"></p>
<p align="center"><i>Hình 3.47. FrmBanDoThichNghi – bước 3 – Ràng buộc</i></p>

<p align="center"><img src="docs/screenshots/FrmBanDoThichNghi_Buoc4.png" width="900" alt="FrmBanDoThichNghi – bước 4 – Chồng xếp"></p>
<p align="center"><i>Hình 3.48. FrmBanDoThichNghi – bước 4 – Chồng xếp</i></p>

**Nút lệnh**

| Nút | Tên control | Hành vi khi cài đặt chức năng |
|---|---|---|
| Xác định trọng số… | btnTrongSo | Quay lại UC12 |
| Đóng | btnDong | Đóng form |

**Điều hướng minh họa** (đã nối sẵn để xem giao diện; chưa có xử lý nghiệp vụ)

| Điều khiển | Tên control | Mở / hiển thị |
|---|---|---|
| Xác định trọng số… | btnTrongSo | FrmTrongSoAHP |

**Thông báo và luồng thay thế** (lấy từ đặc tả use case)

| Vị trí | Nội dung thông báo / hành vi |
|---|---|
| Điều kiện | Kịch bản phải có trọng số với CR < 0,10 (UC12); nếu chưa áp dụng hoặc CR ≥ 0,10 thì chặn chạy và đề nghị quay lại UC12. |

#### UcTaoLopTieuChi – Tạo lớp tiêu chí

| Thuộc tính | Giá trị |
|---|---|
| Kiểu | UserControl (một tab của FrmBanDoThichNghi) |
| Use case / chức năng phủ | UC13.1, RQ-03, RQ-04 |
| Kích thước thiết kế | 1060 × 560 px (vùng làm việc) |
| Mã nguồn | `FloodProject/Forms/UC13_14/UcTaoLopTieuChi.cs` (+ `.Designer.cs`, `.Demo.cs`) |

**Mục đích.** Tạo các lớp tiêu chí raster: khoảng cách Euclide (vùng ngập lịch sử, giao thông, sông hồ, dân cư, cơ sở hiện có), chuyển Vector sang Raster (sử dụng đất, vùng ngập, vùng cấm; Snap Raster) và độ dốc từ DEM.

<p align="center"><img src="docs/screenshots/FrmBanDoThichNghi_Buoc1.png" width="900" alt="Tạo lớp tiêu chí (tab trong FrmBanDoThichNghi)"></p>
<p align="center"><i>Hình 3.49. Tạo lớp tiêu chí (tab trong FrmBanDoThichNghi)</i></p>

**Lưới, danh sách, biểu đồ**

| Tên control | Loại | Cột / nội dung | Ghi chú |
|---|---|---|---|
| rtbLog | RichTextBox (nhật ký) |  |  |
| dgvTao | DataGridView | Tạo (hộp kiểm); Mã; Tiêu chí; Lớp nguồn; Thao tác; Trường / tham số; Trạng thái; Lớp kết quả | Danh sách tiêu chí cần tạo lớp raster và nguồn của từng tiêu chí |

**Nút lệnh**

| Nút | Tên control | Hành vi khi cài đặt chức năng |
|---|---|---|
| Chọn tất cả | btnTatCa | Chọn mọi tiêu chí cần tạo lớp |
| Xác nhận chạy | btnChay | Kiểm tra môi trường phân tích; tính Euclide, chuyển vector → raster, độ dốc; thêm lớp kết quả vào bản đồ |
| Dừng | btnDung | Dừng tiến trình đang chạy |

**Thông báo và luồng thay thế** (lấy từ đặc tả use case)

| Vị trí | Nội dung thông báo / hành vi |
|---|---|
| Bước 2a | Lớp nguồn rỗng hoặc thiếu: thông báo lỗi, bỏ qua tiêu chí đó và liệt kê ở cuối. |
| Bước 2b | Lớp nguồn khác hệ tọa độ: cảnh báo CRS (NT-12), chiếu lại theo môi trường trước khi tính. |

#### UcChuanHoa – Chuẩn hóa tiêu chí

| Thuộc tính | Giá trị |
|---|---|
| Kiểu | UserControl (một tab của FrmBanDoThichNghi) |
| Use case / chức năng phủ | UC13.2, RQ-05 |
| Kích thước thiết kế | 1060 × 560 px (vùng làm việc) |
| Mã nguồn | `FloodProject/Forms/UC13_14/UcChuanHoa.cs` (+ `.Designer.cs`, `.Demo.cs`) |

**Mục đích.** Đưa các lớp tiêu chí về thang điểm thống nhất (1–5 hoặc 0–1) bằng Phân loại lại theo bảng ngưỡng (Reclassify) hoặc chuẩn hóa tuyến tính Min–Max có xét chiều Lợi / Hại; xem trước và chỉnh bảng phân loại.

<p align="center"><img src="docs/screenshots/FrmBanDoThichNghi_Buoc2.png" width="900" alt="Chuẩn hóa tiêu chí (tab trong FrmBanDoThichNghi)"></p>
<p align="center"><i>Hình 3.50. Chuẩn hóa tiêu chí (tab trong FrmBanDoThichNghi)</i></p>

**Trường dữ liệu và control** (dấu * = bắt buộc; lấy theo bảng "Dữ liệu đầu vào" của SRS)

| STT | Trường | Control | Tên control | Bắt buộc | Điều kiện hợp lệ / ví dụ |
|---|---|---|---|---|---|
| 1 | Tiêu chí | ComboBox: 6 giá trị | cboTieuChi | Có |  |
| 2 | Phương pháp | TextBox (chỉ đọc) | txtPhuongPhap | Không | Lấy từ khai báo ở UC11 |
| 3 | Chiều tác động | TextBox (chỉ đọc) | txtChieu | Không | Lấy từ khai báo ở UC11 |
| 4 | Thang điểm | ComboBox: 1 – 5 / 0 – 1 | cboThang | Không |  |
| 5 | Lớp kết quả | TextBox (chỉ đọc) | txtKetQua | Không |  |
| 6 | Bảng phân loại (chỉnh khi xem trước) | Bảng nhập (DataGridView, cột Từ / Đến / Điểm) | dgvNguong | Không | Khoảng liên tục, không chồng lấn; điểm 1–5. VD: 0–15° → 5 (độ dốc) |

**Lưới, danh sách, biểu đồ**

| Tên control | Loại | Cột / nội dung | Ghi chú |
|---|---|---|---|
| dgvTieuChi | DataGridView | Mã; Tiêu chí; Trạng thái | Danh sách tiêu chí cần chuẩn hóa |
| dgvNguong | DataGridView | Từ (m); Đến (m); Điểm | Khoảng liên tục, không chồng lấn; điểm 1–5. VD: 0–15° → 5 (độ dốc) |
| picXem | Vùng xem trước (placeholder) |  |  |

**Nút lệnh**

| Nút | Tên control | Hành vi khi cài đặt chức năng |
|---|---|---|
| Chuẩn hóa tất cả | btnTatCa | Chuẩn hóa lần lượt mọi tiêu chí nhân tố |
| Xem trước | btnXemTruoc | Hiển thị lớp xem trước theo thang 1–5 hoặc 0–1 |
| Áp dụng | btnApDung | Tạo lớp tiêu chí chuẩn hóa: Reclassify hoặc Min–Max có xét chiều Lợi/Hại (RQ-05) |

**Thông báo và luồng thay thế** (lấy từ đặc tả use case)

| Vị trí | Nội dung thông báo / hành vi |
|---|---|
| Bước 2a | Bảng phân loại chồng lấn hoặc bỏ sót giá trị: thông báo lỗi. |
| Bước 3a | Min = Max (lớp hằng): cảnh báo không thể chuẩn hóa Min–Max. |

#### UcRangBuoc – Tạo ràng buộc

| Thuộc tính | Giá trị |
|---|---|
| Kiểu | UserControl (một tab của FrmBanDoThichNghi) |
| Use case / chức năng phủ | UC13.3, RQ-06 |
| Kích thước thiết kế | 1060 × 560 px (vùng làm việc) |
| Mã nguồn | `FloodProject/Forms/UC13_14/UcRangBuoc.cs` (+ `.Designer.cs`, `.Demo.cs`) |

**Mục đích.** Tạo từng lớp ràng buộc nhị phân (0 – loại trừ: vùng ngập lịch sử, hành lang sông < 100 m, độ dốc > 15°, vùng cấm; 1 – được xét) và nhân tích hợp thành lớp ràng buộc tổng hợp C_total = Π cj.

<p align="center"><img src="docs/screenshots/FrmBanDoThichNghi_Buoc3.png" width="900" alt="Tạo ràng buộc (tab trong FrmBanDoThichNghi)"></p>
<p align="center"><i>Hình 3.51. Tạo ràng buộc (tab trong FrmBanDoThichNghi)</i></p>

**Trường dữ liệu và control** (dấu * = bắt buộc; lấy theo bảng "Dữ liệu đầu vào" của SRS)

| STT | Trường | Control | Tên control | Bắt buộc | Điều kiện hợp lệ / ví dụ |
|---|---|---|---|---|---|
| 1 | Hành lang sông (m) | NumericUpDown (1–10000) | numHanhLang | Có | Hành lang sông 100 m; độ dốc 15° (theo SRS). VD: 100 |
| 2 | Độ dốc tối đa (°) | NumericUpDown (1–90) | numDoDoc | Không | Hành lang sông 100 m; độ dốc 15° (theo SRS). VD: 100 |
| 3 | Công thức | TextBox (chỉ đọc) | txtCongThuc | Không |  |
| 4 | Ô được xét (=1) | TextBox (chỉ đọc) | txtDuocXet | Không |  |
| 5 | Ô bị loại (=0) | TextBox (chỉ đọc) | txtBiLoai | Không |  |

**Lưới, danh sách, biểu đồ**

| Tên control | Loại | Cột / nội dung | Ghi chú |
|---|---|---|---|
| dgvRB | DataGridView | Tạo (hộp kiểm); Mã; Ràng buộc; Lớp nguồn; Điều kiện loại trừ (cj = 0); Trạng thái | Các tiêu chí ràng buộc: vùng ngập lịch sử, hành lang sông, độ dốc, vùng cấm |
| picCtotal | Vùng xem trước (placeholder) |  |  |

**Nút lệnh**

| Nút | Tên control | Hành vi khi cài đặt chức năng |
|---|---|---|
| Tạo ràng buộc | btnTao | Tạo từng lớp nhị phân cj và nhân thành C_total (RQ-06) |

**Thông báo và luồng thay thế** (lấy từ đặc tả use case)

| Vị trí | Nội dung thông báo / hành vi |
|---|---|
| Bước 2a | C_total toàn 0 (không còn ô được xét): cảnh báo, đề nghị xem lại ngưỡng ràng buộc. |

#### UcChongXep – Chồng xếp và bản đồ thích nghi

| Thuộc tính | Giá trị |
|---|---|
| Kiểu | UserControl (một tab của FrmBanDoThichNghi) |
| Use case / chức năng phủ | UC13.4, RQ-08 |
| Kích thước thiết kế | 1060 × 560 px (vùng làm việc) |
| Mã nguồn | `FloodProject/Forms/UC13_14/UcChongXep.cs` (+ `.Designer.cs`, `.Demo.cs`) |

**Mục đích.** Tính chỉ số thích nghi S = (Σ wi·xi) × Π cj bằng Map Algebra; phân S thành 4 mức (Rất phù hợp, Phù hợp, Ít phù hợp, Không phù hợp); hiển thị bản đồ thích nghi kèm chú giải và thống kê diện tích, tỷ lệ %.

<p align="center"><img src="docs/screenshots/FrmBanDoThichNghi_Buoc4.png" width="900" alt="Chồng xếp và bản đồ thích nghi (tab trong FrmBanDoThichNghi)"></p>
<p align="center"><i>Hình 3.52. Chồng xếp và bản đồ thích nghi (tab trong FrmBanDoThichNghi)</i></p>

**Trường dữ liệu và control** (dấu * = bắt buộc; lấy theo bảng "Dữ liệu đầu vào" của SRS)

| STT | Trường | Control | Tên control | Bắt buộc | Điều kiện hợp lệ / ví dụ |
|---|---|---|---|---|---|
| 1 | Trọng số | TextBox (chỉ đọc) | txtW | Không |  |
| 2 | Ngưỡng phân mức S | Bảng nhập (DataGridView, cột Mức / Từ / Đến) | dgvNguongS | Không (mặc định chia đều) | Tăng dần trong miền giá trị S. VD: ≥ 4,0: Rất phù hợp |

**Lưới, danh sách, biểu đồ**

| Tên control | Loại | Cột / nội dung | Ghi chú |
|---|---|---|---|
| dgvNguongS | DataGridView | Màu; Mức; Từ; Đến | Ngưỡng tăng dần trong miền giá trị S. VD: ≥ 4,0: Rất phù hợp |
| dgvDienTich | DataGridView | Màu; Mức thích nghi; Diện tích (ha); Tỷ lệ % | Diện tích và tỷ lệ % từng mức thích nghi |
| chtDienTich | Chart (cột) |  |  |

**Nút lệnh**

| Nút | Tên control | Hành vi khi cài đặt chức năng |
|---|---|---|
| Chỉnh hiển thị raster… | btnKyHieu | Mở FrmKyHieuRaster (UC04) để chỉnh dải màu / độ trong suốt |
| Chạy | btnChay | Tính S bằng Map Algebra, phân 4 mức, hiển thị bản đồ và thống kê diện tích (RQ-08) |
| Xem trên bản đồ | btnXemBanDo | Thêm / hiển thị lớp thích nghi trên bản đồ chính |

**Điều hướng minh họa** (đã nối sẵn để xem giao diện; chưa có xử lý nghiệp vụ)

| Điều khiển | Tên control | Mở / hiển thị |
|---|---|---|
| Chỉnh hiển thị raster… | btnKyHieu | FrmKyHieuRaster |

**Thông báo và luồng thay thế** (lấy từ đặc tả use case)

| Vị trí | Nội dung thông báo / hành vi |
|---|---|
| Bước 1a | Lớp tiêu chí không đồng nhất lưới hoặc thiếu lớp chuẩn hóa: thông báo, chỉ ra lớp lỗi, dừng. |
| Bước 2a | Trọng số chưa áp dụng hoặc CR ≥ 0,10: chặn chạy, đề nghị quay lại UC12. |

## 3.4.16. UC14 – Lựa chọn và xếp hạng phương án

| Tác nhân | Chức năng bao phủ | Quan hệ |
|---|---|---|
| ACT-02 | RQ-09, RQ-10 | Được UC15 «include»; được UC07, UC16 mở rộng |

**Giao diện thực hiện từng use case con**

| Mã | Use case con | Form / giao diện |
|---|---|---|
| UC14 | Lựa chọn và xếp hạng phương án | FrmLuaChonPhuongAn |

#### FrmLuaChonPhuongAn – Lựa chọn và xếp hạng phương án

| Thuộc tính | Giá trị |
|---|---|
| Kiểu | Cửa sổ công cụ không modal – chỉ mở một bản |
| Use case / chức năng phủ | UC14, RQ-09, RQ-10 |
| Kích thước thiết kế | 1140 × 660 px (vùng làm việc) |
| Mã nguồn | `FloodProject/Forms/UC13_14/FrmLuaChonPhuongAn.cs` (+ `.Designer.cs`, `.Demo.cs`) |
| Mở từ | FrmMain › Phân tích › Lựa chọn phương án… |

**Mục đích.** Trích xuất vùng ứng viên (mức Rất phù hợp hoặc S ≥ ngưỡng, diện tích tối thiểu), tính diện tích, điểm thích nghi trung bình, khoảng cách đến đường, số hộ dân trong bán kính phục vụ, độ dốc trung bình; xếp hạng và làm nổi bật phương án trên bản đồ.

<p align="center"><img src="docs/screenshots/FrmLuaChonPhuongAn.png" width="900" alt="FrmLuaChonPhuongAn"></p>
<p align="center"><i>Hình 3.53. FrmLuaChonPhuongAn</i></p>

**Trường dữ liệu và control** (dấu * = bắt buộc; lấy theo bảng "Dữ liệu đầu vào" của SRS)

| STT | Trường | Control | Tên control | Bắt buộc | Điều kiện hợp lệ / ví dụ |
|---|---|---|---|---|---|
| 1 | Mức / ngưỡng S | RadioButton + RadioButton + NumericUpDown (0–5) | rdoMuc, rdoNguong, numNguong | Có | Mức Rất phù hợp, hoặc S trong miền giá trị của bản đồ thích nghi \| Số thực > 0 (m²). VD: 5000 |
| 2 | Diện tích tối thiểu (m²) | NumericUpDown (1–100000000) | numDienTich | Không | Mức Rất phù hợp, hoặc S trong miền giá trị của bản đồ thích nghi \| Số thực > 0 (m²). VD: 5000 |
| 3 | Số phương án đề xuất | NumericUpDown (1–1000) | numSoPA | Có | Số nguyên ≥ 1. VD: 5 \| Số thực > 0 (m). VD: 2000 |
| 4 | Bán kính phục vụ (m) | NumericUpDown (1–100000) | numBanKinh | Không | Số nguyên ≥ 1. VD: 5 \| Số thực > 0 (m). VD: 2000 |
| 5 | Mã phương án | TextBox (chỉ đọc) | txtMa | Không |  |
| 6 | Diện tích | TextBox (chỉ đọc) | txtDT | Không |  |
| 7 | Điểm thích nghi TB | TextBox (chỉ đọc) | txtDiem | Không |  |
| 8 | Khoảng cách đến đường | TextBox (chỉ đọc) | txtKC | Không |  |
| 9 | Số hộ / nhà dân | TextBox (chỉ đọc) | txtHo | Không |  |
| 10 | Độ dốc trung bình | TextBox (chỉ đọc) | txtDoc | Không |  |
| 11 | Tâm vùng | TextBox (chỉ đọc) | txtTam | Không |  |

**Lưới, danh sách, biểu đồ**

| Tên control | Loại | Cột / nội dung | Ghi chú |
|---|---|---|---|
| dgvXepHang | DataGridView | Hạng; Mã PA; Diện tích (m²); Diện tích (ha); Điểm TN TB; KC đường (m); Số hộ / nhà trong 2.000 m; Độ dốc TB (°) | Bảng xếp hạng N phương án đầu; nhấp chọn dòng thì phóng đến và làm nổi bật phương án |
| picPA | Vùng xem trước (placeholder) |  |  |

**Nút lệnh**

| Nút | Tên control | Hành vi khi cài đặt chức năng |
|---|---|---|
| Phóng tới phương án | btnPhongTo | Phóng đến và làm nổi bật phương án đang chọn |
| Xác định phạm vi phục vụ (KK) | btnPhamVi | Chuyển sang UC16 |
| Xuất bảng xếp hạng (KK) | btnXuat | Chuyển sang UC07 |
| Đóng | btnDong | Đóng form |
| Chạy trích xuất | btnChay | Lọc ô đạt điều kiện, raster → polygon, loại mảnh nhỏ, tính chỉ tiêu, xếp hạng (RQ-09, RQ-10) |

**Điều hướng minh họa** (đã nối sẵn để xem giao diện; chưa có xử lý nghiệp vụ)

| Điều khiển | Tên control | Mở / hiển thị |
|---|---|---|
| Xác định phạm vi phục vụ (KK) | btnPhamVi | FrmPhamViPhucVu |
| Xuất bảng xếp hạng (KK) | btnXuat | FrmXuatBang |

**Thông báo và luồng thay thế** (lấy từ đặc tả use case)

| Vị trí | Nội dung thông báo / hành vi |
|---|---|
| Bước 2a | Ngưỡng ngoài miền giá trị S, diện tích hoặc số phương án ≤ 0: thông báo lỗi. |
| Bước 3a | Không có vùng nào thỏa mãn: thông báo, đề nghị hạ ngưỡng S hoặc diện tích tối thiểu. |
| Bước 5a | Số vùng ít hơn số phương án yêu cầu: hiển thị tất cả vùng có được, kèm thông báo. |

## 3.4.17. UC15 – So sánh kịch bản và phân tích độ nhạy (KK)

| Tác nhân | Chức năng bao phủ | Quan hệ |
|---|---|---|
| ACT-02 | RQ-11 (KK) | «include» UC13, UC14 |

**Giao diện thực hiện từng use case con**

| Mã | Use case con | Form / giao diện |
|---|---|---|
| UC15.1 | So sánh kịch bản | FrmSoSanhKichBan |
| UC15.2 | Phân tích độ nhạy | FrmSoSanhKichBan |

#### FrmSoSanhKichBan – So sánh kịch bản và phân tích độ nhạy

| Thuộc tính | Giá trị |
|---|---|
| Kiểu | Cửa sổ không modal |
| Use case / chức năng phủ | UC15.1, UC15.2, RQ-11 |
| Kích thước thiết kế | 1040 × 680 px (vùng làm việc) |
| Mã nguồn | `FloodProject/Forms/UC15_17/FrmSoSanhKichBan.cs` (+ `.Designer.cs`, `.Demo.cs`) |
| Mở từ | FrmMain › Phân tích › So sánh kịch bản (KK)…; FrmMain › Phân tích › Phân tích độ nhạy (KK)… |

**Mục đích.** So sánh diện tích từng mức thích nghi và thay đổi thứ hạng phương án giữa nhiều kịch bản trọng số; tự biến thiên trọng số tiêu chí chính ±10%, ±20% (chuẩn hóa lại các trọng số còn lại) để kiểm tra độ vững của phương án số 1.

<p align="center"><img src="docs/screenshots/FrmSoSanhKichBan_SoSanh.png" width="900" alt="FrmSoSanhKichBan – tab So sánh kịch bản"></p>
<p align="center"><i>Hình 3.54. FrmSoSanhKichBan – tab So sánh kịch bản</i></p>

<p align="center"><img src="docs/screenshots/FrmSoSanhKichBan_DoNhay.png" width="900" alt="FrmSoSanhKichBan – tab Phân tích độ nhạy"></p>
<p align="center"><i>Hình 3.55. FrmSoSanhKichBan – tab Phân tích độ nhạy</i></p>

**Trường dữ liệu và control** (dấu * = bắt buộc; lấy theo bảng "Dữ liệu đầu vào" của SRS)

| STT | Trường | Control | Tên control | Bắt buộc | Điều kiện hợp lệ / ví dụ |
|---|---|---|---|---|---|
| 1 | Tiêu chí chính | ComboBox: 6 giá trị | cboTieuChi | Có | Một tiêu chí nhân tố của kịch bản. VD: Khoảng cách đến đường |
| 2 | Mức biến thiên | Flow | flwMuc | Có | ±10 %, ±20 % (theo SRS). VD: −20 %, −10 %, +10 %, +20 % |
| 3 | −20 % | CheckBox | chkM20 | — |  |
| 4 | −10 % | CheckBox | chkM10 | — |  |
| 5 | +10 % | CheckBox | chkP10 | — |  |
| 6 | +20 % | CheckBox | chkP20 | — |  |

**Lưới, danh sách, biểu đồ**

| Tên control | Loại | Cột / nội dung | Ghi chú |
|---|---|---|---|
| lvKichBan | ListView | Kịch bản; Mã; Bản đồ thích nghi; Bảng xếp hạng | Danh sách kịch bản đã lưu; kịch bản chưa có kết quả sẽ được chạy UC13 + UC14 |
| dgvDienTich | DataGridView | Mức thích nghi; KB01 Cơ sở; KB02 Ưu tiên GT; KB03 Ưu tiên dân cư | So sánh diện tích từng mức giữa các kịch bản |
| chtSoSanh | Chart (cột) |  |  |
| dgvHang | DataGridView | Phương án; KB01; KB02; KB03; Biến động | Thay đổi thứ hạng phương án giữa các kịch bản |
| dgvTrongSo | DataGridView | Tiêu chí; Gốc; −20 %; −10 %; +10 %; +20 % | Trọng số từng tiêu chí ở mỗi mức; tiêu chí chính biến thiên, các tiêu chí còn lại tỷ lệ theo |
| dgvHangDN | DataGridView | Phương án; Gốc; −20 %; −10 %; +10 %; +20 % | Hạng của từng phương án ở mỗi mức biến thiên |

**Nút lệnh**

| Nút | Tên control | Hành vi khi cài đặt chức năng |
|---|---|---|
| Xuất bảng (KK) | btnXuat | Chuyển sang UC07 |
| Đóng | btnDong | Đóng form |
| So sánh | btnSoSanh | Hiển thị bảng / biểu đồ diện tích từng mức và thứ hạng phương án giữa các kịch bản |
| Chạy | btnChayDN | Với mỗi mức: đổi trọng số tiêu chí chính, chuẩn hóa lại các trọng số còn lại (tổng = 1), chạy lại UC13.4 và UC14 |

**Điều hướng minh họa** (đã nối sẵn để xem giao diện; chưa có xử lý nghiệp vụ)

| Điều khiển | Tên control | Mở / hiển thị |
|---|---|---|
| Xuất bảng (KK) | btnXuat | FrmXuatBang |

**Thông báo và luồng thay thế** (lấy từ đặc tả use case)

| Vị trí | Nội dung thông báo / hành vi |
|---|---|
| UC15.1 – 1a | Kịch bản chưa có kết quả: hệ thống chạy UC13 và UC14 cho kịch bản đó (include). |
| UC15.1 – 1b | Chọn ít hơn 2 kịch bản: thông báo cần ít nhất 2. |
| UC15.2 – 2a | Trọng số sau biến thiên < 0 hoặc > 1: bỏ mức đó, ghi chú trong kết quả. |

## 3.4.18. UC16 – Xác định phạm vi phục vụ (KK)

| Tác nhân | Chức năng bao phủ | Quan hệ |
|---|---|---|
| ACT-02 | RQ-12 (KK) | «extend» UC14 |

**Giao diện thực hiện từng use case con**

| Mã | Use case con | Form / giao diện |
|---|---|---|
| UC16 | Xác định phạm vi phục vụ (KK) | FrmPhamViPhucVu |

#### FrmPhamViPhucVu – Xác định phạm vi phục vụ

| Thuộc tính | Giá trị |
|---|---|
| Kiểu | Hộp thoại modal (ShowDialog) |
| Use case / chức năng phủ | UC16, RQ-12 |
| Kích thước thiết kế | 700 × 600 px (vùng làm việc) |
| Mã nguồn | `FloodProject/Forms/UC15_17/FrmPhamViPhucVu.cs` (+ `.Designer.cs`, `.Demo.cs`) |
| Mở từ | FrmLuaChonPhuongAn › Xác định phạm vi phục vụ (KK) |

**Mục đích.** Tạo vùng phục vụ của phương án trạm cứu hộ được chọn (vùng đệm bán kính hoặc mạng đường không ngập); tính số nhà dân / dân số được ứng cứu và so sánh phần diện tích tăng thêm với cơ sở hiện có (CoSoHienCo).

<p align="center"><img src="docs/screenshots/FrmPhamViPhucVu.png" width="716" alt="FrmPhamViPhucVu"></p>
<p align="center"><i>Hình 3.56. FrmPhamViPhucVu</i></p>

**Trường dữ liệu và control** (dấu * = bắt buộc; lấy theo bảng "Dữ liệu đầu vào" của SRS)

| STT | Trường | Control | Tên control | Bắt buộc | Điều kiện hợp lệ / ví dụ |
|---|---|---|---|---|---|
| 1 | Vùng đệm (Buffer) theo bán kính | RadioButton | rdoVungDem | Không |  |
| 2 | Theo mạng đường giao thông không ngập (cần Network Analyst) | RadioButton | rdoMangDuong | Không |  |
| 3 | Bán kính phục vụ (m) | NumericUpDown (0–100000) | numBanKinh | Có | Số thực > 0 (m). VD: 2000 |

**Lưới, danh sách, biểu đồ**

| Tên control | Loại | Cột / nội dung | Ghi chú |
|---|---|---|---|
| dgvKetQua | DataGridView | Chỉ tiêu; Phương án PA03; Cơ sở hiện có; Tăng thêm | Vùng phục vụ tạo lớp PhamViPhucVu; so sánh phần diện tích tăng thêm so với cơ sở hiện có |

**Nút lệnh**

| Nút | Tên control | Hành vi khi cài đặt chức năng |
|---|---|---|
| Xuất bảng (KK) | btnXuat | Chuyển sang UC07 |
| Chạy | btnChay | Tạo vùng phục vụ, tính số nhà dân / dân số, so sánh với CoSoHienCo (RQ-12) |
| Đóng | btnDong | Đóng form |

**Điều hướng minh họa** (đã nối sẵn để xem giao diện; chưa có xử lý nghiệp vụ)

| Điều khiển | Tên control | Mở / hiển thị |
|---|---|---|
| Xuất bảng (KK) | btnXuat | FrmXuatBang |

**Thông báo và luồng thay thế** (lấy từ đặc tả use case)

| Vị trí | Nội dung thông báo / hành vi |
|---|---|
| Bước 2a | Chọn theo mạng đường khi không có Network Analyst hoặc mạng đường: thông báo không khả dụng, đề nghị dùng vùng đệm. |
| Bước 2b | Bán kính ≤ 0: thông báo lỗi. |

## 3.4.19. UC17 – Xuất báo cáo quyết định

| Tác nhân | Chức năng bao phủ | Quan hệ |
|---|---|---|
| ACT-02 | RQ-13 | «include» UC07, UC10 |

**Giao diện thực hiện từng use case con**

| Mã | Use case con | Form / giao diện |
|---|---|---|
| UC17 | Xuất báo cáo quyết định | FrmKetQuaXuat, FrmXuatBaoCao |

#### FrmXuatBaoCao – Xuất báo cáo quyết định

| Thuộc tính | Giá trị |
|---|---|
| Kiểu | Hộp thoại modal (ShowDialog) |
| Use case / chức năng phủ | UC17, RQ-13 |
| Kích thước thiết kế | 820 × 620 px (vùng làm việc) |
| Mã nguồn | `FloodProject/Forms/UC15_17/FrmXuatBaoCao.cs` (+ `.Designer.cs`, `.Demo.cs`) |
| Mở từ | FrmMain › Báo cáo › Xuất báo cáo quyết định… |

**Mục đích.** Xuất hồ sơ báo cáo quyết định: bảng bộ tiêu chí, ma trận AHP, vector trọng số, CR, bảng thống kê diện tích thích nghi, bảng xếp hạng phương án (CSV/Excel) và bản đồ thích nghi / bản đồ phương án được chọn (PNG/PDF).

<p align="center"><img src="docs/screenshots/FrmXuatBaoCao.png" width="836" alt="FrmXuatBaoCao"></p>
<p align="center"><i>Hình 3.57. FrmXuatBaoCao</i></p>

**Trường dữ liệu và control** (dấu * = bắt buộc; lấy theo bảng "Dữ liệu đầu vào" của SRS)

| STT | Trường | Control | Tên control | Bắt buộc | Điều kiện hợp lệ / ví dụ |
|---|---|---|---|---|---|
| 1 | Phương án được chọn | ComboBox: PA03 – hạng 1 (4,62) / PA07 – hạng 2 (4,55) / PA01 – hạng 3 (4,48) / PA05 – hạng 4 (4,41) / PA02 – hạng 5 (4,36) | cboPhuongAn | Có | Một phương án trong bảng xếp hạng. VD: PA01 |
| 2 | Thư mục lưu | TextBox + Button | txtThuMuc, btnDuyet | Có | Thư mục ghi được. VD: D:\CuuHoLu\BaoCao |

**Lưới, danh sách, biểu đồ**

| Tên control | Loại | Cột / nội dung | Ghi chú |
|---|---|---|---|
| dgvThanhPhan | DataGridView | Xuất (hộp kiểm); Thành phần; Định dạng; Tệp đầu ra; Trạng thái | Danh sách thành phần báo cáo, mặc định chọn tất cả thành phần sẵn sàng |

**Nút lệnh**

| Nút | Tên control | Hành vi khi cài đặt chức năng |
|---|---|---|
| Chọn tất cả | btnChonTatCa | Chọn mọi thành phần sẵn sàng |
| Bỏ chọn | btnBoChon | Bỏ chọn mọi thành phần |
| Xuất | btnXuat | Xuất các bảng ra CSV/Excel (include UC07) và bản đồ ra PNG/PDF (include UC10) vào thư mục BaoCao |
| Đóng | btnDong | Đóng form |
| Duyệt… | btnDuyet | Chọn thư mục lưu |

**Điều hướng minh họa** (đã nối sẵn để xem giao diện; chưa có xử lý nghiệp vụ)

| Điều khiển | Tên control | Mở / hiển thị |
|---|---|---|
| Xuất | btnXuat | FrmKetQuaXuat |

**Thông báo và luồng thay thế** (lấy từ đặc tả use case)

| Vị trí | Nội dung thông báo / hành vi |
|---|---|
| Bước 2a | Thiếu kết quả của bước trước (chưa có bảng xếp hạng…): thông báo thành phần thiếu, đề nghị chạy use case tương ứng. |
| Bước 3a | Lỗi ghi tệp: thông báo lỗi, giữ các tệp đã xuất thành công. |
| Bước 4 | Hoàn tất: liệt kê các tệp đã tạo (FrmKetQuaXuat). |

*Giao diện dùng chung phủ UC17 nhưng được mô tả ở mục khác: FrmKetQuaXuat.*

## 3.4.20. Ma trận use case × giao diện

| Mã | Use case / use case con | Tác nhân | Giao diện thực hiện |
|---|---|---|---|
| UC01.1 | Tạo bản đồ mới | ACT-01 | FrmMain |
| UC01.2 | Mở tài liệu bản đồ | ACT-01 | FrmMain |
| UC01.3 | Lưu và lưu thành tệp khác | ACT-01 | FrmMain |
| UC02.1 | Phóng to, thu nhỏ, dịch chuyển, toàn cảnh | ACT-01 | FrmMain |
| UC02.2 | Xem tọa độ và đặt tỷ lệ bản đồ | ACT-01 | FrmMain |
| UC02.3 | Dùng bản đồ tổng quan – KK | ACT-01 | FrmBanDoTongQuan |
| UC03.1 | Thêm lớp vector hoặc raster | ACT-01 | FrmThemDuLieu, FrmCanhBaoCRS |
| UC03.2 | Quản lý lớp trên TOC | ACT-01 | FrmDoiTenLop, FrmTyLeHienThi |
| UC03.3 | Xem thông tin lớp | ACT-01 | FrmThongTinLop |
| UC04.1 | Thiết lập ký hiệu lớp vector | ACT-01 | FrmKyHieuVector |
| UC04.2 | Ghi nhãn đối tượng | ACT-01 | FrmNhanLop |
| UC04.3 | Hiển thị lớp raster | ACT-01 | FrmKyHieuRaster |
| UC05.1 | Xem bảng thuộc tính và liên kết Bảng – Bản đồ | ACT-01 | FrmBangThuocTinh |
| UC05.2 | Quản lý trường thuộc tính | ACT-01 | FrmBangThuocTinh, FrmThemTruong, FrmTinhHinhHoc |
| UC05.3 | Chỉnh sửa dữ liệu thuộc tính | ACT-01 | FrmBangThuocTinh, FrmSuaThuocTinh |
| UC06.1 | Truy vấn thuộc tính | ACT-01 | FrmTruyVanThuocTinh, FrmKetQuaTruyVan |
| UC06.2 | Truy vấn không gian và truy vấn kết hợp | ACT-01 | FrmTruyVanKhongGian, FrmKetQuaTruyVan |
| UC06.3 | Thống kê thuộc tính | ACT-01 | FrmThongKe |
| UC07 | Xuất bảng ra CSV/Excel (KK) | ACT-01 | FrmXuatBang, FrmKetQuaXuat |
| UC08.1 | Xem thông tin đối tượng | ACT-01 | FrmIdentify |
| UC08.2 | Vẽ đồ họa tạm thời | ACT-01 | FrmVeDoHoa |
| UC08.3 | Đo khoảng cách và diện tích | ACT-01 | FrmDoDac |
| UC09.1 | Quản lý phiên biên tập | ACT-01 | FrmMain, FrmBatDauBienTap |
| UC09.2 | Tạo đối tượng không gian mới | ACT-01 | FrmMain, FrmSuaThuocTinh |
| UC09.3 | Chỉnh sửa hình học và xóa đối tượng | ACT-01 | FrmMain |
| UC09.4 | Thực hiện phép toán hình học | ACT-01 | FrmPhepToanHinhHoc |
| UC10 | Trình bày và xuất bản đồ chuyên đề (KK) | ACT-01 | FrmMain, FrmKetQuaXuat, FrmThietLapTrangIn, FrmXuatBanDo |
| UC11.1 | Quản lý danh mục tiêu chí | ACT-02 | FrmQuanLyTieuChi, FrmTieuChi |
| UC11.2 | Thiết lập môi trường phân tích | ACT-02 | FrmMoiTruongPhanTich |
| UC11.3 | Lưu và mở kịch bản | ACT-02 | FrmLuuKichBan, FrmMoKichBan |
| UC12 | Xác định trọng số AHP | ACT-02 | FrmTrongSoAHP |
| UC13.1 | Tạo lớp tiêu chí | ACT-02 | UcTaoLopTieuChi, FrmBanDoThichNghi |
| UC13.2 | Chuẩn hóa tiêu chí | ACT-02 | UcChuanHoa, FrmBanDoThichNghi |
| UC13.3 | Tạo lớp ràng buộc tổng hợp | ACT-02 | UcRangBuoc, FrmBanDoThichNghi |
| UC13.4 | Chồng xếp và lập bản đồ thích nghi | ACT-02 | UcChongXep, FrmBanDoThichNghi |
| UC14 | Lựa chọn và xếp hạng phương án | ACT-02 | FrmLuaChonPhuongAn |
| UC15.1 | So sánh kịch bản | ACT-02 | FrmSoSanhKichBan |
| UC15.2 | Phân tích độ nhạy | ACT-02 | FrmSoSanhKichBan |
| UC16 | Xác định phạm vi phục vụ (KK) | ACT-02 | FrmPhamViPhucVu |
| UC17 | Xuất báo cáo quyết định | ACT-02 | FrmKetQuaXuat, FrmXuatBaoCao |

Tổng: **40 đơn vị use case** (34 use case con + 6 use case không chia nhỏ), mỗi đơn vị có ít nhất một giao diện.

## 3.4.21. Đối chiếu 42 chức năng NT / RQ

| Mã | Tên chức năng | Use case | Tác nhân | Giao diện thực hiện |
|---|---|---|---|---|
| NT-01 | Khung ứng dụng & Giấy phép | UC01 | ACT-01 | FrmMain, FrmKhoiDong |
| NT-02 | Mở, lưu tài liệu bản đồ | UC01 | ACT-01 | FrmMain |
| NT-03 | Điều hướng bản đồ | UC02 | ACT-01 | FrmMain |
| NT-04 | Tọa độ và tỷ lệ bản đồ | UC02 | ACT-01 | FrmMain |
| NT-05 | Bản đồ tổng quan (KK) | UC02 | ACT-01 | FrmBanDoTongQuan |
| NT-06 | Thêm lớp dữ liệu Vector | UC03 | ACT-01 | FrmThemDuLieu |
| NT-07 | Thêm lớp dữ liệu Raster | UC03 | ACT-01 | FrmThemDuLieu |
| NT-08 | Quản lý lớp trên TOC | UC03 | ACT-01 | FrmDoiTenLop, FrmTyLeHienThi |
| NT-09 | Thiết lập ký hiệu lớp Vector | UC04 | ACT-01 | FrmKyHieuVector |
| NT-10 | Ghi nhãn đối tượng (Labeling) | UC04 | ACT-01 | FrmNhanLop |
| NT-11 | Hiển thị lớp Raster | UC04 | ACT-01 | FrmKyHieuRaster |
| NT-12 | Thông tin lớp & Cảnh báo CRS | UC03 | ACT-01 | FrmCanhBaoCRS, FrmThongTinLop |
| NT-13 | Xem bảng thuộc tính | UC05 | ACT-01 | FrmBangThuocTinh |
| NT-14 | Liên kết hai chiều Bảng – Bản đồ | UC05 | ACT-01 | FrmBangThuocTinh |
| NT-15 | Quản lý trường thuộc tính | UC05 | ACT-01 | FrmBangThuocTinh, FrmThemTruong, FrmTinhHinhHoc |
| NT-16 | Chỉnh sửa dữ liệu thuộc tính | UC05 | ACT-01 | FrmBangThuocTinh, FrmSuaThuocTinh |
| NT-17 | Truy vấn thuộc tính | UC06 | ACT-01 | FrmTruyVanThuocTinh |
| NT-18 | Thống kê thuộc tính | UC06 | ACT-01 | FrmThongKe |
| NT-19 | Xuất bảng thuộc tính ra CSV/Excel (KK) | UC07 | ACT-01 | FrmXuatBang |
| NT-20 | Xem thông tin đối tượng (Identify) | UC08 | ACT-01 | FrmIdentify |
| NT-21 | Vẽ đồ họa tạm thời (Graphics) | UC08 | ACT-01 | FrmVeDoHoa |
| NT-22 | Đo đạc khoảng cách và diện tích | UC08 | ACT-01 | FrmDoDac |
| NT-23 | Quản lý phiên biên tập | UC09 | ACT-01 | FrmMain, FrmBatDauBienTap |
| NT-24 | Tạo đối tượng không gian mới | UC09 | ACT-01 | FrmMain, FrmSuaThuocTinh |
| NT-25 | Chỉnh sửa hình học đối tượng | UC09 | ACT-01 | FrmMain |
| NT-26 | Các phép toán hình học (Topology) | UC09 | ACT-01 | FrmPhepToanHinhHoc |
| NT-27 | Truy vấn không gian | UC06 | ACT-01 | FrmTruyVanKhongGian |
| NT-28 | Truy vấn kết hợp (Không gian + Thuộc tính) | UC06 | ACT-01 | FrmTruyVanKhongGian |
| NT-29 | Trình bày và xuất bản đồ chuyên đề (KK) | UC10 | ACT-01 | FrmMain, FrmThietLapTrangIn, FrmXuatBanDo |
| RQ-01 | Quản lý bộ tiêu chí (Criteria Manager) | UC11 | ACT-02 | FrmQuanLyTieuChi, FrmTieuChi, FrmLuuKichBan, FrmMoKichBan |
| RQ-02 | Thiết lập môi trường phân tích Raster | UC11 | ACT-02 | FrmMoiTruongPhanTich |
| RQ-03 | Tạo lớp Raster khoảng cách Euclide | UC13 | ACT-02 | UcTaoLopTieuChi, FrmBanDoThichNghi |
| RQ-04 | Chuyển đổi Vector sang Raster | UC13 | ACT-02 | UcTaoLopTieuChi, FrmBanDoThichNghi |
| RQ-05 | Chuẩn hóa các lớp tiêu chí (1–5 & 0–1) | UC13 | ACT-02 | UcChuanHoa, FrmBanDoThichNghi |
| RQ-06 | Tạo và tích hợp lớp ràng buộc Boolean | UC13 | ACT-02 | UcRangBuoc, FrmBanDoThichNghi |
| RQ-07 | Xác định trọng số bằng phương pháp AHP | UC12 | ACT-02 | FrmTrongSoAHP |
| RQ-08 | Chồng xếp có trọng số & Bản đồ thích nghi | UC13 | ACT-02 | UcChongXep, FrmBanDoThichNghi |
| RQ-09 | Trích xuất các vùng ứng viên (Candidate Zones) | UC14 | ACT-02 | FrmLuaChonPhuongAn |
| RQ-10 | Đánh giá đa chỉ tiêu và xếp hạng phương án | UC14 | ACT-02 | FrmLuaChonPhuongAn |
| RQ-11 | So sánh kịch bản & Phân tích độ nhạy (KK) | UC15 | ACT-02 | FrmSoSanhKichBan |
| RQ-12 | Xác định phạm vi phục vụ của trạm cứu hộ (KK) | UC16 | ACT-02 | FrmPhamViPhucVu |
| RQ-13 | Xuất báo cáo quyết định hoàn chỉnh | UC17 | ACT-02 | FrmXuatBaoCao |

Kết quả kiểm tra tự động (`tools/uigen/check_coverage.py`): thiếu **0** use case, thiếu **0** chức năng.

## 3.4.22. Phạm vi, giới hạn và bước tiếp theo

- **Đã làm**: toàn bộ giao diện (form, menu, thanh công cụ, hộp thoại, thông báo) cho 17 use case; điều hướng minh họa giữa các form; dữ liệu mẫu theo đúng giá trị trong SRS (CellSize 30 m, EPSG:3405, bán kính 2.000 m, diện tích tối thiểu 5.000 m², ngưỡng CR 0,10, thang Saaty 1/9…9, 4 mức thích nghi, biến thiên ±10 % / ±20 %).
- **Chưa làm (đúng yêu cầu)**: mọi xử lý nghiệp vụ – đọc/ghi .mxd, nạp lớp, truy vấn, biên tập, Map Algebra, AHP thật, xuất tệp. Số liệu AHP trong `FrmTrongSoAHP` được tính thật bằng script khi sinh dữ liệu mẫu để nhất quán (CR = 0,005 và 0,422), nhưng nút **Tính** chưa chạy.
- **Logic tối thiểu duy nhất**: khởi tạo giấy phép ArcGIS (`LicenseInitializer`) và ô chuyển vai trò (`FrmMain.SetRole`).
- **Ảnh chụp** lấy từ ứng dụng thật ở độ phân giải 2× (màn hình 200 %); form dùng Ax control cần ArcGIS Desktop 10.8 đã cấp phép.
- **Khi cài đặt chức năng**: xóa `X.Demo.cs`, viết xử lý vào `X.cs`; không nên chạy lại bộ sinh cho form đã sửa tay `X.Designer.cs`.

### Cách xem giao diện

```powershell
# Build (x86)
& "C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe" FloodProject.sln -p:Configuration=Debug
# Chạy ứng dụng: mở FloodProject\bin\Debug\FloodProject.exe, rồi dùng menu để mở từng form
# Sinh lại form / kiểm tra phủ use case / sinh lại báo cáo
python tools\uigen\build.py --strict
python tools\uigen\check_coverage.py
python tools\uigen\report.py
# Kiểm thử khói + chụp ảnh toàn bộ form; kiểm thử hành vi
powershell -NoProfile -STA -File tools\shots\shots.ps1
powershell -NoProfile -STA -File tools\shots\behavior.ps1
```
