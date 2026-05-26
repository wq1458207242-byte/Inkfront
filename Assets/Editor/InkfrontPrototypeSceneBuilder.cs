using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class InkfrontPrototypeSceneBuilder
{
    const string ScenePath = "Assets/Scenes/InkfrontPrototype.unity";

    [MenuItem("GameDK/Build Inkfront Prototype Scene")]
    public static void BuildScene()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        var bootstrap = new GameObject("Inkfront Prototype Bootstrap");
        bootstrap.AddComponent<InkfrontPrototype>();

        var camera = new GameObject("Main Camera").AddComponent<Camera>();
        camera.tag = "MainCamera";
        camera.transform.position = new Vector3(0f, 9.8f, -8.6f);
        camera.transform.rotation = Quaternion.Euler(62f, 0f, 0f);
        camera.orthographic = true;
        camera.orthographicSize = 6.55f;
        camera.nearClipPlane = 0.1f;
        camera.farClipPlane = 100f;

        DressWithKenneyAssets();

        EditorSceneManager.SaveScene(scene, ScenePath);
        Selection.activeObject = bootstrap;
        Debug.Log("Built prototype scene at " + ScenePath);
    }

    static void DressWithKenneyAssets()
    {
        var root = new GameObject("Kenney Asset Dressing").transform;
        TryPlace("Assets/3D/kenney_modular-space-kit_1.0/Models/FBX format/room-large.fbx", root, new Vector3(0f, -0.16f, 0f), new Vector3(0f, 0f, 0f), Vector3.one * 2.1f);
        TryPlace("Assets/3D/kenney_space-station-kit/Models/FBX format/computer-wide.fbx", root, new Vector3(-5.4f, 0.2f, -4.6f), new Vector3(0f, 28f, 0f), Vector3.one * 1.1f);
        TryPlace("Assets/3D/kenney_space-station-kit/Models/FBX format/computer-system.fbx", root, new Vector3(5.5f, 0.2f, 4.4f), new Vector3(0f, -150f, 0f), Vector3.one * 1.1f);
        TryPlace("Assets/3D/kenney_space-station-kit/Models/FBX format/table-display.fbx", root, new Vector3(0f, 0.05f, -5.7f), new Vector3(0f, 180f, 0f), Vector3.one * 1.2f);
        TryPlace("Assets/3D/kenney_space-station-kit/Models/FBX format/container-wide.fbx", root, new Vector3(-7.2f, 0.05f, 5.3f), new Vector3(0f, 18f, 0f), Vector3.one);
        TryPlace("Assets/3D/kenney_space-station-kit/Models/FBX format/container-tall.fbx", root, new Vector3(7.2f, 0.05f, -5.2f), new Vector3(0f, -20f, 0f), Vector3.one);
        TryPlace("Assets/3D/kenney_space-station-kit/Models/FBX format/rail.fbx", root, new Vector3(-8.7f, 0.05f, 0f), new Vector3(0f, 90f, 0f), Vector3.one * 1.4f);
        TryPlace("Assets/3D/kenney_space-station-kit/Models/FBX format/rail.fbx", root, new Vector3(8.7f, 0.05f, 0f), new Vector3(0f, -90f, 0f), Vector3.one * 1.4f);
    }

    static void TryPlace(string assetPath, Transform parent, Vector3 position, Vector3 rotation, Vector3 scale)
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(assetPath);
        if (prefab == null)
        {
            Debug.LogWarning("Kenney asset not found: " + assetPath);
            return;
        }

        var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        instance.name = prefab.name;
        instance.transform.SetParent(parent);
        instance.transform.position = position;
        instance.transform.rotation = Quaternion.Euler(rotation);
        instance.transform.localScale = scale;
    }
}
