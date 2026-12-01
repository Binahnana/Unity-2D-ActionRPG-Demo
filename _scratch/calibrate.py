import json, os, numpy as np
from PIL import Image

SRC = r"D:\unity\项目\Demo\Assets\Pixel Fantasy Caves\Sliced\mainlev_build.png"
im = Image.open(SRC).convert("RGBA")
arr = np.asarray(im)
data = json.load(open(r"D:\unity\项目\Demo\_scratch\mainlev_components.json"))
byid = {c["id"]: c for c in data["bigs"] + data["tiles"]}

KNOWN = {5: "木平台", 41: "木箱", 43: "X支架", 62: "短栅栏", 92: "水晶簇",
         129: "砖墙", 93: "石柱", 27: "冰锥?", 73: "灰色尖?", 2: "暗块?",
         84: "暗块?", 49: "冰挂?", 158: "碎石?"}

def hsv(px):
    r, g, b = px[:, 0] / 255.0, px[:, 1] / 255.0, px[:, 2] / 255.0
    mx, mn = np.max(px, 1) / 255.0, np.min(px, 1) / 255.0
    v = mx
    s = np.where(mx > 0, (mx - mn) / np.maximum(mx, 1e-6), 0)
    d = np.maximum(mx - mn, 1e-6)
    h = np.zeros_like(mx)
    hr = (g - b) / d; hg = 2 + (b - r) / d; hb = 4 + (r - g) / d
    h = np.where(mx == r, hr, np.where(mx == g, hg, hb))
    h = (h * 60) % 360
    return h, s, v

for i, tag in KNOWN.items():
    c = byid[i]
    sub = arr[c["top"]:c["top"] + c["h"], c["x"]:c["x"] + c["w"]]
    a = sub[:, :, 3] > 8
    px = sub[:, :, :3][a].astype(np.float64)
    h, s, v = hsv(px)
    warm = ((h > 8) & (h < 45) & (s > 0.22) & (v > 0.18)).mean()
    ice = (((h > 160) & (h < 280) & (s > 0.10)) | ((s < 0.16) & (v > 0.55))).mean()
    dark = (v < 0.20).mean()
    print(f'#{i:>4} {c["w"]:>4}x{c["h"]:<4} {tag:<8} '
          f'RGB=({px[:,0].mean():5.1f},{px[:,1].mean():5.1f},{px[:,2].mean():5.1f}) '
          f'V={v.mean():.2f} S={s.mean():.2f} H={np.median(h):5.1f}  warm={warm:.2f} ice={ice:.2f} dark={dark:.2f} fill={a.mean():.2f}')
