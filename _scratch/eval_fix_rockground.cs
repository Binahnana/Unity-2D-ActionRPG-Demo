var sb = new System.Text.StringBuilder();
const string Root = "Assets/Pixel Fantasy Caves/";
const string MapDir = "Assets/prefab/Map/";
const string TileDir = MapDir + "Tiles/";

var sprites = new System.Collections.Generic.Dictionary<string, Sprite>();
foreach (var o in UnityEditor.AssetDatabase.LoadAllAssetsAtPath(Root + "Sliced/mainlev_build.png"))
{
    var s = o as Sprite;
    if (s != null && !sprites.ContainsKey(s.name)) sprites[s.name] = s;
}

var byRole = new System.Collections.Generic.Dictionary<string, System.Collections.Generic.List<UnityEngine.Tilemaps.Tile>>();
foreach (var line in System.IO.File.ReadAllLines("_scratch/TileRoles.csv"))
{
    var f = line.Split(',');
    if (f.Length < 3 || f[0] == "sprite") continue;
    string assetPath = TileDir + "t_" + f[1] + "_" + f[2] + "_";
    // 按前缀找回已建好的 Tile 资产
    foreach (var guid in UnityEditor.AssetDatabase.FindAssets("t:Tile", new[] { TileDir }))
    {
        string p = "Assets/" + UnityEditor.AssetDatabase.GUIDToAssetPath(guid);
        if (!p.StartsWith(assetPath)) continue;
        var t = UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.Tilemaps.Tile>(p);
        if (t == null || t.sprite == null || t.sprite.name != f[0]) continue;
        System.Collections.Generic.List<UnityEngine.Tilemaps.Tile> l;
        string key = f[1] + "|" + f[2];
        if (!byRole.TryGetValue(key, out l)) { l = new System.Collections.Generic.List<UnityEngine.Tilemaps.Tile>(); byRole[key] = l; }
        if (!l.Contains(t)) l.Add(t);
    }
}
sb.Append("groups=" + byRole.Count + "; ");

UnityEngine.Random.InitState(991);
System.Func<string, string, string, UnityEngine.Tilemaps.Tile> pick = (primary, fallback, role) =>
{
    System.Collections.Generic.List<UnityEngine.Tilemaps.Tile> l;
    if (byRole.TryGetValue(primary + "|" + role, out l) && l.Count > 0) return l[UnityEngine.Random.Range(0, l.Count)];
    if (byRole.TryGetValue(fallback + "|" + role, out l) && l.Count > 0) return l[UnityEngine.Random.Range(0, l.Count)];
    return null;
};

int W = 28, H = 6;
string prefabName = "RockGround";
var old = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>(MapDir + prefabName + ".prefab");
if (old != null) UnityEditor.AssetDatabase.DeleteAsset(MapDir + prefabName + ".prefab");

var root = new GameObject(prefabName);
root.AddComponent<Grid>().cellSize = new Vector3(1f, 1f, 0f);
var tmGo = new GameObject("Ground", typeof(UnityEngine.Tilemaps.Tilemap), typeof(UnityEngine.Tilemaps.TilemapRenderer));
tmGo.transform.SetParent(root.transform, false);
var tm = tmGo.GetComponent<UnityEngine.Tilemaps.Tilemap>();
var rend = tmGo.GetComponent<UnityEngine.Tilemaps.TilemapRenderer>();
rend.sortingLayerName = "Ground";
rend.mode = UnityEngine.Tilemaps.TilemapRenderer.Mode.Chunk;

int n = 0, holes = 0;
for (int x = 0; x < W; x++)
    for (int y = 0; y < H; y++)
    {
        bool left = x == 0, right = x == W - 1, top = y == H - 1, bottom = y == 0;
        UnityEngine.Tilemaps.Tile t = null;
        if (top)
        {
            t = pick("warm", "cold", "accent_top") ?? pick("warm", "cold", "slope") ?? pick("warm", "cold", "interior");
            // 顶面大部分还是用暖色内部件，点缀只占一部分
            if (UnityEngine.Random.value < 0.72f) t = pick("warm", "cold", "interior") ?? t;
        }
        else if (bottom && left) t = pick("cold", "cold", "corner_bl") ?? pick("cold", "cold", "edge_bottom");
        else if (bottom && right) t = pick("cold", "cold", "corner_br") ?? pick("cold", "cold", "edge_bottom");
        else if (bottom) t = pick("cold", "warm", "edge_bottom") ?? pick("cold", "warm", "interior");
        else if (left) t = pick("cold", "warm", "edge_left") ?? pick("cold", "warm", "interior");
        else if (right) t = pick("cold", "warm", "edge_right") ?? pick("cold", "warm", "interior");
        else t = pick("warm", "cold", "interior");
        if (t == null) { holes++; continue; }
        tm.SetTile(new Vector3Int(x, y, 0), t); n++;
    }
// 顶面每隔几格压一块亮色岩石
for (int x = 3; x < W - 2; x += 7)
{
    var a = pick("warm", "cold", "accent_top");
    if (a != null) tm.SetTile(new Vector3Int(x, H - 1, 0), a);
}
tmGo.AddComponent<UnityEngine.Tilemaps.TilemapCollider2D>();
tmGo.AddComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Static;

var pf = UnityEditor.PrefabUtility.SaveAsPrefabAsset(root, MapDir + prefabName + ".prefab");
string res = pf == null ? "SAVE_FAILED" : ("cells=" + n + "/" + (W * H) + " holes=" + holes + " used=" + tm.GetUsedTilesCount());
UnityEngine.Object.DestroyImmediate(root);
UnityEditor.AssetDatabase.SaveAssets();
UnityEditor.AssetDatabase.Refresh();
return "RockGround " + res;
