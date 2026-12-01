import json, os, numpy as np
from PIL import Image, ImageDraw, ImageFont

SRC = r"D:\unity\项目\Demo\Assets\Pixel Fantasy Caves\Sliced\mainlev_build.png"
OUT = r"D:\unity\项目\Demo\_scratch"
os.makedirs(OUT, exist_ok=True)

im = Image.open(SRC).convert("RGBA")
W, H = im.size
a = np.asarray(im)[:, :, 3]
from scipy import ndimage
lab, n = ndimage.label(a > 8, structure=np.ones((3, 3), bool))
objs = ndimage.find_objects(lab)
areas = ndimage.sum(a > 8, lab, index=np.arange(1, n + 1))

comps = []
for i, sl in enumerate(objs):
    if sl is None or int(areas[i]) < 24:
        continue
    y0, y1, x0, x1 = sl[0].start, sl[0].stop, sl[1].start, sl[1].stop
    comps.append({"x": x0, "top": y0, "w": x1 - x0, "h": y1 - y0, "area": int(areas[i]), "id": i + 1})

tiles = [c for c in comps if c["w"] == 16 and c["h"] == 16]
bigs = [c for c in comps if not (c["w"] == 16 and c["h"] == 16)]
print(f"16x16 单格: {len(tiles)}   整块物体(非16x16): {len(bigs)}   其它碎片: {len(comps)-len(tiles)-len(bigs)}")

# 截图里那一块：图集右侧 x>=740
roi = [c for c in bigs if c["x"] >= 740]
roi.sort(key=lambda c: (c["top"], c["x"]))
print(f"\n右侧区域 x>=740 的整块物体: {len(roi)}")
for c in roi:
    print(f'  #{c["id"]:>4}  x={c["x"]:>4} top={c["top"]:>4}  {c["w"]:>4}x{c["h"]:<4}')

json.dump({"tiles": tiles, "bigs": bigs}, open(os.path.join(OUT, "mainlev_components.json"), "w"), indent=0)

# 生成带标注的总览图（右侧区域）+ 每个整块的裁剪拼图
scale = 1
sheet = im.crop((736, 0, W, 600))
d = ImageDraw.Draw(sheet)
for c in roi:
    if c["x"] < 736:
        continue
    d.rectangle([c["x"] - 736, c["top"], c["x"] - 736 + c["w"], c["top"] + c["h"]], outline=(255, 80, 80, 255), width=1)
    d.text((c["x"] - 736 + 2, c["top"] + 1), f'#{c["id"]} {c["w"]}x{c["h"]}', fill=(255, 255, 0, 255))
bg = Image.new("RGBA", sheet.size, (24, 28, 40, 255))
bg.alpha_composite(sheet)
bg.save(os.path.join(OUT, "roi_annotated.png"))
print("\nwrote roi_annotated.png", sheet.size)

# 裁剪拼图：把 roi 里每个整块放大 3 倍排成网格，方便肉眼分类
Z = 3
cell = 40 * Z + 16
cols = 6
rows = (len(roi) + cols - 1) // cols
mont = Image.new("RGBA", (cols * cell, rows * (cell + 18)), (30, 34, 46, 255))
dm = ImageDraw.Draw(mont)
for i, c in enumerate(roi):
    crop = im.crop((c["x"], c["top"], c["x"] + c["w"], c["top"] + c["h"]))
    crop = crop.resize((crop.width * Z, crop.height * Z), Image.NEAREST)
    px, py = (i % cols) * cell + 8, (i // cols) * (cell + 18) + 18
    mont.alpha_composite(crop, (px, py))
    dm.text(((i % cols) * cell + 2, (i // cols) * (cell + 18) + 2), f'#{c["id"]} {c["w"]}x{c["h"]}', fill=(255, 255, 0, 255))
mont.save(os.path.join(OUT, "roi_crops.png"))
print("wrote roi_crops.png", mont.size)
