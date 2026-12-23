"""Kiểm tra BaoCao_ThietKeGiaoDien.md: ảnh tồn tại, bảng đều cột, đủ mục cho mọi form / use case."""
import os
import re
import sys
from pathlib import Path

HERE = Path(__file__).resolve().parent
sys.path.insert(0, str(HERE))
sys.stdout.reconfigure(encoding="utf-8")
from check_coverage import load_specs  # noqa: E402
import srs  # noqa: E402

ROOT = HERE.parents[1]
text = (ROOT / "BaoCao_ThietKeGiaoDien.md").read_text(encoding="utf-8")
errors = []

imgs = re.findall(r'src="(docs/screenshots/[^"]+)"', text)
for i in set(imgs):
    if not (ROOT / i).exists():
        errors.append(f"thiếu ảnh {i}")
used = {os.path.basename(i) for i in imgs}
for f in os.listdir(ROOT / "docs" / "screenshots"):
    if f not in used:
        errors.append(f"ảnh không được dùng trong báo cáo: {f}")

pipe = re.compile(r"(?<!\\)\|")
lines = text.split("\n")
i = 0
while i < len(lines):
    if lines[i].startswith("|"):
        j = i
        while j < len(lines) and lines[j].startswith("|"):
            j += 1
        n0 = len(pipe.findall(lines[i]))
        for k in range(i, j):
            if len(pipe.findall(lines[k])) != n0:
                errors.append(f"dòng {k + 1}: số cột lệch ({lines[k][:60]})")
        i = j
    else:
        i += 1

heads = set(re.findall(r"^#### (\w+)", text, re.M))
specs = load_specs()
for s in specs:
    if s.name != "FrmMain" and s.name not in heads:
        errors.append(f"form {s.name} chưa có mục riêng")
if "## 3.4.2. Cửa sổ chính (FrmMain)" not in text:
    errors.append("thiếu mục FrmMain")
ucs = set(re.findall(r"^## 3\.4\.\d+\. (UC\d\d) ", text, re.M))
exp_ucs = set(srs.uc_table())
if ucs != exp_ucs:
    errors.append(f"UC thiếu mục: {sorted(exp_ucs - ucs)}")
units, functions, _, _ = srs.expected()
for u in units:
    if not re.search(rf"^\| {re.escape(u)} \|", text, re.M):
        errors.append(f"ma trận thiếu {u}")
for f in functions:
    if not re.search(rf"^\| {re.escape(f)} \|", text, re.M):
        errors.append(f"bảng đối chiếu thiếu {f}")
if "(Chưa có ảnh" in text:
    errors.append("có ảnh chưa chụp")

print(f"ảnh tham chiếu: {len(imgs)} ({len(set(imgs))} duy nhất); form có mục riêng: {len(heads)}; UC có mục: {len(ucs)}")
if errors:
    print("LỖI:")
    for e in errors:
        print(" -", e)
    sys.exit(1)
print("OK: báo cáo hợp lệ.")
