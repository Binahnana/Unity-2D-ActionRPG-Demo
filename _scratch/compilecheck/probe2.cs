using UnityEngine;
using UnityEditor;
using UnityEditor.U2D.Sprites;
using UnityEngine.Rendering.Universal;

public class ApiProbe2
{
    public static void P()
    {
        // --- SpriteRect 能否裸名解析
        var bare = new SpriteRect();
        bare.name = "n";
        bare.rect = new Rect(0, 0, 16, 16);
        bare.pivot = new Vector2(0.5f, 0.5f);
        bare.alignment = SpriteAlignment.Center;
        bare.border = new Vector4(0, 0, 0, 0);

        // --- 数据提供者链路
        var importer = AssetImporter.GetAtPath("Assets/x.png");
        var factory = new SpriteDataProviderFactories();
        factory.Init();
        var dp = factory.GetSpriteEditorDataProviderFromObject(importer);
        dp.InitSpriteEditorDataProvider();
        var rects = dp.GetSpriteRects();
        rects[0].rect = new Rect(0, 0, 16, 16);
        dp.SetSpriteRects(rects);
        dp.Apply();

        var editCap = dp.GetDataProvider<ISpriteFrameEditCapability>();
        var cap = editCap.GetEditCapability();
        bool ok = cap.HasCapability(EEditCapability.EditSpriteRect);
        bool ok2 = cap.HasCapability(EEditCapability.CreateAndDeleteSprite);

        // --- 相机 2D Renderer 成员名
        var go = new GameObject();
        var camData = go.AddComponent<UniversalAdditionalCameraData>();
        var r2d = AssetDatabase.LoadAssetAtPath<Renderer2DData>("x");
        camData.renderType = CameraRenderType.Base;
        camData.scriptableRenderer = r2d;
    }
}
