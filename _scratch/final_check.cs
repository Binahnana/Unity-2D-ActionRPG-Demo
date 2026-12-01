var sb = new System.Text.StringBuilder();
var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
var player = GameObject.Find("Player");
var rb = player.GetComponent<Rigidbody2D>();
var script = player.GetComponent<MonoBehaviour>();
sb.Append("scene=" + scene.name + " dirty=" + scene.isDirty + " playing=" + UnityEditor.EditorApplication.isPlaying + "\n");
sb.Append("Player pos=" + player.transform.position + " vel=" + rb.linearVelocity + " 脚本启用=" + script.enabled + "\n");

// 前方是否还有那个坑
sb.Append("向右找断崖:\n");
float prev = float.NaN;
for (float x = -28f; x <= 26f; x += 1f)
{
    var hits = Physics2D.RaycastAll(new Vector2(x, 4f), Vector2.down, 25f, ~0);
    float best = float.NaN; string who = "空";
    foreach (var h in hits)
    {
        if (h.collider.gameObject.name == "Player") continue;
        if (float.IsNaN(best) || h.point.y > best) { best = h.point.y; who = h.collider.gameObject.name; }
    }
    if (!float.IsNaN(prev) && !float.IsNaN(best) && Mathf.Abs(best - prev) > 1f)
        sb.Append("  x=" + x.ToString("0") + " 顶面从 " + prev.ToString("0.00") + " 变成 " + best.ToString("0.00") + "（落差 " + (best - prev).ToString("0.00") + "）" + who + "\n");
    prev = best;
}
return sb.ToString();
