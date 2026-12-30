import io, os, urllib.request
from PIL import Image

TMP = r"C:\Users\elex\Desktop\pocketlagoon\_restyle_tmp"
U = {
    "row0n": "https://aka.doubaocdn.com/s/q0Q9OGaVx9",
    "row1n": "https://aka.doubaocdn.com/s/YyWN4ys6K8",
    "row2n": "https://aka.doubaocdn.com/s/ZLyNXfj2zh",
}
for k, v in U.items():
    req = urllib.request.Request(v, headers={"User-Agent": "Mozilla/5.0"})
    d = urllib.request.urlopen(req, timeout=60).read()
    p = os.path.join(TMP, k + ".png")
    open(p, "wb").write(d)
    print(p, Image.open(io.BytesIO(d)).size)
