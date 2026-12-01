var sb = new System.Text.StringBuilder();
int n = UnityEngine.SceneManagement.SceneManager.sceneCount;
for (int i = 0; i < n; i++)
{
    var s = UnityEngine.SceneManagement.SceneManager.GetSceneAt(i);
    sb.Append("SCENE " + s.name + " open=" + s.isLoaded + " path=" + s.path + " roots=" + s.rootCount + "\n");
    if (s.name != "CaveLevel") continue;
    UnityEditor.SceneManagement.EditorSceneManager.SetActiveScene(s);
    foreach (var r in s.GetRootGameObjects())
    {
        int kids = r.transform.childCount;
        string grand = "";
        if (kids > 0) grand = r.transform.GetChild(0).name + " (" + r.transform.GetChild(0).childCount + ")";
        sb.Append("  ROOT " + r.name + " active=" + r.activeSelf + " children=" + kids + " first=" + grand + "\n");
    }
}
return sb.ToString();