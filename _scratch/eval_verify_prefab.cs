var sb = new System.Text.StringBuilder();
string mapPath = "Assets/prefab/Map/CaveMap.prefab";
var root = UnityEditor.PrefabUtility.LoadPrefabContents(mapPath);
if (root == null) return "ABORT: cannot load " + mapPath;

var srs = root.GetComponentsInChildren<SpriteRenderer>(true);
int nullSprite = 0;
foreach (var s in srs) if (s.sprite == null) nullSprite++;

var tiles = root.GetComponentsInChildren<UnityEngine.Tilemaps.Tilemap>(true);
int tileCount = 0;
foreach (var t in tiles) tileCount += t.GetUsedTilesCount();

var cols = root.GetComponentsInChildren<UnityEngine.Tilemaps.TilemapCollider2D>(true);
var rbs = root.GetComponentsInChildren<Rigidbody2D>(true);
var pars = root.GetComponentsInChildren<ParallaxLayer>(true);

// 嵌套 prefab 实例数
int nested = 0;
foreach (Transform t in root.transform.GetComponentsInChildren<Transform>(true))
    if (UnityEditor.PrefabUtility.IsPartOfPrefabInstance(t.gameObject) &&
        UnityEditor.PrefabUtility.GetOutermostPrefabInstanceRoot(t.gameObject) == t.gameObject) nested++;

var g = root.transform.Find("Grid/Ground");
string groundInfo = g == null ? "NO Ground" :
    ("sortingLayer=" + g.GetComponent<UnityEngine.Tilemaps.TilemapRenderer>().sortingLayerName +
     " order=" + g.GetComponent<UnityEngine.Tilemaps.TilemapRenderer>().sortingOrder);

sb.Append("children=" + root.transform.childCount +
          " spriteRenderers=" + srs.Length + " nullSprite=" + nullSprite +
          " tilemaps=" + tiles.Length + " usedTiles=" + tileCount +
          " tilemapColliders=" + cols.Length + " rigidbodies=" + rbs.Length +
          " parallax=" + pars.Length + " nestedPrefabs=" + nested + " | " + groundInfo);

UnityEditor.PrefabUtility.UnloadPrefabContents(root);
return sb.ToString();
