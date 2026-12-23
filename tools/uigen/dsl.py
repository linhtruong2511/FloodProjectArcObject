"""DSL mô tả form WinForms. Mỗi form là một FormSpec; cây control gồm các nút N.

Quy ước bố cục (để Designer mở được và không cần tọa độ tay):
  * con của Form/Panel/Group/Page/Split luôn có `dock`; liệt kê theo thứ tự NGOÀI -> TRONG
    (Top/Bottom/Left/Right trước, Fill cuối cùng);
  * Fields = TableLayoutPanel nhãn/ô nhập, hàng cao cố định;
  * Flow = FlowLayoutPanel (nhóm nút/ô nhỏ trong một ô).
"""

DEF_H = {
    "Label": 20, "Text": 23, "Combo": 23, "Num": 23, "Check": 22, "Radio": 22,
    "Btn": 28, "Progress": 20, "Track": 45, "Flow": 27, "Link": 20, "Date": 23,
}
LABEL_KINDS = {"Label", "Check", "Radio", "Btn", "Link"}


class N:
    def __init__(self, kind, name, **p):
        self.kind = kind
        self.name = name
        self.children = list(p.pop("children", None) or [])
        self.p = p

    def get(self, k, d=None):
        return self.p.get(k, d)

    def __repr__(self):
        return f"<{self.kind} {self.name}>"


class Col:
    def __init__(self, name, header, kind="text", w=100, ro=False, items=(), fmt=None, note=""):
        self.name, self.header, self.kind = name, header, kind
        self.w, self.ro, self.items, self.fmt, self.note = w, ro, list(items), fmt, note


class FormSpec:
    def __init__(self, name, text, size, root, covers, purpose="", group="Misc", kind="dialog",
                 messages=(), nav=None, sample=None, init=(), members="", accept=None, cancel=None,
                 components=(), notes="", variants=(), added=False, ns=None, main_menu=None,
                 border=None, topmost=False, inputs=()):
        self.name, self.text, self.size, self.root = name, text, size, list(root)
        self.covers = list(covers)
        self.purpose = purpose
        self.group = group
        self.kind = kind            # dialog | tool | window | main | usercontrol
        self.messages = list(messages)  # [(vị trí, nội dung)]
        self.nav = nav or {}        # tên control/mục menu -> "dlg:FrmX" | "tool:FrmX" | "code:..."
        self.sample = sample or {}  # tên control -> dữ liệu mẫu
        self.init = list(init)      # dòng C# thêm vào DemoInit
        self.members = members      # thành viên C# thêm vào file Demo
        self.accept, self.cancel = accept, cancel
        self.components = list(components)  # ContextMenuStrip ...
        self.notes = notes
        self.variants = list(variants)  # [(hậu tố ảnh, biểu thức C# tạo form)] cho chụp ảnh
        self.added = added          # True = bổ sung ngoài SRS
        self.ns = ns
        self.main_menu = main_menu
        self.border = border
        self.topmost = topmost
        self.inputs = [list(i) for i in inputs]  # đầu vào dạng ô lưới: [trường, control, tên, bắt buộc, điều kiện/ví dụ]


# ---------- container ----------
def Panel(name, children, dock="Top", h=None, w=None, pad=None, border=False, back=None, **k):
    return N("Panel", name, children=children, dock=dock, h=h, w=w, pad=pad, border=border, back=back, **k)


def Group(name, text, children, dock="Top", h=None, w=None, **k):
    return N("Group", name, text=text, children=children, dock=dock, h=h, w=w, **k)


def Row(label, ctrl, label2=None, ctrl2=None, req=False, note="", h=None, field=None):
    return dict(label=label, ctrl=ctrl, label2=label2, ctrl2=ctrl2, req=req, note=note, h=h, field=field)


def Fields(name, rows, cols=2, lw=130, lw2=90, dock="Top", pad=(10, 8, 10, 8), **k):
    return N("Fields", name, rows=rows, cols=cols, lw=lw, lw2=lw2, dock=dock, pad=pad, **k)


def Flow(name, children, dock=None, flow="LTR", h=None, w=None, pad=None, wrap=False, **k):
    return N("Flow", name, children=children, dock=dock, flow=flow, h=h, w=w, pad=pad, wrap=wrap, **k)


def Page(name, title, children):
    return N("Page", name, text=title, children=children)


def Tabs(name, pages, dock="Fill", h=None, w=None, **k):
    return N("Tabs", name, children=pages, dock=dock, h=h, w=w, **k)


def Split(name, a, b, orient="V", dist=250, dock="Fill", fixed=None, **k):
    n = N("Split", name, children=list(a) + list(b), orient=orient, dist=dist, dock=dock, fixed=fixed, **k)
    n.p["na"] = len(a)
    return n


def Buttons(name, right=(), left=(), h=46):
    kids = []
    if left:
        kids.append(Flow(name + "L", list(left), dock="Left", flow="LTR",
                         w=sum(b.get("w", 88) + 6 for b in left) + 12, pad=(8, 8, 0, 0)))
    kids.append(Flow(name + "R", list(right), dock="Fill", flow="RTL", pad=(0, 8, 8, 0)))
    return Panel(name, kids, dock="Bottom", h=h)


# ---------- leaf ----------
def Label(name, text, **k):
    return N("Label", name, text=text, **k)


def Hint(name, text, **k):
    k.setdefault("color", "#666666")
    return N("Label", name, text=text, **k)


def Text(name, text="", multiline=False, readonly=False, h=None, w=None, scroll=False, **k):
    return N("Text", name, text=text, multiline=multiline, readonly=readonly, h=h, w=w, scroll=scroll, **k)


def Combo(name, items=(), sel=0, edit=False, w=None, **k):
    return N("Combo", name, items=list(items), sel=sel, edit=edit, w=w, **k)


def Num(name, value=0, lo=0, hi=1000000, dec=0, inc=None, w=110, **k):
    return N("Num", name, value=value, lo=lo, hi=hi, dec=dec, inc=inc, w=w, **k)


def Check(name, text, checked=False, **k):
    return N("Check", name, text=text, checked=checked, **k)


def Radio(name, text, checked=False, **k):
    return N("Radio", name, text=text, checked=checked, **k)


def Btn(name, text, w=88, h=28, note="", result=None, enabled=True, **k):
    return N("Btn", name, text=text, w=w, h=h, note=note, result=result, enabled=enabled, **k)


def Grid(name, cols, dock="Fill", h=None, w=None, ro=True, rowsel=True, note="", **k):
    return N("Grid", name, cols=cols, dock=dock, h=h, w=w, ro=ro, rowsel=rowsel, note=note, **k)


def ListV(name, cols, dock="Fill", h=None, w=None, checks=False, note="", **k):
    return N("ListV", name, cols=cols, dock=dock, h=h, w=w, checks=checks, note=note, **k)


def Tree(name, dock="Fill", h=None, w=None, checks=False, **k):
    return N("Tree", name, dock=dock, h=h, w=w, checks=checks, **k)


def ListBox(name, items=(), dock="Fill", h=None, w=None, **k):
    return N("ListBox", name, items=list(items), dock=dock, h=h, w=w, **k)


def CheckList(name, items=(), dock="Fill", h=None, w=None, **k):
    return N("CheckList", name, items=list(items), dock=dock, h=h, w=w, **k)


def Progress(name, value=0, dock=None, **k):
    return N("Progress", name, value=value, dock=dock, **k)


def Track(name, lo=0, hi=100, value=0, dock=None, **k):
    return N("Track", name, lo=lo, hi=hi, value=value, dock=dock, **k)


def Rich(name, text="", dock="Fill", h=None, w=None, **k):
    return N("Rich", name, text=text, dock=dock, h=h, w=w, **k)


def Link(name, text, **k):
    return N("Link", name, text=text, **k)


def Picture(name, caption, dock="Fill", h=None, w=None, **k):
    lbl = Label(name + "Lbl", caption, dock="Fill", align="MiddleCenter", color="#7a7a7a", autosize=False)
    return Panel(name, [lbl], dock=dock, h=h, w=w, border=True, back="#F5F5F0", **k)


def Chart(name, series, dock="Fill", h=None, w=None, kind="Column", **k):
    return N("Chart", name, series=list(series), dock=dock, h=h, w=w, ctype=kind, **k)


def Uc(name, typ, dock="Fill", h=None, w=None, **k):
    return N("Uc", name, type=typ, dock=dock, h=h, w=w, **k)


def Ax(name, kind, dock="Fill", ocx=False, h=None, w=None, **k):
    return N({"map": "AxMap", "toc": "AxToc", "layout": "AxLayout"}[kind], name, dock=dock, ocx=ocx, h=h, w=w, **k)


# ---------- strip ----------
def Menu(name, items, dock="Top"):
    return N("Menu", name, items=items, dock=dock)


def Tool(name, items, dock="Top", **k):
    return N("Tool", name, items=items, dock=dock, **k)


def Status(name, items, dock="Bottom"):
    return N("Status", name, items=items, dock=dock)


def M(name, text, children=(), key=None, check=False, checked=False, enabled=True, note=""):
    return N("M", name, text=text, items=list(children), key=key, check=check, checked=checked,
             enabled=enabled, note=note)


def TB(name, text, tip=None, check=False, note="", icon=None):
    return N("TB", name, text=text, tip=tip or text, check=check, note=note, icon=icon)


def TDrop(name, text, children=(), tip=None, icon=None):
    return N("TDrop", name, text=text, items=list(children), tip=tip or text, icon=icon)


def TCombo(name, items=(), w=120, sel=0):
    return N("TCombo", name, items=list(items), w=w, sel=sel)


def TLabel(name, text):
    return N("TLabel", name, text=text)


def TText(name, text="", w=80):
    return N("TText", name, text=text, w=w)


def SL(name, text, w=None, spring=False, border=False):
    return N("SL", name, text=text, w=w, spring=spring, border=border)


def SDrop(name, text, children=(), w=None):
    return N("SDrop", name, text=text, items=list(children), w=w)


def SText(name, text="", w=80):
    return N("SText", name, text=text, w=w)


SEP = "-"


def Ctx(name, items):
    return N("Ctx", name, items=items)
