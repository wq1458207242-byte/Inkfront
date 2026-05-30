#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using System.Collections.Generic;

public class AudioManagerSetup : EditorWindow
{
    [MenuItem("Tools/Setup Audio Manager")]
    public static void ShowWindow()
    {
        GetWindow<AudioManagerSetup>("Audio Manager Setup");
    }

    void OnGUI()
    {
        GUILayout.Label("Audio Manager 一键设置工具", EditorStyles.boldLabel);
        EditorGUILayout.Space();

        GUILayout.Label("此工具将自动完成以下设置：", EditorStyles.helpBox);
        GUILayout.Label("1. 在当前场景创建AudioManager对象");
        GUILayout.Label("2. 加载所有音效文件");
        GUILayout.Label("3. 配置AudioManager组件");

        EditorGUILayout.Space();

        if (GUILayout.Button("一键设置音效", GUILayout.Height(40)))
        {
            SetupAudioManager();
        }

        EditorGUILayout.Space();
        GUILayout.Label("音效路径: Assets/Desert Shooter Bundle/Sounds/", EditorStyles.miniLabel);
    }

    static void SetupAudioManager()
    {
        string soundRoot = "Assets/Desert Shooter Bundle/Sounds";

        if (!AssetDatabase.IsValidFolder(soundRoot))
        {
            EditorUtility.DisplayDialog("错误", "找不到音效目录: " + soundRoot, "确定");
            return;
        }

        GameObject audioManagerObj = null;
        AudioManager audioManager = null;

        audioManagerObj = GameObject.Find("AudioManager");
        if (audioManagerObj == null)
        {
            audioManagerObj = new GameObject("AudioManager");
            audioManager = audioManagerObj.AddComponent<AudioManager>();
            Debug.Log("已创建 AudioManager 对象");
        }
        else
        {
            audioManager = audioManagerObj.GetComponent<AudioManager>();
            if (audioManager == null)
            {
                audioManager = audioManagerObj.AddComponent<AudioManager>();
            }
            Debug.Log("已找到 AudioManager 对象");
        }

        SerializedObject serializedObject = new SerializedObject(audioManager);

        LoadSoundClips(soundRoot + "/Coin", serializedObject, "coinSounds");
        LoadSoundClips(soundRoot + "/Error", serializedObject, "errorSounds");
        LoadSoundClips(soundRoot + "/Explosions", serializedObject, "explosionSounds");
        LoadSoundClips(soundRoot + "/Fall", serializedObject, "fallSounds");
        LoadSoundClips(soundRoot + "/Hurt", serializedObject, "hurtSounds");
        LoadSoundClips(soundRoot + "/Jump", serializedObject, "jumpSounds");
        LoadSoundClips(soundRoot + "/Lose", serializedObject, "loseSounds");
        LoadSoundClips(soundRoot + "/Move", serializedObject, "moveSounds");
        LoadSoundClips(soundRoot + "/Select", serializedObject, "selectSounds");
        LoadSoundClips(soundRoot + "/Shoot", serializedObject, "shootSounds");

        serializedObject.ApplyModifiedProperties();

        EditorUtility.SetDirty(audioManagerObj);
        AssetDatabase.SaveAssets();

        Debug.Log("AudioManager 设置完成!");
        EditorUtility.DisplayDialog("成功", "AudioManager 设置完成!\n所有音效已自动加载。", "确定");
    }

    static void LoadSoundClips(string folderPath, SerializedObject serializedObject, string propertyName)
    {
        SerializedProperty prop = serializedObject.FindProperty(propertyName);
        if (prop == null)
        {
            Debug.LogError("找不到属性: " + propertyName);
            return;
        }

        prop.ClearArray();

        if (!AssetDatabase.IsValidFolder(folderPath))
        {
            Debug.LogWarning("文件夹不存在: " + folderPath);
            return;
        }

        string[] guids = AssetDatabase.FindAssets("t:AudioClip", new[] { folderPath });
        List<AudioClip> clips = new List<AudioClip>();

        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            AudioClip clip = AssetDatabase.LoadAssetAtPath<AudioClip>(path);
            if (clip != null)
            {
                clips.Add(clip);
            }
        }

        for (int i = 0; i < clips.Count; i++)
        {
            prop.InsertArrayElementAtIndex(i);
            prop.GetArrayElementAtIndex(i).objectReferenceValue = clips[i];
        }

        Debug.Log("已加载 " + clips.Count + " 个音效: " + folderPath);
    }
}
#endif
