var sb = new System.Text.StringBuilder();
var player = GameObject.Find("Player");
var rb = player.GetComponent<Rigidbody2D>();
float moved = rb.position.x - (-28.41f);
sb.Append("实测: x=" + rb.position.x.ToString("0.00") + " (移动 " + moved.ToString("0.00") + " / 理想 6.00) y=" + rb.position.y.ToString("0.00") +
          " vel=" + rb.linearVelocity + "\n");
var down = Physics2D.Raycast(new Vector2(rb.position.x, rb.position.y + 0.5f), Vector2.down, 3f, ~0);
sb.Append("脚下: " + (down.collider == null ? "空" : down.collider.gameObject.name + " 距离 " + down.distance.ToString("0.00")) + "\n");
return sb.ToString();