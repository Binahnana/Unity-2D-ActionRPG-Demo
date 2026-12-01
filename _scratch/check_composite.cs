var sb = new System.Text.StringBuilder();
foreach (var t in GameObject.FindObjectsByType<UnityEngine.Tilemaps.TilemapCollider2D>(FindObjectsSortMode.None))
{
    string parent = t.transform.parent != null ? t.transform.parent.name : "-";
    var comp = t.gameObject.GetComponent<CompositeCollider2D>();
    sb.Append("[" + parent + "] tilemapCollider.bounds=" + t.bounds.size +
              " | composite.bounds=" + (comp == null ? "无" : comp.bounds.size.ToString()) +
              " | composite.pointCount=" + (comp == null ? "-" : comp.pointCount.ToString()) + "\n");
}
sb.Append("向下射线复测（从 y=8）:\n");
foreach (float x in new[] { -58f, -28f, -10f, 5f, 30f })
{
    var h = Physics2D.Raycast(new Vector2(x, 8f), Vector2.down, 40f, ~0);
    sb.Append("  x=" + x + " -> " + (h.collider == null ? "空（穿过去了！）" : h.collider.gameObject.name + " y=" + h.point.y.ToString("0.00")) + "\n");
}
var player = GameObject.Find("Player");
var rb = player.GetComponent<Rigidbody2D>();
sb.Append("Player body=" + rb.bodyType + " simulated=" + rb.simulated + " sleeping=" + rb.IsSleeping() + " pos=" + rb.position + "\n");
return sb.ToString();
