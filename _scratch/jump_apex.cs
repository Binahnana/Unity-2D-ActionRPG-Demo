var sb = new System.Text.StringBuilder();
var rb = GameObject.Find("Player").GetComponent<Rigidbody2D>();
float t0 = UnityEditor.EditorPrefs.GetFloat("jump_t0"), y0 = UnityEditor.EditorPrefs.GetFloat("jump_y0");
sb.Append("dt=" + (Time.time - t0).ToString("0.000") + " 秒  起点 y=" + y0.ToString("0.000") +
          "  当前 y=" + rb.position.y.ToString("0.000") + "  vel=" + rb.linearVelocity + "\n");
sb.Append("理论最高点 = 起点 + " + (8.5f*8.5f/(2f*9.81f)).ToString("0.00") + " (jumpVelocity 8.5² / 2g)");
return sb.ToString();