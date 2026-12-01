var sb = new System.Text.StringBuilder();
UnityEditor.EditorPrefs.SetFloat("ymax", -9999f);
UnityEditor.EditorPrefs.SetFloat("rec_stop", 0f);

System.Action recorder = null;
recorder = () =>
{
    var p = GameObject.Find("Player");
    if (p == null) return;
    float y = p.GetComponent<Rigidbody2D>().position.y;
    if (y > UnityEditor.EditorPrefs.GetFloat("ymax")) UnityEditor.EditorPrefs.SetFloat("ymax", y);
    if (UnityEditor.EditorPrefs.GetFloat("rec_stop") > 0f)
    {
        UnityEditor.EditorApplication.update -= recorder;
        UnityEditor.EditorPrefs.SetFloat("rec_stop", 0f);
    }
};
UnityEditor.EditorApplication.update += recorder;

UnityEngine.Application.runInBackground = true;
var go = GameObject.Find("Player");
var comp = go.GetComponent("player");
var rb = go.GetComponent<Rigidbody2D>();
UnityEditor.EditorPrefs.SetFloat("y0", rb.position.y);
UnityEditor.EditorPrefs.SetFloat("t0", UnityEngine.Time.time);
comp.GetType().GetMethod("CheckGround").Invoke(comp, null);
comp.GetType().GetMethod("Jump").Invoke(comp, null);
sb.Append("记录器已挂载并起跳: y0=" + rb.position.y.ToString("0.000") + " vel=" + rb.linearVelocity);
return sb.ToString();
