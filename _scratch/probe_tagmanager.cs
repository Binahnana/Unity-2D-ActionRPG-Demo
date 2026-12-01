var sb = new System.Text.StringBuilder();
var obj = UnityEditor.AssetDatabase.LoadMainAssetAtPath("ProjectSettings/TagManager.asset");
sb.Append("obj=" + (obj == null ? "NULL" : obj.name) + " | ");
var so = new UnityEditor.SerializedObject(obj);
var sl = so.FindProperty("sortingLayers");
sb.Append("sortingLayers=" + (sl == null ? "NULL" : "size" + sl.arraySize) + " | ");
if (sl != null && sl.arraySize > 0)
{
    var e0 = sl.GetArrayElementAtIndex(0);
    sb.Append("elem0.name=" + (e0.FindPropertyRelative("name") == null ? "NULL" : e0.FindPropertyRelative("name").stringValue) + " | ");
}
var sp = so.FindProperty("m_SortingLayers");
sb.Append("m_SortingLayers=" + (sp == null ? "NULL" : "size" + sp.arraySize) + " | ");
var it = so.GetIterator();
bool enter = true;
var top = new System.Collections.Generic.List<string>();
while (it.NextVisible(true)) top.Add(it.propertyPath + "(" + it.propertyType + ")");
sb.Append("TOP: " + string.Join(", ", top.ToArray()));
return sb.ToString();
