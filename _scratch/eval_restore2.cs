var sb = new System.Text.StringBuilder();
foreach (var n in new[] { "IceGround", "RockGround" }) { var g = GameObject.Find(n); if (g != null) { UnityEngine.Object.DestroyImmediate(g); sb.Append("removed " + n + "; "); } }
var cam = Camera.main;
if (cam != null) { cam.transform.position = new Vector3(-32.70f, 0.60f, -10f); cam.orthographicSize = 12.63f; sb.Append("camera restored; "); }
sb.Append("delScratch=" + UnityEditor.AssetDatabase.DeleteAsset("Assets/_scratch"));
UnityEditor.AssetDatabase.Refresh();
return sb.ToString();