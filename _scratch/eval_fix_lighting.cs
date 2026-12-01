var sb = new System.Text.StringBuilder();

// A. 修 prefab 里背景层的 sorting layer（它们本该在 Background，结果掉回 Default）
string[] bgPrefabs = { "background1", "background2", "background3", "background4a", "background4b" };
int fixedPf = 0;
foreach (var b in bgPrefabs)
{
    string p = "Assets/prefab/Map/Background/" + b + ".prefab";
    var root = UnityEditor.PrefabUtility.LoadPrefabContents(p);
    if (root == null) { sb.Append("MISS " + p + "; "); continue; }
    var sr = root.GetComponent<SpriteRenderer>();
    if (sr != null && sr.sortingLayerName != "Background")
    {
        sr.sortingLayerName = "Background";
        sr.sortingOrder = System.Array.IndexOf(bgPrefabs, b);
        UnityEditor.PrefabUtility.SaveAsPrefabAsset(root, p);
        fixedPf++;
    }
    UnityEditor.PrefabUtility.UnloadPrefabContents(root);
}
sb.Append("bgPrefabsLayerFixed=" + fixedPf + "; ");

// B. 让 SampleScene 里的 Global Light 2D 作用于全部排序层（只改内存，不保存你的场景）
var scene = UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene();
int lightsTouched = 0;
foreach (var r in scene.GetRootGameObjects())
{
    foreach (var l in r.GetComponentsInChildren<UnityEngine.Rendering.Universal.Light2D>(true))
    {
        var so = new UnityEditor.SerializedObject(l);
        var ap = so.FindProperty("m_ApplyToSortingLayers");
        if (ap == null) continue;
        int[] ids = { 0, 1000, 1001, 1002, 1003, 1004 };   // Default, Background, Ground, Props, Player, Front
        ap.arraySize = ids.Length;
        for (int i = 0; i < ids.Length; i++) ap.GetArrayElementAtIndex(i).intValue = ids[i];
        so.ApplyModifiedProperties();
        lightsTouched++;
    }
}
sb.Append("lightsUpdated=" + lightsTouched + " (scene 未保存); ");

// C. 复测：现在每个物体在哪个层、灯覆盖哪些层
foreach (var r in scene.GetRootGameObjects())
{
    var sr = r.GetComponent<SpriteRenderer>();
    if (sr != null) sb.Append("SR " + r.name + " -> layer " + sr.sortingLayerName + "(" + sr.sortingLayerID + "); ");
}
return sb.ToString();
