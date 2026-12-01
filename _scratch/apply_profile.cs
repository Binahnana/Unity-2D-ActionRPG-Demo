var sb = new System.Text.StringBuilder();
var comp = GameObject.Find("Player").GetComponent("player");
var so = new UnityEditor.SerializedObject(comp);
var vals = new System.Collections.Generic.Dictionary<string, float> {
    { "jumpVelocity", 10.5f }, { "riseGravityMultiplier", 1.5f },
    { "apexGravityMultiplier", 6.0f }, { "fallGravityMultiplier", 3.5f },
};
foreach (var kv in vals)
{
    var p = so.FindProperty(kv.Key);
    if (p == null) { sb.Append(kv.Key + "=缺失 "); continue; }
    sb.Append(kv.Key + ": " + p.floatValue + "->" + kv.Value + "  ");
    p.floatValue = kv.Value;
}
so.ApplyModifiedProperties();
UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
return sb.Append("\n已写入场景组件（未保存）").ToString();