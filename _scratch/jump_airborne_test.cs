var sb = new System.Text.StringBuilder();
var go = GameObject.Find("Player");
var comp = go.GetComponent("player");
var type = comp.GetType();
var rb = go.GetComponent<Rigidbody2D>();

System.Func<string, object> getf = (name) =>
{
    var f = type.GetField(name, System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public);
    return f == null ? "<无字段>" : f.GetValue(comp);
};

// 先跳起来
type.GetMethod("CheckGround").Invoke(comp, null);
type.GetMethod("Jump").Invoke(comp, null);
sb.Append("第一次 Jump: jumpRequested=" + getf("jumpRequested") + "\n");

// 等它升到空中
UnityEditor.EditorPrefs.SetFloat("wait_t", UnityEngine.Time.time);
while (UnityEngine.Time.time - UnityEditor.EditorPrefs.GetFloat("wait_t") < 0.35f) { }

sb.Append("0.35 秒后: y=" + rb.position.y.ToString("0.000") + " vel=" + rb.linearVelocity + "\n");
type.GetMethod("CheckGround").Invoke(comp, null);
sb.Append("空中 CheckGround -> groundedNow=" + getf("groundedNow") + "\n");
type.GetMethod("Jump").Invoke(comp, null);
sb.Append("空中再按一次 Jump -> jumpRequested=" + getf("jumpRequested") +
          (((bool)getf("jumpRequested")) ? "  <<< 空中连跳，判定失败 ✗" : "  被正确拒绝 ✓"));
return sb.ToString();
