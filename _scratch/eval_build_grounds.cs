var sb = new System.Text.StringBuilder();
const string Root = "Assets/Pixel Fantasy Caves/";
const string MapDir = "Assets/prefab/Map/";
const string TileDir = MapDir + "Tiles/";
var inv = System.Globalization.CultureInfo.InvariantCulture;

// 图集 sprite 索引
var sprites = new System.Collections.Generic.Dictionary<string, Sprite>();
foreach (var o in UnityEditor.AssetDatabase.LoadAllAssetsAtPath(Root + "Sliced/mainlev_build.png"))
{
    var s = o as Sprite;
    if (s != null && !sprites.ContainsKey(s.name)) sprites[s.name] = s;
}

// 角色表 -> Tile 资产
var byRole = new System.Collections.Generic.Dictionary<string, System.Collections.Generic.List<UnityEngine.Tilemaps.Tile>>();
int madeTiles = 0;
foreach (var line in System.IO.File.ReadAllLines("_scratch/TileRoles.csv"))
{
    var f = line.Split(',');
    if (f.Length < 3 || f[0] == "sprite") continue;
    Sprite sp;
    if (!sprites.TryGetValue(f[0], out sp)) { sb.Append("MISS " + f[0] + "; "); continue; }
    string key = f[1] + "|" + f[2];
    string assetPath = TileDir + "t_" + f[1] + "_" + f[2] + "_" + madeTiles + ".asset";
    var tile = ScriptableObject.CreateInstance<UnityEngine.Tilemaps.Tile>();
    tile.sprite = sp; tile.color = Color.white; tile.colliderType = UnityEngine.Tilemaps.Tile.ColliderType.None;
    UnityEditor.AssetDatabase.CreateAsset(tile, assetPath);
    System.Collections.Generic.List<UnityEngine.Tilemaps.Tile> list;
    if (!byRole.TryGetValue(key, out list)) { list = new System.Collections.Generic.List<UnityEngine.Tilemaps.Tile>(); byRole[key] = list; }
    list.Add(tile);
    madeTiles++;
}
UnityEditor.AssetDatabase.SaveAssets();
sb.Append("roleTiles=" + madeTiles + " groups=" + byRole.Count + "; ");

System.Func<string, string, UnityEngine.Tilemaps.Tile> pick = (mat, role) =>
{
    System.Collections.Generic.List<UnityEngine.Tilemaps.Tile> l;
    if (!byRole.TryGetValue(mat + "|" + role, out l) || l.Count == 0) return null;
    return l[UnityEngine.Random.Range(0, l.Count)];
};

// 建一块地面：四边用对应方向的边缘件，内部用 interior
System.Func<string, string, string, int, int, string> build = (mat, surfaceRole, prefabName, W, H) =>
{
    var old = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>(MapDir + prefabName + ".prefab");
    if (old != null) UnityEditor.AssetDatabase.DeleteAsset(MapDir + prefabName + ".prefab");

    UnityEngine.Random.InitState(77 + W * 31 + H);
    var root = new GameObject(prefabName);
    var grid = root.AddComponent<Grid>();
    grid.cellSize = new Vector3(1f, 1f, 0f);
    grid.cellLayout = GridLayout.CellLayout.Rectangle;

    var tmGo = new GameObject("Ground", typeof(UnityEngine.Tilemaps.Tilemap), typeof(UnityEngine.Tilemaps.TilemapRenderer));
    tmGo.transform.SetParent(root.transform, false);
    var tm = tmGo.GetComponent<UnityEngine.Tilemaps.Tilemap>();
    var rend = tmGo.GetComponent<UnityEngine.Tilemaps.TilemapRenderer>();
    rend.sortingLayerName = "Ground";
    rend.mode = UnityEngine.Tilemaps.TilemapRenderer.Mode.Chunk;

    int n = 0;
    for (int x = 0; x < W; x++)
        for (int y = 0; y < H; y++)
        {
            bool left = x == 0, right = x == W - 1, top = y == H - 1, bottom = y == 0;
            UnityEngine.Tilemaps.Tile t = null;
            if (top) t = pick(mat, surfaceRole) ?? pick(mat, "interior");
            else if (bottom && left) t = pick(mat, "corner_bl") ?? pick(mat, "edge_bottom");
            else if (bottom && right) t = pick(mat, "corner_br") ?? pick(mat, "edge_bottom");
            else if (bottom) t = pick(mat, "edge_bottom") ?? pick(mat, "interior");
            else if (left) t = pick(mat, "edge_left") ?? pick(mat, "interior");
            else if (right) t = pick(mat, "edge_right") ?? pick(mat, "interior");
            else t = pick(mat, "interior");
            if (t == null) continue;
            tm.SetTile(new Vector3Int(x, y, 0), t); n++;
        }
    // 顶面每隔几格压一块亮色岩石点缀
    for (int x = 3; x < W - 2; x += 7)
    {
        var a = pick(mat, "accent_top");
        if (a != null) tm.SetTile(new Vector3Int(x, H - 1, 0), a);
    }

    tmGo.AddComponent<UnityEngine.Tilemaps.TilemapCollider2D>();
    tmGo.AddComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Static;

    var pf = UnityEditor.PrefabUtility.SaveAsPrefabAsset(root, MapDir + prefabName + ".prefab");
    string res = pf == null ? "SAVE_FAILED" : ("cells=" + n + " used=" + tm.GetUsedTilesCount());
    UnityEngine.Object.DestroyImmediate(root);
    return prefabName + "(" + res + ") ";
};

string r1 = build("cold", "surface_ice", "IceGround", 28, 6);
string r2 = build("warm", "interior", "RockGround", 28, 6);

UnityEditor.AssetDatabase.SaveAssets();
UnityEditor.AssetDatabase.Refresh();
sb.Append(r1).Append(r2);
sb.Append("| roles: ");
foreach (var k in byRole.Keys) sb.Append(k + "=" + byRole[k].Count + " ");
return sb.ToString();
