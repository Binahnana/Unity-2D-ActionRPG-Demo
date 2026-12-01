UnityEngine.Application.runInBackground = true;
UnityEditor.EditorApplication.isPaused = false;

var sb = new System.Text.StringBuilder();
var go = GameObject.Find("Player");
var comp = go.GetComponent("player");
if (comp == null) return "找不到 player 组件";
var type = comp.GetType();
var rb = go.GetComponent<Rigidbody2D>();
var col = go.GetComponent<Collider2D>();

System.Func<string, string> get = (name) =>
{
    var f = type.GetField(name, System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance
                          | System.Reflection.BindingFlags.Public);
    if (f == null) return "<无此字段>";
    var v = f.GetValue(comp);
    return v is float ? ((float)v).ToString("0.###") : v.ToString();
};

sb.Append("跳前: groundedNow=" + get("groundedNow") + " IsGrounded=" + get("IsGrounded") +
          " jumpVelocity=" + get("jumpVelocity") + " coyoteTime=" + get("coyoteTime") +
          " groundCheckDepth=" + get("groundCheckDepth") + "\n");
sb.Append("  碰撞盒底=" + col.bounds.min.y.ToString("0.000") + " 玩家y=" + rb.position.y.ToString("0.000") +
          " vel=" + rb.linearVelocity + "\n");

type.GetMethod("CheckGround").Invoke(comp, null);
sb.Append("CheckGround() 之后 groundedNow=" + get("groundedNow") + "\n");

type.GetMethod("Jump").Invoke(comp, null);
sb.Append("Jump() 之后 jumpRequested=" + get("jumpRequested") + "\n");

UnityEditor.EditorPrefs.SetFloat("jump_t0", UnityEngine.Time.time);
UnityEditor.EditorPrefs.SetFloat("jump_y0", rb.position.y);
sb.Append("记录 t=" + Time.time.ToString("0.000") + " y=" + rb.position.y.ToString("0.000"));
return sb.ToString();
