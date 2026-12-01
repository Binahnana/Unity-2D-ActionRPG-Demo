var sb = new System.Text.StringBuilder();
var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
var go = GameObject.Find("Player");
var comp = go.GetComponent("player");
sb.Append("scene=" + scene.name + " dirty=" + scene.isDirty + " playing=" + UnityEditor.EditorApplication.isPlaying + " sim=" + Physics2D.simulationMode + "\n");
sb.Append("Player pos=" + go.transform.position + " 组件启用=" + comp.GetType().GetProperty("enabled").GetValue(comp) + "\n");
var so = new UnityEditor.SerializedObject(comp);
foreach (var f in new[]{"movespeed","jumpVelocity","riseGravityMultiplier","apexGravityMultiplier","fallGravityMultiplier","airControl"})
  { var p = so.FindProperty(f); sb.Append(f + "=" + (p==null?"缺失":p.floatValue.ToString("0.##")) + "  "); }
return sb.ToString();