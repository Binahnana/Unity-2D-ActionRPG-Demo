var sb = new System.Text.StringBuilder();
var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
var go = GameObject.Find("Player");
var comp = go.GetComponent("player");
sb.Append("scene=" + scene.name + " dirty=" + scene.isDirty + " playing=" + UnityEditor.EditorApplication.isPlaying + "\n");
sb.Append("Player pos=" + go.transform.position + " 组件启用=" + comp.GetType().GetProperty("enabled").GetValue(comp) +
          " simulationMode=" + Physics2D.simulationMode + " timeScale=" + UnityEngine.Time.timeScale + "\n");
var so = new UnityEditor.SerializedObject(comp);
foreach (var f in new[]{"movespeed","jumpVelocity","airControl","fallGravityMultiplier","jumpCutMultiplier","coyoteTime","jumpBufferTime","groundCheckDepth"})
  { var p = so.FindProperty(f); sb.Append(f + "=" + (p==null?"缺失":p.floatValue.ToString("0.##")) + "  "); }
return sb.ToString();