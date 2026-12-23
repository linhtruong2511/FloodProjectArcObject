"""UC05 Quản lý dữ liệu thuộc tính, UC06 Truy vấn và thống kê, UC07 Xuất bảng ra CSV/Excel."""
from dsl import *
from forms._common import *
from forms._icons import apply as apply_icons

G = "UC05_07"
ASK = 'MessageBox.Show(this, {0}, {1}, MessageBoxButtons.YesNo, MessageBoxIcon.Question)'

# ---------------------------------------------------------------------------------------- UC05
BANG_THUOC_TINH = FormSpec(
    "FrmBangThuocTinh", "Bảng thuộc tính – DanCu", (1000, 620), group=G, kind="window",
    covers=["UC05.1", "UC05.2", "UC05.3", "NT-13", "NT-14", "NT-15", "NT-16"],
    inputs=[["Giá trị thuộc tính", "Ô của dgvBang: TextBox, hoặc ComboBox với trường có miền giá trị (domain)", "dgvBang", "Theo trường", "Đúng kiểu; thuộc domain nếu có. VD: LoaiDat = Đất ở"]],
    purpose="Xem bảng thuộc tính của lớp trên DataGridView (phân trang với lớp > 10.000 bản ghi), liên kết hai chiều bảng – bản đồ, "
            "quản lý trường (thêm, xóa, tính diện tích / chiều dài) và chỉnh sửa giá trị thuộc tính.",
    messages=[
        ("UC05.1 – 1a", "Lớp không có bản ghi: hiển thị bảng rỗng kèm thông báo \"Lớp này chưa có bản ghi\"."),
        ("UC05.2 – 2b", "Xóa trường: hỏi xác nhận; trường hệ thống (OBJECTID, Shape) không được xóa."),
        ("UC05.3 – 1a", "Giá trị sai kiểu, rỗng ở trường bắt buộc hoặc ngoài miền giá trị: tô đỏ ô, báo lỗi, không cho lưu."),
    ],
    root=[
        apply_icons(Tool("toolBang", [
            TB("tbChonTatCa", "Chọn tất cả", "Chọn toàn bộ bản ghi"), TB("tbBoChon", "Bỏ chọn", "Bỏ chọn tất cả"),
            TB("tbPhongTo", "Phóng tới", "Phóng tới các đối tượng đang chọn"), "-",
            TB("tbThemTruong", "Thêm trường", "Thêm trường thuộc tính mới"), TB("tbXoaTruong", "Xóa trường", "Xóa trường đang chọn"),
            TB("tbTinhHinhHoc", "Tính hình học", "Tự động tính diện tích (m², ha) / chiều dài (m) từ hình học"), "-",
            TB("tbSuaForm", "Sửa Form", "Sửa thuộc tính đối tượng đang chọn trên Form"),
            TB("tbLuu", "Lưu", "Ghi thay đổi vào dữ liệu"), TB("tbHuy", "Hủy", "Khôi phục giá trị cũ"), "-",
            TB("tbXuat", "Xuất bảng (KK)", "Xuất bảng ra CSV / Excel"),
        ]), "both"),
        Status("statusBang", [SL("slSoBanGhi", "Hiển thị 1–1.000 / 12.458 bản ghi", spring=True), SL("slChon", "3 đã chọn", w=110, border=True),
                              SL("slTrangThai", "Chưa có thay đổi", w=140, border=True)]),
        Panel("pnlPhanTrang", [Flow("flwTrang", [
            Btn("btnDau", "◀◀", w=40, h=26, note="Trang đầu"), Btn("btnTruoc", "◀", w=40, h=26, note="Trang trước"),
            Label("lblTrang", "Trang", margin=(6, 7, 0, 0)), Num("numTrang", 1, 1, 13, w=60), Label("lblTong", "/ 13", margin=(0, 7, 6, 0)),
            Btn("btnSau", "▶", w=40, h=26, note="Trang sau"), Btn("btnCuoi", "▶▶", w=40, h=26, note="Trang cuối"),
            Label("lblCoTrang", "Số bản ghi / trang", margin=(20, 7, 0, 0)), Combo("cboCoTrang", ["500", "1000", "5000"], 1, w=80),
        ], dock="Fill", pad=(8, 3, 0, 0))], dock="Bottom", h=36),
        Panel("pnlLoc", [Flow("flwLoc", [
            Label("lblLop", "Lớp: DanCu (Polygon) – 12.458 bản ghi", margin=(3, 6, 20, 0), bold=True),
            Check("chkChiChon", "Chỉ hiện bản ghi đang chọn"),
        ], dock="Fill", pad=(8, 3, 0, 0))], dock="Top", h=34),
        Grid("dgvBang", [
            Col("OBJECTID", "OBJECTID", w=70, ro=True), Col("MaXa", "MaXa", w=80), Col("TenXa", "TenXa", w=140),
            Col("LoaiDat", "LoaiDat", "combo", w=110, items=["Đất ở", "Đất nông nghiệp", "Đất rừng", "Mặt nước"]),
            Col("SoHo", "SoHo", w=70), Col("DienTich_ha", "DienTich_ha", w=90, ro=True), Col("DoSauTB_m", "DoSauTB_m", w=80),
        ], dock="Fill", ro=False, note="Bảng thuộc tính; chọn dòng ↔ chọn đối tượng trên bản đồ (hai chiều)"),
    ],
    sample={"dgvBang": [
        [1, "X001", "Hồng Hà", "Đất ở", 412, 128.40, 1.2], [2, "X002", "Thượng Cát", "Đất nông nghiệp", 288, 305.12, 0.8],
        [3, "X003", "Liên Mạc", "Đất ở", 97, 88.76, 2.1], [4, "X004", "Cổ Nhuế", "Đất ở", 530, 142.90, 1.5],
        [5, "X005", "Phúc Thọ", "Đất rừng", 61, 410.55, 0.3], [6, "X006", "Tam Hiệp", "Đất nông nghiệp", 175, 260.04, 1.9],
        [7, "X007", "Vạn Phúc", "Mặt nước", 20, 75.30, 3.4], [8, "X008", "Sơn Đồng", "Đất ở", 344, 119.67, 0.9],
    ]},
    nav={"tbThemTruong": "dlg:FrmThemTruong", "tbTinhHinhHoc": "dlg:FrmTinhHinhHoc", "tbXuat": "dlg:FrmXuatBang",
         "tbSuaForm": ("code:FormHub.ShowDialogForm(FrmSuaThuocTinh.Create(false), this)", ["FrmSuaThuocTinh"]),
         "tbXoaTruong": "code:" + ASK.format('"Xóa trường \'DoSauTB_m\' khỏi lớp DanCu? Thao tác không thể hoàn tác."', '"Xóa trường"'),
         },
    init=[
        "this.dgvBang.Rows[0].Selected = true;",
        "this.dgvBang.Rows[1].Selected = true;",
        "this.dgvBang.Rows[2].Cells[\"dgvBang_SoHo\"].Style.BackColor = Color.MistyRose;   // minh họa ô sai miền giá trị (UC05.3 – 1a)",
        "this.dgvBang.Rows[2].Cells[\"dgvBang_SoHo\"].ErrorText = \"Số hộ phải là số nguyên từ 0 đến 100000\";",
        "this.dgvBang.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) this.tbSuaForm.PerformClick(); };",
    ],
)

THEM_TRUONG = FormSpec(
    "FrmThemTruong", "Thêm trường thuộc tính", (440, None), group=G, kind="dialog", accept="btnOk", cancel="btnCancel",
    covers=["UC05.2", "NT-15"],
    purpose="Thêm trường mới vào bảng thuộc tính: tên, kiểu dữ liệu, độ dài (với kiểu Text).",
    messages=[("Bước 2a", "Tên trường trùng hoặc sai quy tắc: phải bắt đầu bằng chữ cái, không dấu, không khoảng trắng, không trùng, tối đa 64 ký tự.")],
    root=[
        std_buttons("Lưu", "Hủy", "Kiểm tra tên hợp lệ, không trùng; thêm trường vào lớp", ok_result="OK", cancel_note="Hủy"),
        Fields("fldTruong", [
            Row("Tên trường", Text("txtTen", "DienTich_ha"), req=True, note="Bắt đầu bằng chữ cái, không dấu, không khoảng trắng, không trùng, ≤ 64 ký tự. VD: DienTich_ha"),
            Row("Kiểu dữ liệu", Combo("cboKieu", ["Short", "Long", "Float", "Double", "Text", "Date"], 3), req=True, note="Short, Long, Float, Double, Text, Date. VD: Double"),
            Row("Độ dài", Num("numDoDai", 50, 1, 255, w=90), req=True, note="Bắt buộc với kiểu Text: số nguyên 1–255. VD: 100"),
            Row(None, Hint("lblGoiY", "Độ dài chỉ có hiệu lực với kiểu Text.", autosize=False, h=20)),
        ], lw=110),
    ],
    init=["this.numDoDai.Enabled = false;"],
)

TINH_HINH_HOC = FormSpec(
    "FrmTinhHinhHoc", "Tính diện tích / chiều dài", (480, None), group=G, kind="dialog", accept="btnOk", cancel="btnCancel",
    covers=["UC05.2", "NT-15"],
    purpose="Tự động tính giá trị trường số từ hình học: diện tích (m², ha) hoặc chiều dài (m).",
    messages=[("Bước 3a", "Lớp điểm không có diện tích / chiều dài: không áp dụng.")],
    root=[
        std_buttons("Tính", "Đóng", "Ghi kết quả vào trường số đã chọn", ok_result="OK"),
        Group("grpDich", "Trường đích", [Fields("fldDich", [
            Row("Trường số", Combo("cboTruongSo", ["DienTich_ha", "DienTich_m2", "ChieuDai_m"]), req=True, note="Chỉ liệt kê trường số của lớp"),
        ], lw=100)]),
        Group("grpLoai", "Đại lượng cần tính", [Fields("fldLoai", [
            Row(None, Radio("rdoM2", "Diện tích (m²)")), Row(None, Radio("rdoHa", "Diện tích (ha)", True)),
            Row(None, Radio("rdoChieuDai", "Chiều dài (m) – lớp đường / tuyến")),
        ])]),
        Panel("pnlChon", [Check("chkChiChon", "Chỉ tính cho các đối tượng đang chọn (3)", dock="Fill")], dock="Top", h=32, pad=(14, 4, 10, 0)),
    ],
)

SUA_THUOC_TINH = FormSpec(
    "FrmSuaThuocTinh", "Sửa thuộc tính đối tượng", (520, None), group=G, kind="dialog", accept="btnOk", cancel="btnCancel",
    covers=["UC05.3", "UC09.2", "NT-16", "NT-24"],
    purpose="Form nhập / sửa thuộc tính của một đối tượng: dùng để sửa giá trị (UC05.3) và hiển thị ngay sau khi số hóa đối tượng mới (UC09.2); "
            "kiểm tra kiểu dữ liệu, trường bắt buộc, miền giá trị (CodedValueDomain / RangeDomain).",
    messages=[("UC05.3 – 1a", "Giá trị sai kiểu, rỗng ở trường bắt buộc hoặc ngoài miền giá trị: tô đỏ ô, báo lỗi tại trường sai, không cho lưu."),
              ("UC09.2 – 3b", "Nhấn Hủy: bỏ đối tượng vừa vẽ.")],
    root=[
        std_buttons("Lưu", "Hủy", "Kiểm tra thuộc tính; ghi thay đổi hoặc thêm đối tượng vào phiên biên tập", ok_result="OK", cancel_note="Khôi phục giá trị cũ / bỏ đối tượng vừa vẽ"),
        Hint("lblLoi", "⚠ Số hộ (SoHo) phải là số nguyên từ 0 đến 100000.", dock="Top", h=26, autosize=False, color="#C62828"),
        Fields("fldThuocTinh", [
            Row("OBJECTID", Text("txtObjectId", "15", readonly=True), note="Trường hệ thống, chỉ đọc"),
            Row("Mã xã", Text("txtMaXa", "X015"), req=True, note="Trường bắt buộc, đúng kiểu Text"),
            Row("Tên xã", Text("txtTenXa", "Đan Phượng"), req=True),
            Row("Loại đất", Combo("cboLoaiDat", ["Đất ở", "Đất nông nghiệp", "Đất rừng", "Mặt nước"]), note="Trường có miền giá trị (CodedValueDomain) → Combobox"),
            Row("Số hộ", Num("numSoHo", 0, 0, 1000000, w=120), note="RangeDomain 0–100000. VD: LoaiVungCam = QuanSu"),
            Row("Diện tích (ha)", Num("numDienTich", 0, 0, 100000, dec=2, w=120), note="Tự tính từ hình học"),
            Row("Ghi chú", Text("txtGhiChu", multiline=True, h=60), h=68),
        ], lw=110),
    ],
    init=["this.lblLoi.Visible = false;", "this.txtObjectId.TabStop = false;"],
    members='''public static FrmSuaThuocTinh Create(bool doiTuongMoi)
        {
            var f = new FrmSuaThuocTinh();
            f.Text = doiTuongMoi ? "Nhập thuộc tính đối tượng mới" : "Sửa thuộc tính đối tượng (OBJECTID = 15)";
            if (doiTuongMoi)
            {
                f.txtObjectId.Text = "(tự sinh)";
                f.txtMaXa.Text = "";
                f.txtTenXa.Text = "";
                f.numSoHo.Value = 0;
                f.numDienTich.Value = 0;
            }
            else
            {
                f.numSoHo.Value = 230;
                f.numDienTich.Value = 96.4m;
                f.txtMaXa.BackColor = System.Drawing.Color.MistyRose;
                f.lblLoi.Text = "⚠ Giá trị ngoài miền cho phép ở trường được tô đỏ.";
                f.lblLoi.Visible = true;
            }
            return f;
        }''',
    variants=[("Sua", "FrmSuaThuocTinh.Create(false)"), ("Moi", "FrmSuaThuocTinh.Create(true)")],
)

# ---------------------------------------------------------------------------------------- UC06
TRUY_VAN_THUOC_TINH = FormSpec(
    "FrmTruyVanThuocTinh", "Truy vấn theo thuộc tính", (720, 620), group=G, kind="tool", accept=None, cancel="btnDong",
    covers=["UC06.1", "NT-17"],
    purpose="Trình tạo biểu thức SQL: chọn lớp, trường, toán tử, lấy danh sách giá trị duy nhất; kiểm tra cú pháp; 4 chế độ chọn (mới, thêm vào, bớt đi, chọn trong tập đang chọn).",
    messages=[("Bước 3b", "Biểu thức sai cú pháp: thông báo lỗi tại vị trí sai, quay lại bước 2."),
              ("Bước 4a", "Không có bản ghi thỏa mãn: \"Không tìm thấy đối tượng\"."),
              ("Bước 3a", "Nhấn Kiểm tra: \"Biểu thức hợp lệ\" hoặc chỉ ra lỗi cú pháp.")],
    root=[
        Buttons("pnlBtn", right=[Btn("btnApDung", "Áp dụng", note="Kiểm tra cú pháp, chọn đối tượng theo chế độ, làm nổi bật và hiển thị số bản ghi"),
                                 Btn("btnDong", "Đóng", result="Cancel", note="Đóng cửa sổ")],
                left=[Btn("btnKiemTra", "Kiểm tra", note="Báo biểu thức đúng hoặc chỉ ra lỗi cú pháp"), Btn("btnXoa", "Xóa", note="Xóa biểu thức"),
                      Btn("btnKetQua", "Bảng kết quả…", w=120, note="Mở bảng kết quả truy vấn"),
                      Btn("btnXuat", "Xuất kết quả (KK)", w=130, note="Chuyển sang UC07 – Xuất bảng ra CSV/Excel")], h=46),
        Fields("fldLop", [
            Row("Lớp", Combo("cboLop", ["DanCu", "GiaoThong", "VungNgapLichSu", "SuDungDat"]), "Chế độ chọn",
                Combo("cboCheDo", ["Chọn mới", "Thêm vào tập chọn", "Bớt khỏi tập chọn", "Chọn trong tập đang chọn"]), req=True,
                note="Lớp vector trên bản đồ; chế độ chọn: Mới / Thêm vào / Bớt đi / Chọn trong tập đang chọn"),
        ], cols=4, lw=60, lw2=100, dock="Top"),
        Panel("pnlTren", [
            Group("grpTruong", "Trường", [ListBox("lstTruong", ["OBJECTID", "MaXa", "TenXa", "SoHo", "DienTich_ha", "LoaiDat", "DoSauTB_m"], dock="Fill")],
                  dock="Left", w=190),
            Group("grpGiaTri", "Giá trị duy nhất", [
                Panel("pnlLayGT", [Btn("btnLayGiaTri", "Lấy giá trị duy nhất", w=150, dock="Left", note="Lấy danh sách giá trị duy nhất của trường đang chọn")], dock="Bottom", h=34),
                ListBox("lstGiaTri", ["Đất ở", "Đất nông nghiệp", "Đất rừng", "Mặt nước"], dock="Fill")], dock="Right", w=230),
            Group("grpToanTu", "Toán tử", [Flow("flwToanTu", [Btn("btnOp" + n, t, w=(74 if n == "Null" else 52), h=28) for n, t in [
                ("Eq", "="), ("Ne", "<>"), ("Gt", ">"), ("Ge", ">="), ("Lt", "<"), ("Le", "<="), ("Like", "LIKE"), ("And", "AND"), ("Or", "OR"), ("Not", "NOT"), ("In", "IN"), ("Null", "IS NULL")]],
                                           dock="Fill", wrap=True, pad=(4, 2, 4, 2))], dock="Fill"),
        ], dock="Top", h=210),
        Group("grpBieuThuc", "SELECT * FROM DanCu WHERE", [Text("txtBieuThuc", "SoHo > 100 AND LoaiDat = 'Đất ở'", multiline=True, dock="Fill")], dock="Top", h=120),
        Panel("pnlKetQua", [Label("lblKetQua", "Đã chọn 128 / 12.458 đối tượng", dock="Fill", autosize=False, align="MiddleLeft", color="#2E7D32", bold=True)],
              dock="Top", h=30, pad=(10, 0, 0, 0)),
    ],
    nav={"btnXuat": "dlg:FrmXuatBang", "btnKetQua": "win:FrmKetQuaTruyVan"},
    init=["this.lstTruong.SelectedIndex = 3;", "this.cboLop.SelectedIndex = 0;", "this.cboCheDo.SelectedIndex = 0;"],
)

TRUY_VAN_KHONG_GIAN = FormSpec(
    "FrmTruyVanKhongGian", "Truy vấn theo vị trí", (560, None), group=G, kind="tool", accept="btnApDung", cancel="btnDong",
    covers=["UC06.2", "NT-27", "NT-28"],
    purpose="Chọn đối tượng theo quan hệ không gian giữa hai lớp (giao nhau, nằm trong, chứa, tiếp giáp, trong khoảng cách d) và – ở chế độ Kết hợp – "
            "đồng thời theo điều kiện thuộc tính (WhereClause + Geometry trong một lần truy vấn).",
    messages=[("Bước 2a", "Chọn quan hệ \"Trong khoảng cách\" nhưng chưa nhập d hoặc d ≤ 0: thông báo lỗi."),
              ("Bước 4a", "Không có kết quả: \"Không tìm thấy đối tượng\".")],
    root=[
        Buttons("pnlBtn", right=[Btn("btnApDung", "Áp dụng", note="Thực hiện truy vấn, làm nổi bật kết quả, hiển thị số đối tượng"),
                                 Btn("btnDong", "Đóng", result="Cancel", note="Đóng cửa sổ")],
                left=[Btn("btnXuat", "Xuất kết quả (KK)", w=130, note="Chuyển sang UC07 – Xuất bảng ra CSV/Excel")]),
        Group("grpViTri", "Quan hệ không gian", [Fields("fldViTri", [
            Row("Lớp đích", Combo("cboDich", ["DanCu", "GiaoThong", "CoSoHienCo"]), req=True, note="Lớp vector trên bản đồ. VD: DanCu"),
            Row("Quan hệ", Combo("cboQuanHe", ["Giao nhau", "Nằm trong", "Chứa", "Tiếp giáp", "Trong khoảng cách"], 4), req=True,
                note="Giao nhau / Nằm trong / Chứa / Tiếp giáp / Trong khoảng cách"),
            Row("Lớp nguồn", Combo("cboNguon", ["VungNgapLichSu", "ThuyHe", "RanhGioiNghienCuu"]), req=True, note="Lớp vector trên bản đồ. VD: VungNgapLichSu"),
            Row("Khoảng cách d (m)", Num("numD", 1000, 0, 1000000, 1, w=120), req=True, note="Bắt buộc với \"Trong khoảng cách\": số thực > 0, đơn vị m. VD: 1000"),
            Row("Chế độ chọn", Combo("cboCheDo", ["Chọn mới", "Thêm vào tập chọn", "Bớt khỏi tập chọn", "Chọn trong tập đang chọn"]), req=True),
        ], lw=130)]),
        Group("grpThuocTinh", "Điều kiện thuộc tính (chế độ Kết hợp)", [
            Panel("pnlTT", [Btn("btnTaoBieuThuc", "Trình tạo biểu thức…", w=160, dock="Bottom", h=28, note="Mở trình tạo biểu thức SQL (UC06.1)"),
                            Text("txtBieuThuc", "SoHo > 100", multiline=True, dock="Fill")], dock="Fill", pad=(8, 4, 8, 4)),
        ], dock="Top", h=110),
        Panel("pnlKetQua", [Label("lblKetQua", "Kết quả: 37 đối tượng DanCu cách VungNgapLichSu ≤ 1.000 m và SoHo > 100", dock="Fill", autosize=False,
                                  align="MiddleLeft", color="#2E7D32")], dock="Top", h=36, pad=(10, 0, 8, 0)),
    ],
    nav={"btnXuat": "dlg:FrmXuatBang", "btnTaoBieuThuc": "tool:FrmTruyVanThuocTinh"},
    members='''public static FrmTruyVanKhongGian Create(bool ketHop)
        {
            var f = new FrmTruyVanKhongGian();
            f.Text = ketHop ? "Truy vấn kết hợp (thuộc tính + vị trí)" : "Truy vấn theo vị trí";
            if (!ketHop)
            {
                f.grpThuocTinh.Visible = false;
                f.lblKetQua.Text = "Kết quả: 52 đối tượng DanCu cách VungNgapLichSu ≤ 1.000 m";
                f.ClientSize = new System.Drawing.Size(f.ClientSize.Width, f.ClientSize.Height - f.grpThuocTinh.Height);
            }
            return f;
        }''',
    variants=[("ViTri", "FrmTruyVanKhongGian.Create(false)"), ("KetHop", "FrmTruyVanKhongGian.Create(true)")],
)

THONG_KE = FormSpec(
    "FrmThongKe", "Thống kê thuộc tính", (700, 560), group=G, kind="tool", accept="btnThongKe", cancel="btnDong",
    covers=["UC06.3", "NT-18"],
    purpose="Thống kê số lượng, tổng, trung bình, nhỏ nhất, lớn nhất, độ lệch chuẩn của trường số (diện tích ngập, độ sâu ngập, số dân) trên toàn lớp hoặc tập chọn, nhóm theo trường.",
    messages=[("Bước 2a", "Lớp không có trường số: thông báo không thể thống kê."),
              ("Bước 3a", "Chọn phạm vi tập chọn khi chưa chọn đối tượng nào: thông báo, đề nghị thống kê toàn lớp.")],
    root=[
        Buttons("pnlBtn", right=[Btn("btnThongKe", "Thống kê", note="Tính số lượng, tổng, trung bình, nhỏ nhất, lớn nhất, độ lệch chuẩn, theo nhóm nếu có"),
                                 Btn("btnDong", "Đóng", result="Cancel")],
                left=[Btn("btnXuat", "Xuất bảng (KK)", w=120, note="Chuyển sang UC07")]),
        Group("grpThamSo", "Tham số thống kê", [Fields("fldThamSo", [
            Row("Lớp", Combo("cboLop", ["DanCu", "VungNgapLichSu", "SuDungDat"]), "Trường số", Combo("cboTruong", ["DoSauTB_m", "DienTich_ha", "SoHo"]),
                req=True, note="Trường thống kê phải là trường số. VD: DoSauTB_m"),
            Row("Phạm vi", [Radio("rdoToanLop", "Toàn lớp", True), Radio("rdoTapChon", "Tập đang chọn")], "Trường nhóm",
                Combo("cboNhom", ["(Không nhóm)", "MaXa", "LoaiDat"], 1), req=True, note="Toàn lớp / Tập chọn; trường nhóm không bắt buộc. VD: nhóm theo MaXa"),
        ], cols=4, lw=70, lw2=110)], dock="Top"),
        Group("grpKetQua", "Kết quả thống kê", [
            Grid("dgvKetQua", [Col("Nhom", "Nhóm (MaXa)", w=90), Col("SoLuong", "Số lượng", w=70), Col("Tong", "Tổng", w=80), Col("TB", "Trung bình", w=80),
                               Col("Min", "Nhỏ nhất", w=70), Col("Max", "Lớn nhất", w=70), Col("DLC", "Độ lệch chuẩn", w=90)], dock="Fill", note="Kết quả thống kê, theo nhóm nếu có"),
        ], dock="Fill"),
    ],
    sample={"dgvKetQua": [["X001", "1.480", "1.776,0", "1,20", "0,10", "3,80", "0,62"], ["X002", "1.204", "963,2", "0,80", "0,05", "2,90", "0,48"],
                          ["X003", 618, "1.297,8", "2,10", "0,40", "5,20", "0,95"], ["X004", 902, "1.353,0", "1,50", "0,20", "4,10", "0,71"],
                          ["Toàn lớp", "12.458", "14.949,6", "1,20", "0,05", "5,20", "0,84"]]},
    nav={"btnXuat": "dlg:FrmXuatBang"},
)

KET_QUA_TRUY_VAN = FormSpec(
    "FrmKetQuaTruyVan", "Kết quả truy vấn", (820, 480), group=G, kind="window", added=True,
    covers=["UC06.1", "UC06.2"],
    purpose="Bảng kết quả truy vấn (bổ sung ngoài SRS, là điểm xuất phát của bước 4b “Xuất kết quả” ở UC06 → UC07): liệt kê các đối tượng được chọn, phóng tới đối tượng, xuất bảng.",
    messages=[("Bước 4a", "Không tìm thấy đối tượng: hiển thị bảng rỗng kèm thông báo.")],
    root=[
        Buttons("pnlBtn", right=[Btn("btnDong", "Đóng", result="Cancel")],
                left=[Btn("btnPhongToi", "Phóng tới tất cả", w=130, note="Phóng bản đồ tới các đối tượng trong kết quả"),
                      Btn("btnXuat", "Xuất kết quả (KK)", w=130, note="Chuyển sang UC07")]),
        Panel("pnlTieuDe", [Label("lblTieuDe", "Kết quả truy vấn: 128 đối tượng được chọn trong lớp DanCu (SoHo > 100)", dock="Fill", autosize=False, align="MiddleLeft", bold=True)],
              dock="Top", h=34, pad=(10, 0, 0, 0)),
        Grid("dgvKetQua", [Col("OBJECTID", "OBJECTID", w=70), Col("MaXa", "MaXa", w=70), Col("TenXa", "TenXa", w=140), Col("LoaiDat", "LoaiDat", w=110),
                           Col("SoHo", "SoHo", w=60), Col("DienTich_ha", "DienTich_ha", w=90)], dock="Fill", note="Các đối tượng được chọn; nhấp dòng để phóng tới"),
    ],
    sample={"dgvKetQua": [[1, "X001", "Hồng Hà", "Đất ở", 412, 128.40], [4, "X004", "Cổ Nhuế", "Đất ở", 530, 142.90], [8, "X008", "Sơn Đồng", "Đất ở", 344, 119.67],
                          [11, "X011", "Đại Mỗ", "Đất ở", 205, 98.21], [15, "X015", "Đan Phượng", "Đất ở", 230, 96.40]]},
    nav={"btnXuat": "dlg:FrmXuatBang"},
)

# ---------------------------------------------------------------------------------------- UC07
XUAT_BANG = FormSpec(
    "FrmXuatBang", "Xuất bảng ra CSV / Excel", (540, None), group=G, kind="dialog", accept="btnLuu", cancel="btnHuy", added=False,
    covers=["UC07", "NT-19"],
    purpose="Xuất toàn bộ bảng thuộc tính, kết quả truy vấn hoặc bảng xếp hạng phương án ra tệp CSV (UTF-8) / Excel (.xlsx), giữ tiếng Việt có dấu.",
    messages=[("Bước 2a", "Chọn \"Bản ghi đang chọn\" khi chưa chọn bản ghi nào: thông báo, đề nghị xuất toàn bộ."),
              ("Bước 2b", "Tệp đang mở bởi chương trình khác hoặc không ghi được: thông báo lỗi, quay lại bước 2."),
              ("Bước 3", "Xuất thành công: thông báo, cho phép mở thư mục chứa tệp (FrmKetQuaXuat).")],
    root=[
        Buttons("pnlBtn", right=[Btn("btnLuu", "Lưu", note="Ghi tệp CSV/Excel UTF-8, sau đó hiển thị thông báo xuất thành công"), Btn("btnHuy", "Hủy", result="Cancel", note="Quay về màn hình gốc, không xuất")]),
        Group("grpPhamVi", "Phạm vi xuất", [Fields("fldPhamVi", [
            Row(None, [Radio("rdoToanBo", "Toàn bộ (12.458 bản ghi)", True), Radio("rdoDangChon", "Bản ghi đang chọn (3)")], req=True, note="Toàn bộ / Bản ghi đang chọn"),
        ])]),
        Group("grpTep", "Định dạng và nơi lưu", [Fields("fldTep", [
            Row("Định dạng", Combo("cboDinhDang", ["CSV (UTF-8)", "Excel (.xlsx)"], 1, w=200), req=True, note="CSV (UTF-8) / Excel (.xlsx). VD: Excel (.xlsx)"),
            Row("Tệp đích", [Text("txtTepDich", "BangXepHang_KB01.xlsx", w=300), Btn("btnDuyet", "Duyệt…", w=80, note="Chọn nơi lưu (hộp thoại lưu tệp)")], req=True,
                note="Đường dẫn ghi được; đuôi tệp đúng định dạng. VD: BangXepHang_KB01.xlsx"),
        ], lw=100)]),
    ],
    nav={"btnLuu": "dlg:FrmKetQuaXuat"},
)

KET_QUA_XUAT = FormSpec(
    "FrmKetQuaXuat", "Kết quả xuất", (520, None), group=G, kind="dialog", accept="btnDong", cancel="btnDong", added=True,
    covers=["UC07", "UC10", "UC17"],
    purpose="Thông báo xuất thành công và liệt kê các tệp đã tạo; cho phép mở thư mục chứa tệp (dùng chung cho UC07, UC10, UC17).",
    messages=[("Nội dung", "Đã xuất thành công. Các tệp đã tạo được liệt kê bên dưới.")],
    root=[
        Buttons("pnlBtn", right=[Btn("btnMoThuMuc", "Mở thư mục", w=110, note="Mở thư mục chứa tệp trong Windows Explorer"), Btn("btnDong", "Đóng", result="OK")]),
        Label("lblThanhCong", "✔ Xuất thành công. Các tệp đã tạo:", dock="Top", h=34, autosize=False, align="MiddleLeft", color="#2E7D32", bold=True),
        Panel("pnlDs", [ListBox("lstTep", ["BangXepHang_KB01.xlsx"], dock="Fill")], dock="Top", h=130, pad=(10, 0, 10, 0)),
    ],
    members='''public static FrmKetQuaXuat Create(params string[] files)
        {
            var f = new FrmKetQuaXuat();
            f.lstTep.Items.Clear();
            f.lstTep.Items.AddRange(files);
            return f;
        }''',
)

SPECS = [BANG_THUOC_TINH, THEM_TRUONG, TINH_HINH_HOC, SUA_THUOC_TINH, TRUY_VAN_THUOC_TINH, TRUY_VAN_KHONG_GIAN, THONG_KE, KET_QUA_TRUY_VAN,
         XUAT_BANG, KET_QUA_XUAT]
