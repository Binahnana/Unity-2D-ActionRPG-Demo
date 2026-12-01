var sb = new System.Text.StringBuilder();
UnityEngine.Application.runInBackground = true;
UnityEditor.EditorApplication.isPaused = false;

var go = GameObject.Find("Player");
var comp = go.GetComponent("player");
var rb = go.GetComponent<Rigidbody2D>();

UnityEditor.EditorPrefs.SetFloat("ymax", -9999f);
UnityEditor.EditorPrefs.SetFloat("y0", rb.position.y);
UnityEditor.EditorPrefs.SetFloat("t0", UnityEngine.Time.time);
UnityEditor.EditorPrefs.SetFloat("rec_stop", 0f);
UnityEditor.EditorPrefs.SetInt("rec_ticks", 0);

UnityEditor.EditorApplication.CallbackFunction rec = null;
rec = () =>
{
    var p = GameObject.Find("Player");
    if (p == null) return;
    UnityEditor.EditorPrefs.SetInt("rec_ticks", UnityEditor.EditorPrefs.GetInt("rec_ticks") + 1);
    float y = p.GetComponent<Rigidbody2D>().position.y;
    if (y > UnityEditor.EditorPrefs.GetFloat("ymax")) UnityEditor.EditorPrefs.SetFloat("ymax", y);
    if (UnityEditor.EditorPrefs.GetFloat("rec_stop") > 0f)
    {
        UnityEditor.EditorApplication.update -= rec;
        UnityEditor.EditorPrefs.SetFloat("rec_stop", 0f);
    }
};
UnityEditor.EditorApplication.update += rec;

comp.GetType().GetMethod("CheckGround").Invoke(comp, null);
comp.GetType().GetMethod("Jump").Invoke(comp, null);
sb.Append("记录器已挂载(ticks 开始计数)，已调用 Jump()。y0=" + rb.position.y.ToString("0.000") +
          " vel=" + rb.linearVelocity);
return sb.ToString();
