var sb = new System.Text.StringBuilder();
var ac = UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEditor.Animations.AnimatorController>("Assets/Animator/PlayerAnim.controller");
var sm = ac.layers[0].stateMachine;
sb.Append("AnyState 转移明细:\n");
foreach (var t in sm.anyStateTransitions)
    sb.Append("  -> " + (t.destinationState == null ? "?" : t.destinationState.name) +
              " mute=" + t.mute + " solo=" + t.solo + " hasExitTime=" + t.hasExitTime +
              " duration=" + t.duration.ToString("0.00") + " 条件数=" + t.conditions.Length +
              (t.conditions.Length > 0 ? " [mode=" + t.conditions[0].mode + " p=" + t.conditions[0].parameter + "]" : "") + "\n");
var stf = typeof(UnityEditor.Animations.ChildAnimatorState).GetProperty("state");
foreach (var cs in sm.states) {
    var stt = stf.GetValue(cs) as UnityEditor.Animations.AnimatorState;
    foreach (var t in stt.transitions)
        sb.Append("  " + stt.name + " -> " + (t.destinationState == null ? "Exit" : t.destinationState.name) +
                  " mute=" + t.mute + " solo=" + t.solo + " hasExitTime=" + t.hasExitTime + " exitTime=" + t.exitTime.ToString("0.00") + "\n");
}
sb.Append("层 weight=" + ac.layers[0].defaultWeight + " avatarMask=" + (ac.layers[0].avatarMask == null ? "无" : "有") + "\n");

// 同步强制求值
var anim = GameObject.Find("Player").GetComponent<Animator>();
anim.SetTrigger("Isattack");
anim.Update(0.3f);
var st = anim.GetCurrentAnimatorStateInfo(0);
sb.Append("SetTrigger + Update(0.3) 之后: attack? " + st.IsName("attack") + " idle? " + st.IsName("idle") +
          " move? " + st.IsName("move") + " JUMP? " + st.IsName("JUMP") + " 进度=" + st.normalizedTime.ToString("0.00") +
          " InTransition=" + anim.IsInTransition(0));
return sb.ToString();