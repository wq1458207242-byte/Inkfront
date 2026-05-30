#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class Inkfront3DSceneDressing
{
    const string LegacyRootName = "Kenney Asset Dressing";
    const string RootName = "Desert Shooter 2D Dressing";
    const string DesertRoot = "Assets/Desert Shooter Bundle/PNG/";
    const float PixelsPerUnit = 16f;

    [MenuItem("Inkfront/Apply Desert Shooter 2D Dressing")]
    public static void ApplyCommandRoomDressing()
    {
        var root = ResetRoot();
        ConfigurePrototypeController();
        ClearFallbackGeometry();
        ConfigureCamera();
        ConfigureDesertSprites();
        BuildSandMap(root);
        BuildBases(root);
        BuildCoverAndProps(root);
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        Debug.Log("Desert Shooter 2D dressing applied. Existing 3D Kenney dressing has been replaced with sprite map assets.");
    }

    [MenuItem("Inkfront/Clear Desert Shooter 2D Dressing")]
    public static void ClearCommandRoomDressing()
    {
        DestroyRoot(RootName);
        DestroyRoot(LegacyRootName);
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
    }

    [MenuItem("Inkfront/Frame Desert Shooter 2D Camera")]
    public static void FrameCommandRoomCamera()
    {
        ConfigureCamera();
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
    }

    static Transform ResetRoot()
    {
        DestroyRoot(RootName);
        DestroyRoot(LegacyRootName);
        var root = new GameObject(RootName).transform;
        Undo.RegisterCreatedObjectUndo(root.gameObject, "Create Desert Shooter 2D Dressing");
        return root;
    }

    static void DestroyRoot(string name)
    {
        var existing = GameObject.Find(name);
        if (existing != null)
        {
            Object.DestroyImmediate(existing);
        }
    }

    static void ConfigurePrototypeController()
    {
        var controller = Object.FindObjectOfType<InkfrontPrototype>();
        if (controller == null) return;

        var serialized = new SerializedObject(controller);
        var fallback = serialized.FindProperty("generateFallbackGeometry");
        if (fallback != null)
        {
            fallback.boolValue = false;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(controller);
        }
    }

    static void ClearFallbackGeometry()
    {
        var names = new[] { "Frontline Table", "Alliance Core", "Enemy Gate" };
        foreach (var name in names)
        {
            var obj = GameObject.Find(name);
            if (obj != null) Object.DestroyImmediate(obj);
        }
    }

    static void ConfigureCamera()
    {
        var camera = Camera.main;
        if (camera == null) return;

        Undo.RecordObject(camera.transform, "Frame Desert Shooter Camera");
        Undo.RecordObject(camera, "Frame Desert Shooter Camera");
        camera.transform.position = new Vector3(0f, 13f, 0f);
        camera.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
        camera.orthographic = true;
        camera.orthographicSize = 6.05f;
        camera.nearClipPlane = 0.1f;
        camera.farClipPlane = 40f;
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0.78f, 0.62f, 0.48f);
        EditorUtility.SetDirty(camera);

        RenderSettings.fog = false;
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = Color.white;
    }

    static void ConfigureDesertSprites()
    {
        var guids = AssetDatabase.FindAssets("t:Texture2D", new[] { "Assets/Desert Shooter Bundle/PNG" });
        foreach (var guid in guids)
        {
            var path = AssetDatabase.GUIDToAssetPath(guid);
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null) continue;

            var dirty = false;
            if (importer.textureType != TextureImporterType.Sprite)
            {
                importer.textureType = TextureImporterType.Sprite;
                dirty = true;
            }

            if (importer.spriteImportMode != SpriteImportMode.Single)
            {
                importer.spriteImportMode = SpriteImportMode.Single;
                dirty = true;
            }

            if (!Mathf.Approximately(importer.spritePixelsPerUnit, PixelsPerUnit))
            {
                importer.spritePixelsPerUnit = PixelsPerUnit;
                dirty = true;
            }

            if (dirty)
            {
                importer.filterMode = FilterMode.Point;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.alphaIsTransparency = true;
                importer.mipmapEnabled = false;
                importer.SaveAndReimport();
            }
        }
    }

    static void BuildSandMap(Transform root)
    {
        var map = CreateGroup(root, "01 Sand Map");
        for (int x = -12; x <= 12; x++)
        {
            for (int z = -7; z <= 7; z++)
            {
                Place(TilePath(SandTileId(x, z)), map, "Sand Tile", new Vector3(x, 0f, z), Vector2.one * 1.02f, -30, Color.white);
            }
        }

        BuildCompound(map, "Alliance Compound", -10, -7, -4, 4, new[] { 1, 2, 19, 20 }, new Color(0.9f, 0.84f, 1f, 1f));
        BuildCompound(map, "Raider Compound", 7, 10, -4, 4, new[] { 10, 11, 12, 28 }, new Color(0.94f, 0.95f, 1f, 1f));
        BuildBorder(map);
        BuildRoad(map);
    }

    static void BuildBases(Transform root)
    {
        var bases = CreateGroup(root, "02 Bases");
        Place(TilePath(151), bases, "Alliance Bunker", new Vector3(-8.6f, 0.08f, 0f), new Vector2(1.8f, 2.6f), -5, new Color(0.82f, 0.95f, 1f));
        Place(TilePath(151), bases, "Raider Outpost", new Vector3(8.6f, 0.08f, 0f), new Vector2(1.8f, 2.6f), -5, new Color(1f, 0.74f, 0.62f));
    }

    static void BuildCoverAndProps(Transform root)
    {
        var props = CreateGroup(root, "03 Cover And Props");
        for (int z = -3; z <= 3; z += 3)
        {
            Place(TilePath(167), props, "Blue Cover", new Vector3(-5.6f, 0.05f, z), Vector2.one, -10, Color.white);
            Place(TilePath(172), props, "Red Cover", new Vector3(5.6f, 0.05f, z), Vector2.one, -10, Color.white);
        }

        var positions = new[]
        {
            new Vector3(-11f, 0.06f, -6f), new Vector3(-6.4f, 0.06f, 5.4f),
            new Vector3(6.4f, 0.06f, -5.4f), new Vector3(11f, 0.06f, 6f)
        };

        for (int i = 0; i < positions.Length; i++)
        {
            var path = TilePath(i % 3 == 0 ? 99 : i % 3 == 1 ? 105 : 42);
            Place(path, props, "Desert Prop", positions[i], Vector2.one * 1.05f, -8, Color.white);
        }
    }

    static void BuildRoad(Transform parent)
    {
        for (int z = -7; z <= 7; z++)
        {
            Place(TilePath(11), parent, "Center Road", new Vector3(-1f, 0.025f, z), Vector2.one * 1.05f, -18, Color.white);
            Place(TilePath(12), parent, "Center Road", new Vector3(0f, 0.025f, z), Vector2.one * 1.05f, -18, Color.white);
            Place(TilePath(13), parent, "Center Road", new Vector3(1f, 0.025f, z), Vector2.one * 1.05f, -18, Color.white);
        }

        for (int x = -6; x <= 6; x++)
        {
            if (Mathf.Abs(x) <= 1) continue;
            Place(TilePath(20), parent, "Cross Lane", new Vector3(x, 0.02f, 0f), Vector2.one * 1.04f, -19, Color.white);
        }
    }

    static void BuildCompound(Transform parent, string name, int minX, int maxX, int minZ, int maxZ, int[] tileIds, Color tint)
    {
        for (var x = minX; x <= maxX; x++)
        {
            for (var z = minZ; z <= maxZ; z++)
            {
                var edge = x == minX || x == maxX || z == minZ || z == maxZ;
                var id = edge ? tileIds[0] : tileIds[Mathf.Abs((x + z) % tileIds.Length)];
                Place(TilePath(id), parent, name, new Vector3(x, 0.015f, z), Vector2.one * 1.03f, edge ? -21 : -22, tint);
            }
        }
    }

    static void BuildBorder(Transform parent)
    {
        for (int x = -12; x <= 12; x++)
        {
            Place(TilePath(20), parent, "North Border", new Vector3(x, 0.01f, 7f), Vector2.one * 1.03f, -23, new Color(0.94f, 0.82f, 0.68f, 1f));
            Place(TilePath(20), parent, "South Border", new Vector3(x, 0.01f, -7f), Vector2.one * 1.03f, -23, new Color(0.94f, 0.82f, 0.68f, 1f));
        }
    }

    static int SandTileId(int x, int z)
    {
        if ((x * 11 + z * 7) % 17 == 0) return 21;
        if ((x + z) % 11 == 0) return 22;
        return 19;
    }

    static string TilePath(int oneBasedTileId)
    {
        return DesertRoot + "Tiles/Tiles/tile_" + Mathf.Max(0, oneBasedTileId - 1).ToString("0000") + ".png";
    }

    static Transform CreateGroup(Transform parent, string name)
    {
        var group = new GameObject(name).transform;
        group.SetParent(parent, false);
        return group;
    }

    static GameObject Place(string spritePath, Transform parent, string name, Vector3 position, Vector2 size, int sortingOrder, Color tint)
    {
        var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(spritePath);
        if (sprite == null)
        {
            Debug.LogWarning("Missing Desert Shooter sprite: " + spritePath);
            return null;
        }

        var obj = new GameObject(name);
        Undo.RegisterCreatedObjectUndo(obj, "Place " + name);
        obj.transform.SetParent(parent, false);
        obj.transform.position = position;
        obj.transform.rotation = Quaternion.Euler(90f, 0f, 0f);

        var renderer = obj.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.color = tint;
        renderer.sortingOrder = sortingOrder;

        var spriteSize = sprite.bounds.size;
        obj.transform.localScale = new Vector3(
            spriteSize.x > 0f ? size.x / spriteSize.x : 1f,
            spriteSize.y > 0f ? size.y / spriteSize.y : 1f,
            1f);
        return obj;
    }
}
#endif
