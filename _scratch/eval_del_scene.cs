var sb = new System.Text.StringBuilder();
int n = UnityEngine.SceneManagement.SceneManager.sceneCount;
for (int i = 0; i < n; i++)
{
    var s = UnityEngine.SceneManagement.SceneManager.GetSceneAt(i);
    if (s.path == "Assets/Pixel Fantasy Caves/Demo/CaveLevel.unity")
        return "ABORT: CaveLevel 还开着，先关掉再删";
}
bool ok = UnityEditor.AssetDatabase.DeleteAsset("Assets/Pixel Fantasy Caves/Demo/CaveLevel.unity");
UnityEditor.AssetDatabase.SaveAssets();
UnityEditor.AssetDatabase.Refresh();
sb.Append("deleteScene=" + ok + "; ");

var build = new System.Collections.Generic.List<string>();
foreach (var b in UnityEditor.EditorBuildSettings.scenes) build.Add(b.path);
sb.Append("buildScenes=" + string.Join("|", build.ToArray()) + "; ");

var dirs = System.IO.Directory.GetFileSystemEntries("Assets/Pixel Fantasy Caves/Demo");
sb.Append("DemoLeft=" + dirs.Length + " [");
foreach (var d in dirs) sb.Append(System.IO.Path.GetFileName(d) + " ");
sb.Append("]");
return sb.ToString();