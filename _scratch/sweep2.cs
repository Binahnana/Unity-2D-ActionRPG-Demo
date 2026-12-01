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
float ms = (float)type.GetField("movespeed", B).GetValue(comp);
float ac = (float)type.GetField("airControl", B).GetValue(comp);

sb.Append("movespeed=" + ms + " airControl=" + ac + "\n");
sb.Append("  v0  rise apex fall | 滞空s | 升高 | 水平 | 备注\n");

float[] v0s = new float[] { 8.5f, 9.5f, 10.5f, 11.5f, 12.5f };
float[][] bands = new float[][] {
    new float[] { 1.2f, 3.2f, 2.2f },
    new float[] { 1.3f, 4.5f, 2.8f },
    new float[] { 1.5f, 6.0f, 3.5f },
};

foreach (var c in bands)
{
    type.GetField("riseGravityMultiplier", B).SetValue(comp, c[0]);
    type.GetField("apexGravityMultiplier", B).SetValue(comp, c[1]);
    type.GetField("fallGravityMultiplier", B).SetValue(comp, c[2]);
    foreach (float v0 in v0s)
    {
        type.GetField("jumpVelocity", B).SetValue(comp, v0);
        rb.position = new Vector2(-28.41f, -1.34f);
        rb.linearVelocity = Vector2.zero;
        Physics2D.SyncTransforms();
        fX.SetValue(comp, 0f);
        mCheck.Invoke(comp, null); mFix.Invoke(comp, null); Physics2D.Simulate(1f / 60f);
        mCheck.Invoke(comp, null);
        float x0 = rb.position.x, y0 = rb.position.y, ymax = y0;
        fX.SetValue(comp, 1f);
        mJump.Invoke(comp, null);
        int steps = 0;
        for (int i = 0; i < 400; i++)
        {
            mFix.Invoke(comp, null); Physics2D.Simulate(1f / 60f); mCheck.Invoke(comp, null);
            steps++;
            if (rb.position.y > ymax) ymax = rb.position.y;
            if (i > 6 && (bool)fG.GetValue(comp)) break;
        }
        float air = steps / 60f, h = ymax - y0, dx = rb.position.x - x0;
        string note = (h >= 3.58f ? "够坑跳 " : "不够坑跳 ") + (air <= 1.0f ? "滞空<=1.0 ✓" : "");
        sb.Append("  " + v0.ToString("0.0") + "  " + c[0].ToString("0.0") + "  " + c[1].ToString("0.0") + "  " + c[2].ToString("0.0") +
                  " | " + air.ToString("0.00") + " | " + h.ToString("0.00") + " | " + dx.ToString("0.00") + " | " + note + "\n");
    }
    sb.Append("\n");
}

// 收尾：先不写回，等确认后再定
type.GetField("jumpVelocity", B).SetValue(comp, 8.5f);
type.GetField("riseGravityMultiplier", B).SetValue(comp, 1.2f);
type.GetField("apexGravityMultiplier", B).SetValue(comp, 3.2f);
type.GetField("fallGravityMultiplier", B).SetValue(comp, 2.2f);
Physics2D.simulationMode = SimulationMode2D.FixedUpdate;
type.GetProperty("enabled").SetValue(comp, true);
fX.SetValue(comp, 0f);
rb.position = new Vector2(-28.41f, -1.34f);
rb.linearVelocity = Vector2.zero;
return sb.Append("已复位到 8.5 / 1.2 / 3.2 / 2.2").ToString();
