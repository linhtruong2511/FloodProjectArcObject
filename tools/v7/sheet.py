import sys, glob, os
from PIL import Image, ImageDraw, ImageFont
src, out, cols, tw = sys.argv[1], sys.argv[2], int(sys.argv[3]), int(sys.argv[4])
files = sorted(glob.glob(os.path.join(src, '*.png')))
if len(sys.argv) > 5:
    a, b = map(int, sys.argv[5].split(':')); files = files[a:b]
font = ImageFont.truetype("C:/Windows/Fonts/arial.ttf", 13)
thumbs = []
for f in files:
    im = Image.open(f).convert('RGB'); r = tw / im.width
    im = im.resize((tw, max(1, int(im.height * r))), Image.LANCZOS)
    thumbs.append((os.path.basename(f)[:-4], im))
rows = [thumbs[i:i+cols] for i in range(0, len(thumbs), cols)]
H = sum(max(t[1].height for t in r) + 20 for r in rows) + 10
sheet = Image.new('RGB', (cols * (tw + 10) + 10, H), 'white'); d = ImageDraw.Draw(sheet)
y = 5
for r in rows:
    x = 5
    for name, im in r:
        d.text((x, y), name, fill='black', font=font); sheet.paste(im, (x, y + 18))
        d.rectangle((x - 1, y + 17, x + im.width, y + 18 + im.height), outline='#999')
        x += tw + 10
    y += max(t[1].height for t in r) + 20
sheet.save(out); print(out, sheet.size, len(files))
