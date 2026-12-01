var sb = new System.Text.StringBuilder();
var ac = UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEditor.Animations.AnimatorController>("Assets/Animator/PlayerAnim.controller");
var stf = typeof(UnityEditor.Animations.ChildAnimatorState).GetProperty("state");
foreach (var cs in ac.layers[0].stateMachine.states)
{
    var st = stf.GetValue(cs) as UnityEditor.Animations.AnimatorState;
    if (st.name != "JUMP") continue;
    var clip = st.motion as AnimationClip;
    if (clip == null) { sb.Append("JUMP 的 motion 不是 AnimationClip（" + (st.motion == null ? "null" : st.motion.GetType().Name) + "）"); break; }
    sb.Append("clip=" + clip.name + " 时长=" + clip.length.ToString("0.000") + "s isLooping=" + clip.isLooping);
    var si = new UnityEditor.SerializedObject(clip);
    var it = si.GetIterator(); bool en = true; var found = new System.Collections.Generic.List<string>();
    while (it.NextVisible(en)) { en = false; if (it.name.ToLower().Contains("loop")) found.Add(it.propertyPath + "=" + (it.propertyType == UnityEditor.SerializedPropertyType.Boolean ? it.boolValue.ToString() : it.propertyType.ToString())); }
    sb.Append(" | loop 相关序列化属性: " + (found.Count == 0 ? "无" : string.Join(",", found.ToArray())));
    break;
}
return sb.ToString();