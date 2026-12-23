"""Phát mã C# WinForms (Designer-compatible) từ FormSpec."""
import re
from decimal import Decimal

from dsl import N, DEF_H, LABEL_KINDS

WF = "System.Windows.Forms."
DR = "System.Drawing."
DV = "System.Windows.Forms.DataVisualization.Charting."

TYPES = {
    "Label": WF + "Label", "Text": WF + "TextBox", "Combo": WF + "ComboBox", "Num": WF + "NumericUpDown",
    "Check": WF + "CheckBox", "Radio": WF + "RadioButton", "Btn": WF + "Button", "Grid": WF + "DataGridView",
    "ListV": WF + "ListView", "Tree": WF + "TreeView", "ListBox": WF + "ListBox", "CheckList": WF + "CheckedListBox",
    "Progress": WF + "ProgressBar", "Track": WF + "TrackBar", "Rich": WF + "RichTextBox", "Link": WF + "LinkLabel",
    "Panel": WF + "Panel", "Group": WF + "GroupBox", "Fields": WF + "TableLayoutPanel", "Flow": WF + "FlowLayoutPanel",
    "Tabs": WF + "TabControl", "Page": WF + "TabPage", "Split": WF + "SplitContainer", "Menu": WF + "MenuStrip",
    "Tool": WF + "ToolStrip", "Status": WF + "StatusStrip", "Chart": DV + "Chart",
    "AxMap": "ESRI.ArcGIS.Controls.AxMapControl", "AxToc": "ESRI.ArcGIS.Controls.AxTOCControl",
    "AxLayout": "ESRI.ArcGIS.Controls.AxPageLayoutControl", "Ctx": WF + "ContextMenuStrip",
    "M": WF + "ToolStripMenuItem", "TB": WF + "ToolStripButton", "TDrop": WF + "ToolStripDropDownButton",
    "TCombo": WF + "ToolStripComboBox", "TLabel": WF + "ToolStripLabel", "TText": WF + "ToolStripTextBox",
    "SL": WF + "ToolStripStatusLabel", "SDrop": WF + "ToolStripDropDownButton", "SText": WF + "ToolStripTextBox",
    "SEP": WF + "ToolStripSeparator", "Uc": "UserControl",
}


def tname(n):
    return "FloodProject.Forms." + n.get("type") if n.kind == "Uc" else TYPES[n.kind]

INIT = {"Grid", "Num", "Track", "Split", "Chart", "AxMap", "AxToc", "AxLayout"}
SUSP = {"Panel", "Group", "Fields", "Flow", "Tabs", "Page", "Split", "Menu", "Tool", "Status"}
PERF = SUSP  # mọi container phải PerformLayout, nếu không con của GroupBox/Panel lồng nhau giữ kích thước tạm
STRIPS = {"Menu", "Tool", "Status"}
DROPS = {"M", "TDrop", "SDrop"}
BIG = {"Uc", "Grid", "ListV", "Tree", "ListBox", "CheckList", "Rich", "Panel", "Chart", "Tabs", "Group", "Fields", "Split",
       "AxMap", "AxToc", "AxLayout"}


# ---------------------------------------------------------------- helpers
def cs(s):
    return '"' + (s.replace("\\", "\\\\").replace('"', '\\"').replace("\r", "").replace("\n", "\\r\\n")
                  .replace("\t", "\\t")) + '"'


def lit(v):
    if v is None:
        return "null"
    if isinstance(v, bool):
        return "true" if v else "false"
    if isinstance(v, (int, float)):
        return repr(v)
    return cs(str(v))


def sz(w, h):
    return f"new {DR}Size({int(w)}, {int(h)})"


def pad_expr(p):
    return f"new {WF}Padding({p[0]}, {p[1]}, {p[2]}, {p[3]})"


def color(c):
    c = c.lstrip("#")
    if re.fullmatch(r"[0-9A-Fa-f]{6}", c):
        return f"{DR}Color.FromArgb({int(c[0:2], 16)}, {int(c[2:4], 16)}, {int(c[4:6], 16)})"
    return f"{DR}Color.{c}"


def anchor_expr(a):
    names = {"T": "Top", "B": "Bottom", "L": "Left", "R": "Right"}
    parts = [f"{WF}AnchorStyles.{names[c]}" for c in a]
    if len(parts) == 1:
        return parts[0]
    return f"(({WF}AnchorStyles)(({' | '.join(parts)})))"


def s32(v):
    v &= 0xFFFFFFFF
    return v - (1 << 32) if v >= (1 << 31) else v


def dec_expr(v):
    d = Decimal(str(v))
    sign = 0x80000000 if d < 0 else 0
    d = abs(d)
    exp = -d.as_tuple().exponent if d.as_tuple().exponent < 0 else 0
    scaled = int(d.scaleb(exp))
    lo, mid, hi = scaled & 0xFFFFFFFF, (scaled >> 32) & 0xFFFFFFFF, (scaled >> 64) & 0xFFFFFFFF
    flags = (exp << 16) | sign
    return f"new decimal(new int[] {{{s32(lo)}, {s32(mid)}, {s32(hi)}, {s32(flags)}}})"


def keys_expr(k):
    parts = [p.strip() for p in k.split("+")]
    mods = {"Ctrl": "Control", "Shift": "Shift", "Alt": "Alt"}
    out = []
    for p in parts:
        if p in mods:
            out.append(f"{WF}Keys.{mods[p]}")
        elif re.fullmatch(r"\d", p):
            out.append(f"{WF}Keys.D{p}")
        else:
            out.append(f"{WF}Keys.{p}")
    if len(out) == 1:
        return f"(({WF}Keys){out[0]})"
    return f"(({WF}Keys)(({' | '.join(out)})))"


def hgt(n):
    if n.get("h"):
        return n.get("h")
    k = n.kind
    if k == "Fields":
        return sum(row_h(r) for r in n.p["rows"]) + n.p["pad"][1] + n.p["pad"][3]
    if k in ("Group", "Panel"):
        extra = 30 if k == "Group" else 0
        pad = n.get("pad")
        if pad:
            extra += pad[1] + pad[3]
        return sum(hgt(c) for c in n.children if c.get("dock") in ("Top", "Bottom")) + extra
    return DEF_H.get(k, 100)


def flow_h(kids):
    return max(29, max((hgt(c) if c.kind != "Label" else 23) for c in kids) + 6)


def row_h(r):
    if r.get("h"):
        return r["h"]
    hs = []
    for c in (r["ctrl"], r["ctrl2"]):
        if c is None:
            continue
        if isinstance(c, list):
            hs.append(flow_h(c))
        else:
            hs.append(hgt(c))
    return max(30, (max(hs) if hs else 22) + 8)


# ---------------------------------------------------------------- model
class Model:
    def __init__(self, spec):
        self.spec = spec
        self.nodes = []      # control nodes (flat, parents first)
        self.items = []      # strip items
        self.ctx = []        # ContextMenuStrip components
        self.names = {}
        self.sepn = 0
        self.ti = {}
        for n in spec.root:
            self.reg(n, None)
        for c in spec.components:
            self.add_name(c.name)
            c.owner = None
            c.p["items"] = self.reg_items(c, c.get("items"))
            self.ctx.append(c)

    def add_name(self, name):
        if name in self.names:
            raise ValueError(f"{self.spec.name}: trùng tên control '{name}'")
        self.names[name] = True

    def reg(self, n, par):
        self.add_name(n.name)
        n.parent = par
        self.nodes.append(n)
        if n.kind == "Fields":
            self.expand_fields(n)
        elif par is not None and par.kind in ("Panel", "Group", "Page", "Split") and not n.get("dock"):
            if n.kind == "Menu":
                n.p["dock"] = "Top"
            else:
                raise ValueError(f"{self.spec.name}: '{n.name}' trong {par.name} thiếu dock")
        if n.kind in STRIPS:
            n.p["items"] = self.reg_items(n, n.get("items"), n.get("mode"))
        for c in list(n.children):
            self.reg(c, n)

    def reg_items(self, owner, items, mode=None):
        out = []
        for it in items:
            if it == "-":
                self.sepn += 1
                it = N("SEP", f"toolStripSeparator{self.sepn}")
            self.add_name(it.name)
            it.owner = owner
            it.p["_mode"] = mode
            self.items.append(it)
            out.append(it)
            if it.kind in DROPS and it.get("items"):
                it.p["items"] = self.reg_items(it, it.get("items"), mode)
        return out

    def expand_fields(self, f):
        cols = f.p["cols"]
        kids = []
        for ri, r in enumerate(f.p["rows"]):
            pairs = [(r["label"], r["ctrl"]), (r["label2"], r["ctrl2"])]
            if cols == 2 and (r["label2"] is not None or r["ctrl2"] is not None):
                raise ValueError(f"{self.spec.name}: Fields '{f.name}' dòng {ri} dùng cặp thứ hai nhưng cols=2 (cần cols=4)")
            for pi, (lab, ctrl) in enumerate(pairs):
                if ctrl is None and lab is None:
                    continue
                if isinstance(ctrl, list):
                    for c in ctrl:
                        if c.kind == "Label" and not c.get("margin"):
                            c.p["margin"] = (3, 6, 3, 0)
                    ctrl = N("Flow", ctrl[0].name + "Flow", children=ctrl, dock=None, flow="LTR", h=flow_h(ctrl))
                    ctrl.p["pad"] = None
                if lab is not None and ctrl is not None:
                    lbl = N("Label", "lbl_" + ctrl.name, text=lab + (" *" if r["req"] and pi == 0 else ""))
                    lbl.p["anchor"] = "L"
                    lbl.cell = (pi * 2, ri, 1)
                    kids.append(lbl)
                    ccol = pi * 2 + 1
                    span = 1
                    if pi == 0 and cols == 4 and r["ctrl2"] is None and r["label2"] is None:
                        span = 3
                else:
                    ccol, span = pi * 2, cols
                if ctrl is None:      # chỉ có nhãn (ví dụ gợi ý)
                    lbl = N("Label", "lbl_row%d_%d" % (ri, pi), text=lab)
                    lbl.cell = (0, ri, cols)
                    lbl.p["anchor"] = "L"
                    kids.append(lbl)
                    continue
                ctrl.cell = (ccol, ri, span)
                if ctrl.kind in BIG or (ctrl.kind == "Text" and ctrl.get("multiline")) or (ctrl.kind == "Label" and ctrl.get("autosize") is False):
                    ctrl.p["dock"] = "Fill"
                elif ctrl.kind in LABEL_KINDS:
                    ctrl.p["anchor"] = "L"
                elif ctrl.get("w"):
                    ctrl.p["anchor"] = "L"
                else:
                    ctrl.p["anchor"] = "LR"
                kids.append(ctrl)
        f.children = kids

    # ------------------------------------------------------------ queries
    def uses_ocx(self):
        return any(n.get("ocx") for n in self.nodes)


# ---------------------------------------------------------------- property blocks
SPEC_SIZE = [(600, 400)]


def size_of(n):
    sw, sh = SPEC_SIZE[0]
    d = n.get("dock")
    if d in ("Top", "Bottom"):
        return sz(n.get("w") or sw, hgt(n))
    if d == "Fill":
        return sz(n.get("w") or sw, n.get("h") or sh)
    if d in ("Left", "Right"):
        return sz(n.get("w") or 100, n.get("h") or sh)
    return sz(n.get("w") or 100, hgt(n))


def base_props(n):
    """Thuộc tính chung (Dock/Anchor/Margin/Enabled/TabIndex)."""
    out = []
    d = n.get("dock")
    if d:
        out.append(("Dock", f"{WF}DockStyle.{d}"))
    elif n.get("anchor"):
        out.append(("Anchor", anchor_expr(n.get("anchor"))))
    if n.get("margin"):
        out.append(("Margin", pad_expr(n.get("margin"))))
    return out


def node_props(n, model):
    k = n.kind
    P = []
    if k == "Label":
        if n.get("autosize", True):
            P.append(("AutoSize", "true"))
        else:
            P.append(("AutoSize", "false"))
        P += base_props(n)
        if n.get("align"):
            P.append(("TextAlign", f"{DR}ContentAlignment.{n.get('align')}"))
        if n.get("color"):
            P.append(("ForeColor", color(n.get("color"))))
        if n.get("bold"):
            P.append(("Font", f'new {DR}Font("Segoe UI", {n.get("size", 9)}F, {DR}FontStyle.Bold)'))
        elif n.get("size"):
            P.append(("Font", f'new {DR}Font("Segoe UI", {n.get("size")}F)'))
        P.append(("Size", size_of(n) if not n.get("autosize", True) else sz(40, 15)))
        P.append(("Text", cs(n.get("text"))))
        return P
    if k == "Text":
        P += base_props(n)
        if n.get("multiline"):
            P.append(("Multiline", "true"))
            P.append(("ScrollBars", f"{WF}ScrollBars.Vertical"))
        if n.get("readonly"):
            P.append(("ReadOnly", "true"))
        P.append(("Size", sz(n.get("w") or 100, hgt(n))))
        P.append(("Text", cs(n.get("text"))))
        return P
    if k == "Combo":
        P += base_props(n)
        P.append(("DropDownStyle", f"{WF}ComboBoxStyle.{'DropDown' if n.get('edit') else 'DropDownList'}"))
        P.append(("FormattingEnabled", "true"))
        if n.get("items"):
            P.append(("Items.AddRange", "new object[] {\n            " + ",\n            ".join(cs(i) for i in n.get("items")) + "}"))
            if n.get("sel") is not None and n.get("sel") >= 0 and not n.get("edit"):
                P.append(("SelectedIndex", str(n.get("sel"))))
        P.append(("Size", sz(n.get("w") or 121, 23)))
        return P
    if k == "Num":
        P += base_props(n)
        if n.get("dec"):
            P.append(("DecimalPlaces", str(n.get("dec"))))
        if n.get("inc") is not None:
            P.append(("Increment", dec_expr(n.get("inc"))))
        P.append(("Maximum", dec_expr(n.get("hi"))))
        P.append(("Minimum", dec_expr(n.get("lo"))))
        P.append(("Size", sz(n.get("w") or 110, 23)))
        P.append(("TextAlign", f"{WF}HorizontalAlignment.Right"))
        P.append(("Value", dec_expr(n.get("value"))))
        return P
    if k in ("Check", "Radio"):
        P.append(("AutoSize", "true"))
        P += base_props(n)
        P.append(("Size", sz(max(40, 14 + 7 * len(n.get("text"))), 19)))
        P.append(("Text", cs(n.get("text"))))
        if k == "Radio" and n.get("checked"):
            P.append(("TabStop", "true"))
        if n.get("checked"):
            P.append(("Checked", "true"))
        P.append(("UseVisualStyleBackColor", "true"))
        return P
    if k == "Btn":
        P += base_props(n)
        P.append(("Size", sz(n.get("w"), n.get("h"))))
        P.append(("Text", cs(n.get("text"))))
        if n.get("back"):
            P.append(("BackColor", color(n.get("back"))))
        if not n.get("enabled", True):
            P.append(("Enabled", "false"))
        if n.get("result"):
            P.append(("DialogResult", f"{WF}DialogResult.{n.get('result')}"))
        P.append(("UseVisualStyleBackColor", "true" if not n.get("back") else "false"))
        return P
    if k == "Link":
        P.append(("AutoSize", "true"))
        P += base_props(n)
        P.append(("Size", sz(80, 15)))
        P.append(("TabStop", "true"))
        P.append(("Text", cs(n.get("text"))))
        return P
    if k == "Progress":
        P += base_props(n)
        P.append(("Size", sz(200, 20)))
        P.append(("Value", str(n.get("value"))))
        return P
    if k == "Track":
        P += base_props(n)
        P.append(("Maximum", str(n.get("hi"))))
        P.append(("Minimum", str(n.get("lo"))))
        P.append(("Size", sz(200, 45)))
        P.append(("TickFrequency", str(max(1, (n.get("hi") - n.get("lo")) // 10))))
        P.append(("Value", str(n.get("value"))))
        return P
    if k == "Rich":
        P += base_props(n)
        P.append(("ReadOnly", "true"))
        P.append(("BackColor", f"{DR}SystemColors.Window"))
        P.append(("Size", size_of(n)))
        P.append(("Text", cs(n.get("text"))))
        return P
    if k in ("ListBox", "CheckList"):
        P += base_props(n)
        P.append(("FormattingEnabled", "true"))
        if k == "CheckList":
            P.append(("CheckOnClick", "true"))
        if n.get("items"):
            P.append(("Items.AddRange", "new object[] {\n            " + ",\n            ".join(cs(i) for i in n.get("items")) + "}"))
        P.append(("Size", size_of(n)))
        return P
    if k == "Tree":
        P += base_props(n)
        if n.get("checks"):
            P.append(("CheckBoxes", "true"))
        P.append(("HideSelection", "false"))
        P.append(("Size", size_of(n)))
        return P
    if k == "ListV":
        P += base_props(n)
        names = [f"this.{n.name}_{c.name}" for c in n.get("cols")]
        P.append(("CheckBoxes", "true" if n.get("checks") else "false"))
        P.append(("Columns.AddRange", f"new {WF}ColumnHeader[] {{\n            " + ",\n            ".join(names) + "}"))
        P.append(("FullRowSelect", "true"))
        P.append(("GridLines", "true"))
        P.append(("HideSelection", "false"))
        P.append(("Size", size_of(n)))
        P.append(("UseCompatibleStateImageBehavior", "false"))
        P.append(("View", f"{WF}View.Details"))
        return P
    if k == "Grid":
        P += base_props(n)
        P.append(("AllowUserToAddRows", "false"))
        P.append(("AllowUserToDeleteRows", "false"))
        P.append(("AllowUserToResizeRows", "false"))
        P.append(("AutoSizeColumnsMode", f"{WF}DataGridViewAutoSizeColumnsMode.Fill"))
        P.append(("BackgroundColor", f"{DR}SystemColors.Window"))
        P.append(("ColumnHeadersHeightSizeMode", f"{WF}DataGridViewColumnHeadersHeightSizeMode.AutoSize"))
        names = [f"this.{n.name}_{c.name}" for c in n.get("cols")]
        P.append(("Columns.AddRange", f"new {WF}DataGridViewColumn[] {{\n            " + ",\n            ".join(names) + "}"))
        if n.get("ro"):
            P.append(("ReadOnly", "true"))
        P.append(("RowHeadersVisible", "false"))
        P.append(("RowTemplate.Height", "23"))
        if n.get("rowsel"):
            P.append(("SelectionMode", f"{WF}DataGridViewSelectionMode.FullRowSelect"))
        P.append(("Size", size_of(n)))
        return P
    if k in ("AxMap", "AxToc", "AxLayout"):
        P += base_props(n)
        if n.get("ocx"):
            P.append(("OcxState", f'(({WF}AxHost.State)(resources.GetObject("{n.name}.OcxState")))'))
        P.append(("Size", size_of(n)))
        return P
    if k == "Uc":
        P += base_props(n)
        P.append(("Size", size_of(n)))
        return P
    if k == "Chart":
        P += base_props(n)
        P.append(("Size", size_of(n)))
        return P
    if k == "Panel":
        P += base_props(n)
        if n.get("back"):
            P.append(("BackColor", color(n.get("back"))))
        if n.get("border"):
            P.append(("BorderStyle", f"{WF}BorderStyle.FixedSingle"))
        if n.get("pad"):
            P.append(("Padding", pad_expr(n.get("pad"))))
        P.append(("Size", size_of(n)))
        return P
    if k == "Group":
        P += base_props(n)
        P.append(("Size", size_of(n)))
        P.append(("TabStop", "false"))
        P.append(("Text", cs(n.get("text"))))
        return P
    if k == "Page":
        P.append(("Padding", pad_expr((8, 8, 8, 8))))
        P.append(("Size", sz(200, 100)))
        P.append(("Text", cs(n.get("text"))))
        P.append(("UseVisualStyleBackColor", "true"))
        return P
    if k == "Tabs":
        P += base_props(n)
        P.append(("SelectedIndex", "0"))
        P.append(("Size", size_of(n)))
        return P
    if k == "Fields":
        P += base_props(n)
        cols = n.p["cols"]
        P.append(("ColumnCount", str(cols)))
        if cols == 2:
            styles = [("Absolute", n.p["lw"]), ("Percent", 100)]
        else:
            styles = [("Absolute", n.p["lw"]), ("Percent", 50), ("Absolute", n.p["lw2"]), ("Percent", 50)]
        for t, v in styles:
            P.append(("ColumnStyles.Add", f"new {WF}ColumnStyle({WF}SizeType.{t}, {v}F)"))
        P.append(("Padding", pad_expr(n.p["pad"])))
        rows = n.p["rows"]
        P.append(("RowCount", str(len(rows))))
        for r in rows:
            P.append(("RowStyles.Add", f"new {WF}RowStyle({WF}SizeType.Absolute, {row_h(r)}F)"))
        P.append(("Size", sz(n.get("w") or 400, hgt(n))))
        return P
    if k == "Flow":
        P += base_props(n)
        P.append(("FlowDirection", f"{WF}FlowDirection.{'RightToLeft' if n.get('flow') == 'RTL' else 'LeftToRight'}"))
        P.append(("WrapContents", "true" if n.get("wrap") else "false"))
        if n.get("pad"):
            P.append(("Padding", pad_expr(n.get("pad"))))
        P.append(("Size", sz(n.get("w") or 300, hgt(n))))
        return P
    if k == "Split":
        P += base_props(n)
        if n.get("orient") == "H":
            P.append(("Orientation", f"{WF}Orientation.Horizontal"))
        if n.get("fixed"):
            P.append(("FixedPanel", f"{WF}FixedPanel.{n.get('fixed')}"))
        P.append(("Size", size_of(n)))
        P.append(("SplitterDistance", str(n.get("dist"))))
        return P
    if k in STRIPS:
        P += base_props(n)
        P.append(("ImageScalingSize", sz(24, 24) if n.get("mode") else sz(20, 20)))
        if n.p.get("items"):
            P.append(("Items.AddRange", f"new {WF}ToolStripItem[] {{\n            " + ",\n            ".join(f"this.{i.name}" for i in n.get("items")) + "}"))
        if k == "Tool":
            P.append(("GripStyle", f"{WF}ToolStripGripStyle.Hidden"))
        P.append(("Size", sz(300, 24 if k == "Menu" else 25 if k == "Tool" else 22)))
        P.append(("Text", cs(n.name)))
        return P
    if k == "Ctx":
        P.append(("ImageScalingSize", sz(20, 20)))
        P.append(("Items.AddRange", f"new {WF}ToolStripItem[] {{\n            " + ",\n            ".join(f"this.{i.name}" for i in n.get("items")) + "}"))
        P.append(("Size", sz(200, 100)))
        return P
    raise ValueError(f"không hỗ trợ kind {k}")


def display_style(it):
    if it.get("icon"):
        return f"{WF}ToolStripItemDisplayStyle." + ("Image" if it.get("_mode") == "image" else "ImageAndText")
    return f"{WF}ToolStripItemDisplayStyle.Text"


def item_props(it):
    k = it.kind
    P = []
    if k == "SEP":
        P.append(("Size", sz(6, 25)))
        return P
    if k == "M":
        P.append(("Size", sz(160, 22)))
        P.append(("Text", cs(it.get("text"))))
        if it.get("key"):
            P.append(("ShortcutKeys", keys_expr(it.get("key"))))
        if it.get("check"):
            P.append(("CheckOnClick", "true"))
        if it.get("checked"):
            P.append(("Checked", "true"))
        if not it.get("enabled", True):
            P.append(("Enabled", "false"))
    elif k == "TB":
        P.append(("DisplayStyle", display_style(it)))
        P.append(("Size", sz(40, 22)))
        P.append(("Text", cs(it.get("text"))))
        P.append(("ToolTipText", cs(it.get("tip"))))
        if it.get("check"):
            P.append(("CheckOnClick", "true"))
    elif k == "TDrop":
        P.append(("DisplayStyle", display_style(it)))
        P.append(("Size", sz(60, 22)))
        P.append(("Text", cs(it.get("text"))))
        P.append(("ToolTipText", cs(it.get("tip"))))
    elif k == "TCombo":
        P.append(("DropDownStyle", f"{WF}ComboBoxStyle.DropDownList"))
        P.append(("Items.AddRange", "new object[] {\n            " + ",\n            ".join(cs(i) for i in it.get("items")) + "}"))
        P.append(("Size", sz(it.get("w"), 25)))
    elif k == "TLabel":
        P.append(("Size", sz(40, 22)))
        P.append(("Text", cs(it.get("text"))))
    elif k in ("TText", "SText"):
        P.append(("Size", sz(it.get("w"), 23)))
        P.append(("Text", cs(it.get("text"))))
    elif k == "SL":
        if it.get("w"):
            P.append(("AutoSize", "false"))
            P.append(("Size", sz(it.get("w"), 17)))
        else:
            P.append(("Size", sz(60, 17)))
        if it.get("spring"):
            P.append(("Spring", "true"))
        P.append(("Text", cs(it.get("text"))))
        if it.get("border"):
            P.append(("BorderSides", f"(({WF}ToolStripStatusLabelBorderSides)((({WF}ToolStripStatusLabelBorderSides.Left | {WF}ToolStripStatusLabelBorderSides.Right))))"))
            P.append(("BorderStyle", f"{WF}Border3DStyle.Etched"))
    elif k == "SDrop":
        P.append(("DisplayStyle", f"{WF}ToolStripItemDisplayStyle.Text"))
        P.append(("Size", sz(it.get("w") or 140, 20)))
        P.append(("Text", cs(it.get("text"))))
    if it.kind in DROPS and it.p.get("items"):
        P.append(("DropDownItems.AddRange", f"new {WF}ToolStripItem[] {{\n            " + ",\n            ".join(f"this.{c.name}" for c in it.get("items")) + "}"))
    return P


def fmt_prop(obj, pn, pv):
    if pn.endswith("AddRange") or pn.endswith(".Add"):
        return f"{obj}.{pn}({pv});"
    return f"{obj}.{pn} = {pv};"


def adds_of(n):
    k = n.kind
    lines = []
    me = f"this.{n.name}"
    if k == "Fields":
        for c in n.children:
            col, row, span = c.cell
            lines.append(f"{me}.Controls.Add(this.{c.name}, {col}, {row});")
            if span > 1:
                lines.append(f"{me}.SetColumnSpan(this.{c.name}, {span});")
    elif k == "Flow":
        kids = n.children[::-1] if n.get("flow") == "RTL" else n.children
        lines += [f"{me}.Controls.Add(this.{c.name});" for c in kids]
    elif k == "Split":
        na = n.p["na"]
        lines += [f"{me}.Panel1.Controls.Add(this.{c.name});" for c in n.children[:na][::-1]]
        lines += [f"{me}.Panel2.Controls.Add(this.{c.name});" for c in n.children[na:][::-1]]
    elif k == "Tabs":
        lines += [f"{me}.Controls.Add(this.{c.name});" for c in n.children]
    elif k in ("Panel", "Group", "Page"):
        lines += [f"{me}.Controls.Add(this.{c.name});" for c in n.children[::-1]]
    return lines


# ---------------------------------------------------------------- designer
def finalize(spec):
    """size=(w, None): chiều cao = tổng các con Top/Bottom."""
    if spec.size[1] is None:
        spec.size = (spec.size[0], sum(hgt(c) for c in spec.root if c.get("dock") in ("Top", "Bottom")))


def emit_designer(spec):
    finalize(spec)
    SPEC_SIZE[0] = tuple(spec.size)
    m = Model(spec)
    ns = spec.ns or "FloodProject.Forms"
    isuc = spec.kind == "usercontrol"
    L = []
    w = L.append
    w(f"namespace {ns}")
    w("{")
    w(f"    partial class {spec.name}")
    w("    {")
    w("        /// <summary>")
    w("        /// Required designer variable.")
    w("        /// </summary>")
    w("        private System.ComponentModel.IContainer components = null;")
    w("")
    w("        /// <summary>")
    w("        /// Clean up any resources being used.")
    w("        /// </summary>")
    w("        protected override void Dispose(bool disposing)")
    w("        {")
    w("            if (disposing && (components != null))")
    w("            {")
    w("                components.Dispose();")
    w("            }")
    w("            base.Dispose(disposing);")
    w("        }")
    w("")
    w("        #region Windows Form Designer generated code")
    w("")
    w("        /// <summary>")
    w("        /// Required method for Designer support - do not modify")
    w("        /// the contents of this method with the code editor.")
    w("        /// </summary>")
    w("        private void InitializeComponent()")
    w("        {")
    if m.ctx:
        w("            this.components = new System.ComponentModel.Container();")
    if m.uses_ocx():
        w(f"            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof({spec.name}));")
    # chart locals
    for n in m.nodes:
        if n.kind == "Chart":
            w(f"            {DV}ChartArea {n.name}_area = new {DV}ChartArea();")
            w(f"            {DV}Legend {n.name}_legend = new {DV}Legend();")
            for i, _ in enumerate(n.get("series")):
                w(f"            {DV}Series {n.name}_s{i} = new {DV}Series();")
    # creation
    for n in m.nodes:
        w(f"            this.{n.name} = new {tname(n)}();")
        if n.kind == "Grid":
            for c in n.get("cols"):
                ct = {"text": "DataGridViewTextBoxColumn", "combo": "DataGridViewComboBoxColumn", "check": "DataGridViewCheckBoxColumn"}[c.kind]
                w(f"            this.{n.name}_{c.name} = new {WF}{ct}();")
        if n.kind == "ListV":
            for c in n.get("cols"):
                w(f"            this.{n.name}_{c.name} = new {WF}ColumnHeader();")
    for c in m.ctx:
        w(f"            this.{c.name} = new {TYPES['Ctx']}(this.components);")
    for it in m.items:
        w(f"            this.{it.name} = new {TYPES[it.kind]}();")
    # begin init
    for n in m.nodes:
        if n.kind in INIT:
            w(f"            (({'System.ComponentModel.ISupportInitialize'})(this.{n.name})).BeginInit();")
    # suspend
    for n in m.nodes:
        if n.kind == "Split":
            w(f"            this.{n.name}.Panel1.SuspendLayout();")
            w(f"            this.{n.name}.Panel2.SuspendLayout();")
        if n.kind in SUSP:
            w(f"            this.{n.name}.SuspendLayout();")
    for c in m.ctx:
        w(f"            this.{c.name}.SuspendLayout();")
    w("            this.SuspendLayout();")
    # property blocks
    for n in m.nodes:
        w("            // ")
        w(f"            // {n.name}")
        w("            // ")
        for pn, pv in node_props(n, m):
            w("            " + fmt_prop(f"this.{n.name}", pn, pv))
        if n.kind not in STRIPS and n.kind != "Page":
            sibs = spec.root if n.parent is None else n.parent.children
            w(f"            this.{n.name}.TabIndex = {sibs.index(n)};")
        for ln in adds_of(n):
            w("            " + ln)
        if n.kind == "Chart":
            w(f"            {n.name}_area.Name = \"ChartArea1\";")
            w(f"            this.{n.name}.ChartAreas.Add({n.name}_area);")
            w(f"            {n.name}_legend.Name = \"Legend1\";")
            w(f"            this.{n.name}.Legends.Add({n.name}_legend);")
            for i, sname in enumerate(n.get("series")):
                w(f"            {n.name}_s{i}.ChartArea = \"ChartArea1\";")
                w(f"            {n.name}_s{i}.ChartType = {DV}SeriesChartType.{n.get('ctype')};")
                w(f"            {n.name}_s{i}.Legend = \"Legend1\";")
                w(f"            {n.name}_s{i}.Name = {cs(sname)};")
                w(f"            this.{n.name}.Series.Add({n.name}_s{i});")
        if n.get("ctx"):
            w(f"            this.{n.name}.ContextMenuStrip = this.{n.get('ctx')};")
        if n.kind == "Grid":
            for c in n.get("cols"):
                cn = f"{n.name}_{c.name}"
                w("            // ")
                w(f"            // {cn}")
                w("            // ")
                w(f"            this.{cn}.HeaderText = {cs(c.header)};")
                w(f"            this.{cn}.Name = {cs(cn)};")
                if c.ro and not n.get("ro"):
                    w(f"            this.{cn}.ReadOnly = true;")
                w(f"            this.{cn}.FillWeight = {float(c.w)}F;")
                if c.kind == "combo" and c.items:
                    items_txt = (",\n" + " " * 12).join(cs(i) for i in c.items)
                    w(f"            this.{cn}.Items.AddRange(new object[] {{\n" + " " * 12 + items_txt + "});")
        if n.kind == "ListV":
            for c in n.get("cols"):
                cn = f"{n.name}_{c.name}"
                w("            // ")
                w(f"            // {cn}")
                w("            // ")
                w(f"            this.{cn}.Text = {cs(c.header)};")
                w(f"            this.{cn}.Width = {int(c.w)};")
                if c.fmt == "right":
                    w(f"            this.{cn}.TextAlign = {WF}HorizontalAlignment.Right;")
    for c in m.ctx:
        w("            // ")
        w(f"            // {c.name}")
        w("            // ")
        for pn, pv in node_props(c, m):
            w("            " + fmt_prop(f"this.{c.name}", pn, pv))
    for it in m.items:
        w("            // ")
        w(f"            // {it.name}")
        w("            // ")
        for pn, pv in item_props(it):
            w("            " + fmt_prop(f"this.{it.name}", pn, pv))
    # form block
    w("            // ")
    w(f"            // {spec.name}")
    w("            // ")
    w(f"            this.AutoScaleDimensions = new {DR}SizeF(7F, 15F);")
    w(f"            this.AutoScaleMode = {WF}AutoScaleMode.Font;")
    if not isuc:
        w(f"            this.ClientSize = {sz(spec.size[0], spec.size[1])};")
    else:
        w(f"            this.Size = {sz(spec.size[0], spec.size[1])};")
    for n in spec.root[::-1]:
        w(f"            this.Controls.Add(this.{n.name});")
    w(f'            this.Font = new {DR}Font("Segoe UI", 9F);')
    if not isuc:
        if spec.accept:
            w(f"            this.AcceptButton = this.{spec.accept};")
        if spec.cancel:
            w(f"            this.CancelButton = this.{spec.cancel};")
        kind = spec.kind
        if kind == "dialog":
            w(f"            this.FormBorderStyle = {WF}FormBorderStyle.FixedDialog;")
            w("            this.MaximizeBox = false;")
            w("            this.MinimizeBox = false;")
            w("            this.ShowInTaskbar = false;")
            w(f"            this.StartPosition = {WF}FormStartPosition.CenterParent;")
        elif kind == "tool":
            w(f"            this.FormBorderStyle = {WF}FormBorderStyle.SizableToolWindow;")
            w("            this.ShowInTaskbar = false;")
            w(f"            this.StartPosition = {WF}FormStartPosition.CenterParent;")
        elif kind == "window":
            w("            this.MinimizeBox = false;")
            w("            this.ShowInTaskbar = false;")
            w(f"            this.StartPosition = {WF}FormStartPosition.CenterParent;")
        elif kind == "main":
            w(f"            this.StartPosition = {WF}FormStartPosition.CenterScreen;")
        if spec.border:
            w(f"            this.FormBorderStyle = {WF}FormBorderStyle.{spec.border};")
        if spec.main_menu:
            w(f"            this.MainMenuStrip = this.{spec.main_menu};")
        w(f"            this.Name = {cs(spec.name)};")
        w(f"            this.Text = {cs(spec.text)};")
    else:
        w(f"            this.Name = {cs(spec.name)};")
    # resume
    for n in m.nodes:
        if n.kind == "Split":
            w(f"            this.{n.name}.Panel1.ResumeLayout(false);")
            w(f"            this.{n.name}.Panel2.ResumeLayout(false);")
        if n.kind in INIT:
            w(f"            (({'System.ComponentModel.ISupportInitialize'})(this.{n.name})).EndInit();")
        if n.kind in SUSP:
            w(f"            this.{n.name}.ResumeLayout(false);")
            if n.kind in PERF:
                w(f"            this.{n.name}.PerformLayout();")
    for c in m.ctx:
        w(f"            this.{c.name}.ResumeLayout(false);")
    w("            this.ResumeLayout(false);")
    w("            this.PerformLayout();")
    w("")
    w("        }")
    w("")
    w("        #endregion")
    w("")
    for n in m.nodes:
        w(f"        private {tname(n)} {n.name};")
        if n.kind == "Grid":
            for c in n.get("cols"):
                ct = {"text": "DataGridViewTextBoxColumn", "combo": "DataGridViewComboBoxColumn", "check": "DataGridViewCheckBoxColumn"}[c.kind]
                w(f"        private {WF}{ct} {n.name}_{c.name};")
        if n.kind == "ListV":
            for c in n.get("cols"):
                w(f"        private {WF}ColumnHeader {n.name}_{c.name};")
    for c in m.ctx:
        w(f"        private {TYPES['Ctx']} {c.name};")
    for it in m.items:
        w(f"        private {TYPES[it.kind]} {it.name};")
    w("    }")
    w("}")
    return "\r\n".join(L) + "\r\n"


# ---------------------------------------------------------------- code-behind
def emit_code(spec):
    ns = spec.ns or "FloodProject.Forms"
    base = "UserControl" if spec.kind == "usercontrol" else "Form"
    return f"""using System;
using System.Drawing;
using System.Windows.Forms;

namespace {ns}
{{
    public partial class {spec.name} : {base}
    {{
        public {spec.name}()
        {{
            InitializeComponent();
            DemoInit();
        }}

        // Dữ liệu mẫu và điều hướng minh họa nằm ở {spec.name}.Demo.cs (xóa tệp đó khi cài đặt chức năng thật).
        partial void DemoInit();
    }}
}}
""".replace("\n", "\r\n")


# ---------------------------------------------------------------- demo
def _tree_lines(var_parent, nodes, uid):
    out = []
    for text, kids in nodes:
        uid[0] += 1
        v = f"nd{uid[0]}"
        out.append(f"var {v} = {var_parent}.Add({cs(text)});")
        if kids:
            out += _tree_lines(f"{v}.Nodes", kids, uid)
    return out


def nav_stmt(v, owner="this"):
    kind, _, arg = v.partition(":")
    if kind == "dlg":
        return f"FormHub.ShowDialogOf<{arg}>({owner})"
    if kind == "tool":
        return f"FormHub.ShowTool<{arg}>({owner})"
    if kind == "win":
        return f"FormHub.ShowWindow<{arg}>({owner})"
    if kind == "code":
        return arg
    raise ValueError(v)


def emit_demo(spec):
    m = Model(spec)
    ns = spec.ns or "FloodProject.Forms"
    body = []
    by_name = {n.name: n for n in m.nodes}
    for name, data in spec.sample.items():
        n = by_name.get(name)
        if n is None:
            raise ValueError(f"{spec.name}: sample cho control không tồn tại: {name}")
        if n.kind == "Grid":
            for r in data:
                body.append(f"this.{name}.Rows.Add(new object[] {{ " + ", ".join(lit(x) for x in r) + " });")
        elif n.kind == "ListV":
            for r in data:
                chk = False
                if isinstance(r, tuple):
                    r, chk = r
                body.append(f"this.{name}.Items.Add(new {WF}ListViewItem(new string[] {{ " + ", ".join(cs(str(x)) for x in r) + " })" + (" { Checked = true }" if chk else "") + ");")
        elif n.kind == "Tree":
            body += _tree_lines(f"this.{name}.Nodes", data, [0])
            body.append(f"this.{name}.ExpandAll();")
        elif n.kind == "CheckList":
            for i in data:
                body.append(f"this.{name}.SetItemChecked({i}, true);")
        elif n.kind == "Chart":
            for si, (cat, val) in [(si, p) for si, pts in enumerate(data) for p in pts]:
                body.append(f"this.{name}.Series[{si}].Points.AddXY({cs(cat)}, {lit(val)});")
        else:
            raise ValueError(f"{spec.name}: sample không hỗ trợ {n.kind}")
    names = {n.name for n in m.nodes} | {i.name for i in m.items}
    for name, v in spec.nav.items():
        if name not in names:
            raise ValueError(f"{spec.name}: nav tới control không tồn tại: {name}")
        body.append(f"this.{name}.Click += (s, e) => {nav_stmt(v, 'this.FindForm()' if spec.kind == 'usercontrol' else 'this')};")
    for it in m.items:
        if it.get("icon"):
            body.append(f"this.{it.name}.Image = AppIcons.Get({cs(it.get('icon'))});")
    body += spec.init
    inner = "\r\n".join("            " + ln for ln in body) if body else ""
    members = ("\r\n" + spec.members.rstrip() + "\r\n") if spec.members else ""
    return f"""using System;
using System.Drawing;
using System.Windows.Forms;
using FloodProject.Forms;

namespace {ns}
{{
    // Dữ liệu mẫu + điều hướng giữa các form: CHỈ để minh họa giao diện. Xóa tệp này khi cài đặt chức năng thật.
    partial class {spec.name}
    {{
        partial void DemoInit()
        {{
{inner}
        }}
{members}    }}
}}
""".replace("\r\n", "\n").replace("\n", "\r\n")
