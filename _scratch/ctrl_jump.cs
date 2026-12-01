var sb = new System.Text.StringBuilder();
var go = GameObject.Find("Player");
var rb = go.GetComponent<Rigidbody2D>();
sb.Append("body=" + rb.bodyType + " simulated=" + rb.simulated + " gravityScale=" + rb.gravityScale +
          " constraints=" + rb.constraints + " drag=" + rb.linearDamping + " sleeping=" + rb.IsSleeping() + "\n");
sb.Append("Physics2D.simulationMode=" + Physics2D.simulationMode + " gravity=" + Physics2D.gravity +
          " timeScale=" + UnityEngine.Time.timeScale + " fixedDt=" + UnityEngine.Time.fixedDeltaTime + "\n");
UnityEditor.EditorPrefs.SetFloat("ymax", -9999f);
UnityEditor.EditorPrefs.SetFloat("y0", rb.position.y);
UnityEditor.EditorPrefs.SetFloat("rec_stop", 0f);
System.Action rec = null;
rec = () => {
    var p = GameObject.Find("Player"); if (p == null) return;
    float y = p.GetComponent<Rigidbody2D>().position.y;
    if (y > UnityEditor.EditorPrefs.GetFloat("ymax")) UnityEditor.EditorPrefs.SetFloat("ymax", y);
    if (UnityEditor.EditorPrefs.GetFloat("rec_stop") > 0f) { UnityEditor.EditorApplication.update -= rec; UnityEditor.EditorPrefs.SetFloat("rec_stop", 0f); }
};
UnityEditor.EditorApplication.update += rec;
rb.linearVelocity = new Vector2(0f, 8.5f);   // 绕开脚本，直接给速度
rb.WakeUp();
sb.Append("外部注入 vel=(0,8.5)，y0=" + rb.position.y.ToString("0.000"));
return sb.ToString();