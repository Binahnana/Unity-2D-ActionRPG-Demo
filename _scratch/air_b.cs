var sb = new System.Text.StringBuilder();
var go = GameObject.Find("Player");
var comp = go.GetComponent("player");
var type = comp.GetType();
var rb = go.GetComponent<Rigidbody2D>();
System.Reflection.BindingFlags B = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
type.GetMethod("CheckGround").Invoke(comp, null);
bool g = (bool)type.GetField("groundedNow", B).GetValue(comp);
type.GetMethod("Jump").Invoke(comp, null);
bool req = (bool)type.GetField("jumpRequested", B).GetValue(comp);
sb.Append("空中 y=" + rb.position.y.ToString("0.000") + " vel=" + rb.linearVelocity + "\n");
sb.Append("groundedNow=" + g + "  空中再 Jump -> jumpRequested=" + req +
          (req ? "   <<< 空中连跳 ✗" : "   正确拒绝 ✓"));
return sb.ToString();