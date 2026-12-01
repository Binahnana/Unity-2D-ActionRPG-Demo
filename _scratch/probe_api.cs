var sb = new System.Text.StringBuilder();
System.Action<string, System.Type> dump = (label, ty) =>
{
    if (ty == null) { sb.Append(label + " = NULL TYPE\n"); return; }
    var names = new System.Collections.Generic.List<string>();
    foreach (var p in ty.GetProperties(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance)) names.Add(p.Name + ":" + p.PropertyType.Name);
    sb.Append(label + " [" + ty.FullName + "]\n   " + string.Join(", ", names.ToArray()) + "\n");
};

dump("AnimatorStateTransition", typeof(UnityEditor.Animations.AnimatorStateTransition));
dump("AnimatorTransitionBase", typeof(UnityEditor.Animations.AnimatorTransitionBase));
dump("AnimatorStateMachine", typeof(UnityEditor.Animations.AnimatorStateMachine));

var acT = typeof(UnityEditor.Animations.AnimatorController);
sb.Append("AnimatorController.parameters 类型 = " + acT.GetProperty("parameters").PropertyType.FullName + "\n");

var smT = typeof(UnityEditor.Animations.AnimatorStateMachine);
sb.Append("anyStateTransitions 类型 = " + smT.GetProperty("anyStateTransitions").PropertyType.FullName + "\n");

// 条件模式枚举的真实位置
foreach (var a in System.AppDomain.CurrentDomain.GetAssemblies())
{
    var e = a.GetType("UnityEditor.Animations.AnimatorConditionMode");
    if (e != null) { sb.Append("AnimatorConditionMode @ " + a.GetName().Name + ": " + string.Join(",", System.Enum.GetNames(e)) + "\n"); break; }
}
return sb.ToString();
