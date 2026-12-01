var sb = new System.Text.StringBuilder();
var scene = UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene();
UnityEngine.Rendering.Universal.Light2D light = null;
foreach (var r in scene.GetRootGameObjects())
{
    var arr = r.GetComponentsInChildren<UnityEngine.Rendering.Universal.Light2D>(true);
    if (arr.Length > 0) light = arr[0];
}
if (light == null) return "NO LIGHT";

var so = new UnityEditor.SerializedObject(light);
var ap = so.FindProperty("m_ApplyToSortingLayers");
sb.Append("arraySize=" + ap.arraySize + " values=[");
for (int i = 0; i < ap.arraySize; i++) sb.Append(ap.GetArrayElementAtIndex(i).intValue + " ");
sb.Append("] | ");

// 强制灯重建 + 重绘
light.enabled = false;
UnityEditor.EditorUtility.SetDirty(light);
UnityEngine.SceneManagement.SceneManager.sceneCount;
light.enabled = true;
UnityEditor.EditorUtility.SetDirty(light);
UnityEditor.SceneManagement.EditorSceneManager.MarkAllScenesDirty();
UnityEditor.EditorApplication.QueuePlayerLoopUpdate();
UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
sb.Append("light toggled, views repainted");
return sb.ToString();
