var sb = new System.Text.StringBuilder();
var go = GameObject.Find("Player");
var comp = go.GetComponent("player");
var type = comp.GetType();
var anim = go.GetComponent<Animator>();
var rb = go.GetComponent<Rigidbody2D>();
System.Reflection.BindingFlags B = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public;

type.GetProperty("enabled").SetValue(comp, false);
Physics2D.simulationMode = SimulationMode2D.Script;
var fQ = type.GetField("queuedJump", B);
rb.position = new Vector2(-28.41f, -1.34f);
rb.linearVelocity = Vector2.zero;
Physics2D.SyncTransforms();

anim.ResetTrigger("Isattack"); anim.SetTrigger("Isattack"); anim.Update(0.05f);
type.GetMethod("CheckGround").Invoke(comp, null);
type.GetMethod("Jump").Invoke(comp, null);          // 攻击中按跳
float y0 = rb.position.y;
for (int i = 0; i < 10; i++) { type.GetMethod("FixMove").Invoke(comp, null); Physics2D.Simulate(1f/60f); }
sb.Append("攻击中按跳后 10 步: vel=" + rb.linearVelocity + " 升高=" + (rb.position.y - y0).ToString("0.000") +
          " queuedJump=" + fQ.GetValue(comp) + (((bool)fQ.GetValue(comp)) ? " (已排队)" : " (没排队 ✗)") + "\n");

anim.Update(1.0f);                                   // 攻击播完
sb.Append("攻击结束状态 idle? " + anim.GetCurrentAnimatorStateInfo(0).IsName("idle") + "\n");
y0 = rb.position.y;
for (int i = 0; i < 20; i++) { type.GetMethod("FixMove").Invoke(comp, null); Physics2D.Simulate(1f/60f); }
sb.Append("结束后 20 步: 升高=" + (rb.position.y - y0).ToString("0.000") + " vel=" + rb.linearVelocity +
          (((rb.position.y - y0) > 0.5f) ? "  自动补跳 ✓" : "  没跳 ✗"));

Physics2D.simulationMode = SimulationMode2D.FixedUpdate;
type.GetProperty("enabled").SetValue(comp, true);
rb.position = new Vector2(-28.41f, -1.34f); rb.linearVelocity = Vector2.zero;
return sb.ToString();