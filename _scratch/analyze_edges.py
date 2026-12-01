import csv, numpy as np
from PIL import Image
from collections import Counter

P = r"D:\unity\项目\Demo\Assets\Pixel Fantasy Caves\Sliced\mainlev_build.png"
im = Image.open(P).convert("RGBA"); A = np.asarray(im)
W, H = im.size
rows = [r for r in csv.DictReader(open(r"D:\unity\项目\Demo\_scratch\SliceData.csv", encoding="utf-8"))
        if r["sheet"].endswith("mainlev_build.png")]
for r in rows:
    r["x"], r["y"], r["w"], r["h"] = int(r["x"]), int(r["y"]), int(r["w"]), int(r["h"])
    r["top"] = H - r["y"] - r["h"]

def orient(r):
    a = A[r["top"]:r["top"] + r["h"], r["x"]:r["x"] + r["w"]]
    m = a[:, :, 3] > 8
    if m.sum() < 12: return "empty", 0
    lum = np.where(m, a[:, :, :3].mean(axis=2), np.nan)
    k = max(1, min(r["h"], r["w"]) // 3)
    top = np.nanmean(lum[:k, :]); bot = np.nanmean(lum[-k:, :])
    lft = np.nanmean(lum[:, :k]); rgt = np.nanmean(lum[:, -k:])
    vals = {"top": top, "bottom": bot, "left": lft, "right": rgt}
    base = np.nanmean(lum)
    best = max(vals, key=lambda kk: vals[kk])
    strength = vals[best] - base
    # 四边都差不多 -> 内部填充；某边明显更亮 -> 该边为外露边
    spread = max(vals.values()) - min(vals.values())
    if strength < 0.045 or spread < 0.06:
        return "fill", round(strength, 3)
    return best, round(strength, 3)

groups = {"rock_set": [], "ice_set": [], "other": []}
for r in rows:
    cx, cy = r["x"] + r["w"] / 2, r["top"] + r["h"] / 2
    o, s = orient(r)
    r["orient"] = o; r["strength"] = s
    if 448 <= r["top"] <= 1011 and r["x"] <= 560:
        groups["rock_set"].append(r)
    elif r["top"] < 400 and r["x"] <= 656:
        groups["ice_set"].append(r)
    else:
        groups["other"].append(r)

for name, items in groups.items():
    c = Counter(i["orient"] for i in items)
    print(f"\n== {name}: {len(items)} 件")
    print("   朝向分布:", dict(c))
    for side in ("top", "left", "right", "bottom", "corner?", "fill"):
        sel = [i for i in items if i["orient"] == side]
        if sel and side != "corner?":
            print(f"   {side:<7} {len(sel):>3} 件  例: " + ", ".join(f"{i['name']}({i['w']}x{i['h']})" for i in sel[:6]))
