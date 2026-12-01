var sb = new System.Text.StringBuilder();
var player = GameObject.Find("Player");
var rb = player.GetComponent<Rigidbody2D>();
var pcol = player.GetComponent<Collider2D>();

// 记录所有会被物理移动的物体
var saved = new System.Collections.Generic.List<KeyValuePair<UnityEngine.Object, UnityEngine.Vector3>>();
var tracked = new System.Collections.Generic.List<GameObject>();
tracked.Add(player);
foreach (var t in GameObject.FindObjectsByType<UnityEngine.Tilemaps.TilemapCollider2D>(FindObjectsSortMode.None))
    if (t.transform.parent != null) tracked.Add(t.transform.parent.gameObject);
foreach (var g in tracked) saved.Add(new System.Collections.Generic.KeyValuePair<UnityEngine.Object, UnityEngine.Vector3>(g.transform, g.transform.position));

void Restore()
{
    foreach (var kv in saved)
    {
        var tr = kv.Key as Transform;
        if (tr != null) tr.position = kv.Value;
    }
    rb.linearVelocity = Vector2.zero;
    Physics2D.SyncTransforms();
}

System.Func<string, string> run = (label) =>
{
    var start = new Vector2(-28.41f, -1.32f);
    rb.position = start;
    rb.linearVelocity = Vector2.zero;
    rb.WakeUp();
    Physics2D.SyncTransforms();
    for (int i = 0; i < 60; i++)
    {
        rb.linearVelocity = new Vector2(5f, rb.linearVelocity.y);   // 模拟 player.cs 的 FixMove
        Physics2D.Simulate(1f / 50f);
    }
    float moved = rb.position.x - start.x;
    var down = Physics2D.Raycast(new Vector2(rb.position.x, rb.position.y - 1.4f), Vector2.down, 0.5f, ~0);
    string grounded = down.collider == null ? "悬空" : "踩在 " + down.collider.gameObject.name;
    Restore();
    return label + ": 60 步(1.2 秒) 向右移动 " + moved.ToString("0.00") + " 单位，结束时 y=" + rb.position.y.ToString("0.00") + " " + grounded;
};

sb.Append(run("修之前") + "\n");

// ===== 修 1：地面根上的动态刚体 + 1x1 碰撞盒 =====
int removedRb = 0, removedCol = 0;
foreach (var t in GameObject.FindObjectsByType<UnityEngine.Tilemaps.TilemapCollider2D>(FindObjectsSortMode.None))
{
    var rt = t.transform.parent != null ? t.transform.parent.gameObject : null;
    if (rt == null) continue;
    var rrb = rt.GetComponent<Rigidbody2D>();
    if (rrb != null) { UnityEngine.Object.DestroyImmediate(rrb); removedRb++; }
    var rc = rt.GetComponent<Collider2D>();
    if (rc != null) { UnityEngine.Object.DestroyImmediate(rc); removedCol++; }
}
sb.Append("移除根物体: Rigidbody2D " + removedRb + " 个, Collider2D " + removedCol + " 个\n");

// ===== 修 2：Tile 碰撞类型 Sprite -> Grid =====
int toGrid = 0;
foreach (var guid in UnityEditor.AssetDatabase.FindAssets("t:Tile", new[] { "Assets/prefab/Map/Tiles" }))
{
    var p = UnityEditor.AssetDatabase.GUIDToAssetPath(guid);
    var tile = UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.Tilemaps.Tile>(p);
    if (tile != null && tile.colliderType != UnityEngine.Tilemaps.Tile.ColliderType.Grid)
    {
        tile.colliderType = UnityEngine.Tilemaps.Tile.ColliderType.Grid;
        UnityEditor.EditorUtility.SetDirty(tile);
        toGrid++;
    }
}
UnityEditor.AssetDatabase.SaveAssets();
sb.Append("Tile 碰撞类型改为 Grid: " + toGrid + " 个\n");

// ===== 修 3：CompositeCollider2D 合并 tile 接缝 =====
int compAdded = 0, opSet = 0;
foreach (var t in GameObject.FindObjectsByType<UnityEngine.Tilemaps.TilemapCollider2D>(FindObjectsSortMode.None))
{
    var owner = t.gameObject;
    if (owner.GetComponent<Rigidbody2D>() == null) { sb.Append("  跳过(无刚体): " + owner.name + "\n"); continue; }
    if (owner.GetComponent<CompositeCollider2D>() == null)
    {
        owner.AddComponent<CompositeCollider2D>();
        compAdded++;
    }
    t.compositeOperation = Collider2D.CompositeOperation.Merge;
    opSet++;
}
Physics2D.SyncTransforms();
sb.Append("新增 CompositeCollider2D " + compAdded + " 个, 设置 compositeOperation " + opSet + " 个\n");

// ===== 修 4：Player 零摩擦物理材质 =====
string matPath = "Assets/Settings/PlayerNoFriction.physicsMaterial2D";
var mat = UnityEditor.AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>(matPath);
if (mat == null)
{
    mat = new PhysicsMaterial2D("PlayerNoFriction");
    mat.friction = 0f; mat.bounciness = 0f;
    UnityEditor.AssetDatabase.CreateAsset(mat, matPath);
}
pcol.sharedMaterial = mat;
UnityEditor.EditorUtility.SetDirty(pcol);
sb.Append("Player 材质 -> " + matPath + " friction=" + mat.friction + "\n");

// 重建 tilemap 碰撞几何
foreach (var tm in GameObject.FindObjectsByType<UnityEngine.Tilemaps.Tilemap>(FindObjectsSortMode.None))
    tm.RefreshAllTiles();
Physics2D.SyncTransforms();

sb.Append(run("修之后") + "\n");

// 最终地面 bounds
foreach (var t in GameObject.FindObjectsByType<UnityEngine.Tilemaps.TilemapCollider2D>(FindObjectsSortMode.None))
{
    string parent = t.transform.parent != null ? t.transform.parent.name : "-";
    var comp = t.gameObject.GetComponent<CompositeCollider2D>();
    sb.Append("  [" + parent + "] bounds.size=" + t.bounds.size + " composite=" + (comp == null ? "无" : "有") + "\n");
}
Restore();
sb.Append("已还原被测试移动的物体位置；场景未保存");
return sb.ToString();
