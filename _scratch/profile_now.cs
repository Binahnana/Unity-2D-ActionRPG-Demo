var sb = new System.Text.StringBuilder();
sb.Append("木台/木箱类碰撞体范围:\n");
foreach (var c in GameObject.FindObjectsByType<Collider2D>(FindObjectsSortMode.None))
{
    string n = c.gameObject.name;
    if (n.StartsWith("pfc_wood_platform") || n.StartsWith("pfc_wood_crate") || n.StartsWith("pfc_wood_brace"))
        sb.Append("  " + n + " x=[" + c.bounds.min.x.ToString("0.00") + ".." + c.bounds.max.x.ToString("0.00") +
                  "] y=[" + c.bounds.min.y.ToString("0.00") + ".." + c.bounds.max.y.ToString("0.00") + "] trigger=" + c.isTrigger + "\n");
}
sb.Append("\n地面高度剖面（x=-12..24，从 y=6 往下打）:\n");
float prev = float.NaN;
for (float x = -12f; x <= 24f; x += 0.5f)
{
    var hits = Physics2D.RaycastAll(new Vector2(x, 6f), Vector2.down, 25f, ~0);
    float best = float.NaN; string who = "空";
    foreach (var h in hits)
    {
        if (h.collider.gameObject.name == "Player") continue;
        if (h.collider.isTrigger) continue;
        if (float.IsNaN(best) || h.point.y > best) { best = h.point.y; who = h.collider.gameObject.name; }
    }
    if (!float.IsNaN(prev) && !float.IsNaN(best) && Mathf.Abs(best - prev) > 0.4f)
        sb.Append("  x=" + x.ToString("0.0") + "  " + prev.ToString("0.00") + " -> " + best.ToString("0.00") + "  落差 " + (best - prev).ToString("0.00") + "  " + who + "\n");
    prev = best;
}
sb.Append("\n最低那层的顶面 y 与木台顶面 y 就是需要跨越的高差");
return sb.ToString();
