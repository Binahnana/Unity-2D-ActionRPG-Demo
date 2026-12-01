var sb = new System.Text.StringBuilder();
sb.Append("delScratch=" + UnityEditor.AssetDatabase.DeleteAsset("Assets/_scratch") + "; ");
string[] bg = { "background1", "background2", "background3", "background4a", "background4b" };
foreach (var b in bg)
{
    var pf = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/prefab/Map/Background/" + b + ".prefab");
    if (pf == null) { sb.Append("MISS " + b + "; "); continue; }
    var sr = pf.GetComponent<SpriteRenderer>();
    sb.Append(b + "=" + sr.sortingLayerName + "(" + sr.sortingLayerID + ") order=" + sr.sortingOrder + "; ");
}
var map = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/prefab/Map/CaveMap.prefab");
var g = map.transform.Find("Grid/Ground");
sb.Append("CaveMap.Ground=" + g.GetComponent<UnityEngine.Tilemaps.TilemapRenderer>().sortingLayerName + "; ");
var p0 = map.transform.Find("Grid/Props");
var firstSr = p0.GetChild(0).GetComponent<SpriteRenderer>();
sb.Append("CaveMap.prop0=" + firstSr.sortingLayerName + " | ");
int bad = 0;
foreach (var f in System.IO.Directory.GetFiles("Assets/prefab/Map/Props", "*.prefab"))
{
    var o = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>(f.Replace("\\", "/"));
    if (o != null && o.GetComponent<SpriteRenderer>() != null && o.GetComponent<SpriteRenderer>().sortingLayerName != "Props") bad++;
}
sb.Append("propsWithWrongLayer=" + bad);
UnityEditor.AssetDatabase.Refresh();
return sb.ToString();