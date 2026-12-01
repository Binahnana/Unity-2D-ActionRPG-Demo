var sb = new System.Text.StringBuilder();
var go = GameObject.Find("Player");
var comp = go.GetComponent("player");
var type = comp.GetType();
var rb = go.GetComponent<Rigidbody2D>();
System.Reflection.BindingFlags B = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public;

type.GetProperty("enabled").SetValue(comp, false);
Physics2D.simulationMode = SimulationMode2D.Script;

var fX = type.GetField("XInput", B);
var fG = type.GetField("groundedNow", B);
var mCheck = type.GetMethod("CheckGround");
var mFix = type.GetMethod("FixMove");
var mJump = type.GetMethod("Jump");
float jv = (float)type.GetField("jumpVelocity", B).GetValue(comp);
float ms = (float)type.GetField("movespeed", B).GetValue(comp);
float ac = (float)type.GetField("airControl", B).GetValue(comp);

sb.Append("固定: jumpVelocity=" + jv + " movespeed=" + ms + " airControl=" + ac + "\n");
sb.Append("rise apex fall | 滞空s 步数 | 升高 | 水平位移\n");

float[][] combos = new float[][] {
    new float[] { 1f, 1f, 1f },        // 纯原重力参照
    new float[] { 1.2f, 2f, 1.7f },    // 上一版（只有下落加成）
    new float[] { 1.2f, 3.2f, 2.2f },  // 本次默认
    new float[] { 1.3f, 4.5f, 2.8f },
    new float[] { 1.5f, 6f, 3.5f },
};

foreach (var c in combos)
{
    type.GetField("riseGravityMultiplier", B).SetValue(comp, c[0]);
    type.GetField("apexGravityMultiplier", B).SetValue(comp, c[1]);
    type.GetField("fallGravityMultiplier", B).SetValue(comp, c[2]);

    rb.position = new Vector2(-28.41f, -1.34f);
    rb.linearVelocity = Vector2.zero;
    Physics2D.SyncTransforms();
    fX.SetValue(comp, 0f);
    mCheck.Invoke(comp, null);
    mFix.Invoke(comp, null);
    Physics2D.Simulate(1f / 60f);
    mCheck.Invoke(comp, null);
    float x0 = rb.position.x, y0 = rb.position.y, ymax = y0;

    fX.SetValue(comp, 1f);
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
    sb.Append("  " + c[0].ToString("0.0") + "  " + c[1].ToString("0.0") + "  " + c[2].ToString("0.0") +
              "  | " + (steps / 60f).ToString("0.00") + " " + steps.ToString("000") +
              "  | " + (ymax - y0).ToString("0.00") + " | " + (rb.position.x - x0).ToString("0.00") +
              (landed ? "" : " (超时)") + "\n");
}

// 恢复成"本次默认"并收尾
type.GetField("riseGravityMultiplier", B).SetValue(comp, 1.2f);
type.GetField("apexGravityMultiplier", B).SetValue(comp, 3.2f);
type.GetField("fallGravityMultiplier", B).SetValue(comp, 2.2f);
Physics2D.simulationMode = SimulationMode2D.FixedUpdate;
type.GetProperty("enabled").SetValue(comp, true);
fX.SetValue(comp, 0f);
rb.position = new Vector2(-28.41f, -1.34f);
rb.linearVelocity = Vector2.zero;
return sb.Append("已恢复参数并启用组件").ToString();
