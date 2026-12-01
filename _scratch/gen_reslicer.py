import json, os

rows = json.load(open(r"D:\unity\项目\Demo\_scratch\organized_rows.json"))
rows.sort(key=lambda r: (r["bucket"], r["name"]))
H = 1024

entries = []
for r in rows:
    y = r["unityY"]
    entries.append(
        f'        E("{r["name"]}", {r["x"]}, {y}, {r["w"]}, {r["h"]}),')

body = "\n".join(entries)

cs = f'''// 把 mainlev_build.png 从「905 个 16x16 碎片」重新切成「213 个整块 Sprite」。
// 数据由 Python 从像素的连通块分析得到，坐标与 Organized/manifest.csv 一致。
// 用法：菜单 Pixel Fantasy Caves / Re-slice mainlev_build (整块切片)。
// 只改 TextureImporter 的 Sprite 列表，不动 PNG 像素；想回退就在 Sprite Editor 里 Slice > Grid 16x16 再 Apply。
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.U2D.Sprites;
using UnityEngine;

public static class ResliceMainlevBuild
{{
    private const string AssetPath = "Assets/Pixel Fantasy Caves/Sliced/mainlev_build.png";

    private struct Slice {{ public string name; public float x, y, w, h; }}

    private static Slice E(string n, float x, float y, float w, float h)
        => new Slice {{ name = n, x = x, y = y, w = w, h = h }};

    private static readonly Slice[] Data = new Slice[]
    {{
{body}
    }};

    [MenuItem("Pixel Fantasy Caves/Re-slice mainlev_build (整块切片)")]
    public static void Run()
    {{
        var importer = AssetImporter.GetAtPath(AssetPath);
        if (importer == null)
        {{
            Debug.LogError($"找不到资源: {{AssetPath}}");
            return;
        }}

        var factory = new SpriteDataProviderFactories();
        factory.Init();
        var dataProvider = factory.GetSpriteEditorDataProviderFromObject(importer);
        if (dataProvider == null)
        {{
            Debug.LogError("该导入器不支持 Sprite 数据。操作已中止。");
            return;
        }}
        dataProvider.InitSpriteEditorDataProvider();

        // 强制的能力检查：缺任何一项都必须中止，否则可能损坏数据
        var editCapability = dataProvider.GetDataProvider<ISpriteFrameEditCapability>();
        if (editCapability == null)
        {{
            Debug.LogError("导入器不支持 Sprite 编辑能力。操作已中止。");
            return;
        }}
        var capability = editCapability.GetEditCapability();
        if (!capability.HasCapability(EEditCapability.CreateAndDeleteSprite) ||
            !capability.HasCapability(EEditCapability.EditSpriteRect) ||
            !capability.HasCapability(EEditCapability.EditSpriteName))
        {{
            Debug.LogError("导入器不支持增删 Sprite / 改 Rect / 改名。操作已中止。");
            return;
        }}

        var spriteRects = new SpriteRect[Data.Length];
        for (int i = 0; i < Data.Length; i++)
        {{
            var d = Data[i];
            spriteRects[i] = new SpriteRect
            {{
                name = d.name,
                rect = new Rect(d.x, d.y, d.w, d.h),
                pivot = new Vector2(0.5f, 0.5f),
                alignment = SpriteAlignment.Center,
                border = Vector4.zero,
            }};
        }}

        dataProvider.SetSpriteRects(spriteRects);
        dataProvider.Apply();
        importer.SaveAndReimport();

        Debug.Log($"mainlev_build.png 已重新切片：{{Data.Length}} 个整块 Sprite（原先 905 个 16x16 碎片）。");
    }}
}}
'''

out = r"D:\unity\项目\Demo\Assets\Pixel Fantasy Caves\Editor\ResliceMainlevBuild.cs"
os.makedirs(os.path.dirname(out), exist_ok=True)
open(out, "w", encoding="utf-8-sig", newline="\r\n").write(cs)
print("wrote", out, len(cs), "bytes,", len(rows), "rects")
