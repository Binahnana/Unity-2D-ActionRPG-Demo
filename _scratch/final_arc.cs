var sb = new System.Text.StringBuilder();
var go = GameObject.Find("Player");
var comp = go.GetComponent("player");
var type = comp.GetType();
var rb = go.GetComponent<Rigidbody2D>();
System.Reflection.BindingFlags B = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public;

sb.Append("当前生效值: ");
foreach (var f in new[] { "jumpVelocity", "riseGravityMultiplier", "apexGravityMultiplier", "fallGravityMultiplier", "apexSpeedThreshold", "airControl", "movespeed" })
    sb.Append(f + "=" + ((float)type.GetField(f, B).GetValue(comp)).ToString("0.##") + " ");
sb.Append("\n");

type.GetProperty("enabled").SetValue(comp, false);
Physics2D.simulationMode = SimulationMode2D.Script;
var fX = type.GetField("XInput", B);
var fG = type.GetField("groundedNow", B);

rb.position = new Vector2(-28.41f, -1.34f);
rb.linearVelocity = Vector2.zero;
Physics2D.SyncTransforms();
fX.SetValue(comp, 0f);
type.GetMethod("CheckGround").Invoke(comp, null);
type.GetMethod("FixMove").Invoke(comp, null);
Physics2D.Simulate(1f / 60f);
type.GetMethod("CheckGround").Invoke(comp, null);
float x0 = rb.position.x, y0 = rb.position.y, ymax = y0;
float tApex = -1f;
fX.SetValue(comp, 1f);
type.GetMethod("Jump").Invoke(comp, null);
int steps = 0;
for (int i = 0; i < 400; i++)
{
    type.GetMethod("FixMove").Invoke(comp, null);
    Physics2D.Simulate(1f / 60f);
    type.GetMethod("CheckGround").Invoke(comp, null);
    steps++;
    if (rb.position.y > ymax) { ymax = rb.position.y; tApex = steps / 60f; }
    if (i > 6 && (bool)fG.GetValue(comp)) break;
}
float air = steps / 60f;
sb.Append("实测: 滞空 " + air.ToString("0.00") + " 秒(" + steps + " 步)，升高 " + (ymax - y0).ToString("0.00") +
          "，水平位移 " + (rb.position.x - x0).ToString("0.00") + "，到达顶点用时 " + tApex.ToString("0.00") + " 秒\n");
sb.Append("对比原始(无三段重力、airControl=1): 滞空 1.72 秒 / 升高 3.61 / 水平 17.33\n");
sb.Append("滞空缩短 " + ((1f - air / 1.72f) * 100f).ToString("0") + "%，水平缩短 " + ((1f - (rb.position.x - x0) / 17.33f) * 100f).ToString("0") + "%\n");
sb.Append("JUMP 片段 0.25s → 一次滞空内会播 " + (air / 0.25f).ToString("0.0") + " 遍\n");

Physics2D.simulationMode = SimulationMode2D.FixedUpdate;
type.GetProperty("enabled").SetValue(comp, true);
fX.SetValue(comp, 0f);
rb.position = new Vector2(-28.41f, -1.34f);
rb.linearVelocity = Vector2.zero;
return sb.Append("已还原组件与物理模式").ToString();
