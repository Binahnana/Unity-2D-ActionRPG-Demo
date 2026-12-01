var sb = new System.Text.StringBuilder();
int n = UnityEngine.SceneManagement.SceneManager.sceneCount;
sb.Append("openScenes=" + n + "\n");
for (int i = 0; i < n; i++)
{
    var s = UnityEngine.SceneManagement.SceneManager.GetSceneAt(i);
    sb.Append("  scene[" + i + "] " + s.name + " loaded=" + s.isLoaded + " dirty=" + s.isDirty + " active=" + s.IsValid() + "\n");
    foreach (var r in s.GetRootGameObjects())
        foreach (var l in r.GetComponentsInChildren<UnityEngine.Rendering.Universal.Light2D>(true))
            sb.Append("     Light2D '" + r.name + "' type=" + l.lightType +
                      " blendStyle=" + l.blendStyleIndex + " intensity=" + l.intensity + " enabled=" + l.enabled + "\n");
}

// CaveMap.prefab 里到底有没有灯
var pf = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/prefab/Map/CaveMap.prefab");
if (pf != null)
{
    var lights = pf.GetComponentsInChildren<UnityEngine.Rendering.Universal.Light2D>(true);
    sb.Append("CaveMap.prefab 里的 Light2D 数量=" + lights.Length + "\n");
}
return sb.ToString();
