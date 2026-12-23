"""Dump a docx: paragraphs (style, text, images), tables summarised. Usage: dump_docx.py <unpacked_dir> > out.txt"""
import sys, re, os
from lxml import etree
W = "http://schemas.openxmlformats.org/wordprocessingml/2006/main"
NS = {"w": W, "a": "http://schemas.openxmlformats.org/drawingml/2006/main",
      "r": "http://schemas.openxmlformats.org/officeDocument/2006/relationships",
      "wp": "http://schemas.openxmlformats.org/drawingml/2006/wordprocessingDrawing",
      "pic": "http://schemas.openxmlformats.org/drawingml/2006/picture"}
d = sys.argv[1]
rels = etree.parse(os.path.join(d, "word/_rels/document.xml.rels")).getroot()
rid2t = {r.get("Id"): r.get("Target") for r in rels}
doc = etree.parse(os.path.join(d, "word/document.xml")).getroot()
body = doc.find("w:body", NS)
def ptext(p):
    out = []
    for el in p.iter():
        if el.tag == f"{{{W}}}t": out.append(el.text or "")
        elif el.tag == f"{{{W}}}tab": out.append("\t")
        elif el.tag == f"{{{W}}}br": out.append("\n")
    return "".join(out)
def pimgs(p):
    res = []
    for bl in p.iter("{%s}blip" % NS["a"]):
        rid = bl.get("{%s}embed" % NS["r"])
        ext = None
        par = bl.getparent()
        while par is not None and par.tag not in ("{%s}inline" % NS["wp"], "{%s}anchor" % NS["wp"]): par = par.getparent()
        if par is not None:
            e = par.find("wp:extent", NS)
            if e is not None: ext = (int(e.get("cx")), int(e.get("cy")))
        res.append((rid2t.get(rid), ext))
    return res
i = 0
for el in body:
    tag = etree.QName(el).localname
    if tag == "p":
        st = el.find("w:pPr/w:pStyle", NS)
        st = st.get("{%s}val" % W) if st is not None else ""
        t = ptext(el)
        im = pimgs(el)
        print(f"[{i}] P({st}) {t!r}" + (f" IMG={im}" if im else ""))
    elif tag == "tbl":
        rows = el.findall("w:tr", NS)
        print(f"[{i}] TABLE rows={len(rows)}")
        for r in rows:
            cells = []
            for c in r.findall("w:tc", NS):
                ct = " / ".join(ptext(p) for p in c.findall("w:p", NS))
                imgs = [pimgs(p) for p in c.findall("w:p", NS)]
                imgs = [x for sub in imgs for x in sub]
                cells.append(ct + (f" IMG={imgs}" if imgs else ""))
            print("    | " + " | ".join(cells))
    else:
        print(f"[{i}] {tag}")
    i += 1
