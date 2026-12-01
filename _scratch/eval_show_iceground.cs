var pf = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/prefab/Map/IceGround.prefab");
if (pf == null) return "ABORT: prefab missing";
var inst = (GameObject)UnityEditor.PrefabUtility.InstantiatePrefab(pf);
inst.transform.position = new Vector3(0f, -18f, 0f);

var cam = Camera.main;
if (cam != null)
{
    cam.transform.position = new Vector3(12f, -16f, -10f);
    cam.orthographicSize = 6f;
}
var sv = UnityEditor.SceneView.lastActiveSceneView;
if (sv != null) { sv.orthographic = true; sv.pivot = new Vector3(12f, -16f, 0f); sv.size = 8f; sv.rotation = Quaternion.identity; sv.Repaint(); }
UnityEditor.EditorApplication.QueuePlayerLoopUpdate();
UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
return "instantiated at (0,-18), camera+sceneview framed on it";
