var sb = new System.Text.StringBuilder();
var scene = UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene();
foreach (var r in scene.GetRootGameObjects())
{
    foreach (var l in r.GetComponentsInChildren<UnityEngine.Rendering.Universal.Light2D>(true))
    {
        var so = new UnityEditor.SerializedObject(l);
        var ap = so.FindProperty("m_ApplyToSortingLayers");
        if (ap == null) { sb.Append("m_ApplyToSortingLayers NOT FOUND\n"); continue; }
        sb.Append("LIGHT " + r.name + " m_ApplyToSortingLayers.arraySize=" + ap.arraySize + "\n");
        for (int i = 0; i < ap.arraySize; i++)
        {
            var e = ap.GetArrayElementAtIndex(i);
            sb.Append("   [" + i + "] type=" + e.propertyType + " value=" + e.stringValue + "\n");
        }
    }
    var sr = r.GetComponent<SpriteRenderer>();
    if (sr != null)
        sb.Append("SR " + r.name + " sortingLayerID=" + sr.sortingLayerID + " name=" + sr.sortingLayerName + "\n");
    if (r.name == "Background" && r.transform.childCount > 0)
    {
        var b = r.transform.GetChild(0).GetComponent<SpriteRenderer>();
        sb.Append("BG " + b.name + " sortingLayerID=" + b.sortingLayerID + " name=" + b.sortingLayerName + "\n");
    }
}
// 每个排序层的 asset GUID（URP 存的就是这个）
var tmo = new UnityEditor.SerializedObject(UnityEditor.AssetDatabase.LoadMainAssetAtPath("ProjectSettings/TagManager.asset"));
var sl = tmo.FindProperty("m_SortingLayers");
for (int i = 0; i < sl.arraySize; i++)
{
    var e = sl.GetArrayElementAtIndex(i);
    sb.Append("LAYER " + i + " name=" + e.FindPropertyRelative("name").stringValue +
              " uniqueID=" + e.FindPropertyRelative("uniqueID").intValue + "\n");
}
return sb.ToString();
