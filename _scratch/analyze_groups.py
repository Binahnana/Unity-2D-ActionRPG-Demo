import csv, numpy as np
from PIL import Image, ImageDraw

P = r"D:\unity\项目\Demo\Assets\Pixel Fantasy Caves\Sliced\mainlev_build.png"
im = Image.open(P).convert("RGBA")
W, H = im.size
rows = [r for r in csv.DictReader(open(r"D:\unity\项目\Demo\_scratch\SliceData.csv", encoding="utf-8"))
        if r["sheet"].endswith("mainlev_build.png")]
for r in rows:
    r["x"], r["y"], r["w"], r["h"] = int(r["x"]), int(r["y"]), int(r["w"]), int(r["h"])
    r["top"] = H - r["y"] - r["h"]
    r["cx"], r["cy"] = r["x"] + r["w"] / 2, r["top"] + r["h"] / 2

# 按图集上的位置聚类（作者是一组一组摆的）
pts = np.array([[r["cx"], r["cy"]] for r in rows])
used = [False] * len(rows)
clusters = []
import collections
adj = collections.defaultdict(list)
for i in range(len(rows)):
    for j in range(i + 1, len(rows)):
        if abs(rows[i]["cx"] - rows[j]["cx"]) < 60 and abs(rows[i]["cy"] - rows[j]["cy"]) < 60:
            adj[i].append(j); adj[j].append(i)
for i in range(len(rows)):
    if used[i]: continue
    stack, comp = [i], []
    used[i] = True
    while stack:
        a = stack.pop(); comp.append(a)
        for b in adj[a]:
            if not used[b]:
                used[b] = True; stack.append(b)
    clusters.append(comp)

clusters.sort(key=lambda c: -len(c))
print("聚出 %d 组\n" % len(clusters))
for k, comp in enumerate(clusters):
    xs = [rows[i]["x"] for i in comp]; ys = [rows[i]["top"] for i in comp]
    xe = [rows[i]["x"] + rows[i]["w"] for i in comp]; ye = [rows[i]["top"] + rows[i]["h"] for i in comp]
    sizes = sorted({(rows[i]["w"], rows[i]["h"]) for i in comp})
    n16 = sum(1 for i in comp if rows[i]["w"] == 16 and rows[i]["h"] == 16)
    print(f"组{k}: {len(comp)} 个  区域 x[{min(xs)}-{max(xe)}] y[{min(ys)}-{max(ye)}]  16x16占{n16}  尺寸种类{len(sizes)}")
    print(f"     最大几件: {sorted(sizes, key=lambda s: -s[0]*s[1])[:5]}")

# 把最大的几组各自裁出来标注
big = clusters[:6]
Z = 3
for k, comp in enumerate(big):
    xs = [rows[i]["x"] for i in comp]; ys = [rows[i]["top"] for i in comp]
    xe = [rows[i]["x"] + rows[i]["w"] for i in comp]; ye = [rows[i]["top"] + rows[i]["h"] for i in comp]
    x0, y0, x1, y1 = min(xs), min(ys), max(xe), max(ye)
    crop = im.crop((x0, y0, x1, y1)).convert("RGBA")
    bgc = Image.new("RGBA", crop.size, (26, 30, 40, 255)); bgc.alpha_composite(crop)
    d = ImageDraw.Draw(bgc)
    for i in comp:
        r = rows[i]
        rx, ry = r["x"] - x0, r["top"] - y0
        d.rectangle([rx, ry, rx + r["w"], ry + r["h"]], outline=(255, 90, 90, 255), width=1)
    out = bgc.resize(((x1 - x0) * Z, (y1 - y0) * Z), Image.NEAREST)
    out.save(r"D:\unity\项目\Demo\_scratch\group_%d.png" % k)
    print(f"saved group_{k}.png  区域 {x1-x0}x{y1-y0}  件数 {len(comp)}")
