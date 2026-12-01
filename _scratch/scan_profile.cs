var sb = new System.Text.StringBuilder();
// 从高处往下打射线，扫描 x=-62..50 每隔 1 格的地面顶面高度
sb.Append("地面高度剖面（从 y=8 往下打）:\n");
float prev = float.NaN;
for (float x = -62f; x <= 50f; x += 1f)
{
    var hit = Physics2D.Raycast(new Vector2(x, 8f), Vector2.down, 40f, ~0);
    string who = !hit.collider ? "空" : hit.collider.gameObject.name + "[" + hit.collider.GetType().Name + "]";
    float top = hit.collider ? hit.point.y : float.NaN;
    string mark = "";
    if (!float.IsNaN(prev) && !float.IsNaN(top) && Mathf.Abs(top - prev) > 1.5f) mark = "   <<< 落差 " + (top - prev).ToString("0.00");
    if ((int)(x + 62) % 4 == 0 || mark != "")
        sb.Append("  x=" + x.ToString("0") + "  顶面y=" + (float.IsNaN(top) ? "--" : top.ToString("0.00")) + "  " + who + mark + "\n");
    prev = top;
}
return sb.ToString();
