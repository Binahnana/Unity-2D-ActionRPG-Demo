import json, os, numpy as np
from PIL import Image, ImageDraw

SRC = r"D:\unity\项目\Demo\Assets\Pixel Fantasy Caves\Sliced\mainlev_build.png"
OUT = r"D:\unity\项目\Demo\_scratch"
im = Image.open(SRC).convert("RGBA")
data = json.load(open(os.path.join(OUT, "mainlev_components.json")))
bigs = sorted(data["bigs"], key=lambda c: (c["top"] // 32, c["x"]))
print("composite objects:", len(bigs))

CELL = 112
COLS = 8
def contact(items, path):
    rows = (len(items) + COLS - 1) // COLS
    sheet = Image.new("RGBA", (COLS * CELL, rows * (CELL + 14)), (30, 34, 46, 255))
    d = ImageDraw.Draw(sheet)
    for i, c in enumerate(items):
        crop = im.crop((c["x"], c["top"], c["x"] + c["w"], c["top"] + c["h"]))
        s = max(1, min(3, 100 // max(crop.width, crop.height)))
        crop = crop.resize((crop.width * s, crop.height * s), Image.NEAREST)
        px, py = (i % COLS) * CELL + 6, (i // COLS) * (CELL + 14) + 14
        sheet.alpha_composite(crop, (px, py))
        d.text(((i % COLS) * CELL + 2, (i // COLS) * (CELL + 14) + 2),
               f'#{c["id"]} {c["w"]}x{c["h"]}', fill=(255, 240, 90, 255))
    sheet.save(path)
    print("wrote", path, sheet.size)

half = (len(bigs) + 1) // 2
contact(bigs[:half], os.path.join(OUT, "all_bigs_1.png"))
contact(bigs[half:], os.path.join(OUT, "all_bigs_2.png"))

# 16x16 单格也拼一张，看是地块还是小装饰
tiles = sorted(data["tiles"], key=lambda c: (c["top"], c["x"]))
contact(tiles, os.path.join(OUT, "all_tiles.png"))
