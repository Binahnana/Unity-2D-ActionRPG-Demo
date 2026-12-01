bool ok = UnityEditor.AssetDatabase.DeleteAsset("Assets/_scratch");
UnityEditor.AssetDatabase.Refresh();
var sb = new System.Text.StringBuilder();
sb.Append("delScratch=" + ok + "; Map目录=[");
foreach (var f in System.IO.Directory.GetFiles("Assets/prefab/Map", "*.prefab")) sb.Append(System.IO.Path.GetFileName(f) + " ");
sb.Append("] Tiles=" + System.IO.Directory.GetFiles("Assets/prefab/Map/Tiles", "*.asset").Length);
return sb.ToString();