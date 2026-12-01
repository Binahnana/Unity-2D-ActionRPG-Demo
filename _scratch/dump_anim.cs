var sb = new System.Text.StringBuilder();
string path = "Assets/Animator/PlayerAnim.controller";
var ac = UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEditor.Animations.AnimatorController>(path);
if (ac == null) return "找不到 " + path;

sb.Append("参数:\n");
foreach (var p in ac.parameters) sb.Append("   " + p.name + " : " + p.type + "\n");

for (int l = 0; l < ac.layers.Length; l++)
{
    var sm = ac.layers[l].stateMachine;
    sb.Append("层[" + l + "] " + sm.name + "  状态数=" + sm.states.Count + "  AnyState转移=" + sm.anyStateTransitions.Count + "\n");
    foreach (var t in sm.anyStateTransitions)
    {
        var cnd = new System.Collections.Generic.List<string>();
        foreach (var c in t.conditions) cnd.Add(c.mode + " " + c.parameter + (c.mode == UnityEditor.Animations.AnimatorConditionMode.If || c.mode == UnityEditor.Animations.AnimatorConditionMode.IfNot ? "" : "=" + c.threshold));
        sb.Append("   AnyState -> " + (t.destinationState == null ? "null" : t.destinationState.name) +
                  "  条件[" + string.Join(", ", cnd.ToArray()) + "]  hasExitTime=" + t.hasExitTime + " exitTime=" + t.exitTime.ToString("0.00") + "\n");
    }
    foreach (var s in sm.states)
    {
        sb.Append("   状态 " + s.name + " motion=" + (s.motion == null ? "无" : s.motion.name) +
                  " 时长=" + (s.motion != null ? s.motion.length.ToString("0.00") : "-") + " 出向=" + s.transitions.Count + "\n");
        foreach (var t in s.transitions)
        {
            var cnd = new System.Collections.Generic.List<string>();
            foreach (var c in t.conditions) cnd.Add(c.mode + " " + c.parameter);
            sb.Append("        -> " + (t.destinationState == null ? "(子状态机/null)" : t.destinationState.name) +
                      "  条件[" + string.Join(",", cnd.ToArray()) + "] hasExitTime=" + t.hasExitTime +
                      " exitTime=" + t.exitTime.ToString("0.00") + " duration=" + t.duration.ToString("0.00") + "\n");
        }
    }
    sb.Append("   default = " + (sm.defaultState == null ? "null" : sm.defaultState.name) + "\n");
}
return sb.ToString();
