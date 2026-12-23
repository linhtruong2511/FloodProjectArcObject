"""UC15 So sánh kịch bản và phân tích độ nhạy, UC16 Xác định phạm vi phục vụ, UC17 Xuất báo cáo quyết định."""
from dsl import *
from forms._common import *

G = "UC15_17"

# ---------------------------------------------------------------------------------------- UC15
SO_SANH = FormSpec(
    "FrmSoSanhKichBan", "So sánh kịch bản và phân tích độ nhạy", (1040, 680), group=G, kind="window",
    covers=["UC15.1", "UC15.2", "RQ-11"],
    purpose="So sánh diện tích từng mức thích nghi và thay đổi thứ hạng phương án giữa nhiều kịch bản trọng số; tự biến thiên trọng số tiêu chí chính ±10%, ±20% (chuẩn hóa lại các trọng số còn lại) để kiểm tra độ vững của phương án số 1.",
    messages=[("UC15.1 – 1a", "Kịch bản chưa có kết quả: hệ thống chạy UC13 và UC14 cho kịch bản đó (include)."),
              ("UC15.1 – 1b", "Chọn ít hơn 2 kịch bản: thông báo cần ít nhất 2."),
              ("UC15.2 – 2a", "Trọng số sau biến thiên < 0 hoặc > 1: bỏ mức đó, ghi chú trong kết quả.")],
    root=[
        Buttons("pnlBtn", right=[Btn("btnDong", "Đóng", result="Cancel")], left=[Btn("btnXuat", "Xuất bảng (KK)", w=120, note="Chuyển sang UC07")]),
        Tabs("tabSoSanh", [
            Page("tpSoSanh", "So sánh kịch bản", [
                Group("grpChon", "Chọn kịch bản cần so sánh (tối thiểu 2)", [
                    ListV("lvKichBan", [Col("Ten", "Kịch bản", w=240), Col("Ma", "Mã", w=60), Col("ThichNghi", "Bản đồ thích nghi", w=140), Col("XepHang", "Bảng xếp hạng", w=240)],
                          dock="Fill", checks=True, note="Danh sách kịch bản đã lưu; kịch bản chưa có kết quả sẽ được chạy UC13 + UC14")],
                      dock="Top", h=140),
                Panel("pnlChay", [Flow("flwChay", [Btn("btnSoSanh", "So sánh", w=110, note="Hiển thị bảng / biểu đồ diện tích từng mức và thứ hạng phương án giữa các kịch bản")],
                                       dock="Fill", pad=(8, 0, 0, 0))], dock="Top", h=38),
                Split("splitSoSanh", [
                    Panel("pnlTrai", [
                        Group("grpDienTich", "Diện tích từng mức thích nghi (ha)", [
                            Grid("dgvDienTich", [Col("Muc", "Mức thích nghi", w=110), Col("KB01", "KB01 Cơ sở", w=80), Col("KB02", "KB02 Ưu tiên GT", w=90), Col("KB03", "KB03 Ưu tiên dân cư", w=100)],
                                 dock="Fill", note="So sánh diện tích từng mức giữa các kịch bản")], dock="Top", h=165),
                        Group("grpBieuDo", "Biểu đồ", [Chart("chtSoSanh", ["KB01 Cơ sở", "KB02 Ưu tiên GT", "KB03 Ưu tiên dân cư"], dock="Fill")], dock="Fill"),
                    ], dock="Fill"),
                ], [
                    Group("grpHang", "Thứ hạng phương án giữa các kịch bản", [
                        Grid("dgvHang", [Col("PA", "Phương án", w=75), Col("KB01", "KB01", w=50), Col("KB02", "KB02", w=50), Col("KB03", "KB03", w=50), Col("BienDong", "Biến động", w=110)],
                             dock="Fill", note="Thay đổi thứ hạng phương án giữa các kịch bản")], dock="Fill"),
                ], dist=520, dock="Fill"),
            ]),
            Page("tpDoNhay", "Phân tích độ nhạy", [
                Group("grpThamSo", "Tham số phân tích", [Fields("fldDoNhay", [
                    Row("Tiêu chí chính", Combo("cboTieuChi", ["TC01 Khoảng cách đến đường giao thông", "TC02 Khoảng cách đến biên vùng ngập", "TC03 Khoảng cách đến khu dân cư",
                                                               "TC04 Độ dốc địa hình", "TC05 Loại sử dụng đất", "TC06 Khoảng cách đến trạm hiện có"]), req=True,
                        note="Một tiêu chí nhân tố của kịch bản. VD: Khoảng cách đến đường"),
                    Row("Mức biến thiên", Flow("flwMuc", [Check("chkM20", "−20 %", True), Check("chkM10", "−10 %", True), Check("chkP10", "+10 %", True), Check("chkP20", "+20 %", True),
                                                          Btn("btnChayDN", "Chạy", w=90, note="Với mỗi mức: đổi trọng số tiêu chí chính, chuẩn hóa lại các trọng số còn lại (tổng = 1), chạy lại UC13.4 và UC14")], h=36),
                        req=True, note="±10 %, ±20 % (theo SRS). VD: −20 %, −10 %, +10 %, +20 %"),
                ], lw=120)], dock="Top"),
                Split("splitDN", [
                    Group("grpTrongSo", "Trọng số sau biến thiên (đã chuẩn hóa lại, Σ = 1)", [
                        Grid("dgvTrongSo", [Col("TC", "Tiêu chí", w=170), Col("Goc", "Gốc", w=55), Col("M20", "−20 %", w=55), Col("M10", "−10 %", w=55), Col("P10", "+10 %", w=55), Col("P20", "+20 %", w=55)],
                             dock="Fill", note="Trọng số từng tiêu chí ở mỗi mức; tiêu chí chính biến thiên, các tiêu chí còn lại tỷ lệ theo")], dock="Fill"),
                ], [
                    Group("grpHangDN", "Thay đổi thứ hạng phương án", [
                        Grid("dgvHangDN", [Col("PA", "Phương án", w=75), Col("Goc", "Gốc", w=50), Col("M20", "−20 %", w=55), Col("M10", "−10 %", w=55), Col("P10", "+10 %", w=55), Col("P20", "+20 %", w=55)],
                             dock="Fill", note="Hạng của từng phương án ở mỗi mức biến thiên")], dock="Fill"),
                ], dist=460, dock="Top", h=250),
                Group("grpKetLuan", "Kết luận", [
                    Panel("pnlKL", [Label("lblKetLuan", "PA03 (hạng 1) giữ hạng 1 ở 3/4 mức biến thiên; mất hạng 1 ở mức −20 % (PA07 lên hạng 1). "
                                                         "Kết luận: phương án số 1 tương đối vững.", dock="Fill", autosize=False, color="#1F4E79", bold=True),
                                    ], dock="Top", h=52, pad=(8, 4, 8, 0)),
                    Hint("lblGhiChu", "Mức nào làm trọng số tiêu chí chính < 0 hoặc > 1 sẽ bị bỏ và ghi chú tại đây. Lần này: không có mức nào bị bỏ.", dock="Fill", autosize=False, margin=(8, 0, 8, 0)),
                ], dock="Fill"),
            ]),
        ], dock="Fill"),
    ],
    sample={
        "lvKichBan": [(["KB01 – Cơ sở", "KB01", "Đã có", "Đã có"], True), (["KB02 – Ưu tiên giao thông", "KB02", "Đã có", "Đã có"], True),
                      (["KB03 – Ưu tiên dân cư", "KB03", "Chưa có", "Chưa có – sẽ chạy UC13 + UC14 (include)"], True)],
        "dgvDienTich": [["Rất phù hợp", "1.284,5", "1.402,7", "1.119,8"], ["Phù hợp", "5.920,3", "6.101,4", "5.640,2"], ["Ít phù hợp", "9.874,1", "9.455,9", "10.230,6"],
                        ["Không phù hợp", "10.421,0", "10.539,9", "10.509,3"]],
        "chtSoSanh": [[("Rất phù hợp", 1284.5), ("Phù hợp", 5920.3), ("Ít phù hợp", 9874.1), ("Không phù hợp", 10421.0)],
                      [("Rất phù hợp", 1402.7), ("Phù hợp", 6101.4), ("Ít phù hợp", 9455.9), ("Không phù hợp", 10539.9)],
                      [("Rất phù hợp", 1119.8), ("Phù hợp", 5640.2), ("Ít phù hợp", 10230.6), ("Không phù hợp", 10509.3)]],
        "dgvHang": [["PA03", 1, 2, 1, "↓1 ở KB02"], ["PA07", 2, 1, 3, "↑1 ở KB02, ↓1 ở KB03"], ["PA01", 3, 3, 2, "↑1 ở KB03"], ["PA05", 4, 5, 4, "↓1 ở KB02"],
                    ["PA02", 5, 4, 5, "↑1 ở KB02"]],
        "dgvTrongSo": [["TC01 Khoảng cách đến đường GT (chính)", "0,255", "0,204", "0,230", "0,281", "0,306"], ["TC02 Khoảng cách đến biên vùng ngập", "0,244", "0,261", "0,252", "0,236", "0,227"],
                       ["TC03 Khoảng cách đến khu dân cư", "0,233", "0,249", "0,241", "0,225", "0,217"], ["TC04 Độ dốc địa hình", "0,128", "0,137", "0,132", "0,124", "0,119"],
                       ["TC05 Loại sử dụng đất", "0,074", "0,079", "0,077", "0,071", "0,069"], ["TC06 Khoảng cách đến trạm hiện có", "0,065", "0,069", "0,067", "0,063", "0,061"]],
        "dgvHangDN": [["PA03", 1, 2, 1, 1, 1], ["PA07", 2, 1, 2, 2, 2], ["PA01", 3, 3, 3, 3, 4], ["PA05", 4, 4, 4, 4, 3], ["PA02", 5, 5, 5, 5, 5]],
    },
    nav={"btnXuat": "dlg:FrmXuatBang"},
    init=["this.dgvHangDN.Rows[0].Cells[2].Style.BackColor = Color.MistyRose;   // PA03 mất hạng 1 ở −20 %"],
    members='''public static FrmSoSanhKichBan Create(int tab)
        {
            var f = new FrmSoSanhKichBan();
            f.tabSoSanh.SelectedIndex = tab;
            return f;
        }''',
    variants=[("SoSanh", "FrmSoSanhKichBan.Create(0)"), ("DoNhay", "FrmSoSanhKichBan.Create(1)")],
)

# ---------------------------------------------------------------------------------------- UC16
PHAM_VI = FormSpec(
    "FrmPhamViPhucVu", "Xác định phạm vi phục vụ", (700, 600), group=G, kind="dialog", accept="btnChay", cancel="btnDong",
    covers=["UC16", "RQ-12"],
    purpose="Tạo vùng phục vụ của phương án trạm cứu hộ được chọn (vùng đệm bán kính hoặc mạng đường không ngập); tính số nhà dân / dân số được ứng cứu và so sánh phần diện tích tăng thêm với cơ sở hiện có (CoSoHienCo).",
    messages=[("Bước 2a", "Chọn theo mạng đường khi không có Network Analyst hoặc mạng đường: thông báo không khả dụng, đề nghị dùng vùng đệm."),
              ("Bước 2b", "Bán kính ≤ 0: thông báo lỗi.")],
    root=[
        Buttons("pnlBtn", right=[Btn("btnChay", "Chạy", note="Tạo vùng phục vụ, tính số nhà dân / dân số, so sánh với CoSoHienCo (RQ-12)"), Btn("btnDong", "Đóng", result="Cancel")],
                left=[Btn("btnXuat", "Xuất bảng (KK)", w=120, note="Chuyển sang UC07")]),
        Label("lblPhuongAn", "Phương án đang chọn: PA03 (hạng 1) – 41.850 m², điểm thích nghi 4,62", dock="Top", h=34, autosize=False, align="MiddleLeft", bold=True,
              color="#1F4E79", margin=(10, 0, 0, 0)),
        Group("grpPhuongPhap", "Phương pháp", [Fields("fldPP", [
            Row(None, Radio("rdoVungDem", "Vùng đệm (Buffer) theo bán kính", True)),
            Row(None, Radio("rdoMangDuong", "Theo mạng đường giao thông không ngập (cần Network Analyst)")),
            Row("Bán kính phục vụ (m)", Num("numBanKinh", 2000, 0, 100000, w=110), req=True, note="Số thực > 0 (m). VD: 2000"),
            Row(None, Hint("lblCanhBao", "⚠ Không có Network Analyst hoặc mạng đường: phương pháp này không khả dụng, hãy dùng vùng đệm.", autosize=False, h=22)),
        ], lw=150)], note="Vùng đệm / Theo mạng đường không ngập"),
        Group("grpKetQua", "Kết quả và so sánh với cơ sở hiện có (CoSoHienCo)", [
            Grid("dgvKetQua", [Col("ChiTieu", "Chỉ tiêu", w=190), Col("PA", "Phương án PA03", w=100), Col("Co", "Cơ sở hiện có", w=100), Col("ChenhLech", "Tăng thêm", w=100)],
                 dock="Fill", note="Vùng phục vụ tạo lớp PhamViPhucVu; so sánh phần diện tích tăng thêm so với cơ sở hiện có")], dock="Fill"),
    ],
    sample={"dgvKetQua": [["Diện tích vùng phục vụ (ha)", "1.256,6", "2.841,3", "+ 812,4 (+28,6 %)"], ["Số nhà dân được ứng cứu", "1.248", "5.930", "+ 674"],
                          ["Dân số được ứng cứu (người)", "4.870", "22.410", "+ 2.610"], ["Vùng đệm / mạng đường", "Buffer 2.000 m", "Buffer 2.000 m", "—"]]},
    nav={"btnXuat": "dlg:FrmXuatBang"},
    init=["this.lblCanhBao.Visible = false;"],
)

# ---------------------------------------------------------------------------------------- UC17
XUAT_BAO_CAO = FormSpec(
    "FrmXuatBaoCao", "Xuất báo cáo quyết định", (820, 620), group=G, kind="dialog", accept="btnXuat", cancel="btnDong",
    covers=["UC17", "RQ-13"],
    purpose="Xuất hồ sơ báo cáo quyết định: bảng bộ tiêu chí, ma trận AHP, vector trọng số, CR, bảng thống kê diện tích thích nghi, bảng xếp hạng phương án (CSV/Excel) và bản đồ thích nghi / bản đồ phương án được chọn (PNG/PDF).",
    messages=[("Bước 2a", "Thiếu kết quả của bước trước (chưa có bảng xếp hạng…): thông báo thành phần thiếu, đề nghị chạy use case tương ứng."),
              ("Bước 3a", "Lỗi ghi tệp: thông báo lỗi, giữ các tệp đã xuất thành công."),
              ("Bước 4", "Hoàn tất: liệt kê các tệp đã tạo (FrmKetQuaXuat).")],
    root=[
        Buttons("pnlBtn", right=[Btn("btnXuat", "Xuất", note="Xuất các bảng ra CSV/Excel (include UC07) và bản đồ ra PNG/PDF (include UC10) vào thư mục BaoCao"), Btn("btnDong", "Đóng", result="Cancel")],
                left=[Btn("btnChonTatCa", "Chọn tất cả", w=100, note="Chọn mọi thành phần sẵn sàng"), Btn("btnBoChon", "Bỏ chọn", w=90, note="Bỏ chọn mọi thành phần")]),
        Progress("prgXuat", 0, dock="Bottom", h=12),
        Group("grpDich", "Phương án và thư mục lưu", [Fields("fldDich", [
            Row("Phương án được chọn", Combo("cboPhuongAn", ["PA03 – hạng 1 (4,62)", "PA07 – hạng 2 (4,55)", "PA01 – hạng 3 (4,48)", "PA05 – hạng 4 (4,41)", "PA02 – hạng 5 (4,36)"]), req=True,
                note="Một phương án trong bảng xếp hạng. VD: PA01"),
            Row("Thư mục lưu", [Text("txtThuMuc", r"D:\CuuHoLu\BaoCao", w=420), Btn("btnDuyet", "Duyệt…", w=80, note="Chọn thư mục lưu")], req=True,
                note="Thư mục ghi được. VD: D:\\CuuHoLu\\BaoCao"),
        ], lw=140)]),
        Group("grpThanhPhan", "Thành phần báo cáo (chọn ít nhất 1)", [
            Grid("dgvThanhPhan", [Col("Xuat", "Xuất", "check", w=35), Col("TP", "Thành phần", w=220), Col("DinhDang", "Định dạng", w=90), Col("Tep", "Tệp đầu ra", w=190), Col("TT", "Trạng thái", w=170)],
                 dock="Fill", ro=False, note="Danh sách thành phần báo cáo, mặc định chọn tất cả thành phần sẵn sàng")], dock="Fill"),
    ],
    sample={"dgvThanhPhan": [
        [True, "Bảng bộ tiêu chí", "Excel (.xlsx)", "BoTieuChi.xlsx", "Sẵn sàng"], [True, "Ma trận so sánh cặp AHP", "Excel (.xlsx)", "MaTranAHP.xlsx", "Sẵn sàng"],
        [True, "Vector trọng số và chỉ số CR", "Excel (.xlsx)", "TrongSo_CR.xlsx", "Sẵn sàng"], [True, "Bảng thống kê diện tích thích nghi", "Excel (.xlsx)", "DienTichThichNghi.xlsx", "Sẵn sàng"],
        [True, "Bảng xếp hạng phương án", "Excel (.xlsx)", "BangXepHang.xlsx", "Sẵn sàng"], [True, "Bản đồ thích nghi", "PDF", "BanDoThichNghi.pdf", "Sẵn sàng"],
        [True, "Bản đồ phương án được chọn", "PDF", "BanDoPhuongAn_PA03.pdf", "Sẵn sàng"],
        [False, "Bảng phạm vi phục vụ (KK)", "Excel (.xlsx)", "PhamViPhucVu.xlsx", "Thiếu: chưa chạy UC16 – Xác định phạm vi phục vụ"],
    ]},
    nav={"btnXuat": ("code:FormHub.ShowDialogForm(FrmKetQuaXuat.Create(\"BoTieuChi.xlsx\", \"MaTranAHP.xlsx\", \"TrongSo_CR.xlsx\", \"DienTichThichNghi.xlsx\", "
                     "\"BangXepHang.xlsx\", \"BanDoThichNghi.pdf\", \"BanDoPhuongAn_PA03.pdf\"), this)", ["FrmKetQuaXuat"])},
    init=["this.dgvThanhPhan.Rows[7].DefaultCellStyle.ForeColor = Color.Firebrick;", "this.dgvThanhPhan.Rows[7].Cells[0].ReadOnly = true;"],
)

SPECS = [SO_SANH, PHAM_VI, XUAT_BAO_CAO]
