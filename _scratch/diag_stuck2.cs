var sb = new System.Text.StringBuilder();

// 1. Active Input Handling（0=Old, 1=New, 3=Both）
var ps = new UnityEditor.SerializedObject(UnityEditor.AssetDatabase.LoadMainAssetAtPath("ProjectSettings/ProjectSettings.asset"));
var ai = ps.FindProperty("m_ActiveInputHandler");
sb.Append("m_ActiveInputHandler=" + (ai == null ? "NULL" : ai.intValue.ToString()) + " (0=旧 1=新 3=两者) ");
var di = ps.FindProperty("activeInputHandler");
sb.Append("(activeInputHandler=" + (di == null ? "-" : di.intValue.ToString()) + ")\n");

// 2. Player 正前方 1 格 / 2 格有什么
var player = GameObject.Find("Player");
var col = player.GetComponent<Collider2D>();
Vector2 feet = new Vector2(col.bounds.center.x, col.bounds.min.y + 0.1f);
Vector2 chest = new Vector2(col.bounds.center.x, col.bounds.center.y);
foreach (var probe in new[] { new { n = "脚底向前", p = feet }, new { n = "胸口向前", p = chest } })
{
    var hits = Physics2D.RaycastAll(probe.p, Vector2.right, 3f, ~0);
    sb.Append(probe.n + " 3 格命中 " + hits.Length + ": ");
    foreach (var h in hits) sb.Append(h.distance.ToString("0.00") + "→" + h.collider.gameObject.name + "[" + h.collider.GetType().Name + "] ");
    sb.Append("\n");
}
// 向右推进 1 格会不会重叠
var over = Physics2D.OverlapBoxAll(new Vector2(col.bounds.center.x + 0.6f, col.bounds.center.y), col.bounds.size, 0f, ~0);
sb.Append("向右挪 0.6 格后重叠的碰撞体: ");
foreach (var o in over) sb.Append(o.gameObject.name + "[" + o.GetType().Name + "] ");
sb.Append("\n");

// 3. 每块地面的顶面 y 和 x 跨度（看有没有断崖/重叠）
foreach (var t in GameObject.FindObjectsByType<UnityEngine.Tilemaps.TilemapCollider2D>(FindObjectsSortMode.None))
{
    var rt = t.transform.parent != null ? t.transform.parent.gameObject : t.gameObject;
    var rrb = rt.GetComponent<Rigidbody2D>();
    sb.Append("  " + t.transform.parent.name + " 顶面y=" + t.bounds.max.y.ToString("0.00") +
              " x=[" + t.bounds.min.x.ToString("0.0") + ".." + t.bounds.max.x.ToString("0.0") + "]" +
              " 根刚体=" + (rrb == null ? "无" : rrb.bodyType.ToString()) +
              " 根碰撞盒y=[" + (rrb != null ? (rt.GetComponent<Collider2D>().bounds.min.y.ToString("0.00") + ".." + rt.GetComponent<Collider2D>().bounds.max.y.ToString("0.00")) : "-") + "]\n");
}
sb.Append("Player 碰撞盒 y=[" + col.bounds.min.y.ToString("0.00") + ".." + col.bounds.max.y.ToString("0.00") + "] x=[" + col.bounds.min.x.ToString("0.00") + ".." + col.bounds.max.x.ToString("0.00") + "]\n");

// 4. Tile 的 colliderType 枚举有哪些取值
sb.Append("ColliderType 枚举: " + string.Join(",", System.Enum.GetNames(typeof(UnityEngine.Tilemaps.Tile.ColliderType))) + "\n");
return sb.ToString();
