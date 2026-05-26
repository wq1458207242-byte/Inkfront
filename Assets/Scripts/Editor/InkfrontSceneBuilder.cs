#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public static class InkfrontSceneBuilder
{
    const string FantasyPanel = "Assets/UI/kenney_fantasy-ui-borders/PNG/Default/Transparent center/panel-transparent-center-014.png";
    const string FantasyPanelSolid = "Assets/UI/kenney_fantasy-ui-borders/PNG/Default/Panel/panel-014.png";
    const string FantasyDivider = "Assets/UI/kenney_fantasy-ui-borders/PNG/Default/Divider/divider-002.png";

    [MenuItem("Inkfront/Create Main Menu Scene")]
    public static void CreateMainMenuScene()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var canvas = CreateCanvas("Main Menu Canvas");
        CreateEventSystem();

        var controllerObject = new GameObject("Main Menu Controller");
        var controller = controllerObject.AddComponent<MainMenuController>();

        CreateStretchImage(canvas.transform, "Background", new Color(0.02f, 0.025f, 0.035f, 1f));
        CreateText(canvas.transform, "Title", "INKFRONT COMMAND", new Vector2(0.5f, 0.68f), Vector2.zero, new Vector2(760f, 92f), 54, TextAnchor.MiddleCenter);
        CreateText(canvas.transform, "Subtitle", "Card orders. Drawn tactics. Poker-powered war room.", new Vector2(0.5f, 0.59f), Vector2.zero, new Vector2(820f, 44f), 22, TextAnchor.MiddleCenter);

        var startButton = CreateButton(canvas.transform, "Start Button", "START OPERATION", new Vector2(0.5f, 0.39f), Vector2.zero, new Vector2(360f, 86f));
        var quitButton = CreateButton(canvas.transform, "Quit Button", "QUIT", new Vector2(0.5f, 0.27f), Vector2.zero, new Vector2(260f, 70f));

        var serialized = new SerializedObject(controller);
        serialized.FindProperty("startButton").objectReferenceValue = startButton;
        serialized.FindProperty("quitButton").objectReferenceValue = quitButton;
        serialized.FindProperty("battleSceneName").stringValue = "InkfrontPrototype";
        serialized.ApplyModifiedPropertiesWithoutUndo();

        EditorSceneManager.SaveScene(scene, "Assets/Scenes/MainMenu.unity");
        AssetDatabase.SaveAssets();
    }

    [MenuItem("Inkfront/Fix Cursor Texture Import Settings")]
    public static void FixCursorTextureImportSettings()
    {
        ConfigureCursorTexture("Assets/UI/kenney_cursor-pack/PNG/Basic/Default/drawing_brush.png");
    }

    [MenuItem("Inkfront/Create Battle HUD Skeleton In Current Scene")]
    public static void CreateBattleHudSkeleton()
    {
        var canvas = Object.FindObjectOfType<Canvas>();
        if (canvas == null)
        {
            canvas = CreateCanvas("Battle HUD Canvas");
        }

        CreateEventSystem();

        var controller = Object.FindObjectOfType<InkfrontPrototype>();
        if (controller == null)
        {
            controller = new GameObject("Inkfront Prototype").AddComponent<InkfrontPrototype>();
        }

        var hudObject = CreateFullscreenRect("Battle HUD", canvas.transform).gameObject;
        var hud = hudObject.AddComponent<InkfrontBattleHud>();

        var statusText = CreateText(hudObject.transform, "Status Text", "Ink 0/0   Command 0/0", new Vector2(0f, 1f), new Vector2(260f, -56f), new Vector2(420f, 58f), 20, TextAnchor.UpperLeft);
        var waveText = CreateText(hudObject.transform, "Wave Text", "Wave 1", new Vector2(1f, 1f), new Vector2(-230f, -58f), new Vector2(360f, 74f), 20, TextAnchor.UpperLeft);
        var deckText = CreateText(hudObject.transform, "Deck Text", "Boost draw 0   discard 0", new Vector2(1f, 1f), new Vector2(-250f, -138f), new Vector2(320f, 36f), 15, TextAnchor.UpperLeft);
        var hintText = CreateText(hudObject.transform, "Hint Text", "Select operation and draw.", new Vector2(0f, 1f), new Vector2(300f, -180f), new Vector2(560f, 40f), 16, TextAnchor.UpperLeft);
        var inkSlider = CreateSlider(hudObject.transform, "Ink Slider", new Vector2(0f, 1f), new Vector2(245f, -118f), new Vector2(380f, 22f));
        var commandSlider = CreateSlider(hudObject.transform, "Command Slider", new Vector2(0f, 1f), new Vector2(245f, -150f), new Vector2(380f, 22f));

        var operationSlots = new InkfrontBattleHud.OperationSlot[5];
        for (int i = 0; i < operationSlots.Length; i++)
        {
            var root = CreateButton(hudObject.transform, "Operation Slot " + (i + 1), "", new Vector2(0.5f, 0f), new Vector2(-350f + i * 174f, 72f), new Vector2(160f, 100f));
            var title = CreateText(root.transform, "Title", "Operation", new Vector2(0.5f, 0.76f), Vector2.zero, new Vector2(140f, 24f), 14, TextAnchor.MiddleCenter);
            var detail = CreateText(root.transform, "Detail", "Cost / Power", new Vector2(0.5f, 0.36f), Vector2.zero, new Vector2(138f, 50f), 10, TextAnchor.MiddleCenter);
            var icon = CreateImage(root.transform, "Icon", new Vector2(0.16f, 0.72f), Vector2.zero, new Vector2(34f, 34f), new Vector2(34f, 34f), Color.white);
            operationSlots[i] = new InkfrontBattleHud.OperationSlot { Button = root, Frame = root.GetComponent<Image>(), Icon = icon, Title = title, Detail = detail };
        }

        var pokerSlots = new InkfrontBattleHud.PokerSlot[5];
        for (int i = 0; i < pokerSlots.Length; i++)
        {
            var root = CreateButton(hudObject.transform, "Poker Slot " + (i + 1), "", new Vector2(1f, 0f), new Vector2(-526f + i * 106f, 96f), new Vector2(96f, 142f));
            var title = CreateText(root.transform, "Title", "Poker", new Vector2(0.5f, 0.88f), Vector2.zero, new Vector2(82f, 20f), 11, TextAnchor.MiddleCenter);
            var detail = CreateText(root.transform, "Detail", "Value", new Vector2(0.5f, 0.18f), Vector2.zero, new Vector2(82f, 42f), 10, TextAnchor.MiddleCenter);
            pokerSlots[i] = new InkfrontBattleHud.PokerSlot { Button = root, CardImage = root.GetComponent<Image>(), Title = title, Detail = detail };
        }

        var sequenceButton = CreateButton(hudObject.transform, "Trigger Sequence Button", "TRIGGER SEQUENCE", new Vector2(1f, 0f), new Vector2(-256f, 184f), new Vector2(250f, 42f));
        var talentOne = CreateButton(hudObject.transform, "Talent One Button", "+COMMAND", new Vector2(0.5f, 0.52f), new Vector2(-170f, 0f), new Vector2(150f, 52f));
        var talentTwo = CreateButton(hudObject.transform, "Talent Two Button", "+INK", new Vector2(0.5f, 0.52f), Vector2.zero, new Vector2(150f, 52f));
        var talentThree = CreateButton(hudObject.transform, "Talent Three Button", "+POWER", new Vector2(0.5f, 0.52f), new Vector2(170f, 0f), new Vector2(150f, 52f));
        talentOne.gameObject.SetActive(false);
        talentTwo.gameObject.SetActive(false);
        talentThree.gameObject.SetActive(false);

        var serialized = new SerializedObject(hud);
        serialized.FindProperty("statusText").objectReferenceValue = statusText;
        serialized.FindProperty("waveText").objectReferenceValue = waveText;
        serialized.FindProperty("deckText").objectReferenceValue = deckText;
        serialized.FindProperty("hintText").objectReferenceValue = hintText;
        serialized.FindProperty("inkSlider").objectReferenceValue = inkSlider;
        serialized.FindProperty("commandSlider").objectReferenceValue = commandSlider;
        serialized.FindProperty("triggerSequenceButton").objectReferenceValue = sequenceButton;
        serialized.FindProperty("talentOneButton").objectReferenceValue = talentOne;
        serialized.FindProperty("talentTwoButton").objectReferenceValue = talentTwo;
        serialized.FindProperty("talentThreeButton").objectReferenceValue = talentThree;
        AssignOperationSlots(serialized.FindProperty("operationSlots"), operationSlots);
        AssignPokerSlots(serialized.FindProperty("pokerSlots"), pokerSlots);
        serialized.ApplyModifiedPropertiesWithoutUndo();

        var controllerSerialized = new SerializedObject(controller);
        controllerSerialized.FindProperty("hud").objectReferenceValue = hud;
        controllerSerialized.ApplyModifiedPropertiesWithoutUndo();

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
    }

    [MenuItem("Inkfront/Create Fantasy Battle HUD In Current Scene")]
    public static void CreateFantasyBattleHud()
    {
        ConfigureNineSlice(FantasyPanel, new Vector4(18f, 18f, 18f, 18f));
        ConfigureNineSlice(FantasyPanelSolid, new Vector4(18f, 18f, 18f, 18f));

        var canvas = Object.FindObjectOfType<Canvas>();
        if (canvas == null)
        {
            canvas = CreateCanvas("Battle HUD Canvas");
        }

        CreateEventSystem();
        var existingHud = Object.FindObjectOfType<InkfrontBattleHud>();
        if (existingHud != null)
        {
            Object.DestroyImmediate(existingHud.gameObject);
        }

        var controller = Object.FindObjectOfType<InkfrontPrototype>();
        if (controller == null)
        {
            controller = new GameObject("Inkfront Prototype").AddComponent<InkfrontPrototype>();
        }

        var hudRoot = CreateFullscreenRect("Battle HUD", canvas.transform);
        var hud = hudRoot.gameObject.AddComponent<InkfrontBattleHud>();

        var statusPanel = CreateSlicedPanel(hudRoot, "Status Panel", new Vector2(0f, 1f), new Vector2(264f, -92f), new Vector2(480f, 164f), FantasyPanel, new Color(0.07f, 0.08f, 0.12f, 0.96f));
        var statusText = CreateText(statusPanel, "Status Text", "Ink 0/0   Command 0/0", new Vector2(0.5f, 0.72f), Vector2.zero, new Vector2(410f, 46f), 20, TextAnchor.MiddleLeft);
        var inkSlider = CreateSlider(statusPanel, "Ink Slider", new Vector2(0.5f, 0.36f), new Vector2(0f, 0f), new Vector2(390f, 22f));
        var commandSlider = CreateSlider(statusPanel, "Command Slider", new Vector2(0.5f, 0.18f), new Vector2(0f, 0f), new Vector2(390f, 22f));

        var wavePanel = CreateSlicedPanel(hudRoot, "Wave Panel", new Vector2(1f, 1f), new Vector2(-246f, -92f), new Vector2(440f, 164f), FantasyPanel, new Color(0.10f, 0.06f, 0.08f, 0.96f));
        var waveText = CreateText(wavePanel, "Wave Text", "Wave 1", new Vector2(0.5f, 0.66f), Vector2.zero, new Vector2(370f, 72f), 20, TextAnchor.MiddleLeft);
        var deckText = CreateText(wavePanel, "Deck Text", "Boost draw 0   discard 0", new Vector2(0.5f, 0.24f), Vector2.zero, new Vector2(370f, 30f), 15, TextAnchor.MiddleLeft);

        var hintPanel = CreateSlicedPanel(hudRoot, "Hint Panel", new Vector2(0.5f, 1f), new Vector2(0f, -42f), new Vector2(560f, 64f), FantasyPanel, new Color(0.04f, 0.06f, 0.09f, 0.88f));
        var hintText = CreateText(hintPanel, "Hint Text", "Select operation and draw.", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(500f, 38f), 16, TextAnchor.MiddleCenter);

        var operationPanel = CreateSlicedPanel(hudRoot, "Operation Panel", new Vector2(0.5f, 0f), new Vector2(-130f, 86f), new Vector2(1060f, 158f), FantasyPanel, new Color(0.05f, 0.06f, 0.10f, 0.94f));
        var operationSlots = new InkfrontBattleHud.OperationSlot[5];
        for (int i = 0; i < operationSlots.Length; i++)
        {
            var slot = CreateSlicedButton(operationPanel, "Operation Slot " + (i + 1), new Vector2(0f, 0.5f), new Vector2(98f + i * 170f, 0f), new Vector2(152f, 112f), FantasyPanelSolid, new Color(0.12f, 0.14f, 0.20f, 0.96f));
            var icon = CreateImage(slot.transform, "Icon", new Vector2(0.18f, 0.72f), Vector2.zero, new Vector2(34f, 34f), new Vector2(34f, 34f), Color.white);
            var title = CreateText(slot.transform, "Title", "Operation", new Vector2(0.58f, 0.76f), Vector2.zero, new Vector2(92f, 24f), 13, TextAnchor.MiddleCenter);
            var detail = CreateText(slot.transform, "Detail", "Cost / Power", new Vector2(0.5f, 0.33f), Vector2.zero, new Vector2(126f, 48f), 10, TextAnchor.MiddleCenter);
            operationSlots[i] = new InkfrontBattleHud.OperationSlot
            {
                Button = slot,
                Frame = slot.GetComponent<Image>(),
                Icon = icon,
                Title = title,
                Detail = detail,
                SelectedTint = new Color(1f, 0.96f, 0.72f, 1f),
                NormalTint = new Color(0.75f, 0.78f, 0.88f, 0.92f)
            };
        }

        var pokerPanel = CreateSlicedPanel(hudRoot, "Poker Panel", new Vector2(1f, 0f), new Vector2(-332f, 132f), new Vector2(612f, 246f), FantasyPanel, new Color(0.08f, 0.055f, 0.075f, 0.96f));
        CreateText(pokerPanel, "Poker Header", "POKER BOOST", new Vector2(0.5f, 0.88f), Vector2.zero, new Vector2(330f, 28f), 17, TextAnchor.MiddleCenter);
        var pokerSlots = new InkfrontBattleHud.PokerSlot[5];
        for (int i = 0; i < pokerSlots.Length; i++)
        {
            var slot = CreateSlicedButton(pokerPanel, "Poker Slot " + (i + 1), new Vector2(0f, 0.48f), new Vector2(82f + i * 122f, -18f), new Vector2(104f, 154f), FantasyPanelSolid, new Color(0.12f, 0.10f, 0.13f, 0.96f));
            var cardArt = CreateImage(slot.transform, "Card Art", new Vector2(0.5f, 0.58f), Vector2.zero, new Vector2(78f, 108f), new Vector2(78f, 108f), Color.white);
            var title = CreateText(slot.transform, "Title", "Poker", new Vector2(0.5f, 0.94f), Vector2.zero, new Vector2(86f, 20f), 11, TextAnchor.MiddleCenter);
            var detail = CreateText(slot.transform, "Detail", "Value", new Vector2(0.5f, 0.12f), Vector2.zero, new Vector2(86f, 36f), 10, TextAnchor.MiddleCenter);
            pokerSlots[i] = new InkfrontBattleHud.PokerSlot
            {
                Button = slot,
                CardImage = cardArt,
                Title = title,
                Detail = detail,
                SelectedTint = Color.white,
                NormalTint = new Color(0.68f, 0.68f, 0.68f, 0.94f)
            };
        }

        var sequenceButton = CreateSlicedButton(pokerPanel, "Trigger Sequence Button", new Vector2(0.5f, 0.08f), Vector2.zero, new Vector2(220f, 36f), FantasyPanelSolid, new Color(0.16f, 0.12f, 0.20f, 0.96f));
        CreateText(sequenceButton.transform, "Label", "TRIGGER SEQUENCE", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(190f, 24f), 13, TextAnchor.MiddleCenter);

        var talentOne = CreateSlicedButton(hudRoot, "Talent One Button", new Vector2(0.5f, 0.52f), new Vector2(-180f, 0f), new Vector2(158f, 56f), FantasyPanelSolid, new Color(0.12f, 0.18f, 0.24f, 0.98f));
        var talentTwo = CreateSlicedButton(hudRoot, "Talent Two Button", new Vector2(0.5f, 0.52f), Vector2.zero, new Vector2(158f, 56f), FantasyPanelSolid, new Color(0.12f, 0.18f, 0.24f, 0.98f));
        var talentThree = CreateSlicedButton(hudRoot, "Talent Three Button", new Vector2(0.5f, 0.52f), new Vector2(180f, 0f), new Vector2(158f, 56f), FantasyPanelSolid, new Color(0.12f, 0.18f, 0.24f, 0.98f));
        CreateText(talentOne.transform, "Label", "+COMMAND", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(128f, 26f), 13, TextAnchor.MiddleCenter);
        CreateText(talentTwo.transform, "Label", "+INK", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(128f, 26f), 13, TextAnchor.MiddleCenter);
        CreateText(talentThree.transform, "Label", "+POWER", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(128f, 26f), 13, TextAnchor.MiddleCenter);
        talentOne.gameObject.SetActive(false);
        talentTwo.gameObject.SetActive(false);
        talentThree.gameObject.SetActive(false);

        var serialized = new SerializedObject(hud);
        serialized.FindProperty("statusText").objectReferenceValue = statusText;
        serialized.FindProperty("waveText").objectReferenceValue = waveText;
        serialized.FindProperty("deckText").objectReferenceValue = deckText;
        serialized.FindProperty("hintText").objectReferenceValue = hintText;
        serialized.FindProperty("inkSlider").objectReferenceValue = inkSlider;
        serialized.FindProperty("commandSlider").objectReferenceValue = commandSlider;
        serialized.FindProperty("triggerSequenceButton").objectReferenceValue = sequenceButton;
        serialized.FindProperty("talentOneButton").objectReferenceValue = talentOne;
        serialized.FindProperty("talentTwoButton").objectReferenceValue = talentTwo;
        serialized.FindProperty("talentThreeButton").objectReferenceValue = talentThree;
        AssignOperationSlots(serialized.FindProperty("operationSlots"), operationSlots);
        AssignPokerSlots(serialized.FindProperty("pokerSlots"), pokerSlots);
        serialized.ApplyModifiedPropertiesWithoutUndo();

        var controllerSerialized = new SerializedObject(controller);
        controllerSerialized.FindProperty("hud").objectReferenceValue = hud;
        controllerSerialized.ApplyModifiedPropertiesWithoutUndo();

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        Debug.Log("Fantasy battle HUD created with sliced kenney_fantasy-ui-borders panels.");
    }

    [MenuItem("Inkfront/Fix Battle HUD Layout In Current Scene")]
    public static void FixBattleHudLayout()
    {
        var hud = Object.FindObjectOfType<InkfrontBattleHud>();
        if (hud == null)
        {
            Debug.LogWarning("No InkfrontBattleHud found in the current scene.");
            return;
        }

        var rect = hud.GetComponent<RectTransform>();
        if (rect == null)
        {
            rect = hud.gameObject.AddComponent<RectTransform>();
        }

        StretchRect(rect);
        RepositionExistingHudChildren(rect);
        EditorUtility.SetDirty(hud.gameObject);
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        Debug.Log("Battle HUD root stretched to full screen and known children were repositioned.");
    }

    static Canvas CreateCanvas(string name)
    {
        var canvas = new GameObject(name, typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster)).GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvas.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1600f, 900f);
        return canvas;
    }

    static RectTransform CreateFullscreenRect(string name, Transform parent)
    {
        var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        StretchRect(rect);
        return rect;
    }

    static void StretchRect(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        rect.anchoredPosition = Vector2.zero;
        rect.localScale = Vector3.one;
    }

    static void RepositionExistingHudChildren(RectTransform hudRoot)
    {
        SetChildRect(hudRoot, "Status Text", new Vector2(0f, 1f), new Vector2(260f, -56f), new Vector2(420f, 58f));
        SetChildRect(hudRoot, "Ink Slider", new Vector2(0f, 1f), new Vector2(245f, -118f), new Vector2(380f, 22f));
        SetChildRect(hudRoot, "Command Slider", new Vector2(0f, 1f), new Vector2(245f, -150f), new Vector2(380f, 22f));
        SetChildRect(hudRoot, "Hint Text", new Vector2(0f, 1f), new Vector2(300f, -180f), new Vector2(560f, 40f));
        SetChildRect(hudRoot, "Wave Text", new Vector2(1f, 1f), new Vector2(-230f, -58f), new Vector2(360f, 74f));
        SetChildRect(hudRoot, "Deck Text", new Vector2(1f, 1f), new Vector2(-250f, -138f), new Vector2(320f, 36f));

        for (int i = 0; i < 5; i++)
        {
            SetChildRect(hudRoot, "Operation Slot " + (i + 1), new Vector2(0.5f, 0f), new Vector2(-350f + i * 174f, 72f), new Vector2(160f, 100f));
        }

        for (int i = 0; i < 5; i++)
        {
            SetChildRect(hudRoot, "Poker Slot " + (i + 1), new Vector2(1f, 0f), new Vector2(-526f + i * 106f, 96f), new Vector2(96f, 142f));
        }
    }

    static void SetChildRect(RectTransform parent, string childName, Vector2 anchor, Vector2 position, Vector2 size)
    {
        var child = parent.Find(childName) as RectTransform;
        if (child == null)
        {
            return;
        }

        child.anchorMin = anchor;
        child.anchorMax = anchor;
        child.pivot = new Vector2(0.5f, 0.5f);
        child.anchoredPosition = position;
        child.sizeDelta = size;
        child.localScale = Vector3.one;
        EditorUtility.SetDirty(child.gameObject);
    }

    static void CreateEventSystem()
    {
        if (Object.FindObjectOfType<EventSystem>() == null)
        {
            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
        }
    }

    static RectTransform CreateSlicedPanel(Transform parent, string name, Vector2 anchor, Vector2 offset, Vector2 size, string spritePath, Color color)
    {
        var image = CreateImage(parent, name, anchor, offset, size, size, color);
        image.sprite = LoadSprite(spritePath);
        image.type = Image.Type.Sliced;
        image.raycastTarget = false;
        return image.rectTransform;
    }

    static Button CreateSlicedButton(Transform parent, string name, Vector2 anchor, Vector2 offset, Vector2 size, string spritePath, Color color)
    {
        var image = CreateImage(parent, name, anchor, offset, size, size, color);
        image.sprite = LoadSprite(spritePath);
        image.type = Image.Type.Sliced;
        image.raycastTarget = true;
        return image.gameObject.AddComponent<Button>();
    }

    static Sprite LoadSprite(string path)
    {
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    static void ConfigureNineSlice(string path, Vector4 border)
    {
        var importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer == null)
        {
            Debug.LogWarning("Could not configure sprite slicing: " + path);
            return;
        }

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

        if (importer.spriteBorder != border)
        {
            importer.spriteBorder = border;
            dirty = true;
        }

        if (dirty)
        {
            importer.alphaIsTransparency = true;
            importer.SaveAndReimport();
        }
    }

    static void ConfigureCursorTexture(string path)
    {
        var importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer == null)
        {
            Debug.LogWarning("Could not configure cursor texture: " + path);
            return;
        }

        importer.textureType = TextureImporterType.Cursor;
        importer.isReadable = true;
        importer.alphaIsTransparency = true;
        importer.mipmapEnabled = false;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        var settings = importer.GetDefaultPlatformTextureSettings();
        settings.format = TextureImporterFormat.RGBA32;
        importer.SetPlatformTextureSettings(settings);
        importer.SaveAndReimport();
        Debug.Log("Cursor texture import settings fixed: " + path);
    }

    static Button CreateButton(Transform parent, string name, string label, Vector2 anchor, Vector2 offset, Vector2 size)
    {
        var image = CreateImage(parent, name, anchor, offset, size, size, new Color(0.08f, 0.12f, 0.18f, 0.92f));
        image.raycastTarget = true;
        var button = image.gameObject.AddComponent<Button>();
        if (!string.IsNullOrEmpty(label))
        {
            CreateText(image.transform, "Label", label, new Vector2(0.5f, 0.5f), Vector2.zero, size - new Vector2(16f, 16f), 22, TextAnchor.MiddleCenter);
        }

        return button;
    }

    static Image CreateImage(Transform parent, string name, Vector2 anchor, Vector2 offset, Vector2 size, Vector2 sizeDelta, Color color)
    {
        var image = new GameObject(name, typeof(Image)).GetComponent<Image>();
        image.transform.SetParent(parent, false);
        image.color = color;
        image.rectTransform.anchorMin = anchor;
        image.rectTransform.anchorMax = anchor;
        image.rectTransform.pivot = new Vector2(0.5f, 0.5f);
        image.rectTransform.anchoredPosition = offset;
        image.rectTransform.sizeDelta = sizeDelta == Vector2.zero ? size : sizeDelta;
        return image;
    }

    static Image CreateStretchImage(Transform parent, string name, Color color)
    {
        var image = new GameObject(name, typeof(Image)).GetComponent<Image>();
        image.transform.SetParent(parent, false);
        image.color = color;
        image.rectTransform.anchorMin = Vector2.zero;
        image.rectTransform.anchorMax = Vector2.one;
        image.rectTransform.pivot = new Vector2(0.5f, 0.5f);
        image.rectTransform.offsetMin = Vector2.zero;
        image.rectTransform.offsetMax = Vector2.zero;
        return image;
    }

    static Text CreateText(Transform parent, string name, string text, Vector2 anchor, Vector2 offset, Vector2 size, int fontSize, TextAnchor alignment)
    {
        var label = new GameObject(name, typeof(Text)).GetComponent<Text>();
        label.transform.SetParent(parent, false);
        label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        label.text = text;
        label.fontSize = fontSize;
        label.alignment = alignment;
        label.color = Color.white;
        label.horizontalOverflow = HorizontalWrapMode.Wrap;
        label.verticalOverflow = VerticalWrapMode.Overflow;
        label.rectTransform.anchorMin = anchor;
        label.rectTransform.anchorMax = anchor;
        label.rectTransform.pivot = new Vector2(0.5f, 0.5f);
        label.rectTransform.anchoredPosition = offset;
        label.rectTransform.sizeDelta = size;
        return label;
    }

    static Slider CreateSlider(Transform parent, string name, Vector2 anchor, Vector2 offset, Vector2 size)
    {
        var root = CreateImage(parent, name, anchor, offset, size, size, new Color(0.05f, 0.06f, 0.07f, 0.95f)).rectTransform;
        var slider = root.gameObject.AddComponent<Slider>();
        slider.interactable = false;
        var fillArea = new GameObject("Fill Area", typeof(RectTransform)).GetComponent<RectTransform>();
        fillArea.SetParent(root, false);
        fillArea.anchorMin = Vector2.zero;
        fillArea.anchorMax = Vector2.one;
        fillArea.offsetMin = new Vector2(3f, 3f);
        fillArea.offsetMax = new Vector2(-3f, -3f);
        var fill = new GameObject("Fill", typeof(Image)).GetComponent<Image>();
        fill.transform.SetParent(fillArea, false);
        fill.color = new Color(0.25f, 0.85f, 1f);
        fill.rectTransform.anchorMin = Vector2.zero;
        fill.rectTransform.anchorMax = Vector2.one;
        fill.rectTransform.offsetMin = Vector2.zero;
        fill.rectTransform.offsetMax = Vector2.zero;
        slider.fillRect = fill.rectTransform;
        slider.targetGraphic = fill;
        return slider;
    }

    static void AssignOperationSlots(SerializedProperty property, InkfrontBattleHud.OperationSlot[] slots)
    {
        property.arraySize = slots.Length;
        for (int i = 0; i < slots.Length; i++)
        {
            var item = property.GetArrayElementAtIndex(i);
            item.FindPropertyRelative("Button").objectReferenceValue = slots[i].Button;
            item.FindPropertyRelative("Frame").objectReferenceValue = slots[i].Frame;
            item.FindPropertyRelative("Icon").objectReferenceValue = slots[i].Icon;
            item.FindPropertyRelative("Title").objectReferenceValue = slots[i].Title;
            item.FindPropertyRelative("Detail").objectReferenceValue = slots[i].Detail;
        }
    }

    static void AssignPokerSlots(SerializedProperty property, InkfrontBattleHud.PokerSlot[] slots)
    {
        property.arraySize = slots.Length;
        for (int i = 0; i < slots.Length; i++)
        {
            var item = property.GetArrayElementAtIndex(i);
            item.FindPropertyRelative("Button").objectReferenceValue = slots[i].Button;
            item.FindPropertyRelative("CardImage").objectReferenceValue = slots[i].CardImage;
            item.FindPropertyRelative("Title").objectReferenceValue = slots[i].Title;
            item.FindPropertyRelative("Detail").objectReferenceValue = slots[i].Detail;
        }
    }
}
#endif
