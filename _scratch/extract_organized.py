import json, os, csv, random, numpy as np
from PIL import Image, ImageDraw

SRC = r"D:\unity\项目\Demo\Assets\Pixel Fantasy Caves\Sliced\mainlev_build.png"
ASSETS = r"D:\unity\项目\Demo\Assets\Pixel Fantasy Caves\Organized"
SCRATCH = r"D:\unity\项目\Demo\_scratch"
im = Image.open(SRC).convert("RGBA")
W, H = im.size
arr = np.asarray(im)

data = json.load(open(os.path.join(SCRATCH, "mainlev_components.json")))
items = data["bigs"] + data["tiles"]

META_TMPL = """fileFormatVersion: 2
guid: {guid}
TextureImporter:
  internalIDToNameTable: []
  externalObjects: {{}}
  serializedVersion: 10
  mipmaps:
    mipMapMode: 0
    enableMipMap: 0
    sRGBTexture: 1
    linearTexture: 0
    fadeOut: 0
    borderMipMap: 0
    mipMapsPreserveCoverage: 0
    alphaTestReferenceValue: 0.5
    mipMapFadeDistanceStart: 1
    mipMapFadeDistanceEnd: 3
  bumpmap:
    convertToNormalMap: 0
    externalNormalMap: 0
    heightScale: 0.25
    normalMapFilter: 0
  isReadable: 0
  streamingMipmaps: 0
  streamingMipmapsPriority: 0
  grayScaleToAlpha: 0
  generateCubemap: 6
  cubemapConvolution: 0
  seamlessCubemap: 0
  textureFormat: 1
  maxTextureSize: 2048
  textureSettings:
    serializedVersion: 2
    filterMode: 0
    aniso: 0
    mipBias: 0
    wrapU: 1
    wrapV: 1
    wrapW: 1
  nPOTScale: 0
  lightmap: 0
  compressionQuality: 50
  spriteMode: 1
  spriteExtrude: 1
  spriteMeshType: 1
  alignment: 0
  spritePivot: {{x: 0.5, y: 0.5}}
  spritePixelsToUnits: 16
  spriteBorder: {{x: 0, y: 0, z: 0, w: 0}}
  spriteGenerateFallbackPhysicsShape: 1
  alphaUsage: 1
  alphaIsTransparency: 1
  spriteTessellationDetail: -1
  textureType: 8
  textureShape: 1
  singleChannelComponent: 0
  maxTextureSizeSet: 0
  compressionQualitySet: 0
  textureFormatSet: 0
  platformSettings:
  - serializedVersion: 3
    buildTarget: DefaultTexturePlatform
    maxTextureSize: 2048
    resizeAlgorithm: 0
    textureFormat: -1
    textureCompression: 0
    compressionQuality: 50
    crunchedCompression: 0
    allowsAlphaSplitting: 0
    overridden: 0
    androidETC2FallbackOverride: 0
    forceMaximumCompressionQuality_BC6H_BC7: 0
  spriteSheet:
    serializedVersion: 2
    sprites: []
    outline: []
    physicsShape: []
    bones: []
    spriteID: {sid}
    internalID: 0
    vertices: []
    indices: 
    edges: []
    weights: []
    secondaryTextures: []
  spritePackingTag: 
  pSDRemoveMatte: 0
  pSDShowRemoveMatteOption: 0
  userData: 
  assetBundleName: 
  assetBundleVariant: 
"""

def stats(c):
    sub = arr[c["top"]:c["top"] + c["h"], c["x"]:c["x"] + c["w"]]
    a = sub[:, :, 3] > 8
    px = sub[:, :, :3][a].astype(np.int16)
    if len(px) == 0:
        return None
    r, g, b = px[:, 0], px[:, 1], px[:, 2]
    v = px.mean(axis=1) / 255.0
    warm = ((r - b > 14) & (r - g > 6)).mean()     # 木/砖：红棕，注意色相 0/360 环绕
    cool = ((b - r > 6)).mean()                      # 冰/蓝灰岩
    dark = (v < 0.12).mean()                         # 洞穴深黑块
    return dict(warm=warm, cool=cool, dark=dark, fill=a.mean(), meanv=v.mean())

def bucket(c, s):
    if s["warm"] >= 0.40:
        return "wood"
    if s["cool"] >= 0.30:
        return "ice"
    if s["dark"] >= 0.70:
        return "cave"
    return "rock"

# 逐个肉眼确认过的 19 个（roi_crops.png 里核对过），其余按启发式 + 尺寸命名
VERIFIED = {
    5: ("wood", "platform"), 17: ("wood", "platform"),
    6: ("wood", "mirror_frame"), 44: ("wood", "mirror_frame"),
    41: ("wood", "crate"), 42: ("wood", "crate"),
    43: ("wood", "brace"), 55: ("wood", "brace"),
    62: ("wood", "fence"), 71: ("wood", "fence"),
    92: ("ice", "crystal"),
    93: ("wood", "column"), 94: ("wood", "column"),
    109: ("wood", "column"), 110: ("wood", "column"),
    107: ("wood", "column_broken"), 108: ("wood", "column_broken"),
    129: ("wood", "wall_brick"), 130: ("wood", "wall_brick"),
}

CONFIRMED = {}

def subtype(c, s, base):
    """启发式条目只用尺寸家族名，语义名只给 VERIFIED 里肉眼确认过的。"""
    w, h = c["w"], c["h"]
    return "tile" if (w == 16 and h == 16) else f'{w}x{h}'

rows = []
for c in items:
    s = stats(c)
    if s is None:
        continue
    if c["id"] in VERIFIED:
        b, st, vfy = *VERIFIED[c["id"]], True
    else:
        b = bucket(c, s)
        st, vfy = subtype(c, s, b), False
    rows.append({**c, "bucket": b, "subtype": st, "verified": vfy,
                 **{k: round(v, 3) for k, v in s.items()}})

rows.sort(key=lambda r: (r["bucket"], r["subtype"], r["top"], r["x"]))
counters = {}
for r in rows:
    key = (r["bucket"], r["subtype"])
    counters[key] = counters.get(key, 0) + 1
    r["name"] = f'pfc_{r["bucket"]}_{r["subtype"]}_{counters[key]:02d}'
    r["unityY"] = H - (r["top"] + r["h"])

# 写文件
for r in rows:
    d = os.path.join(ASSETS, r["bucket"])
    os.makedirs(d, exist_ok=True)
    crop = im.crop((r["x"], r["top"], r["x"] + r["w"], r["top"] + r["h"]))
    p = os.path.join(d, r["name"] + ".png")
    crop.save(p)
    m = os.path.join(d, r["name"] + ".png.meta")
    if not os.path.exists(m):
        open(m, "w", newline="\n").write(
            META_TMPL.format(guid="%032x" % random.getrandbits(128), sid="%032x" % random.getrandbits(128)))

with open(os.path.join(ASSETS, "manifest.csv"), "w", newline="", encoding="utf-8-sig") as f:
    wr = csv.writer(f)
    wr.writerow(["name", "bucket", "subtype", "verified", "size", "src_x", "src_top", "unity_x", "unity_y", "w", "h", "fill", "warm", "cool", "dark"])
    for r in rows:
        wr.writerow([r["name"], r["bucket"], r["subtype"], "yes" if r["verified"] else "no",
                     f'{r["w"]}x{r["h"]}', r["x"], r["top"],
                     r["x"], r["unityY"], r["w"], r["h"], r["fill"], r["warm"], r["cool"], r["dark"]])

json.dump(rows, open(os.path.join(SCRATCH, "organized_rows.json"), "w"), indent=0)
from collections import Counter
print("分类统计:")
for (b, st), c in sorted(Counter((r["bucket"], r["subtype"]) for r in rows).items()):
    print(f"   {b:<7}/{st:<9} {c}")
print("总计:", len(rows), "  输出目录:", ASSETS)

# 每个 bucket 一张校验拼图
for b in sorted({r["bucket"] for r in rows}):
    sel = [r for r in rows if r["bucket"] == b and not (r["w"] == 16 and r["h"] == 16)]
    if not sel:
        continue
    CELL, COLS = 112, 10
    rowsn = (len(sel) + COLS - 1) // COLS
    sheet = Image.new("RGBA", (COLS * CELL, rowsn * (CELL + 14)), (28, 32, 44, 255))
    d = ImageDraw.Draw(sheet)
    for i, r in enumerate(sel):
        crop = im.crop((r["x"], r["top"], r["x"] + r["w"], r["top"] + r["h"]))
        s = max(1, min(3, 96 // max(crop.width, crop.height)))
        crop = crop.resize((crop.width * s, crop.height * s), Image.NEAREST)
        sheet.alpha_composite(crop, ((i % COLS) * CELL + 8, (i // COLS) * (CELL + 14) + 14))
        d.text(((i % COLS) * CELL + 2, (i // COLS) * (CELL + 14) + 2), r["name"][4:], fill=(255, 240, 90, 255))
    sheet.save(os.path.join(SCRATCH, f"check_{b}.png"))
    print("check image:", b, len(sel))

# 总览：整张图集上把每个新文件的位置框出来，方便肉眼核对
COLOR = {"wood": (255, 170, 60), "ice": (90, 210, 255), "rock": (190, 235, 120), "cave": (255, 110, 110)}
S = 2
ov = im.resize((W * S, H * S), Image.NEAREST)
bg = Image.new("RGBA", ov.size, (26, 30, 40, 255))
bg.alpha_composite(ov)
d = ImageDraw.Draw(bg)
for r in rows:
    x0, y0 = r["x"] * S, r["top"] * S
    d.rectangle([x0, y0, x0 + r["w"] * S, y0 + r["h"] * S], outline=COLOR[r["bucket"]] + (255,), width=1)
    d.text((x0 + 2, y0 + 1), r["name"].replace("pfc_", ""), fill=(255, 255, 255, 255))
bg.save(os.path.join(SCRATCH, "overview_annotated.png"))
print("wrote overview_annotated.png", bg.size)

