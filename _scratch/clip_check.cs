var sb = new System.Text.StringBuilder();
var ac = UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEditor.Animations.AnimatorController>("Assets/Animator/PlayerAnim.controller");
var stf = typeof(UnityEngine.Animations.ChildAnimatorState).GetProperty("state");
foreach (var cs in ac.layers[0].stateMachine.states) {
    var st = stf.GetValue(cs) as UnityEditor.Animations.AnimatorState;
    if (st.name != "JUMP") continue;
    var clip = st.motion as AnimationClip;
    if (clip == null) { sb.Append("JUMP motion 不是 clip: " + (st.motion==null?"null":st.motion.GetType().Name)); break; }
    sb.Append("JUMP clip=" + clip.name + " 时长=" + clip.length.ToString("0.00") + "s  isLooping=" + clip.isLooping +
              "  帧数=" + (clip.frameCount) + "  采样率=" + clip.frameRate);
    // 滞空约 1.57s，比较一下
    sb.Append(" | 滞空约 1.57s，clip " + (clip.length < 1.57 ? "短于滞空 → 会重播/停末帧" : "长于滞空 → 正好"));
    break;
}
return sb.ToString();