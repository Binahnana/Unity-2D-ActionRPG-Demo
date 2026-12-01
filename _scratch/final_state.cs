var sb = new System.Text.StringBuilder();
var player = GameObject.Find("Player");
var rb = player.GetComponent<Rigidbody2D>();
var script = player.GetComponent<MonoBehaviour>();
sb.Append("Player pos=" + player.transform.position + " 脚本启用=" + (script == null ? "?" : script.enabled.ToString()) +
          " 材质=" + (player.GetComponent<Collider2D>().sharedMaterial == null ? "无" : player.GetComponent<Collider2D>().sharedMaterial.name + "(friction " + player.GetComponent<Collider2D>().sharedMaterial.friction + ")") + "\n");

int dynRoot = 0, comps = 0;
foreach (var t in GameObject.FindObjectsByType<UnityEngine.Tilemaps.TilemapCollider2D>(FindObjectsSortMode.None))
{
    var rt = t.transform.parent != null ? t.transform.parent.gameObject : null;
    if (rt != null && rt.GetComponent<Rigidbody2D>() != null) dynRoot++;
    if (t.gameObject.GetComponent<CompositeCollider2D>() != null) comps++;
}
int gridTiles = 0, total = 0;
foreach (var guid in UnityEditor.AssetDatabase.FindAssets("t:Tile", new[] { "Assets/prefab/Map/Tiles" }))
{
    var tile = UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.Tilemaps.Tile>(UnityEditor.AssetDatabase.GUIDToAssetPath(guid));
    if (tile == null) continue;
    total++;
    if (tile.colliderType == UnityEngine.Tilemaps.Tile.ColliderType.Grid) gridTiles++;
}
sb.Append("地面: TilemapCollider2D 总数=" + GameObject.FindObjectsByType<UnityEngine.Tilemaps.TilemapCollider2D>(FindObjectsSortMode.None).Length +
          " 带 Composite 的=" + comps + " 根上仍有刚体的=" + dynRoot + "\n");
sb.Append("Tile 资产: " + total + " 个，其中 colliderType=Grid 的 " + gridTiles + " 个\n");
var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
sb.Append("scene=" + scene.name + " dirty=" + scene.isDirty + " playing=" + UnityEditor.EditorApplication.isPlaying);
return sb.ToString();
