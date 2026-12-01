var sb = new System.Text.StringBuilder();
var rb = GameObject.Find("Player").GetComponent<Rigidbody2D>();
var st = UnityEditor.EditorPrefs.GetString("coast","").Split('|');
float t0 = float.Parse(st[0]), x0 = float.Parse(st[1]);
float dt = Time.time - t0, dx = rb.position.x - x0;
sb.Append("dt=" + dt.ToString("0.000") + " 秒  实际位移 dx=" + dx.ToString("0.00") +
          "  理想=" + (5f*dt).ToString("0.00") + "  达成率 " + (dt > 0.05f ? (dx/(5f*dt)*100f).ToString("0") + "%" : "时间没走") + "\n");
sb.Append("vel=" + rb.linearVelocity + " pos=" + rb.position + "\n");
// 从玩家脚底下方 0.2 处再往下打，避开自身碰撞盒
var down = Physics2D.Raycast(new Vector2(rb.position.x, rb.position.y - 1.6f), Vector2.down, 3f, ~0);
sb.Append("脚下方: " + (down.collider == null ? "空" : down.collider.gameObject.name + " 距离 " + down.distance.ToString("0.00")) + "\n");
// 玩家右侧 0.3 处打一条水平射线（从胸口高度），看有没有墙
var right = Physics2D.Raycast(new Vector2(rb.position.x + 1.5f, rb.position.y), Vector2.right, 3f, ~0);
sb.Append("右侧(从 x+1.5 起): " + (right.collider == null ? "空，无阻挡" : right.collider.gameObject.name + " 距离 " + right.distance.ToString("0.00")));
return sb.ToString();