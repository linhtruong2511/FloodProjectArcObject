"""UC11 Thiết lập bài toán (tiêu chí, môi trường, kịch bản), UC12 Xác định trọng số AHP."""
from dsl import *
from forms._common import *
from forms._icons import apply as apply_icons
from forms.ahp_calc import SCALE, ahp, vn

G = "UC11_12"
ASK = 'MessageBox.Show(this, {0}, {1}, MessageBoxButtons.YesNo, MessageBoxIcon.Question)'

# ---------------------------------------------------------------------------------------- UC11
QUAN_LY_TIEU_CHI = FormSpec(
    "FrmQuanLyTieuChi", "Quản lý bộ tiêu chí – KB01 Cơ sở", (980, 560), group=G, kind="window",
    covers=["UC11.1", "RQ-01"],
    inputs=[["Bảng ngưỡng", "Bảng nhập (DataGridView, cột Từ / Đến / Điểm)", "dgvNguong", "Có (với Phân loại lại)", "Khoảng liên tục, không chồng lấn; điểm 1–5. VD: 0–500 m → 5"]],
    purpose="Tạo, sửa, xóa danh mục tiêu chí lựa chọn vị trí trạm cứu hộ (mã, tên, lớp nguồn, loại ràng buộc / nhân tố, chiều tác động lợi / hại, phương pháp chuẩn hóa, bảng ngưỡng); lưu / mở kịch bản XML / JSON.",
    messages=[("Bước 2a", "Mã tiêu chí trùng hoặc thiếu trường bắt buộc: thông báo lỗi, quay lại bước 2."),
              ("Bước 2c", "Xóa tiêu chí: hỏi xác nhận; đồng ý thì xóa tiêu chí và trọng số liên quan, đánh dấu cần tính lại trọng số (UC12).")],
    root=[
        apply_icons(Tool("toolTieuChi", [
            TB("tbThem", "Thêm tiêu chí", "Thêm tiêu chí mới"), TB("tbSua", "Sửa", "Sửa tiêu chí đang chọn"), TB("tbXoa", "Xóa", "Xóa tiêu chí đang chọn"), "-",
            TB("tbMoiTruong", "Môi trường phân tích…", "Thiết lập môi trường phân tích raster (UC11.2)"),
            TB("tbTrongSo", "Xác định trọng số (AHP)…", "Chuyển sang UC12"), "-",
            TB("tbMoKB", "Mở kịch bản…", "Mở tệp kịch bản JSON/XML"), TB("tbLuuKB", "Lưu kịch bản…", "Lưu kịch bản JSON/XML"),
        ]), "both"),
        Status("statusTieuChi", [SL("slKichBan", "Kịch bản: KB01 – Cơ sở", w=190, border=True), SL("slSo", "5 nhân tố · 4 ràng buộc", spring=True),
                                 SL("slCanTinh", "⚠ Cần tính lại trọng số (UC12)", w=210, border=True)]),
        Buttons("pnlBtn", right=[Btn("btnDong", "Đóng", result="Cancel")], left=[]),
        Grid("dgvTieuChi", [Col("Ma", "Mã", w=50), Col("Ten", "Tên tiêu chí", w=230), Col("Lop", "Lớp nguồn", w=110), Col("Loai", "Loại", w=80),
                            Col("ChieuTD", "Chiều tác động", w=140), Col("ChuanHoa", "Phương pháp chuẩn hóa", w=170)],
             dock="Fill", note="Danh sách tiêu chí của kịch bản hiện tại"),
    ],
    sample={"dgvTieuChi": [
        ["TC01", "Khoảng cách đến đường giao thông", "GiaoThong", "Nhân tố", "Hại (càng gần càng tốt)", "Phân loại lại (Reclassify)"],
        ["TC02", "Khoảng cách đến biên vùng ngập lịch sử", "VungNgapLichSu", "Nhân tố", "Hại (càng gần càng tốt)", "Phân loại lại (Reclassify)"],
        ["TC03", "Khoảng cách đến khu dân cư", "DanCu", "Nhân tố", "Hại (càng gần càng tốt)", "Min–Max"],
        ["TC04", "Độ dốc địa hình", "DEM_30m", "Nhân tố", "Hại (càng thoải càng tốt)", "Phân loại lại (Reclassify)"],
        ["TC05", "Loại sử dụng đất", "SuDungDat", "Nhân tố", "Lợi", "Phân loại lại (Reclassify)"],
        ["TC06", "Khoảng cách đến trạm hiện có", "CoSoHienCo", "Nhân tố", "Lợi (càng xa càng bổ sung)", "Min–Max"],
        ["RB01", "Loại trừ vùng ngập lịch sử", "VungNgapLichSu", "Ràng buộc", "—", "Nhị phân 0/1"],
        ["RB02", "Loại trừ hành lang sông < 100 m", "ThuyHe", "Ràng buộc", "—", "Nhị phân 0/1"],
        ["RB03", "Loại trừ độ dốc > 15°", "DEM_30m", "Ràng buộc", "—", "Nhị phân 0/1"],
        ["RB04", "Loại trừ vùng cấm", "VungCam", "Ràng buộc", "—", "Nhị phân 0/1"],
    ]},
    nav={"tbThem": ("code:FormHub.ShowDialogForm(FrmTieuChi.Create(false), this)", ["FrmTieuChi"]),
         "tbSua": ("code:FormHub.ShowDialogForm(FrmTieuChi.Create(true), this)", ["FrmTieuChi"]),
         "tbXoa": "code:" + ASK.format('"Xóa tiêu chí \'TC03\' và trọng số liên quan? Cần tính lại trọng số sau khi xóa."', '"Xóa tiêu chí"'),
         "tbMoiTruong": "dlg:FrmMoiTruongPhanTich", "tbTrongSo": "dlg:FrmTrongSoAHP", "tbMoKB": "dlg:FrmMoKichBan", "tbLuuKB": "dlg:FrmLuuKichBan"},
    init=["this.dgvTieuChi.Rows[2].Selected = true;",
          "this.dgvTieuChi.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) this.tbSua.PerformClick(); };"],
)

TIEU_CHI = FormSpec(
    "FrmTieuChi", "Thêm tiêu chí", (680, None), group=G, kind="dialog", accept="btnOk", cancel="btnCancel",
    covers=["UC11.1", "RQ-01"],
    purpose="Nhập / sửa một tiêu chí: mã, tên, lớp nguồn, loại (Ràng buộc / Nhân tố), chiều tác động (Lợi / Hại), phương pháp chuẩn hóa và bảng ngưỡng.",
    messages=[("Bước 2a", "Mã tiêu chí trùng hoặc thiếu trường bắt buộc: thông báo lỗi, quay lại bước 2."),
              ("Bước 2b", "Bảng ngưỡng chồng lấn hoặc bỏ sót khoảng giá trị: thông báo lỗi tại dòng sai (dòng được tô đỏ).")],
    root=[
        std_buttons("Lưu", "Hủy", "Kiểm tra dữ liệu hợp lệ và cập nhật danh sách tiêu chí (RQ-01)", ok_result="OK", cancel_note="Hủy"),
        Group("grpThongTin", "Thông tin tiêu chí", [Fields("fldThongTin", [
            Row("Mã tiêu chí", Text("txtMa", "TC01", w=120), "Lớp nguồn", Combo("cboLop", ["GiaoThong", "ThuyHe", "DanCu", "VungNgapLichSu", "CoSoHienCo", "SuDungDat", "VungCam", "DEM_30m"]),
                req=True, note="Mã duy nhất trong kịch bản. VD: TC01 | Lớp nguồn: lớp có trên bản đồ. VD: GiaoThong"),
            Row("Tên tiêu chí", Text("txtTen", "Khoảng cách đến đường giao thông"), req=True, note="Không rỗng. VD: Khoảng cách đến đường giao thông"),
            Row("Loại tiêu chí", [Radio("rdoNhanTo", "Nhân tố", True), Radio("rdoRangBuoc", "Ràng buộc")], "Chiều tác động",
                [Radio("rdoLoi", "Lợi (Benefit)"), Radio("rdoHai", "Hại (Cost)", True)], req=True,
                note="Ràng buộc / Nhân tố | Chiều tác động bắt buộc với nhân tố: Lợi (Benefit) / Hại (Cost). VD: Hại (càng gần càng tốt)"),
            Row("Chuẩn hóa", Combo("cboChuanHoa", ["Phân loại lại theo bảng ngưỡng (Reclassify)", "Chuẩn hóa tuyến tính Min–Max"]), req=True,
                note="Bắt buộc với nhân tố. VD: Phân loại lại"),
        ], cols=4, lw=95, lw2=105)]),
        Group("grpNguong", "Bảng ngưỡng (Reclassify) – khoảng liên tục, không chồng lấn, điểm 1–5", [
            Panel("pnlNguongBtn", [Flow("flwNguong", [Btn("btnThemDong", "Thêm dòng", w=95, note="Thêm dòng ngưỡng"), Btn("btnXoaDong", "Xóa dòng", w=95, note="Xóa dòng ngưỡng đang chọn")],
                                        dock="Fill", pad=(0, 0, 0, 0))], dock="Bottom", h=38),
            Grid("dgvNguong", [Col("Tu", "Từ (m)", w=100), Col("Den", "Đến (m)", w=100), Col("Diem", "Điểm (1–5)", w=80)], dock="Fill", ro=False,
                 note="Khoảng liên tục, không chồng lấn; điểm 1–5. VD: 0–500 m → 5"),
        ], h=230),
    ],
    sample={"dgvNguong": [["0", "500", "5"], ["500", "1000", "4"], ["1000", "2000", "3"], ["2000", "5000", "2"], ["5000", "∞", "1"]]},
    members='''public static FrmTieuChi Create(bool sua)
        {
            var f = new FrmTieuChi();
            f.Text = sua ? "Sửa tiêu chí – TC01" : "Thêm tiêu chí";
            if (!sua)
            {
                f.txtMa.Text = "";
                f.txtTen.Text = "";
                f.dgvNguong.Rows.Clear();
            }
            return f;
        }''',
    variants=[("Sua", "FrmTieuChi.Create(true)")],
)

MOI_TRUONG = FormSpec(
    "FrmMoiTruongPhanTich", "Môi trường phân tích Raster", (640, None), group=G, kind="dialog", accept="btnOk", cancel="btnCancel",
    covers=["UC11.2", "RQ-02"],
    purpose="Thiết lập phạm vi phân tích (Extent theo lớp RanhGioiNghienCuu), kích thước ô lưới (30 m đồng bộ DEM), hệ tọa độ phẳng (EPSG:3405), mặt nạ (Mask) và thư mục kết quả dùng chung cho mọi lớp tiêu chí.",
    messages=[("Bước 2a", "Kích thước ô ≤ 0 hoặc thư mục kết quả không ghi được: thông báo lỗi."),
              ("Bước 2b", "Hệ tọa độ không phải hệ phẳng: cảnh báo, yêu cầu chọn hệ phẳng.")],
    root=[
        std_buttons("Áp dụng", "Đóng", "Lưu môi trường vào kịch bản, dùng chung cho mọi lớp tiêu chí (RQ-02)", ok_result="OK",
                    left=[Btn("btnMacDinh", "Mặc định", note="Extent theo RanhGioiNghienCuu, CellSize 30 m, EPSG:3405")]),
        Group("grpPhamVi", "Phạm vi và lưới", [Fields("fldPhamVi", [
            Row("Lớp phạm vi (Extent)", Combo("cboExtent", ["RanhGioiNghienCuu", "DEM_30m"]), req=True, note="Lớp polygon. VD: RanhGioiNghienCuu"),
            Row("Lớp mặt nạ (Mask)", Combo("cboMask", ["RanhGioiNghienCuu", "(Không dùng mặt nạ)"]), req=True, note="Lớp polygon. VD: RanhGioiNghienCuu"),
            Row("Kích thước ô (m)", Num("numCellSize", 30, 0, 10000, 1, w=110), req=True, note="Số thực > 0 (m); đồng bộ DEM = 30. VD: 30"),
            Row("Hệ tọa độ", Combo("cboCRS", ["VN-2000 / UTM 48N (EPSG:3405)", "VN-2000 / UTM 49N (EPSG:3406)", "WGS 84 / UTM 48N (EPSG:32648)",
                                              "WGS 84 (EPSG:4326) – hệ địa lý, không dùng được"]), req=True, note="Hệ tọa độ phẳng. VD: VN-2000 / UTM 48N (EPSG:3405)"),
        ], lw=140)]),
        Group("grpKetQua", "Thư mục kết quả", [Fields("fldKetQua", [
            Row("Thư mục", [Text("txtThuMuc", r"D:\CuuHoLu\KetQua", w=330), Btn("btnDuyet", "Duyệt…", w=80, note="Chọn thư mục kết quả")], req=True,
                note="Thư mục ghi được. VD: D:\\CuuHoLu\\KetQua"),
        ], lw=140)]),
        Group("grpTinh", "Lưới phân tích tính được (chỉ đọc)", [Fields("fldTinh", [
            Row("X nhỏ nhất", Text("txtXmin", "560.120,50", readonly=True), "X lớn nhất", Text("txtXmax", "612.884,70", readonly=True)),
            Row("Y nhỏ nhất", Text("txtYmin", "2.301.004,20", readonly=True), "Y lớn nhất", Text("txtYmax", "2.350.120,90", readonly=True)),
            Row("Số hàng × cột", Text("txtHangCot", "1.640 × 1.850", readonly=True), "Số ô", Text("txtSoO", "3.034.000", readonly=True)),
        ], cols=4, lw=140, lw2=90)]),
    ],
)

LUU_KICH_BAN = FormSpec(
    "FrmLuuKichBan", "Lưu kịch bản", (600, None), group=G, kind="dialog", accept="btnOk", cancel="btnCancel",
    covers=["UC11.3", "RQ-01"],
    purpose="Lưu bộ tiêu chí, tham số chuẩn hóa, môi trường phân tích, trọng số và CR thành tệp kịch bản JSON / XML.",
    messages=[("Bước 1a", "Kịch bản có trọng số với CR ≥ 0,10: cho lưu nhưng đánh dấu \"chưa nhất quán\", không cho dùng ở UC13 (đề xuất).")],
    root=[
        std_buttons("Lưu", "Hủy", "Ghi tệp JSON/XML gồm danh mục tiêu chí, tham số chuẩn hóa, môi trường, trọng số và CR", ok_result="OK"),
        Fields("fldKichBan", [
            Row("Tên kịch bản", Text("txtTen", "KB01 – Cơ sở"), req=True, note="Không rỗng. VD: KB01 – Cơ sở"),
            Row("Mã kịch bản", Text("txtMa", "KB01", w=140), req=True, note="Không trùng. VD: KB01"),
            Row("Định dạng", [Radio("rdoJson", "JSON", True), Radio("rdoXml", "XML")]),
            Row("Nơi lưu", [Text("txtTep", r"D:\CuuHoLu\KichBan\KB01.json", w=340), Btn("btnDuyet", "Duyệt…", w=80)], req=True, note="Đường dẫn ghi được"),
        ], lw=110),
        Group("grpTomTat", "Nội dung sẽ lưu", [Fields("fldTomTat", [
            Row("Tiêu chí", Text("txtSoTC", "6 nhân tố + 4 ràng buộc", readonly=True)),
            Row("Môi trường", Text("txtMT", "RanhGioiNghienCuu · 30 m · EPSG:3405", readonly=True)),
            Row("Trọng số / CR", Text("txtCR", "Đã áp dụng · CR = 0,005 (nhất quán)", readonly=True)),
        ], lw=110)]),
    ],
)

MO_KICH_BAN = FormSpec(
    "FrmMoKichBan", "Mở kịch bản", (620, None), group=G, kind="dialog", accept="btnOk", cancel="btnCancel",
    covers=["UC11.3", "RQ-01"],
    purpose="Chọn tệp kịch bản (JSON/XML), xem trước nội dung, kiểm tra cấu trúc và lớp nguồn rồi nạp tiêu chí, môi trường, trọng số.",
    messages=[("Bước 2a", "Tệp sai cấu trúc hoặc lớp nguồn không có trên bản đồ: thông báo lỗi, liệt kê tiêu chí lỗi (bảng bên dưới).")],
    root=[
        std_buttons("Mở", "Hủy", "Đọc tệp, kiểm tra cấu trúc, nạp tiêu chí, môi trường, trọng số", ok_result="OK"),
        Fields("fldTep", [
            Row("Tệp kịch bản", [Text("txtTep", r"D:\CuuHoLu\KichBan\KB02.json", w=360), Btn("btnDuyet", "Duyệt…", w=80)], req=True, note="Tệp JSON/XML tồn tại và đọc được"),
        ], lw=110),
        Group("grpXemTruoc", "Nội dung kịch bản", [Fields("fldXemTruoc", [
            Row("Tên / Mã", Text("txtTen", "KB02 – Ưu tiên giao thông", readonly=True), "Mã", Text("txtMa", "KB02", readonly=True)),
            Row("Số tiêu chí", Text("txtSoTC", "6 nhân tố + 4 ràng buộc", readonly=True), "CR", Text("txtCR", "0,061", readonly=True)),
        ], cols=4, lw=100, lw2=50)]),
        Group("grpLoi", "Tiêu chí lỗi (không nạp được)", [
            Grid("dgvLoi", [Col("Ma", "Tiêu chí", w=60), Col("Lop", "Lớp nguồn", w=120), Col("Loi", "Lỗi", w=260)], dock="Fill", note="Danh sách tiêu chí lỗi khi mở kịch bản"),
        ], h=130),
    ],
    sample={"dgvLoi": [["TC05", "SuDungDat", "Lớp nguồn không có trên bản đồ"], ["RB04", "VungCam", "Lớp nguồn không có trên bản đồ"]]},
)

# ---------------------------------------------------------------------------------------- UC12
NAMES = ["Đường GT", "Vùng ngập", "Dân cư", "Độ dốc", "Sử dụng đất", "Trạm hiện có"]
FULL = ["TC01 Khoảng cách đến đường giao thông", "TC02 Khoảng cách đến biên vùng ngập", "TC03 Khoảng cách đến khu dân cư",
        "TC04 Độ dốc địa hình", "TC05 Loại sử dụng đất", "TC06 Khoảng cách đến trạm hiện có"]
GOOD = [["", "1", "1", "2", "3", "5"], ["", "", "1", "2", "3", "4"], ["", "", "", "2", "3", "3"], ["", "", "", "", "2", "2"], ["", "", "", "", "", "1"], [""] * 6]
BAD = [r[:] for r in GOOD]
BAD[0][3], BAD[0][4], BAD[2][5] = "9", "1/3", "1/5"


def cs_matrix(m):
    return "new string[][] { " + ", ".join("new string[] { " + ", ".join('"%s"' % c for c in r) + " }" for r in m) + " }"


def result_cs(m, target="f"):
    r = ahp([[c for c in row] for row in m])
    ok = r["cr"] < 0.10
    rows = "\n".join(f'                {target}.dgvTrongSo.Rows.Add(new object[] {{ "{FULL[i]}", "{vn(r["w"][i], 3)}", "{vn(r["w"][i] * 100, 1)}%" }});' for i in range(6))
    pi, pj = r["pair"]
    kl = ("CR = %s < 0,10 → Ma trận nhất quán, được phép Áp dụng." % vn(r["cr"], 3)) if ok else ("CR = %s ≥ 0,10 → KHÔNG nhất quán: chặn Áp dụng, cần điều chỉnh." % vn(r["cr"], 3))
    mt = f"Cặp mâu thuẫn nhất (KK): {NAMES[pi]} so với {NAMES[pj]} (a = {m[pi][pj]}, lệch ×{vn(r['dev'], 1)} so với tỷ số trọng số). Hãy xem lại cặp này."
    return r, ok, rows, kl, mt


r_ok, _, _, KL_OK, MT_OK = result_cs(GOOD)
r_bad, _, ROWS_BAD, KL_BAD, MT_BAD = result_cs(BAD)

TRONG_SO_AHP = FormSpec(
    "FrmTrongSoAHP", "Xác định trọng số – Phương pháp AHP (Saaty)", (1060, 680), group=G, kind="window", accept=None, cancel="btnDong",
    covers=["UC12", "RQ-07"],
    inputs=[["Giá trị so sánh cặp aij", "Combobox thang Saaty (ô tam giác trên của dgvMaTran)", "dgvMaTran", "Có (với AHP)", "Một trong 1/9, 1/8, …, 1, …, 8, 9. VD: a(Đường, Dân cư) = 3"],
            ["Trọng số trực tiếp wi", "Ô nhập số (cột wi của dgvTrucTiep)", "dgvTrucTiep", "Có (khi nhập trực tiếp)", "0 ≤ wi ≤ 1; Σwi = 1. VD: 0,35"]],
    purpose="Ma trận so sánh cặp theo thang Saaty 1–9 (chỉ nhập nửa tam giác trên; đường chéo = 1, nửa dưới = 1/aij tự điền); tính vector trọng số wi, λmax, CI, CR; cảnh báo và chặn áp dụng khi CR ≥ 0,10, chỉ ra cặp mâu thuẫn nhất (KK); hỗ trợ nhập trọng số trực tiếp (Σwi = 1).",
    messages=[("Bước 2a", "Giá trị ngoài thang Saaty (1/9–9): thông báo lỗi tại ô."),
              ("Bước 3a", "Còn ô chưa nhập: thông báo, đánh dấu ô thiếu."),
              ("Bước 4a", "CR ≥ 0,10: cảnh báo không nhất quán, chỉ ra cặp so sánh mâu thuẫn nhất (KK), vô hiệu nút Áp dụng; quay lại bước 2."),
              ("Luồng 1a", "Nhập trọng số trực tiếp: Σwi phải bằng 1, sai thì thông báo lỗi.")],
    root=[
        Buttons("pnlBtn", right=[Btn("btnTinh", "Tính", note="Tính vector trọng số wi, λmax, CI, CR (dùng bảng RI theo số tiêu chí)"),
                                 Btn("btnApDung", "Áp dụng", note="Lưu trọng số và CR vào kịch bản hiện tại; vô hiệu khi CR ≥ 0,10"),
                                 Btn("btnDong", "Đóng", result="Cancel")],
                left=[Btn("btnDatLai", "Đặt lại", note="Đưa toàn bộ ô về 1 (Như nhau)")], h=48),
        Panel("pnlThang", [Hint("lblThang", "Thang Saaty: 1 = như nhau · 3 = hơi quan trọng hơn · 5 = quan trọng hơn · 7 = rất quan trọng hơn · 9 = cực kỳ quan trọng hơn · "
                                            "2, 4, 6, 8 = giá trị trung gian · nghịch đảo 1/aij khi so ngược lại. Chỉ nhập nửa tam giác trên (ô trắng).",
                                dock="Fill", autosize=False, margin=(10, 4, 10, 0))], dock="Top", h=48),
        Tabs("tabAHP", [
            Page("tpMaTran", "Ma trận so sánh cặp (AHP)", [
                Split("splitAHP", [
                    Group("grpMaTran", "Ma trận so sánh cặp aij – 6 tiêu chí nhân tố", [
                        Grid("dgvMaTran", [Col("TC", "Tiêu chí", w=110, ro=True)] + [Col("C%d" % (i + 1), NAMES[i], w=70) for i in range(6)], dock="Fill", ro=False, rowsel=False,
                             note="Ô tam giác trên: combobox thang Saaty; đường chéo = 1; tam giác dưới = 1/aij (chỉ đọc)")], dock="Fill"),
                ], [
                    Split("splitKetQua", [
                        Group("grpTrongSo", "Vector trọng số wi", [
                            Grid("dgvTrongSo", [Col("TieuChi", "Tiêu chí", w=230), Col("W", "Trọng số wi", w=70), Col("Pct", "%", w=45)], dock="Fill", note="Vector trọng số theo AHP")],
                              dock="Fill"),
                    ], [
                        Group("grpCR", "Kiểm tra tính nhất quán", [Fields("fldCR", [
                            Row("λmax", Text("txtLamda", vn(r_ok["lam"], 3), readonly=True, w=90), "CI", Text("txtCI", vn(r_ok["ci"], 3), readonly=True, w=90)),
                            Row("RI (n = 6)", Text("txtRI", vn(r_ok["ri"], 2), readonly=True, w=90), "CR = CI / RI", Text("txtCR", vn(r_ok["cr"], 3), readonly=True, w=90)),
                            Row(None, Label("lblKetLuan", KL_OK, autosize=False, h=34, color="#2E7D32", bold=True), h=40),
                            Row(None, Label("lblMauThuan", MT_OK, autosize=False, h=44, color="#C62828"), h=50),
                        ], cols=4, lw=90, lw2=110)], dock="Fill"),
                    ], dist=500, dock="Fill"),
                ], orient="H", dist=215, fixed="Panel1"),
            ]),
            Page("tpTrucTiep", "Nhập trọng số trực tiếp", [
                Panel("pnlTongTT", [Label("lblTong", "Σ wi = 1,00  ✓ (hợp lệ: 0 ≤ wi ≤ 1 và Σwi = 1)", dock="Fill", autosize=False, align="MiddleLeft", color="#2E7D32", bold=True)],
                      dock="Bottom", h=34, pad=(10, 0, 0, 0)),
                Hint("lblGoiYTT", "Dùng khi đã có trọng số từ chuyên gia, không cần ma trận so sánh cặp. Σwi phải bằng 1.", dock="Top", h=28, autosize=False, margin=(10, 6, 0, 0)),
                Grid("dgvTrucTiep", [Col("TieuChi", "Tiêu chí", w=300, ro=True), Col("W", "Trọng số wi (0 – 1)", w=100)], dock="Fill", ro=False,
                     note="Nhập wi cho từng tiêu chí nhân tố; Σwi = 1"),
            ]),
        ], dock="Fill"),
    ],
    sample={"dgvTrongSo": [[FULL[i], vn(r_ok["w"][i], 3), vn(r_ok["w"][i] * 100, 1) + "%"] for i in range(6)],
            "dgvTrucTiep": [[FULL[0], "0,30"], [FULL[1], "0,25"], [FULL[2], "0,20"], [FULL[3], "0,12"], [FULL[4], "0,08"], [FULL[5], "0,05"]]},
    init=["BuildMatrix(" + cs_matrix(GOOD) + ");", "this.lblMauThuan.Visible = false;"],
    members='''private static readonly string[] SaatyScale = new string[] { %s };
        private static readonly string[] Names = new string[] { %s };

        private static string Inverse(string v)
        {
            if (v == "1") return "1";
            if (v.StartsWith("1/")) return v.Substring(2);
            return "1/" + v;
        }

        /// <summary>Dựng ma trận: tam giác trên = combobox thang Saaty, đường chéo = 1, tam giác dưới = 1/aij (chỉ đọc).</summary>
        private void BuildMatrix(string[][] upper)
        {
            var g = this.dgvMaTran;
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
        public static FrmTrongSoAHP Create(bool khongNhatQuan)
        {
            var f = new FrmTrongSoAHP();
            if (khongNhatQuan)
            {
                f.BuildMatrix(%s);
                f.dgvTrongSo.Rows.Clear();
%s
                f.txtLamda.Text = "%s";
                f.txtCI.Text = "%s";
                f.txtCR.Text = "%s";
                f.lblKetLuan.Text = "%s";
                f.lblKetLuan.ForeColor = Color.FromArgb(198, 40, 40);
                f.txtCR.BackColor = Color.MistyRose;
                f.lblMauThuan.Text = "%s";
                f.lblMauThuan.Visible = true;
                f.btnApDung.Enabled = false;
            }
            return f;
        }''' % (", ".join('"%s"' % s for s in SCALE), ", ".join('"%s"' % n for n in NAMES), cs_matrix(BAD), ROWS_BAD,
                vn(r_bad["lam"], 3), vn(r_bad["ci"], 3), vn(r_bad["cr"], 3), KL_BAD, MT_BAD),
    variants=[("NhatQuan", "FrmTrongSoAHP.Create(false)"), ("KhongNhatQuan", "FrmTrongSoAHP.Create(true)")],
)

SPECS = [QUAN_LY_TIEU_CHI, TIEU_CHI, MOI_TRUONG, LUU_KICH_BAN, MO_KICH_BAN, TRONG_SO_AHP]
