UnityEngine.Application.runInBackground = true;
UnityEditor.EditorApplication.isPaused = false;

var sb = new System.Text.StringBuilder();
var go = GameObject.Find("Player");
var comp = go.GetComponent("player");
var rb = go.GetComponent<Rigidbody2D>();
var col = go.GetComponent<Collider2D>();

var so = new UnityEditor.SerializedObject(comp);
string[] fields = { "groundedNow", "IsGrounded", "jumpVelocity", "coyoteTime", "groundCheckDepth" };
sb.Append("跳前: ");
foreach (var f in fields)
{
    var p = so.FindProperty(f);
    if (p == null) { sb.Append(f + "=字段缺失 "); continue; }
    string v = p.propertyType == UnityEditor.SerializedPropertyType.Boolean ? p.boolValue.ToString()
             : p.propertyType == UnityEditor.SerializedPropertyType.Float ? p.floatValue.ToString("0.###") : p.propertyType.ToString();
    sb.Append(f + "=" + v + " ");
}
sb.Append("\n  碰撞盒底=" + col.bounds.min.y.ToString("0.000") + " 玩家y=" + rb.position.y.ToString("0.000") + " vel=" + rb.linearVelocity + "\n");

// 调用地面检测，再跳
var mCheck = comp.GetType().GetMethod("CheckGround");
var mJump = comp.GetType().GetMethod("Jump");
mCheck.Invoke(comp, null);
so = new UnityEditor.SerializedObject(comp); so.Update();
sb.Append("CheckGround 之后 groundedNow=" + so.FindProperty("groundedNow").boolValue + "\n");

mJump.Invoke(comp, null);
so = new UnityEditor.SerializedObject(comp); so.Update();
sb.Append("调用 Jump() 之后 jumpRequested=" + so.FindProperty("jumpRequested").boolValue + "\n");

UnityEditor.EditorPrefs.SetFloat("jump_t0", UnityEngine.Time.time);
UnityEditor.EditorPrefs.SetFloat("jump_y0", rb.position.y);
sb.Append("起跳记录 t=" + Time.time.ToString("0.000") + " y=" + rb.position.y.ToString("0.000"));
return sb.ToString();
