import json, os, csv
from PIL import Image, ImageDraw

SCR = r"D:\unity\项目\Demo\_scratch"
PROJ = r"D:\unity\项目\Demo"
comps = json.load(open(os.path.join(SCR, "components.json"), encoding="utf-8"))
rows = json.load(open(os.path.join(SCR, "organized_rows.json"), encoding="utf-8"))
name_by_id = {r["id"]: r["name"] for r in rows}

VERIFIED_IDS = {5, 6, 17, 41, 42, 43, 44, 55, 62, 71, 92, 93, 94, 107, 108, 109, 110, 129, 130}

out = []
# mainlev：沿用之前算好的名字
for c in comps["mainlev_build"]["comps"]:
    W, H = comps["mainlev_build"]["size"]
    cid = c.get("id", c.get("label"))
    nm = name_by_id.get(cid) or f'pfc_mainlev_{c["w"]}x{c["h"]}'
    out.append(("Sliced/mainlev_build.png", nm, c["x"], H - c["top"] - c["h"], c["w"], c["h"],
                "yes" if cid in VERIFIED_IDS else "no"))

# props1 / props2：按尺寸家族命名
for tag in ("props1", "props2"):
    W, H = comps[tag]["size"]
    seen = {}
    for c in sorted(comps[tag]["comps"], key=lambda c: (c["top"], c["x"])):
        key = f'{c["w"]}x{c["h"]}'
        seen[key] = seen.get(key, 0) + 1
        nm = f'pfc_{tag}_{key}_{seen[key]:02d}'
        out.append((f'Sliced/{tag}.png', nm, c["x"], H - c["top"] - c["h"], c["w"], c["h"], "no"))

csv_path = os.path.join(PROJ, "_scratch", "SliceData.csv")
os.makedirs(os.path.dirname(csv_path), exist_ok=True)
with open(csv_path, "w", newline="", encoding="utf-8") as f:
    w = csv.writer(f)
    w.writerow(["sheet", "name", "x", "y", "w", "h", "verified"])
    w.writerows(out)
print("wrote", csv_path, len(out), "rows")
for s in ("Sliced/mainlev_build.png", "Sliced/props1.png", "Sliced/props2.png"):
    print("  ", s, sum(1 for r in out if r[0] == s))

# props2 标注图，判断那 12 个团块是不是"多件粘连"
im = Image.open(os.path.join(PROJ, "Assets", "Pixel Fantasy Caves", "Sliced", "props2.png")).convert("RGBA")
d = ImageDraw.Draw(im)
for c in comps["props2"]["comps"]:
    d.rectangle([c["x"], c["top"], c["x"] + c["w"], c["top"] + c["h"]], outline=(255, 80, 80, 255), width=2)
    d.text((c["x"] + 3, c["top"] + 2), f'{c["w"]}x{c["h"]}', fill=(255, 255, 0, 255))
bg = Image.new("RGBA", im.size, (24, 28, 40, 255)); bg.alpha_composite(im)
bg.resize((768, 768), Image.NEAREST).save(os.path.join(SCR, "props2_boxes.png"))
print("wrote props2_boxes.png")
