"""Sinh toàn bộ form: python tools/uigen/build.py [--list] [--strict]

Với mỗi FormSpec ghi:
  FloodProject/Forms/<group>/<Name>.Designer.cs   (luôn ghi đè)
  FloodProject/Forms/<group>/<Name>.Demo.cs       (luôn ghi đè)
  FloodProject/Forms/<group>/<Name>.cs            (chỉ tạo nếu chưa có – của người dùng)
rồi vá khối UIGEN trong FloodProject.csproj.
"""
import json
import sys
from pathlib import Path

HERE = Path(__file__).resolve().parent
sys.path.insert(0, str(HERE))
sys.stdout.reconfigure(encoding="utf-8")

import emit  # noqa: E402
from check_coverage import load_specs, check  # noqa: E402

ROOT = HERE.parents[1]
PROJ = ROOT / "FloodProject"
CSPROJ = PROJ / "FloodProject.csproj"
BEGIN, END = "<!-- UIGEN:BEGIN -->", "<!-- UIGEN:END -->"
CRLF, LF = chr(13) + chr(10), chr(10)


def write(path, text, bom=True):
    path.parent.mkdir(parents=True, exist_ok=True)
    with open(path, "w", encoding="utf-8-sig" if bom else "utf-8", newline="") as f:
        f.write(text)


def out_dir(spec):
    return PROJ if spec.kind == "main" else PROJ / "Forms" / spec.group


ICON_SRC = ROOT / "Icons" / "Icons"
ICON_DST = PROJ / "Resources" / "Icons"


def used_icons(specs):
    names = set()
    for s in specs:
        for it in emit.Model(s).items:
            if it.get("icon"):
                names.add(it.get("icon"))
    return sorted(names)


def copy_icons(names):
    ICON_DST.mkdir(parents=True, exist_ok=True)
    missing = []
    for n in names:
        src = ICON_SRC / f"{n}32.png"
        if not src.exists():
            missing.append(n)
            continue
        (ICON_DST / f"{n}.png").write_bytes(src.read_bytes())
    if missing:
        raise SystemExit(f"Thiếu icon 32 px trong thư mục Icons: {missing}")


def compile_items(specs):
    lines = []
    for n in used_icons(specs):
        lines.append(f'    <EmbeddedResource Include="Resources\\Icons\\{n}.png">\n      <LogicalName>FloodProject.Icons.{n}.png</LogicalName>\n    </EmbeddedResource>')
    for s in specs:
        rel = out_dir(s).relative_to(PROJ)
        base = (str(rel) + "\\" if str(rel) != "." else "") + s.name
        sub = "UserControl" if s.kind == "usercontrol" else "Form"
        lines.append(f'    <Compile Include="{base}.cs">\n      <SubType>{sub}</SubType>\n    </Compile>')
        lines.append(f'    <Compile Include="{base}.Designer.cs">\n      <DependentUpon>{s.name}.cs</DependentUpon>\n    </Compile>')
        lines.append(f'    <Compile Include="{base}.Demo.cs">\n      <DependentUpon>{s.name}.cs</DependentUpon>\n    </Compile>')
    return "\n".join(lines)


def patch_csproj(specs):
    text = CSPROJ.read_text(encoding="utf-8-sig")
    block = f"{BEGIN}\n{compile_items(specs)}\n    {END}"
    if BEGIN in text:
        a, b = text.index(BEGIN), text.index(END) + len(END)
        text = text[:a] + block + text[b:]
    else:
        anchor = '  <ItemGroup>\n    <None Include="App.config" />'
        if anchor not in text.replace("\r\n", "\n"):
            raise SystemExit("Không tìm thấy mốc để chèn khối UIGEN trong csproj")
        t = text.replace("\r\n", "\n")
        t = t.replace(anchor, f"  <ItemGroup>\n    {block}\n  </ItemGroup>\n" + anchor, 1)
        text = t.replace("\n", "\r\n")
    if "System.Windows.Forms.DataVisualization" not in text:
        text = text.replace('<Reference Include="System.Windows.Forms" />',
                            '<Reference Include="System.Windows.Forms" />\r\n    <Reference Include="System.Windows.Forms.DataVisualization" />', 1)
    text = text.replace(CRLF, LF).replace(LF, CRLF)
    with open(CSPROJ, "w", encoding="utf-8-sig", newline="") as f:
        f.write(text)


import re  # noqa: E402


def prune_nav(specs):
    """Bỏ điều hướng tới form chưa có. Giá trị nav là chuỗi hoặc (chuỗi, [tên form cần có])."""
    names = {s.name for s in specs}
    dropped = []
    for s in specs:
        keep = {}
        for ctl, v in s.nav.items():
            reqs = []
            if isinstance(v, tuple):
                v, reqs = v
            m = re.match(r"^(?:dlg|tool|win):(\w+)$", v)
            if m:
                reqs = list(reqs) + [m.group(1)]
            missing = [r for r in reqs if r not in names]
            if missing:
                dropped.append(f"{s.name}.{ctl} -> {','.join(missing)}")
            else:
                keep[ctl] = v
        s.nav = keep
    return dropped


def main(argv):
    specs = load_specs()
    names = [s.name for s in specs]
    dup = {n for n in names if names.count(n) > 1}
    if dup:
        raise SystemExit(f"Trùng tên form: {sorted(dup)}")
    if "--list" in argv:
        out = []
        for s in specs:
            ns = s.ns or "FloodProject.Forms"
            if s.kind == "usercontrol":
                continue
            out.append({"name": s.name, "type": f"{ns}.{s.name}", "kind": s.kind, "group": s.group,
                        "variants": [{"suffix": a, "expr": b} for a, b in s.variants]})
        print(json.dumps(out, ensure_ascii=False))
        return 0
    dropped = prune_nav(specs)
    copy_icons(used_icons(specs))
    for s in specs:
        d = out_dir(s)
        write(d / f"{s.name}.Designer.cs", emit.emit_designer(s))
        write(d / f"{s.name}.Demo.cs", emit.emit_demo(s))
        code = d / f"{s.name}.cs"
        if s.kind != "main" and not code.exists():
            write(code, emit.emit_code(s))
    patch_csproj(specs)
    print(f"Đã sinh {len(specs)} form.")
    if dropped:
        print(f"Bỏ qua {len(dropped)} điều hướng tới form chưa có: " + "; ".join(dropped[:6]) + (" ..." if len(dropped) > 6 else ""))
        if "--strict" in argv:
            return 1
    _, _, miss_u, miss_f, unknown = check(specs)
    if miss_u or miss_f or unknown:
        print(f"Chưa phủ: {len(miss_u)} use case, {len(miss_f)} chức năng" + (f"; covers lạ: {unknown}" if unknown else ""))
        if "--strict" in argv:
            return 1
    else:
        print("Phủ đủ toàn bộ use case và chức năng.")
    return 0


if __name__ == "__main__":
    sys.exit(main(sys.argv[1:]))
