var sb = new System.Text.StringBuilder();
const string Map = "Assets/prefab/Map/";
string mapPath = Map + "CaveMap.prefab";
var mapPf = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>(mapPath);
if (mapPf == null) return "ABORT: " + mapPath + " not found";

var inst = (GameObject)UnityEditor.PrefabUtility.InstantiatePrefab(mapPf);
inst.name = "CaveMapTemp";
UnityEditor.PrefabUtility.UnpackPrefabInstance(inst, UnityEditor.PrefabUnpackMode.Completely, UnityEditor.InteractionMode.AutomatedAction);

System.Func<string, int> rebuild = (string relPath) =>
{
    var parent = inst.transform.Find(relPath);
    if (parent == null) { sb.Append("NO " + relPath + "; "); return 0; }
    var kids = new System.Collections.Generic.List<Transform>();
    foreach (Transform t in parent) kids.Add(t);
    int done = 0;
    foreach (var t in kids)
    {
        string prefabPath = null;
        var sr = t.GetComponent<SpriteRenderer>();
        if (sr != null && sr.sprite != null)
        {
            string folder = relPath.EndsWith("Props") ? "Props/" : "Background/";
            string nm = relPath.EndsWith("Props") ? sr.sprite.name : t.name;
            prefabPath = Map + folder + nm + ".prefab";
        }
        if (prefabPath == null) continue;
        var pf = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
        if (pf == null) { sb.Append("MISS " + prefabPath + "; "); continue; }

        var go = (GameObject)UnityEditor.PrefabUtility.InstantiatePrefab(pf);
        go.transform.SetParent(t.parent, false);
        go.transform.position = t.position;
        go.transform.rotation = t.rotation;
        go.transform.localScale = t.localScale;
        UnityEngine.Object.DestroyImmediate(t.gameObject);
        done++;
    }
    return done;
};

int props = rebuild("Grid/Props");
int bgs = rebuild("Background");

var saved = UnityEditor.PrefabUtility.SaveAsPrefabAsset(inst, mapPath);
UnityEngine.Object.DestroyImmediate(inst);
UnityEditor.AssetDatabase.SaveAssets();
UnityEditor.AssetDatabase.Refresh();

sb.Append("nested props=" + props + " nested bg=" + bgs + " resaved=" + (saved != null));
return sb.ToString();
