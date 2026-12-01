var sb = new System.Text.StringBuilder();
int n = UnityEngine.SceneManagement.SceneManager.sceneCount;
sb.Append("openScenes=" + n + "\n");
for (int i = 0; i < n; i++)
{
    var s = UnityEngine.SceneManagement.SceneManager.GetSceneAt(i);
    sb.Append("SCENE " + s.name + " dirty=" + s.isDirty + " roots=" + s.rootCount + "\n");
    foreach (var r in s.GetRootGameObjects())
    {
        sb.Append("  ROOT " + r.name);
        var sr = r.GetComponent<SpriteRenderer>();
        if (sr != null)
            sb.Append(" [SR mat=" + (sr.sharedMaterial ? sr.sharedMaterial.name + "/" + sr.sharedMaterial.shader.name : "NULL") +
                      " color=" + sr.color + " layer=" + sr.sortingLayerName + " pos=" + r.transform.position + "]");
        var cam = r.GetComponent<Camera>();
        if (cam != null)
        {
            var d = r.GetComponent<UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>();
            string rn = (d != null && d.scriptableRenderer != null) ? d.scriptableRenderer.GetType().Name : "默认(取URP资产)";
            sb.Append(" [CAM ortho=" + cam.orthographic + " size=" + cam.orthographicSize + " pos=" + cam.transform.position + " renderer=" + rn + "]");
        }
        foreach (var l in r.GetComponentsInChildren<UnityEngine.Rendering.Universal.Light2D>(true))
            sb.Append(" [LIGHT " + l.name + " type=" + l.lightType + " enabled=" + l.enabled + " intensity=" + l.intensity + " blend=" + l.blendStyleIndex + "]");
        sb.Append("\n");
        // 地图根下面的东西抽样看几个
        foreach (Transform c in r.transform)
        {
            var cs = c.GetComponent<SpriteRenderer>();
            if (cs != null)
            {
                sb.Append("      child " + c.name + " mat=" + (cs.sharedMaterial ? cs.sharedMaterial.shader.name : "NULL") + " pos=" + c.transform.position + "\n");
                break;
            }
            var tm = c.GetComponent<UnityEngine.Tilemaps.TilemapRenderer>();
            if (tm != null)
                sb.Append("      child " + c.name + " TILEMAP mat=" + (tm.sharedMaterial ? tm.sharedMaterial.shader.name : "NULL(默认)") + "\n");
        }
    }
}

// Renderer2D 的默认精灵材质
string[] g = UnityEditor.AssetDatabase.FindAssets("t:Renderer2DData");
foreach (var guid in g)
{
    var p = UnityEditor.AssetDatabase.GUIDToAssetPath(guid);
    var so = new UnityEditor.SerializedObject(UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(p));
    var dm = so.FindProperty("m_DefaultMaterial");
    var obj = dm != null ? dm.objectReferenceValue : null;
    sb.Append("Renderer2DData " + System.IO.Path.GetFileName(p) + " defaultMaterial=" + (obj == null ? "NULL" : obj.name) + "\n");
}
return sb.ToString();
