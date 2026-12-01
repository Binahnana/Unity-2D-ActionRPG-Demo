var sb = new System.Text.StringBuilder();
var p = GameObject.Find("__preview_rock"); if (p != null) { UnityEngine.Object.DestroyImmediate(p); sb.Append("preview removed; "); }
var cam = Camera.main; string st = UnityEditor.EditorPrefs.GetString("tmp_cam","");
if (cam != null && st.Contains("|")) { var a = st.Split('|'); var x = a[0].Split(',');
  cam.transform.position = new Vector3(float.Parse(x[0]), float.Parse(x[1]), float.Parse(x[2])); cam.orthographicSize = float.Parse(a[1]);
  sb.Append("camera -> " + cam.transform.position + " size=" + cam.orthographicSize + "; "); }
UnityEditor.EditorPrefs.DeleteKey("tmp_cam");
sb.Append("delScratch=" + UnityEditor.AssetDatabase.DeleteAsset("Assets/_scratch"));
UnityEditor.AssetDatabase.Refresh();
return sb.ToString();