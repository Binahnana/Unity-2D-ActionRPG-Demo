string csvPath = "Assets/Pixel Fantasy Caves/Demo/SliceData.csv";
string[] lines = System.IO.File.ReadAllLines(csvPath);
var inv = System.Globalization.CultureInfo.InvariantCulture;

var bySheet = new System.Collections.Generic.Dictionary<string, System.Collections.Generic.List<string[]>>();
for (int i = 1; i < lines.Length; i++)
{
    var f = lines[i].Split(',');
    if (f.Length < 6) continue;
    if (!bySheet.ContainsKey(f[0])) bySheet[f[0]] = new System.Collections.Generic.List<string[]>();
    bySheet[f[0]].Add(f);
}

var factory = new UnityEditor.U2D.Sprites.SpriteDataProviderFactories();
factory.Init();
var sb = new System.Text.StringBuilder();

foreach (var kv in bySheet)
{
    string sheet = kv.Key;
    var importer = UnityEditor.AssetImporter.GetAtPath(sheet);
    if (importer == null) { sb.Append(sheet + "=MISSING; "); continue; }

    var dp = factory.GetSpriteEditorDataProviderFromObject(importer);
    if (dp == null) { sb.Append(sheet + "=NO_PROVIDER; "); continue; }
    dp.InitSpriteEditorDataProvider();

    var capProv = dp.GetDataProvider<UnityEditor.U2D.Sprites.ISpriteFrameEditCapability>();
    if (capProv == null) { sb.Append(sheet + "=NO_EDIT_CAP; "); continue; }
    var cap = capProv.GetEditCapability();
    if (!cap.HasCapability(UnityEditor.U2D.Sprites.EEditCapability.CreateAndDeleteSprite) ||
        !cap.HasCapability(UnityEditor.U2D.Sprites.EEditCapability.EditSpriteRect) ||
        !cap.HasCapability(UnityEditor.U2D.Sprites.EEditCapability.EditSpriteName))
    {
        sb.Append(sheet + "=CAPABILITY_MISSING_SKIPPED; ");
        continue;
    }

    var list = new System.Collections.Generic.List<UnityEditor.SpriteRect>();
    foreach (var f in kv.Value)
    {
        float x = float.Parse(f[2], inv);
        float y = float.Parse(f[3], inv);
        float w = float.Parse(f[4], inv);
        float h = float.Parse(f[5], inv);
        var sr = new UnityEditor.SpriteRect();
        sr.name = f[1];
        sr.rect = new UnityEngine.Rect(x, y, w, h);
        sr.pivot = new UnityEngine.Vector2(0.5f, 0.5f);
        sr.alignment = UnityEngine.SpriteAlignment.Center;
        sr.border = new UnityEngine.Vector4(0f, 0f, 0f, 0f);
        list.Add(sr);
    }

    dp.SetSpriteRects(list.ToArray());
    dp.Apply();
    importer.SaveAndReimport();
    sb.Append(sheet + "=" + list.Count + "; ");
}

return sb.ToString();

