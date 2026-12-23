"""Đọc SRS_GIS_v4.docx (chỉ dùng stdlib) và trích danh sách use case / chức năng kỳ vọng."""
import re
import zipfile
from pathlib import Path
from xml.etree import ElementTree as ET

ROOT = Path(__file__).resolve().parents[2]
SRS_PATH = ROOT / "SRS_GIS_v4.docx"
W = "{http://schemas.openxmlformats.org/wordprocessingml/2006/main}"


def _ptext(p):
    t = ""
    for el in p.iter():
        if el.tag == W + "t":
            t += el.text or ""
        elif el.tag == W + "tab":
            t += "\t"
    return t


def srs_lines(path=SRS_PATH):
    """Trả về danh sách dòng; hàng bảng được nối bằng ' | '."""
    z = zipfile.ZipFile(path)
    body = ET.fromstring(z.read("word/document.xml")).find(W + "body")
    lines = []
    for child in body:
        if child.tag == W + "p":
            t = _ptext(child).strip()
            if t:
                lines.append(t)
        elif child.tag == W + "tbl":
            for tr in child.iter(W + "tr"):
                cells = []
                for tc in tr.findall(W + "tc"):
                    cells.append(" / ".join(_ptext(p).strip() for p in tc.iter(W + "p") if _ptext(p).strip()))
                lines.append(" | ".join(cells))
    return lines


def expected(path=SRS_PATH):
    """Trả về (units, functions, titles, kk).

    units     : tập đơn vị use case (UC01.1 … hoặc UC07 nếu không có use case con)
    functions : tập NT-xx / RQ-xx
    titles    : dict mã UC -> tên use case (bảng 3.1)
    kk        : tập mã chức năng / UC bổ sung (KK)
    """
    lines = srs_lines(path)
    units, functions, titles, kk = set(), set(), {}, set()
    for ln in lines:
        m = re.match(r"^Mã Use case \| (UC\d\d)(?: \((UC\d\d)\.(\d) – (UC\d\d)\.(\d)\))? \| Tên Usecase \| (.+)$", ln)
        if m:
            uc, _, a, _, b, title = m.groups()
            if a:
                for k in range(int(a), int(b) + 1):
                    units.add(f"{uc}.{k}")
            else:
                units.add(uc)
            titles[uc] = title.strip()
        for fm in re.finditer(r"\b((?:NT|RQ)-\d\d) \((BB|KK)\)", ln):
            functions.add(fm.group(1))
            if fm.group(2) == "KK":
                kk.add(fm.group(1))
        tm = re.match(r"^(UC\d\d) \| ([^|]+?) \| ACT-\d\d \|", ln)
        if tm and "(KK)" in tm.group(2):
            kk.add(tm.group(1))
    return units, functions, titles, kk


def unit_to_uc(unit):
    return unit.split(".")[0]


def function_table(path=SRS_PATH):
    """NT-xx / RQ-xx -> (tên chức năng, 'BB'|'KK', nhóm, actor)."""
    out = {}
    group = ""
    for ln in srs_lines(path):
        parts = [p.strip() for p in ln.split(" | ")]
        if len(parts) >= 5:
            m = re.match(r"^((?:NT|RQ)-\d\d) \((BB|KK)\)$", parts[1])
            if m:
                if parts[0]:
                    group = parts[0]
                out[m.group(1)] = (parts[2], m.group(2), group, parts[-1])
    return out


def uc_table(path=SRS_PATH):
    """UCxx -> dict(title, actor, covers, rel)."""
    out = {}
    for ln in srs_lines(path):
        m = re.match(r"^(UC\d\d) \| ([^|]+?) \| (ACT-\d\d) \| ([^|]+?) \| (.+)$", ln)
        if m:
            out[m.group(1)] = dict(title=m.group(2).strip(), actor=m.group(3), covers=m.group(4).strip(), rel=m.group(5).strip())
    return out


def subuc_titles(path=SRS_PATH):
    """UCxx.y -> tên use case con (tiêu đề in nghiêng trong bảng đặc tả)."""
    out = {}
    for ln in srs_lines(path):
        m = re.match(r"^\s*\|\s*([^|]+?) \((UC\d\d\.\d)\)\s*$", ln)
        if m:
            out[m.group(2)] = m.group(1).strip()
    return out
