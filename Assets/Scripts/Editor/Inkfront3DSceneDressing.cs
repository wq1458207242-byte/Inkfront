#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class Inkfront3DSceneDressing
{
    const string RootName = "Kenney Asset Dressing";
    const string SpaceStation = "Assets/3D/kenney_space-station-kit/Models/FBX format/";
    const string ModularSpace = "Assets/3D/kenney_modular-space-kit_1.0/Models/FBX format/";
    const string Factory = "Assets/3D/kenney_factory-kit_3.0/Models/FBX format/";
    const string Prototype = "Assets/3D/kenney_prototype-kit/Models/FBX format/";

    [MenuItem("Inkfront/Apply 3D Command Room Dressing")]
    public static void ApplyCommandRoomDressing()
    {
        var root = ResetRoot();
        ConfigurePrototypeController();
        ClearFallbackGeometry();
        ConfigureCameraAndLights();
        BuildFloorLanguage(root);
        BuildRoomShell(root);
        BuildCommandStations(root);
        BuildGameplayReadableMarkers(root);
        BuildIndustrialBackline(root);
        BuildForegroundDepth(root);
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        Debug.Log("Inkfront 3D command room dressing applied using FBX assets. Center lane remains clear for gameplay.");
    }

    [MenuItem("Inkfront/Clear 3D Command Room Dressing")]
    public static void ClearCommandRoomDressing()
    {
        var existing = GameObject.Find(RootName);
        if (existing != null)
        {
            Object.DestroyImmediate(existing);
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        }
    }

    [MenuItem("Inkfront/Frame 3D Command Room Camera")]
    public static void FrameCommandRoomCamera()
    {
        ConfigureCameraAndLights();
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        Debug.Log("Inkfront 3D command room camera framed for a perspective battle view.");
    }

    static Transform ResetRoot()
    {
        var existing = GameObject.Find(RootName);
        if (existing != null)
        {
            Object.DestroyImmediate(existing);
        }

        var root = new GameObject(RootName).transform;
        Undo.RegisterCreatedObjectUndo(root.gameObject, "Create Kenney Asset Dressing");
        return root;
    }

    static void ConfigurePrototypeController()
    {
        var controller = Object.FindObjectOfType<InkfrontPrototype>();
        if (controller == null)
        {
            return;
        }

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
            if (obj != null)
            {
                Object.DestroyImmediate(obj);
            }
        }

        var markers = Object.FindObjectsOfType<Transform>();
        foreach (var marker in markers)
        {
            if (marker != null && marker.name == "Grid Marker")
            {
                Object.DestroyImmediate(marker.gameObject);
            }
        }
    }

    static void ConfigureCameraAndLights()
    {
        var camera = Camera.main;
        if (camera != null)
        {
            Undo.RecordObject(camera.transform, "Frame Inkfront Camera");
            Undo.RecordObject(camera, "Frame Inkfront Camera");
            camera.transform.position = new Vector3(0f, 7.4f, -11.2f);
            camera.transform.LookAt(new Vector3(0f, 0.05f, 0.35f));
            camera.orthographic = false;
            camera.fieldOfView = 40f;
            camera.nearClipPlane = 0.1f;
            camera.farClipPlane = 80f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.025f, 0.035f, 0.055f);
            EditorUtility.SetDirty(camera);
        }

        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.16f, 0.19f, 0.24f);
        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(0.025f, 0.035f, 0.055f);
        RenderSettings.fogDensity = 0.018f;

        EnsureLight("Key Tactical Light", LightType.Directional, new Vector3(0f, 8f, -4f), Quaternion.Euler(55f, -35f, 0f), 1.25f, new Color(0.82f, 0.92f, 1f));
        EnsureLight("Blue Table Glow", LightType.Point, new Vector3(-2.8f, 2.1f, -1f), Quaternion.identity, 3.6f, new Color(0.2f, 0.7f, 1f), 9f);
        EnsureLight("Red Gate Glow", LightType.Point, new Vector3(6.8f, 2.4f, 1.8f), Quaternion.identity, 2.4f, new Color(1f, 0.18f, 0.08f), 7f);
    }

    static void EnsureLight(string name, LightType type, Vector3 position, Quaternion rotation, float intensity, Color color, float range = 10f)
    {
        var light = GameObject.Find(name)?.GetComponent<Light>();
        if (light == null)
        {
            light = new GameObject(name).AddComponent<Light>();
            Undo.RegisterCreatedObjectUndo(light.gameObject, "Create Light");
        }

        light.type = type;
        light.intensity = intensity;
        light.color = color;
        light.range = range;
        light.transform.position = position;
        light.transform.rotation = rotation;
    }

    static void BuildFloorLanguage(Transform root)
    {
        var floor = CreateGroup(root, "01 Floor And Playfield");
        for (int x = -3; x <= 3; x++)
        {
            for (int z = -2; z <= 2; z++)
            {
                Place(SpaceStation + "floor-panel.fbx", floor, "Station Floor " + x + "," + z, new Vector3(x * 2f, -0.12f, z * 2f), Vector3.zero, Vector3.one * 1.95f);
            }
        }

        Place(SpaceStation + "floor-detail.fbx", floor, "Center Data Plate", new Vector3(0f, 0.02f, 0f), Vector3.zero, new Vector3(5.6f, 0.08f, 3.3f));
        Place(Prototype + "target-a-square.fbx", floor, "Alliance Objective Marker", new Vector3(-7.35f, 0.07f, -2.6f), new Vector3(0f, 0f, 0f), Vector3.one * 0.8f);
        Place(Prototype + "target-b-square.fbx", floor, "Enemy Objective Marker", new Vector3(7.35f, 0.07f, 2.6f), new Vector3(0f, 0f, 0f), Vector3.one * 0.8f);

        for (int z = -4; z <= 4; z += 2)
        {
            Place(SpaceStation + "rail.fbx", floor, "Left Safety Rail " + z, new Vector3(-8.65f, 0.1f, z), new Vector3(0f, 90f, 0f), Vector3.one);
            Place(SpaceStation + "rail.fbx", floor, "Right Safety Rail " + z, new Vector3(8.65f, 0.1f, z), new Vector3(0f, -90f, 0f), Vector3.one);
        }
    }

    static void BuildRoomShell(Transform root)
    {
        var shell = CreateGroup(root, "02 Room Shell");
        for (int x = -4; x <= 4; x++)
        {
            Place(ModularSpace + "template-wall.fbx", shell, "Back Wall " + x, new Vector3(x * 2f, 0f, 6.6f), new Vector3(0f, 180f, 0f), Vector3.one * 1.25f);
            if (x % 2 == 0)
            {
                Place(SpaceStation + "wall-window.fbx", shell, "Observation Window " + x, new Vector3(x * 2f, 0.05f, 6.25f), new Vector3(0f, 180f, 0f), Vector3.one);
            }
        }

        for (int z = -2; z <= 2; z++)
        {
            Place(ModularSpace + "template-wall.fbx", shell, "Left Side Wall " + z, new Vector3(-9.7f, 0f, z * 2f), new Vector3(0f, 90f, 0f), Vector3.one * 1.15f);
            Place(ModularSpace + "template-wall.fbx", shell, "Right Side Wall " + z, new Vector3(9.7f, 0f, z * 2f), new Vector3(0f, -90f, 0f), Vector3.one * 1.15f);
        }

        Place(ModularSpace + "gate.fbx", shell, "Enemy Bay Gate", new Vector3(7.85f, 0.2f, 0f), new Vector3(0f, -90f, 0f), Vector3.one * 1.4f);
        Place(ModularSpace + "gate-lasers.fbx", shell, "Enemy Bay Laser Warning", new Vector3(7.95f, 0.35f, 0f), new Vector3(0f, -90f, 0f), Vector3.one * 1.15f);
        Place(SpaceStation + "door-double-closed.fbx", shell, "Alliance Command Door", new Vector3(-7.85f, 0.2f, 0f), new Vector3(0f, 90f, 0f), Vector3.one * 1.2f);
    }

    static void BuildCommandStations(Transform root)
    {
        var stations = CreateGroup(root, "03 Command Stations");
        Place(SpaceStation + "table-display.fbx", stations, "Main Hologram Table", new Vector3(0f, 0.16f, -4.85f), Vector3.zero, new Vector3(1.45f, 1.1f, 1.45f));
        Place(SpaceStation + "table-display-small.fbx", stations, "Left Tactical Console", new Vector3(-4.8f, 0.12f, -5.45f), new Vector3(0f, 18f, 0f), Vector3.one);
        Place(SpaceStation + "table-display-small.fbx", stations, "Right Tactical Console", new Vector3(4.8f, 0.12f, -5.45f), new Vector3(0f, -18f, 0f), Vector3.one);
        Place(SpaceStation + "chair-armrest-headrest.fbx", stations, "Commander Chair", new Vector3(0f, 0.05f, -6.25f), new Vector3(0f, 0f, 0f), Vector3.one);
        Place(SpaceStation + "chair.fbx", stations, "Left Operator Chair", new Vector3(-4.8f, 0.05f, -6.25f), new Vector3(0f, 20f, 0f), Vector3.one);
        Place(SpaceStation + "chair.fbx", stations, "Right Operator Chair", new Vector3(4.8f, 0.05f, -6.25f), new Vector3(0f, -20f, 0f), Vector3.one);

        Place(SpaceStation + "display-wall-wide.fbx", stations, "Back Strategy Display", new Vector3(0f, 1.2f, 6.05f), new Vector3(0f, 180f, 0f), new Vector3(1.6f, 1.25f, 1.2f));
        Place(SpaceStation + "computer-wide.fbx", stations, "Left Back Computer", new Vector3(-5.2f, 0.45f, 5.55f), new Vector3(0f, 180f, 0f), Vector3.one);
        Place(SpaceStation + "computer-wide.fbx", stations, "Right Back Computer", new Vector3(5.2f, 0.45f, 5.55f), new Vector3(0f, 180f, 0f), Vector3.one);
    }

    static void BuildGameplayReadableMarkers(Transform root)
    {
        var markers = CreateGroup(root, "04 Gameplay Readability");
        Place(Prototype + "wall-low.fbx", markers, "Alliance Blue Cover", new Vector3(-6.4f, 0.08f, -4.6f), Vector3.zero, new Vector3(1.4f, 0.8f, 0.8f));
        Place(Prototype + "wall-low.fbx", markers, "Enemy Red Cover", new Vector3(6.4f, 0.08f, 4.6f), new Vector3(0f, 180f, 0f), new Vector3(1.4f, 0.8f, 0.8f));
        Place(Prototype + "target-a-round.fbx", markers, "Draw Start Pad", new Vector3(-6.95f, 0.08f, 0f), Vector3.zero, Vector3.one * 0.7f);
        Place(Prototype + "target-b-round.fbx", markers, "Enemy Spawn Pad", new Vector3(6.95f, 0.08f, 0f), Vector3.zero, Vector3.one * 0.7f);
    }

    static void BuildIndustrialBackline(Transform root)
    {
        var backline = CreateGroup(root, "05 Industrial Backline");
        Place(Factory + "pipe-large-long.fbx", backline, "Overhead Pipe A", new Vector3(-4.4f, 2.4f, 5.95f), new Vector3(0f, 90f, 0f), Vector3.one * 1.15f);
        Place(Factory + "pipe-large-bend.fbx", backline, "Overhead Pipe Bend L", new Vector3(-7.1f, 2.4f, 5.95f), new Vector3(0f, 90f, 0f), Vector3.one * 1.15f);
        Place(Factory + "pipe-large-long.fbx", backline, "Overhead Pipe B", new Vector3(4.4f, 2.4f, 5.95f), new Vector3(0f, 90f, 0f), Vector3.one * 1.15f);
        Place(Factory + "robot-arm-a.fbx", backline, "Left Maintenance Arm", new Vector3(-8.15f, 0.1f, 4.55f), new Vector3(0f, 115f, 0f), Vector3.one);
        Place(Factory + "robot-arm-b.fbx", backline, "Right Maintenance Arm", new Vector3(8.15f, 0.1f, 4.55f), new Vector3(0f, -115f, 0f), Vector3.one);
        Place(Factory + "screen-panel-wide.fbx", backline, "Diagnostics Panel", new Vector3(0f, 0.7f, 5.25f), new Vector3(0f, 180f, 0f), Vector3.one);
    }

    static void BuildForegroundDepth(Transform root)
    {
        var foreground = CreateGroup(root, "06 Foreground Depth");
        Place(SpaceStation + "container-wide.fbx", foreground, "Left Foreground Cargo", new Vector3(-8.2f, 0.05f, -5.8f), new Vector3(0f, 22f, 0f), Vector3.one);
        Place(SpaceStation + "container-tall.fbx", foreground, "Right Foreground Cargo", new Vector3(8.1f, 0.05f, -5.7f), new Vector3(0f, -18f, 0f), Vector3.one);
        Place(SpaceStation + "stairs-small-edges.fbx", foreground, "Left Service Step", new Vector3(-6.6f, 0.05f, -6.4f), new Vector3(0f, 24f, 0f), Vector3.one);
        Place(SpaceStation + "stairs-small-edges.fbx", foreground, "Right Service Step", new Vector3(6.6f, 0.05f, -6.4f), new Vector3(0f, -24f, 0f), Vector3.one);
    }

    static Transform CreateGroup(Transform parent, string name)
    {
        var group = new GameObject(name).transform;
        group.SetParent(parent, false);
        return group;
    }

    static GameObject Place(string assetPath, Transform parent, string name, Vector3 position, Vector3 euler, Vector3 scale)
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(assetPath);
        if (prefab == null)
        {
            Debug.LogWarning("Missing 3D asset: " + assetPath);
            return null;
        }

        var instance = PrefabUtility.InstantiatePrefab(prefab) as GameObject;
        if (instance == null)
        {
            return null;
        }

        Undo.RegisterCreatedObjectUndo(instance, "Place " + name);
        instance.name = name;
        instance.transform.SetParent(parent, false);
        instance.transform.localPosition = position;
        instance.transform.localRotation = Quaternion.Euler(euler);
        instance.transform.localScale = scale;
        return instance;
    }
}
#endif
