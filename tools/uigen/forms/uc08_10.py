"""UC08 Khảo sát và đo đạc, UC09 Biên tập dữ liệu không gian, UC10 Trình bày và xuất bản đồ chuyên đề."""
from dsl import *
from forms._common import *

G = "UC08_10"

# ---------------------------------------------------------------------------------------- UC08
IDENTIFY = FormSpec(
    "FrmIdentify", "Xem thông tin đối tượng (Identify)", (440, 600), group=G, kind="tool", cancel=None,
    covers=["UC08.1", "NT-20"],
    purpose="Nhấp lên bản đồ để xem toàn bộ thuộc tính các đối tượng tại vị trí đó (theo lớp đang chọn hoặc tất cả các lớp); đối tượng được nhấp nháy trên bản đồ.",
    messages=[("Bước 2a", "Không có đối tượng tại vị trí nhấp: thông báo \"Không có đối tượng\".")],
    root=[
        Fields("fldPhamVi", [
            Row("Phạm vi", Combo("cboPhamVi", ["Lớp đang chọn", "Tất cả các lớp"], 1), req=True, note="Lớp đang chọn / Tất cả các lớp. VD: Tất cả các lớp"),
            Row(None, Check("chkNhapNhay", "Nhấp nháy đối tượng trên bản đồ", True)),
        ], lw=90, dock="Top"),
        Status("statusId", [SL("slKetQua", "3 đối tượng tại (585421.5 ; 2325410.4)", spring=True)]),
        Split("splitId", [Group("grpDs", "Đối tượng tìm thấy", [Tree("tvDoiTuong", dock="Fill")], dock="Fill")],
              [Group("grpTT", "Thuộc tính", [Grid("dgvThuocTinh", [Col("Truong", "Trường", w=40), Col("GiaTri", "Giá trị", w=60)], dock="Fill",
                                                   note="Toàn bộ thuộc tính của đối tượng đang chọn trong cây")], dock="Fill")],
              orient="H", dist=190),
    ],
    sample={"tvDoiTuong": [("DanCu", [("Xã Hồng Hà (OBJECTID 1)", [])]), ("VungNgapLichSu", [("Ngập Yagi 09/2024 (OBJECTID 7)", [])]),
                           ("GiaoThong", [("Quốc lộ 70 (OBJECTID 112)", [])])],
            "dgvThuocTinh": [["OBJECTID", "1"], ["MaXa", "X001"], ["TenXa", "Hồng Hà"], ["LoaiDat", "Đất ở"], ["SoHo", "412"], ["DienTich_ha", "128,40"],
                             ["DoSauTB_m", "1,2"]]},
)

VE_DO_HOA = FormSpec(
    "FrmVeDoHoa", "Vẽ đồ họa tạm thời", (330, 480), group=G, kind="tool",
    covers=["UC08.2", "NT-21"],
    purpose="Vẽ điểm, đường, vùng, hình chữ nhật, hình tròn bằng chuột làm đồ họa đánh dấu tạm thời trên bản đồ; xóa một phần hoặc toàn bộ đồ họa (chỉ tồn tại trong phiên làm việc).",
    messages=[("Hậu điều kiện", "Đồ họa tạm thời chỉ tồn tại trong phiên làm việc, không ghi vào dữ liệu.")],
    root=[
        Buttons("pnlBtn", right=[Btn("btnDong", "Đóng", result="Cancel")],
                left=[Btn("btnXoaChon", "Xóa đã chọn", w=100, note="Xóa đồ họa đang chọn trong danh sách"),
                      Btn("btnXoaTatCa", "Xóa tất cả", w=90, note="Xóa toàn bộ đồ họa tạm thời")]),
        Group("grpKieu", "Kiểu đồ họa", [Fields("fldKieu", [
            Row(None, Radio("rdoDiem", "Điểm")), Row(None, Radio("rdoDuong", "Đường")), Row(None, Radio("rdoVung", "Vùng (đa giác)", True)),
            Row(None, Radio("rdoChuNhat", "Hình chữ nhật")), Row(None, Radio("rdoTron", "Hình tròn")),
        ], pad=(10, 4, 10, 4))], note="Điểm / đường / vùng / chữ nhật / tròn"),
        Group("grpKieuDang", "Hiển thị", [Fields("fldKieuDang", [
            Row("Màu", Btn("btnMau", "", w=60, back="#E53935", note="Chọn màu đồ họa")), Row("Độ rộng nét", Num("numNet", 2, 1, 20, w=70)),
        ], lw=90)]),
        Group("grpDs", "Đồ họa đã vẽ", [ListBox("lstDoHoa", ["1. Vùng – 4 đỉnh", "2. Tròn – bán kính 500 m", "3. Điểm"], dock="Fill")], dock="Fill"),
    ],
    init=["this.lstDoHoa.SelectedIndex = 0;"],
)

DO_DAC = FormSpec(
    "FrmDoDac", "Đo khoảng cách và diện tích", (360, 470), group=G, kind="tool",
    covers=["UC08.3", "NT-22"],
    purpose="Đo khoảng cách hai điểm, chiều dài tuyến cơ động cứu hộ, diện tích vùng ngập / vùng ứng viên vẽ trên bản đồ; chuyển đổi linh hoạt đơn vị (m, km, m², ha).",
    messages=[("Bước 2a", "Đo diện tích với ít hơn 3 điểm: thông báo cần ít nhất 3 điểm.")],
    root=[
        Buttons("pnlBtn", right=[Btn("btnDong", "Đóng", result="Cancel")], left=[Btn("btnXoa", "Xóa kết quả", w=100, note="Xóa các điểm và kết quả đo")]),
        Hint("lblHuongDan", "Nhấp các điểm trên bản đồ; nhấp đúp để kết thúc.", dock="Top", h=26, autosize=False, margin=(10, 4, 0, 0)),
        Group("grpCongCu", "Công cụ đo", [Fields("fldCongCu", [
            Row(None, Radio("rdoKhoangCach", "Đo khoảng cách / chiều dài tuyến", True)), Row(None, Radio("rdoDienTich", "Đo diện tích")),
        ], pad=(10, 4, 10, 4))]),
        Group("grpDonVi", "Đơn vị", [Fields("fldDonVi", [
            Row("Chiều dài", Combo("cboDonViDai", ["m", "km"], 1, w=100), req=True, note="m, km (khoảng cách). VD: km"),
            Row("Diện tích", Combo("cboDonViDT", ["m²", "ha"], 1, w=100), req=True, note="m², ha (diện tích). VD: ha"),
        ], lw=90)]),
        Group("grpKetQua", "Kết quả", [Fields("fldKetQua", [
            Row("Đoạn cuối", Text("txtDoanCuoi", "0,15 km", readonly=True)), Row("Tổng chiều dài", Text("txtTongDai", "1,28 km", readonly=True)),
            Row("Diện tích", Text("txtDienTich", "12,48 ha", readonly=True)),
        ], lw=100)]),
    ],
)

# ---------------------------------------------------------------------------------------- UC09
BAT_DAU_BIEN_TAP = FormSpec(
    "FrmBatDauBienTap", "Bắt đầu biên tập", (540, None), group=G, kind="dialog", accept="btnOk", cancel="btnCancel",
    covers=["UC09.1", "NT-23"],
    purpose="Chọn Workspace / lớp cần biên tập để mở phiên biên tập; các công cụ biên tập trên thanh Biên tập được kích hoạt.",
    messages=[("Bước 1a", "Lớp chỉ đọc hoặc đang bị khóa: thông báo không thể biên tập."),
              ("Bước 3a", "Kết thúc khi còn thay đổi chưa lưu: hỏi \"Bạn có muốn lưu không?\" – Có: lưu; Không: hủy thay đổi; Hủy: tiếp tục phiên."),
              ("Bước 3b", "Hủy phiên biên tập: bỏ toàn bộ thay đổi chưa lưu, đóng phiên.")],
    root=[
        std_buttons("Bắt đầu biên tập", "Hủy", "Mở phiên biên tập trên Workspace/lớp đã chọn (NT-23)", ok_result="OK", cancel_note="Không mở phiên"),
        Group("grpWs", "Workspace", [Fields("fldWs", [
            Row("Workspace", Combo("cboWorkspace", [r"D:\CuuHoLu\CuuHoLu_KetQua.gdb", r"D:\CuuHoLu\CuuHoLu_Nen.gdb", r"D:\CuuHoLu\Shapefile"]), req=True,
                note="Workspace chứa lớp vector có thể ghi"),
        ], lw=90)]),
        Group("grpLop", "Lớp có thể biên tập", [
            ListV("lvLop", [Col("Ten", "Lớp", w=150), Col("HH", "Hình học", w=80), Col("TT", "Trạng thái", w=170)], dock="Fill", checks=True,
                  note="Chọn lớp để biên tập; lớp chỉ đọc / bị khóa không chọn được"),
        ], h=180),
    ],
    sample={"lvLop": [(["VungUngVien", "Polygon", "Có thể ghi"], True), (["VungCam", "Polygon", "Có thể ghi"], True), (["CoSoHienCo", "Point", "Có thể ghi"], False),
                      (["GiaoThong", "Polyline", "Chỉ đọc"], False), (["DanCu", "Polygon", "Đang bị khóa bởi người dùng khác"], False)]},
    init=["this.lvLop.Items[3].ForeColor = Color.Gray;", "this.lvLop.Items[4].ForeColor = Color.Gray;"],
)

PHEP_TOAN = FormSpec(
    "FrmPhepToanHinhHoc", "Phép toán hình học", (560, None), group=G, kind="dialog", accept="btnOk", cancel="btnCancel",
    covers=["UC09.4", "NT-26"],
    purpose="Thực hiện Buffer (hành lang sông / đường), Intersect, Union, Difference (khử mặt nước), Cut trên các đối tượng đã chọn; kết quả hiển thị dạng đồ họa hoặc lưu ra lớp mới.",
    messages=[("Bước 1a", "Số đối tượng chọn không đủ cho phép toán (Intersect, Union, Difference cần ít nhất 2): thông báo lỗi."),
              ("Bước 3a", "Kết quả rỗng (hai đối tượng không giao nhau): thông báo, không tạo lớp.")],
    root=[
        std_buttons("Thực hiện", "Đóng", "Thực hiện phép toán; hiển thị đồ họa hoặc lưu ra lớp mới và thêm vào bản đồ (NT-26)"),
        Group("grpPhepToan", "Phép toán và đối tượng đầu vào", [Fields("fldPhepToan", [
            Row("Phép toán", Combo("cboPhepToan", ["Buffer", "Intersect", "Union", "Difference", "Cut"]), req=True, note="Buffer / Intersect / Union / Difference / Cut"),
            Row("Đối tượng A", Combo("cboA", ["VungNgapLichSu (đang chọn: 1)", "ThuyHe (đang chọn: 2)"]), req=True, note="Đối tượng đang chọn trên bản đồ"),
            Row("Đối tượng B", Combo("cboB", ["RanhGioiNghienCuu (đang chọn: 1)", "ThuyHe (đang chọn: 2)"], 0), note="Bắt buộc với Intersect, Union, Difference"),
            Row(None, Hint("lblDemChon", "Đã chọn 2 đối tượng (Intersect, Union, Difference cần ít nhất 2).", autosize=False, h=20)),
        ], lw=100)]),
        Group("grpThamSo", "Tham số", [Fields("fldThamSo", [
            Row("Khoảng cách đệm (m)", Num("numDem", 100, 0, 100000, 1, w=110), req=True, note="Bắt buộc với Buffer: số thực > 0, đơn vị m. VD: 100"),
            Row("Đường cắt", [Text("txtDuongCat", "(chưa vẽ)", readonly=True, w=200), Btn("btnVeDuongCat", "Vẽ đường cắt", w=110, note="Vẽ đường cắt trên bản đồ (với Cut)")],
                note="Chỉ dùng với phép toán Cut"),
        ], lw=140)]),
        Group("grpLuu", "Cách lưu kết quả", [Fields("fldLuu", [
            Row(None, Radio("rdoDoHoa", "Hiển thị dạng đồ họa tạm thời")),
            Row(None, Radio("rdoLopMoi", "Lưu ra lớp mới", True)),
            Row("Tên lớp mới", Text("txtLopMoi", "HanhLangSong_100m"), note="Bắt buộc khi chọn Lớp mới. VD: HanhLangSong_100m"),
        ], lw=100)], note="Đồ họa / Lớp mới (nhập tên lớp)"),
    ],
)

# ---------------------------------------------------------------------------------------- UC10
THIET_LAP_TRANG_IN = FormSpec(
    "FrmThietLapTrangIn", "Thiết lập trang in", (600, None), group=G, kind="dialog", accept="btnOk", cancel="btnCancel", added=False,
    covers=["UC10", "NT-29"],
    purpose="Thêm hoặc chỉnh tiêu đề, chú giải (Legend), thước tỷ lệ (ScaleBar), mũi tên chỉ hướng Bắc (NorthArrow), khổ giấy và hướng trang cho bố cục trang in.",
    messages=[("Dữ liệu vào", "Tiêu đề bản đồ không rỗng, tối đa 200 ký tự (đề xuất).")],
    root=[
        std_buttons("Áp dụng", "Đóng", "Cập nhật bố cục trang in (NT-29)"),
        Group("grpTieuDe", "Tiêu đề", [Fields("fldTieuDe", [
            Row("Tiêu đề bản đồ", Text("txtTieuDe", "Bản đồ thích nghi vị trí trạm cứu hộ – KB01"), req=True, note="Không rỗng, tối đa 200 ký tự (đề xuất). VD: Bản đồ thích nghi vị trí trạm cứu hộ – KB01"),
            Row("Cỡ chữ", Num("numCoTieuDe", 18, 8, 72, w=80)),
        ], lw=110)]),
        Group("grpTrang", "Trang giấy", [Fields("fldTrang", [
            Row("Khổ giấy", Combo("cboKhoGiay", ["A4", "A3", "A2"], 0, w=100), "Hướng", [Radio("rdoNgang", "Ngang", True), Radio("rdoDoc", "Dọc")]),
        ], cols=4, lw=90, lw2=70)]),
        Group("grpThanhPhan", "Thành phần bản đồ", [Fields("fldThanhPhan", [
            Row(None, Check("chkChuGiai", "Chú giải (Legend)", True)),
            Row(None, [Check("chkThuocTyLe", "Thước tỷ lệ (ScaleBar)", True), Combo("cboThuocTyLe", ["Đường chia khoảng", "Thanh đơn", "Số tỷ lệ 1:n"], w=170)]),
            Row(None, [Check("chkMuiTenBac", "Mũi tên Bắc (NorthArrow)", True), Combo("cboMuiTen", ["Kiểu 1", "Kiểu 2", "Kiểu 3"], w=100)]),
        ])]),
        Group("grpXemTruoc", "Xem trước trang in", [Picture("picTrang", "Trang A4 ngang: tiêu đề · khung bản đồ · chú giải · thước tỷ lệ · mũi tên Bắc", dock="Fill")], h=120),
    ],
)

XUAT_BAN_DO = FormSpec(
    "FrmXuatBanDo", "Xuất bản đồ", (560, None), group=G, kind="dialog", accept="btnOk", cancel="btnCancel",
    covers=["UC10", "NT-29"],
    purpose="Xuất trang in ra ảnh PNG/JPG hoặc PDF với độ phân giải chọn trước.",
    messages=[("Bước 3a", "Không ghi được tệp: thông báo lỗi, quay lại bước 3."),
              ("Bước 4", "Xuất thành công: thông báo (FrmKetQuaXuat).")],
    root=[
        std_buttons("Xuất", "Hủy", "Xuất trang in ra tệp ảnh / PDF", cancel_note="Không xuất, giữ bố cục"),
        Fields("fldXuat", [
            Row("Định dạng xuất", Combo("cboDinhDang", ["PNG", "JPG", "PDF"], 2, w=120), req=True, note="PNG / JPG / PDF. VD: PDF"),
            Row("Độ phân giải (dpi)", Num("numDpi", 300, 72, 600, w=100), req=True, note="Bắt buộc với PNG/JPG: 72–600 dpi (đề xuất). VD: 300"),
            Row("Tệp đích", [Text("txtTep", "BanDoThichNghi_KB01.pdf", w=290), Btn("btnDuyet", "Duyệt…", w=80)], req=True, note="Đường dẫn ghi được. VD: BanDoThichNghi_KB01.pdf"),
            Row(None, Hint("lblGoiY", "Độ phân giải chỉ áp dụng cho PNG / JPG.", autosize=False, h=20)),
        ], lw=130),
    ],
    nav={"btnOk": "dlg:FrmKetQuaXuat"},
)

SPECS = [IDENTIFY, VE_DO_HOA, DO_DAC, BAT_DAU_BIEN_TAP, PHEP_TOAN, THIET_LAP_TRANG_IN, XUAT_BAN_DO]
