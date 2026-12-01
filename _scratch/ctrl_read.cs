UnityEditor.EditorPrefs.SetFloat("rec_stop", 1f);
var rb = GameObject.Find("Player").GetComponent<Rigidbody2D>();
float y0 = UnityEditor.EditorPrefs.GetFloat("y0"), ymax = UnityEditor.EditorPrefs.GetFloat("ymax");
return "对照结果: y0=" + y0.ToString("0.000") + " 峰值=" + ymax.ToString("0.000") + " 升高=" + (ymax-y0).ToString("0.000") +
       " 当前 vel=" + rb.linearVelocity + " y=" + rb.position.y.ToString("0.000");