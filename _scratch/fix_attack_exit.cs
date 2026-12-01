var sb = new System.Text.StringBuilder();
var ac = UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEditor.Animations.AnimatorController>("Assets/Animator/PlayerAnim.controller");
var sm = ac.layers[0].stateMachine;
var stf = typeof(UnityEditor.Animations.ChildAnimatorState).GetProperty("state");
var states = new System.Collections.Generic.Dictionary<string, UnityEditor.Animations.AnimatorState>();
foreach (var cs in sm.states) { var st = stf.GetValue(cs) as UnityEditor.Animations.AnimatorState; states[st.name] = st; }

var atk = states["attack"];
// 攻击必须播完才离开，所以出向转移全部 hasExitTime = true, exitTime = 1.0
foreach (var t in atk.transitions)
{
    t.hasExitTime = true;
    t.exitTime = 1.0f;
    t.duration = 0.08f;
    t.hasFixedDuration = true;
    sb.Append("attack -> " + (t.destinationState == null ? "?" : t.destinationState.name) + " 改为等片段播完(exitTime=1.0)\n");
}

// 攻击片段本身不该循环（它只有 0.5 秒，播完就该走）
var clip = atk.motion as AnimationClip;
if (clip != null && clip.isLooping)
{
    var cso = new UnityEditor.SerializedObject(clip);
    var lp = cso.FindProperty("m_AnimationClipSettings.m_LoopTime");
    if (lp == null) sb.Append("attack 片段 loop 字段没找到（不影响：exitTime=1.0 会在第一轮播完时触发）\n");
    else { lp.boolValue = false; cso.ApplyModifiedProperties(); UnityEditor.EditorUtility.SetDirty(clip); sb.Append("attack 片段 loop -> false\n"); }
}
UnityEditor.AssetDatabase.SaveAssets();

// 全表复核
foreach (var kv in states)
    foreach (var t in kv.Value.transitions)
        sb.Append("  " + kv.Key + " -> " + (t.isExit ? "Exit" : (t.destinationState == null ? "?" : t.destinationState.name)) +
                  " hasExitTime=" + t.hasExitTime + " exitTime=" + t.exitTime.ToString("0.00") + " 条件数=" + t.conditions.Length + "\n");
foreach (var t in sm.anyStateTransitions)
    sb.Append("  AnyState -> " + t.destinationState.name + " hasExitTime=" + t.hasExitTime + " 条件数=" + t.conditions.Length + "\n");
return sb.ToString();
