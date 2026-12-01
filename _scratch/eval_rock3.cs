var sb = new System.Text.StringBuilder();
const string MapDir = "Assets/prefab/Map/";
const string TileDir = MapDir + "Tiles/";

var byRole = new System.Collections.Generic.Dictionary<string, System.Collections.Generic.List<UnityEngine.Tilemaps.Tile>>();
int idx = -1;
foreach (var line in System.IO.File.ReadAllLines("_scratch/TileRoles.csv"))
{
    var f = line.Split(',');
    if (f.Length < 3 || f[0] == "sprite") continue;
    idx++;
    var t = UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.Tilemaps.Tile>(TileDir + "t_" + f[1] + "_" + f[2] + "_" + idx + ".asset");
    if (t == null) continue;
    string key = f[1] + "|" + f[2];
    System.Collections.Generic.List<UnityEngine.Tilemaps.Tile> l;
    if (!byRole.TryGetValue(key, out l)) { l = new System.Collections.Generic.List<UnityEngine.Tilemaps.Tile>(); byRole[key] = l; }
    l.Add(t);
}

UnityEngine.Random.InitState(2026);
System.Func<string, string, string, UnityEngine.Tilemaps.Tile> pick = (a, b, role) =>
{
    System.Collections.Generic.List<UnityEngine.Tilemaps.Tile> l;
    if (byRole.TryGetValue(a + "|" + role, out l) && l.Count > 0) return l[UnityEngine.Random.Range(0, l.Count)];
    if (byRole.TryGetValue(b + "|" + role, out l) && l.Count > 0) return l[UnityEngine.Random.Range(0, l.Count)];
    return null;
};

int W = 28, H = 6;
var old = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>(MapDir + "RockGround.prefab");
if (old != null) UnityEditor.AssetDatabase.DeleteAsset(MapDir + "RockGround.prefab");

var root = new GameObject("RockGround");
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
        bool bottom = y == 0, top = y == H - 1, left = x == 0, right = x == W - 1;
        UnityEngine.Tilemaps.Tile t;
        if (bottom && left) t = pick("cold", "warm", "corner_bl") ?? pick("warm", "cold", "interior");
        else if (bottom && right) t = pick("cold", "warm", "corner_br") ?? pick("warm", "cold", "interior");
        else if (bottom) t = pick("cold", "warm", "edge_bottom") ?? pick("warm", "cold", "interior");
        else if (top)
        {
            t = pick("warm", "cold", "interior");
            if (UnityEngine.Random.value < 0.30f) t = pick("warm", "cold", "accent_top") ?? t;
        }
        else t = pick("warm", "cold", "interior");   // 侧面：暖色内部件（会被相邻 tile 埋住）
        if (t == null) { holes++; continue; }
        tm.SetTile(new Vector3Int(x, y, 0), t); n++;
    }
for (int x = 3; x < W - 2; x += 7)
{
    var a = pick("warm", "cold", "accent_top");
    if (a != null) tm.SetTile(new Vector3Int(x, H - 1, 0), a);
}
tmGo.AddComponent<UnityEngine.Tilemaps.TilemapCollider2D>();
tmGo.AddComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Static;
var pf = UnityEditor.PrefabUtility.SaveAsPrefabAsset(root, MapDir + "RockGround.prefab");
string res = pf == null ? "SAVE_FAILED" : ("cells=" + n + "/" + (W * H) + " holes=" + holes + " used=" + tm.GetUsedTilesCount());
UnityEngine.Object.DestroyImmediate(root);

// 摆预览：冰面 + 岩石 两块叠着看
var ig = GameObject.Find("IceGround");
float px = ig != null ? ig.transform.position.x : 0f;
float py = ig != null ? ig.transform.position.y : 0f;
var inst = (GameObject)UnityEditor.PrefabUtility.InstantiatePrefab(pf);
inst.name = "__preview_rock";
inst.transform.position = new Vector3(px, py - 9f, 0f);
var cam = Camera.main;
UnityEditor.EditorPrefs.SetString("tmp_cam", cam.transform.position.x + "," + cam.transform.position.y + "," + cam.transform.position.z + "|" + cam.orthographicSize);
cam.transform.position = new Vector3(px + 14f, (py + inst.transform.position.y) / 2f, -10f);
cam.orthographicSize = 12f;
UnityEditor.EditorApplication.QueuePlayerLoopUpdate();
UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
return "RockGround " + res;
