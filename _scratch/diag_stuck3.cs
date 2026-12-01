var sb = new System.Text.StringBuilder();
var player = GameObject.Find("Player");
var col = player.GetComponent<Collider2D>();
sb.Append("Player 碰撞盒 x=[" + col.bounds.min.x.ToString("0.00") + ".." + col.bounds.max.x.ToString("0.00") +
          "] y=[" + col.bounds.min.y.ToString("0.00") + ".." + col.bounds.max.y.ToString("0.00") + "]\n");

// 向右探 0.2 / 0.5 / 1.0 / 2.0，看各是谁挡着
foreach (float dx in new[] { 0.2f, 0.5f, 1.0f, 2.0f })
{
    var hits = Physics2D.OverlapBoxAll(new Vector2(col.bounds.center.x + dx, col.bounds.center.y), col.bounds.size, 0f, ~0);
    var names = new System.Collections.Generic.List<string>();
    foreach (var h in hits) if (h != col) names.Add(h.gameObject.name + "[" + h.GetType().Name + "] y=[" + h.bounds.min.y.ToString("0.00") + ".." + h.bounds.max.y.ToString("0.00") + "]");
    sb.Append("右移 " + dx.ToString("0.0") + " 碰到: " + (names.Count == 0 ? "无" : string.Join(" | ", names.ToArray())) + "\n");
}

// 每块地面的缩放和顶面
sb.Append("\n地面缩放与顶面:\n");
foreach (var t in GameObject.FindObjectsByType<UnityEngine.Tilemaps.TilemapCollider2D>(FindObjectsSortMode.None))
{
    var tr = t.transform;
    string parent = tr.parent != null ? tr.parent.name : "-";
    sb.Append("  [" + parent + "] scale=" + tr.localScale + " 顶面y=" + t.bounds.max.y.ToString("0.00") +
              " x=[" + t.bounds.min.x.ToString("0.0") + ".." + t.bounds.max.x.ToString("0.0") + "]\n");
}

// 玩家附近 3 格内所有碰撞体（找挡路的道具）
sb.Append("\n玩家右侧 3 格内的碰撞体:\n");
var near = Physics2D.OverlapBoxAll(new Vector2(col.bounds.max.x + 1.5f, col.bounds.center.y), new Vector2(3f, col.bounds.size.y + 2f), 0f, ~0);
foreach (var h in near)
    if (h != col) sb.Append("  " + h.gameObject.name + " [" + h.GetType().Name + "] x=[" + h.bounds.min.x.ToString("0.00") + ".." + h.bounds.max.x.ToString("0.00") + "] y=[" + h.bounds.min.y.ToString("0.00") + ".." + h.bounds.max.y.ToString("0.00") + "]\n");

// 玩家脚下到右侧 6 格的地面顶面细扫（找小台阶）
sb.Append("\n顶面细扫（从玩家向右每 0.5 格）:\n");
float prev = float.NaN;
for (float x = col.bounds.center.x - 1f; x <= col.bounds.center.x + 6f; x += 0.5f)
{
    var hits = Physics2D.RaycastAll(new Vector2(x, col.bounds.center.y + 1f), Vector2.down, 4f, ~0);
    float best = float.NaN; string who = "空";
    foreach (var h in hits)
    {
        if (h.collider == col) continue;
        if (float.IsNaN(best) || h.point.y > best) { best = h.point.y; who = h.collider.gameObject.name; }
    }
    string mark = (!float.IsNaN(prev) && !float.IsNaN(best) && best - prev > 0.02f) ? "   <<< 上台阶 " + (best - prev).ToString("0.000") : "";
    sb.Append("  x=" + x.ToString("0.0") + " 顶=" + (float.IsNaN(best) ? "--" : best.ToString("0.000")) + " " + who + mark + "\n");
    prev = best;
}
return sb.ToString();
