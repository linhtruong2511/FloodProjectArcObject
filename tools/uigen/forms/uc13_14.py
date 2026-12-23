"""UC13 Xây dựng bản đồ thích nghi (4 UserControl trong 1 form), UC14 Lựa chọn và xếp hạng phương án."""
from dsl import *
from forms._common import *

G = "UC13_14"

# ---------------------------------------------------------------------------------------- UC13.1
UC_TAO_LOP = FormSpec(
    "UcTaoLopTieuChi", "Tạo lớp tiêu chí", (1060, 560), group=G, kind="usercontrol",
    covers=["UC13.1", "RQ-03", "RQ-04"],
    purpose="Tạo các lớp tiêu chí raster: khoảng cách Euclide (vùng ngập lịch sử, giao thông, sông hồ, dân cư, cơ sở hiện có), chuyển Vector sang Raster (sử dụng đất, vùng ngập, vùng cấm; Snap Raster) và độ dốc từ DEM.",
    messages=[("Bước 2a", "Lớp nguồn rỗng hoặc thiếu: thông báo lỗi, bỏ qua tiêu chí đó và liệt kê ở cuối."),
              ("Bước 2b", "Lớp nguồn khác hệ tọa độ: cảnh báo CRS (NT-12), chiếu lại theo môi trường trước khi tính.")],
    root=[
        Hint("lblMoiTruong", "Môi trường phân tích dùng chung: Extent RanhGioiNghienCuu · CellSize 30 m · VN-2000 / UTM 48N (EPSG:3405) · Snap Raster: DEM_30m. "
                             "Chọn các tiêu chí cần tạo lớp rồi nhấn \"Xác nhận chạy\".", dock="Top", h=44, autosize=False, margin=(10, 6, 10, 0)),
        Buttons("pnlBtn", right=[Btn("btnChay", "Xác nhận chạy", w=130, note="Kiểm tra môi trường phân tích; tính Euclide, chuyển vector → raster, độ dốc; thêm lớp kết quả vào bản đồ"),
                                 Btn("btnDung", "Dừng", note="Dừng tiến trình đang chạy")],
                left=[Btn("btnTatCa", "Chọn tất cả", w=100, note="Chọn mọi tiêu chí cần tạo lớp")]),
        Panel("pnlLog", [Progress("prgTao", 62, dock="Top", h=18), Rich("rtbLog", dock="Fill")], dock="Bottom", h=150, pad=(10, 4, 10, 4)),
        Grid("dgvTao", [Col("Tao", "Tạo", "check", w=35), Col("Ma", "Mã", w=45), Col("Ten", "Tiêu chí", w=190), Col("Lop", "Lớp nguồn", w=100),
                        Col("ThaoTac", "Thao tác", w=130), Col("ThamSo", "Trường / tham số", w=110), Col("TrangThai", "Trạng thái", w=110), Col("KetQua", "Lớp kết quả", w=130)],
             dock="Fill", ro=False, note="Danh sách tiêu chí cần tạo lớp raster và nguồn của từng tiêu chí"),
    ],
    sample={"dgvTao": [
        [True, "TC01", "Khoảng cách đến đường giao thông", "GiaoThong", "Khoảng cách Euclide", "—", "Hoàn tất", "Euc_GiaoThong"],
        [True, "TC02", "Khoảng cách đến biên vùng ngập lịch sử", "VungNgapLichSu", "Khoảng cách Euclide", "—", "Hoàn tất", "Euc_VungNgap"],
        [True, "TC03", "Khoảng cách đến khu dân cư", "DanCu", "Khoảng cách Euclide", "—", "Đang chạy…", "Euc_DanCu"],
        [True, "RB02", "Khoảng cách đến sông hồ", "ThuyHe", "Khoảng cách Euclide", "—", "Chờ chạy", "Euc_ThuyHe"],
        [True, "TC06", "Khoảng cách đến trạm hiện có", "CoSoHienCo", "Khoảng cách Euclide", "—", "Chờ chạy", "Euc_CoSo"],
        [True, "TC05", "Loại sử dụng đất", "SuDungDat", "Vector → Raster", "LoaiDat", "Chờ chạy", "R_SuDungDat"],
        [True, "RB01", "Vùng ngập lịch sử (ràng buộc)", "VungNgapLichSu", "Vector → Raster", "MaNgap", "Chờ chạy", "R_VungNgap"],
        [True, "RB04", "Vùng cấm (ràng buộc)", "VungCam", "Vector → Raster", "LoaiVungCam", "Lỗi: lớp nguồn rỗng – bỏ qua", "—"],
        [True, "TC04", "Độ dốc địa hình", "DEM_30m", "Độ dốc (Slope)", "Độ (°)", "Chờ chạy", "Slope_DEM"],
    ]},
    init=["this.rtbLog.Text = \"[14:02:11] Kiểm tra môi trường phân tích … OK\\r\\n[14:02:12] Euc_GiaoThong … hoàn tất (3,4 s)\\r\\n\" +\n                \"[14:02:15] Euc_VungNgap … hoàn tất (2,9 s)\\r\\n[14:02:18] Euc_DanCu … đang chạy\\r\\n\" +\n                \"[14:02:18] CẢNH BÁO: VungCam rỗng – bỏ qua RB04\";"],
)

# ---------------------------------------------------------------------------------------- UC13.2
UC_CHUAN_HOA = FormSpec(
    "UcChuanHoa", "Chuẩn hóa tiêu chí", (1060, 560), group=G, kind="usercontrol",
    covers=["UC13.2", "RQ-05"],
    inputs=[["Bảng phân loại (chỉnh khi xem trước)", "Bảng nhập (DataGridView, cột Từ / Đến / Điểm)", "dgvNguong", "Không", "Khoảng liên tục, không chồng lấn; điểm 1–5. VD: 0–15° → 5 (độ dốc)"]],
    purpose="Đưa các lớp tiêu chí về thang điểm thống nhất (1–5 hoặc 0–1) bằng Phân loại lại theo bảng ngưỡng (Reclassify) hoặc chuẩn hóa tuyến tính Min–Max có xét chiều Lợi / Hại; xem trước và chỉnh bảng phân loại.",
    messages=[("Bước 2a", "Bảng phân loại chồng lấn hoặc bỏ sót giá trị: thông báo lỗi."),
              ("Bước 3a", "Min = Max (lớp hằng): cảnh báo không thể chuẩn hóa Min–Max.")],
    root=[
        Buttons("pnlBtn", right=[Btn("btnXemTruoc", "Xem trước", note="Hiển thị lớp xem trước theo thang 1–5 hoặc 0–1"),
                                 Btn("btnApDung", "Áp dụng", note="Tạo lớp tiêu chí chuẩn hóa: Reclassify hoặc Min–Max có xét chiều Lợi/Hại (RQ-05)")],
                left=[Btn("btnTatCa", "Chuẩn hóa tất cả", w=130, note="Chuẩn hóa lần lượt mọi tiêu chí nhân tố")]),
        Split("splitChuan", [
            Group("grpDs", "Tiêu chí nhân tố", [
                Grid("dgvTieuChi", [Col("Ma", "Mã", w=40), Col("Ten", "Tiêu chí", w=150), Col("TT", "Trạng thái", w=80)], dock="Fill", note="Danh sách tiêu chí cần chuẩn hóa")],
                  dock="Fill"),
        ], [
            Panel("pnlPhai", [
                Fields("fldChuan", [
                    Row("Tiêu chí", Combo("cboTieuChi", ["TC01 Khoảng cách đến đường giao thông", "TC02 Khoảng cách đến biên vùng ngập", "TC03 Khoảng cách đến khu dân cư",
                                                         "TC04 Độ dốc địa hình", "TC05 Loại sử dụng đất", "TC06 Khoảng cách đến trạm hiện có"]), req=True),
                    Row("Phương pháp", Text("txtPhuongPhap", "Phân loại lại theo bảng ngưỡng (Reclassify)", readonly=True), "Chiều tác động", Text("txtChieu", "Hại (càng gần càng tốt)", readonly=True),
                        note="Lấy từ khai báo ở UC11"),
                    Row("Thang điểm", Combo("cboThang", ["1 – 5", "0 – 1"], w=100), "Lớp kết quả", Text("txtKetQua", "N_GiaoThong", readonly=True)),
                ], cols=4, lw=100, lw2=110, dock="Top"),
                Split("splitXem", [
                    Group("grpBang", "Bảng phân loại (chỉnh nếu cần)", [
                        Grid("dgvNguong", [Col("Tu", "Từ (m)", w=80), Col("Den", "Đến (m)", w=80), Col("Diem", "Điểm", w=60)], dock="Fill", ro=False,
                             note="Khoảng liên tục, không chồng lấn; điểm 1–5. VD: 0–15° → 5 (độ dốc)")], dock="Fill"),
                ], [
                    Group("grpXem", "Xem trước", [Picture("picXem", "Xem trước lớp N_GiaoThong\n(thang 1 – 5)", dock="Fill")], dock="Fill"),
                ], dist=300, dock="Fill"),
            ], dock="Fill"),
        ], dist=330, fixed="Panel1"),
    ],
    sample={"dgvTieuChi": [["TC01", "Khoảng cách đến đường giao thông", "Đã chuẩn hóa"], ["TC02", "Khoảng cách đến biên vùng ngập", "Đã chuẩn hóa"],
                           ["TC03", "Khoảng cách đến khu dân cư", "Chưa"], ["TC04", "Độ dốc địa hình", "Chưa"], ["TC05", "Loại sử dụng đất", "Chưa"],
                           ["TC06", "Khoảng cách đến trạm hiện có", "Chưa"]],
            "dgvNguong": [["0", "500", "5"], ["500", "1000", "4"], ["1000", "2000", "3"], ["2000", "5000", "2"], ["5000", "∞", "1"]]},
)

# ---------------------------------------------------------------------------------------- UC13.3
UC_RANG_BUOC = FormSpec(
    "UcRangBuoc", "Tạo ràng buộc", (1060, 560), group=G, kind="usercontrol",
    covers=["UC13.3", "RQ-06"],
    purpose="Tạo từng lớp ràng buộc nhị phân (0 – loại trừ: vùng ngập lịch sử, hành lang sông < 100 m, độ dốc > 15°, vùng cấm; 1 – được xét) và nhân tích hợp thành lớp ràng buộc tổng hợp C_total = Π cj.",
    messages=[("Bước 2a", "C_total toàn 0 (không còn ô được xét): cảnh báo, đề nghị xem lại ngưỡng ràng buộc.")],
    root=[
        Buttons("pnlBtn", right=[Btn("btnTao", "Tạo ràng buộc", w=130, note="Tạo từng lớp nhị phân cj và nhân thành C_total (RQ-06)")]),
        Panel("pnlDs", [Grid("dgvRB", [Col("Tao", "Tạo", "check", w=35), Col("Ma", "Mã", w=45), Col("Ten", "Ràng buộc", w=210), Col("Lop", "Lớp nguồn", w=110),
                                       Col("DK", "Điều kiện loại trừ (cj = 0)", w=220), Col("TT", "Trạng thái", w=90)], dock="Fill", ro=False,
                        note="Các tiêu chí ràng buộc: vùng ngập lịch sử, hành lang sông, độ dốc, vùng cấm")], dock="Top", h=170, pad=(10, 6, 10, 0)),
        Group("grpNguong", "Ngưỡng ràng buộc", [Fields("fldNguong", [
            Row("Hành lang sông (m)", Num("numHanhLang", 100, 1, 10000, w=100), "Độ dốc tối đa (°)", Num("numDoDoc", 15, 1, 90, w=100), req=True,
                note="Hành lang sông 100 m; độ dốc 15° (theo SRS). VD: 100"),
        ], cols=4, lw=150, lw2=150)], dock="Top"),
        Split("splitRB", [
            Group("grpKetQua", "Lớp ràng buộc tổng hợp", [Fields("fldKetQua", [
                Row("Công thức", Text("txtCongThuc", "C_total = c1 × c2 × c3 × c4 (0 = loại trừ, 1 = được xét)", readonly=True)),
                Row("Ô được xét (=1)", Text("txtDuocXet", "1.842.310 ô  (60,7 %)", readonly=True)),
                Row("Ô bị loại (=0)", Text("txtBiLoai", "1.191.690 ô  (39,3 %)", readonly=True)),
                Row(None, Label("lblCanhBao", "⚠ C_total toàn 0: không còn ô được xét. Hãy xem lại ngưỡng ràng buộc.", autosize=False, h=36, color="#C62828"), h=42),
            ], lw=120)], dock="Fill"),
        ], [Group("grpXem", "Xem trước C_total", [Picture("picCtotal", "Lớp ràng buộc tổng hợp C_total\n(đen = loại trừ, trắng = được xét)", dock="Fill")], dock="Fill")],
              dist=520, dock="Fill"),
    ],
    sample={"dgvRB": [[True, "RB01", "Vùng ngập lịch sử", "VungNgapLichSu", "Nằm trong vùng ngập lịch sử", "Đã tạo"],
                      [True, "RB02", "Hành lang sông < 100 m", "ThuyHe", "Khoảng cách tới sông < 100 m", "Đã tạo"],
                      [True, "RB03", "Độ dốc > 15°", "DEM_30m", "Độ dốc > 15°", "Đã tạo"],
                      [True, "RB04", "Vùng cấm", "VungCam", "Nằm trong vùng cấm", "Chờ tạo"]]},
    init=["this.lblCanhBao.Visible = false;"],
)

# ---------------------------------------------------------------------------------------- UC13.4
UC_CHONG_XEP = FormSpec(
    "UcChongXep", "Chồng xếp và bản đồ thích nghi", (1060, 560), group=G, kind="usercontrol",
    covers=["UC13.4", "RQ-08"],
    inputs=[["Ngưỡng phân mức S", "Bảng nhập (DataGridView, cột Mức / Từ / Đến)", "dgvNguongS", "Không (mặc định chia đều)", "Tăng dần trong miền giá trị S. VD: ≥ 4,0: Rất phù hợp"]],
    purpose="Tính chỉ số thích nghi S = (Σ wi·xi) × Π cj bằng Map Algebra; phân S thành 4 mức (Rất phù hợp, Phù hợp, Ít phù hợp, Không phù hợp); hiển thị bản đồ thích nghi kèm chú giải và thống kê diện tích, tỷ lệ %.",
    messages=[("Bước 1a", "Lớp tiêu chí không đồng nhất lưới hoặc thiếu lớp chuẩn hóa: thông báo, chỉ ra lớp lỗi, dừng."),
              ("Bước 2a", "Trọng số chưa áp dụng hoặc CR ≥ 0,10: chặn chạy, đề nghị quay lại UC12.")],
    root=[
        Buttons("pnlBtn", right=[Btn("btnChay", "Chạy", note="Tính S bằng Map Algebra, phân 4 mức, hiển thị bản đồ và thống kê diện tích (RQ-08)"),
                                 Btn("btnXemBanDo", "Xem trên bản đồ", w=130, note="Thêm / hiển thị lớp thích nghi trên bản đồ chính")],
                left=[Btn("btnKyHieu", "Chỉnh hiển thị raster…", w=160, note="Mở FrmKyHieuRaster (UC04) để chỉnh dải màu / độ trong suốt")]),
        Group("grpKiemTra", "Kiểm tra đầu vào", [Fields("fldKiemTra", [
            Row(None, Label("lblK1", "✔ 6 lớp tiêu chí chuẩn hóa cùng phạm vi, kích thước ô 30 m, EPSG:3405, căn lưới", color="#2E7D32")),
            Row(None, Label("lblK2", "✔ Lớp ràng buộc tổng hợp C_total đã tạo", color="#2E7D32")),
            Row(None, Label("lblK3", "✔ Trọng số đã áp dụng, CR = 0,005 < 0,10", color="#2E7D32")),
        ], pad=(10, 4, 10, 4))], dock="Top"),
        Split("splitXep", [
            Panel("pnlTrai", [
                Group("grpCongThuc", "Công thức", [Fields("fldCT", [
                    Row(None, Label("lblCT", "S = (Σ wᵢ · xᵢ) × Π cⱼ", bold=True, size=11)),
                    Row("Trọng số", Text("txtW", "0,255 · 0,244 · 0,233 · 0,128 · 0,074 · 0,065", readonly=True)),
                ], lw=80)], dock="Top"),
                Group("grpNguongS", "Ngưỡng phân mức S (mặc định chia đều)", [
                    Grid("dgvNguongS", [Col("Mau", "Màu", w=25), Col("Muc", "Mức", w=100), Col("Tu", "Từ", w=45), Col("Den", "Đến", w=45)], dock="Fill", ro=False,
                         note="Ngưỡng tăng dần trong miền giá trị S. VD: ≥ 4,0: Rất phù hợp")], dock="Fill"),
            ], dock="Fill"),
        ], [
            Split("splitKQ", [
                Group("grpDienTich", "Thống kê diện tích theo mức", [
                    Grid("dgvDienTich", [Col("Mau", "Màu", w=25), Col("Muc", "Mức thích nghi", w=120), Col("DT", "Diện tích (ha)", w=80), Col("Pct", "Tỷ lệ %", w=60)], dock="Fill",
                         note="Diện tích và tỷ lệ % từng mức thích nghi")], dock="Fill"),
            ], [
                Group("grpBieuDo", "Biểu đồ diện tích", [Chart("chtDienTich", ["Diện tích (ha)"], dock="Fill")], dock="Fill"),
            ], orient="H", dist=215, dock="Fill"),
        ], dist=430, fixed="Panel1"),
    ],
    sample={"dgvNguongS": [["#1A9850", "Rất phù hợp", "4,00", "5,00"], ["#A6D96A", "Phù hợp", "3,00", "4,00"], ["#FEE08B", "Ít phù hợp", "2,00", "3,00"],
                           ["#D73027", "Không phù hợp", "0,00", "2,00"]],
            "dgvDienTich": [["#1A9850", "Rất phù hợp", "1.284,5", "4,7 %"], ["#A6D96A", "Phù hợp", "5.920,3", "21,5 %"], ["#FEE08B", "Ít phù hợp", "9.874,1", "35,9 %"],
                            ["#D73027", "Không phù hợp", "10.421,0", "37,9 %"], ["", "Tổng", "27.499,9", "100 %"]],
            "chtDienTich": [[("Rất phù hợp", 1284.5), ("Phù hợp", 5920.3), ("Ít phù hợp", 9874.1), ("Không phù hợp", 10421.0)]]},
    init=["FormHub.PaintSwatches(this.dgvNguongS, 0);", "FormHub.PaintSwatches(this.dgvDienTich, 0);"],
    nav={"btnKyHieu": "dlg:FrmKyHieuRaster"},
)

# ---------------------------------------------------------------------------------------- UC13 (form chứa)
BAN_DO_THICH_NGHI = FormSpec(
    "FrmBanDoThichNghi", "Xây dựng bản đồ thích nghi", (1100, 680), group=G, kind="window",
    covers=["UC13.1", "UC13.2", "UC13.3", "UC13.4", "RQ-03", "RQ-04", "RQ-05", "RQ-06", "RQ-08"],
    purpose="Quy trình 4 bước xây dựng bản đồ thích nghi (KB2): tạo lớp tiêu chí → chuẩn hóa → tạo ràng buộc → chồng xếp có trọng số và thống kê diện tích. Mỗi bước là một tab (UserControl).",
    messages=[("Điều kiện", "Kịch bản phải có trọng số với CR < 0,10 (UC12); nếu chưa áp dụng hoặc CR ≥ 0,10 thì chặn chạy và đề nghị quay lại UC12.")],
    root=[
        Buttons("pnlBtn", right=[Btn("btnDong", "Đóng", result="Cancel")], left=[Btn("btnTrongSo", "Xác định trọng số…", w=150, note="Quay lại UC12")]),
        Panel("pnlKichBan", [Label("lblKichBan", "Kịch bản: KB01 – Cơ sở   ·   Môi trường: RanhGioiNghienCuu, 30 m, EPSG:3405   ·   Trọng số: đã áp dụng, CR = 0,005 (nhất quán)",
                                   dock="Fill", autosize=False, align="MiddleLeft", color="#1F4E79", bold=True)], dock="Top", h=36, pad=(10, 0, 0, 0)),
        Tabs("tabBuoc", [
            Page("tpTao", "1. Tạo lớp tiêu chí", [Uc("ucTao", "UcTaoLopTieuChi")]),
            Page("tpChuan", "2. Chuẩn hóa", [Uc("ucChuan", "UcChuanHoa")]),
            Page("tpRangBuoc", "3. Ràng buộc", [Uc("ucRangBuoc", "UcRangBuoc")]),
            Page("tpChongXep", "4. Chồng xếp & bản đồ thích nghi", [Uc("ucChongXep", "UcChongXep")]),
        ], dock="Fill"),
    ],
    nav={"btnTrongSo": "dlg:FrmTrongSoAHP"},
    members='''public static FrmBanDoThichNghi Create(int tab)
        {
            var f = new FrmBanDoThichNghi();
            f.tabBuoc.SelectedIndex = tab;
            return f;
        }''',
    variants=[("Buoc1", "FrmBanDoThichNghi.Create(0)"), ("Buoc2", "FrmBanDoThichNghi.Create(1)"), ("Buoc3", "FrmBanDoThichNghi.Create(2)"),
              ("Buoc4", "FrmBanDoThichNghi.Create(3)")],
)

# ---------------------------------------------------------------------------------------- UC14
LUA_CHON_PA = FormSpec(
    "FrmLuaChonPhuongAn", "Lựa chọn và xếp hạng phương án", (1140, 660), group=G, kind="tool",
    covers=["UC14", "RQ-09", "RQ-10"],
    purpose="Trích xuất vùng ứng viên (mức Rất phù hợp hoặc S ≥ ngưỡng, diện tích tối thiểu), tính diện tích, điểm thích nghi trung bình, khoảng cách đến đường, số hộ dân trong bán kính phục vụ, độ dốc trung bình; xếp hạng và làm nổi bật phương án trên bản đồ.",
    messages=[("Bước 2a", "Ngưỡng ngoài miền giá trị S, diện tích hoặc số phương án ≤ 0: thông báo lỗi."),
              ("Bước 3a", "Không có vùng nào thỏa mãn: thông báo, đề nghị hạ ngưỡng S hoặc diện tích tối thiểu."),
              ("Bước 5a", "Số vùng ít hơn số phương án yêu cầu: hiển thị tất cả vùng có được, kèm thông báo.")],
    root=[
        Status("statusPA", [SL("slKetQua", "Đã tạo lớp VungUngVien: 14 vùng sau lọc · hiển thị 5 phương án đầu", spring=True), SL("slKB", "KB01 – Cơ sở", w=130, border=True)]),
        Buttons("pnlBtn", right=[Btn("btnDong", "Đóng", result="Cancel")],
                left=[Btn("btnPhongTo", "Phóng tới phương án", w=150, note="Phóng đến và làm nổi bật phương án đang chọn"),
                      Btn("btnPhamVi", "Xác định phạm vi phục vụ (KK)", w=210, note="Chuyển sang UC16"),
                      Btn("btnXuat", "Xuất bảng xếp hạng (KK)", w=170, note="Chuyển sang UC07")], h=48),
        Group("grpThamSo", "Tham số trích xuất", [Fields("fldThamSo", [
            Row("Mức / ngưỡng S", [Radio("rdoMuc", "Mức Rất phù hợp", True), Radio("rdoNguong", "S ≥"), Num("numNguong", 4, 0, 5, 2, w=80)], "Diện tích tối thiểu (m²)",
                Num("numDienTich", 5000, 1, 100000000, w=110), req=True, note="Mức Rất phù hợp, hoặc S trong miền giá trị của bản đồ thích nghi | Số thực > 0 (m²). VD: 5000"),
            Row("Số phương án đề xuất", Num("numSoPA", 5, 1, 1000, w=80), "Bán kính phục vụ (m)", Num("numBanKinh", 2000, 1, 100000, w=110), req=True,
                note="Số nguyên ≥ 1. VD: 5 | Số thực > 0 (m). VD: 2000"),
        ], cols=4, lw=150, lw2=150)], dock="Top"),
        Panel("pnlChay", [Flow("flwChay", [Btn("btnChay", "Chạy trích xuất", w=140, note="Lọc ô đạt điều kiện, raster → polygon, loại mảnh nhỏ, tính chỉ tiêu, xếp hạng (RQ-09, RQ-10)")],
                               dock="Fill", flow="LTR", pad=(8, 0, 0, 0))], dock="Top", h=38),
        Split("splitPA", [
            Group("grpXepHang", "Bảng xếp hạng phương án (nhấp dòng để phóng tới và làm nổi bật)", [
                Grid("dgvXepHang", [Col("Hang", "Hạng", w=40), Col("Ma", "Mã PA", w=55), Col("DT_m2", "Diện tích (m²)", w=85), Col("DT_ha", "Diện tích (ha)", w=75),
                                    Col("Diem", "Điểm TN TB", w=75), Col("KC", "KC đường (m)", w=80), Col("Ho", "Số hộ / nhà trong 2.000 m", w=120), Col("Doc", "Độ dốc TB (°)", w=80)],
                     dock="Fill", note="Bảng xếp hạng N phương án đầu; nhấp chọn dòng thì phóng đến và làm nổi bật phương án")], dock="Fill"),
        ], [
            Group("grpChiTiet", "Chi tiết phương án đang chọn", [Fields("fldChiTiet", [
                Row("Mã phương án", Text("txtMa", "PA03", readonly=True)), Row("Diện tích", Text("txtDT", "41.850 m² (4,19 ha)", readonly=True)),
                Row("Điểm thích nghi TB", Text("txtDiem", "4,62", readonly=True)), Row("Khoảng cách đến đường", Text("txtKC", "85 m", readonly=True)),
                Row("Số hộ / nhà dân", Text("txtHo", "1.248 trong bán kính 2.000 m", readonly=True)), Row("Độ dốc trung bình", Text("txtDoc", "2,1°", readonly=True)),
                Row("Tâm vùng", Text("txtTam", "X 584.210 · Y 2.318.775", readonly=True)),
                Row(None, Picture("picPA", "Vị trí phương án PA03\ntrên bản đồ thích nghi", dock="Fill", h=120), h=128),
            ], lw=130)], dock="Fill"),
        ], dist=720, fixed="Panel2"),
    ],
    sample={"dgvXepHang": [[1, "PA03", "41.850", "4,19", "4,62", "85", "1.248", "2,1"], [2, "PA07", "36.200", "3,62", "4,55", "140", "1.103", "2,8"],
                           [3, "PA01", "28.900", "2,89", "4,48", "210", "962", "3,4"], [4, "PA05", "22.350", "2,24", "4,41", "95", "887", "1,9"],
                           [5, "PA02", "17.600", "1,76", "4,36", "320", "1.015", "4,5"]]},
    nav={"btnPhamVi": "dlg:FrmPhamViPhucVu", "btnXuat": "dlg:FrmXuatBang"},
    init=["this.dgvXepHang.Rows[0].Selected = true;"],
)

SPECS = [UC_TAO_LOP, UC_CHUAN_HOA, UC_RANG_BUOC, UC_CHONG_XEP, BAN_DO_THICH_NGHI, LUA_CHON_PA]
