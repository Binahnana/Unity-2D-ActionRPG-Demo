var sb = new System.Text.StringBuilder();
var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
sb.Append("scene=" + scene.name + " dirty=" + scene.isDirty + " playing=" + UnityEditor.EditorApplication.isPlaying + "\n");

var player = GameObject.Find("Player");
if (player == null) return "找不到名为 Player 的物体；场景根物体: " + string.Join(", ", System.Array.ConvertAll(scene.GetRootGameObjects(), g => g.name));

var rb = player.GetComponent<Rigidbody2D>();
if (rb != null)
{
    sb.Append("RB: body=" + rb.bodyType + " gravityScale=" + rb.gravityScale + " drag=" + rb.linearDamping +
              " angularDrag=" + rb.angularDamping + " freezeRotation=" + rb.freezeRotation +
              " constraints=" + rb.constraints + " interpolation=" + rb.interpolation +
              " collisionMode=" + rb.collisionDetectionMode + " pos=" + rb.position + " vel=" + rb.linearVelocity + "\n");
}
else sb.Append("RB: 没有 Rigidbody2D\n");

foreach (var c in player.GetComponents<Collider2D>())
{
    var box = c as BoxCollider2D;
    var mat = c.sharedMaterial;
    sb.Append("COL: " + c.GetType().Name + " enabled=" + c.enabled + " trigger=" + c.isTrigger +
              " size=" + (box != null ? box.size.ToString() : "-") + " offset=" + (box != null ? box.offset.ToString() : "-") +
              " bounds=" + c.bounds.min + ".." + c.bounds.max +
              " material=" + (mat == null ? "无(默认 friction 0.4)" : mat.name + " friction=" + mat.friction + " bounce=" + mat.bounciness) + "\n");
}
sb.Append("layer=" + LayerMask.LayerToName(player.layer) + "(" + player.layer + ")\n");
foreach (var m in player.GetComponents<MonoBehaviour>())
{
    if (m == null) { sb.Append("脚本: 缺失(Missing script!)\n"); continue; }
    var so = new UnityEditor.SerializedObject(m);
    var ms = so.FindProperty("m_Script");
    string path = (ms != null && ms.objectReferenceValue != null) ? UnityEditor.AssetDatabase.GetAssetPath(ms.objectReferenceValue) : "?";
    sb.Append("脚本: " + m.GetType().Name + " @ " + path + "\n");
    var it = so.GetIterator(); bool enter = true;
    while (it.NextVisible(enter)) { enter = false; if (it.propertyPath == "m_Script") continue;
        string v = it.propertyType == UnityEditor.SerializedPropertyType.Integer ? it.intValue.ToString()
                 : it.propertyType == UnityEditor.SerializedPropertyType.Float ? it.floatValue.ToString("0.###")
                 : it.propertyType == UnityEditor.SerializedPropertyType.Boolean ? it.boolValue.ToString()
                 : it.propertyType == UnityEditor.SerializedPropertyType.String ? "\"" + it.stringValue + "\""
                 : it.propertyType.ToString();
        sb.Append("     " + it.propertyPath + " = " + v + "\n"); }
}

// 地面
foreach (var t in GameObject.FindObjectsByType<UnityEngine.Tilemaps.TilemapCollider2D>(FindObjectsSortMode.None))
{
    var owner = t.gameObject;
    var ownRb = owner.GetComponent<Rigidbody2D>();
    var comp = owner.GetComponent<CompositeCollider2D>();
    sb.Append("GROUND [" + (owner.transform.parent != null ? owner.transform.parent.name + "/" : "") + owner.name + "]" +
              " compositeOperation=" + t.compositeOperation + " composite=" + (comp == null ? "无" : "有") +
              " rigidbody=" + (ownRb == null ? "无" : ownRb.bodyType.ToString()) +
              " bounds=" + t.bounds.min + ".." + t.bounds.max + "\n");
    // 根物体上有没有多余组件
    var rt = owner.transform.parent != null ? owner.transform.parent.gameObject : null;
    if (rt != null)
    {
        var rrb = rt.GetComponent<Rigidbody2D>();
        var rc = rt.GetComponent<Collider2D>();
        if (rrb != null || rc != null)
            sb.Append("   !!! 根 " + rt.name + " 上有 rbody=" + (rrb == null ? "无" : rrb.bodyType.ToString()) +
                      " collider=" + (rc == null ? "无" : rc.GetType().Name + " size=" + (rc as BoxCollider2D != null ? (rc as BoxCollider2D).size.ToString() : "?")) + "\n");
    }
}
return sb.ToString();
