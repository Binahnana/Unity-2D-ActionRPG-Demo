var ig = GameObject.Find("IceGround");
float y = ig != null ? ig.transform.position.y : 0f;
float x = ig != null ? ig.transform.position.x : 0f;
var pf = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/prefab/Map/RockGround.prefab");
var inst = (GameObject)UnityEditor.PrefabUtility.InstantiatePrefab(pf);
inst.name = "__preview_rock";
inst.transform.position = new Vector3(x, y - 9f, 0f);
var cam = Camera.main;
UnityEditor.EditorPrefs.SetString("tmp_cam", cam.transform.position.x + "," + cam.transform.position.y + "," + cam.transform.position.z + "|" + cam.orthographicSize);
cam.transform.position = new Vector3(x + 14f, (y + inst.transform.position.y) / 2f, -10f);
cam.orthographicSize = 12f;
var sv = UnityEditor.SceneView.lastActiveSceneView;
if (sv != null) { sv.orthographic = true; sv.pivot = cam.transform.position; sv.size = 14f; sv.rotation = Quaternion.identity; sv.Repaint(); }
UnityEditor.EditorApplication.QueuePlayerLoopUpdate();
UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
return "staged";