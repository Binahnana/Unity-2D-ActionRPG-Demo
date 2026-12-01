var sb = new System.Text.StringBuilder();
var ac = UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEditor.Animations.AnimatorController>("Assets/Animator/PlayerAnim.controller");
if (ac == null) return "找不到 controller";
var sm = ac.layers[0].stateMachine;

System.Func<object, UnityEditor.Animations.AnimatorState> asState = (cs) =>
    cs.GetType().GetProperty("state").GetValue(cs) as UnityEditor.Animations.AnimatorState;

var states = new System.Collections.Generic.Dictionary<string, UnityEditor.Animations.AnimatorState>();
foreach (var cs in sm.states)
{
    var st = asState(cs);
    if (st == null) { sb.Append("某个 ChildAnimatorState 取不到 state\n"); continue; }
    states[st.name] = st;
}
sb.Append("状态: " + string.Join(",", states.Keys.ToArray()) + "\n");
if (!states.ContainsKey("JUMP")) return sb.Append("没有 JUMP 状态，中止").ToString();

var plist = new System.Collections.Generic.List<AnimatorControllerParameter>(ac.parameters);
bool has = false;
foreach (var p in plist) if (p.name == "IsAirborne") has = true;
if (!has)
{
    plist.Add(new AnimatorControllerParameter { name = "IsAirborne", type = AnimatorControllerParameterType.Bool, defaultBool = false });
    ac.parameters = plist.ToArray();
    sb.Append("新增 IsAirborne\n");
}
else sb.Append("IsAirborne 已存在\n");

System.Func<string, bool, UnityEditor.Animations.AnimatorCondition> C = (p, ifTrue) => new UnityEditor.Animations.AnimatorCondition
{
    mode = ifTrue ? UnityEditor.Animations.AnimatorConditionMode.If : UnityEditor.Animations.AnimatorConditionMode.IfNot,
    parameter = p, threshold = 0f
};

var jump = states["JUMP"];
sb.Append("JUMP 原有转移数=" + jump.transitions.Length + "\n");
jump.transitions = new UnityEditor.Animations.AnimatorStateTransition[0];
sb.Append("已清空\n");

if (!states.ContainsKey("move")) return sb.Append("没有 move 状态，中止").ToString();
if (!states.ContainsKey("idle")) return sb.Append("没有 idle 状态，中止").ToString();

var toMove = jump.AddTransition(states["move"]);
sb.Append("AddTransition(move) -> " + (toMove == null ? "NULL <<<" : "ok") + "\n");
if (toMove != null)
{
    toMove.hasExitTime = false; toMove.duration = 0.06f; toMove.hasFixedDuration = true;
    toMove.conditions = new[] { C("IsAirborne", false), C("Isrun", true) };
}
var toIdle = jump.AddTransition(states["idle"]);
sb.Append("AddTransition(idle) -> " + (toIdle == null ? "NULL <<<" : "ok") + "\n");
if (toIdle != null)
{
    toIdle.hasExitTime = false; toIdle.duration = 0.06f; toIdle.hasFixedDuration = true;
    toIdle.conditions = new[] { C("IsAirborne", false), C("Isrun", false) };
}

int anyCount = 0;
foreach (var at in sm.anyStateTransitions)
{
    anyCount++;
    if (at == null) { sb.Append("anyState 转移里有 null\n"); continue; }
    if (at.destinationState == null) { sb.Append("anyState 转移目标为 null（指向子状态机？）\n"); continue; }
    if (at.destinationState.name != "JUMP") continue;
    at.conditions = new[] { C("IsAirborne", true) };
    at.hasExitTime = false; at.duration = 0f; at.hasFixedDuration = true; at.canTransitionToSelf = false;
    sb.Append("AnyState->JUMP 已改为 IsAirborne 驱动\n");
}
sb.Append("anyStateTransitions 总数=" + anyCount + "\n");

var clip = jump.motion as AnimationClip;
if (clip == null) sb.Append("JUMP 的 motion 不是单个 AnimationClip（" + (jump.motion == null ? "null" : jump.motion.GetType().Name) + "），跳过循环设置\n");
else
{
    var si = new UnityEditor.SerializedObject(clip);
    var lp = si.FindProperty("m_LoopTime");
    if (lp == null) sb.Append("找不到 m_LoopTime 属性\n");
    else { sb.Append("JUMP clip 时长=" + clip.length.ToString("0.00") + " loop=" + lp.boolValue + (lp.boolValue ? " -> 关闭" : "")); lp.boolValue = false; si.ApplyModifiedProperties(); sb.Append("\n"); }
}

UnityEditor.EditorUtility.SetDirty(ac);
UnityEditor.AssetDatabase.SaveAssets();
return sb.Append("完成并保存").ToString();
