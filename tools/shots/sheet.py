"""Ghép nhiều ảnh chụp thành một tờ để duyệt nhanh: python tools/shots/sheet.py out.png cols name1 name2 ..."""
import sys
from pathlib import Path
from PIL import Image, ImageDraw

root = Path(__file__).resolve().parents[2] / "docs" / "screenshots"
out, cols, names = Path(sys.argv[1]), int(sys.argv[2]), sys.argv[3:]
cell_w = 900 // 1 if cols == 1 else 1800 // cols
imgs = []
for n in names:
    im = Image.open(root / f"{n}.png").convert("RGB")
    s = cell_w / im.width
    im = im.resize((cell_w, int(im.height * s)), Image.LANCZOS)
    imgs.append((n, im))
rows = [imgs[i:i + cols] for i in range(0, len(imgs), cols)]
H = sum(max(i.height for _, i in r) + 22 for r in rows)
sheet = Image.new("RGB", (cell_w * cols, H), "white")
y = 0
d = ImageDraw.Draw(sheet)
for r in rows:
    for c, (n, im) in enumerate(r):
        d.text((c * cell_w + 4, y + 4), n, fill="red")
        sheet.paste(im, (c * cell_w, y + 20))
    y += max(i.height for _, i in r) + 22
sheet.save(out)
print(out, sheet.size)
