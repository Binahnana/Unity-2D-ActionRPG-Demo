import json, numpy as np
from PIL import Image
from scipy import ndimage

BASE = r"D:\unity\项目\Demo\Assets\Pixel Fantasy Coves"  # placeholder, fixed below
SHEETS = {
    "mainlev_build": r"D:\unity\项目\Demo\Assets\Pixel Fantasy Caves\Sliced\mainlev_build.png",
    "props1": r"D:\unity\项目\Demo\Assets\Pixel Fantasy Caves\Sliced\props1.png",
    "props2": r"D:\unity\项目\Demo\Assets\Pixel Fantasy Caves\Sliced\props2.png",
}

st8 = np.ones((3, 3), dtype=bool)   # 8 邻接：像素艺术里斜向相连算同一块

def components(path, min_area=24):
    im = Image.open(path).convert("RGBA")
    a = np.asarray(im)[:, :, 3]
    mask = a > 8
    lab, n = ndimage.label(mask, structure=st8)
    out = []
    if n:
        objs = ndimage.find_objects(lab)
        areas = ndimage.sum(mask, lab, index=np.arange(1, n + 1))
        for i, sl in enumerate(objs):
            if sl is None:
                continue
            y0, y1 = sl[0].start, sl[0].stop
            x0, x1 = sl[1].start, sl[1].stop
            ar = int(areas[i])
            if ar < min_area:
                continue
            out.append({"x": int(x0), "top": int(y0), "w": int(x1 - x0), "h": int(y1 - y0),
                        "area": ar, "label": i + 1})
    return im, out

summary = {}
for tag, path in SHEETS.items():
    im, comps = components(path)
    summary[tag] = {"size": im.size, "comps": comps}
    comps.sort(key=lambda c: -c["w"] * c["h"])
    print(f"== {tag}  {im.size[0]}x{im.size[1]}  ->  {len(comps)} 个连通块 (面积>=24px)")
    for c in comps[:28]:
        print(f'   x={c["x"]:>4} top={c["top"]:>4} {c["w"]:>4}x{c["h"]:<4} area={c["area"]:>6}')
    print()

json.dump(summary, open(r"D:\unity\项目\Demo\_scratch\components.json", "w"), indent=0)
