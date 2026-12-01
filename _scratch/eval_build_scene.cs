var active = UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene();
if (active.isDirty)
    return "ABORT: 褰撳墠鍦烘櫙鏈夋湭淇濆瓨鏀瑰姩锛? + active.path + "锛夛紝鍏?Ctrl+S 鎴栧垏鍒板埆鐨勫満鏅啀璺戙€?;

const string Root = "Assets/Pixel Fantasy Caves/";
const string Demo = Root + "Demo/";
var inv = System.Globalization.CultureInfo.InvariantCulture;

// ---------- 1. Sorting Layers ----------
string[] want = { "Background", "Ground", "Props", "Player", "Front" };
var tm = new UnityEditor.SerializedObject(UnityEditor.AssetDatabase.LoadMainAssetAtPath("ProjectSettings/TagManager.asset"));
var layers = tm.FindProperty("sortingLayers");
var have = new System.Collections.Generic.HashSet<string>();
for (int i = 0; i < layers.arraySize; i++) have.Add(layers.GetArrayElementAtIndex(i).FindPropertyRelative("name").stringValue);
int addedLayers = 0;
foreach (var n in want)
    if (!have.Contains(n))
    {
        int idx = layers.arraySize;
        layers.InsertArrayElementAtIndex(idx);
        layers.GetArrayElementAtIndex(idx).FindPropertyRelative("name").stringValue = n;
        addedLayers++;
    }
tm.ApplyModifiedProperties();

// ---------- 2. 鑳屾櫙瀵煎叆璁剧疆 ----------
string[] bgs = { "background1", "background2", "background3", "background4a", "background4b" };
int fixedBgs = 0;
foreach (var b in bgs)
{
    var imp = UnityEditor.AssetImporter.GetAtPath(Root + b + ".png") as TextureImporter;
    if (imp == null) continue;
    if (imp.spritePixelsPerUnit == 16f && imp.filterMode == FilterMode.Point && !imp.mipmapEnabled) continue;
    imp.textureType = TextureImporterType.Sprite;
    imp.spriteImportMode = SpriteImportMode.Single;
    imp.spritePixelsPerUnit = 16f;
    imp.filterMode = FilterMode.Point;
    imp.mipmapEnabled = false;
    imp.wrapMode = TextureWrapMode.Clamp;
    imp.SaveAndReimport();
    fixedBgs++;
}

// ---------- 3. 鍥鹃泦 Sprite 绱㈠紩 ----------
var sprites = new System.Collections.Generic.Dictionary<string, Sprite>();
foreach (var sheet in new[] { "Sliced/mainlev_build.png", "Sliced/props1.png", "Sliced/props2.png" })
    foreach (var o in UnityEditor.AssetDatabase.LoadAllAssetsAtPath(Root + sheet))
    {
        var s = o as Sprite;
        if (s != null && !sprites.ContainsKey(s.name)) sprites[s.name] = s;
    }

// ---------- 4. Tile 璧勪骇 ----------
UnityEditor.AssetDatabase.DeleteAsset(Demo + "Tiles");
UnityEditor.AssetDatabase.Refresh();
string tileDir = Demo + "Tiles";
System.IO.Directory.CreateDirectory(tileDir);
UnityEditor.AssetDatabase.Refresh();

var tilesByName = new System.Collections.Generic.Dictionary<string, UnityEngine.Tilemaps.Tile>();
var setBuckets = new System.Collections.Generic.Dictionary<string, System.Collections.Generic.List<string>>();
foreach (var line in System.IO.File.ReadAllLines(Demo + "Tiles.csv"))
{
    var f = line.Split(',');
    if (f.Length < 3 || f[0] == "tile") continue;
    Sprite sp;
    if (!sprites.TryGetValue(f[2], out sp)) continue;
    string ap = tileDir + "/" + f[0] + ".asset";
    var tile = UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.Tilemaps.Tile>(ap);
    if (tile == null)
    {
        tile = ScriptableObject.CreateInstance<UnityEngine.Tilemaps.Tile>();
        UnityEditor.AssetDatabase.CreateAsset(tile, ap);
    }
    tile.sprite = sp;
    tile.color = Color.white;
    tile.colliderType = UnityEngine.Tilemaps.Tile.ColliderType.None;
    UnityEditor.EditorUtility.SetDirty(tile);
    tilesByName[f[0]] = tile;
    System.Collections.Generic.List<string> bucket;
    if (!setBuckets.TryGetValue(f[1], out bucket)) { bucket = new System.Collections.Generic.List<string>(); setBuckets[f[1]] = bucket; }
    bucket.Add(f[0]);
}

// ---------- 5. 鏂板満鏅?----------
var scene = UnityEditor.SceneManagement.EditorSceneManager.NewScene(UnityEditor.SceneManagement.NewSceneSetup.EmptyScene, UnityEditor.SceneManagement.NewSceneMode.Single);

var camGo = new GameObject("Main Camera") { tag = "MainCamera" };
var cam = camGo.AddComponent<Camera>();
cam.orthographic = true;
cam.orthographicSize = 8f;
cam.clearFlags = CameraClearFlags.SolidColor;
cam.backgroundColor = new Color(0.03f, 0.035f, 0.055f, 1f);
camGo.transform.position = new Vector3(32f, 11f, -10f);
camGo.AddComponent<UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>();

var lightGo = new GameObject("Global Light 2D");
var light = lightGo.AddComponent<UnityEngine.Rendering.Universal.Light2D>();
light.lightType = UnityEngine.Rendering.Universal.Light2D.LightType.Global;
light.intensity = 1f;

// ---------- 6. 鑳屾櫙瑙嗗樊灞?----------
var bgRoot = new GameObject("Background");
float[] factors = { 0.10f, 0.22f, 0.36f, 0.52f, 0.70f };
int madeBgs = 0;
for (int i = 0; i < bgs.Length; i++)
{
    var sp = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>(Root + bgs[i] + ".png");
    if (sp == null) continue;
    var go = new GameObject(bgs[i]);
    go.transform.SetParent(bgRoot.transform, false);
    var sr = go.AddComponent<SpriteRenderer>();
    sr.sprite = sp;
    sr.sortingLayerName = "Background";
    sr.sortingOrder = i;
    go.transform.position = new Vector3(32f, 11f, -1f - i);
    var pl = go.AddComponent<ParallaxLayer>();
    pl.factor = factors[i];
    madeBgs++;
}

// ---------- 7. Grid + Tilemap + 纰版挒 ----------
var gridGo = new GameObject("Grid");
var grid = gridGo.AddComponent<Grid>();
grid.cellSize = new Vector3(1f, 1f, 0f);
grid.cellLayout = GridLayout.CellLayout.Rectangle;

var gGo = new GameObject("Ground", typeof(UnityEngine.Tilemaps.Tilemap), typeof(TilemapRenderer));
gGo.transform.SetParent(gridGo.transform, false);
var ground = gGo.GetComponent<UnityEngine.Tilemaps.Tilemap>();
var gren = gGo.GetComponent<TilemapRenderer>();
gren.sortingLayerName = "Ground";
gren.mode = TilemapRenderer.Mode.Chunk;

var rng = new System.Random(20261029);
int painted = 0;
foreach (var line in System.IO.File.ReadAllLines(Demo + "Terrain.csv"))
{
    var f = line.Split(',');
    if (f.Length < 5 || f[0] == "x0") continue;
    int x0 = int.Parse(f[0], inv), y0 = int.Parse(f[1], inv), x1 = int.Parse(f[2], inv), y1 = int.Parse(f[3], inv);
    System.Collections.Generic.List<string> bucket;
    if (!setBuckets.TryGetValue(f[4], out bucket) || bucket.Count == 0) continue;
    for (int x = x0; x <= x1; x++)
        for (int y = y0; y <= y1; y++)
        {
            ground.SetTile(new Vector3Int(x, y, 0), tilesByName[bucket[rng.Next(bucket.Count)]]);
            painted++;
        }
}
// 鎸栧潙
for (int x = 33; x <= 36; x++)
    for (int y = 0; y <= 3; y++) { ground.SetTile(new Vector3Int(x, y, 0), null); painted--; }

gGo.AddComponent<TilemapCollider2D>();
var rb = gGo.AddComponent<Rigidbody2D>();
rb.bodyType = RigidbodyType2D.Static;

// ---------- 8. 璋冭壊鏉?----------
var palGo = new GameObject("CavePalette");
var palGrid = palGo.AddComponent<Grid>();
palGrid.cellSize = new Vector3(1f, 1f, 0f);
var palMapGo = new GameObject("Tilemap", typeof(UnityEngine.Tilemaps.Tilemap), typeof(TilemapRenderer));
palMapGo.transform.SetParent(palGo.transform, false);
var palMap = palMapGo.GetComponent<UnityEngine.Tilemaps.Tilemap>();
palMapGo.GetComponent<TilemapRenderer>().mode = TilemapRenderer.Mode.Individual;
int px = 0;
foreach (var kv in tilesByName) { palMap.SetTile(new Vector3Int(px, 0, 0), kv.Value); px++; }
UnityEditor.PrefabUtility.SaveAsPrefabAsset(palGo, Demo + "CavePalette.prefab");
UnityEngine.Object.DestroyImmediate(palGo);

// ---------- 9. 閬撳叿 ----------
var propsRoot = new GameObject("Props");
propsRoot.transform.SetParent(gridGo.transform, false);
int madeProps = 0, missProps = 0;
foreach (var line in System.IO.File.ReadAllLines(Demo + "Layout.csv"))
{
    var f = line.Split(',');
    if (f.Length < 6 || f[0] == "sheet") continue;
    Sprite sp;
    if (!sprites.TryGetValue(f[1], out sp)) { missProps++; continue; }
    var go = new GameObject(f[1]);
    go.transform.SetParent(propsRoot.transform, false);
    var sr = go.AddComponent<SpriteRenderer>();
    sr.sprite = sp;
    sr.sortingLayerName = f[5];
    sr.sortingOrder = int.Parse(f[4], inv);
    float cx = float.Parse(f[2], inv), cy = float.Parse(f[3], inv);
    go.transform.position = new Vector3(cx, cy, 0f);
    madeProps++;
}

// ---------- 10. 淇濆瓨 ----------
UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(scene);
UnityEditor.SceneManagement.EditorSceneManager.SaveScene(scene, Demo + "CaveLevel.unity");
UnityEditor.AssetDatabase.SaveAssets();

return "layers+" + addedLayers + " bgFixed+" + fixedBgs + " bgLayers=" + madeBgs +
       " tiles=" + tilesByName.Count + " painted=" + painted +
       " props=" + madeProps + (missProps > 0 ? " MISSING=" + missProps : "") +
       " scene=" + Demo + "CaveLevel.unity";

