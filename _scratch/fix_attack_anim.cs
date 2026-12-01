var sb = new System.Text.StringBuilder();
var ac = UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEditor.Animations.AnimatorController>("Assets/Animator/PlayerAnim.controller");
var sm = ac.layers[0].stateMachine;
var stf = typeof(UnityEditor.Animations.ChildAnimatorState).GetProperty("state");
var states = new System.Collections.Generic.Dictionary<string, UnityEditor.Animations.AnimatorState>();
foreach (var cs in sm.states) { var st = stf.GetValue(cs) as UnityEditor.Animations.AnimatorState; states[st.name] = st; }

var atk = states["attack"];
var clip = atk.motion as AnimationClip;
sb.Append("attack 片段: " + (clip == null ? "非 clip" : clip.name + " 时长=" + clip.length.ToString("0.000") + "s loop=" + clip.isLooping) + "\n");
sb.Append("attack 原有转移=" + atk.transitions.Length + "，其中 isExit 的=");
int exits = 0; foreach (var t in atk.transitions) if (t.isExit || t.destinationState == null) exits++;
sb.Append(exits + "\n");

atk.transitions = new UnityEditor.Animations.AnimatorStateTransition[0];

System.Func<string, bool, UnityEditor.Animations.AnimatorCondition> C = (p, v) => new UnityEditor.Animations.AnimatorCondition
{ mode = v ? UnityEditor.Animations.AnimatorConditionMode.If : UnityEditor.Animations.AnimatorConditionMode.IfNot, parameter = p, threshold = 0f };

// 空中结束攻击 -> JUMP；地面结束 -> move / idle
var toJump = atk.AddTransition(states["JUMP"]);
toJump.hasExitTime = false; toJump.duration = 0.05f; toJump.hasFixedDuration = true;
toJump.conditions = new[] { C("IsAirborne", true) };

var toMove = atk.AddTransition(states["move"]);
toMove.hasExitTime = false; toMove.duration = 0.05f; toMove.hasFixedDuration = true;
toMove.conditions = new[] { C("IsAirborne", false), C("Isrun", true) };

var toIdle = atk.AddTransition(states["idle"]);
toIdle.hasExitTime = false; toIdle.duration = 0.05f; toIdle.hasFixedDuration = true;
toIdle.conditions = new[] { C("IsAirborne", false), C("Isrun", false) };

// AnyState -> attack 不允许自我重复触发（否则攻击中再点会一直重置动画）
foreach (var t in sm.anyStateTransitions)
{
    if (t.destinationState == null || t.destinationState.name != "attack") continue;
    t.hasExitTime = false; t.duration = 0f; t.hasFixedDuration = true; t.canTransitionToSelf = false;
    sb.Append("AnyState->attack: canTransitionToSelf=false duration=0\n");
}

UnityEditor.EditorUtility.SetDirty(ac);
UnityEditor.AssetDatabase.SaveAssets();
sb.Append("attack 出口已改为 ->JUMP / ->move / ->idle（不再是 Exit）");
return sb.ToString();
