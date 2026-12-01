import json, os

rows = json.load(open(r"D:\unity\项目\Demo\_scratch\organized_rows.json", encoding="utf-8"))
by_name = {r["name"]: r for r in rows}

def path(name):
    r = by_name[name]
    return f'Assets/Pixel Fantasy Caves/Organized/{r["bucket"]}/{name}.png'

# --- 地形格：实心深棕岩石做填充，白顶冰面做地表，灰色岩石做点缀
fill = [n for n, r in by_name.items()
        if r["w"] == 16 and r["h"] == 16 and r["fill"] >= 0.99 and r["warm"] >= 0.16]
ice = [n for n, r in by_name.items()
       if r["w"] == 16 and r["h"] == 16 and r["cool"] >= 0.50]
rock = [n for n, r in by_name.items()
        if r["w"] == 16 and r["h"] == 16 and 0.10 <= r["cool"] < 0.35 and r["fill"] >= 0.95]
fill.sort(); ice.sort(); rock.sort()
print("fill", len(fill), fill[:6])
print("ice ", len(ice), ice)
print("rock", len(rock), rock[:8])

# --- 道具：肉眼核对过的那些整块
props = {
    "platform": [f"pfc_wood_platform_{i:02d}" for i in (1, 2)],
    "crate":    [f"pfc_wood_crate_{i:02d}" for i in (1, 2)],
    "brace":    [f"pfc_wood_brace_{i:02d}" for i in (1, 2)],
    "fence":    [f"pfc_wood_fence_{i:02d}" for i in (1, 2)],
    "mirror":   [f"pfc_wood_mirror_frame_{i:02d}" for i in (1, 2)],
    "column":   [f"pfc_wood_column_{i:02d}" for i in (1, 2, 3, 4)],
    "colbroke": [f"pfc_wood_column_broken_{i:02d}" for i in (1, 2)],
    "brick":    [f"pfc_wood_wall_brick_{i:02d}" for i in (1, 2)],
    "crystal":  ["pfc_ice_crystal_01"],
}
# 冰锥/钟乳石：细长的（宽<=32、高>=40），这批在启发式里落进了 ice 和 rock 两个桶
ice_spikes = [n for n, r in by_name.items()
              if r["w"] <= 32 and r["h"] >= 40 and r["bucket"] in ("ice", "rock")][:8]
rubble = [n for n, r in by_name.items()
          if r["bucket"] == "wood" and r["h"] == 32 and 38 <= r["w"] <= 84][:8]
print("spikes", ice_spikes)
print("rubble", rubble)

missing = [n for v in props.values() for n in v if n not in by_name]
assert not missing, missing

def arr(items, indent="        "):
    return ("\n" + indent).join('"' + path(n) + '",' for n in items)

cs = f'''// 一键拼出洞穴演示场景：地形 Tilemap + 碰撞 + 背景视差 + 整块道具摆放。
// 用法：菜单 Pixel Fantasy Caves / Build Cave Level (一键拼场景)
// 只新建 Assets/Pixel Fantasy Caves/Demo/ 下的资源和 CaveLevel.unity，不覆盖你现有场景。
// 唯一会改到旧资源的地方：把 background1~4b.png 的导入设置改成 PPU 16 / Point / 不压缩（脚本里会打日志）。
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.Tilemaps;

public static class BuildCaveLevel
{{
    const string DemoDir = "Assets/Pixel Fantasy Caves/Demo";
    const string TileDir = DemoDir + "/Tiles";
    const string ScenePath = DemoDir + "/CaveLevel.unity";
    const string PalettePath = DemoDir + "/CavePalette.prefab";

    // 地表填充格（实心深棕岩石）
    static readonly string[] FillPaths = {{
{arr(fill)}
    }};
    // 地表白顶冰面格
    static readonly string[] IcePaths = {{
{arr(ice)}
    }};
    // 灰色岩石点缀格
    static readonly string[] RockPaths = {{
{arr(rock)}
    }};

    static readonly Dictionary<string, string[]> PropPaths = new Dictionary<string, string[]>
    {{
        {{ "platform", new string[] {{ {arr(props["platform"], "")} }} }},
        {{ "crate",    new string[] {{ {arr(props["crate"], "")} }} }},
        {{ "brace",    new string[] {{ {arr(props["brace"], "")} }} }},
        {{ "fence",    new string[] {{ {arr(props["fence"], "")} }} }},
        {{ "mirror",   new string[] {{ {arr(props["mirror"], "")} }} }},
        {{ "column",   new string[] {{ {arr(props["column"], "")} }} }},
        {{ "colbroke", new string[] {{ {arr(props["colbroke"], "")} }} }},
        {{ "brick",    new string[] {{ {arr(props["brick"], "")} }} }},
        {{ "crystal",  new string[] {{ {arr(props["crystal"], "")} }} }},
        {{ "spike",    new string[] {{ {arr(ice_spikes, "")} }} }},
        {{ "rubble",   new string[] {{ {arr(rubble, "")} }} }},
    }};

    const int W = 64, H = 22;

    [MenuItem("Pixel Fantasy Caves/Build Cave Level (一键拼场景)")]
    public static void Run()
    {{
        // 会新建场景，先确认当前场景的未保存改动不会被丢掉
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
        {{
            Debug.Log("已取消：你选择不保存当前场景，生成中止。");
            return;
        }}

        Directory.CreateDirectory(TileDir);
        AssetDatabase.Refresh();

        EnsureSortingLayers();
        FixBackgroundImportSettings();

        var fillTiles = BuildTiles(FillPaths, "fill");
        var iceTiles = BuildTiles(IcePaths, "ice");
        var rockTiles = BuildTiles(RockPaths, "rock");

        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        SetupCameraAndLight();
        BuildBackgrounds();

        var gridGo = new GameObject("Grid");
        var grid = gridGo.AddComponent<Grid>();
        grid.cellSize = new Vector3(1f, 1f, 0f);
        grid.cellLayout = GridLayout.CellLayout.Rectangle;
        gridGo.transform.position = Vector3.zero;

        var groundGo = new GameObject("Ground", typeof(Tilemap), typeof(TilemapRenderer));
        groundGo.transform.SetParent(gridGo.transform, false);
        var ground = groundGo.GetComponent<Tilemap>();
        var groundRenderer = groundGo.GetComponent<TilemapRenderer>();
        groundRenderer.sortingLayerName = "Ground";
        groundRenderer.mode = TilemapRenderer.Mode.Chunk;

        PaintTerrain(ground, fillTiles, iceTiles, rockTiles);

        var col = groundGo.AddComponent<TilemapCollider2D>();
        var rb = groundGo.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Static;

        BuildPalette(grid, ground, fillTiles, iceTiles, rockTiles);

        var propsRoot = new GameObject("Props");
        propsRoot.transform.SetParent(gridGo.transform, false);
        PlaceProps(propsRoot, ground);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, ScenePath);
        AssetDatabase.SaveAssets();

        Debug.Log($"洞穴场景已生成: {{ScenePath}}\\n" +
                  $"  地形格 {{fillTiles.Length + iceTiles.Length + rockTiles.Length}} 种 / 道具 " +
                  $"{{propsRoot.transform.childCount}} 个 / 调色板 {{PalettePath}}\\n" +
                  "  想继续手刷：Window > 2D > Tile Palette 里选 CavePalette。");
    }}

    // ---- 地形布局（格子坐标，原点在左下角地板）----
    static void PaintTerrain(Tilemap t, Tile[] fill, Tile[] ice, Tile[] rock)
    {{
        var rng = new System.Random(20261029);

        void Rect(int x0, int y0, int x1, int y1, Tile[] set)
        {{
            for (int x = x0; x <= x1; x++)
                for (int y = y0; y <= y1; y++)
                    t.SetTile(new Vector3Int(x, y, 0), set[rng.Next(set.Length)]);
        }}

        // 天花板 + 两侧岩壁 + 地板
        Rect(0, H - 2, W - 1, H - 1, fill);
        Rect(0, 0, 1, H - 1, fill);
        Rect(W - 2, 0, W - 1, H - 1, fill);
        Rect(2, 0, W - 3, 3, fill);

        // 天花板下垂的岩瘤
        foreach (var cx in new[] {{ 6, 17, 30, 43, 55 }})
            Rect(cx, H - 3, cx + 2, H - 3, fill);

        // 地板表面：一段结冰、一段裸岩
        Rect(2, 4, 13, 4, ice);
        Rect(20, 4, 31, 4, ice);
        Rect(40, 4, W - 3, 4, ice);
        Rect(14, 4, 19, 4, fill);
        Rect(32, 4, 39, 4, fill);

        // 中间两个平台岛
        Rect(16, 10, 24, 11, fill);
        Rect(16, 12, 24, 12, ice);
        Rect(38, 14, 47, 15, fill);
        Rect(38, 16, 47, 16, ice);

        // 深坑（把地板挖穿，露出下方）
        for (int x = 33; x <= 36; x++)
            for (int y = 0; y <= 3; y++)
                t.SetTile(new Vector3Int(x, y, 0), null);

        // 岩石点缀
        foreach (var p in new[] {{ new Vector2Int(9, 5), new Vector2Int(10, 5), new Vector2Int(27, 5),
                                   new Vector2Int(28, 5), new Vector2Int(49, 5), new Vector2Int(50, 5),
                                   new Vector2Int(21, 13), new Vector2Int(44, 17) }})
            t.SetTile(new Vector3Int(p.x, p.y, 0), rock[rng.Next(rock.Length)]);
    }}

    // ---- 整块道具摆放：(类型, 横向落在第几格, 底边所在的 y 高度)
    // 地面表层 tile 占 row 0..4，所以站在地上 = y 5；岛1 顶面 y 13；岛2 顶面 y 17；天花板下垂岩瘤底边 y 19
    static readonly (string kind, int cell, float y)[] Layout = new[]
    {{
        ("crate", 5, 5f), ("crate", 6, 5f), ("crate", 52, 5f),
        ("brace", 35, 5f), ("fence", 14, 5f), ("fence", 38, 5f),
        ("mirror", 4, 5f), ("mirror", 60, 5f),
        ("column", 12, 5f), ("column", 30, 5f), ("column", 50, 5f),
        ("brick", 26, 5f), ("brick", 57, 5f),
        ("rubble", 11, 5f), ("rubble", 34, 5f), ("rubble", 48, 5f), ("rubble", 58, 5f),
        ("crystal", 7, 5f),
        ("platform", 11, 8f), ("platform", 41, 11f),
        ("brace", 22, 13f), ("colbroke", 18, 13f),
        ("crystal", 43, 17f), ("rubble", 44, 17f), ("brace", 46, 17f),
        ("spike", 6, 19f), ("spike", 17, 19f), ("spike", 30, 19f),
        ("spike", 43, 19f), ("spike", 55, 19f),
    }};

    static void PlaceProps(GameObject root, Tilemap ground)
    {{
        var rng = new System.Random(777);
        foreach (var item in Layout)
        {{
            var options = PropPaths[item.kind];
            var assetPath = options[rng.Next(options.Length)];
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
            if (sprite == null)
            {{
                Debug.LogWarning($"找不到 Sprite: {{assetPath}}");
                continue;
            }}
            var go = new GameObject($"{{item.kind}}_{{sprite.name}}");
            go.transform.SetParent(root.transform, false);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingLayerName = "Props";
            sr.sortingOrder = Mathf.RoundToInt(item.y);

            // 物体中心对齐到该格中线；底边贴在 y 上（冰锥反过来，顶边贴住天花板往下垂）
            float cx = item.cell + 0.5f;
            float halfH = sprite.bounds.size.y * 0.5f;
            float cy = item.kind == "spike" ? item.y - halfH : item.y + halfH;
            go.transform.position = new Vector3(cx, cy, 0f);
        }}
    }}

    static Tile[] BuildTiles(string[] paths, string prefix)
    {{
        var list = new List<Tile>(paths.Length);
        for (int i = 0; i < paths.Length; i++)
        {{
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(paths[i]);
            if (sprite == null)
            {{
                Debug.LogWarning($"跳过，Sprite 不存在: {{paths[i]}}");
                continue;
            }}
            string assetPath = $"{{TileDir}}/t_{{prefix}}_{{i:00}}.asset";
            var tile = AssetDatabase.LoadAssetAtPath<Tile>(assetPath);
            if (tile == null)
            {{
                tile = ScriptableObject.CreateInstance<Tile>();
                AssetDatabase.CreateAsset(tile, assetPath);
            }}
            tile.name = $"t_{{prefix}}_{{i:00}}";
            tile.sprite = sprite;
            tile.color = Color.white;
            tile.colliderType = Tile.ColliderType.None;
            EditorUtility.SetDirty(tile);
            list.Add(tile);
        }}
        return list.ToArray();
    }}

    static void BuildPalette(Grid grid, Tilemap ground, Tile[] fill, Tile[] ice, Tile[] rock)
    {{
        var palGo = new GameObject("CavePalette");
        var palGrid = palGo.AddComponent<Grid>();
        palGrid.cellSize = new Vector3(1f, 1f, 0f);

        var palMapGo = new GameObject("Tilemap", typeof(Tilemap), typeof(TilemapRenderer));
        palMapGo.transform.SetParent(palGo.transform, false);
        var palMap = palMapGo.GetComponent<Tilemap>();
        var palRenderer = palMapGo.GetComponent<TilemapRenderer>();
        palRenderer.mode = TilemapRenderer.Mode.Individual;
        palRenderer.sortingLayerName = "Ground";

        int x = 0;
        foreach (var set in new[] {{ fill, ice, rock }})
            foreach (var tile in set)
            {{
                palMap.SetTile(new Vector3Int(x, 0, 0), tile);
                x++;
            }}

        PrefabUtility.SaveAsPrefabAsset(palGo, PalettePath);
        UnityEngine.Object.DestroyImmediate(palGo);
    }}

    static void SetupCameraAndLight()
    {{
        var camGo = new GameObject("Main Camera");
        camGo.tag = "MainCamera";
        var cam = camGo.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = 6f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.035f, 0.04f, 0.06f, 1f);
        camGo.transform.position = new Vector3(W * 0.5f, H * 0.5f, -10f);

        // 本工程 UniversalRP.asset 的渲染器列表里只有 Renderer2D（默认索引 0），
        // 且 QualitySettings 各等级都指向该 URP 资产，所以新建相机会自动走 2D Renderer，
        // 这里不需要（也没法）再指派：UniversalAdditionalCameraData.scriptableRenderer 是只读的。
        camGo.AddComponent<UniversalAdditionalCameraData>();

        var lightGo = new GameObject("Global Light 2D");
        var light = lightGo.AddComponent<Light2D>();
        light.lightType = Light2D.LightType.Global;
        light.intensity = 1.0f;
        light.color = Color.white;
    }}

    static void BuildBackgrounds()
    {{
        string[] names = {{ "background1", "background2", "background3", "background4a", "background4b" }};
        var root = new GameObject("Background");
        float[] factors = {{ 0.10f, 0.22f, 0.36f, 0.52f, 0.70f }};

        for (int i = 0; i < names.Length; i++)
        {{
            string p = $"Assets/Pixel Fantasy Caves/{{names[i]}}.png";
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(p);
            if (sprite == null)
            {{
                Debug.LogWarning($"背景缺失: {{p}}");
                continue;
            }}
            var go = new GameObject(names[i]);
            go.transform.SetParent(root.transform, false);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingLayerName = "Background";
            sr.sortingOrder = i;
            go.transform.position = new Vector3(W * 0.5f, H * 0.5f, -1f - i);
            go.AddComponent<ParallaxLayer>().factor = factors[i];
        }}
    }}

    static void FixBackgroundImportSettings()
    {{
        string[] names = {{ "background1", "background2", "background3", "background4a", "background4b" }};
        foreach (var n in names)
        {{
            string p = $"Assets/Pixel Fantasy Caves/{{n}}.png";
            var importer = AssetImporter.GetAtPath(p) as TextureImporter;
            if (importer == null) continue;
            if (importer.spritePixelsPerUnit == 16f && importer.filterMode == FilterMode.Point) continue;
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = 16f;
            importer.filterMode = FilterMode.Point;
            importer.mipmapEnabled = false;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.SaveAndReimport();
            Debug.Log($"已修正背景导入设置: {{n}}.png -> PPU 16 / Point");
        }}
    }}

    static void EnsureSortingLayers()
    {{
        string[] wanted = {{ "Background", "Ground", "Props", "Player", "Front" }};
        var tagManager = new SerializedObject(
            AssetDatabase.LoadMainAssetAtPath("ProjectSettings/TagManager.asset"));
        var layers = tagManager.FindProperty("sortingLayers");
        var existing = new List<string>();
        for (int i = 0; i < layers.arraySize; i++)
            existing.Add(layers.GetArrayElementAtIndex(i).FindPropertyRelative("name").stringValue);

        foreach (var name in wanted)
        {{
            if (existing.Contains(name)) continue;
            int idx = layers.arraySize;
            layers.InsertArrayElementAtIndex(idx);
            layers.GetArrayElementAtIndex(idx).FindPropertyRelative("name").stringValue = name;
        }}
        tagManager.ApplyModifiedProperties();
    }}
}}
'''

out = r"D:\unity\项目\Demo\Assets\Pixel Fantasy Caves\Editor\BuildCaveLevel.cs"
open(out, "w", encoding="utf-8-sig", newline="\r\n").write(cs)
print("wrote", out, len(cs), "bytes")

# 运行时组件（不是 Editor 脚本，放主目录）
runtime = r"D:\unity\项目\Demo\Assets\Pixel Fantasy Caves\Demo\ParallaxLayer.cs"
os.makedirs(os.path.dirname(runtime), exist_ok=True)
open(runtime, "w", encoding="utf-8-sig", newline="\r\n").write('''// 极简视差层：按 factor 跟随相机做反向偏移。factor 越小越远、动得越慢。
// 挂在背景 SpriteRenderer 物体上即可；不需要就整层删掉，不影响地形。
using UnityEngine;

public class ParallaxLayer : MonoBehaviour
{
    public float factor = 0.3f;
    [Tooltip("相对相机的基准偏移，保持初始构图")]
    public Vector3 baseOffset;

    Transform _t;
    Camera _cam;

    void Awake()
    {
        _t = transform;
        baseOffset = _t.localPosition;
    }

    void LateUpdate()
    {
        if (_cam == null) _cam = Camera.main;
        if (_cam == null) return;

        Vector3 camPos = _cam.transform.position;
        _t.position = new Vector3(
            camPos.x * factor + baseOffset.x,
            camPos.y * factor + baseOffset.y,
            _t.position.z);
    }
}
''')
print("wrote", runtime)

