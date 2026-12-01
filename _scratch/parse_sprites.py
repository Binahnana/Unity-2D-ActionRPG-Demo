import re, json
from collections import Counter

META = r"D:\unity\项目\Demo\Assets\Pixel Fantasy Caves\Sliced\mainlev_build.png.meta"
lines = open(META, encoding="utf-8").read().split("\n")

sprites = []
cur = None
in_rect = False
for ln in lines:
    s = ln.strip()
    m = re.match(r"- serializedVersion: \d+$", s)
    if m and ln.startswith("    - "):          # sprite 条目起点（4 空格缩进的 list 项）
        if cur:
            sprites.append(cur)
        cur = {"name": None, "x": 0, "y": 0, "w": 0, "h": 0, "border": [0, 0, 0, 0]}
        in_rect = False
        continue
    if cur is None:
        continue
    if s == "rect:":
        in_rect = True
        continue
    mm = re.match(r"pivot: \{x: ([\d.]+), y: ([\d.]+)\}", s)
    if mm:
        cur["pivot"] = [float(mm.group(1)), float(mm.group(2))]
        continue
    mb = re.match(r"border: \{x: (\d+), y: (\d+), z: (\d+), w: (\d+)\}", s)
    if mb:
        cur["border"] = list(map(int, mb.groups()))
        continue
    if in_rect:
        mv = re.match(r"(x|y|width|height): (\d+)", s)
        if mv:
            k, v = mv.group(1), int(mv.group(2))
            cur[{"x": "x", "y": "y", "width": "w", "height": "h"}[k]] = v
            continue
        if s.startswith("serializedVersion"):
            continue
        in_rect = False
    mn = re.match(r"name: (\S+)", s)
    if mn:
        cur["name"] = mn.group(1)
if cur and cur["name"]:
    sprites.append(cur)

sprites = [s for s in sprites if s.get("name")]
print("total sprites:", len(sprites))
sizes = Counter((s["w"], s["h"]) for s in sprites)
print("top sizes:", ", ".join(f"{w}x{h}:{c}" for (w, h), c in sizes.most_common(14)))

json.dump(sprites, open(r"D:\unity\项目\Demo\_scratch\sprites.json", "w"), indent=0)

big = [s for s in sprites if s["w"] * s["h"] >= 1024]
print("\nbigger-than-32x32 pieces:", len(big))
for s in sorted(big, key=lambda s: (-(s["y"] + s["h"]), s["x"])):
    print(f'{s["name"]:<20} x={s["x"]:>4} y={s["y"]:>4} {s["w"]:>3}x{s["h"]:>3}  (top={s["y"]+s["h"]:>4})')
