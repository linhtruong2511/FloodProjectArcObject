"""Dựng SRS_GIS_v7.docx từ thư mục đã giải nén của V6 (đã gộp run bằng merge_runs.py).

Việc làm:
  1. Thay toàn bộ ảnh chụp ở mục 3.2 bằng ảnh mới chụp sát khung (docs/screenshots_v7), tính lại kích thước hiển thị.
  2. Bỏ 4 hình trùng (Hình 3.24-3.27 cũ trùng Hình 3.20-3.23).
  3. Dựng lại ảnh màn hình ở mục luồng kịch bản (KB1, KB2, KB3) đúng thứ tự từng dòng của bảng luồng.
  4. Sửa đánh số hình/bảng, số mục, tham chiếu chéo.
Chạy:  python build_v7.py <v7_dir> <screens_dir> <out.docx>
"""
import copy, os, re, shutil, sys, zipfile
from lxml import etree
from PIL import Image

V7, SHOTS, OUT = sys.argv[1], sys.argv[2], sys.argv[3]
NS = {
    "w": "http://schemas.openxmlformats.org/wordprocessingml/2006/main",
    "a": "http://schemas.openxmlformats.org/drawingml/2006/main",
    "r": "http://schemas.openxmlformats.org/officeDocument/2006/relationships",
    "wp": "http://schemas.openxmlformats.org/drawingml/2006/wordprocessingDrawing",
    "pic": "http://schemas.openxmlformats.org/drawingml/2006/picture",
    "rel": "http://schemas.openxmlformats.org/package/2006/relationships",
}
W = NS["w"]
def q(p, t): return "{%s}%s" % (NS[p], t)

doc_path = os.path.join(V7, "word", "document.xml")
rels_path = os.path.join(V7, "word", "_rels", "document.xml.rels")
tree = etree.parse(doc_path); root = tree.getroot(); body = root.find(q("w", "body"))
rtree = etree.parse(rels_path); rroot = rtree.getroot()
rid2t = {r.get("Id"): r.get("Target") for r in rroot}
t2rid = {v: k for k, v in rid2t.items()}
LOG = []

def ptext(p): return "".join(t.text or "" for t in p.iter(q("w", "t")))
def paras(): return [e for e in body if e.tag == q("w", "p")]
def has_drawing(p): return p.find(".//" + q("w", "drawing")) is not None
def find_p(pred, start=0):
    ch = list(body)
    for i in range(start, len(ch)):
        e = ch[i]
        if e.tag == q("w", "p") and pred(ptext(e)): return e
    raise KeyError("không tìm thấy đoạn")
def idx(e): return list(body).index(e)

# ------------------------------------------------------------------ 1. thay ảnh mục 3.2
MAP = {7: "FrmMain_MenuTOC", 8: "FrmThemDuLieu_Vector", 9: "FrmThemDuLieu_Raster", 10: "FrmKyHieuVector",
       11: "FrmKyHieuRaster", 12: "FrmBangThuocTinh", 13: "FrmTruyVanThuocTinh", 14: "FrmTruyVanKhongGian_ViTri",
       15: "FrmTruyVanKhongGian_KetHop", 16: "FrmThongKe", 17: "FrmIdentify", 18: "FrmThietLapTrangIn",
       19: "FrmQuanLyTieuChi", 20: "FrmTieuChi_Sua", 21: "FrmMoiTruongPhanTich", 22: "FrmLuuKichBan",
       23: "FrmTrongSoAHP_NhatQuan", 24: "FrmTrongSoAHP_KhongNhatQuan", 25: "FrmBanDoThichNghi_Buoc1",
       26: "FrmBanDoThichNghi_Buoc2", 27: "FrmBanDoThichNghi_Buoc3", 28: "FrmBanDoThichNghi_Buoc4",
       29: "FrmLuaChonPhuongAn", 30: "FrmSoSanhKichBan_SoSanh", 31: "FrmSoSanhKichBan_DoNhay",
       32: "FrmPhamViPhucVu", 33: "FrmXuatBaoCao"}
NAME2N = {v: k for k, v in MAP.items()}
media = os.path.join(V7, "word", "media")
for n, name in MAP.items():
    shutil.copyfile(os.path.join(SHOTS, name + ".png"), os.path.join(media, "image%d.png" % n))

def emu_size(pw, ph):
    cx = min(5943600, round(pw * 9525 * 0.75)); cy = round(cx * ph / pw)
    if cy > 6300000:
        cx = round(cx * 6300000 / cy); cy = 6300000
    return cx, cy

def outline(sppr):
    if sppr.find(q("a", "ln")) is None:
        ln = etree.SubElement(sppr, q("a", "ln")); ln.set("w", "6350")
        sf = etree.SubElement(ln, q("a", "solidFill")); c = etree.SubElement(sf, q("a", "srgbClr")); c.set("val", "BFBFBF")

def resize_inline(inline, px):
    cx, cy = emu_size(*px)
    inline.find(q("wp", "extent")).set("cx", str(cx)); inline.find(q("wp", "extent")).set("cy", str(cy))
    ee = inline.find(q("wp", "effectExtent"))
    if ee is not None:
        for k in "ltrb": ee.set(k, "0")
    ext = inline.find(".//" + q("pic", "spPr") + "/" + q("a", "xfrm") + "/" + q("a", "ext"))
    ext.set("cx", str(cx)); ext.set("cy", str(cy))
    outline(inline.find(".//" + q("pic", "spPr")))

n_resized = 0
for inline in body.iter(q("wp", "inline")):
    blip = inline.find(".//" + q("a", "blip")); tgt = rid2t.get(blip.get(q("r", "embed")), "")
    m = re.fullmatch(r"media/image(\d+)\.png", tgt)
    if m and int(m.group(1)) in MAP:
        with Image.open(os.path.join(media, "image%s.png" % m.group(1))) as im: px = im.size
        resize_inline(inline, px); n_resized += 1
LOG.append("Đã thay %d ảnh màn hình ở mục 3.2/3.5 bằng ảnh chụp sát khung" % n_resized)

# ------------------------------------------------------------------ 2. bỏ hình trùng 3.24-3.27 (cũ)
removed = 0
for num in ("3.24", "3.25", "3.26", "3.27"):
    cap = find_p(lambda t: t.startswith("Hình %s. " % num) and "tab trong FrmBanDoThichNghi" in t)
    prev = cap.getprevious(); assert has_drawing(prev), "đoạn trước chú thích %s không phải ảnh" % num
    body.remove(prev); body.remove(cap); removed += 1
LOG.append("Đã bỏ %d hình trùng (Hình 3.24–3.27 cũ lặp lại Hình 3.20–3.23)" % removed)

# ------------------------------------------------------------------ 3. dọn đoạn trống thừa trong mục 3.2
h32 = find_p(lambda t: t.startswith("3.2. Thiết kế giao diện"))
h35 = find_p(lambda t: t.startswith("3.5. Luồng xử lý các kịch bản"))
cleaned = 0
for e in list(body)[idx(h32): idx(h35)]:
    if e.tag == q("w", "p") and ptext(e).strip() == "" and not has_drawing(e) \
            and e.find(".//" + q("w", "br")) is None and e.find(".//" + q("w", "sectPr")) is None:
        body.remove(e); cleaned += 1

# ------------------------------------------------------------------ 4. đánh số lại Hình / Bảng (một lượt, đồng thời)
FIG = {i: i for i in range(1, 24)}
FIG.update({28: 24, 29: 25, 30: 26, 31: 27, 32: 28, 33: 29, 34: 30, 35: 31, 36: 32, 37: 33, 38: 34})
TAB = {1: "3.1", 2: "1.6", 3: "1.7", 4: "3.2", 5: "3.3", 6: "3.4", 7: "3.5"}
def renum(text):
    def fig(m):
        n = int(m.group(1)); assert n in FIG, "Hình 3.%d không có trong bảng ánh xạ" % n
        return "Hình 3.%d" % FIG[n]
    def tab(m):
        n = int(m.group(1)); assert n in TAB, "Bảng 3.%d không có trong bảng ánh xạ" % n
        return "Bảng " + TAB[n]
    text = re.sub(r"Hình 3\.(\d+)", fig, text)
    return re.sub(r"Bảng 3\.(\d+)", tab, text)
chap3_start = find_p(lambda t: t.startswith("CHƯƠNG 3")); chap4 = find_p(lambda t: t.startswith("CHƯƠNG 4"))
changed_refs = 0
for t in body.iter(q("w", "t")):
    if t.text and ("Hình 3." in t.text or "Bảng 3." in t.text):
        new = renum(t.text)
        if new != t.text: t.text = new; changed_refs += 1
LOG.append("Đã đánh số lại %d chuỗi Hình/Bảng (tham chiếu và chú thích)" % changed_refs)

# số mục + tham chiếu mục (chỉ trong mục luồng kịch bản, tức mục 3.5 cũ)
def subst_in(p, pairs):
    n = 0
    for t in p.iter(q("w", "t")):
        if not t.text: continue
        for a, b in pairs:
            if a in t.text: t.text = t.text.replace(a, b); n += 1
    return n
flow_start = idx(find_p(lambda t: t.startswith("3.5. Luồng xử lý các kịch bản")))
flow_end = idx(chap4)
SECREF = {"3.2": "1.6", "3.4": "3.2"}   # 3.2 cũ = đặc tả use case (nay 1.6); 3.4 cũ = thiết kế giao diện (nay 3.2)
nsec = 0
for e in list(body)[flow_start:flow_end]:
    if e.tag != q("w", "p"): continue
    for t in e.iter(q("w", "t")):
        if t.text and re.search(r"Mục 3\.\d\b", t.text):
            t.text = re.sub(r"Mục (3\.\d)\b", lambda m: "Mục " + SECREF.get(m.group(1), m.group(1)), t.text); nsec += 1
        if t.text and "mục 3.5.2 đến 3.5.4" in t.text:
            t.text = t.text.replace("mục 3.5.2 đến 3.5.4", "mục 3.3.2 đến 3.3.4"); nsec += 1
        if t.text and re.match(r"^3\.5(\.\d)?\. ", t.text):
            t.text = re.sub(r"^3\.5", "3.3", t.text); nsec += 1
LOG.append("Đã sửa %d tham chiếu/số mục ở phần luồng kịch bản (3.5 → 3.3, Mục 3.4 → 3.2, Mục 3.2 → 1.6)" % nsec)

# các sửa riêng
fixes = [("xem mục 2.10)", "xem mục 2.7)", "Chương 2: tham chiếu 'mục 2.10' không tồn tại → mục 2.7"),
         ("UC13 (UC11.5)", "UC13 (UC13.1)", "Chương 1: 'UC11.5' không tồn tại → UC13.1"),
         ("Bảng 3.2. ", "Bảng 1.6. ", None)]
for a, b, msg in fixes[:2]:
    hit = 0
    for t in body.iter(q("w", "t")):
        if t.text and a in t.text: t.text = t.text.replace(a, b); hit += 1
    assert hit == 1, "sửa riêng '%s': %d lần" % (a, hit)
    LOG.append(msg)

# nhãn bước 4 (tiếp) trong bảng KB2 (dòng UC04.3)
intro2 = find_p(lambda t: t.startswith("Bảng 3.4 mô tả từng lần"))
tbl2 = intro2.getnext(); assert tbl2.tag == q("w", "tbl")
hit = 0
for tr in tbl2.findall(q("w", "tr")):
    tcs = tr.findall(q("w", "tc"))
    if "".join(ptext(p) for p in tcs[0].findall(q("w", "p"))).strip() == "4" and "UC04.3" in ptext(tcs[1]):
        for t in tcs[0].iter(q("w", "t")): t.text = "4 (tiếp)"; hit += 1
assert hit == 1
LOG.append("Bảng 3.4 (KB2): dòng UC04.3 đổi nhãn bước '4' → '4 (tiếp)' để không trùng nhãn bước 4 ở trên")

# ------------------------------------------------------------------ 5. đánh số mục
def retext(p, new):
    ts = list(p.iter(q("w", "t")))
    ts[0].text = new
    for t in ts[1:]: t.text = ""
ch1 = {"Bối cảnh nghiệp vụ": "1.1. ", "Đối tượng sử dụng": "1.2. ", "Yêu cầu chức năng": "1.3. ", "Các kịch bản sử dụng": "1.4. "}
for p in paras():
    st = p.find("w:pPr/w:pStyle", NS)
    if st is not None and st.get(q("w", "val")) == "Heading2" and ptext(p).strip() in ch1:
        retext(p, ch1[ptext(p).strip()] + ptext(p).strip())
h32 = find_p(lambda t: t.startswith("3.2. Thiết kế giao diện")); h33 = find_p(lambda t: t.startswith("3.3. Luồng xử lý các kịch bản"))
k = 0
for e in list(body)[idx(h32) + 1: idx(h33)]:
    if e.tag == q("w", "p"):
        st = e.find("w:pPr/w:pStyle", NS)
        if st is not None and st.get(q("w", "val")) == "Heading3":
            k += 1; retext(e, "3.2.%d. %s" % (k, ptext(e).replace("\xa0", "").strip()))
LOG.append("Đánh số mục: 1.1–1.4 (Chương 1) và 3.2.1–3.2.%d (mục Thiết kế giao diện)" % k)

# ------------------------------------------------------------------ 6. dựng ảnh theo luồng kịch bản
max_id = max(int(x.get("id")) for x in body.iter(q("wp", "docPr")))
next_rid = [1]
def add_media(src_png, name):
    dst = os.path.join(media, name); shutil.copyfile(src_png, dst)
    rid = "rIdV7%02d" % next_rid[0]; next_rid[0] += 1
    el = etree.SubElement(rroot, q("rel", "Relationship"))
    el.set("Id", rid); el.set("Type", NS["r"] + "/image"); el.set("Target", "media/" + name)
    return rid
SHOT_RID = {}
def shot_rid(name):
    """name: tên tệp ảnh (không đuôi). Ảnh đã có ở mục 3.2 thì dùng lại quan hệ cũ."""
    if name in SHOT_RID: return SHOT_RID[name]
    if name in NAME2N:
        rid = t2rid["media/image%d.png" % NAME2N[name]]
    else:
        sub = "flow/" if name.startswith("FrmMain_Menu_") else ""
        rid = add_media(os.path.join(SHOTS, sub + name + ".png"), "v7_" + name + ".png")
    SHOT_RID[name] = rid; return rid
def shot_px(name):
    sub = "flow/" if name.startswith("FrmMain_Menu_") else ""
    with Image.open(os.path.join(SHOTS, sub + name + ".png")) as im: return im.size

def mk(xml):
    return etree.fromstring('<root xmlns:w="%s" xmlns:a="%s" xmlns:r="%s" xmlns:wp="%s" xmlns:pic="%s">%s</root>'
                            % (NS["w"], NS["a"], NS["r"], NS["wp"], NS["pic"], xml))[0]
def esc(s): return s.replace("&", "&amp;").replace("<", "&lt;").replace(">", "&gt;")
def img_p(name, alt):
    global max_id
    max_id += 1
    cx, cy = emu_size(*shot_px(name)); rid = shot_rid(name)
    return mk(
        '<w:p><w:pPr><w:keepNext/><w:spacing w:before="160" w:after="40"/><w:jc w:val="center"/></w:pPr><w:r><w:drawing>'
        '<wp:inline distT="0" distB="0" distL="0" distR="0"><wp:extent cx="%d" cy="%d"/><wp:effectExtent l="0" t="0" r="0" b="0"/>'
        '<wp:docPr id="%d" name="Picture %d" descr="%s"/><wp:cNvGraphicFramePr><a:graphicFrameLocks noChangeAspect="1"/></wp:cNvGraphicFramePr>'
        '<a:graphic><a:graphicData uri="http://schemas.openxmlformats.org/drawingml/2006/picture"><pic:pic>'
        '<pic:nvPicPr><pic:cNvPr id="%d" name="%s.png"/><pic:cNvPicPr/></pic:nvPicPr>'
        '<pic:blipFill><a:blip r:embed="%s"/><a:stretch><a:fillRect/></a:stretch></pic:blipFill>'
        '<pic:spPr><a:xfrm><a:off x="0" y="0"/><a:ext cx="%d" cy="%d"/></a:xfrm><a:prstGeom prst="rect"><a:avLst/></a:prstGeom>'
        '<a:ln w="6350"><a:solidFill><a:srgbClr val="BFBFBF"/></a:solidFill></a:ln></pic:spPr></pic:pic></a:graphicData></a:graphic>'
        '</wp:inline></w:drawing></w:r></w:p>' % (cx, cy, max_id, max_id, esc(alt).replace('"', "&quot;"), max_id, name, rid, cx, cy))
def cap_p(text):
    return mk('<w:p><w:pPr><w:spacing w:after="120"/><w:jc w:val="center"/><w:rPr><w:i/><w:iCs/></w:rPr></w:pPr>'
              '<w:r><w:rPr><w:i/><w:iCs/></w:rPr><w:t xml:space="preserve">%s</w:t></w:r></w:p>' % esc(text))
def body_p(text):
    return mk('<w:p><w:pPr><w:ind w:firstLine="720"/></w:pPr><w:r><w:t xml:space="preserve">%s</w:t></w:r></w:p>' % esc(text))

def story(anchor, items, lead):
    """Chèn sau `anchor`: đoạn dẫn + (ảnh, chú thích) lần lượt."""
    cur = anchor
    for el in [body_p(lead)] + [x for name, cap in items for x in (img_p(name, cap), cap_p(cap))]:
        cur.addnext(el); cur = el

# xóa khối ảnh cũ (giữa chú thích sơ đồ và đoạn dẫn của bảng) rồi chèn khối mới sau bảng
def drop_between(start_cap_prefix, stop_prefix):
    s = find_p(lambda t: t.startswith(start_cap_prefix)); e = find_p(lambda t: t.startswith(stop_prefix))
    n = 0
    cur = s.getnext()
    while cur is not e:
        nxt = cur.getnext(); body.remove(cur); cur = nxt; n += 1
    return n
n1 = drop_between("Hình 3.31. ", "Bảng 3.3 mô tả từng lần")
n2 = drop_between("Hình 3.32. ", "Bảng 3.4 mô tả từng lần")
n3 = drop_between("Hình 3.34. ", "Bảng 3.5 mô tả từng lần")
LOG.append("Đã xóa khối ảnh cũ ở KB1/KB2/KB3 (%d + %d + %d đoạn) và dựng lại" % (n1, n2, n3))

KB1 = [
 ("FrmMain_Menu_Tep", "Bước CB – Cửa sổ chính (UC01.2): Tệp → Mở…"),
 ("FrmMain_Menu_DuLieu", "Bước CB – Cửa sổ chính (UC03.1): Dữ liệu → Thêm dữ liệu Vector…"),
 ("FrmThemDuLieu_Vector", "Bước CB – FrmThemDuLieu (UC03.1): [Duyệt…], chọn lớp, [Thêm] (Hình 3.3)"),
 ("FrmMain_Menu_BaiToan", "Bước 1 – Cửa sổ chính (UC11.1): Bài toán → Quản lý tiêu chí… (menu chỉ hiện với Cán bộ quản lý)"),
 ("FrmQuanLyTieuChi", "Bước 1 – FrmQuanLyTieuChi (UC11.1, UC11.3): [Mở kịch bản…], [Thêm tiêu chí], [Sửa], [Xóa] (Hình 3.14)"),
 ("FrmMoKichBan", "Bước 1 – Hộp thoại mở tệp kịch bản (UC11.3): [Mở] / [Hủy]; ví dụ tệp có hai tiêu chí lỗi nguồn (luồng thay thế 2a)"),
 ("FrmTieuChi_Sua", "Bước 1 – FrmTieuChi (UC11.1): nhập tiêu chí, [Thêm dòng] / [Xóa dòng] bảng ngưỡng, [Lưu] (Hình 3.15)"),
 ("FrmMoiTruongPhanTich", "Bước 2 – FrmMoiTruongPhanTich (UC11.2): chọn phạm vi, kích thước ô, hệ tọa độ, thư mục, [Áp dụng] (Hình 3.16)"),
 ("FrmTrongSoAHP_NhatQuan", "Bước 3 và 4 – FrmTrongSoAHP (UC12): nhập aij, [Tính]; CR < 0,10 nên nút [Áp dụng] được bật (Hình 3.18)"),
 ("FrmTrongSoAHP_KhongNhatQuan", "Bước 4 (luồng 4a) – FrmTrongSoAHP (UC12): CR ≥ 0,10, CR tô đỏ, [Áp dụng] bị vô hiệu, nêu cặp mâu thuẫn nhất (KK); sửa aij rồi [Tính] lại (Hình 3.19)"),
 ("FrmLuuKichBan", "Bước 5 – FrmLuuKichBan (UC11.3): nhập tên, mã, định dạng, nơi lưu, [Lưu] (Hình 3.17)"),
]
KB2 = [
 ("FrmQuanLyTieuChi", "Đầu vào – FrmQuanLyTieuChi (UC11.3): [Mở kịch bản…] (Hình 3.14)"),
 ("FrmMoKichBan", "Đầu vào – Hộp thoại mở tệp kịch bản (UC11.3): chọn tệp kịch bản đã lưu ở KB1, [Mở]"),
 ("FrmMain_Menu_PhanTich_ThichNghi", "Đầu vào – Cửa sổ chính (UC13): Phân tích → Xây dựng bản đồ thích nghi…"),
 ("FrmBanDoThichNghi_Buoc1", "Bước 1 – FrmBanDoThichNghi, tab 1. Tạo lớp tiêu chí (UC13.1): [Chọn tất cả], [Xác nhận chạy] (Hình 3.20)"),
 ("FrmBanDoThichNghi_Buoc2", "Bước 2 – FrmBanDoThichNghi, tab 2. Chuẩn hóa (UC13.2): [Xem trước], [Áp dụng] (Hình 3.21)"),
 ("FrmBanDoThichNghi_Buoc3", "Bước 3 – FrmBanDoThichNghi, tab 3. Ràng buộc (UC13.3): [Tạo ràng buộc] (Hình 3.22)"),
 ("FrmBanDoThichNghi_Buoc4", "Bước 4 và 5 – FrmBanDoThichNghi, tab 4. Chồng xếp và bản đồ thích nghi (UC13.4): [Chạy], bảng và biểu đồ diện tích theo mức (Hình 3.23)"),
 ("FrmKyHieuRaster", "Bước 4 (tiếp) – FrmKyHieuRaster (UC04.3): [Chỉnh hiển thị raster…], [Áp dụng] (Hình 3.6)"),
]
KB3 = [
 ("FrmMain_Menu_PhanTich_LuaChon", "Bước 1 – Cửa sổ chính (UC14): Phân tích → Lựa chọn phương án…"),
 ("FrmLuaChonPhuongAn", "Bước 1 đến 3 – FrmLuaChonPhuongAn (UC14): [Chạy trích xuất], bảng xếp hạng, [Phóng tới phương án] (Hình 3.24)"),
 ("FrmPhamViPhucVu", "Bước 3 (KK) – FrmPhamViPhucVu (UC16): chọn phương pháp, bán kính, [Chạy], [Xuất bảng (KK)] (Hình 3.27)"),
 ("FrmXuatBang", "Bước 3 (KK) – Hộp thoại xuất bảng (UC07): chọn phạm vi, định dạng, tên tệp, [Lưu]"),
 ("FrmKetQuaXuat", "Bước 3 (KK) – Thông báo kết quả xuất (UC07): các tệp đã tạo, [Mở thư mục]"),
 ("FrmMain_Menu_PhanTich_SoSanh", "Bước 4 (KK) – Cửa sổ chính (UC15): Phân tích → So sánh kịch bản (KK)… (hoặc Phân tích độ nhạy (KK)…)"),
 ("FrmSoSanhKichBan_SoSanh", "Bước 4 (KK) – FrmSoSanhKichBan, tab So sánh kịch bản (UC15.1): [So sánh] (Hình 3.25)"),
 ("FrmSoSanhKichBan_DoNhay", "Bước 4 (KK) – FrmSoSanhKichBan, tab Phân tích độ nhạy (UC15.2): [Chạy] (Hình 3.26)"),
 ("FrmMain_Menu_BaoCao", "Bước 5 – Cửa sổ chính (UC17): Báo cáo → Xuất báo cáo quyết định…"),
 ("FrmXuatBaoCao", "Bước 5 – FrmXuatBaoCao (UC17): [Duyệt…], chọn thành phần, [Xuất] (Hình 3.28)"),
]
# kiểm tra số hình viện dẫn đúng với chú thích hiện hành
caps = {}
for p in paras():
    m = re.match(r"^(Hình 3\.\d+)\. (.*)$", ptext(p))
    if m: caps[m.group(1)] = m.group(2)
for lst in (KB1, KB2, KB3):
    for name, cap in lst:
        for ref in re.findall(r"\((Hình 3\.\d+)\)", cap):
            form = name.split("_")[0]
            assert form in caps[ref], "%s: %s là '%s'" % (cap, ref, caps[ref])

LEAD1 = ("Các ảnh dưới đây là ảnh chụp thật từ ứng dụng, xếp đúng thứ tự các dòng của Bảng 3.3. Mỗi ảnh ghi số bước, màn hình, "
         "mã use case và nút bấm giống các cột của bảng, kèm số hình ở Mục 3.2 nếu màn hình đã được trình bày ở đó. "
         "Hộp thoại chọn tệp .mxd là hộp thoại chuẩn của Windows nên không chụp riêng.")
LEAD2 = ("Các ảnh dưới đây xếp theo thứ tự các dòng của Bảng 3.4 (cách ghi như KB1). Dòng [Xác định trọng số…] dùng lại FrmTrongSoAHP "
         "đã chụp ở KB1 (Hình 3.18) nên không lặp lại; khung bản đồ trong ảnh giao diện chưa nạp dữ liệu nên chưa thể hiện bản đồ thích nghi "
         "sau [Xem trên bản đồ].")
LEAD3 = "Các ảnh dưới đây xếp theo thứ tự các dòng của Bảng 3.5 (cách ghi như KB1); các bước ghi (KK) là chức năng bổ sung."
story(find_p(lambda t: t.startswith("Bảng 3.3. Luồng chuyển màn hình của KB1")), KB1, LEAD1)
story(find_p(lambda t: t.startswith("Bảng 3.4. Luồng chuyển màn hình của KB2")), KB2, LEAD2)
story(find_p(lambda t: t.startswith("Khi xuất bản đồ trong báo cáo")), KB3, LEAD3)
LOG.append("Ảnh theo luồng: KB1 %d ảnh, KB2 %d ảnh, KB3 %d ảnh" % (len(KB1), len(KB2), len(KB3)))

# ------------------------------------------------------------------ 7. kiểm tra đánh số
seq = [ptext(p) for p in paras()]
figs = [int(m.group(1)) for t in seq for m in [re.match(r"^Hình 3\.(\d+)\. ", t)] if m]
assert figs == list(range(1, len(figs) + 1)), "Hình chương 3 không liên tục: %s" % figs
tabs = [m.group(1) for t in seq for m in [re.match(r"^Bảng (3\.\d+)\. ", t)] if m]
assert tabs == ["3.%d" % i for i in range(1, len(tabs) + 1)], "Bảng chương 3 không liên tục: %s" % tabs
LOG.append("Hình chương 3: 3.1–3.%d liên tục; Bảng chương 3: 3.1–3.%d liên tục" % (figs[-1], len(tabs)))

# ------------------------------------------------------------------ 8. ghi
tree.write(doc_path, xml_declaration=True, encoding="UTF-8", standalone=True)
rtree.write(rels_path, xml_declaration=True, encoding="UTF-8", standalone=True)
if os.path.exists(OUT): os.remove(OUT)
with zipfile.ZipFile(OUT, "w", zipfile.ZIP_DEFLATED) as z:
    z.write(os.path.join(V7, "[Content_Types].xml"), "[Content_Types].xml")
    for dp, dn, fn in os.walk(V7):
        for f in sorted(fn):
            full = os.path.join(dp, f); arc = os.path.relpath(full, V7).replace(os.sep, "/")
            if arc != "[Content_Types].xml": z.write(full, arc)
print("\n".join(LOG)); print("→", OUT)
