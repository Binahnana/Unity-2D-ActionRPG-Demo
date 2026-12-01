import re, json, sys
from collections import Counter

def parse(meta):
    lines = open(meta, encoding="utf-8").read().split("\n")
    sprites, cur, in_rect = [], None, False
    for ln in lines:
        s = ln.strip()
        if re.match(r"- serializedVersion: \d+$", s) and ln.startswith("    - "):
            if cur: sprites.append(cur)
            cur = {"x": 0, "y": 0, "w": 0, "h": 0, "border": [0, 0, 0, 0], "pivot": [0, 0]}
            in_rect = False; continue
        if cur is None: continue
        if s == "rect:": in_rect = True; continue
        mm = re.match(r"pivot: \{x: ([\d.]+), y: ([\d.]+)\}", s)
        if mm: cur["pivot"] = [float(mm.group(1)), float(mm.group(2))]; continue
        mb = re.match(r"border: \{x: (\d+), y: (\d+), z: (\d+), w: (\d+)\}", s)
        if mb: cur["border"] = list(map(int, mb.groups())); continue
        if in_rect:
            mv = re.match(r"(x|y|width|height): (\d+)", s)
            if mv:
                cur[{"x":"x","y":"y","width":"w","height":"h"}[mv.group(1)]] = int(mv.group(2)); continue
            if s.startswith("serializedVersion"): continue
            in_rect = False
        mn = re.match(r"name: (\S+)", s)
        if mn: cur["name"] = mn.group(1)
    if cur and cur.get("name"): sprites.append(cur)
    return [s for s in sprites if s.get("name")]

base = r"D:\unity\项目\Demo\Assets\Pixel Fantasy Caves\Sliced\%s.png.meta"
for tag in ["props1", "props2"]:
    sp = parse(base % tag)
    json.dump(sp, open(r"D:\unity\项目\Demo\_scratch\%s.json" % tag, "w"), indent=0)
    sizes = Counter((s["w"], s["h"]) for s in sp)
    print(f"== {tag}: {len(sp)} sprites, {len(sizes)} distinct sizes")
    print("   sizes:", ", ".join(f"{w}x{h}:{c}" for (w, h), c in sizes.most_common(10)))
    big = [s for s in sp if max(s["w"], s["h"]) >= 32]
    print(f"   pieces with a side >= 32px: {len(big)}")
