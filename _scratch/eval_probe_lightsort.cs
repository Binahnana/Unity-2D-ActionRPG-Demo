var sb = new System.Text.StringBuilder();

// 排序层顺序
var tmo = new UnityEditor.SerializedObject(UnityEditor.AssetDatabase.LoadMainAssetAtPath("ProjectSettings/TagManager.asset"));
var sl = tmo.FindProperty("m_SortingLayers");
var order = new System.Collections.Generic.List<string>();
for (int i = 0; i < sl.arraySize; i++) order.Add(i + ":" + sl.GetArrayElementAtIndex(i).FindPropertyRelative("name").stringValue);
sb.Append("sortingLayers=" + string.Join(" ", order.ToArray()) + "\n");

// Renderer2D 的光照设置
string[] g = UnityEditor.AssetDatabase.FindAssets("t:Renderer2DData");
foreach (var guid in g)
{
    string p = UnityEditor.AssetDatabase.GUIDToAssetPath(guid);
    var asset = UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(p);
    var so = new UnityEditor.SerializedObject(asset);
    sb.Append("Renderer2DData " + p + "\n");
    var it = so.GetIterator();
    bool enter = true;
    while (it.NextVisible(enter))
    {
        enter = false;
        string path = it.propertyPath;
        if (path.Contains("Light") || path.Contains("Sorting") || path.Contains("DefaultMaterial") || path.Contains("BlendStyles"))
        {
            string val = "";
            switch (it.propertyType)
            {
                case UnityEditor.SerializedPropertyType.Integer: val = it.intValue.ToString(); break;
                case UnityEditor.SerializedPropertyType.Boolean: val = it.boolValue.ToString(); break;
                case UnityEditor.SerializedPropertyType.String: val = it.stringValue; break;
                case UnityEditor.SerializedPropertyType.ObjectReference:
                    val = it.objectReferenceValue == null ? "NULL" : it.objectReferenceValue.name; break;
                case UnityEditor.SerializedPropertyType.Enum: val = it.enumDisplayNames[it.enumValueIndex]; break;
            }
            sb.Append("   " + path + " = " + val + "\n");
        }
    }
}
return sb.ToString();
