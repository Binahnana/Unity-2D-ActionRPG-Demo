import csv, os

DEMO = r"D:\unity\项目\Demo\_scratch"
slice_rows = list(csv.DictReader(open(os.path.join(DEMO, "SliceData.csv"), encoding="utf-8")))

def pick(sheet, w, h, idx=1):
    """按 (图集, 尺寸, 序号) 取 sprite 名"""
    tag = sheet.split("/")[-1]
    cands = [r["name"] for r in slice_rows if r["sheet"].endswith(tag) and int(r["w"]) == w and int(r["h"]) == h]
    if not cands:
        raise KeyError(f"{tag} {w}x{h} 不存在")
    return cands[min(idx - 1, len(cands) - 1)]

CELL = 16.0
out = []
def add(sheet, name, cx, cy, order=0, layer="Props"):
    out.append([sheet, name, f"{cx:.4f}", f"{cy:.4f}", str(order), layer])

def put(sheet, name, x_left, base_y, uw, uh, anchor="stand", order=0, layer="Props"):
    """x_left = 左边所在格；base_y = 站立面/悬挂面的 y"""
    w, h = uw / CELL, uh / CELL
    cx = x_left + w / 2
    cy = base_y + h / 2 if anchor == "stand" else base_y - h / 2
    add(sheet, name, cx, cy, order, layer)

M = "mainlev_build.png"; P1 = "props1.png"; P2 = "props2.png"

# ---------- 木质结构：这是主角，全部保留且彼此留开 ----------
wood = [
    (pick(M, 48, 64, 1), 4, 5, 48, 64),    # 木框镜
    (pick(M, 48, 48, 1), 9, 5, 48, 48),    # 木箱
    (pick(M, 48, 48, 2), 10, 5, 48, 48),   # 木箱
    (pick(M, 32, 92, 1), 13, 5, 32, 92),   # 立柱
    (pick(M, 80, 80, 1), 26, 5, 80, 80),   # 砖墙
    (pick(M, 32, 92, 2), 30, 5, 32, 92),   # 立柱
    (pick(M, 48, 48, 3), 35, 5, 48, 48),   # X 支架
    (pick(M, 48, 16, 1), 38, 5, 48, 16),   # 矮栏
    (pick(M, 32, 96, 1), 44, 5, 32, 96),   # 破损立柱
    (pick(M, 84, 80, 1), 57, 5, 84, 80),   # 砖墙
    (pick(M, 48, 64, 2), 60, 5, 48, 64),   # 木框镜
    (pick(M, 48, 48, 1), 52, 5, 48, 48),   # 木箱
    (pick(M, 24, 16, 1), 7, 5, 24, 16),    # 水晶
    (pick(M, 24, 16, 1), 41, 5, 24, 16),   # 水晶
]
for nm, x, y, w, h in wood:
    put(M, nm, x, y, w, h, order=1)

# 浮空木平台
for nm, x, y, w, h in [(pick(M, 170, 16, 1), 16, 9, 170, 16), (pick(M, 170, 16, 2), 40, 12, 170, 16)]:
    put(M, nm, x, y, w, h, order=1)

# 岛上：支架 + 破损柱 + 水晶（净空够）
put(M, pick(M, 48, 48, 4), 19, 13, 48, 48, order=1)
put(M, pick(M, 32, 96, 2), 23, 13, 32, 96, order=1)
put(M, pick(M, 24, 16, 1), 45, 17, 24, 16, order=1)

# 天花板冰锥（挂在 y=20，长度<=3格）
for nm, x, w, h in [(pick(M, 32, 48, 1), 5, 32, 48), (pick(M, 32, 48, 2), 21, 32, 48),
                    (pick(M, 16, 41, 1), 34, 16, 41), (pick(M, 32, 49, 1), 48, 32, 49),
                    (pick(M, 32, 49, 2), 58, 32, 49)]:
    put(M, nm, x, 20, w, h, anchor="hang", order=2)

# ---------- props1：只做少量点缀，别糊满 ----------
# 天花板石块（宽扁，向下）
for nm, x, w, h in [(pick(P1, 173, 64, 1), 8, 173, 64), (pick(P1, 160, 61, 1), 27, 160, 61),
                    (pick(P1, 144, 144, 3), 50, 144, 144)]:
    put(P1, nm, x, 20, w, h, anchor="hang", order=2)
# 地面小石笋
for nm, x, w, h in [(pick(P1, 48, 55, 1), 15, 48, 55), (pick(P1, 55, 48, 1), 24, 55, 48),
                    (pick(P1, 64, 48, 1), 47, 64, 48), (pick(P1, 48, 64, 1), 55, 48, 64),
                    (pick(P1, 89, 58, 1), 33, 89, 58)]:
    put(P1, nm, x, 5, w, h, order=1)

# ---------- props2：树 + 中等石堆，全部净空达标 ----------
for nm, x, w, h in [(pick(P2, 283, 170, 1), 17, 283, 170), (pick(P2, 218, 138, 1), 36, 218, 138),
                    (pick(P2, 133, 75, 1), 6, 133, 75), (pick(P2, 94, 66, 1), 62, 94, 66)]:
    put(P2, nm, x, 5, w, h, order=1)
put(P2, pick(P2, 302, 183, 1), 28, 5, 302, 183, order=1)   # 中等石堆，11 格高，不顶天花板

with open(os.path.join(DEMO, "Layout.csv"), "w", newline="", encoding="utf-8") as f:
    w = csv.writer(f)
    w.writerow(["sheet", "name", "cx", "cy", "order", "layer"])
    w.writerows(out)

print("layout rows:", len(out))
for r in out:
    print("  ", r[1], r[2], r[3])
