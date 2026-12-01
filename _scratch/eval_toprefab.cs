var sb = new System.Text.StringBuilder();
const string Map = "Assets/prefab/Map/";
var cave = UnityEditor.SceneManagement.EditorSceneManager.GetSceneByPath("Assets/Pixel Fantasy Caves/Demo/CaveLevel.unity");
if (!cave.IsValid() || !cave.isLoaded) return "ABORT: CaveLevel scene not loaded";
UnityEditor.SceneManagement.EditorSceneManager.SetActiveScene(cave);

var bgRoot = GameObject.Find("Background");
var gridRoot = GameObject.Find("Grid");
if (bgRoot == null || gridRoot == null) return "ABORT: Background or Grid not found in active scene";

// 1. 单个道具 prefab（按 sprite 去重）
var propsRoot = gridRoot.transform.Find("Props");
if (propsRoot == null) return "ABORT: Grid/Props not found";
var made = new System.Collections.Generic.HashSet<string>();
int propPrefabs = 0;
foreach (Transform t in propsRoot)
{
    var sr = t.GetComponent<SpriteRenderer>();
    if (sr == null || sr.sprite == null) continue;
    string key = sr.sprite.name;
    if (made.Contains(key)) continue;
    made.Add(key);
    string path = Map + "Props/" + key + ".prefab";
    var pf = UnityEditor.PrefabUtility.SaveAsPrefabAsset(t.gameObject, path);
    if (pf == null) { sb.Append("FAIL " + key + "; "); continue; }
    propPrefabs++;
}
sb.Append("propPrefabs=" + propPrefabs + " (unique sprites " + made.Count + ") | ");

// 2. 背景层 prefab
int bgPrefabs = 0;
foreach (Transform t in bgRoot.transform)
{
    var pf = UnityEditor.PrefabUtility.SaveAsPrefabAsset(t.gameObject, Map + "Background/" + t.name + ".prefab");
    if (pf != null) bgPrefabs++; else sb.Append("FAIL bg " + t.name + "; ");
}
sb.Append("bgPrefabs=" + bgPrefabs + " | ");

// 3. 整张地图 prefab（含嵌套 prefab 引用）
var mapGo = new GameObject("CaveMap");
mapGo.transform.SetParent(null, true);
bgRoot.transform.SetParent(mapGo.transform, true);
gridRoot.transform.SetParent(mapGo.transform, true);
var mapPf = UnityEditor.PrefabUtility.SaveAsPrefabAsset(mapGo, Map + "CaveMap.prefab");
if (mapPf == null) return "ABORT: CaveMap.prefab save failed. " + sb;
sb.Append("CaveMap=ok | ");

// 4. 把 Tiles 和调色板也搬进 prefab/Map
string mv1 = UnityEditor.AssetDatabase.MoveAsset("Assets/Pixel Fantasy Caves/Demo/Tiles", Map + "Tiles");
string mv2 = UnityEditor.AssetDatabase.MoveAsset("Assets/Pixel Fantasy Caves/Demo/CavePalette.prefab", Map + "CavePalette.prefab");
sb.Append("moveTiles=" + (string.IsNullOrEmpty(mv1) ? "ok" : mv1) + " movePalette=" + (string.IsNullOrEmpty(mv2) ? "ok" : mv2) + " | ");

// 5. 从场景删掉这些物体（只留相机和全局光）
int deleted = 0;
foreach (var name in new[] { "CaveMap", "Background", "Grid", "Props" })
{
    var go = GameObject.Find(name);
    if (go != null) { UnityEngine.Object.DestroyImmediate(go); deleted++; }
}
UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(cave);
UnityEditor.SceneManagement.EditorSceneManager.SaveScene(cave);
UnityEditor.AssetDatabase.SaveAssets();
UnityEditor.AssetDatabase.Refresh();

// 6. 报告剩余根物体
var left = new System.Collections.Generic.List<string>();
foreach (var r in cave.GetRootGameObjects()) left.Add(r.name);
sb.Append("deletedRoots=" + deleted + " sceneRootsLeft=" + string.Join(",", left.ToArray()));
return sb.ToString();
