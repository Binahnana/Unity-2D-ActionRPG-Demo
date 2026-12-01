var go = GameObject.Find("Player");
var comp = go.GetComponent("player");
var rb = go.GetComponent<Rigidbody2D>();
UnityEditor.EditorPrefs.SetFloat("y0", rb.position.y);
UnityEditor.EditorPrefs.SetFloat("ymax", rb.position.y);
UnityEditor.EditorPrefs.SetFloat("t0", UnityEngine.Time.time);
comp.GetType().GetMethod("CheckGround").Invoke(comp, null);
comp.GetType().GetMethod("Jump").Invoke(comp, null);
return "已起跳: y0=" + rb.position.y.ToString("0.000") + " vel=" + rb.linearVelocity;