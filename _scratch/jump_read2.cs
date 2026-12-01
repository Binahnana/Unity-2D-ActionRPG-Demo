UnityEditor.EditorPrefs.SetFloat("rec_stop", 1f);
var rb = GameObject.Find("Player").GetComponent<Rigidbody2D>();
float y0 = UnityEditor.EditorPrefs.GetFloat("y0"), ymax = UnityEditor.EditorPrefs.GetFloat("ymax");
float t = UnityEngine.Time.time - UnityEditor.EditorPrefs.GetFloat("t0");
return "ticks=" + UnityEditor.EditorPrefs.GetInt("rec_ticks") + "  dt=" + t.ToString("0.00") + " 秒\n" +
       "y0=" + y0.ToString("0.000") + "  峰值=" + ymax.ToString("0.000") + "  升高=" + (ymax - y0).ToString("0.000") + "\n" +
       "当前 y=" + rb.position.y.ToString("0.000") + " vel=" + rb.linearVelocity + "\n" +
       ((ymax - y0) > 1f ? "判定: 跳跃生效 ✓（理论 3.68）" : "判定: 仍未升高 ✗");