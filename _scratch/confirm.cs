var sb = new System.Text.StringBuilder();
var comp = GameObject.Find("Player").GetComponent("player");
var so = new UnityEditor.SerializedObject(comp);
foreach (var f in new[]{"jumpVelocity","riseGravityMultiplier","apexGravityMultiplier","fallGravityMultiplier","airControl","movespeed","coyoteTime","jumpBufferTime"})
  { var p = so.FindProperty(f); sb.Append(f + "=" + p.floatValue.ToString("0.##") + "  "); }
var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
sb.Append("\nPlayer pos=" + GameObject.Find("Player").transform.position + " 组件启用=" + comp.GetType().GetProperty("enabled").GetValue(comp) + " sim=" + Physics2D.simulationMode + " scene=" + scene.name + " dirty=" + scene.isDirty);
return sb.ToString();