import io, os, urllib.request
from PIL import Image

OUT = r"C:\Users\elex\Desktop\pocketlagoon"
TMP = os.path.join(OUT, "_restyle_tmp")
os.makedirs(TMP, exist_ok=True)

URL = "https://aka.doubaocdn.com/s/rIrKejrKWq"
req = urllib.request.Request(URL, headers={"User-Agent": "Mozilla/5.0"})
img = Image.open(io.BytesIO(urllib.request.urlopen(req, timeout=60).read())).convert("RGB")
print("base", img.size)

# 逻辑坐标 1900x1254
sx, sy = img.width / 1900, img.height / 1254
bands = {
    "row0": (0, 90, 1900, 400),
    "row1": (140, 470, 1760, 796),
    "row2": (140, 858, 1760, 1184),
}
for name, (x0, y0, x1, y1) in bands.items():
    box = (int(x0 * sx), int(y0 * sy), int(x1 * sx), int(y1 * sy))
    c = img.crop(box)
    p = os.path.join(TMP, name + ".png")
    c.save(p)
    print(p, c.size)
