var sb = new System.Text.StringBuilder();
var p = GameObject.Find("__preview_rock");
if (p != null) { UnityEngine.Object.DestroyImmediate(p); sb.Append("preview removed; "); }
string st = UnityEditor.EditorPrefs.GetString("tmp_cam", "");
var cam = Camera.main;
if (cam != null && st.Contains("|"))
{
    var parts = st.Split('|'); var xyz = parts[0].Split(',');
    cam.transform.position = new Vector3(float.Parse(xyz[0]), float.Parse(xyz[1]), float.Parse(xyz[2]));
    cam.orthographicSize = float.Parse(parts[1]);
    sb.Append("camera -> " + cam.transform.position + " size=" + cam.orthographicSize + "; ");
}
UnityEditor.EditorPrefs.DeleteKey("tmp_cam");
sb.Append("delScratch=" + UnityEditor.AssetDatabase.DeleteAsset("Assets/_scratch"));
UnityEditor.AssetDatabase.Refresh();
return sb.ToString();