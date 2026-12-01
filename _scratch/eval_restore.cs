var sb = new System.Text.StringBuilder();
var inst = GameObject.Find("IceGround");
if (inst != null) { UnityEngine.Object.DestroyImmediate(inst); sb.Append("instance removed; "); }
var cam = Camera.main;
if (cam != null) { cam.transform.position = new Vector3(-32.70f, 0.60f, -10f); cam.orthographicSize = 12.63f; sb.Append("camera restored; "); }
var sv = UnityEditor.SceneView.lastActiveSceneView;
if (sv != null) { sv.pivot = new Vector3(-32.7f, 0.6f, 0f); sv.size = 13f; sv.Repaint(); }
sb.Append("roots=");
foreach (var r in UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene().GetRootGameObjects()) sb.Append(r.name + ",");
return sb.ToString();