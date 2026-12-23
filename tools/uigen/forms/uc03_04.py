"""UC03 Quản lý lớp dữ liệu, UC04 Thiết lập hiển thị lớp."""
from dsl import *
from forms._common import *

G = "UC03_04"

# ---------------------------------------------------------------------------------------- UC03
THEM_DU_LIEU = FormSpec(
    "FrmThemDuLieu", "Thêm dữ liệu", (640, None), group=G, kind="dialog", accept="btnOk", cancel="btnCancel",
    covers=["UC03.1", "NT-06", "NT-07"],
    purpose="Chọn nguồn dữ liệu Vector (.shp, lớp trong .gdb) hoặc Raster (GeoTIFF, Raster Dataset trong .gdb) để thêm vào bản đồ và TOC.",
    messages=[
        ("Bước 2a", "Không đọc được nguồn dữ liệu đã chọn. Vui lòng chọn tệp .shp, lớp trong .gdb, GeoTIFF hoặc Raster Dataset hợp lệ."),
        ("Bước 3a", "Lớp khác hệ tọa độ với bản đồ: hiển thị hộp thoại Cảnh báo hệ tọa độ (FrmCanhBaoCRS), vẫn thêm lớp."),
    ],
    root=[
        std_buttons("Thêm", "Hủy", "Kiểm tra nguồn hợp lệ, thêm lớp vào bản đồ và TOC, so sánh hệ tọa độ (NT-06, NT-07, NT-12)", ok_result="OK",
                    cancel_note="Hủy, không thêm lớp"),
        Group("grpLoai", "Loại dữ liệu", [Fields("fldLoai", [
            Row(None, Radio("rdoVector", "Vector (Shapefile .shp, Feature Class trong .gdb)", True)),
            Row(None, Radio("rdoRaster", "Raster (GeoTIFF, Raster Dataset trong .gdb)")),
        ])]),
        Group("grpNguon", "Nguồn dữ liệu", [Fields("fldNguon", [
            Row("Nguồn dữ liệu", [Text("txtNguon", w=360), Btn("btnDuyet", "Duyệt…", w=90, note="Mở hộp thoại chọn nguồn dữ liệu")],
                req=True, note=".shp, lớp trong .gdb, GeoTIFF hoặc Raster Dataset. VD: GiaoThong trong CuuHoLu_Nen.gdb"),
            Row("Kiểu nguồn", Combo("cboKieuNguon", ["Shapefile (.shp)", "Lớp trong File Geodatabase (.gdb)", "GeoTIFF (.tif)",
                                                        "Raster Dataset trong File Geodatabase"]), note="Lọc hộp thoại chọn dữ liệu"),
        ], lw=120)]),
        Group("grpLop", "Các lớp có trong nguồn (chọn lớp cần thêm)", [
            ListV("lvLop", [Col("Ten", "Tên lớp", w=170), Col("Loai", "Loại", w=90), Col("CRS", "Hệ tọa độ", w=250)], dock="Fill", checks=True,
                  note="Danh sách lớp tìm thấy trong nguồn; tick để thêm"),
        ], h=190),
    ],
    sample={"lvLop": [(["GiaoThong", "Polyline", CRS_MAP], True), (["ThuyHe", "Polyline", CRS_MAP], True),
                      (["DanCu", "Polygon", CRS_MAP], True), (["VungNgapLichSu", "Polygon", CRS_MAP], False),
                      (["RanhGioiNghienCuu", "Polygon", CRS_MAP], False), (["CoSoHienCo", "Point", "VN-2000 (EPSG:4756)"], False)]},
    init=["this.txtNguon.Text = @\"D:\\CuuHoLu\\CuuHoLu_Nen.gdb\";"],
    members='''public static FrmThemDuLieu Create(bool raster)
        {
            var f = new FrmThemDuLieu();
            f.rdoVector.Checked = !raster;
            f.rdoRaster.Checked = raster;
            f.Text = raster ? "Thêm dữ liệu Raster" : "Thêm dữ liệu Vector";
            if (raster)
            {
                f.cboKieuNguon.SelectedIndex = 2;
                f.lvLop.Items.Clear();
                f.lvLop.Items.Add(new ListViewItem(new string[] { "DEM_30m", "Raster (Float32)", "VN-2000 / UTM 48N (EPSG:3405)" }) { Checked = true });
                f.lvLop.Items.Add(new ListViewItem(new string[] { "DoDoc", "Raster (Float32)", "VN-2000 / UTM 48N (EPSG:3405)" }));
            }
            return f;
        }''',
    variants=[("Vector", "FrmThemDuLieu.Create(false)"), ("Raster", "FrmThemDuLieu.Create(true)")],
)

CANH_BAO_CRS = FormSpec(
    "FrmCanhBaoCRS", "Cảnh báo hệ tọa độ", (600, None), group=G, kind="dialog", accept="btnOk", cancel="btnOk",
    covers=["UC03.1", "NT-12"],
    purpose="Tự động cảnh báo khi lớp vừa thêm khác hệ tọa độ với bản đồ / các lớp hiện có; lớp vẫn được thêm.",
    messages=[("Nội dung", "Các lớp sau khác hệ tọa độ với bản đồ hiện tại. Lớp vẫn được thêm, nhưng cần chiếu lại về hệ phẳng trước khi phân tích.")],
    root=[
        Buttons("pnlBtn", right=[Btn("btnOk", "Đã hiểu", result="OK", note="Đóng cảnh báo")]),
        Hint("lblCanhBao", "⚠ Các lớp sau khác hệ tọa độ với bản đồ hiện tại. Lớp vẫn được thêm vào bản đồ, "
                           "nhưng cần chiếu lại về hệ tọa độ phẳng trước khi phân tích raster.",
             dock="Top", h=48, autosize=False, color="#B26A00"),
        Panel("pnlDs", [
            ListV("lvKhac", [Col("Lop", "Lớp", w=150), Col("CRSLop", "Hệ tọa độ của lớp", w=220), Col("CRSBD", "Hệ tọa độ bản đồ", w=220)],
                  dock="Fill", note="Danh sách lớp khác hệ tọa độ"),
        ], dock="Top", h=140, pad=(10, 0, 10, 0)),
        Panel("pnlKhong", [Check("chkKhongNhac", "Không nhắc lại trong phiên làm việc này", dock="Fill")], dock="Top", h=32, pad=(10, 4, 10, 0)),
    ],
    sample={"lvKhac": [["CoSoHienCo", "VN-2000 (EPSG:4756)", CRS_MAP], ["DanCu_OSM", "WGS 84 (EPSG:4326)", CRS_MAP]]},
)

DOI_TEN_LOP = FormSpec(
    "FrmDoiTenLop", "Đổi tên lớp", (420, None), group=G, kind="dialog", accept="btnOk", cancel="btnCancel",
    covers=["UC03.2", "NT-08"],
    purpose="Đổi tên hiển thị của lớp trên TOC (không đổi tên dữ liệu nguồn).",
    messages=[("Kiểm tra", "Tên lớp không được để trống.")],
    root=[
        std_buttons("Đổi tên", "Hủy", "Đổi tên lớp trên TOC và vẽ lại chú giải", ok_result="OK", cancel_note="Hủy, giữ tên cũ"),
        Fields("fldTen", [
            Row("Tên hiện tại", Text("txtTenCu", "GiaoThong", readonly=True)),
            Row("Tên lớp mới", Text("txtTenMoi", "Đường giao thông"), req=True, note="Không rỗng. VD: Đường giao thông"),
        ], lw=110),
    ],
)

TY_LE_HIEN_THI = FormSpec(
    "FrmTyLeHienThi", "Tỷ lệ hiển thị của lớp", (460, None), group=G, kind="dialog", accept="btnOk", cancel="btnCancel",
    covers=["UC03.2", "NT-08"],
    purpose="Đặt tỷ lệ hiển thị tối thiểu / tối đa của lớp trên bản đồ.",
    messages=[("Bước 2b", "Tỷ lệ tối thiểu phải lớn hơn hoặc bằng tỷ lệ tối đa (theo mẫu số 1:n). Không lưu thay đổi.")],
    root=[
        std_buttons("Áp dụng", "Hủy", "Kiểm tra tối thiểu ≥ tối đa theo mẫu số, lưu và vẽ lại", ok_result="OK", cancel_note="Hủy"),
        Group("grpTyLe", "Phạm vi tỷ lệ hiển thị", [Fields("fldTyLe", [
            Row(None, Radio("rdoMoiTyLe", "Hiển thị ở mọi tỷ lệ")),
            Row(None, Radio("rdoKhoang", "Chỉ hiển thị trong khoảng tỷ lệ", True)),
            Row("Tối thiểu (xa nhất)  1 :", Num("numToiThieu", 100000, 1, 100000000, w=140), note="Số nguyên dương; tối thiểu ≥ tối đa theo mẫu số 1:n. VD: 1:100000"),
            Row("Tối đa (gần nhất)  1 :", Num("numToiDa", 5000, 1, 100000000, w=140), note="Số nguyên dương. VD: 1:5000"),
        ], lw=170)]),
    ],
)

THONG_TIN_LOP = FormSpec(
    "FrmThongTinLop", "Thuộc tính lớp", (560, 560), group=G, kind="dialog", accept="btnOk", cancel="btnOk",
    covers=["UC03.3", "NT-12"],
    purpose="Hiển thị thông tin lớp: loại hình học, số đối tượng, phạm vi, hệ tọa độ (vector); số hàng, cột, kích thước ô, NoData (raster).",
    messages=[("Cảnh báo", "Lớp khác hệ tọa độ với bản đồ — hiển thị dòng cảnh báo màu cam ở cuối form.")],
    root=[
        Buttons("pnlBtn", right=[Btn("btnOk", "Đóng", result="OK", note="Đóng cửa sổ")], h=46),
        Group("grpChung", "Thông tin chung", [Fields("fldChung", [
            Row("Tên lớp", Text("txtTen", "DanCu", readonly=True)),
            Row("Nguồn dữ liệu", Text("txtNguon", r"D:\CuuHoLu\CuuHoLu_Nen.gdb\DanCu", readonly=True)),
        ], lw=120)]),
        Group("grpVector", "Lớp vector", [Fields("fldVector", [
            Row("Loại hình học", Text("txtHinhHoc", "Polygon (đa giác)", readonly=True)),
            Row("Số đối tượng", Text("txtSoDT", "12.458", readonly=True)),
            Row("X nhỏ nhất", Text("txtXmin", "560120,50", readonly=True), "X lớn nhất", Text("txtXmax", "612884,70", readonly=True)),
            Row("Y nhỏ nhất", Text("txtYmin", "2301004,20", readonly=True), "Y lớn nhất", Text("txtYmax", "2350120,90", readonly=True)),
        ], cols=4, lw=120, lw2=100)]),
        Group("grpRaster", "Lớp raster", [Fields("fldRaster", [
            Row("Số hàng", Text("txtHang", "1.640", readonly=True), "Số cột", Text("txtCot", "1.850", readonly=True)),
            Row("Kích thước ô", Text("txtOLuoi", "30 × 30 m", readonly=True), "Giá trị NoData", Text("txtNoData", "-9999", readonly=True)),
            Row("Kiểu điểm ảnh", Text("txtKieu", "Float32, 1 băng", readonly=True), "Đơn vị", Text("txtDonVi", "Mét", readonly=True)),
        ], cols=4, lw=120, lw2=100)]),
        Group("grpCRS", "Hệ tọa độ", [Fields("fldCRS", [
            Row("Hệ tọa độ lớp", Text("txtCRS", CRS_MAP, readonly=True)),
            Row("Hệ tọa độ bản đồ", Text("txtCRSBD", CRS_MAP, readonly=True)),
            Row(None, Label("lblCRSCanhBao", "⚠ Lớp khác hệ tọa độ với bản đồ.", color="#B26A00")),
        ], lw=140)]),
    ],
    init=["this.lblCRSCanhBao.Visible = false;"],
    members='''public static FrmThongTinLop Create(bool raster)
        {
            var f = new FrmThongTinLop();
            f.grpVector.Visible = !raster;
            f.grpRaster.Visible = raster;
            f.Text = raster ? "Thuộc tính lớp raster" : "Thuộc tính lớp vector";
            if (raster)
            {
                f.txtTen.Text = "DEM_30m";
                f.txtNguon.Text = @"D:\\CuuHoLu\\CuuHoLu_Nen.gdb\\DEM_30m";
                f.ClientSize = new System.Drawing.Size(f.ClientSize.Width, f.ClientSize.Height - f.grpVector.Height);
            }
            else
            {
                f.ClientSize = new System.Drawing.Size(f.ClientSize.Width, f.ClientSize.Height - f.grpRaster.Height);
            }
            return f;
        }''',
    variants=[("Vector", "FrmThongTinLop.Create(false)"), ("Raster", "FrmThongTinLop.Create(true)")],
)

# ---------------------------------------------------------------------------------------- UC04
KY_HIEU_VECTOR = FormSpec(
    "FrmKyHieuVector", "Ký hiệu lớp vector", (700, None), group=G, kind="dialog", accept="btnOk", cancel="btnCancel",
    covers=["UC04.1", "NT-09"],
    purpose="Thiết lập ký hiệu lớp vector: Ký hiệu đơn, Giá trị duy nhất (loại đất, cấp đường OSM) hoặc Phân cấp (diện tích ngập, dân số).",
    messages=[("Bước 2a", "Kiểu Phân cấp chỉ nhận trường số. Vui lòng chọn trường số (ví dụ: DienTichNgap, DanSo).")],
    root=[
        std_buttons("Áp dụng", "Đóng", "Vẽ lại lớp theo ký hiệu mới và cập nhật chú giải trên TOC (NT-09)", left=[Btn("btnDatLai", "Đặt lại", note="Khôi phục ký hiệu mặc định")]),
        Group("grpKieu", "Kiểu ký hiệu", [Fields("fldKieu", [
            Row(None, [Radio("rdoDon", "Ký hiệu đơn (Simple)"), Radio("rdoGiaTri", "Giá trị duy nhất (Unique Value)", True),
                       Radio("rdoPhanCap", "Phân cấp (Class Breaks)")], req=True, note="Đơn / Giá trị duy nhất / Phân cấp"),
        ])]),
        Group("grpThietLap", "Thiết lập", [Fields("fldThietLap", [
            Row("Trường ký hiệu", Combo("cboTruong", ["LoaiDuong", "LoaiDat", "DienTichNgap_ha", "DanSo"]), req=True,
                note="Trường của lớp; Phân cấp chỉ nhận trường số; không bắt buộc với Ký hiệu đơn. VD: LoaiDuong"),
            Row("Số lớp", Num("numSoLop", 4, 2, 10, w=80), "Phương pháp", Combo("cboPhuongPhap", ["Khoảng đều", "Quantile", "Natural Breaks (Jenks)"]),
                req=True, note="Số nguyên 2–10 (đề xuất); chỉ với Phân cấp"),
            Row("Bảng màu", Combo("cboBangMau", ["Xanh lục → Đỏ", "Xanh dương → Đỏ", "Cam", "Xám"])),
            Row("Màu / cỡ ký hiệu đơn", [Btn("btnMau", "", w=60, back="#2E75B6", note="Chọn màu ký hiệu (Color picker)"),
                                         Label("lblCo", "Độ rộng nét / cỡ điểm:"), Num("numCo", 2, 1, 40, w=70)]),
        ], cols=4, lw=130, lw2=110)]),
        Group("grpXemTruoc", "Xem trước danh sách ký hiệu", [
            Grid("dgvKyHieu", [Col("Mau", "Màu", w=25), Col("GiaTri", "Giá trị / khoảng", w=100), Col("Nhan", "Nhãn", w=100), Col("SoDT", "Số đối tượng", w=60)],
                 dock="Fill", note="Danh sách ký hiệu theo kiểu đã chọn"),
        ], h=200),
    ],
    sample={"dgvKyHieu": [["#1A9850", "primary", "Đường cấp 1", "412"], ["#91CF60", "secondary", "Đường cấp 2", "1.208"],
                          ["#FEE08B", "tertiary", "Đường cấp 3", "3.540"], ["#D73027", "residential", "Đường nội thị", "9.871"]]},
    init=["FormHub.PaintSwatches(this.dgvKyHieu, 0);"],
)

NHAN_LOP = FormSpec(
    "FrmNhanLop", "Ghi nhãn đối tượng", (520, None), group=G, kind="dialog", accept="btnOk", cancel="btnCancel",
    covers=["UC04.2", "NT-10"],
    purpose="Bật/tắt nhãn theo trường được chọn (tên xã, tên đường, mã phương án trạm cứu hộ); tùy chỉnh phông chữ, cỡ chữ, màu sắc.",
    messages=[("Bước 2a", "Tắt nhãn: ẩn nhãn của lớp trên bản đồ.")],
    root=[
        std_buttons("Áp dụng", "Đóng", "Hiển thị nhãn trên bản đồ (NT-10)"),
        Panel("pnlBat", [Check("chkBatNhan", "Hiển thị nhãn cho lớp này", True, dock="Fill")], dock="Top", h=34, pad=(14, 6, 10, 0)),
        Group("grpNhan", "Thiết lập nhãn", [Fields("fldNhan", [
            Row("Trường nhãn", Combo("cboTruongNhan", ["TenXa", "TenDuong", "MaPhuongAn"]), req=True, note="Trường của lớp, bắt buộc khi bật nhãn. VD: TenXa"),
            Row("Phông chữ", Combo("cboPhong", ["Times New Roman", "Arial", "Segoe UI", "Tahoma"]), note="Không bắt buộc. VD: Times New Roman"),
            Row("Cỡ chữ", Num("numCoChu", 10, 6, 72, w=80), "Kiểu", [Check("chkDam", "Đậm"), Check("chkNghieng", "Nghiêng")], note="Cỡ chữ 6–72 (đề xuất)"),
            Row("Màu chữ", [Btn("btnMauChu", "", w=60, back="Black", note="Chọn màu chữ (Color picker)")], note="Không bắt buộc. VD: đen"),
        ], cols=4, lw=100, lw2=60)]),
        Group("grpXemTruoc", "Xem trước", [Picture("picXemTruoc", "Xã Hồng Hà · Xã Thượng Cát · Đường Quốc lộ 70", dock="Fill")], h=110),
    ],
)

KY_HIEU_RASTER = FormSpec(
    "FrmKyHieuRaster", "Hiển thị lớp raster", (700, None), group=G, kind="dialog", accept="btnOk", cancel="btnCancel",
    covers=["UC04.3", "NT-11"],
    purpose="Hiển thị raster dạng Kéo giãn theo dải màu (Stretch: DEM, khoảng cách Euclide) hoặc Phân lớp màu theo khoảng giá trị (Classify: bản đồ thích nghi), chỉnh độ trong suốt.",
    messages=[("Bước 2a", "Độ trong suốt phải nằm trong khoảng 0–100 (%).")],
    root=[
        std_buttons("Áp dụng", "Đóng", "Vẽ lại lớp raster (NT-11)"),
        Group("grpKieu", "Kiểu hiển thị", [Fields("fldKieu", [
            Row(None, [Radio("rdoStretch", "Kéo giãn (Stretch) – DEM, khoảng cách Euclide"), Radio("rdoClassify", "Phân lớp (Classify) – bản đồ thích nghi", True)],
                req=True, note="Stretch / Classify"),
        ])]),
        Group("grpThietLap", "Thiết lập", [Fields("fldThietLap", [
            Row("Dải màu", Combo("cboDaiMau", ["Xanh lục → Vàng → Đỏ", "Địa hình", "Xám", "Cầu vồng"]), req=True),
            Row("Số lớp", Num("numSoLop", 4, 2, 10, w=80), "Phương pháp", Combo("cboPhuongPhap", ["Khoảng đều", "Quantile", "Natural Breaks (Jenks)"]),
                req=True, note="Số nguyên 2–10 (đề xuất), chỉ với Classify"),
            Row("Độ trong suốt (%)", Num("numTrongSuot", 30, 0, 100, w=80), note="0–100 (%). VD: 30"),
            Row(None, Track("trkTrongSuot", 0, 100, 30), h=50),
        ], cols=4, lw=130, lw2=110)]),
        Group("grpXemTruoc", "Xem trước", [
            Grid("dgvPhanLop", [Col("Mau", "Màu", w=25), Col("Tu", "Từ", w=60), Col("Den", "Đến", w=60), Col("Nhan", "Nhãn", w=100)], dock="Fill",
                 ro=False, note="Bảng khoảng giá trị / màu khi phân lớp"),
        ], h=190),
    ],
    sample={"dgvPhanLop": [["#D73027", "0,00", "2,00", "Không phù hợp"], ["#FEE08B", "2,00", "3,00", "Ít phù hợp"],
                          ["#A6D96A", "3,00", "4,00", "Phù hợp"], ["#1A9850", "4,00", "5,00", "Rất phù hợp"]]},
    init=["FormHub.PaintSwatches(this.dgvPhanLop, 0);"],
)

SPECS = [THEM_DU_LIEU, CANH_BAO_CRS, DOI_TEN_LOP, TY_LE_HIEN_THI, THONG_TIN_LOP, KY_HIEU_VECTOR, NHAN_LOP, KY_HIEU_RASTER]
