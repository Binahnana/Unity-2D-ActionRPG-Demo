var cam = Camera.main;
string state = UnityEditor.EditorPrefs.GetString("tmp_cam", "");
if (state == "")
{
    UnityEditor.EditorPrefs.SetString("tmp_cam", cam.transform.position.x + "," + cam.transform.position.y + "," + cam.transform.position.z + "|" + cam.orthographicSize);
    var ig = GameObject.Find("IceGround");
    float y = ig != null ? ig.transform.position.y : 0f;
    var pf = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/prefab/Map/RockGround.prefab");
    var inst = (GameObject)UnityEditor.PrefabUtility.InstantiatePrefab(pf);
    inst.name = "__preview_rock";
    inst.transform.position = new Vector3(ig != null ? ig.transform.position.x : 0f, y - 9f, 0f);
    float cx = inst.transform.position.x + 14f, cy = (y + inst.transform.position.y) / 2f;
    cam.transform.position = new Vector3(cx, cy, -10f); cam.orthographicSize = 12f;
    var sv = UnityEditor.SceneView.lastActiveSceneView;
    if (sv != null) { sv.orthographic = true; sv.pivot = new Vector3(cx, cy, 0f); sv.size = 14f; sv.rotation = Quaternion.identity; sv.Repaint(); }
    UnityEditor.EditorApplication.QueuePlayerLoopUpdate();
    UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
    return "preview placed at y=" + inst.transform.position.y + " (ice at " + y + ")";
}
return "already staged: " + state;