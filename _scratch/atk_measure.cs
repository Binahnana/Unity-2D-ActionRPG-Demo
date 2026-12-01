var sb = new System.Text.StringBuilder();
var go = GameObject.Find("Player");
var comp = go.GetComponent("player");
var type = comp.GetType();
var anim = go.GetComponent<Animator>();
var rb = go.GetComponent<Rigidbody2D>();
System.Reflection.BindingFlags B = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public;

sb.Append("状态=attack? " + anim.GetCurrentAnimatorStateInfo(0).IsName("attack") + "  时长进度=" + anim.GetCurrentAnimatorStateInfo(0).normalizedTime.ToString("0.00") + "\n");

type.GetProperty("enabled").SetValue(comp, false);
Physics2D.simulationMode = SimulationMode2D.Script;
var fX = type.GetField("XInput", B);
var fA = type.GetField("attackingNow", B);
fX.SetValue(comp, 1f);
float x0 = rb.position.x;
rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
for (int i = 0; i < 30; i++) { type.GetMethod("FixMove").Invoke(comp, null); Physics2D.Simulate(1f / 60f); }
float dx = rb.position.x - x0;
sb.Append("攻击中: 强制 XInput=1 跑 30 步(0.5 秒) -> 位移 " + dx.ToString("0.000") + "  attackingNow=" + fA.GetValue(comp) + " vel=" + rb.linearVelocity + "\n");

Physics2D.simulationMode = SimulationMode2D.FixedUpdate;
type.GetProperty("enabled").SetValue(comp, true);
fX.SetValue(comp, 0f);
return sb.ToString();