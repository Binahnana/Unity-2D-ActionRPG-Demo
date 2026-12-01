var sb = new System.Text.StringBuilder();
var cam = Camera.main;
Vector3 camPos = cam != null ? cam.transform.position : Vector3.zero;
float camSize = cam != null ? cam.orthographicSize : 5f;

var a = (GameObject)UnityEditor.PrefabUtility.InstantiatePrefab(UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/prefab/Map/IceGround.prefab"));
a.transform.position = new Vector3(0f, -14f, 0f);
var b = (GameObject)UnityEditor.PrefabUtility.InstantiatePrefab(UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/prefab/Map/RockGround.prefab"));
b.transform.position = new Vector3(0f, -24f, 0f);

if (cam != null) { cam.transform.position = new Vector3(14f, -19f, -10f); cam.orthographicSize = 9f; }
var sv = UnityEditor.SceneView.lastActiveSceneView;
if (sv != null) { sv.orthographic = true; sv.pivot = new Vector3(14f, -19f, 0f); sv.size = 11f; sv.rotation = Quaternion.identity; sv.Repaint(); }
UnityEditor.EditorApplication.QueuePlayerLoopUpdate();
UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
sb.Append("shown; camWas=" + camPos + " size=" + camSize);
return sb.ToString();
