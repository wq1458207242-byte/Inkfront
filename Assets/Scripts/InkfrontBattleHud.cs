using UnityEngine;
using UnityEngine.UI;

public class InkfrontBattleHud : MonoBehaviour
{
    [System.Serializable]
    public sealed class OperationSlot
    {
        public Button Button;
        public Image Frame;
        public Image Icon;
        public Text Title;
        public Text Detail;
        public Color SelectedTint = Color.white;
        public Color NormalTint = new Color(0.55f, 0.55f, 0.55f, 0.9f);
    }

    [System.Serializable]
    public sealed class PokerSlot
    {
        public Button Button;
        public Image CardImage;
        public Text Title;
        public Text Detail;
        public Color SelectedTint = Color.white;
        public Color NormalTint = new Color(0.68f, 0.68f, 0.68f, 0.92f);
    }

    [Header("Status")]
    [SerializeField] Text statusText;
    [SerializeField] Text waveText;
    [SerializeField] Text deckText;
    [SerializeField] Text hintText;
    [SerializeField] Slider inkSlider;
    [SerializeField] Slider commandSlider;

    [Header("Cards")]
    [SerializeField] OperationSlot[] operationSlots;
    [SerializeField] PokerSlot[] pokerSlots;

    [Header("Sequence And Talents")]
    [SerializeField] Button triggerSequenceButton;
    [SerializeField] Button talentOneButton;
    [SerializeField] Button talentTwoButton;
    [SerializeField] Button talentThreeButton;

    [Header("Poker Deck Browser")]
    [SerializeField] Button pokerDeckButton;
    [SerializeField] Text pokerDeckCountText;
    [SerializeField] RectTransform pokerDeckPanel;

    [Header("Active Sequence")]
    [SerializeField] RectTransform activeSequencePanel;
    [SerializeField] Text activeSequenceText;
    [SerializeField] Slider activeSequenceSlider;
    [SerializeField] Image[] activeSequenceCards;

    [Header("Optional Navigation")]
    [SerializeField] Button restartButton;
    [SerializeField] Button backToMenuButton;
    [SerializeField] string menuSceneName = "MainMenu";

    InkfrontPrototype controller;
    Image[] pokerDeckImages;
    bool pokerDeckOpen;

    public void Bind(InkfrontPrototype source)
    {
        controller = source;
        EnsureRuntimeLayout();
        WireButtons();
        Refresh();
    }

    void Awake()
    {
        EnsureRuntimeLayout();
        WireButtons();
    }

    void WireButtons()
    {
        if (controller != null)
        {
            for (int i = 0; i < operationSlots.Length; i++)
            {
                var index = i;
                if (operationSlots[i] != null && operationSlots[i].Button != null)
                {
                    operationSlots[i].Button.onClick.RemoveAllListeners();
                    operationSlots[i].Button.onClick.AddListener(() => controller.SelectOperation(index));
                }
            }

            for (int i = 0; i < pokerSlots.Length; i++)
            {
                var index = i;
                if (pokerSlots[i] != null && pokerSlots[i].Button != null)
                {
                    pokerSlots[i].Button.onClick.RemoveAllListeners();
                    pokerSlots[i].Button.onClick.AddListener(() => controller.TogglePoker(index));
                }
            }
        }

        if (restartButton != null)
        {
            restartButton.onClick.RemoveAllListeners();
            restartButton.onClick.AddListener(() => controller?.ResetRun());
        }

        if (triggerSequenceButton != null)
        {
            triggerSequenceButton.onClick.RemoveAllListeners();
            triggerSequenceButton.onClick.AddListener(() => controller?.TriggerHandPattern());
        }

        if (pokerDeckButton != null)
        {
            pokerDeckButton.onClick.RemoveAllListeners();
            pokerDeckButton.onClick.AddListener(TogglePokerDeckPanel);
        }

        WireTalentButton(talentOneButton, 0);
        WireTalentButton(talentTwoButton, 1);
        WireTalentButton(talentThreeButton, 2);

        if (backToMenuButton != null)
        {
            backToMenuButton.onClick.RemoveAllListeners();
            backToMenuButton.onClick.AddListener(() => UnityEngine.SceneManagement.SceneManager.LoadScene(menuSceneName));
        }
    }

    void EnsureRuntimeLayout()
    {
        if (operationSlots == null)
        {
            operationSlots = new OperationSlot[0];
        }

        if (pokerSlots == null || pokerSlots.Length < 5)
        {
            var upgraded = new PokerSlot[5];
            var oldLength = pokerSlots == null ? 0 : pokerSlots.Length;
            for (int i = 0; i < oldLength; i++)
            {
                upgraded[i] = pokerSlots[i];
            }

            for (int i = oldLength; i < upgraded.Length; i++)
            {
                upgraded[i] = CreateRuntimePokerSlot(i);
            }

            pokerSlots = upgraded;
        }

        for (int i = 0; i < pokerSlots.Length; i++)
        {
            if (pokerSlots[i] == null)
            {
                pokerSlots[i] = CreateRuntimePokerSlot(i);
            }
        }

        for (int i = 0; i < pokerSlots.Length; i++)
        {
            if (pokerSlots[i] != null && pokerSlots[i].Button != null)
            {
                var rect = pokerSlots[i].Button.GetComponent<RectTransform>();
                rect.anchorMin = new Vector2(1f, 0f);
                rect.anchorMax = new Vector2(1f, 0f);
                rect.pivot = new Vector2(0.5f, 0.5f);
                rect.anchoredPosition = new Vector2(-526f + i * 106f, 96f);
                rect.sizeDelta = new Vector2(96f, 142f);
            }
        }

        if (triggerSequenceButton == null)
        {
            triggerSequenceButton = CreateRuntimeButton("Trigger Sequence Button", "SEQUENCE", new Vector2(1f, 0f), new Vector2(-260f, 184f), new Vector2(220f, 42f));
        }

        if (pokerDeckButton == null)
        {
            pokerDeckButton = CreateRuntimeButton("Poker Deck Button", "", new Vector2(1f, 0f), new Vector2(-638f, 96f), new Vector2(70f, 98f));
            var image = pokerDeckButton.GetComponent<Image>();
            image.sprite = InkfrontUiKit.LoadSprite("Assets/2D/kenney_playing-cards-pack/PNG/Cards (medium)/card_back.png");
            image.preserveAspect = true;
            image.color = Color.white;
        }

        if (pokerDeckCountText == null)
        {
            pokerDeckCountText = CreateRuntimeText("Poker Deck Count", transform, new Vector2(1f, 0f), new Vector2(-638f, 24f), new Vector2(120f, 26f), 15, TextAnchor.MiddleCenter);
        }

        if (pokerDeckPanel == null)
        {
            pokerDeckPanel = CreateRuntimeDeckPanel();
            pokerDeckPanel.gameObject.SetActive(false);
        }

        if (activeSequencePanel == null)
        {
            activeSequencePanel = CreateRuntimeActiveSequencePanel();
            activeSequencePanel.gameObject.SetActive(false);
        }

        if (talentOneButton == null)
        {
            talentOneButton = CreateRuntimeButton("Talent One Button", "+COMMAND", new Vector2(0.5f, 0.52f), new Vector2(-180f, 0f), new Vector2(158f, 56f));
            talentOneButton.gameObject.SetActive(false);
        }

        if (talentTwoButton == null)
        {
            talentTwoButton = CreateRuntimeButton("Talent Two Button", "+INK", new Vector2(0.5f, 0.52f), Vector2.zero, new Vector2(158f, 56f));
            talentTwoButton.gameObject.SetActive(false);
        }

        if (talentThreeButton == null)
        {
            talentThreeButton = CreateRuntimeButton("Talent Three Button", "+POWER", new Vector2(0.5f, 0.52f), new Vector2(180f, 0f), new Vector2(158f, 56f));
            talentThreeButton.gameObject.SetActive(false);
        }

        ApplyDesertHudSkin();
    }

    public void Refresh()
    {
        if (controller == null)
        {
            return;
        }

        if (statusText != null)
        {
            statusText.text = "INK " + Mathf.RoundToInt(controller.Ink) + "/" + Mathf.RoundToInt(controller.MaxInk)
                + "   CMD " + controller.Command + "/" + controller.MaxCommand
                + "\nCORE " + controller.BaseHp + "   KILLS " + controller.Kills + "/" + controller.NextTalentKillTarget;
        }

        if (waveText != null)
        {
            waveText.text = "ROUND " + controller.Round + "   WAVE " + controller.Wave + " (" + controller.WaveInRound + "/10)"
                + "\nOPERATION: " + controller.Operations[controller.SelectedOperationIndex].Name
                + "\nBOOST: " + controller.CurrentBoostLabel()
                + "\n" + controller.PatternHudText()
                + "\n" + controller.TraceHudText();
        }

        if (deckText != null)
        {
            deckText.text = "DRAW " + controller.PokerDrawCount + "   DISCARD " + controller.PokerDiscardCount;
        }

        if (pokerDeckCountText != null)
        {
            pokerDeckCountText.text = controller.PokerDrawCount.ToString();
        }

        if (hintText != null && string.IsNullOrEmpty(hintText.text))
        {
            hintText.text = "SELECT OPERATION, OPTIONALLY SELECT POKER BOOST, THEN DRAW";
        }

        var talentReady = controller.RewardOpen;
        SetButtonVisible(talentOneButton, talentReady);
        SetButtonVisible(talentTwoButton, talentReady);
        SetButtonVisible(talentThreeButton, talentReady);

        if (inkSlider != null)
        {
            inkSlider.value = controller.MaxInk <= 0f ? 0f : controller.Ink / controller.MaxInk;
        }

        if (commandSlider != null)
        {
            commandSlider.value = controller.MaxCommand <= 0 ? 0f : (float)controller.Command / controller.MaxCommand;
        }

        RefreshOperationSlots();
        RefreshPokerSlots();
        RefreshPokerDeckPanel();
        RefreshActiveSequence();
    }

    public void ShowHint(string message)
    {
        if (hintText != null)
        {
            hintText.text = message;
        }
    }

    void RefreshOperationSlots()
    {
        var operations = controller.Operations;
        for (int i = 0; i < operationSlots.Length; i++)
        {
            var active = i < operations.Length;
            if (operationSlots[i] == null) continue;
            SetSlotActive(operationSlots[i], active);
            if (!active)
            {
                continue;
            }

            var operation = operations[i];
            var selected = i == controller.SelectedOperationIndex;
            if (operationSlots[i].SelectedTint.a <= 0f) operationSlots[i].SelectedTint = Color.white;
            if (operationSlots[i].NormalTint.a <= 0f) operationSlots[i].NormalTint = new Color(0.55f, 0.55f, 0.55f, 0.9f);

            if (operationSlots[i].Frame != null)
            {
                ApplyDesertButtonFrame(operationSlots[i].Frame.rectTransform, selected ? InkfrontUiKit.DesertButtonBluePrefix : InkfrontUiKit.DesertButtonHollowPrefix);
                operationSlots[i].Frame.color = selected ? operationSlots[i].SelectedTint : operationSlots[i].NormalTint;
            }

            if (operationSlots[i].Icon != null)
            {
                operationSlots[i].Icon.sprite = InkfrontUiKit.LoadSprite(operation.IconPath);
                operationSlots[i].Icon.color = operation.Accent;
                operationSlots[i].Icon.preserveAspect = true;
                operationSlots[i].Icon.transform.SetAsLastSibling();
            }

            if (operationSlots[i].Title != null)
            {
                operationSlots[i].Title.text = operation.Name.ToUpper();
                operationSlots[i].Title.transform.SetAsLastSibling();
            }

            if (operationSlots[i].Detail != null)
            {
                operationSlots[i].Detail.text = "COST " + operation.Cost + " / POWER " + operation.BasePower + "\n" + operation.Text.ToUpper();
                operationSlots[i].Detail.transform.SetAsLastSibling();
            }
        }
    }

    void RefreshPokerSlots()
    {
        var hand = controller.PokerHand;
        var deck = controller.PokerDeck;
        for (int i = 0; i < pokerSlots.Length; i++)
        {
            var active = i < hand.Length;
            if (pokerSlots[i] == null) continue;
            SetSlotActive(pokerSlots[i], active);
            if (!active)
            {
                continue;
            }

            var poker = deck[hand[i]];
            var selected = i == controller.SelectedPokerIndex;
            if (pokerSlots[i].SelectedTint.a <= 0f) pokerSlots[i].SelectedTint = Color.white;
            if (pokerSlots[i].NormalTint.a <= 0f) pokerSlots[i].NormalTint = new Color(0.68f, 0.68f, 0.68f, 0.92f);

            if (pokerSlots[i].CardImage != null)
            {
                pokerSlots[i].CardImage.sprite = InkfrontUiKit.LoadSprite(poker.ArtPath);
                pokerSlots[i].CardImage.color = selected ? pokerSlots[i].SelectedTint : pokerSlots[i].NormalTint;
                pokerSlots[i].CardImage.preserveAspect = true;
                pokerSlots[i].CardImage.transform.SetAsLastSibling();
            }

            if (pokerSlots[i].Button != null)
            {
                var frame = pokerSlots[i].Button.GetComponent<Image>();
                ApplyDesertButtonFrame(frame.rectTransform, selected ? InkfrontUiKit.DesertButtonRedPrefix : InkfrontUiKit.DesertButtonHollowPrefix);
                if (frame != null) frame.color = selected ? Color.white : new Color(0.9f, 0.9f, 0.95f, 0.92f);
            }

            if (pokerSlots[i].Title != null)
            {
                pokerSlots[i].Title.text = poker.Name.ToUpper();
                pokerSlots[i].Title.transform.SetAsLastSibling();
            }

            if (pokerSlots[i].Detail != null)
            {
                pokerSlots[i].Detail.text = controller.SuitRuleText(poker).ToUpper();
                pokerSlots[i].Detail.transform.SetAsLastSibling();
            }
        }
    }

    void WireTalentButton(Button button, int index)
    {
        if (button == null)
        {
            return;
        }

        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(() => controller?.PickTalent(index));
    }

    void TogglePokerDeckPanel()
    {
        pokerDeckOpen = !pokerDeckOpen;
        if (pokerDeckPanel != null)
        {
            pokerDeckPanel.gameObject.SetActive(pokerDeckOpen);
        }

        RefreshPokerDeckPanel();
    }

    static void SetButtonVisible(Button button, bool visible)
    {
        if (button != null)
        {
            button.gameObject.SetActive(visible);
        }
    }

    void ApplyDesertHudSkin()
    {
        var root = GetComponent<RectTransform>();
        if (root != null)
        {
            root.anchorMin = Vector2.zero;
            root.anchorMax = Vector2.one;
            root.offsetMin = Vector2.zero;
            root.offsetMax = Vector2.zero;
            root.localScale = Vector3.one;
        }

        var statusPanel = PanelFor("Status Panel", statusText != null ? statusText.transform : null, new Vector2(0f, 1f), new Vector2(260f, -80f), new Vector2(480f, 140f), InkfrontUiKit.DesertFrameBluePrefix, new Color(0.06f, 0.08f, 0.12f, 0.96f));
        var hintPanel = PanelFor("Hint Panel", hintText != null ? hintText.transform : null, new Vector2(0.5f, 1f), new Vector2(0f, -32f), new Vector2(580f, 42f), InkfrontUiKit.DesertFrameYellowPrefix, new Color(0.08f, 0.06f, 0.10f, 0.96f));
        var wavePanel = PanelFor("Wave Panel", waveText != null ? waveText.transform : null, new Vector2(1f, 1f), new Vector2(-248f, -88f), new Vector2(460f, 156f), InkfrontUiKit.DesertFrameRedPrefix, new Color(0.10f, 0.06f, 0.06f, 0.96f));
        var operationPanel = PanelFor("Operation Panel", FirstOperationTransform(), new Vector2(0f, 0f), new Vector2(460f, 80f), new Vector2(800f, 134f), InkfrontUiKit.DesertFrameBluePrefix, new Color(0.05f, 0.07f, 0.10f, 0.94f));
        var pokerPanel = PanelFor("Poker Panel", FirstPokerTransform(), new Vector2(1f, 0f), new Vector2(-320f, 100f), new Vector2(580f, 208f), InkfrontUiKit.DesertFrameRedPrefix, new Color(0.08f, 0.05f, 0.05f, 0.96f));

        LayoutText(statusText, statusPanel, new Vector2(0f, 1f), new Vector2(24f, -16f), new Vector2(410f, 50f), 17, TextAnchor.UpperLeft);
        LayoutSlider(inkSlider, statusPanel, new Vector2(0.5f, 1f), new Vector2(0f, -84f), new Vector2(380f, 16f), new Color(0.12f, 0.65f, 0.75f, 1f));
        LayoutSlider(commandSlider, statusPanel, new Vector2(0.5f, 1f), new Vector2(0f, -112f), new Vector2(380f, 16f), new Color(0.80f, 0.25f, 0.15f, 1f));

        LayoutText(hintText, hintPanel, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(520f, 24f), 14, TextAnchor.MiddleCenter);
        LayoutText(waveText, wavePanel, new Vector2(0f, 1f), new Vector2(22f, -14f), new Vector2(370f, 108f), 16, TextAnchor.UpperLeft);
        LayoutText(deckText, wavePanel, new Vector2(0f, 0f), new Vector2(22f, 14f), new Vector2(340f, 22f), 12, TextAnchor.LowerLeft);

        LayoutOperationPanel(operationPanel);
        LayoutPokerPanel(pokerPanel);
        StyleTalentButton(talentOneButton, -176f);
        StyleTalentButton(talentTwoButton, 0f);
        StyleTalentButton(talentThreeButton, 176f);
        StyleDeckPanel();
        StyleActiveSequencePanel();
    }

    Transform FirstOperationTransform()
    {
        if (operationSlots == null) return null;
        for (int i = 0; i < operationSlots.Length; i++)
        {
            if (operationSlots[i] != null && operationSlots[i].Button != null) return operationSlots[i].Button.transform;
        }

        return null;
    }

    Transform FirstPokerTransform()
    {
        if (pokerSlots == null) return null;
        for (int i = 0; i < pokerSlots.Length; i++)
        {
            if (pokerSlots[i] != null && pokerSlots[i].Button != null) return pokerSlots[i].Button.transform;
        }

        return null;
    }

    RectTransform PanelFor(string name, Transform hint, Vector2 anchor, Vector2 position, Vector2 size, string framePrefix, Color color)
    {
        RectTransform panel = null;
        if (hint != null && hint.parent != null && hint.parent != transform)
        {
            panel = hint.parent as RectTransform;
        }

        if (panel == null)
        {
            var existing = transform.Find(name);
            panel = existing as RectTransform;
        }

        if (panel == null)
        {
            panel = new GameObject(name, typeof(Image)).GetComponent<RectTransform>();
            panel.SetParent(transform, false);
        }

        panel.name = name;
        panel.anchorMin = anchor;
        panel.anchorMax = anchor;
        panel.pivot = new Vector2(0.5f, 0.5f);
        panel.anchoredPosition = position;
        panel.sizeDelta = size;
        panel.localScale = Vector3.one;
        panel.SetAsFirstSibling();

        var image = panel.GetComponent<Image>();
        if (image == null) image = panel.gameObject.AddComponent<Image>();
        image.sprite = null;
        image.type = Image.Type.Simple;
        image.color = color;
        image.raycastTarget = false;
        ApplyDesertFrame(panel, framePrefix);
        return panel;
    }

    void ApplyDesertFrame(RectTransform panel, string framePrefix)
    {
        for (int i = 1; i <= 9; i++)
        {
            var name = "Frame Tile " + i;
            var child = panel.Find(name);
            var image = child != null ? child.GetComponent<Image>() : null;
            if (image == null)
            {
                image = new GameObject(name, typeof(Image)).GetComponent<Image>();
                image.transform.SetParent(panel, false);
                image.raycastTarget = false;
            }

            image.sprite = InkfrontUiKit.LoadSprite(framePrefix + i + ".png");
            image.type = Image.Type.Simple;
            image.color = Color.white;
            LayoutFrameTile(image.rectTransform, i);
            image.transform.SetAsFirstSibling();
        }
    }

    void ApplyDesertButtonFrame(RectTransform rect, string framePrefix)
    {
        for (int i = 1; i <= 9; i++)
        {
            var name = "Button Frame Tile " + i;
            var child = rect.Find(name);
            var image = child != null ? child.GetComponent<Image>() : null;
            if (image == null)
            {
                image = new GameObject(name, typeof(Image)).GetComponent<Image>();
                image.transform.SetParent(rect, false);
                image.raycastTarget = false;
            }

            image.sprite = InkfrontUiKit.LoadSprite(framePrefix + i + ".png");
            image.type = Image.Type.Simple;
            image.color = Color.white;
            LayoutButtonFrameTile(image.rectTransform, i);
            image.transform.SetAsFirstSibling();
        }
    }

    void LayoutFrameTile(RectTransform rect, int tileIndex)
    {
        var left = tileIndex == 1 || tileIndex == 4 || tileIndex == 7;
        var center = tileIndex == 2 || tileIndex == 5 || tileIndex == 8;
        var right = tileIndex == 3 || tileIndex == 6 || tileIndex == 9;
        var top = tileIndex <= 3;
        var middle = tileIndex >= 4 && tileIndex <= 6;
        var bottom = tileIndex >= 7;

        rect.anchorMin = new Vector2(left ? 0f : center ? 0f : 1f, bottom ? 0f : middle ? 0f : 1f);
        rect.anchorMax = new Vector2(left ? 0f : center ? 1f : 1f, bottom ? 0f : middle ? 1f : 1f);
        rect.pivot = new Vector2(left ? 0f : center ? 0.5f : 1f, bottom ? 0f : middle ? 0.5f : 1f);
        rect.anchoredPosition = Vector2.zero;

        if (center && middle)
        {
            rect.offsetMin = new Vector2(20f, 20f);
            rect.offsetMax = new Vector2(-20f, -20f);
        }
        else if (center)
        {
            rect.offsetMin = new Vector2(20f, bottom ? 0f : -20f);
            rect.offsetMax = new Vector2(-20f, bottom ? 20f : 0f);
        }
        else if (middle)
        {
            rect.offsetMin = new Vector2(left ? 0f : -20f, 20f);
            rect.offsetMax = new Vector2(left ? 20f : 0f, -20f);
        }
        else
        {
            rect.sizeDelta = new Vector2(20f, 20f);
        }
    }

    void LayoutButtonFrameTile(RectTransform rect, int tileIndex)
    {
        var left = tileIndex == 1 || tileIndex == 4 || tileIndex == 7;
        var center = tileIndex == 2 || tileIndex == 5 || tileIndex == 8;
        var right = tileIndex == 3 || tileIndex == 6 || tileIndex == 9;
        var top = tileIndex <= 3;
        var middle = tileIndex >= 4 && tileIndex <= 6;
        var bottom = tileIndex >= 7;

        rect.anchorMin = new Vector2(left ? 0f : center ? 0f : 1f, bottom ? 0f : middle ? 0f : 1f);
        rect.anchorMax = new Vector2(left ? 0f : center ? 1f : 1f, bottom ? 0f : middle ? 1f : 1f);
        rect.pivot = new Vector2(left ? 0f : center ? 0.5f : 1f, bottom ? 0f : middle ? 0.5f : 1f);
        rect.anchoredPosition = Vector2.zero;

        if (center && middle)
        {
            rect.offsetMin = new Vector2(12f, 12f);
            rect.offsetMax = new Vector2(-12f, -12f);
        }
        else if (center)
        {
            rect.offsetMin = new Vector2(12f, bottom ? 0f : -12f);
            rect.offsetMax = new Vector2(-12f, bottom ? 12f : 0f);
        }
        else if (middle)
        {
            rect.offsetMin = new Vector2(left ? 0f : -12f, 12f);
            rect.offsetMax = new Vector2(left ? 12f : 0f, -12f);
        }
        else
        {
            rect.sizeDelta = new Vector2(12f, 12f);
        }
    }

    void ApplySlicedImage(Image image, string spritePath, Color color)
    {
        if (image == null) return;
        image.sprite = InkfrontUiKit.LoadSprite(spritePath);
        image.type = image.sprite == null ? Image.Type.Simple : Image.Type.Sliced;
        image.color = image.sprite == null ? color : color;
    }

    void LayoutText(Text text, Transform parent, Vector2 anchor, Vector2 position, Vector2 size, int fontSize, TextAnchor alignment)
    {
        if (text == null) return;
        text.transform.SetParent(parent, false);
        text.fontSize = fontSize;
        text.alignment = alignment;
        text.color = new Color(0.96f, 0.94f, 0.90f, 1f);
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        var rect = text.rectTransform;
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = anchor;
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        rect.localScale = Vector3.one;
        text.transform.SetAsLastSibling();
    }

    void LayoutSlider(Slider slider, Transform parent, Vector2 anchor, Vector2 position, Vector2 size, Color fillColor)
    {
        if (slider == null) return;
        var rect = slider.GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        rect.localScale = Vector3.one;

        var background = slider.GetComponent<Image>();
        if (background != null)
        {
            background.sprite = InkfrontUiKit.LoadSprite(InkfrontUiKit.DesertButtonHollow);
            background.type = Image.Type.Sliced;
            background.color = new Color(0.02f, 0.03f, 0.04f, 0.96f);
        }

        if (slider.fillRect != null)
        {
            var fill = slider.fillRect.GetComponent<Image>();
            if (fill != null) fill.color = fillColor;
        }

        slider.transform.SetAsLastSibling();
    }

    void LayoutOperationPanel(Transform operationPanel)
    {
        if (operationSlots == null) return;
        for (int i = 0; i < operationSlots.Length; i++)
        {
            var slot = operationSlots[i];
            if (slot == null || slot.Button == null) continue;

            slot.Button.transform.SetParent(operationPanel, false);
            var rect = slot.Button.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0f, 0.5f);
            rect.anchorMax = new Vector2(0f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = new Vector2(88f + i * 152f, -2f);
            rect.sizeDelta = new Vector2(138f, 102f);
            rect.localScale = Vector3.one;

            var image = slot.Button.GetComponent<Image>();
            if (image != null)
            {
                image.color = new Color(0.06f, 0.08f, 0.10f, 0.94f);
                ApplyDesertButtonFrame(image.rectTransform, i == 0 ? InkfrontUiKit.DesertButtonBluePrefix : InkfrontUiKit.DesertButtonHollowPrefix);
            }

            slot.Button.transform.SetAsLastSibling();

            slot.Frame = image;
            LayoutText(slot.Title, slot.Button.transform, new Vector2(0.5f, 1f), new Vector2(10f, -12f), new Vector2(80f, 22f), 11, TextAnchor.UpperCenter);
            LayoutText(slot.Detail, slot.Button.transform, new Vector2(0.5f, 0f), new Vector2(0f, 7f), new Vector2(114f, 44f), 8, TextAnchor.LowerCenter);
            if (slot.Icon != null)
            {
                slot.Icon.transform.SetParent(slot.Button.transform, false);
                slot.Icon.rectTransform.anchorMin = new Vector2(0f, 1f);
                slot.Icon.rectTransform.anchorMax = new Vector2(0f, 1f);
                slot.Icon.rectTransform.pivot = new Vector2(0f, 1f);
                slot.Icon.rectTransform.anchoredPosition = new Vector2(12f, -14f);
                slot.Icon.rectTransform.sizeDelta = new Vector2(26f, 26f);
                slot.Icon.transform.SetAsLastSibling();
            }

            slot.SelectedTint = Color.white;
            slot.NormalTint = new Color(0.74f, 0.78f, 0.84f, 0.94f);
        }
    }

    void LayoutPokerPanel(Transform pokerPanel)
    {
        EnsurePanelText("Poker Header", pokerPanel, "POKER BOOST", new Vector2(0.5f, 1f), new Vector2(0f, -22f), new Vector2(240f, 24f), 16, TextAnchor.MiddleCenter);

        if (triggerSequenceButton != null)
        {
            triggerSequenceButton.transform.SetParent(pokerPanel, false);
            var rect = triggerSequenceButton.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 1f);
            rect.anchorMax = new Vector2(0.5f, 1f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = new Vector2(0f, -54f);
            rect.sizeDelta = new Vector2(200f, 32f);
            
            var btnImage = triggerSequenceButton.GetComponent<Image>();
            btnImage.color = new Color(0.65f, 0.15f, 0.12f, 0.96f);
            ApplyDesertButtonFrame(btnImage.rectTransform, InkfrontUiKit.DesertButtonRedPrefix);
        }

        if (pokerDeckButton != null)
        {
            pokerDeckButton.transform.SetParent(pokerPanel, false);
            var rect = pokerDeckButton.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0f, 0f);
            rect.anchorMax = new Vector2(0f, 0f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = new Vector2(50f, 76f);
            rect.sizeDelta = new Vector2(54f, 78f);
        }

        LayoutText(pokerDeckCountText, pokerPanel, new Vector2(0f, 0f), new Vector2(50f, 22f), new Vector2(68f, 18f), 13, TextAnchor.MiddleCenter);

        if (pokerSlots == null) return;
        for (int i = 0; i < pokerSlots.Length; i++)
        {
            var slot = pokerSlots[i];
            if (slot == null || slot.Button == null) continue;
            slot.Button.transform.SetParent(pokerPanel, false);
            var rect = slot.Button.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0f, 0f);
            rect.anchorMax = new Vector2(0f, 0f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = new Vector2(132f + i * 84f, 74f);
            rect.sizeDelta = new Vector2(72f, 108f);
            rect.localScale = Vector3.one;

            var buttonImage = slot.Button.GetComponent<Image>();
            buttonImage.color = new Color(0.05f, 0.06f, 0.08f, 0.96f);
            ApplyDesertButtonFrame(buttonImage.rectTransform, InkfrontUiKit.DesertButtonHollowPrefix);
            slot.Button.transform.SetAsLastSibling();
            
            slot.CardImage = EnsurePokerCardImage(slot);
            if (slot.CardImage != null)
            {
                slot.CardImage.rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
                slot.CardImage.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
                slot.CardImage.rectTransform.pivot = new Vector2(0.5f, 0.5f);
                slot.CardImage.rectTransform.anchoredPosition = new Vector2(0f, 3f);
                slot.CardImage.rectTransform.sizeDelta = new Vector2(44f, 64f);
                slot.CardImage.preserveAspect = true;
                slot.CardImage.raycastTarget = false;
                slot.CardImage.transform.SetAsLastSibling();
            }

            LayoutText(slot.Title, slot.Button.transform, new Vector2(0.5f, 1f), new Vector2(0f, 0f), new Vector2(66f, 16f), 9, TextAnchor.MiddleCenter);
            LayoutText(slot.Detail, slot.Button.transform, new Vector2(0.5f, 0f), new Vector2(0f, 3f), new Vector2(66f, 30f), 7, TextAnchor.LowerCenter);
            slot.SelectedTint = Color.white;
            slot.NormalTint = new Color(0.70f, 0.70f, 0.74f, 0.94f);
        }
    }

    Image EnsurePokerCardImage(PokerSlot slot)
    {
        if (slot == null || slot.Button == null) return null;
        var buttonImage = slot.Button.GetComponent<Image>();
        if (slot.CardImage != null && slot.CardImage != buttonImage)
        {
            slot.CardImage.transform.SetParent(slot.Button.transform, false);
            return slot.CardImage;
        }

        var existing = slot.Button.transform.Find("Card Art");
        var image = existing != null ? existing.GetComponent<Image>() : null;
        if (image == null)
        {
            image = new GameObject("Card Art", typeof(Image)).GetComponent<Image>();
            image.transform.SetParent(slot.Button.transform, false);
        }

        return image;
    }

    Text EnsurePanelText(string name, Transform parent, string value, Vector2 anchor, Vector2 position, Vector2 size, int fontSize, TextAnchor alignment)
    {
        var existing = parent.Find(name);
        var text = existing != null ? existing.GetComponent<Text>() : null;
        if (text == null)
        {
            text = CreateRuntimeText(name, parent, anchor, position, size, fontSize, alignment);
        }

        text.text = value;
        LayoutText(text, parent, anchor, position, size, fontSize, alignment);
        return text;
    }

    void StyleTalentButton(Button button, float x)
    {
        if (button == null) return;
        var rect = button.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = new Vector2(x, 0f);
        rect.sizeDelta = new Vector2(156f, 50f);
        
        var btnImage = button.GetComponent<Image>();
        btnImage.color = new Color(0.12f, 0.38f, 0.54f, 0.98f);
        ApplyDesertButtonFrame(btnImage.rectTransform, InkfrontUiKit.DesertButtonBluePrefix);
    }

    void StyleDeckPanel()
    {
        if (pokerDeckPanel == null) return;
        var background = pokerDeckPanel.GetComponent<Image>();
        background.color = new Color(0.03f, 0.04f, 0.06f, 0.98f);
        ApplyDesertFrame(pokerDeckPanel, InkfrontUiKit.DesertFrameBluePrefix);
    }

    void StyleActiveSequencePanel()
    {
        if (activeSequencePanel == null) return;
        var background = activeSequencePanel.GetComponent<Image>();
        background.color = new Color(0.08f, 0.06f, 0.10f, 0.94f);
        ApplyDesertFrame(activeSequencePanel, InkfrontUiKit.DesertFrameYellowPrefix);
    }

    PokerSlot CreateRuntimePokerSlot(int index)
    {
        var button = CreateRuntimeButton("Poker Slot " + (index + 1), "", new Vector2(1f, 0f), new Vector2(-526f + index * 106f, 96f), new Vector2(96f, 142f));
        var image = new GameObject("Card Art", typeof(Image)).GetComponent<Image>();
        image.transform.SetParent(button.transform, false);
        image.preserveAspect = true;
        image.raycastTarget = false;
        image.rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
        image.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        image.rectTransform.pivot = new Vector2(0.5f, 0.5f);
        image.rectTransform.anchoredPosition = new Vector2(0f, 5f);
        image.rectTransform.sizeDelta = new Vector2(48f, 68f);
        var title = CreateRuntimeText("Title", button.transform, new Vector2(0.5f, 0.9f), Vector2.zero, new Vector2(82f, 20f), 11, TextAnchor.MiddleCenter);
        var detail = CreateRuntimeText("Detail", button.transform, new Vector2(0.5f, 0.15f), Vector2.zero, new Vector2(82f, 36f), 10, TextAnchor.MiddleCenter);
        return new PokerSlot
        {
            Button = button,
            CardImage = image,
            Title = title,
            Detail = detail,
            SelectedTint = Color.white,
            NormalTint = new Color(0.68f, 0.68f, 0.68f, 0.92f)
        };
    }

    Button CreateRuntimeButton(string name, string label, Vector2 anchor, Vector2 position, Vector2 size)
    {
        var existing = transform.Find(name);
        if (existing != null)
        {
            var existingButton = existing.GetComponent<Button>();
            if (existingButton != null) return existingButton;
        }

        var image = new GameObject(name, typeof(Image)).GetComponent<Image>();
        image.transform.SetParent(transform, false);
        image.color = new Color(0.06f, 0.08f, 0.12f, 0.96f);
        image.raycastTarget = true;
        image.rectTransform.anchorMin = anchor;
        image.rectTransform.anchorMax = anchor;
        image.rectTransform.pivot = new Vector2(0.5f, 0.5f);
        image.rectTransform.anchoredPosition = position;
        image.rectTransform.sizeDelta = size;

        var button = image.gameObject.AddComponent<Button>();
        if (!string.IsNullOrEmpty(label))
        {
            CreateRuntimeText("Label", image.transform, new Vector2(0.5f, 0.5f), Vector2.zero, size - new Vector2(14f, 10f), 12, TextAnchor.MiddleCenter).text = label;
        }

        return button;
    }

    Text CreateRuntimeText(string name, Transform parent, Vector2 anchor, Vector2 position, Vector2 size, int fontSize, TextAnchor alignment)
    {
        var text = new GameObject(name, typeof(Text)).GetComponent<Text>();
        text.transform.SetParent(parent, false);
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = fontSize;
        text.alignment = alignment;
        text.color = new Color(0.96f, 0.94f, 0.90f, 1f);
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        text.rectTransform.anchorMin = anchor;
        text.rectTransform.anchorMax = anchor;
        text.rectTransform.pivot = new Vector2(0.5f, 0.5f);
        text.rectTransform.anchoredPosition = position;
        text.rectTransform.sizeDelta = size;
        return text;
    }

    RectTransform CreateRuntimeDeckPanel()
    {
        var panel = new GameObject("Poker Deck Panel", typeof(Image)).GetComponent<RectTransform>();
        panel.SetParent(transform, false);
        panel.anchorMin = new Vector2(0.5f, 0.5f);
        panel.anchorMax = new Vector2(0.5f, 0.5f);
        panel.pivot = new Vector2(0.5f, 0.5f);
        panel.anchoredPosition = new Vector2(0f, 18f);
        panel.sizeDelta = new Vector2(740f, 350f);

        var background = panel.GetComponent<Image>();
        background.color = new Color(0.02f, 0.025f, 0.035f, 0.96f);
        background.raycastTarget = true;

        CreateRuntimeText("Deck Title", panel, new Vector2(0.5f, 1f), new Vector2(0f, -20f), new Vector2(500f, 26f), 15, TextAnchor.MiddleCenter).text = "POKER DECK";
        pokerDeckImages = new Image[52];
        for (int suit = 0; suit < 4; suit++)
        {
            for (int rank = 0; rank < 13; rank++)
            {
                var index = suit * 13 + rank;
                var card = new GameObject("Deck Card " + index, typeof(Image)).GetComponent<Image>();
                card.transform.SetParent(panel, false);
                card.preserveAspect = true;
                card.raycastTarget = false;
                card.rectTransform.anchorMin = new Vector2(0f, 1f);
                card.rectTransform.anchorMax = new Vector2(0f, 1f);
                card.rectTransform.pivot = new Vector2(0.5f, 0.5f);
                card.rectTransform.anchoredPosition = new Vector2(56f + rank * 48f, -68f - suit * 68f);
                card.rectTransform.sizeDelta = new Vector2(42f, 60f);
                pokerDeckImages[index] = card;
            }
        }

        return panel;
    }

    void RefreshPokerDeckPanel()
    {
        if (controller == null || pokerDeckImages == null)
        {
            return;
        }

        var deck = controller.PokerDeck;
        for (int i = 0; i < pokerDeckImages.Length && i < deck.Length; i++)
        {
            if (pokerDeckImages[i] == null)
            {
                continue;
            }

            pokerDeckImages[i].sprite = InkfrontUiKit.LoadSprite(deck[i].ArtPath);
            pokerDeckImages[i].color = controller.IsPokerCardUsed(i) ? new Color(0.20f, 0.20f, 0.22f, 0.70f) : Color.white;
        }
    }

    RectTransform CreateRuntimeActiveSequencePanel()
    {
        var panel = new GameObject("Active Sequence Panel", typeof(Image)).GetComponent<RectTransform>();
        panel.SetParent(transform, false);
        panel.anchorMin = new Vector2(0.5f, 1f);
        panel.anchorMax = new Vector2(0.5f, 1f);
        panel.pivot = new Vector2(0.5f, 1f);
        panel.anchoredPosition = new Vector2(0f, -100f);
        panel.sizeDelta = new Vector2(480f, 114f);

        var background = panel.GetComponent<Image>();
        background.color = new Color(0.04f, 0.045f, 0.06f, 0.92f);
        background.raycastTarget = false;

        activeSequenceText = CreateRuntimeText("Sequence Countdown", panel, new Vector2(0.5f, 1f), new Vector2(0f, -16f), new Vector2(440f, 22f), 14, TextAnchor.MiddleCenter);
        activeSequenceSlider = CreateRuntimeSlider("Sequence Timer", panel, new Vector2(0.5f, 1f), new Vector2(0f, -38f), new Vector2(400f, 8f), new Color(1f, 0.74f, 0.18f));

        activeSequenceCards = new Image[5];
        for (int i = 0; i < activeSequenceCards.Length; i++)
        {
            var card = new GameObject("Active Sequence Card " + (i + 1), typeof(Image)).GetComponent<Image>();
            card.transform.SetParent(panel, false);
            card.preserveAspect = true;
            card.raycastTarget = false;
            card.rectTransform.anchorMin = new Vector2(0.5f, 0f);
            card.rectTransform.anchorMax = new Vector2(0.5f, 0f);
            card.rectTransform.pivot = new Vector2(0.5f, 0f);
            card.rectTransform.anchoredPosition = new Vector2(-124f + i * 62f, 8f);
            card.rectTransform.sizeDelta = new Vector2(48f, 68f);
            activeSequenceCards[i] = card;
        }

        return panel;
    }

    Slider CreateRuntimeSlider(string name, Transform parent, Vector2 anchor, Vector2 position, Vector2 size, Color fillColor)
    {
        var root = new GameObject(name, typeof(Image)).GetComponent<RectTransform>();
        root.SetParent(parent, false);
        root.anchorMin = anchor;
        root.anchorMax = anchor;
        root.pivot = new Vector2(0.5f, 0.5f);
        root.anchoredPosition = position;
        root.sizeDelta = size;

        var background = root.GetComponent<Image>();
        background.color = new Color(0.015f, 0.02f, 0.025f, 0.98f);
        background.raycastTarget = false;

        var slider = root.gameObject.AddComponent<Slider>();
        slider.interactable = false;

        var fillArea = new GameObject("Fill Area", typeof(RectTransform)).GetComponent<RectTransform>();
        fillArea.SetParent(root, false);
        fillArea.anchorMin = Vector2.zero;
        fillArea.anchorMax = Vector2.one;
        fillArea.offsetMin = Vector2.zero;
        fillArea.offsetMax = Vector2.zero;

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

    void RefreshActiveSequence()
    {
        if (controller == null || activeSequencePanel == null)
        {
            return;
        }

        var active = controller.ActivePattern != InkfrontPrototype.HandPattern.None && controller.ActivePatternTimer > 0f;
        activeSequencePanel.gameObject.SetActive(active);
        if (!active)
        {
            if (triggerSequenceButton != null) triggerSequenceButton.transform.localScale = Vector3.one;
            return;
        }

        var duration = Mathf.Max(0.01f, controller.ActivePatternDuration);
        var normalized = Mathf.Clamp01(controller.ActivePatternTimer / duration);
        var pulse = 1f + Mathf.Sin(Time.unscaledTime * 9f) * 0.04f;
        activeSequencePanel.localScale = Vector3.one * pulse;

        if (activeSequenceText != null)
        {
            activeSequenceText.text = controller.PatternHudText();
        }

        if (activeSequenceSlider != null)
        {
            activeSequenceSlider.value = normalized;
        }

        if (triggerSequenceButton != null)
        {
            triggerSequenceButton.transform.localScale = Vector3.one * (1f + Mathf.Sin(Time.unscaledTime * 12f) * 0.035f);
        }

        var deck = controller.PokerDeck;
        var cards = controller.ActivePatternCards;
        for (int i = 0; i < activeSequenceCards.Length; i++)
        {
            var image = activeSequenceCards[i];
            if (image == null || i >= cards.Length || cards[i] < 0 || cards[i] >= deck.Length)
            {
                if (image != null) image.gameObject.SetActive(false);
                continue;
            }

            image.gameObject.SetActive(true);
            image.sprite = InkfrontUiKit.LoadSprite(deck[cards[i]].ArtPath);
            image.color = Color.Lerp(new Color(1f, 0.84f, 0.42f, 0.9f), Color.white, Mathf.PingPong(Time.unscaledTime * 2.4f + i * 0.17f, 1f));
            image.rectTransform.localScale = Vector3.one * (1f + Mathf.Sin(Time.unscaledTime * 8f + i * 0.8f) * 0.08f);
            image.rectTransform.anchoredPosition = new Vector2(-124f + i * 62f, 8f + Mathf.Sin(Time.unscaledTime * 7f + i * 0.9f) * 4f);
        }
    }

    static void SetSlotActive(OperationSlot slot, bool active)
    {
        if (slot == null)
        {
            return;
        }

        if (slot.Button != null)
        {
            slot.Button.gameObject.SetActive(active);
        }
        else if (slot.Frame != null)
        {
            slot.Frame.gameObject.SetActive(active);
        }
    }

    static void SetSlotActive(PokerSlot slot, bool active)
    {
        if (slot == null)
        {
            return;
        }

        if (slot.Button != null)
        {
            slot.Button.gameObject.SetActive(active);
        }
        else if (slot.CardImage != null)
        {
            slot.CardImage.gameObject.SetActive(active);
        }
    }
}
