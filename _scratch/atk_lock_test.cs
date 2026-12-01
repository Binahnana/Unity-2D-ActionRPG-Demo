var sb = new System.Text.StringBuilder();
var go = GameObject.Find("Player");
var comp = go.GetComponent("player");
var type = comp.GetType();
var anim = go.GetComponent<Animator>();
var rb = go.GetComponent<Rigidbody2D>();
System.Reflection.BindingFlags B = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public;

type.GetProperty("enabled").SetValue(comp, false);
Physics2D.simulationMode = SimulationMode2D.Script;
var fX = type.GetField("XInput", B);
var fA = type.GetField("attackingNow", B);

rb.position = new Vector2(-28.41f, -1.34f);
rb.linearVelocity = Vector2.zero;
Physics2D.SyncTransforms();

// 进入攻击态（同步推进 Animator）
anim.ResetTrigger("Isattack");
anim.SetTrigger("Isattack");
anim.Update(0.05f);
sb.Append("当前在 attack? " + anim.GetCurrentAnimatorStateInfo(0).IsName("attack") + "\n");

fX.SetValue(comp, 1f);
float x0 = rb.position.x;
for (int i = 0; i < 30; i++) { type.GetMethod("FixMove").Invoke(comp, null); Physics2D.Simulate(1f / 60f); }
float dxAtk = rb.position.x - x0;
sb.Append("【攻击中】强制 XInput=1 跑 30 步(0.5s)：位移 " + dxAtk.ToString("0.000") +
          "  attackingNow=" + fA.GetValue(comp) + " vel=" + rb.linearVelocity + "\n");

// 让攻击播完，离开 attack 态
anim.Update(1.0f);
sb.Append("攻击播完后状态: attack? " + anim.GetCurrentAnimatorStateInfo(0).IsName("attack") +
          " idle? " + anim.GetCurrentAnimatorStateInfo(0).IsName("idle") +
          " move? " + anim.GetCurrentAnimatorStateInfo(0).IsName("move") + "\n");

rb.position = new Vector2(-28.41f, -1.34f);
rb.linearVelocity = Vector2.zero;
Physics2D.SyncTransforms();
float x1 = rb.position.x;
for (int i = 0; i < 30; i++) { type.GetMethod("FixMove").Invoke(comp, null); Physics2D.Simulate(1f / 60f); }
float dxFree = rb.position.x - x1;
sb.Append("【非攻击对照】同样条件：位移 " + dxFree.ToString("0.000") + "  attackingNow=" + fA.GetValue(comp) + " vel=" + rb.linearVelocity + "\n");

sb.Append(dxAtk < 0.05f && dxFree > 3f ? "判定: 攻击期间被钉住、平时正常 ✓" : "判定: 不符合预期 ✗");

Physics2D.simulationMode = SimulationMode2D.FixedUpdate;
type.GetProperty("enabled").SetValue(comp, true);
fX.SetValue(comp, 0f);
rb.position = new Vector2(-28.41f, -1.34f);
rb.linearVelocity = Vector2.zero;
return sb.ToString();
