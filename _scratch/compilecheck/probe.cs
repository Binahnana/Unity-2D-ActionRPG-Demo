using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEditor;
using UnityEngine.Rendering.Universal;

public class ApiProbe
{
    public static void P()
    {
        var go = new GameObject();

        // --- UniversalAdditionalCameraData 上到底哪个成员可以设 2D Renderer
        var camData = go.AddComponent<UniversalAdditionalCameraData>();
        var r2d = AssetDatabase.LoadAssetAtPath<Renderer2DData>("x");
        camData.renderer = r2d;

        // --- Tilemap 碰撞组合
        var tmc = go.AddComponent<TilemapCollider2D>();
        tmc.usedByComposite = true;
        var cc = go.AddComponent<CompositeCollider2D>();
        cc.layerType = CompositeLayerType.Ruleset;
        cc.generateContacts = false;

        // --- SpriteRect 成员
        var sr = new UnityEditor.U2D.Sprites.SpriteRect();
        sr.name = "a";
        sr.rect = new Rect(0, 0, 16, 16);
        sr.pivot = new Vector2(0.5f, 0.5f);
        sr.alignment = SpriteAlignment.Center;
        sr.border = new Vector4(0, 0, 0, 0);

        // --- Tile 成员
        var tile = ScriptableObject.CreateInstance<Tile>();
        tile.sprite = null;
        tile.color = Color.white;
        tile.colliderType = Tile.ColliderType.None;

        // --- Grid / Tilemap
        var grid = go.AddComponent<Grid>();
        grid.cellSize = new Vector3(1, 1, 0);
        grid.cellLayout = GridLayout.CellLayout.Rectangle;
        var tm = go.AddComponent<Tilemap>();
        tm.SetTile(new Vector3Int(0, 0, 0), tile);
        Vector3 center = tm.GetCellCenterWorld(new Vector3Int(1, 2, 0));
        var tr = go.AddComponent<TilemapRenderer>();
        tr.mode = TilemapRenderer.Mode.Chunk;
        tr.sortingLayerName = "Ground";

        // --- Light2D
        var l = go.AddComponent<Light2D>();
        l.lightType = Light2D.LightType.Global;
        l.intensity = 1f;
    }
}
