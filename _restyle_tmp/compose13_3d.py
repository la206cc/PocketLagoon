import io, os, urllib.request
import numpy as np
from scipy import ndimage
from PIL import Image, ImageDraw, ImageFont

TMP = r"C:\Users\elex\Desktop\pocketlagoon\_restyle_tmp"
OUT = r"C:\Users\elex\Desktop\pocketlagoon"
CW, IH, NH, HEAD, COLS = 380, 310, 78, 90, 5
F_NAME = ImageFont.truetype(r"C:\Windows\Fonts\msyhbd.ttc", 34)
F_HEAD = ImageFont.truetype(r"C:\Windows\Fonts\msyh.ttc", 26)
NAME_COL, HEAD_COL = (47, 62, 92), (138, 151, 168)

NEW = {
    "row0s": "https://aka.doubaocdn.com/s/QOavQOZbDN",
    "row1s": "https://aka.doubaocdn.com/s/OgGeDeW6NU",
    "row2s": "https://aka.doubaocdn.com/s/b4Zqc5bnEr",
}
ROWS = [
    ("row0s", ["大大", "双双", "沙漏", "水袖", "薄纱"]),
    ("row1s", ["掌掌", "偏偏", "壳壳", "坨坨"]),
    ("row2s", ["角角", "锤锤", "摆摆", "桨桨"]),
]

for k, u in NEW.items():
    req = urllib.request.Request(u, headers={"User-Agent": "Mozilla/5.0"})
    open(os.path.join(TMP, k + ".png"), "wb").write(urllib.request.urlopen(req, timeout=60).read())


def clean(im):
    a = np.asarray(im).astype(np.int16)
    b = a.mean(axis=2)
    s = a.max(axis=2) - a.min(axis=2)
    a[(b >= 243) & (s <= 14)] = 255
    return Image.fromarray(a.astype("uint8"))


def content(im):
    im = clean(im)
    m = (np.asarray(im).min(axis=2) < 232)
    lab, n = ndimage.label(m, structure=np.ones((3, 3)))
    if n == 0:
        return im
    sizes = np.asarray(ndimage.sum(m, lab, range(1, n + 1)))
    keep = np.isin(lab, np.where(sizes >= sizes.max() * 0.08)[0] + 1)
    ys, xs = np.where(keep)
    p = 4
    return im.crop((max(0, xs.min() - p), max(0, ys.min() - p),
                    min(im.width, xs.max() + 1 + p), min(im.height, ys.max() + 1 + p)))


rows = []
for fname, names in ROWS:
    img = Image.open(os.path.join(TMP, fname + ".png")).convert("RGB")
    W, k = img.width, len(names)
    rows.append([(nm, content(img.crop((int(i * W / k), 0, int((i + 1) * W / k), img.height))))
                 for i, nm in enumerate(names)])

canvas = Image.new("RGB", (CW * COLS, HEAD + (IH + NH) * 3), "white")
d = ImageDraw.Draw(canvas)
d.text((28, 26), "泡泡小缸 · 小鱼图鉴（立体版）", font=F_HEAD, fill=HEAD_COL)

for r, row in enumerate(rows):
    off = (COLS - len(row)) * CW // 2
    for c, (name, im) in enumerate(row):
        x, y = off + c * CW, HEAD + r * (IH + NH)
        s = min((CW - 26) / im.width, (IH - 14) / im.height)
        f = im.resize((max(1, int(im.width * s)), max(1, int(im.height * s))), Image.LANCZOS)
        canvas.paste(f, (x + (CW - f.width) // 2, y + (IH - f.height) // 2))
        tw = d.textlength(name, font=F_NAME)
        d.text((x + (CW - tw) / 2, y + IH + 22), name, font=F_NAME, fill=NAME_COL)

p = os.path.join(OUT, "小鱼图鉴13_立体版.png")
canvas.save(p)
print(p, canvas.size)
