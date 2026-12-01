var sb = new System.Text.StringBuilder();

// 打开的场景 + 全局光统计（解释 "More than one global light" 警告）
int openScenes = UnityEngine.SceneManagement.SceneManager.sceneCount;
sb.Append("openScenes=" + openScenes + " [");
for (int i = 0; i < openScenes; i++)
{
    var s = UnityEngine.SceneManagement.SceneManager.GetSceneAt(i);
    int globals = 0;
    foreach (var go in s.GetRootGameObjects())
        foreach (var l in go.GetComponentsInChildren<UnityEngine.Rendering.Universal.Light2D>(true))
            if (l.lightType == UnityEngine.Rendering.Universal.Light2D.LightType.Global) globals++;
    sb.Append(s.name + "(dirty=" + s.isDirty + ",globalLight2D=" + globals + ") ");
}
sb.Append("] | ");

// 把 SceneView 框到整个关卡
var sv = UnityEditor.SceneView.lastActiveSceneView;
if (sv == null) return sb.Append("NO_SCENEVIEW").ToString();
sv.orthographic = true;
sv.pivot = new Vector3(32f, 11f, 0f);
sv.size = 13f;
sv.rotation = Quaternion.identity;
sv.Repaint();
sb.Append("sceneView framed");
return sb.ToString();
