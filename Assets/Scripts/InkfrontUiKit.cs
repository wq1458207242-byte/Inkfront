using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

#if UNITY_EDITOR
using UnityEditor;
#endif

public static class InkfrontUiKit
{
    public const string SpaceButton = "Assets/UI/kenney_ui-pack-space-expansion/PNG/Blue/Default/button_square_header_large_rectangle.png";
    public const string SpaceButtonGreen = "Assets/UI/kenney_ui-pack-space-expansion/PNG/Green/Default/button_square_header_large_rectangle.png";
    public const string SpaceButtonRed = "Assets/UI/kenney_ui-pack-space-expansion/PNG/Red/Default/button_square_header_large_rectangle.png";
    public const string SpaceBarBlue = "Assets/UI/kenney_ui-pack-space-expansion/PNG/Blue/Default/bar_square_gloss_large.png";
    public const string SpaceBarGreen = "Assets/UI/kenney_ui-pack-space-expansion/PNG/Green/Default/bar_square_gloss_large.png";
    public const string SpaceCrosshair = "Assets/UI/kenney_ui-pack-space-expansion/PNG/Blue/Default/crosshair_color_a.png";
    public const string CombatCrosshair = "Assets/UI/kenney_crosshair-pack/PNG/White/crosshair040.png";

    public const string BoardCards = "Assets/UI/kenney_board-game-icons/PNG/Default (64px)/cards_fan.png";
    public const string BoardTarget = "Assets/UI/kenney_board-game-icons/PNG/Default (64px)/card_target.png";
    public const string BoardCharacter = "Assets/UI/kenney_board-game-icons/PNG/Default (64px)/character.png";
    public const string BoardStack = "Assets/UI/kenney_board-game-icons/PNG/Default (64px)/cards_stack.png";
    public const string BoardCrown = "Assets/UI/kenney_board-game-icons/PNG/Default (64px)/crown_a.png";
    public const string BoardRules = "Assets/UI/kenney_board-game-icons/PNG/Default (64px)/book_open.png";

    public const string FantasyPanel = "Assets/UI/kenney_fantasy-ui-borders/PNG/Default/Panel/panel-014.png";
    public const string FantasyBorder = "Assets/UI/kenney_fantasy-ui-borders/PNG/Default/Border/panel-border-012.png";
    public const string RankBadge = "Assets/UI/kenney_ranks-pack/PNG/Default size/Bronze/rank010.png";
    public const string CursorBrush = "Assets/UI/kenney_cursor-pack/PNG/Basic/Default/drawing_brush.png";

    public const string DesertFrameBlue = "Assets/Desert Shooter Bundle/PNG/Interface/Tiles/Frames/Blue Inside White Frame/SPR_Blue_Inside_White_Frame_5.png";
    public const string DesertFrameRed = "Assets/Desert Shooter Bundle/PNG/Interface/Tiles/Frames/Red Inside White Frame/SPR_Red_Inside_White_Frame_5.png";
    public const string DesertFrameYellow = "Assets/Desert Shooter Bundle/PNG/Interface/Tiles/Frames/Yellow Inside Purple Frame/SPR_Yellow_Inside_Purple_Frame_5.png";
    public const string DesertFrameBluePrefix = "Assets/Desert Shooter Bundle/PNG/Interface/Tiles/Frames/Blue Inside White Frame/SPR_Blue_Inside_White_Frame_";
    public const string DesertFrameRedPrefix = "Assets/Desert Shooter Bundle/PNG/Interface/Tiles/Frames/Red Inside White Frame/SPR_Red_Inside_White_Frame_";
    public const string DesertFrameYellowPrefix = "Assets/Desert Shooter Bundle/PNG/Interface/Tiles/Frames/Yellow Inside Purple Frame/SPR_Yellow_Inside_Purple_Frame_";
    public const string DesertButtonBlue = "Assets/Desert Shooter Bundle/PNG/Interface/Tiles/Buttons/Blue Inside White Frame/SPR_Blue_Inside_White_Frame_5.png";
    public const string DesertButtonRed = "Assets/Desert Shooter Bundle/PNG/Interface/Tiles/Buttons/Red Inside White Frame/SPR_Red_Inside_White_Frame_5.png";
    public const string DesertButtonHollow = "Assets/Desert Shooter Bundle/PNG/Interface/Tiles/Buttons/Hollow Inside White Frame/SPR_Hollow_Inside_White_Frame_5.png";
    public const string DesertButtonBluePrefix = "Assets/Desert Shooter Bundle/PNG/Interface/Tiles/Buttons/Blue Inside White Frame/SPR_Blue_Inside_White_Frame_";
    public const string DesertButtonRedPrefix = "Assets/Desert Shooter Bundle/PNG/Interface/Tiles/Buttons/Red Inside White Frame/SPR_Red_Inside_White_Frame_";
    public const string DesertButtonHollowPrefix = "Assets/Desert Shooter Bundle/PNG/Interface/Tiles/Buttons/Hollow Inside White Frame/SPR_Hollow_Inside_White_Frame_";
    public const string DesertIconRun = "Assets/Desert Shooter Bundle/PNG/Interface/Tiles/Icons/SPR_Icons_1.png";
    public const string DesertIconTarget = "Assets/Desert Shooter Bundle/PNG/Interface/Tiles/Icons/SPR_Icons_2.png";
    public const string DesertIconShield = "Assets/Desert Shooter Bundle/PNG/Interface/Tiles/Icons/SPR_Icons_5.png";
    public const string DesertIconSkull = "Assets/Desert Shooter Bundle/PNG/Interface/Tiles/Icons/SPR_Icons_8.png";

    static readonly Dictionary<string, Sprite> SpriteCache = new Dictionary<string, Sprite>();
    static readonly Dictionary<string, Texture2D> TextureCache = new Dictionary<string, Texture2D>();

    public static Sprite LoadSprite(string assetPath)
    {
        if (string.IsNullOrEmpty(assetPath))
        {
            return null;
        }

        Sprite cached;
        if (SpriteCache.TryGetValue(assetPath, out cached))
        {
            return cached;
        }

        Sprite sprite = null;
#if UNITY_EDITOR
        sprite = AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
        if (sprite == null)
        {
            var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(assetPath);
            if (texture != null)
            {
                sprite = Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), new Vector2(0.5f, 0.5f), 100f);
            }
        }
#endif
        SpriteCache[assetPath] = sprite;
        return sprite;
    }

    public static Texture2D LoadTexture(string assetPath)
    {
        if (string.IsNullOrEmpty(assetPath))
        {
            return null;
        }

        Texture2D cached;
        if (TextureCache.TryGetValue(assetPath, out cached))
        {
            return cached;
        }

        Texture2D texture = null;
#if UNITY_EDITOR
        texture = AssetDatabase.LoadAssetAtPath<Texture2D>(assetPath);
#endif
        TextureCache[assetPath] = texture;
        return texture;
    }

    public static void ApplySprite(Image image, string assetPath, Color fallbackColor)
    {
        image.sprite = LoadSprite(assetPath);
        image.type = image.sprite == null ? Image.Type.Simple : Image.Type.Sliced;
        image.color = image.sprite == null ? fallbackColor : Color.white;
    }

    public static RectTransform CreatePanel(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 size, Color color, string spritePath = null)
    {
        var panel = new GameObject(name, typeof(Image)).GetComponent<RectTransform>();
        panel.SetParent(parent, false);
        panel.anchorMin = anchorMin;
        panel.anchorMax = anchorMax;
        panel.pivot = pivot;
        panel.sizeDelta = size;
        var image = panel.GetComponent<Image>();
        image.color = color;
        image.raycastTarget = false;
        if (!string.IsNullOrEmpty(spritePath))
        {
            ApplySprite(image, spritePath, color);
        }

        return panel;
    }

    public static Text CreateText(string name, Transform parent, Font font, Vector2 anchoredPosition, TextAnchor align, int fontSize, Color color)
    {
        var text = new GameObject(name, typeof(Text)).GetComponent<Text>();
        text.transform.SetParent(parent, false);
        text.font = font;
        text.fontSize = fontSize;
        text.alignment = align;
        text.color = color;
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        text.rectTransform.anchorMin = new Vector2(0f, 1f);
        text.rectTransform.anchorMax = new Vector2(0f, 1f);
        text.rectTransform.pivot = new Vector2(0f, 1f);
        text.rectTransform.anchoredPosition = anchoredPosition;
        return text;
    }

    public static Image CreateIcon(string name, Transform parent, string spritePath, Vector2 anchoredPosition, Vector2 size, Color tint)
    {
        var icon = new GameObject(name, typeof(Image)).GetComponent<Image>();
        icon.transform.SetParent(parent, false);
        icon.sprite = LoadSprite(spritePath);
        icon.color = tint;
        icon.preserveAspect = true;
        icon.raycastTarget = false;
        icon.rectTransform.anchorMin = new Vector2(0f, 1f);
        icon.rectTransform.anchorMax = new Vector2(0f, 1f);
        icon.rectTransform.pivot = new Vector2(0f, 1f);
        icon.rectTransform.anchoredPosition = anchoredPosition;
        icon.rectTransform.sizeDelta = size;
        return icon;
    }

    public static Button CreateImageButton(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 size, string spritePath, Color color)
    {
        var root = CreatePanel(name, parent, anchorMin, anchorMax, pivot, size, color, spritePath);
        var image = root.GetComponent<Image>();
        image.raycastTarget = true;
        return root.gameObject.AddComponent<Button>();
    }

    public static Slider CreateProgress(string name, Transform parent, Vector2 anchoredPosition, Vector2 size, Color fillColor, string backgroundSprite)
    {
        var root = CreatePanel(name, parent, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), size, new Color(0.04f, 0.05f, 0.06f, 0.92f), backgroundSprite);
        root.anchoredPosition = anchoredPosition;
        var slider = root.gameObject.AddComponent<Slider>();
        slider.interactable = false;

        var fillArea = new GameObject("Fill Area", typeof(RectTransform)).GetComponent<RectTransform>();
        fillArea.SetParent(root, false);
        fillArea.anchorMin = Vector2.zero;
        fillArea.anchorMax = Vector2.one;
        fillArea.offsetMin = new Vector2(5f, 5f);
        fillArea.offsetMax = new Vector2(-5f, -5f);

        var fill = new GameObject("Fill", typeof(Image)).GetComponent<Image>();
        fill.transform.SetParent(fillArea, false);
        fill.color = fillColor;
        fill.rectTransform.anchorMin = Vector2.zero;
        fill.rectTransform.anchorMax = Vector2.one;
        fill.rectTransform.offsetMin = Vector2.zero;
        fill.rectTransform.offsetMax = Vector2.zero;
        slider.fillRect = fill.rectTransform;
        slider.targetGraphic = fill;
        return slider;
    }

    public static void SetBrushCursor()
    {
        var texture = LoadTexture(CursorBrush);
        if (texture != null)
        {
            Cursor.SetCursor(texture, new Vector2(6f, 24f), CursorMode.Auto);
        }
    }

    public static void ResetCursor()
    {
        Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
    }
}
