import json, os
from PIL import Image, ImageDraw

ORG = r"D:\unity\项目\Demo\Assets\Pixel Fantasy Caves\Organized"
SCR = r"D:\unity\项目\Demo\_scratch"
rows = {r["name"]: r for r in json.load(open(os.path.join(SCR, "organized_rows.json"), encoding="utf-8"))}

CELL = 16
W, H = 64, 22
img = Image.new("RGBA", (W * CELL, H * CELL), (26, 30, 40, 255))
grid = Image.new("RGBA", img.size, (0, 0, 0, 0))
d = ImageDraw.Draw(grid)

def rect(x0, y0, x1, y1, kind):
    for x in range(x0, x1 + 1):
        for y in range(y0, y1 + 1):
            d.rectangle([x * CELL, (H - 1 - y) * CELL, (x + 1) * CELL, (H - y) * CELL], fill=kind)

brown = (92, 60, 46, 255)
ice = (188, 206, 220, 255)
grey = (120, 124, 132, 255)

rect(0, H - 2, W - 1, H - 1, brown)          # 天花板
rect(0, 0, 1, H - 1, brown)                   # 左壁
rect(W - 2, 0, W - 1, H - 1, brown)           # 右壁
rect(2, 0, W - 3, 3, brown)                   # 地板
for cx in (6, 17, 30, 43, 55):
    rect(cx, H - 3, cx + 2, H - 3, brown)     # 岩瘤
rect(2, 4, 13, 4, ice); rect(20, 4, 31, 4, ice); rect(40, 4, W - 3, 4, ice)
rect(14, 4, 19, 4, brown); rect(32, 4, 39, 4, brown)
rect(16, 10, 24, 11, brown); rect(16, 12, 24, 12, ice)
rect(38, 14, 47, 15, brown); rect(38, 16, 47, 16, ice)
for x in range(33, 37):                        # 深坑
    for y in range(0, 4):
        d.rectangle([x * CELL, (H - 1 - y) * CELL, (x + 1) * CELL, (H - y) * CELL], fill=(26, 30, 40, 255))
for p in [(9, 5), (10, 5), (27, 5), (28, 5), (49, 5), (50, 5), (21, 13), (44, 17)]:
    d.rectangle([p[0] * CELL, (H - 1 - p[1]) * CELL, (p[0] + 1) * CELL, (H - p[1]) * CELL], fill=grey)

img.alpha_composite(grid)

# 道具：用真实导出的 PNG 按脚本里的公式贴上去
layout = [("crate", 5, 5), ("crate", 6, 5), ("crate", 52, 5), ("brace", 35, 5),
          ("fence", 14, 5), ("fence", 38, 5), ("mirror", 4, 5), ("mirror", 60, 5),
          ("column", 12, 5), ("column", 30, 5), ("column", 50, 5),
          ("brick", 26, 5), ("brick", 57, 5),
          ("rubble", 11, 5), ("rubble", 34, 5), ("rubble", 48, 5), ("rubble", 58, 5),
          ("crystal", 7, 5),
          ("platform", 11, 8), ("platform", 41, 11),
          ("brace", 22, 13), ("colbroke", 18, 13),
          ("crystal", 43, 17), ("rubble", 44, 17), ("brace", 46, 17),
          ("spike", 6, 19), ("spike", 17, 19), ("spike", 30, 19), ("spike", 43, 19), ("spike", 55, 19)]

pool = {
    "crate": ["pfc_wood_crate_01", "pfc_wood_crate_02"],
    "brace": ["pfc_wood_brace_01", "pfc_wood_brace_02"],
    "fence": ["pfc_wood_fence_01", "pfc_wood_fence_02"],
    "mirror": ["pfc_wood_mirror_frame_01", "pfc_wood_mirror_frame_02"],
    "column": ["pfc_wood_column_01", "pfc_wood_column_02"],
    "colbroke": ["pfc_wood_column_broken_01", "pfc_wood_column_broken_02"],
    "brick": ["pfc_wood_wall_brick_01", "pfc_wood_wall_brick_02"],
    "crystal": ["pfc_ice_crystal_01"],
    "platform": ["pfc_wood_platform_01", "pfc_wood_platform_02"],
    "rubble": ["pfc_wood_41x32_01", "pfc_wood_59x32_01", "pfc_wood_48x32_01", "pfc_wood_80x32_01"],
    "spike": ["pfc_rock_32x48_01", "pfc_rock_32x49_01", "pfc_rock_16x41_01"],
}
used = {"rubble": 0, "spike": 0, "crate": 0, "brace": 0, "fence": 0, "mirror": 0, "column": 0,
        "colbroke": 0, "brick": 0, "crystal": 0, "platform": 0}

for i, (kind, cell, y) in enumerate(layout):
    name = pool[kind][used[kind] % len(pool[kind])]
    used[kind] += 1
    r = rows[name]
    sp = Image.open(os.path.join(ORG, r["bucket"], name + ".png")).convert("RGBA")
    cx = cell + 0.5
    halfH = r["h"] / 2.0 / CELL
    cy = (y - halfH) if kind == "spike" else (y + halfH)
    px = int(round((cx - r["w"] / 2.0 / CELL) * CELL))
    py = int(round((H - (cy + r["h"] / 2.0 / CELL)) * CELL))
    img.alpha_composite(sp, (px, py))
    dd = ImageDraw.Draw(img)
    dd.text((px + 1, py + 1), kind, fill=(255, 255, 0, 255))

out = os.path.join(SCR, "scene_preview.png")
img.resize((img.width * 2, img.height * 2), Image.NEAREST).save(out)
print("wrote", out)
