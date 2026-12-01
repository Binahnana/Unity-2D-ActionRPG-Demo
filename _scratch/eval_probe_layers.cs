var sb = new System.Text.StringBuilder();

System.Func<UnityEngine.Component, string, string> dump = (comp, label) =>
{
    if (comp == null) return label + " = (comp null)\n";
    var s = new System.Text.StringBuilder();
    s.Append(label + "\n");
    var so = new UnityEditor.SerializedObject(comp);
    var it = so.GetIterator();
    bool enter = true;
    while (it.NextVisible(enter))
    {
        enter = false;
        string p = it.propertyPath;
        string low = p.ToLower();
        if (!(low.Contains("layer") || low.Contains("rendering") || low.Contains("normal") || low.Contains("mask"))) continue;
        string v;
        switch (it.propertyType)
        {
            case UnityEditor.SerializedPropertyType.Integer: v = it.intValue + " (0x" + ((uint)it.intValue).ToString("X") + ")"; break;
            case UnityEditor.SerializedPropertyType.Boolean: v = it.boolValue.ToString(); break;
            case UnityEditor.SerializedPropertyType.String: v = "\"" + it.stringValue + "\""; break;
            default: v = it.propertyType.ToString(); break;
        }
        s.Append("   " + p + " = " + v + "\n");
    }
    return s.ToString();
};

var scene = UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene();
foreach (var r in scene.GetRootGameObjects())
{
    var sr = r.GetComponent<SpriteRenderer>();
    if (sr != null && r.name.StartsWith("pfc_"))
        sb.Append(dump(sr, "PROP " + r.name + " sortingLayer=" + sr.sortingLayerName));

    var lights = r.GetComponentsInChildren<UnityEngine.Rendering.Universal.Light2D>(true);
    foreach (var l in lights)
        sb.Append(dump(l, "LIGHT " + r.name));

    if (r.name == "Background" && r.transform.childCount > 0)
    {
        var bsr = r.transform.GetChild(0).GetComponent<SpriteRenderer>();
        if (bsr != null) sb.Append(dump(bsr, "BG CHILD " + r.transform.GetChild(0).name + " sortingLayer=" + bsr.sortingLayerName));
    }
}
return sb.ToString();
