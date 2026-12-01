var sb = new System.Text.StringBuilder();
var p = GameObject.Find("__preview_rock"); if (p != null) { UnityEngine.Object.DestroyImmediate(p); sb.Append("preview removed; "); }
var cam = Camera.main;
cam.transform.position = new Vector3(-38.70f, 1.60f, -10f); cam.orthographicSize = 8.8f;
UnityEditor.EditorPrefs.DeleteKey("tmp_cam");
sb.Append("camera -> " + cam.transform.position + " size=" + cam.orthographicSize + "; ");
sb.Append("delScratch=" + UnityEditor.AssetDatabase.DeleteAsset("Assets/_scratch"));
UnityEditor.AssetDatabase.Refresh();
var sc = UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene();
sb.Append("roots=" + sc.rootCount + " dirty=" + sc.isDirty);
return sb.ToString();