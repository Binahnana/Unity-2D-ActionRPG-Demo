var sb = new System.Text.StringBuilder();
var go = GameObject.Find("Player");
var comp = go.GetComponent("player");
var type = comp.GetType();
var rb = go.GetComponent<Rigidbody2D>();
System.Reflection.BindingFlags B = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public;

comp.GetType().GetProperty("enabled").SetValue(comp, false);   // 不让 Update 干扰
Physics2D.simulationMode = SimulationMode2D.Script;

var fX = type.GetField("XInput", B);
var fG = type.GetField("groundedNow", B);
var mCheck = type.GetMethod("CheckGround");
var mFix = type.GetMethod("FixMove");
var mJump = type.GetMethod("Jump");

float airCtrl = (float)type.GetField("airControl", B).GetValue(comp);
float fallG = (float)type.GetField("fallGravityMultiplier", B).GetValue(comp);
float jv = (float)type.GetField("jumpVelocity", B).GetValue(comp);
float ms = (float)type.GetField("movespeed", B).GetValue(comp);
sb.Append("参数: movespeed=" + ms + " jumpVelocity=" + jv + " airControl=" + airCtrl + " fallGravityMul=" + fallG + "\n");

fX.SetValue(comp, 1f);
mCheck.Invoke(comp, null);
mFix.Invoke(comp, null);
Physics2D.Simulate(1f / 60f);
mCheck.Invoke(comp, null);
float x0 = rb.position.x, y0 = rb.position.y, ymax = y0;
mJump.Invoke(comp, null);

int steps = 0; bool landed = false;
for (int i = 0; i < 400; i++)
{
    mFix.Invoke(comp, null);
    Physics2D.Simulate(1f / 60f);
    mCheck.Invoke(comp, null);
    steps++;
    if (rb.position.y > ymax) ymax = rb.position.y;
    if (i > 6 && (bool)fG.GetValue(comp)) { landed = true; break; }
}
float airTime = steps / 60f;
float dx = rb.position.x - x0;
sb.Append("实测: 滞空 " + airTime.ToString("0.00") + " 秒(" + steps + " 步)，" +
          "最高点升高 " + (ymax - y0).ToString("0.00") + "，水平位移 " + dx.ToString("0.00") + " 单位" +
          (landed ? "，已落地" : "，未落地(400步超时)") + "\n");

// 对照：如果空中水平速度不打折（你现在的行为）
sb.Append("对照: airControl=1 时同样滞空会走 " + (ms * airTime).ToString("0.00") + " 单位\n");
// 对照：没有下落重力加成时的滞空
float tRise = jv / 9.81f;
float h = jv * jv / (2f * 9.81f);
float tFallOld = tRise;
float tFallNew = Mathf.Sqrt(2f * h / (9.81f * fallG));
sb.Append("解析: 上升 " + tRise.ToString("0.00") + "s，下落 原" + tFallOld.ToString("0.00") + "s / 现" + tFallNew.ToString("0.00") + "s，" +
          "总滞空 原" + (2 * tRise).ToString("0.00") + "s / 现" + (tRise + tFallNew).ToString("0.00") + "s\n");
sb.Append("原行为水平位移 ≈ " + (ms * 2f * tRise).ToString("0.00") + " 单位 → 现在 " + (ms * airCtrl * (tRise + tFallNew)).ToString("0.00") + " 单位");

Physics2D.simulationMode = SimulationMode2D.Update;
comp.GetType().GetProperty("enabled").SetValue(comp, true);
return sb.ToString();
