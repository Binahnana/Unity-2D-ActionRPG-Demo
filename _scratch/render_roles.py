import csv, numpy as np
from PIL import Image, ImageDraw

P = r"D:\unity\项目\Demo\Assets\Pixel Fantasy Caves\Sliced\mainlev_build.png"
im = Image.open(P).convert("RGBA"); W, H = im.size
A = np.asarray(im)

full = list(csv.DictReader(open(r"D:\unity\项目\Demo\_scratch\FullTiles.csv", encoding="utf-8")))
slice_rows = [r for r in csv.DictReader(open(r"D:\unity\项目\Demo\_scratch\SliceData.csv", encoding="utf-8"))
              if r["sheet"].endswith("mainlev_build.png")]
rect = {r["name"]: (int(r["x"]), H - int(r["y"]) - int(r["h"])) for r in slice_rows}   # x, top

Z = 8
for mat in ("rock", "ice"):
    items = [r["sprite"] for r in full if r["material"] == mat]
    items.sort(key=lambda n: (rect[n][1] // 16, rect[n][0]))
    cols = 7
    rowsn = (len(items) + cols - 1) // cols
    cell = 16 * Z + 6
    sheet = Image.new("RGBA", (cols * cell, rowsn * (cell + 30)), (24, 28, 38, 255))
    d = ImageDraw.Draw(sheet)
    for i, n in enumerate(items):
        x, top = rect[n]
        crop = im.crop((x, top, x + 16, top + 16)).resize((16 * Z, 16 * Z), Image.NEAREST)
        px, py = (i % cols) * cell + 3, (i // cols) * (cell + 30) + 22
        sheet.alpha_composite(crop, (px, py))
        d.text(((i % cols) * cell + 3, (i // cols) * (cell + 30) + 4), f"#{i:02d} {n.replace('pfc_','')}", fill=(255, 240, 90, 255))
        d.text(((i % cols) * cell + 3, (i // cols) * (cell + 30) + 14), f"atlas x={x} top={top}", fill=(150, 170, 200, 255))
    out = r"D:\unity\项目\Demo\_scratch\roles_%s.png" % mat
    sheet.save(out)
    print("wrote", out, sheet.size, "件数", len(items))
    for i, n in enumerate(items):
        print("   #%02d %s" % (i, n))
