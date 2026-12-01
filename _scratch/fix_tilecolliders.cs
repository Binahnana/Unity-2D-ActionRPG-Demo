var sb = new System.Text.StringBuilder();
const string TileDir = "Assets/prefab/Map/Tiles/";
int none = 0, sprite = 0, other = 0, fixedN = 0;
foreach (var guid in UnityEditor.AssetDatabase.FindAssets("t:Tile", new[] { TileDir }))
{
    string p = UnityEditor.AssetDatabase.GUIDToAssetPath(guid);
    var t = UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.Tilemaps.Tile>(p);
    if (t == null) continue;
    if (t.colliderType == UnityEngine.Tilemaps.Tile.ColliderType.None) none++;
    else if (t.colliderType == UnityEngine.Tilemaps.Tile.ColliderType.Sprite) sprite++;
    else other++;
    if (t.colliderType != UnityEngine.Tilemaps.Tile.ColliderType.Sprite)
    {
        t.colliderType = UnityEngine.Tilemaps.Tile.ColliderType.Sprite;
        UnityEditor.EditorUtility.SetDirty(t);
        fixedN++;
    }
}
UnityEditor.AssetDatabase.SaveAssets();
Physics2D.SyncTransforms();
sb.Append("修改前 None=" + none + " Sprite=" + sprite + " Object=" + other + " -> 已修正 " + fixedN + " 个\n");

// 重新从 Player 向下打射线
var player = GameObject.Find("Player");
if (player == null) return sb.Append("找不到 Player").ToString();
var rb = player.GetComponent<Rigidbody2D>();
var col = player.GetComponent<Collider2D>();
float bottom = col != null ? col.bounds.min.y : (float)player.transform.position.y;
var hits = Physics2D.RaycastAll(new Vector2(player.transform.position.x, bottom - 0.05f), Vector2.down, 30f, ~0);
sb.Append("Player 在 " + player.transform.position + "，从底边 y=" + bottom.ToString("0.00") + " 向下 30 格命中 " + hits.Length + " 个:\n");
foreach (var h in hits)
    sb.Append("   " + h.distance.ToString("0.00") + " -> " + h.collider.gameObject.name + " [" + h.collider.GetType().Name + "] bounds.size=" + h.collider.bounds.size + "\n");

// 地面碰撞体现在有体积了吗
var tcols = GameObject.FindObjectsByType<UnityEngine.Tilemaps.TilemapCollider2D>(FindObjectsSortMode.None);
foreach (var c in tcols)
{
    string parent = c.transform.parent != null ? c.transform.parent.name : "-";
    sb.Append("  [" + parent + "/" + c.gameObject.name + "] bounds.size=" + c.bounds.size + " enabled=" + c.enabled + "\n");
}
return sb.ToString();
