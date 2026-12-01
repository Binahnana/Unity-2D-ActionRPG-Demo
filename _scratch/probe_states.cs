var sb = new System.Text.StringBuilder();
var ac = UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEditor.Animations.AnimatorController>("Assets/Animator/PlayerAnim.controller");
var sm = ac.layers[0].stateMachine;

var t = typeof(UnityEditor.Animations.ChildAnimatorState);
var members = new System.Collections.Generic.List<string>();
foreach (var m in t.GetFields()) members.Add("field:" + m.Name + "(" + m.FieldType.Name + ")");
foreach (var m in t.GetProperties()) members.Add("prop:" + m.Name);
sb.Append("ChildAnimatorState 成员: " + string.Join(", ", members.ToArray()) + "\n");

var stField = t.GetField("state");
foreach (var cs in sm.states)
{
    var st = stField == null ? null : stField.GetValue(cs) as UnityEditor.Animations.AnimatorState;
    if (st == null) { sb.Append("  取不到 state（字段名可能不是 state）\n"); continue; }
    var clip = st.motion as AnimationClip;
    string loop = clip == null ? "-" : (clip.isLooping ? "循环" : "不循环→停末帧");
    sb.Append("  " + st.name + "  motion=" + (st.motion == null ? "无" : st.motion.name) +
              " 时长=" + (clip == null ? "?" : clip.length.ToString("0.00")) + " loop=" + loop +
              " 出向转移=" + st.transitions.Length + "\n");
}
sb.Append("\nanyStateTransitions=" + sm.anyStateTransitions.Length + " 参数=" + ac.parameters.Length);
return sb.ToString();
