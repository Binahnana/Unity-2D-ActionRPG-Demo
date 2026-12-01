import json, os, csv
import numpy as np
from PIL import Image

SCR = r"D:\unity\项目\Demo\_scratch"
PROJ = r"D:\unity\项目\Demo"
DEMO = os.path.join(PROJ, "_scratch")
os.makedirs(DEMO, exist_ok=True)

comps = json.load(open(os.path.join(SCR, "components.json"), encoding="utf-8"))
rows = json.load(open(os.path.join(SCR, "organized_rows.json"), encoding="utf-8"))
by_id = {r["id"]: r for r in rows}

CELL = 16.0
H = 22  # 场景高度（格）

def classify(im, c):
    """用不透明像素的行宽剖面判断朝向：上宽下窄=钟乳石(挂)，下宽上窄=石笋(立)，否则=块状"""
    a = np.asarray(im)[:, :, 3][c["top"]:c["top"] + c["h"], c["x"]:c["x"] + c["w"]] > 8
    if a.sum() == 0:
        return "blob"
    w = a.mean(axis=1)          # 每行不透明占比
    k = max(1, len(w) // 4)
    top, bot = w[:k].mean(), w[-k:].mean()
    if bot < 0.35 and top > bot * 1.8:
        return "hang"
    if top < 0.35 and bot > top * 1.8:
        return "stand"
    return "blob"

def names_for(sheet_tag, size=None, orient=None):
    """返回 (sprite名, 宽, 高, 朝向)"""
    res = []
    src = comps[sheet_tag]["comps"]
    for c in src:
        cid = c.get("id", c.get("label"))
        if sheet_tag == "mainlev_build":
            nm = by_id[cid]["name"]
        else:
            nm = f'pfc_{sheet_tag}_{c["w"]}x{c["h"]}'
            idx = [k for k in seen.get(sheet_tag, [])]
        if size and (c["w"], c["h"]) != size:
            continue
        res.append((nm, c, sheet_tag))
    return res

# props1/props2 的名字要和 SliceData.csv 对齐
slice_rows = list(csv.DictReader(open(os.path.join(DEMO, "SliceData.csv"), encoding="utf-8")))
name_by_sheet_xy = {(r["sheet"].split("/")[-1], int(r["x"]), int(r["y"])): r["name"] for r in slice_rows}

def sprite_name(tag, c):
    Hh = comps[tag.replace(".png", "")]["size"][1]
    return name_by_sheet_xy[(tag, c["x"], Hh - c["top"] - c["h"])]

imgs = {t: Image.open(os.path.join(PROJ, "Assets", "Pixel Fantasy Caves", "Sliced", t))
        for t in ("props1.png", "props2.png")}

# ---- 分类 props1 的岩石件
p1 = []
for c in comps["props1"]["comps"]:
    o = classify(imgs["props1.png"], c)
    p1.append({"name": sprite_name("props1.png", c), "w": c["w"], "h": c["h"], "orient": o})
from collections import Counter
print("props1 朝向分布:", Counter(x["orient"] for x in p1))

p2 = []
for c in comps["props2"]["comps"]:
    o = classify(imgs["props2.png"], c)
    p2.append({"name": sprite_name("props2.png", c), "w": c["w"], "h": c["h"], "orient": o})
print("props2 朝向分布:", Counter(x["orient"] for x in p2), [ (x['w'],x['h'],x['orient']) for x in p2])

# ---- 地形矩形（和之前预览一致）
terrain = [
    (0, 20, 63, 21, "fill"), (0, 0, 1, 21, "fill"), (62, 0, 63, 21, "fill"), (2, 0, 61, 3, "fill"),
    (6, 19, 8, 19, "fill"), (17, 19, 19, 19, "fill"), (30, 19, 32, 19, "fill"),
    (43, 19, 45, 19, "fill"), (55, 19, 57, 19, "fill"),
    (2, 4, 13, 4, "ice"), (20, 4, 31, 4, "ice"), (40, 4, 61, 4, "ice"),
    (14, 4, 19, 4, "fill"), (32, 4, 39, 4, "fill"),
    (16, 10, 24, 11, "fill"), (16, 12, 24, 12, "ice"),
    (38, 14, 47, 15, "fill"), (38, 16, 47, 16, "ice"),
]
with open(os.path.join(DEMO, "Terrain.csv"), "w", newline="", encoding="utf-8") as f:
    w = csv.writer(f); w.writerow(["x0", "y0", "x1", "y1", "set"]); w.writerows(terrain)

# ---- Tile 资产清单
fill = sorted([r["name"] for r in rows if r["w"] == 16 and r["h"] == 16 and r["fill"] >= 0.99 and r["warm"] >= 0.16])
ice = sorted([r["name"] for r in rows if r["w"] == 16 and r["h"] == 16 and r["cool"] >= 0.50])
rock = sorted([r["name"] for r in rows if r["w"] == 16 and r["h"] == 16 and 0.10 <= r["cool"] < 0.35 and r["fill"] >= 0.95])
with open(os.path.join(DEMO, "Tiles.csv"), "w", newline="", encoding="utf-8") as f:
    w = csv.writer(f); w.writerow(["tile", "set", "sprite"])
    for i, n in enumerate(fill): w.writerow([f"t_fill_{i:02d}", "fill", n])
    for i, n in enumerate(ice): w.writerow([f"t_ice_{i:02d}", "ice", n])
    for i, n in enumerate(rock): w.writerow([f"t_rock_{i:02d}", "rock", n])
print("tiles:", len(fill), len(ice), len(rock))

# ---- 道具布局（世界坐标 = 物体中心）
layout = []
def add(tag, name, cx, cy, order, layer="Props", w=0, h=0):
    layout.append([tag, name, f"{cx:.4f}", f"{cy:.4f}", str(order), layer])

def place(tag, c, x, base_y, anchor, order=0, layer="Props"):
    """anchor: stand(底边贴 base_y) / hang(顶边贴 base_y) / center"""
    uw, uh = c["w"] / CELL, c["h"] / CELL
    cy = base_y + uh / 2 if anchor == "stand" else (base_y - uh / 2 if anchor == "hang" else base_y)
    add(tag, sprite_name(tag, c), x + uw / 2, cy, order, layer, c["w"], c["h"])

# mainlev 的整块（沿用已核对的布局）
mainlev_by_name = {by_id[c.get("id", c.get("label"))]["name"]: c for c in comps["mainlev_build"]["comps"]}
def ml(name, cell, y, anchor="stand", order=0):
    c = mainlev_by_name[name]
    uw, uh = c["w"] / CELL, c["h"] / CELL
    cy = y + uh / 2 if anchor == "stand" else y - uh / 2
    add("mainlev_build.png", name, cell + 0.5 + uw / 2 - 0.5, cy, order)

for nm, cell, y in [("pfc_wood_crate_01", 5, 5), ("pfc_wood_crate_02", 6, 5), ("pfc_wood_crate_01", 52, 5),
                    ("pfc_wood_brace_01", 35, 5), ("pfc_wood_fence_01", 14, 5), ("pfc_wood_fence_02", 38, 5),
                    ("pfc_wood_mirror_frame_01", 4, 5), ("pfc_wood_mirror_frame_02", 60, 5),
                    ("pfc_wood_column_01", 12, 5), ("pfc_wood_column_02", 30, 5), ("pfc_wood_column_03", 50, 5),
                    ("pfc_wood_wall_brick_01", 26, 5), ("pfc_wood_wall_brick_02", 57, 5),
                    ("pfc_ice_crystal_01", 7, 5), ("pfc_wood_brace_02", 22, 13),
                    ("pfc_wood_column_broken_01", 18, 13), ("pfc_ice_crystal_01", 43, 17)]:
    ml(nm, cell, y)
for nm, cell, y in [("pfc_wood_platform_01", 11, 8), ("pfc_wood_platform_02", 41, 11)]:
    ml(nm, cell, y)
# 冰锥挂天花板
for nm, cell in [("pfc_rock_32x48_01", 6), ("pfc_rock_32x49_01", 17), ("pfc_rock_16x41_01", 30),
                 ("pfc_rock_32x48_02", 43), ("pfc_rock_32x49_02", 55)]:
    ml(nm, cell, 20, anchor="hang")

# props1 岩石件：hang 挂天花板，stand 立地面，blob 靠墙
hangs = [c for c in p1 if c["orient"] == "hang"]
stands = [c for c in p1 if c["orient"] == "stand"]
blobs = [c for c in p1 if c["orient"] == "blob"]
c1 = comps["props1"]["comps"]
def p1c(name):
    for c in c1:
        if sprite_name("props1.png", c) == name:
            return c
    return None

for i, item in enumerate(hangs[:9]):
    c = p1c(item["name"])
    place("props1.png", c, 3 + i * 6.5, 20, "hang", order=2)
for i, item in enumerate(stands[:8]):
    c = p1c(item["name"])
    place("props1.png", c, 8 + i * 5.5, 5, "stand", order=1)
for i, item in enumerate(blobs[:6]):
    c = p1c(item["name"])
    x = 2 if i % 2 == 0 else 61
    place("props1.png", c, x, 5 + (i // 2) * 5, "stand", order=1)

# props2：树 + 大石堆，摆在地板和岛上
c2 = comps["props2"]["comps"]
def p2c(name):
    for c in c2:
        if sprite_name("props2.png", c) == name:
            return c
big = sorted([c for c in c2 if c["w"] >= 300], key=lambda c: -c["w"])
mid = sorted([c for c in c2 if 100 <= c["w"] < 300], key=lambda c: -c["w"])
for c, x, y in [(big[0], 14, 5), (big[1], 46, 5), (mid[0], 33, 5), (mid[1], 18, 13), (mid[2], 40, 17)]:
    place("props2.png", c, x, y, "stand", order=1)

with open(os.path.join(DEMO, "Layout.csv"), "w", newline="", encoding="utf-8") as f:
    w = csv.writer(f); w.writerow(["sheet", "name", "cx", "cy", "order", "layer"]); w.writerows(layout)
print("layout rows:", len(layout))
