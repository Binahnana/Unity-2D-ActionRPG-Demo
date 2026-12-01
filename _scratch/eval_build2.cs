var active = UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene();
string note = active.isDirty ? ("(note: " + active.path + " had unsaved changes; used additive scene, did not touch it) ") : "";

const string Root = "Assets/Pixel Fantasy Caves/";
const string Demo = Root + "Demo/";
var inv = System.Globalization.CultureInfo.InvariantCulture;

// 0. 先关掉已存在的 CaveLevel（不脏才关），避免重复叠加
for (int si = UnityEngine.SceneManagement.SceneManager.sceneCount - 1; si >= 0; si--)
{
    var s0 = UnityEngine.SceneManagement.SceneManager.GetSceneAt(si);
    if (s0.path == Demo + "CaveLevel.unity" && !s0.isDirty)
        UnityEditor.SceneManagement.EditorSceneManager.CloseScene(s0, true);
}

// 1. sorting layers
string[] want = { "Background", "Ground", "Props", "Player", "Front" };
var tmo = new UnityEditor.SerializedObject(UnityEditor.AssetDatabase.LoadMainAssetAtPath("ProjectSettings/TagManager.asset"));
var layers = tmo.FindProperty("m_SortingLayers");
if (layers == null) return "ABORT: m_SortingLayers not found on TagManager";
var have = new System.Collections.Generic.HashSet<string>();
for (int i = 0; i < layers.arraySize; i++) have.Add(layers.GetArrayElementAtIndex(i).FindPropertyRelative("name").stringValue);
int addedLayers = 0;
int nextId = 1000;
foreach (var n in want)
{
    if (have.Contains(n)) continue;
    int idx = layers.arraySize;
    layers.InsertArrayElementAtIndex(idx);
    var e = layers.GetArrayElementAtIndex(idx);
    e.FindPropertyRelative("name").stringValue = n;
    e.FindPropertyRelative("uniqueID").intValue = nextId++;
    e.FindPropertyRelative("locked").boolValue = false;
    addedLayers++;
}
tmo.ApplyModifiedProperties();

// 2. background import settings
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

// 3. atlas sprite index
var sprites = new System.Collections.Generic.Dictionary<string, Sprite>();
foreach (var sheet in new[] { "Sliced/mainlev_build.png", "Sliced/props1.png", "Sliced/props2.png" })
{
    foreach (var o in UnityEditor.AssetDatabase.LoadAllAssetsAtPath(Root + sheet))
    {
        var s = o as Sprite;
        if (s != null && !sprites.ContainsKey(s.name)) sprites[s.name] = s;
    }
}

// 4. tile assets
UnityEditor.AssetDatabase.DeleteAsset(Demo + "Tiles");
System.IO.Directory.CreateDirectory(Demo + "Tiles");
UnityEditor.AssetDatabase.Refresh();

var tilesByName = new System.Collections.Generic.Dictionary<string, UnityEngine.Tilemaps.Tile>();
var setBuckets = new System.Collections.Generic.Dictionary<string, System.Collections.Generic.List<string>>();
foreach (var line in System.IO.File.ReadAllLines("_scratch/" + "Tiles.csv"))
{
    var f = line.Split(',');
    if (f.Length < 3 || f[0] == "tile") continue;
    Sprite sp;
    if (!sprites.TryGetValue(f[2], out sp)) continue;
    string ap = Demo + "Tiles/" + f[0] + ".asset";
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

// 5. fresh scene (ADDITIVE: 涓嶅姩 SampleScene锛屼篃涓嶈鐩栧畠鐨勬湭淇濆瓨鏀瑰姩)
var scene = UnityEditor.SceneManagement.EditorSceneManager.NewScene(UnityEditor.SceneManagement.NewSceneSetup.EmptyScene, UnityEditor.SceneManagement.NewSceneMode.Additive);
UnityEditor.SceneManagement.EditorSceneManager.SetActiveScene(scene);

var camGo = new GameObject("Main Camera");
camGo.tag = "MainCamera";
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

// 6. parallax backgrounds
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
    go.AddComponent<ParallaxLayer>().factor = factors[i];
    madeBgs++;
}

// 7. grid + tilemap + collider
var gridGo = new GameObject("Grid");
var grid = gridGo.AddComponent<Grid>();
grid.cellSize = new Vector3(1f, 1f, 0f);
grid.cellLayout = GridLayout.CellLayout.Rectangle;

var gGo = new GameObject("Ground", typeof(UnityEngine.Tilemaps.Tilemap), typeof(UnityEngine.Tilemaps.TilemapRenderer));
gGo.transform.SetParent(gridGo.transform, false);
var ground = gGo.GetComponent<UnityEngine.Tilemaps.Tilemap>();
var gren = gGo.GetComponent<UnityEngine.Tilemaps.TilemapRenderer>();
gren.sortingLayerName = "Ground";
gren.mode = UnityEngine.Tilemaps.TilemapRenderer.Mode.Chunk;

var rng = new System.Random(20261029);
int painted = 0;
foreach (var line in System.IO.File.ReadAllLines("_scratch/" + "Terrain.csv"))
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
for (int x = 33; x <= 36; x++)
    for (int y = 0; y <= 3; y++) { ground.SetTile(new Vector3Int(x, y, 0), null); painted--; }

gGo.AddComponent<UnityEngine.Tilemaps.TilemapCollider2D>();
var rb = gGo.AddComponent<Rigidbody2D>();
rb.bodyType = RigidbodyType2D.Static;

// 8. palette prefab
var palGo = new GameObject("CavePalette");
palGo.AddComponent<Grid>().cellSize = new Vector3(1f, 1f, 0f);
var palMapGo = new GameObject("Tilemap", typeof(UnityEngine.Tilemaps.Tilemap), typeof(UnityEngine.Tilemaps.TilemapRenderer));
palMapGo.transform.SetParent(palGo.transform, false);
palMapGo.GetComponent<UnityEngine.Tilemaps.TilemapRenderer>().mode = UnityEngine.Tilemaps.TilemapRenderer.Mode.Individual;
var palMap = palMapGo.GetComponent<UnityEngine.Tilemaps.Tilemap>();
int px = 0;
foreach (var kv in tilesByName) { palMap.SetTile(new Vector3Int(px, 0, 0), kv.Value); px++; }
UnityEditor.PrefabUtility.SaveAsPrefabAsset(palGo, Demo + "CavePalette.prefab");
UnityEngine.Object.DestroyImmediate(palGo);

// 9. props
var propsRoot = new GameObject("Props");
propsRoot.transform.SetParent(gridGo.transform, false);
int madeProps = 0, missProps = 0;
foreach (var line in System.IO.File.ReadAllLines("_scratch/" + "Layout.csv"))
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
    go.transform.position = new Vector3(float.Parse(f[2], inv), float.Parse(f[3], inv), 0f);
    madeProps++;
}

// 10. save
UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(scene);
UnityEditor.SceneManagement.EditorSceneManager.SaveScene(scene, Demo + "CaveLevel.unity");
UnityEditor.AssetDatabase.SaveAssets();

return note + "layers+" + addedLayers + " bgFixed+" + fixedBgs + " bgLayers=" + madeBgs +
       " tiles=" + tilesByName.Count + " painted=" + painted +
       " props=" + madeProps + (missProps > 0 ? " MISSING=" + missProps : "") +
       " scene=" + Demo + "CaveLevel.unity";
