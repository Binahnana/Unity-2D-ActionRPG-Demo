var sb = new System.Text.StringBuilder();
var go = GameObject.Find("Player");
var comp = go.GetComponent("player");
var type = comp.GetType();
var anim = go.GetComponent<Animator>();
var rb = go.GetComponent<Rigidbody2D>();
System.Reflection.BindingFlags B = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public;

int hAtk = Animator.StringToHash("attack");
var stf = type.GetField("attackingNow", B);

sb.Append("当前 Animator 状态=" + anim.GetCurrentAnimatorStateInfo(0).shortNameHash + "(attack hash=" + hAtk + ") attackingNow=" + stf.GetValue(comp) + "\n");
sb.Append("组件已启用=" + type.GetProperty("enabled").GetValue(comp) + "  位置=" + go.transform.position);
return sb.ToString();
