var sb = new System.Text.StringBuilder();
var comp = GameObject.Find("Player").GetComponent("player");
var type = comp.GetType();
type.GetMethod("CheckGround").Invoke(comp, null);
type.GetMethod("Jump").Invoke(comp, null);
var f = type.GetField("jumpRequested", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
sb.Append("第一次 Jump -> jumpRequested=" + f.GetValue(comp) + "  y=" + GameObject.Find("Player").transform.position.y.ToString("0.000"));
return sb.ToString();
