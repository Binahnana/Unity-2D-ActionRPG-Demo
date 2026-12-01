var comp = GameObject.Find("Player").GetComponent("player");
var f = comp.GetType().GetField("XInput", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
return "注入 D 之后 XInput=" + f.GetValue(comp);