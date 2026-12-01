var sb = new System.Text.StringBuilder();
const string TileDir = "Assets/prefab/Map/Tiles/";
string prefabPath = "Assets/prefab/Map/IceGround.prefab";

// 收集 Tile 资产
var fill = new System.Collections.Generic.List<UnityEngine.Tilemaps.Tile>();
var ice = new System.Collections.Generic.List<UnityEngine.Tilemaps.Tile>();
for (int i = 0; i < 40; i++)
{
    var t = UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.Tilemaps.Tile>(TileDir + "t_fill_" + i.ToString("00") + ".asset");
    if (t != null) fill.Add(t);
    var u = UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.Tilemaps.Tile>(TileDir + "t_ice_" + i.ToString("00") + ".asset");
    if (u != null) ice.Add(u);
}
if (fill.Count == 0 || ice.Count == 0) return "ABORT: fill=" + fill.Count + " ice=" + ice.Count;
sb.Append("fillTiles=" + fill.Count + " iceTiles=" + ice.Count + "; ");

const int W = 24, H = 4;

// 临时建在场景里（存完 prefab 立刻删掉，不保存你的场景）
var root = new GameObject("IceGround");
var grid = root.AddComponent<Grid>();
grid.cellSize = new Vector3(1f, 1f, 0f);
grid.cellLayout = GridLayout.CellLayout.Rectangle;

var tmGo = new GameObject("Ground", typeof(UnityEngine.Tilemaps.Tilemap), typeof(UnityEngine.Tilemaps.TilemapRenderer));
tmGo.transform.SetParent(root.transform, false);
var tm = tmGo.GetComponent<UnityEngine.Tilemaps.Tilemap>();
var rend = tmGo.GetComponent<UnityEngine.Tilemaps.TilemapRenderer>();
rend.sortingLayerName = "Ground";
rend.mode = UnityEngine.Tilemaps.TilemapRenderer.Mode.Chunk;

var rng = new System.Random(4242);
int painted = 0;
for (int x = 0; x < W; x++)
{
    // 顶行 = 冰面表层；下面 = 实心岩填充（随机变体，避免一眼看出重复）
    tm.SetTile(new Vector3Int(x, H - 1, 0), ice[rng.Next(ice.Count)]); painted++;
    for (int y = 0; y < H - 1; y++) { tm.SetTile(new Vector3Int(x, y, 0), fill[rng.Next(fill.Count)]); painted++; }
}
tmGo.AddComponent<UnityEngine.Tilemaps.TilemapCollider2D>();
var rb = tmGo.AddComponent<Rigidbody2D>();
rb.bodyType = RigidbodyType2D.Static;

var pf = UnityEditor.PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
string saved = pf == null ? "FAILED" : "ok";
UnityEngine.Object.DestroyImmediate(root);
UnityEditor.AssetDatabase.SaveAssets();
UnityEditor.AssetDatabase.Refresh();
sb.Append("saved=" + saved + " painted=" + painted + "; ");

// 复验：从磁盘重新加载 prefab 检查内容
var check = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
if (check != null)
{
    var ctm = check.GetComponentInChildren<UnityEngine.Tilemaps.Tilemap>();
    var rend2 = check.GetComponentInChildren<UnityEngine.Tilemaps.TilemapRenderer>();
    sb.Append("VERIFY bounds=" + ctm.cellBounds + " usedTiles=" + ctm.GetUsedTilesCount() +
              " layer=" + rend2.sortingLayerName +
              " collider=" + (check.GetComponentInChildren<UnityEngine.Tilemaps.TilemapCollider2D>() != null) +
              " rigid=" + (check.GetComponentInChildren<Rigidbody2D>() != null) +
              " grid=" + (check.GetComponent<Grid>() != null));
}
return sb.ToString();
