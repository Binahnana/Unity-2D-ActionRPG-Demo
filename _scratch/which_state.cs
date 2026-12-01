var sb = new System.Text.StringBuilder();
var anim = GameObject.Find("Player").GetComponent<Animator>();
string[] names = { "idle", "move", "attack", "takedamage", "die", "JUMP" };
var st = anim.GetCurrentAnimatorStateInfo(0);
sb.Append("当前 shortNameHash=" + st.shortNameHash + " fullPath=" + st.fullPathHash + " normalizedTime=" + st.normalizedTime.ToString("0.000") + " 匹配: ");
foreach (var n in names) if (st.IsName(n)) sb.Append("[" + n + "]");
sb.Append("\nIsInTransition=" + anim.IsInTransition(0));
if (anim.IsInTransition(0))
{
    var nx = anim.GetNextAnimatorStateInfo(0);
    sb.Append("  下一状态: ");
    foreach (var n in names) if (nx.IsName(n)) sb.Append("[" + n + "]");
    sb.Append(" normalizedTime=" + nx.normalizedTime.ToString("0.000"));
}
sb.Append("\n各状态 hash: ");
foreach (var n in names) sb.Append(n + "=" + Animator.StringToHash(n) + " ");
sb.Append("\n触发器 Isattack 是否还在: ");
var ps = new System.Collections.Generic.List<string>();
foreach (var prm in anim.parameters) ps.Add(prm.name + "=" + prm.type);
sb.Append(string.Join(",", ps.ToArray()));
return sb.ToString();