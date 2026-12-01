var rb = GameObject.Find("Player").GetComponent<Rigidbody2D>();
float ymax = UnityEditor.EditorPrefs.GetFloat("ymax");
if (rb.position.y > ymax) { ymax = rb.position.y; UnityEditor.EditorPrefs.SetFloat("ymax", ymax); }
float y0 = UnityEditor.EditorPrefs.GetFloat("y0");
return "t=" + (UnityEngine.Time.time - UnityEditor.EditorPrefs.GetFloat("t0")).ToString("0.000") +
       "  y=" + rb.position.y.ToString("0.000") + "  已升高 " + (rb.position.y - y0).ToString("0.000") +
       "  峰值升高=" + (ymax - y0).ToString("0.000") + "  vel=" + rb.linearVelocity;