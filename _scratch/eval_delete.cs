var sb = new System.Text.StringBuilder();
string[] targets = {
    "Assets/Pixel Fantasy Caves/Organized",
    "Assets/Pixel Fantasy Caves/Editor",
    "Assets/_scratch",
    "Assets/Pixel Fantasy Caves/Demo/SliceData.csv",
    "Assets/Pixel Fantasy Caves/Demo/Tiles.csv",
    "Assets/Pixel Fantasy Caves/Demo/Terrain.csv",
    "Assets/Pixel Fantasy Caves/Demo/Layout.csv"
};
foreach (var t in targets)
    sb.Append(t.Split('/')[1] + "=" + (UnityEditor.AssetDatabase.DeleteAsset(t) ? "deleted" : "notFound") + "; ");
UnityEditor.AssetDatabase.SaveAssets();
UnityEditor.AssetDatabase.Refresh();
return sb.ToString();