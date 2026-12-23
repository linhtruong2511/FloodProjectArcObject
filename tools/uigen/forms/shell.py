"""Cửa sổ chính (UC01, UC02), form khởi động (NT-01) và bản đồ tổng quan (NT-05)."""
from dsl import *
from forms._icons import apply as apply_icons

# --------------------------------------------------------------------------- menu
MENU = Menu("menuMain", [
    M("mnuTep", "Tệp", [
        M("mnuMoi", "Mới", key="Ctrl+N"), M("mnuMo", "Mở…", key="Ctrl+O"), "-",
        M("mnuLuu", "Lưu", key="Ctrl+S"), M("mnuLuuThanh", "Lưu thành…"), "-",
        M("mnuThoat", "Thoát", key="Alt+F4")]),
    M("mnuBanDo", "Bản đồ", [
        M("mnuPhongTo", "Phóng to"), M("mnuThuNho", "Thu nhỏ"), M("mnuPan", "Dịch chuyển (Pan)"),
        M("mnuToanCanh", "Toàn cảnh"), M("mnuPhongToiLop", "Phóng tới lớp đang chọn"), "-",
        M("mnuQuayLai", "Phạm vi trước", key="Alt+Left", enabled=False),
        M("mnuTienToi", "Phạm vi sau", key="Alt+Right", enabled=False), "-",
        M("mnuTongQuan", "Bản đồ tổng quan (KK)")]),
    M("mnuDuLieu", "Dữ liệu", [
        M("mnuThemVector", "Thêm dữ liệu Vector…"), M("mnuThemRaster", "Thêm dữ liệu Raster…")]),
    M("mnuTruyVan", "Truy vấn", [
        M("mnuTVThuocTinh", "Theo thuộc tính…"), M("mnuTVViTri", "Theo vị trí…"),
        M("mnuTVKetHop", "Kết hợp thuộc tính + vị trí…"), "-", M("mnuThongKe", "Thống kê…"), "-",
        M("mnuChonHinh", "Chọn theo hình vẽ", [
            M("mnuChonDiem", "Theo điểm"), M("mnuChonChuNhat", "Theo hình chữ nhật"), M("mnuChonDaGiac", "Theo đa giác")]),
        M("mnuBoChon", "Bỏ chọn tất cả")]),
    M("mnuCongCu", "Công cụ", [
        M("mnuIdentify", "Xem thông tin đối tượng (Identify)"), M("mnuVeDoHoa", "Vẽ đồ họa tạm thời…"),
        M("mnuDoDac", "Đo khoảng cách / diện tích…"), "-",
        M("mnuTabBanDo", "Chế độ Bản đồ"), M("mnuTabTrangIn", "Chế độ Trang in (KK)")]),
    M("mnuBienTap", "Biên tập", [
        M("mnuBatDauBT", "Bắt đầu biên tập…"), M("mnuLuuBT", "Lưu biên tập"), M("mnuKetThucBT", "Kết thúc biên tập"),
        M("mnuHuyBT", "Hủy phiên biên tập"), "-",
        M("mnuUndo", "Hoàn tác (Undo)", key="Ctrl+Z"), M("mnuRedo", "Làm lại (Redo)", key="Ctrl+Y"), "-",
        M("mnuPhepToan", "Phép toán hình học…")]),
    M("mnuBaiToan", "Bài toán", [
        M("mnuQuanLyTieuChi", "Quản lý tiêu chí…"), M("mnuMoiTruong", "Môi trường phân tích…"), "-",
        M("mnuMoKichBan", "Mở kịch bản…"), M("mnuLuuKichBan", "Lưu kịch bản…"), "-",
        M("mnuTrongSo", "Xác định trọng số (AHP)…")]),
    M("mnuPhanTich", "Phân tích", [
        M("mnuThichNghi", "Xây dựng bản đồ thích nghi…"), M("mnuLuaChonPA", "Lựa chọn phương án…"), "-",
        M("mnuSoSanhKB", "So sánh kịch bản (KK)…"), M("mnuDoNhay", "Phân tích độ nhạy (KK)…")]),
    M("mnuBaoCao", "Báo cáo", [M("mnuXuatBaoCao", "Xuất báo cáo quyết định…")]),
    M("mnuTroGiup", "Trợ giúp", [M("mnuGioiThieu", "Giới thiệu")]),
])

# --------------------------------------------------------------------------- toolbar
TOOL_NAV = Tool("toolNav", [
    TB("tbMoi", "Mới", "Tạo bản đồ mới (Ctrl+N)"), TB("tbMo", "Mở", "Mở tài liệu bản đồ .mxd (Ctrl+O)"),
    TB("tbLuu", "Lưu", "Lưu tài liệu bản đồ (Ctrl+S)"), "-",
    TB("tbPhongTo", "Phóng to", "Phóng to (nhấp hoặc kéo khung chữ nhật)", check=True),
    TB("tbThuNho", "Thu nhỏ", "Thu nhỏ", check=True),
    TB("tbPan", "Pan", "Dịch chuyển bản đồ", check=True),
    TB("tbToanCanh", "Toàn cảnh", "Xem toàn bộ phạm vi (Full Extent)"),
    TB("tbPhongToiLop", "Phóng tới lớp", "Phóng tới lớp đang chọn trên TOC"),
    TB("tbQuayLai", "◀ Trước", "Quay lại phạm vi trước"), TB("tbTienToi", "Sau ▶", "Tiến tới phạm vi sau"), "-",
    TB("tbIdentify", "Identify", "Xem thông tin đối tượng", check=True),
    TB("tbDoDac", "Đo đạc", "Đo khoảng cách / diện tích"), TB("tbVeDoHoa", "Vẽ đồ họa", "Vẽ đồ họa tạm thời"),
    TDrop("tbChon", "Chọn", [
        M("tbChonDiem", "Theo điểm"), M("tbChonChuNhat", "Theo hình chữ nhật"), M("tbChonDaGiac", "Theo đa giác"),
        "-", M("tbBoChon", "Bỏ chọn tất cả")], "Chọn đối tượng theo hình vẽ"), "-",
    TDrop("tbThemDL", "Thêm dữ liệu", [M("tbThemVector", "Vector (.shp, .gdb)…"), M("tbThemRaster", "Raster (GeoTIFF, .gdb)…")],
          "Thêm lớp dữ liệu"),
    TB("tbTongQuan", "Tổng quan", "Mở cửa sổ bản đồ tổng quan (KK)"),
])

TOOL_EDIT = Tool("toolEdit", [
    TLabel("tlBienTap", "Biên tập:"), TB("tbBatDauBT", "Bắt đầu", "Bắt đầu phiên biên tập"),
    TB("tbLuuBT", "Lưu", "Lưu biên tập"), TB("tbKetThucBT", "Kết thúc", "Kết thúc phiên biên tập"),
    TB("tbHuyBT", "Hủy phiên", "Hủy phiên biên tập"), "-",
    TB("tbUndo", "Hoàn tác", "Undo"), TB("tbRedo", "Làm lại", "Redo"), "-",
    TLabel("tlLopDich", "Lớp đích:"), TCombo("cboLopDich", ["VungUngVien", "VungCam", "CoSoHienCo", "GiaoThong"], 130), "-",
    TB("tbTaoDiem", "Tạo điểm", "Số hóa điểm (trạm cứu hộ)"), TB("tbTaoDuong", "Tạo đường", "Số hóa đường (tuyến tiếp cận)"),
    TB("tbTaoVung", "Tạo vùng", "Số hóa vùng (vùng cấm / vùng ứng viên)"), "-",
    TB("tbChonDT", "Chọn", "Chọn đối tượng", check=True), TB("tbDiChuyen", "Di chuyển", "Di chuyển đối tượng"),
    TB("tbSuaDinh", "Sửa đỉnh", "Thêm / xóa / di chuyển đỉnh"), TB("tbXoaDT", "Xóa", "Xóa đối tượng"), "-",
    TB("tbPhepToan", "Phép toán hình học…", "Buffer, Intersect, Union, Difference, Cut"),
])

TOOL_LAYOUT = Tool("toolLayout", [
    TB("tbThietLapTrang", "Thiết lập trang in…", "Khổ giấy, hướng trang, tiêu đề"),
    TB("tbTieuDe", "Tiêu đề", "Thêm / sửa tiêu đề bản đồ"), TB("tbChuGiai", "Chú giải", "Thêm chú giải (Legend)"),
    TB("tbThuocTyLe", "Thước tỷ lệ", "Thêm thước tỷ lệ (ScaleBar)"), TB("tbMuiTenBac", "Mũi tên Bắc", "Thêm mũi tên chỉ hướng Bắc"), "-",
    TB("tbXuatBanDo", "Xuất bản đồ…", "Xuất ra PNG / JPG / PDF"),
])

apply_icons(TOOL_NAV, "image")
apply_icons(TOOL_EDIT, "image")
apply_icons(TOOL_LAYOUT, "both")

STATUS = Status("statusMain", [
    SL("slToaDo", "X: 585421.52   Y: 2325410.38", w=230, border=True),
    SL("slDonVi", "Đơn vị: Mét", w=100, border=True),
    SL("slNhanTyLe", "Tỷ lệ 1:"), SText("txtTyLe", "25000", w=80),
    SL("slThongBao", "Sẵn sàng", spring=True),
    SL("slCRS", "VN-2000 / UTM 48N (EPSG:3405)", w=210, border=True),
    SDrop("sdVaiTro", "Vai trò: Cán bộ quản lý", [
        M("mnuVaiTroGIS", "Chuyên viên GIS (ACT-01)", check=True),
        M("mnuVaiTroQL", "Cán bộ quản lý (ACT-02)", check=True, checked=True)], w=190),
])

CTX_TOC = Ctx("ctxToc", [
    M("mnuTocBatTat", "Bật / tắt hiển thị", check=True, checked=True), M("mnuTocDoiTen", "Đổi tên…"),
    M("mnuTocXoa", "Xóa lớp khỏi bản đồ"), "-",
    M("mnuTocTyLe", "Tỷ lệ hiển thị…"), M("mnuTocPhongToi", "Phóng tới lớp"), "-",
    M("mnuTocKyHieuV", "Ký hiệu lớp vector…"), M("mnuTocKyHieuR", "Ký hiệu lớp raster…"), M("mnuTocNhan", "Nhãn…"), "-",
    M("mnuTocBangTT", "Mở bảng thuộc tính"), "-",
    M("mnuTocThuocTinhV", "Thuộc tính lớp vector…"), M("mnuTocThuocTinhR", "Thuộc tính lớp raster…"),
])


def R(stmt, *reqs):
    return (stmt, list(reqs))


NAV = {
    # UC01 – hộp thoại chuẩn / thông báo
    "mnuMoi": "code:AskSaveBeforeNew()", "tbMoi": "code:AskSaveBeforeNew()",
    "mnuMo": "code:OpenMxdDialog()", "tbMo": "code:OpenMxdDialog()",
    "mnuLuu": "code:SaveMxd(false)", "tbLuu": "code:SaveMxd(false)", "mnuLuuThanh": "code:SaveMxd(true)",
    "mnuThoat": "code:Close()",
    # UC02
    "mnuTongQuan": "tool:FrmBanDoTongQuan", "tbTongQuan": "tool:FrmBanDoTongQuan",
    "mnuPhongToiLop": "code:Info(\"Hãy chọn một lớp trên TOC\")", "tbPhongToiLop": "code:Info(\"Hãy chọn một lớp trên TOC\")",
    # UC03
    "mnuThemVector": R("code:FormHub.ShowDialogForm(FrmThemDuLieu.Create(false), this)", "FrmThemDuLieu"),
    "tbThemVector": R("code:FormHub.ShowDialogForm(FrmThemDuLieu.Create(false), this)", "FrmThemDuLieu"),
    "mnuThemRaster": R("code:FormHub.ShowDialogForm(FrmThemDuLieu.Create(true), this)", "FrmThemDuLieu"),
    "tbThemRaster": R("code:FormHub.ShowDialogForm(FrmThemDuLieu.Create(true), this)", "FrmThemDuLieu"),
    "mnuTocDoiTen": "dlg:FrmDoiTenLop",
    "mnuTocXoa": "code:Ask(\"Gỡ lớp khỏi bản đồ? Dữ liệu nguồn sẽ không bị xóa.\", \"Xóa lớp\", MessageBoxButtons.YesNo)",
    "mnuTocTyLe": "dlg:FrmTyLeHienThi", "mnuTocPhongToi": "code:Info(\"Hãy chọn một lớp trên TOC\")",
    "mnuTocThuocTinhV": R("code:FormHub.ShowDialogForm(FrmThongTinLop.Create(false), this)", "FrmThongTinLop"),
    "mnuTocThuocTinhR": R("code:FormHub.ShowDialogForm(FrmThongTinLop.Create(true), this)", "FrmThongTinLop"),
    # UC04
    "mnuTocKyHieuV": "dlg:FrmKyHieuVector", "mnuTocKyHieuR": "dlg:FrmKyHieuRaster", "mnuTocNhan": "dlg:FrmNhanLop",
    # UC05
    "mnuTocBangTT": "win:FrmBangThuocTinh",
    # UC06
    "mnuTVThuocTinh": "tool:FrmTruyVanThuocTinh",
    "mnuTVViTri": R("code:FormHub.ShowForm(FrmTruyVanKhongGian.Create(false), this)", "FrmTruyVanKhongGian"),
    "mnuTVKetHop": R("code:FormHub.ShowForm(FrmTruyVanKhongGian.Create(true), this)", "FrmTruyVanKhongGian"),
    "mnuThongKe": "tool:FrmThongKe",
    # UC08
    "mnuIdentify": "tool:FrmIdentify", "tbIdentify": "tool:FrmIdentify",
    "mnuVeDoHoa": "tool:FrmVeDoHoa", "tbVeDoHoa": "tool:FrmVeDoHoa",
    "mnuDoDac": "tool:FrmDoDac", "tbDoDac": "tool:FrmDoDac",
    # UC09
    "mnuBatDauBT": "dlg:FrmBatDauBienTap", "tbBatDauBT": "dlg:FrmBatDauBienTap",
    "mnuKetThucBT": "code:AskEndEditing()", "tbKetThucBT": "code:AskEndEditing()",
    "mnuHuyBT": "code:Ask(\"Hủy phiên biên tập? Mọi thay đổi chưa lưu sẽ bị bỏ.\", \"Hủy phiên biên tập\", MessageBoxButtons.YesNo)",
    "tbHuyBT": "code:Ask(\"Hủy phiên biên tập? Mọi thay đổi chưa lưu sẽ bị bỏ.\", \"Hủy phiên biên tập\", MessageBoxButtons.YesNo)",
    "tbXoaDT": "code:Ask(\"Bạn có chắc muốn xóa đối tượng đã chọn không?\", \"Xóa đối tượng\", MessageBoxButtons.YesNo)",
    "tbTaoDiem": R("code:FormHub.ShowDialogForm(FrmSuaThuocTinh.Create(true), this)", "FrmSuaThuocTinh"),
    "tbTaoDuong": R("code:FormHub.ShowDialogForm(FrmSuaThuocTinh.Create(true), this)", "FrmSuaThuocTinh"),
    "tbTaoVung": R("code:FormHub.ShowDialogForm(FrmSuaThuocTinh.Create(true), this)", "FrmSuaThuocTinh"),
    "mnuPhepToan": "dlg:FrmPhepToanHinhHoc", "tbPhepToan": "dlg:FrmPhepToanHinhHoc",
    # UC10
    "mnuTabBanDo": "code:this.tabMain.SelectedTab = this.tpBanDo", "mnuTabTrangIn": "code:this.tabMain.SelectedTab = this.tpTrangIn",
    "tbThietLapTrang": "dlg:FrmThietLapTrangIn", "tbTieuDe": "dlg:FrmThietLapTrangIn", "tbChuGiai": "dlg:FrmThietLapTrangIn",
    "tbThuocTyLe": "dlg:FrmThietLapTrangIn", "tbMuiTenBac": "dlg:FrmThietLapTrangIn", "tbXuatBanDo": "dlg:FrmXuatBanDo",
    # UC11 – UC17
    "mnuQuanLyTieuChi": "dlg:FrmQuanLyTieuChi", "mnuMoiTruong": "dlg:FrmMoiTruongPhanTich",
    "mnuMoKichBan": "dlg:FrmMoKichBan", "mnuLuuKichBan": "dlg:FrmLuuKichBan", "mnuTrongSo": "dlg:FrmTrongSoAHP",
    "mnuThichNghi": "dlg:FrmBanDoThichNghi", "mnuLuaChonPA": "tool:FrmLuaChonPhuongAn",
    "mnuSoSanhKB": R("code:FormHub.ShowDialogForm(FrmSoSanhKichBan.Create(0), this)", "FrmSoSanhKichBan"),
    "mnuDoNhay": R("code:FormHub.ShowDialogForm(FrmSoSanhKichBan.Create(1), this)", "FrmSoSanhKichBan"),
    "mnuXuatBaoCao": "dlg:FrmXuatBaoCao",
    "mnuGioiThieu": "code:Info(\"Hệ thống GIS hỗ trợ lựa chọn vị trí trạm cứu hộ lũ lụt\\nPhiên bản giao diện 1.0 (chưa cài đặt chức năng)\")",
}

FRM_MAIN = FormSpec(
    "FrmMain", "Hệ thống GIS lựa chọn vị trí trạm cứu hộ lũ lụt – Bản đồ mới", (1280, 700),
    group="Shell", kind="main", ns="FloodProject", main_menu="menuMain",
    covers=["UC01.1", "UC01.2", "UC01.3", "UC02.1", "UC02.2", "NT-01", "NT-02", "NT-03", "NT-04",
            "UC10", "NT-29", "UC09.1", "UC09.2", "UC09.3", "NT-23", "NT-24", "NT-25"],
    purpose="Cửa sổ chính: menu Tệp/Bản đồ/Dữ liệu/Truy vấn/Công cụ/Biên tập/Bài toán/Phân tích/Báo cáo, thanh công cụ điều hướng "
            "và biên tập, TOC + menu chuột phải, vùng bản đồ / trang in, StatusStrip tọa độ - tỷ lệ - vai trò.",
    root=[
        MENU, TOOL_NAV, TOOL_EDIT, STATUS,
        Split("splitMain", [
            Panel("pnlToc", [
                Label("lblToc", "Bảng nội dung (TOC)", dock="Top", h=26, bold=True, autosize=False, align="MiddleLeft"),
                Ax("axTOCControl1", "toc", dock="Fill", ocx=True),
            ], dock="Fill"),
        ], [
            Tabs("tabMain", [
                Page("tpBanDo", "Bản đồ", [Ax("axMapControl1", "map", dock="Fill", ocx=True)]),
                Page("tpTrangIn", "Trang in (KK)", [TOOL_LAYOUT, Ax("axPageLayoutControl1", "layout", dock="Fill")]),
            ], dock="Fill"),
        ], dist=270, fixed="Panel1"),
    ],
    components=[CTX_TOC],
    nav=NAV,
    init=[
        "this.tbQuayLai.Enabled = false;",
        "this.tbTienToi.Enabled = false;",
        "this.cboLopDich.SelectedIndex = 0;",
        "this.axTOCControl1.OnMouseDown += this.axTOCControl1_OnMouseDown;",
        "this.mnuVaiTroGIS.Click += (s, e) => SetRole(Role.ChuyenVienGIS);",
        "this.mnuVaiTroQL.Click += (s, e) => SetRole(Role.CanBoQuanLy);",
    ],
    variants=[("ChuyenVienGIS", "FrmMain.CreateAs(false)"), ("CanBoQuanLy", "FrmMain.CreateAs(true)"),
              ("TrangIn", "FrmMain.CreateTab(1)"), ("MenuTOC", "FrmMain.CreateTocMenu()")],
)

# --------------------------------------------------------------------------- khởi động (NT-01)
FRM_KHOI_DONG = FormSpec(
    "FrmKhoiDong", "Khởi động", (520, 345), group="Shell", kind="dialog", border="None", added=True,
    covers=["NT-01"],
    purpose="Màn hình khởi động: báo tiến trình khởi tạo giấy phép ArcGIS + Spatial Analyst (NT-01) và hiển thị lỗi khi không có giấy phép.",
    messages=[("Lỗi giấy phép", "Không có giấy phép ArcGIS khả dụng (Engine/Basic/Standard/Advanced).")],
    root=[
        Panel("pnlBanner", [
            Label("lblTenHT", "HỆ THỐNG GIS LỰA CHỌN VỊ TRÍ TRẠM CỨU HỘ LŨ LỤT", dock="Fill", autosize=False,
                  align="MiddleCenter", color="White", bold=True, size=12),
        ], dock="Top", h=110, back="#1F4E79"),
        Panel("pnlTrangThai", [
            Fields("fldGiayPhep", [
                Row("Giấy phép ArcGIS", Label("lblGP", "Đã khởi tạo (Advanced)", color="#2E7D32")),
                Row("Spatial Analyst", Label("lblSA", "Đã cấp phép", color="#2E7D32")),
                Row("Phiên bản", Label("lblPB", "ArcObjects SDK 10.8 · .NET Framework 4.7.2")),
            ], lw=140, dock="Top"),
            Label("lblLoi", "Không có giấy phép ArcGIS khả dụng (Engine/Basic/Standard/Advanced). Ứng dụng sẽ đóng lại.",
                  dock="Top", h=36, autosize=False, color="#C62828"),
        ], dock="Top", h=150),
        Panel("pnlTienTrinh", [
            Progress("prgKhoiDong", 100, dock="Bottom", h=12),
            Buttons("pnlBtnLoi", right=[Btn("btnThuLai", "Thử lại", result="Retry"), Btn("btnThoat", "Thoát", result="Cancel")], h=40),
        ], dock="Fill"),
    ],
    init=["this.lblLoi.Visible = false;", "this.pnlBtnLoi.Visible = false;"],
    members='''public static FrmKhoiDong Create(bool loi)
        {
            var f = new FrmKhoiDong();
            if (loi)
            {
                f.lblGP.Text = "Chưa khởi tạo được";
                f.lblGP.ForeColor = System.Drawing.Color.FromArgb(198, 40, 40);
                f.lblSA.Text = "Không khả dụng";
                f.lblSA.ForeColor = System.Drawing.Color.FromArgb(198, 40, 40);
                f.lblLoi.Visible = true;
                f.pnlBtnLoi.Visible = true;
                f.prgKhoiDong.Value = 35;
            }
            return f;
        }''',
    variants=[("DangKhoiTao", "FrmKhoiDong.Create(false)"), ("Loi", "FrmKhoiDong.Create(true)")],
)

# --------------------------------------------------------------------------- bản đồ tổng quan (KK)
FRM_TONG_QUAN = FormSpec(
    "FrmBanDoTongQuan", "Bản đồ tổng quan", (360, 330), group="Shell", kind="tool",
    covers=["UC02.3", "NT-05"],
    purpose="Cửa sổ bản đồ tổng quan (KK): toàn cảnh dự án, khung chữ nhật đỏ là phạm vi đang xem; kéo khung hoặc nhấp để dịch bản đồ chính.",
    root=[
        Hint("lblGoiY", "Khung đỏ = phạm vi đang xem trên bản đồ chính. Kéo khung hoặc nhấp chuột để dịch bản đồ.",
             dock="Top", h=36, autosize=False),
        Panel("pnlTrangThai", [Label("lblPhamVi", "Phạm vi: toàn cảnh · Tỷ lệ 1:250000", dock="Fill", autosize=False, align="MiddleLeft")],
              dock="Bottom", h=24),
        Ax("axOverview", "map", dock="Fill"),
    ],
)

SPECS = [FRM_MAIN, FRM_KHOI_DONG, FRM_TONG_QUAN]
