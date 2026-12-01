var sb = new System.Text.StringBuilder();
var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
sb.Append("scene=" + scene.name + " playing=" + UnityEditor.EditorApplication.isPlaying + "\n");
sb.Append("gravity=" + Physics2D.gravity + "\n");

// 所有带 Rigidbody2D 的物体
var rbs = GameObject.FindObjectsByType<Rigidbody2D>(FindObjectsSortMode.None);
sb.Append("Rigidbody2D 数量=" + rbs.Length + "\n");
foreach (var rb in rbs)
{
    var col = rb.GetComponent<Collider2D>();
    sb.Append("  [" + rb.gameObject.name + "] layer=" + LayerMask.LayerToName(rb.gameObject.layer) +
              " body=" + rb.bodyType + " gravityScale=" + rb.gravityScale +
              " pos=" + rb.position + " vel=" + rb.linearVelocity + "\n");
    if (col == null) sb.Append("      !!! 没有任何 Collider2D\n");
    else sb.Append("      collider=" + col.GetType().Name + " enabled=" + col.enabled + " isTrigger=" + col.isTrigger +
                   " bounds=" + col.bounds.center + " size=" + col.bounds.size + " attachedRb=" +
                   (col.attachedRigidbody == null ? "NULL" : col.attachedRigidbody.name) + "\n");
    // 向下射线（同层检测，用 All）
    int mask = ~0;
    var hits = Physics2D.RaycastAll(new Vector2(rb.position.x, rb.position.y - (col != null ? col.bounds.extents.y : 0.1f)), Vector2.down, 5f, mask);
    sb.Append("      向下 5 格命中 " + hits.Length + " 个: ");
    foreach (var h in hits) sb.Append(h.collider.gameObject.name + "(" + LayerMask.LayerToName(h.collider.gameObject.layer) + "," + h.collider.GetType().Name + ") ");
    sb.Append("\n");
}

// 场景里的地面碰撞
var tcols = GameObject.FindObjectsByType<UnityEngine.Tilemaps.TilemapCollider2D>(FindObjectsSortMode.None);
sb.Append("TilemapCollider2D 数量=" + tcols.Length + "\n");
foreach (var c in tcols)
{
    var tm = c.GetComponent<UnityEngine.Tilemaps.Tilemap>();
    var own = c.GetComponent<Rigidbody2D>();
    sb.Append("  [" + c.gameObject.name + "] enabled=" + c.enabled + " layer=" + LayerMask.LayerToName(c.gameObject.layer) +
              " rigidbody=" + (own == null ? "无" : own.bodyType.ToString()) +
              " bounds=" + c.bounds.center + " size=" + c.bounds.size +
              " tiles=" + (tm != null ? tm.GetUsedTilesCount() : -1) + "\n");
}
var pcols = GameObject.FindObjectsByType<Collider2D>(FindObjectsSortMode.None);
sb.Append("场景 Collider2D 总数=" + pcols.Length + "\n");

// 碰撞矩阵：玩家层和地面层是否被忽略
foreach (var rb in rbs)
{
    foreach (var c in tcols)
    {
        bool ignore = Physics2D.GetIgnoreCollision(rb.GetComponent<Collider2D>(), (Collider2D)c);
        sb.Append("  ignoreCollision(" + rb.gameObject.name + " <-> " + c.gameObject.name + ")=" + ignore + "\n");
    }
}
return sb.ToString();
