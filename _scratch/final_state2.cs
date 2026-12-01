var sb = new System.Text.StringBuilder();
var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
var go = GameObject.Find("Player");
var comp = go.GetComponent("player");
var rb = go.GetComponent<Rigidbody2D>();
sb.Append("scene=" + scene.name + " dirty=" + scene.isDirty + " playing=" + UnityEditor.EditorApplication.isPlaying + "\n");
sb.Append("Player pos=" + go.transform.position + " vel=" + rb.linearVelocity + " timeScale=" + UnityEngine.Time.timeScale + "\n");
var so = new UnityEditor.SerializedObject(comp);
string[] pub = { "movespeed", "jumpVelocity", "coyoteTime", "groundCheckDepth" };
foreach (var p in pub) { var pr = so.FindProperty(p); sb.Append(p + "=" + (pr == null ? "缺失" : pr.propertyType == UnityEditor.SerializedPropertyType.Float ? pr.floatValue.ToString("0.##") : pr.propertyType.ToString()) + " "); }
var gl = so.FindProperty("GroundLayer");
sb.Append("\nGroundLayer mask=" + (gl == null ? "缺失" : gl.intValue.ToString()) + " (0=Nothing，代码里会退化成检测所有层)");
return sb.ToString();