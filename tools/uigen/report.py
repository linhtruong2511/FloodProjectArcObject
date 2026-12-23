"""Sinh BaoCao_ThietKeGiaoDien.md từ các FormSpec + SRS + ảnh chụp.

Chạy: python tools/uigen/report.py
"""
import re
import sys
from collections import OrderedDict
from pathlib import Path

HERE = Path(__file__).resolve().parent
sys.path.insert(0, str(HERE))
sys.stdout.reconfigure(encoding="utf-8")

import emit  # noqa: E402
import srs  # noqa: E402
from check_coverage import load_specs, check  # noqa: E402
from dsl import N  # noqa: E402

ROOT = HERE.parents[1]
OUT = ROOT / "BaoCao_ThietKeGiaoDien.md"
SHOTS = ROOT / "docs" / "screenshots"
STRIPS = {"Menu", "Tool", "Status"}

KIND = {
    "dialog": "Hộp thoại modal (ShowDialog)", "tool": "Cửa sổ công cụ không modal – chỉ mở một bản",
    "window": "Cửa sổ không modal", "main": "Cửa sổ chính của ứng dụng", "usercontrol": "UserControl (một tab của FrmBanDoThichNghi)",
}
CTYPE = {"Text": "TextBox", "Combo": "ComboBox", "Num": "NumericUpDown", "Check": "CheckBox", "Radio": "RadioButton", "Btn": "Button",
         "Label": "Label", "Track": "TrackBar", "Date": "DateTimePicker"}
VARIANT = {
    "ChuyenVienGIS": "vai trò Chuyên viên GIS (ACT-01): ẩn Bài toán / Phân tích / Báo cáo", "CanBoQuanLy": "vai trò Cán bộ quản lý (ACT-02): hiện đủ menu",
    "TrangIn": "tab Trang in", "MenuTOC": "menu chuột phải trên TOC", "DangKhoiTao": "đang khởi tạo", "Loi": "khi lỗi giấy phép",
    "Vector": "lớp vector", "Raster": "lớp raster", "Sua": "chế độ sửa", "Moi": "chế độ tạo mới", "ViTri": "truy vấn theo vị trí",
    "KetHop": "truy vấn kết hợp", "NhatQuan": "CR < 0,10 (nhất quán, cho phép Áp dụng)", "KhongNhatQuan": "CR ≥ 0,10 (không nhất quán, chặn Áp dụng)",
    "Buoc1": "bước 1 – Tạo lớp tiêu chí", "Buoc2": "bước 2 – Chuẩn hóa", "Buoc3": "bước 3 – Ràng buộc", "Buoc4": "bước 4 – Chồng xếp",
    "SoSanh": "tab So sánh kịch bản", "DoNhay": "tab Phân tích độ nhạy",
}
UC_IN_TAB = {"UcTaoLopTieuChi": "FrmBanDoThichNghi_Buoc1", "UcChuanHoa": "FrmBanDoThichNghi_Buoc2", "UcRangBuoc": "FrmBanDoThichNghi_Buoc3",
             "UcChongXep": "FrmBanDoThichNghi_Buoc4"}
DEFAULT_NOTE = {"btnDuyet": "Mở hộp thoại chọn tệp / thư mục", "btnDong": "Đóng form", "btnCancel": "Đóng, không áp dụng", "btnHuy": "Hủy, không lưu",
                "btnOk": "Xác nhận", "btnThuLai": "Thử khởi tạo lại giấy phép", "btnThoat": "Đóng ứng dụng", "btnDatLai": "Đưa về giá trị mặc định",
                "btnMau": "Mở hộp thoại chọn màu"}
FIG = [1]  # Hình 3.1 đã dùng cho sơ đồ use case
TABLES = [3]  # Bảng 3.1, 3.2, 3.3 đã dùng


def esc(s):
    return str(s).replace("|", "\\|").replace("\n", " ").strip()


def md_table(head, rows):
    out = ["| " + " | ".join(head) + " |", "|" + "|".join("---" for _ in head) + "|"]
    for r in rows:
        out.append("| " + " | ".join(esc(c) for c in r) + " |")
    return "\n".join(out) + "\n"


OVERRIDE = {"FrmKhoiDong": "UC01"}  # NT-01 nằm trong tiền/hậu điều kiện của UC01


def uc_of(spec):
    if spec.name in OVERRIDE:
        return OVERRIDE[spec.name]
    for c in spec.covers:
        if c.startswith("UC"):
            return c[:4]
    return None


def nav_value(v):
    return v[0] if isinstance(v, tuple) else v


def walk(n):
    yield n
    if n.kind == "Fields":
        for r in n.p["rows"]:
            for c in (r["ctrl"], r["ctrl2"]):
                if c is None:
                    continue
                for x in (c if isinstance(c, list) else [c]):
                    yield from walk(x)
    for c in n.children:
        yield from walk(c)


def walk_items(items, prefix=""):
    for it in items:
        if it == "-":
            continue
        path = f"{prefix} › {it.get('text')}" if prefix else it.get("text")
        yield it, path
        if it.get("items") and it.kind in ("M", "TDrop", "SDrop"):
            yield from walk_items(it.get("items"), path)


def all_nodes(spec):
    for n in spec.root:
        yield from walk(n)


def label_of(spec):
    """tên control/mục -> chữ hiển thị (để mô tả điều hướng)."""
    d = {}
    for n in all_nodes(spec):
        if n.get("text"):
            d[n.name] = n.get("text")
        if n.kind in STRIPS:
            for it, path in walk_items(n.get("items") or [], ""):
                d[it.name] = path
    for c in spec.components:
        for it, path in walk_items(c.get("items") or [], ""):
            d[it.name] = path
    return d


def targets(v):
    v = nav_value(v)
    forms = re.findall(r"Frm\w+", v)
    if forms:
        return sorted(set(forms))
    if "MessageBox" in v or "Ask(" in v or "Info(" in v or "AskSave" in v or "AskEnd" in v:
        return ["(hộp thoại thông báo / xác nhận chuẩn)"]
    if "OpenMxd" in v or "SaveMxd" in v:
        return ["(hộp thoại chọn / lưu tệp .mxd chuẩn của Windows)"]
    if "tabMain" in v:
        return ["(chuyển tab Bản đồ ↔ Trang in)"]
    if "Close()" in v:
        return ["(đóng cửa sổ)"]
    return ["(xem mã nguồn)"]


def ctl_desc(c):
    t = CTYPE.get(c.kind, c.kind)
    if c.kind == "Text":
        t += " (chỉ đọc)" if c.get("readonly") else ""
        t += ", nhiều dòng" if c.get("multiline") else ""
    elif c.kind == "Combo" and c.get("items"):
        its = c.get("items")
        t += ": " + " / ".join(its) if len(its) <= 5 else f": {len(its)} giá trị"
    elif c.kind == "Num":
        t += f" ({c.get('lo')}–{c.get('hi')})"
    elif c.kind == "Btn" and c.get("back"):
        t = "Button chọn màu (Color picker)"
    return t


INPUT_KINDS = {"Text", "Combo", "Num", "Check", "Radio", "Track"}


def walk_ctx(n, group=""):
    g = n.get("text") if n.kind == "Group" else group
    yield n, group
    if n.kind == "Fields":
        for r in n.p["rows"]:
            for c in (r["ctrl"], r["ctrl2"]):
                if c is None:
                    continue
                for x in (c if isinstance(c, list) else [c]):
                    yield from walk_ctx(x, g)
    for c in n.children:
        yield from walk_ctx(c, g)


def field_rows(spec):
    rows = _field_rows(spec)
    names = set()
    for r in rows:
        names.update(x.strip() for x in r[2].split(","))
    inside = set()
    for n in all_nodes(spec):
        if n.kind == "Fields":
            for r in n.p["rows"]:
                for c in (r["ctrl"], r["ctrl2"]):
                    if c is not None:
                        inside.update(x.name for x in (c if isinstance(c, list) else [c]))
    for n in spec.root:
        for c, grp in walk_ctx(n):
            if c.kind in INPUT_KINDS and c.name not in inside and c.name not in names:
                lab = c.get("text") or grp or c.name
                rows.append([lab, ctl_desc(c), c.name, "—", ""])
    for i in spec.inputs:
        rows.append(i)
    return rows


def _field_rows(spec):
    rows = []
    for n in all_nodes(spec):
        if n.kind != "Fields":
            continue
        for r in n.p["rows"]:
            for lab, ctrl in ((r["label"], r["ctrl"]), (r["label2"], r["ctrl2"])):
                if ctrl is None:
                    continue
                items = ctrl if isinstance(ctrl, list) else [ctrl]
                if all(i.kind == "Label" for i in items):
                    continue  # nhãn hiển thị thông tin, không phải trường nhập
                label = lab
                if label is None:
                    label = " / ".join(i.get("text") for i in items if i.get("text") and i.kind in ("Check", "Radio")) or ""
                if not label:
                    continue
                if len(items) > 1 and all(i.kind == "Radio" for i in items):
                    typ = "Nhóm RadioButton: " + " / ".join(i.get("text") for i in items)
                elif len(items) > 1:
                    typ = " + ".join(ctl_desc(i) for i in items if i.kind != "Label")
                else:
                    typ = ctl_desc(items[0])
                name = ", ".join(i.name for i in items if i.kind != "Label")
                req = "Có" if r["req"] and lab is not None and ((lab, ctrl) == (r["label"], r["ctrl"])) else "Không"
                rows.append([label.rstrip(), typ, name, req, r["note"]])
    return rows


def data_ctrls(spec):
    out = []
    for n in all_nodes(spec):
        if n.kind in ("Grid", "ListV"):
            cols = "; ".join(f"{c.header}" + (" (combo)" if c.kind == "combo" else " (hộp kiểm)" if c.kind == "check" else "") for c in n.get("cols"))
            out.append([n.name, "DataGridView" if n.kind == "Grid" else "ListView", cols, n.get("note") or ""])
        elif n.kind in ("Tree", "ListBox", "CheckList", "Rich", "Chart") or (n.kind == "Panel" and n.name.startswith("pic")):
            kind = {"Tree": "TreeView", "ListBox": "ListBox", "CheckList": "CheckedListBox", "Rich": "RichTextBox (nhật ký)", "Chart": "Chart (cột)",
                    "Panel": "Vùng xem trước (placeholder)"}[n.kind]
            out.append([n.name, kind, "", n.get("note") or ""])
    return out


def buttons(spec):
    out = []
    for n in all_nodes(spec):
        if n.kind == "Btn" and n.get("text"):
            note = n.get("note") or DEFAULT_NOTE.get(n.name, "")
            out.append([n.get("text"), n.name, note or "—"])
    for n in all_nodes(spec):
        if n.kind == "Tool":
            for it, path in walk_items(n.get("items") or []):
                if it.kind == "TB":
                    out.append([it.get("text"), it.name, it.get("tip") or "—"])
    return out


def nav_rows(spec, specs_by_name):
    lab = label_of(spec)
    rows = []
    for ctl, v in spec.nav.items():
        for t in targets(v):
            rows.append([lab.get(ctl, ctl), ctl, t])
    return rows


def opened_from(specs):
    """form -> danh sách nơi mở."""
    d = OrderedDict()
    for s in specs:
        lab = label_of(s)
        for ctl, v in s.nav.items():
            for t in targets(v):
                if t.startswith("Frm") and t != s.name:
                    d.setdefault(t, []).append(f"{s.name} › {lab.get(ctl, ctl)}")
    return d


def image(name, caption, width):
    FIG[0] += 1
    p = SHOTS / f"{name}.png"
    if not p.exists():
        return f"*(Chưa có ảnh `{name}.png`)*\n"
    return f'<p align="center"><img src="docs/screenshots/{name}.png" width="{width}" alt="{esc(caption)}"></p>\n<p align="center"><i>Hình 3.{FIG[0]}. {esc(caption)}</i></p>\n'


def shots_of(spec):
    if spec.variants:
        return [(f"{spec.name}_{a}", VARIANT.get(a, a)) for a, _ in spec.variants]
    return [(spec.name, "")]


def form_section(spec, specs_by_name, opened, level="####"):
    L = []
    w = L.append
    w(f"{level} {spec.name} – {spec.text}\n")
    info = [["Kiểu", KIND[spec.kind] + (" · **bổ sung ngoài SRS**" if spec.added else "")],
            ["Use case / chức năng phủ", ", ".join(spec.covers)],
            ["Kích thước thiết kế", f"{spec.size[0]} × {spec.size[1]} px (vùng làm việc)"],
            ["Mã nguồn", f"`FloodProject/{'' if spec.kind == 'main' else 'Forms/' + spec.group + '/'}{spec.name}.cs` (+ `.Designer.cs`, `.Demo.cs`)"]]
    if spec.name in opened:
        info.append(["Mở từ", "; ".join(opened[spec.name][:4])])
    w(md_table(["Thuộc tính", "Giá trị"], info))
    w(f"**Mục đích.** {spec.purpose}\n")
    if spec.kind == "usercontrol":
        shot = UC_IN_TAB.get(spec.name)
        w(image(shot, f"{spec.text} (tab trong FrmBanDoThichNghi)", 900))
    else:
        width = min(900, spec.size[0] + 16)
        for name, lab in shots_of(spec):
            w(image(name, f"{spec.name}" + (f" – {lab}" if lab else ""), width))
    fr = field_rows(spec)
    if fr:
        w("**Trường dữ liệu và control** (dấu * = bắt buộc; lấy theo bảng \"Dữ liệu đầu vào\" của SRS)\n")
        w(md_table(["STT", "Trường", "Control", "Tên control", "Bắt buộc", "Điều kiện hợp lệ / ví dụ"], [[i + 1] + r for i, r in enumerate(fr)]))
    dc = data_ctrls(spec)
    if dc:
        w("**Lưới, danh sách, biểu đồ**\n")
        w(md_table(["Tên control", "Loại", "Cột / nội dung", "Ghi chú"], dc))
    bt = buttons(spec)
    if bt:
        w("**Nút lệnh**\n")
        w(md_table(["Nút", "Tên control", "Hành vi khi cài đặt chức năng"], bt))
    nr = nav_rows(spec, specs_by_name)
    if nr:
        w("**Điều hướng minh họa** (đã nối sẵn để xem giao diện; chưa có xử lý nghiệp vụ)\n")
        w(md_table(["Điều khiển", "Tên control", "Mở / hiển thị"], nr))
    if spec.messages:
        w("**Thông báo và luồng thay thế** (lấy từ đặc tả use case)\n")
        w(md_table(["Vị trí", "Nội dung thông báo / hành vi"], spec.messages))
    return "\n".join(L)


# --------------------------------------------------------------------------------- cửa sổ chính
def main_section(spec, specs_by_name):
    L = []
    w = L.append
    lab = label_of(spec)
    w("## 3.4.2. Cửa sổ chính (FrmMain)\n")
    w(f"**Mục đích.** {spec.purpose}\n")
    w(md_table(["Thuộc tính", "Giá trị"], [
        ["Use case / chức năng phủ", ", ".join(spec.covers)],
        ["Kích thước thiết kế", f"{spec.size[0]} × {spec.size[1]} px (vùng làm việc)"],
        ["Mã nguồn", "`FloodProject/FrmMain.cs` (viết tay), `FrmMain.Designer.cs`, `FrmMain.Demo.cs` (sinh), `FrmMain.resx` (trạng thái Ax control)"],
        ["Control chính", "`menuMain`, `toolNav`, `toolEdit`, `statusMain`, `splitMain` (TOC | tab Bản đồ / Trang in), `axTOCControl1`, `axMapControl1`, `axPageLayoutControl1`, `ctxToc`"]]))
    for n, cap in (("FrmMain_CanBoQuanLy", "Cửa sổ chính – vai trò Cán bộ quản lý (ACT-02)"), ("FrmMain_ChuyenVienGIS", "Cửa sổ chính – vai trò Chuyên viên GIS (ACT-01): ẩn menu Bài toán / Phân tích / Báo cáo"),
                   ("FrmMain_TrangIn", "Cửa sổ chính – tab Trang in (UC10)"), ("FrmMain_MenuTOC", "Menu chuột phải trên TOC (UC03, UC04, UC05)")):
        w(image(n, cap, 900))
    w("### Bố cục\n")
    w(md_table(["Vùng", "Control", "Nội dung"], [
        ["Menu", "`menuMain`", "Tệp · Bản đồ · Dữ liệu · Truy vấn · Công cụ · Biên tập · **Bài toán · Phân tích · Báo cáo (chỉ ACT-02)** · Trợ giúp"],
        ["Thanh công cụ điều hướng", "`toolNav`", "Mới / Mở / Lưu · Phóng to / Thu nhỏ / Pan / Toàn cảnh / Phóng tới lớp / Trước / Sau · Identify / Đo đạc / Vẽ · Chọn ▾ · Thêm dữ liệu ▾ · Tổng quan (KK)"],
        ["Thanh công cụ Biên tập", "`toolEdit`", "Bắt đầu / Lưu / Kết thúc / Hủy phiên · Hoàn tác / Làm lại · Lớp đích · Tạo điểm / đường / vùng · Chọn / Di chuyển / Sửa đỉnh / Xóa · Phép toán hình học"],
        ["Bảng nội dung", "`axTOCControl1` (`AxTOCControl`)", "TOC; chuột phải hiện `ctxToc` (13 mục: bật/tắt, đổi tên, xóa, tỷ lệ, phóng tới lớp, ký hiệu, nhãn, bảng thuộc tính, thuộc tính)"],
        ["Vùng bản đồ", "`tabMain` › `tpBanDo` › `axMapControl1` (`AxMapControl`)", "Bản đồ chính (NT-03, NT-20 …)"],
        ["Trang in (KK)", "`tabMain` › `tpTrangIn`: `toolLayout` + `axPageLayoutControl1` (`AxPageLayoutControl`)", "Bố cục tiêu đề, chú giải, thước tỷ lệ, mũi tên Bắc, xuất bản đồ (UC10)"],
        ["Thanh trạng thái", "`statusMain`", "Tọa độ con trỏ (`slToaDo`) · đơn vị bản đồ (`slDonVi`) · **ô tỷ lệ 1:n nhập được** (`txtTyLe`) · thông báo · hệ tọa độ · **ô chuyển vai trò** (`sdVaiTro`)"]]))
    w("### Menu và hành vi minh họa\n")
    rows = []
    for n in spec.root:
        if n.kind == "Menu":
            for it, path in walk_items(n.get("items")):
                tg = ", ".join(targets(spec.nav[it.name])) if it.name in spec.nav else ("—" if it.get("items") else "(thao tác trên bản đồ – chưa cài đặt)")
                rows.append([path, it.name, tg])
    w(md_table(["Mục menu", "Tên control", "Mở / hiển thị"], rows))
    w("### Thanh công cụ\n")
    rows = []
    for n in spec.root:
        if n.kind == "Tool":
            for it, path in walk_items(n.get("items")):
                if it.kind in ("TB", "TDrop") or (it.kind == "M" and it.name in spec.nav):
                    tg = ", ".join(targets(spec.nav[it.name])) if it.name in spec.nav else "(công cụ thao tác trên bản đồ – chưa cài đặt)"
                    rows.append([n.name, path, it.get("tip") or "", tg])
    w(md_table(["Thanh", "Nút", "Tooltip", "Mở / hiển thị"], rows))
    w("### Menu chuột phải trên TOC (`ctxToc`)\n")
    rows = []
    for c in spec.components:
        for it, path in walk_items(c.get("items")):
            rows.append([path, it.name, ", ".join(targets(spec.nav[it.name])) if it.name in spec.nav else "(bật/tắt hiển thị – chưa cài đặt)"])
    w(md_table(["Mục", "Tên control", "Mở / hiển thị"], rows))
    w("### Vai trò (ACT-01 / ACT-02)\n")
    w("SRS chỉ ghi \"với Chuyên viên GIS, chức năng này không hiển thị\" (UC11 – UC17) và không có use case đăng nhập. Để xem được cả hai giao diện, thanh trạng thái có "
      "**ô chuyển vai trò** (`sdVaiTro`, *bổ sung ngoài SRS*, chỉ phục vụ minh họa). `FrmMain.SetRole(Role)` ẩn / hiện ba menu `mnuBaiToan`, `mnuPhanTich`, `mnuBaoCao` "
      "(tương ứng UC11 – UC17) và đồng bộ dấu chọn của hai mục vai trò. Mặc định khi mở: Cán bộ quản lý.\n")
    w("### Thông báo và hộp thoại chuẩn trong cửa sổ chính\n")
    w(md_table(["Tình huống (use case)", "Hộp thoại", "Nội dung"], [
        ["UC01.1 – Tạo bản đồ mới khi có thay đổi chưa lưu", "MessageBox Có / Không / Hủy", "Bản đồ hiện tại có thay đổi chưa lưu. Bạn có muốn lưu không?"],
        ["UC01.2 – Mở tài liệu bản đồ", "OpenFileDialog, bộ lọc `*.mxd`", "Tài liệu bản đồ ArcMap (*.mxd)"],
        ["UC01.3 – Lưu / Lưu thành", "SaveFileDialog, bộ lọc `*.mxd`, hỏi ghi đè", "Tài liệu bản đồ ArcMap (*.mxd)"],
        ["UC02.1 – Phóng tới lớp khi chưa chọn lớp", "MessageBox", "Hãy chọn một lớp trên TOC"],
        ["UC03.2 – Xóa lớp khỏi bản đồ", "MessageBox Có / Không", "Gỡ lớp khỏi bản đồ? Dữ liệu nguồn sẽ không bị xóa."],
        ["UC09.1 – Kết thúc biên tập khi còn thay đổi", "MessageBox Có / Không / Hủy", "Còn thay đổi chưa lưu. Bạn có muốn lưu trước khi kết thúc phiên biên tập không?"],
        ["UC09.1 – Hủy phiên biên tập", "MessageBox Có / Không", "Hủy phiên biên tập? Mọi thay đổi chưa lưu sẽ bị bỏ."],
        ["UC09.3 – Xóa đối tượng", "MessageBox Có / Không (tiếng Việt)", "Bạn có chắc muốn xóa đối tượng đã chọn không?"]]))
    w("**Tiêu đề cửa sổ**: `Hệ thống GIS lựa chọn vị trí trạm cứu hộ lũ lụt – <tên tệp .mxd | Bản đồ mới>` (UC01).\n")
    return "\n".join(L)


# --------------------------------------------------------------------------------- toàn báo cáo
def build():
    specs = load_specs()
    for s in specs:
        emit.finalize(s)
    by = {s.name: s for s in specs}
    opened = opened_from(specs)
    uct, subt, funcs = srs.uc_table(), srs.subuc_titles(), srs.function_table()
    units, functions, titles, kk = srs.expected()
    out = []
    w = out.append

    nform = sum(1 for s in specs if s.kind != "usercontrol")
    nuc = sum(1 for s in specs if s.kind == "usercontrol")
    w("# 3.4. THIẾT KẾ GIAO DIỆN\n")
    w("> Báo cáo thiết kế giao diện của **Hệ thống GIS hỗ trợ lựa chọn vị trí trạm cứu hộ lũ lụt** (SRS_GIS_v4). Nội dung đánh số 3.4.x và Hình 3.x để có thể đưa thẳng vào mục 3.4 của SRS.  \n"
      f"> Bản này mô tả **{nform} form + {nuc} UserControl WinForms** đã dựng trong dự án `FloodProject`, phủ **17/17 use case, 34/34 use case con và 42/42 chức năng** (NT-01…NT-29, RQ-01…RQ-13). "
      "Giao diện đã dựng đầy đủ nhưng **chưa cài đặt chức năng xử lý** – các nút chưa thực hiện nghiệp vụ; dữ liệu trong bảng là dữ liệu mẫu.\n")

    # ---- 3.4.1
    w("## 3.4.1. Nguyên tắc thiết kế chung\n")
    w("### a) Nền tảng và cấu trúc mã\n")
    w(md_table(["Hạng mục", "Quyết định"], [
        ["Công nghệ", "Windows Forms, .NET Framework 4.7.2, ArcObjects SDK / ArcGIS Engine 10.8 (`AxMapControl`, `AxTOCControl`, `AxPageLayoutControl`). Dự án build **x86** vì ArcGIS Desktop 10.8 là 32-bit."],
        ["Giấy phép (NT-01)", "`LicenseInitializer.TryInit` gắn ArcGIS + Spatial Analyst trước khi tạo Ax control; `FrmKhoiDong` báo tiến trình / lỗi (nút Thử lại, Thoát)."],
        ["Tổ chức mã", "Mỗi form gồm `X.cs` (của người dùng, tạo một lần), `X.Designer.cs` (sinh, mở được bằng Visual Studio Designer) và `X.Demo.cs` (dữ liệu mẫu + điều hướng giữa form; xóa tệp này khi cài đặt chức năng thật)."],
        ["Điều hướng", "`FormHub.ShowDialogOf<T>` (modal), `ShowTool<T>` (cửa sổ công cụ, chỉ một bản), `ShowWindow<T>`, `ShowForm`."],
        ["Bộ sinh", "`tools/uigen` (Python): mô tả form bằng DSL gọn, sinh mã C#, kiểm tra phủ use case với SRS và sinh báo cáo này. `tools/shots` (PowerShell): mở từng form để kiểm thử khói và chụp ảnh."]]))
    w("### b) Quy ước hiển thị\n")
    w(md_table(["Quy ước", "Ý nghĩa"], [
        ["Font", "Segoe UI 9 pt cho mọi form; `AutoScaleMode.Font` để co giãn theo DPI."],
        ["Bố cục hộp thoại", "Nhãn bên trái – ô nhập bên phải (TableLayoutPanel), nhóm bằng GroupBox; **nút chính ở góc phải dưới**, nút phụ ở góc trái dưới; có `AcceptButton` (Enter) và `CancelButton` (Esc)."],
        ["Dấu `*` cạnh nhãn", "Trường bắt buộc (theo cột \"Bắt buộc\" của bảng Dữ liệu đầu vào trong SRS)."],
        ["Ô nền xám", "Chỉ đọc / tự tính (ví dụ nửa dưới ma trận AHP, thông tin lớp)."],
        ["Ô nền hồng nhạt, chữ đỏ", "Giá trị không hợp lệ, kèm thông báo lỗi tại ô (UC05.3, UC11.1 …)."],
        ["Chữ xanh lục / cam / đỏ", "Thành công / cảnh báo / lỗi (CR < 0,10, cảnh báo CRS, lỗi giấy phép)."],
        ["Hậu tố (KK)", "Chức năng khuyến khích, bổ sung của nhóm (NT-05, NT-19, NT-29, RQ-11, RQ-12)."],
        ["Thông báo lỗi", "Tiếng Việt, lấy nguyên văn từ \"Luồng sự kiện thay thế\" của đặc tả use case; liệt kê ở mục \"Thông báo và luồng thay thế\" của từng form."]]))
    w("### c) Kiểu form\n")
    kinds = {}
    for s in specs:
        kinds.setdefault(s.kind, []).append(s.name)
    w(md_table(["Kiểu", "Mô tả", "Số lượng", "Form"], [[k, KIND[k], len(v), ", ".join(v)] for k, v in kinds.items()]))
    w("### d) Phân quyền theo tác nhân\n")
    w("Cán bộ quản lý (ACT-02) kế thừa toàn bộ use case của Chuyên viên GIS (ACT-01). UC11 – UC17 chỉ hiện với ACT-02: ba menu **Bài toán**, **Phân tích**, **Báo cáo** được ẩn khi vai trò là ACT-01 (chi tiết ở 3.4.2).\n")
    w("### e) Phần bổ sung ngoài SRS (đã đánh dấu)\n")
    added = [s for s in specs if s.added]
    w(md_table(["Thành phần", "Lý do"], [
        ["`FrmKhoiDong`", "SRS giao NT-01 cho hệ thống tự thực hiện nhưng cần màn hình thể hiện trạng thái và lỗi giấy phép."],
        ["`FrmKetQuaTruyVan`", "UC06 bước 4b \"Xuất kết quả\" cần một bảng kết quả truy vấn làm điểm xuất phát cho UC07."],
        ["`FrmKetQuaXuat`", "UC07 bước 3, UC10 bước 4, UC17 bước 4 đều có \"thông báo xuất thành công / liệt kê tệp đã tạo\"."],
        ["Ô chuyển vai trò (`sdVaiTro`)", "SRS không có đăng nhập nhưng UC11 – UC17 yêu cầu ẩn với ACT-01; ô này chỉ để minh họa hai giao diện."],
        ["`ToolStrip` thay `AxToolbarControl`", "Nút có icon (lấy từ thư mục `Icons` của ArcGIS Desktop, nhúng trong exe qua `AppIcons`), tooltip tiếng Việt và dễ đối chiếu với SRS: thanh điều hướng / biên tập chỉ hiện icon, các thanh còn lại hiện icon + chữ; vẫn giữ `AxMapControl`, `AxTOCControl`, `AxPageLayoutControl`."]]))
    w("")

    # ---- 3.4.2
    w(main_section(by["FrmMain"], by))

    # ---- 3.4.3 .. : từng UC
    prim = OrderedDict()
    for s in specs:
        if s.name == "FrmMain":
            continue
        prim.setdefault(uc_of(s), []).append(s)
    ucs = sorted(uct)
    idx = 3
    for uc in ucs:
        t = uct[uc]
        w(f"## 3.4.{idx}. {uc} – {t['title']}\n")
        idx += 1
        w(md_table(["Tác nhân", "Chức năng bao phủ", "Quan hệ"], [[t["actor"], t["covers"], t["rel"]]]))
        subs = sorted(u for u in units if u.startswith(uc + "."))
        rows = []
        for u in (subs or [uc]):
            fm = [s.name for s in specs if u in s.covers or (u == uc and uc in s.covers)]
            rows.append([u, subt.get(u, t["title"]), ", ".join(sorted(set(fm), key=fm.index))])
        w("**Giao diện thực hiện từng use case con**\n")
        w(md_table(["Mã", "Use case con", "Form / giao diện"], rows))
        if uc == "UC01":
            w("Giao diện UC01 gồm menu **Tệp** và thanh công cụ Mới / Mở / Lưu trong `FrmMain` (xem 3.4.2), các hộp thoại chuẩn của Windows (mở / lưu tệp `.mxd`, hỏi lưu) và `FrmKhoiDong` cho NT-01.\n")
        if uc == "UC02":
            w("UC02.1 và UC02.2 nằm trong `FrmMain`: các nút Phóng to / Thu nhỏ / Pan / Toàn cảnh / Phóng tới lớp / Trước / Sau trên `toolNav` (nút Trước / Sau bị vô hiệu khi chưa có phạm vi trước – luồng 1b) "
              "và StatusStrip hiển thị tọa độ, đơn vị, ô tỷ lệ 1:n nhập được (giá trị không phải số nguyên dương → thông báo lỗi và khôi phục tỷ lệ cũ – luồng 2a). UC02.3 dùng `FrmBanDoTongQuan` bên dưới.\n")
        if uc == "UC09":
            w("UC09.1 và UC09.3 nằm chủ yếu trong thanh Biên tập `toolEdit` của `FrmMain` (Bắt đầu / Lưu / Kết thúc / Hủy, Hoàn tác / Làm lại, Chọn / Di chuyển / Sửa đỉnh / Xóa) cùng các hộp thoại xác nhận bằng tiếng Việt; "
              "UC09.2 mở `FrmSuaThuocTinh` (chế độ tạo mới) ngay sau khi số hóa; UC09.4 dùng `FrmPhepToanHinhHoc`.\n")
        if uc == "UC10":
            w("UC10 dùng tab **Trang in** của `FrmMain` (xem 3.4.2) cùng hai hộp thoại bên dưới.\n")
        for s in sorted(prim.get(uc, []), key=lambda x: x.kind == "usercontrol"):
            w(form_section(s, by, opened))
        # form phủ UC này nhưng mô tả ở UC khác
        other = [s.name for s in specs if s.name != "FrmMain" and uc_of(s) != uc and any(c.startswith(uc) for c in s.covers)]
        if other:
            w(f"*Giao diện dùng chung phủ {uc} nhưng được mô tả ở mục khác: {', '.join(other)}.*\n")

    # ---- ma trận UC x form
    w(f"## 3.4.{idx}. Ma trận use case × giao diện\n")
    idx += 1
    rows = []
    for u in sorted(units):
        uc = u[:4]
        fm = [s.name for s in specs if u in s.covers]
        rows.append([u, subt.get(u, uct[uc]["title"]), uct[uc]["actor"], ", ".join(fm)])
    w(md_table(["Mã", "Use case / use case con", "Tác nhân", "Giao diện thực hiện"], rows))
    w(f"Tổng: **{len(units)} đơn vị use case** (34 use case con + 6 use case không chia nhỏ), mỗi đơn vị có ít nhất một giao diện.\n")

    # ---- đối chiếu 42 chức năng
    w(f"## 3.4.{idx}. Đối chiếu 42 chức năng NT / RQ\n")
    idx += 1
    uc_of_func = {}
    for uc, t in uct.items():
        for f in re.findall(r"(?:NT|RQ)-\d\d", t["covers"]):
            uc_of_func[f] = uc
    rows = []
    for f in sorted(functions):
        name, bk, grp, actor = funcs[f]
        fm = [s.name for s in specs if f in s.covers]
        rows.append([f, name + (" (KK)" if bk == "KK" else ""), uc_of_func.get(f, ""), actor, ", ".join(fm)])
    w(md_table(["Mã", "Tên chức năng", "Use case", "Tác nhân", "Giao diện thực hiện"], rows))
    units_, funcs_, miss_u, miss_f, unknown = check(specs)
    w(f"Kết quả kiểm tra tự động (`tools/uigen/check_coverage.py`): thiếu **{len(miss_u)}** use case, thiếu **{len(miss_f)}** chức năng.\n")

    # ---- phạm vi
    w(f"## 3.4.{idx}. Phạm vi, giới hạn và bước tiếp theo\n")
    idx += 1
    w("- **Đã làm**: toàn bộ giao diện (form, menu, thanh công cụ, hộp thoại, thông báo) cho 17 use case; điều hướng minh họa giữa các form; dữ liệu mẫu theo đúng giá trị trong SRS "
      "(CellSize 30 m, EPSG:3405, bán kính 2.000 m, diện tích tối thiểu 5.000 m², ngưỡng CR 0,10, thang Saaty 1/9…9, 4 mức thích nghi, biến thiên ±10 % / ±20 %).\n"
      "- **Chưa làm (đúng yêu cầu)**: mọi xử lý nghiệp vụ – đọc/ghi .mxd, nạp lớp, truy vấn, biên tập, Map Algebra, AHP thật, xuất tệp. Số liệu AHP trong `FrmTrongSoAHP` được tính thật bằng script khi sinh dữ liệu mẫu để nhất quán (CR = 0,005 và 0,422), nhưng nút **Tính** chưa chạy.\n"
      "- **Logic tối thiểu duy nhất**: khởi tạo giấy phép ArcGIS (`LicenseInitializer`) và ô chuyển vai trò (`FrmMain.SetRole`).\n"
      "- **Ảnh chụp** lấy từ ứng dụng thật ở độ phân giải 2× (màn hình 200 %); form dùng Ax control cần ArcGIS Desktop 10.8 đã cấp phép.\n"
      "- **Khi cài đặt chức năng**: xóa `X.Demo.cs`, viết xử lý vào `X.cs`; không nên chạy lại bộ sinh cho form đã sửa tay `X.Designer.cs`.\n")
    w("### Cách xem giao diện\n")
    w("```powershell\n"
      "# Build (x86)\n"
      "& \"C:\\Program Files\\Microsoft Visual Studio\\2022\\Community\\MSBuild\\Current\\Bin\\MSBuild.exe\" FloodProject.sln -p:Configuration=Debug\n"
      "# Chạy ứng dụng: mở FloodProject\\bin\\Debug\\FloodProject.exe, rồi dùng menu để mở từng form\n"
      "# Sinh lại form / kiểm tra phủ use case / sinh lại báo cáo\n"
      "python tools\\uigen\\build.py --strict\n"
      "python tools\\uigen\\check_coverage.py\n"
      "python tools\\uigen\\report.py\n"
      "# Kiểm thử khói + chụp ảnh toàn bộ form; kiểm thử hành vi\n"
      "powershell -NoProfile -STA -File tools\\shots\\shots.ps1\n"
      "powershell -NoProfile -STA -File tools\\shots\\behavior.ps1\n"
      "```\n")
    return "\n".join(out)


def main():
    text = build()
    with open(OUT, "w", encoding="utf-8", newline="\n") as f:
        f.write(text)
    print(f"Đã ghi {OUT} ({len(text.splitlines())} dòng, {FIG[0] - 1} hình)")


if __name__ == "__main__":
    main()
