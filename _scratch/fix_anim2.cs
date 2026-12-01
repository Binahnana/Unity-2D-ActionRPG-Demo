var sb = new System.Text.StringBuilder();
var ac = UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEditor.Animations.AnimatorController>("Assets/Animator/PlayerAnim.controller");
if (ac == null) return "找不到 controller";
var sm = ac.layers[0].stateMachine;

System.Func<object, UnityEditor.Animations.AnimatorState> asState = (cs) =>
    cs.GetType().GetProperty("state").GetValue(cs) as UnityEditor.Animations.AnimatorState;

var states = new System.Collections.Generic.Dictionary<string, UnityEditor.Animations.AnimatorState>();
foreach (var cs in sm.states) { var st = asState(cs); states[st.name] = st; }

// 1. Bool 参数 IsAirborne
var plist = new System.Collections.Generic.List<AnimatorControllerParameter>(ac.parameters);
bool has = false;
foreach (var p in plist) if (p.name == "IsAirborne") has = true;
if (!has)
{
    plist.Add(new AnimatorControllerParameter { name = "IsAirborne", type = AnimatorControllerParameterType.Bool, defaultBool = false });
    ac.parameters = plist.ToArray();
    sb.Append("新增参数 IsAirborne(Bool)\n");
}
else sb.Append("参数 IsAirborne 已存在\n");

System.Func<string, bool, UnityEditor.Animations.AnimatorCondition> C = (p, ifTrue) => new UnityEditor.Animations.AnimatorCondition
{
    mode = ifTrue ? UnityEditor.Animations.AnimatorConditionMode.If : UnityEditor.Animations.AnimatorConditionMode.IfNot,
    parameter = p, threshold = 0f
};

// 2. JUMP：清掉旧的 -> Exit，换成落地 -> move / -> idle
var jump = states["JUMP"];
int removed = jump.transitions.Length;
jump.transitions = new UnityEditor.Animations.AnimatorStateTransition[0];

var toMove = jump.AddTransition(states["move"]);
toMove.hasExitTime = false; toMove.duration = 0.06f; toMove.hasFixedDuration = true;
toMove.conditions = new[] { C("IsAirborne", false), C("Isrun", true) };

var toIdle = jump.AddTransition(states["idle"]);
toIdle.hasExitTime = false; toIdle.duration = 0.06f; toIdle.hasFixedDuration = true;
toIdle.conditions = new[] { C("IsAirborne", false), C("Isrun", false) };
sb.Append("JUMP 移除旧转移 " + removed + " 条(含 ->Exit)，新增 ->move / ->idle\n");

// 3. AnyState -> JUMP 用 IsAirborne，避免空中反复重触发
foreach (var at in sm.anyStateTransitions)
{
    if (at.destinationState == null || at.destinationState.name != "JUMP") continue;
    at.conditions = new[] { C("IsAirborne", true) };
    at.hasExitTime = false;
    at.duration = 0f; at.hasFixedDuration = true;
    at.canTransitionToSelf = false;
    sb.Append("AnyState->JUMP 改为 IsAirborne 驱动，canTransitionToSelf=false\n");
}

// 4. JUMP 片段不循环：空中播完停末帧
var clip = jump.motion as AnimationClip;
if (clip != null)
{
    var si = new UnityEditor.SerializedObject(clip);
    var lp = si.FindProperty("m_LoopTime");
    sb.Append("JUMP 片段时长=" + clip.length.ToString("0.00") + " 原 loop=" + lp.boolValue);
    if (lp.boolValue) { lp.boolValue = false; si.ApplyModifiedProperties(); sb.Append(" -> 已改为不循环\n"); }
    else sb.Append(" (本来就不循环)\n");
}

// 5. 校验全表
foreach (var kv in states)
    foreach (var tr in kv.Value.transitions)
        sb.Append("   " + kv.Key + " -> " + (tr.isExit ? "Exit" : (tr.destinationState == null ? "?" : tr.destinationState.name)) +
                  " hasExitTime=" + tr.hasExitTime + " 条件数=" + tr.conditions.Length + "\n");
foreach (var at in sm.anyStateTransitions)
    sb.Append("   AnyState -> " + at.destinationState.name + " 条件数=" + at.conditions.Length + " hasExitTime=" + at.hasExitTime + "\n");

UnityEditor.EditorUtility.SetDirty(ac);
UnityEditor.AssetDatabase.SaveAssets();
return sb.Append("controller 已保存").ToString();
