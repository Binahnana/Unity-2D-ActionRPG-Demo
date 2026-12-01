var sb = new System.Text.StringBuilder();
int refreshed = 0;
foreach (var tm in GameObject.FindObjectsByType<UnityEngine.Tilemaps.Tilemap>(FindObjectsSortMode.None))
{
    tm.RefreshAllTiles();
    var col = tm.GetComponent<UnityEngine.Tilemaps.TilemapCollider2D>();
    if (col != null) { col.enabled = false; col.enabled = true; }
    refreshed++;
}
Physics2D.SyncTransforms();
UnityEditor.EditorApplication.QueuePlayerLoopUpdate();
UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
Physics2D.SyncTransforms();
sb.Append("refreshedTilemaps=" + refreshed + "\n");

foreach (var c in GameObject.FindObjectsByType<UnityEngine.Tilemaps.TilemapCollider2D>(FindObjectsSortMode.None))
{
    string parent = c.transform.parent != null ? c.transform.parent.name : "-";
    sb.Append("  [" + parent + "/" + c.gameObject.name + "] bounds.size=" + c.bounds.size + "\n");
}

var player = GameObject.Find("Player");
if (player != null)
{
    var col = player.GetComponent<Collider2D>();
    float bottom = col != null ? col.bounds.min.y : player.transform.position.y;
    var hits = Physics2D.RaycastAll(new Vector2(player.transform.position.x, bottom - 0.05f), Vector2.down, 40f, ~0);
    sb.Append("Player 底边 y=" + bottom.ToString("0.00") + " 向下 40 格命中 " + hits.Length + ":\n");
    foreach (var h in hits)
        sb.Append("   " + h.distance.ToString("0.00") + " -> " + h.collider.gameObject.name + " [" + h.collider.GetType().Name + "] size=" + h.collider.bounds.size + "\n");
}
return sb.ToString();
