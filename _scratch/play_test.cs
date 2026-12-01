var sb = new System.Text.StringBuilder();
var player = GameObject.Find("Player");
var rb = player.GetComponent<Rigidbody2D>();
var script = player.GetComponent<MonoBehaviour>();
if (script != null) { script.enabled = false; sb.Append("已临时关闭 player.cs; "); }
rb.position = new Vector2(-28.41f, -1.32f);
rb.linearVelocity = new Vector2(5f, 0f);
Physics2D.SyncTransforms();
sb.Append("起点 x=" + rb.position.x.ToString("0.00") + "，给定 5 单位/秒向右初速度（drag=0，摩擦=0，理想 1.2 秒走 6.00）");
return sb.ToString();
