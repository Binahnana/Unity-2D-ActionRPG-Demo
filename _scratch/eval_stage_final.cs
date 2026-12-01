var sb = new System.Text.StringBuilder();
foreach (var n in new[] { "__preview_rock", "__preview_ice" }) { var g = GameObject.Find(n); if (g != null) { UnityEngine.Object.DestroyImmediate(g); sb.Append("removed " + n + "; "); } }
var cam = Camera.main;
cam.transform.position = new Vector3(-38.70f, 1.60f, -10f); cam.orthographicSize = 8.8f;
UnityEditor.EditorPrefs.SetString("tmp_cam", "-38.7,1.6,-10|8.8");
var ig = GameObject.Find("IceGround");
float px = ig != null ? ig.transform.position.x : 0f, py = ig != null ? ig.transform.position.y : 0f;
var pf = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/prefab/Map/RockGround.prefab");
var inst = (GameObject)UnityEditor.PrefabUtility.InstantiatePrefab(pf);
inst.name = "__preview_rock"; inst.transform.position = new Vector3(px, py - 9f, 0f);
cam.transform.position = new Vector3(px + 14f, (py + inst.transform.position.y) / 2f, -10f); cam.orthographicSize = 12f;
UnityEditor.EditorApplication.QueuePlayerLoopUpdate();
UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
return sb.Append("staged at " + inst.transform.position).ToString();