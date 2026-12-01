UnityEngine.Time.timeScale = 0.2f;
var comp = GameObject.Find("Player").GetComponent("player");
var type = comp.GetType();
System.Reflection.BindingFlags B = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
type.GetMethod("CheckGround").Invoke(comp, null);
type.GetMethod("Jump").Invoke(comp, null);
return "timeScale=0.2，已起跳 jumpRequested=" + type.GetField("jumpRequested", B).GetValue(comp);