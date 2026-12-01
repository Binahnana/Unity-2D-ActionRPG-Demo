var sb = new System.Text.StringBuilder();
var ac = UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEditor.Animations.AnimatorController>("Assets/Animator/PlayerAnim.controller");
if (ac == null) return "找不到 controller";
var sm = ac.layers[0].stateMachine;

System.Func<object, UnityEditor.Animations.AnimatorState> asState = (cs) =>
    cs.GetType().GetProperty("state").GetValue(cs) as UnityEditor.Animations.AnimatorState;

var states = new System.Collections.Generic.Dictionary<string, UnityEditor.Animations.AnimatorState>();
foreach (var cs in sm.states) { var st = asState(cs); states[st.name] = st; }
sb.Append("状态: " + string.Join(",", states.Keys.ToArray()) + "\n");

// 1. 加 Bool 参数 IsAirborne
bool hasParam = false;
foreach (var p in ac.parameters) if (p.name == "IsAirborne") hasParam = true;
if (!hasParam)
{
    Array.Resize(ref ac.parameters, ac.parameters.Length + 1);
    ac.parameters[ac.parameters.Length - 1] = new AnimatorControllerParameter
    { name = "IsAirborne", type = AnimatorControllerParameterType.Bool, defaultBool = false };
    sb.Append("已新增参数 IsAirborne (Bool)\n");
}
else sb.Append("参数 IsAirborne 已存在\n");

UnityEditor.Animations.AnimatorCondition AirFalse = new AnimatorCondition { mode = UnityEditor.Animations.AnimatorConditionMode.IfNot, parameter = "IsAirborne", threshold = 0f };
UnityEditor.Animations.AnimatorCondition RunTrue = new AnimatorCondition { mode = UnityEditor.Animations.AnimatorConditionMode.If, parameter = "Isrun", threshold = 0f };
UnityEditor.Animations.AnimatorCondition RunFalse = new AnimatorCondition { mode = UnityEditor.Animations.AnimatorConditionMode.IfNot, parameter = "Isrun", threshold = 0f };
UnityEditor.Animations.AnimatorCondition AirTrue = new AnimatorCondition { mode = UnityEditor.Animations.AnimatorConditionMode.If, parameter = "IsAirborne", threshold = 0f };

// 2. JUMP 状态：删掉旧的 -> Exit（hasExitTime 那条是罪魁祸首），换成落地后 -> move / -> idle
var jump = states["JUMP"];
int removed = jump.transitions.Length;
jump.transitions = new UnityEditor.Animations.AnimatorStateTransition[0];
var toMove = jump.AddTransition(states["move"]);
toMove.hasExitTime = false; toMove.duration = 0.08f; toMove.fixedDuration = true;
toMove.conditions = new[] { AirFalse, RunTrue };
var toIdle = jump.AddTransition(states["idle"]);
toIdle.hasExitTime = false; toIdle.duration = 0.08f; toIdle.fixedDuration = true;
toIdle.conditions = new[] { AirFalse, RunFalse };
sb.Append("JUMP: 移除旧转移 " + removed + " 条(含 ->Exit)，新增 ->move / ->idle（落地即切）\n");

// 3. AnyState -> JUMP 改用 IsAirborne，并且不要自我重复触发
foreach (var at in sm.anyStateTransitions)
{
    if (at.destinationState != null && at.destinationState.name == "JUMP")
    {
        at.conditions = new[] { AirTrue };
        at.hasExitTime = false;
        at.duration = 0f; at.fixedDuration = true;
        var anyT = at as UnityEditor.Animations.AnimatorStateMachineTransition;
        if (anyT != null) anyT.canTransitionToSelf = false;
        sb.Append("AnyState->JUMP 条件改为 IsAirborne，canTransitionToSelf=false\n");
    }
}

// 4. JUMP 片段设为不循环：空中播完停在末帧，而不是反复重播整套跳跃
var clip = jump.motion as AnimationClip;
if (clip != null)
{
    var si = new UnityEditor.SerializedObject(clip);
    var loop = si.FindProperty("m_LoopTime");
    if (loop != null && loop.boolValue) { loop.boolValue = false; si.ApplyModifiedProperties(); sb.Append("JUMP 片段已改为不循环\n"); }
    else sb.Append("JUMP 片段本来就是 " + (loop == null ? "未知" : "不循环") + "，时长 " + clip.length.ToString("0.00") + " 秒\n");
}

// 5. idle <-> move 保持原样，确认条件在
foreach (var kv in states)
    foreach (var tr in kv.Value.transitions)
        sb.Append("   校验 " + kv.Key + " -> " + (tr.destinationState == null ? "Exit" : tr.destinationState.name) +
                  " hasExitTime=" + tr.hasExitTime + " 条件数=" + tr.conditions.Length + "\n");

UnityEditor.EditorUtility.SetDirty(ac);
UnityEditor.AssetDatabase.SaveAssets();
return sb.Append("已保存 controller").ToString();
