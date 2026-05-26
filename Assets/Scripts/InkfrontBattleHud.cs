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
    }

    public void Refresh()
    {
        if (controller == null)
        {
            return;
        }

        if (statusText != null)
        {
            statusText.text = "Ink " + Mathf.RoundToInt(controller.Ink) + "/" + Mathf.RoundToInt(controller.MaxInk)
                + "   Command " + controller.Command + "/" + controller.MaxCommand
                + "\nCore " + controller.BaseHp + "   Kills " + controller.Kills + "/" + controller.NextTalentKillTarget;
        }

        if (waveText != null)
        {
            waveText.text = "Round " + controller.Round + "   Wave " + controller.Wave + " (" + controller.WaveInRound + "/10)"
                + "\nOperation: " + controller.Operations[controller.SelectedOperationIndex].Name
                + "\nBoost: " + controller.CurrentBoostLabel()
                + "\n" + controller.PatternHudText()
                + "\n" + controller.TraceHudText();
        }

        if (deckText != null)
        {
            deckText.text = "Poker draw " + controller.PokerDrawCount + "   discard " + controller.PokerDiscardCount;
        }

        if (pokerDeckCountText != null)
        {
            pokerDeckCountText.text = controller.PokerDrawCount.ToString();
        }

        if (hintText != null && string.IsNullOrEmpty(hintText.text))
        {
            hintText.text = "Select an operation, optionally select a poker boost, then draw on the battlefield.";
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
                operationSlots[i].Frame.color = selected ? operationSlots[i].SelectedTint : operationSlots[i].NormalTint;
            }

            if (operationSlots[i].Icon != null)
            {
                operationSlots[i].Icon.sprite = InkfrontUiKit.LoadSprite(operation.IconPath);
                operationSlots[i].Icon.color = operation.Accent;
                operationSlots[i].Icon.preserveAspect = true;
            }

            if (operationSlots[i].Title != null)
            {
                operationSlots[i].Title.text = operation.Name;
            }

            if (operationSlots[i].Detail != null)
            {
                operationSlots[i].Detail.text = "Cost " + operation.Cost + " / Power " + operation.BasePower + "\n" + operation.Text;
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
            }

            if (pokerSlots[i].Title != null)
            {
                pokerSlots[i].Title.text = poker.Name;
            }

            if (pokerSlots[i].Detail != null)
            {
                pokerSlots[i].Detail.text = controller.SuitRuleText(poker);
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

    PokerSlot CreateRuntimePokerSlot(int index)
    {
        var button = CreateRuntimeButton("Poker Slot " + (index + 1), "", new Vector2(1f, 0f), new Vector2(-526f + index * 106f, 96f), new Vector2(96f, 142f));
        var image = button.GetComponent<Image>();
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
        image.color = new Color(0.08f, 0.11f, 0.16f, 0.94f);
        image.raycastTarget = true;
        image.rectTransform.anchorMin = anchor;
        image.rectTransform.anchorMax = anchor;
        image.rectTransform.pivot = new Vector2(0.5f, 0.5f);
        image.rectTransform.anchoredPosition = position;
        image.rectTransform.sizeDelta = size;

        var button = image.gameObject.AddComponent<Button>();
        if (!string.IsNullOrEmpty(label))
        {
            CreateRuntimeText("Label", image.transform, new Vector2(0.5f, 0.5f), Vector2.zero, size - new Vector2(16f, 12f), 13, TextAnchor.MiddleCenter).text = label;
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
        text.color = Color.white;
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
        panel.sizeDelta = new Vector2(760f, 360f);

        var background = panel.GetComponent<Image>();
        background.color = new Color(0.025f, 0.035f, 0.05f, 0.94f);
        background.raycastTarget = true;

        CreateRuntimeText("Deck Title", panel, new Vector2(0.5f, 1f), new Vector2(0f, -22f), new Vector2(520f, 28f), 16, TextAnchor.MiddleCenter).text = "POKER DECK";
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
                card.rectTransform.anchoredPosition = new Vector2(60f + rank * 50f, -72f - suit * 70f);
                card.rectTransform.sizeDelta = new Vector2(44f, 62f);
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
            pokerDeckImages[i].color = controller.IsPokerCardUsed(i) ? new Color(0.22f, 0.22f, 0.25f, 0.72f) : Color.white;
        }
    }

    RectTransform CreateRuntimeActiveSequencePanel()
    {
        var panel = new GameObject("Active Sequence Panel", typeof(Image)).GetComponent<RectTransform>();
        panel.SetParent(transform, false);
        panel.anchorMin = new Vector2(0.5f, 1f);
        panel.anchorMax = new Vector2(0.5f, 1f);
        panel.pivot = new Vector2(0.5f, 1f);
        panel.anchoredPosition = new Vector2(0f, -104f);
        panel.sizeDelta = new Vector2(500f, 118f);

        var background = panel.GetComponent<Image>();
        background.color = new Color(0.05f, 0.055f, 0.08f, 0.9f);
        background.raycastTarget = false;

        activeSequenceText = CreateRuntimeText("Sequence Countdown", panel, new Vector2(0.5f, 1f), new Vector2(0f, -18f), new Vector2(460f, 24f), 15, TextAnchor.MiddleCenter);
        activeSequenceSlider = CreateRuntimeSlider("Sequence Timer", panel, new Vector2(0.5f, 1f), new Vector2(0f, -42f), new Vector2(420f, 10f), new Color(1f, 0.78f, 0.22f));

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
            card.rectTransform.anchoredPosition = new Vector2(-128f + i * 64f, 10f);
            card.rectTransform.sizeDelta = new Vector2(50f, 70f);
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
        background.color = new Color(0.02f, 0.025f, 0.035f, 0.95f);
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
            image.color = Color.Lerp(new Color(1f, 0.88f, 0.45f, 0.9f), Color.white, Mathf.PingPong(Time.unscaledTime * 2.4f + i * 0.17f, 1f));
            image.rectTransform.localScale = Vector3.one * (1f + Mathf.Sin(Time.unscaledTime * 8f + i * 0.8f) * 0.08f);
            image.rectTransform.anchoredPosition = new Vector2(-128f + i * 64f, 10f + Mathf.Sin(Time.unscaledTime * 7f + i * 0.9f) * 4f);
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
