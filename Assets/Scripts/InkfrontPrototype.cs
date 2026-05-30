using System.Collections.Generic;
#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;

public class InkfrontPrototype : MonoBehaviour
{
    const float GameplayPlaneY = 0.35f;
    const float InkLineVisualYOffset = 0.24f;
    const float AreaFillVisualYOffset = 0.035f;
    const string DesertRoot = "Assets/Desert Shooter Bundle/PNG/";
    const string LegacyDressingRootName = "Kenney Asset Dressing";
    const string DesertDressingRootName = "Desert Shooter 2D Dressing";
    const float SpritePixelsPerUnit = 16f;

    public enum OperationKind { Deployment, OrbitalStrike, Fortification, FieldDevice, TacticalDirective }
    public enum PokerSuit { Spades, Clubs, Hearts, Diamonds }
    public enum TraceShape { Unknown, ClosedLoop, Zigzag, Straight, Arc }
    public enum HandPattern { None, Pair, TwoPair, ThreeKind, Straight, Flush, FullHouse, StraightFlush }

    public struct OperationCard
    {
        public OperationKind Kind;
        public string Name;
        public string Text;
        public string IconPath;
        public int Cost;
        public float BasePower;
        public Color Accent;
    }

    public struct PokerCard
    {
        public PokerSuit Suit;
        public int Rank;
        public string Name;
        public string ArtPath;
        public bool Charged;
    }

    sealed class Unit
    {
        public GameObject Body;
        public bool Friendly;
        public float Hp;
        public float MaxHp;
        public float Speed;
        public float AttackCooldown;
        public Vector3 Target;
        public LineRenderer Route;
    }

    sealed class TimedEffect
    {
        public GameObject Body;
        public GameObject LineVisual;
        public OperationKind Kind;
        public float Timer;
        public float Power;
        public float Radius;
        public bool ClosedArea;
        public List<Vector3> Path;
    }

    [Header("Scene References")]
    [SerializeField] InkfrontBattleHud hud;
    [SerializeField] Camera mainCamera;

    [Header("Runtime Roots")]
    [SerializeField] Transform worldRoot;
    [SerializeField] Transform unitRoot;
    [SerializeField] Transform routeRoot;
    [SerializeField] Transform effectRoot;
    [SerializeField] bool generateFallbackGeometry;

    readonly List<Unit> units = new List<Unit>();
    readonly List<TimedEffect> timedEffects = new List<TimedEffect>();
    readonly List<Vector3> drawnPath = new List<Vector3>();
    readonly List<int> pokerDrawPile = new List<int>();
    readonly List<int> pokerDiscardPile = new List<int>();
    readonly List<PokerCard> pokerDeck = new List<PokerCard>();
    readonly float[] operationMastery = new float[5];

    LineRenderer activeInkLine;
    int command;
    int maxCommand = 5;
    float commandRegen = 0.24f;
    float commandRegenBank;
    float ink = 120f;
    float maxInk = 120f;
    float inkRegen = 12f;
    int round = 1;
    int wave = 1;
    int waveInRound = 1;
    int kills;
    int nextTalentKillTarget = 10;
    int baseHp = 30;
    int selectedOperationIndex;
    int selectedPokerIndex = -1;
    int[] pokerHand = new int[5];
    bool drawing;
    bool rewardOpen;
    HandPattern activePattern;
    float activePatternTimer;
    float activePatternDuration;
    float activePatternMultiplier = 1f;
    float activePatternFlatBonus;
    float globalEffectBonus = 1f;
    float enemyGlobalSpeedMultiplier = 1f;
    TraceShape lastTraceShape = TraceShape.Unknown;
    PokerSuit? lastSynesthesiaSuit;
    float spawnTimer = 1.2f;
    float waveTimer = 24f;
    readonly int[] activePatternCards = { -1, -1, -1, -1, -1 };

    readonly OperationCard[] operations =
    {
        new OperationCard { Kind = OperationKind.Deployment, Name = "Troop Deployment", Text = "Draw a route. Squad marches and holds the end.", IconPath = InkfrontUiKit.BoardCharacter, Cost = 1, BasePower = 5f, Accent = new Color(0.18f, 0.62f, 1f) },
        new OperationCard { Kind = OperationKind.OrbitalStrike, Name = "Orbital Strike", Text = "Draw a ballistic line. Heavy one-shot path damage.", IconPath = InkfrontUiKit.BoardTarget, Cost = 1, BasePower = 20f, Accent = new Color(1f, 0.2f, 0.12f) },
        new OperationCard { Kind = OperationKind.Fortification, Name = "Fortification", Text = "Draw a wall or zone. Enemies crossing it slow down.", IconPath = InkfrontUiKit.BoardStack, Cost = 1, BasePower = 60f, Accent = new Color(0.32f, 0.92f, 0.42f) },
        new OperationCard { Kind = OperationKind.FieldDevice, Name = "Field Device", Text = "Draw a device path. Enemies above it take damage over time.", IconPath = InkfrontUiKit.BoardCards, Cost = 1, BasePower = 1f, Accent = new Color(1f, 0.82f, 0.18f) },
        new OperationCard { Kind = OperationKind.TacticalDirective, Name = "Tactical Directive", Text = "Draw a closed loop. Effects inside are doubled for 10s.", IconPath = InkfrontUiKit.BoardCrown, Cost = 1, BasePower = 2f, Accent = new Color(0.72f, 0.42f, 1f) },
    };

    public OperationCard[] Operations => operations;
    public PokerCard[] PokerDeck => pokerDeck.ToArray();
    public int[] PokerHand => pokerHand;
    public int SelectedOperationIndex => selectedOperationIndex;
    public int SelectedPokerIndex => selectedPokerIndex;
    public int Round => round;
    public int Wave => wave;
    public int WaveInRound => waveInRound;
    public int Kills => kills;
    public int NextTalentKillTarget => nextTalentKillTarget;
    public int BaseHp => baseHp;
    public int Command => command;
    public int MaxCommand => maxCommand;
    public float Ink => ink;
    public float MaxInk => maxInk;
    public int PokerDrawCount => pokerDrawPile.Count;
    public int PokerDiscardCount => pokerDiscardPile.Count;
    public HandPattern ActivePattern => activePattern;
    public float ActivePatternTimer => activePatternTimer;
    public float ActivePatternDuration => activePatternDuration;
    public int[] ActivePatternCards => activePatternCards;
    public TraceShape LastTraceShape => lastTraceShape;
    public PokerSuit? LastSynesthesiaSuit => lastSynesthesiaSuit;
    public bool RewardOpen => rewardOpen;

    public bool IsPokerCardUsed(int deckIndex)
    {
        return pokerDiscardPile.Contains(deckIndex);
    }

    void Awake()
    {
        EnsureRuntimeScene();
        if (hud == null) hud = FindObjectOfType<InkfrontBattleHud>();
        BuildPokerDeck();
        ResetRun();
        hud?.Bind(this);
        InkfrontUiKit.SetBrushCursor();
    }

    void Update()
    {
        if (!rewardOpen)
        {
            HandleDrawing();
            TickEconomy();
            TickWaves();
            TickEffects();
            TickUnits();
        }

        hud?.Refresh();
    }

    public void SelectOperation(int index)
    {
        selectedOperationIndex = Mathf.Clamp(index, 0, operations.Length - 1);
        hud?.Refresh();
        AudioManager.Instance?.PlaySound("Select", 0.5f);
    }

    public void TogglePoker(int index)
    {
        selectedPokerIndex = selectedPokerIndex == index ? -1 : Mathf.Clamp(index, 0, pokerHand.Length - 1);
        hud?.Refresh();
        AudioManager.Instance?.PlaySound("Select", 0.4f);
    }

    public void TriggerHandPattern()
    {
        if (command < 5)
        {
            hud?.ShowHint("Need 5 command to trigger the full poker sequence.");
            return;
        }

        var result = EvaluateHandPattern();
        if (result.Pattern == HandPattern.None)
        {
            hud?.ShowHint("No poker pattern in the current five-card hand.");
            return;
        }

        command -= 5;
        activePattern = result.Pattern;
        activePatternFlatBonus = result.Sum;
        activePatternMultiplier = result.Multiplier;
        activePatternTimer = result.Duration;
        activePatternDuration = result.Duration;
        for (int i = 0; i < activePatternCards.Length; i++)
        {
            activePatternCards[i] = pokerHand[i];
        }

        if (result.Pattern == HandPattern.TwoPair) command = Mathf.Min(maxCommand, command + 3);
        if (result.Pattern == HandPattern.ThreeKind) baseHp = Mathf.Min(30, baseHp + 5);
        if (result.Pattern == HandPattern.Straight) enemyGlobalSpeedMultiplier = 0.5f;
        if (result.Pattern == HandPattern.Flush) baseHp = 30;
        if (result.Pattern == HandPattern.FullHouse) hud?.ShowHint("Full House: resource recovery doubled while active.");
        if (result.Pattern == HandPattern.StraightFlush)
        {
            ink = maxInk;
            command = maxCommand;
        }

        for (int i = 0; i < pokerHand.Length; i++)
        {
            pokerDiscardPile.Add(pokerHand[i]);
            pokerHand[i] = DrawPokerIndex();
        }

        hud?.ShowHint(PatternName(result.Pattern) + " online for " + Mathf.CeilToInt(result.Duration) + "s.");
    }

    public void PickTalent(int index)
    {
        rewardOpen = false;
        AudioManager.Instance?.PlaySound("Coin", 0.7f);
        if (index == 0)
        {
            maxCommand += 1;
            command = maxCommand;
            hud?.ShowHint("Doctrine: command capacity increased.");
        }
        else if (index == 1)
        {
            maxInk += 24f;
            ink = maxInk;
            hud?.ShowHint("Doctrine: ink reserves expanded.");
        }
        else
        {
            globalEffectBonus += 0.12f;
            hud?.ShowHint("Doctrine: all operation effects improved.");
        }
    }

    public void ResetRun()
    {
        foreach (var unit in units)
        {
            if (unit.Body != null) Destroy(unit.Body);
            if (unit.Route != null) Destroy(unit.Route.gameObject);
        }

        foreach (var effect in timedEffects)
        {
            if (effect.Body != null) Destroy(effect.Body);
        }

        units.Clear();
        timedEffects.Clear();
        drawnPath.Clear();
        pokerDrawPile.Clear();
        pokerDiscardPile.Clear();
        for (int i = 0; i < operationMastery.Length; i++) operationMastery[i] = 1f;
        command = maxCommand;
        ink = maxInk;
        round = 1;
        wave = 1;
        waveInRound = 1;
        kills = 0;
        nextTalentKillTarget = 10;
        baseHp = 30;
        activePattern = HandPattern.None;
        activePatternTimer = 0f;
        activePatternDuration = 0f;
        activePatternMultiplier = 1f;
        activePatternFlatBonus = 0f;
        for (int i = 0; i < activePatternCards.Length; i++) activePatternCards[i] = -1;
        globalEffectBonus = 1f;
        enemyGlobalSpeedMultiplier = 1f;
        rewardOpen = false;
        selectedOperationIndex = 0;
        selectedPokerIndex = -1;
        spawnTimer = 1.2f;
        waveTimer = 24f;
        RefillDrawPile();
        DrawPokerHand();
        hud?.Refresh();
    }

    public string CurrentBoostLabel()
    {
        if (selectedPokerIndex >= 0) return pokerDeck[pokerHand[selectedPokerIndex]].Name;
        if (lastSynesthesiaSuit.HasValue) return "Trace " + SuitSymbol(lastSynesthesiaSuit.Value);
        return "Pure order";
    }

    public string SuitRuleText(PokerCard poker)
    {
        return RankName(poker.Rank) + "  " + SuitSymbol(poker.Suit) + "\n" + SuitTargetText(poker.Suit)
            + (poker.Charged ? "\nCharged x2" : "");
    }

    public string PatternHudText()
    {
        if (activePattern == HandPattern.None) return "Sequence: none";
        return "Sequence: " + PatternName(activePattern) + "  " + Mathf.CeilToInt(activePatternTimer) + "s";
    }

    public string TraceHudText()
    {
        var suitText = lastSynesthesiaSuit.HasValue ? SuitSymbol(lastSynesthesiaSuit.Value) : "-";
        return "Trace: " + lastTraceShape + "  Suit: " + suitText;
    }

    void EnsureRuntimeScene()
    {
        if (worldRoot == null) worldRoot = new GameObject("Inkfront Runtime").transform;
        if (unitRoot == null) unitRoot = CreateChild(worldRoot, "Units");
        if (routeRoot == null) routeRoot = CreateChild(worldRoot, "Routes");
        if (effectRoot == null) effectRoot = CreateChild(worldRoot, "Effects");

        if (mainCamera == null)
        {
            mainCamera = Camera.main;
            if (mainCamera == null)
            {
                mainCamera = new GameObject("Main Camera").AddComponent<Camera>();
                mainCamera.tag = "MainCamera";
            }
        }

        ConfigureFallbackCamera();

        ClearLegacyDressing();
        ClearDesertDressing();
        EnsureDesertDressing();
        if (generateFallbackGeometry && GameObject.Find(DesertDressingRootName) == null) CreateFallbackGeometry();
    }

    void ConfigureFallbackCamera()
    {
        mainCamera.transform.position = new Vector3(0f, 13f, 0f);
        mainCamera.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
        mainCamera.orthographic = true;
        mainCamera.orthographicSize = 6.05f;
        mainCamera.clearFlags = CameraClearFlags.SolidColor;
        mainCamera.backgroundColor = new Color(0.78f, 0.62f, 0.48f);
    }

    void BuildPokerDeck()
    {
        pokerDeck.Clear();
        var suits = new[] { PokerSuit.Spades, PokerSuit.Clubs, PokerSuit.Hearts, PokerSuit.Diamonds };
        for (int i = 0; i < suits.Length; i++)
        {
            for (int rank = 1; rank <= 13; rank++)
            {
                pokerDeck.Add(new PokerCard
                {
                    Suit = suits[i],
                    Rank = rank,
                    Name = SuitName(suits[i]) + " " + RankName(rank),
                    ArtPath = CardArtPath(suits[i], rank),
                    Charged = false
                });
            }
        }
    }

    void RefillDrawPile()
    {
        for (int i = 0; i < pokerDeck.Count; i++) pokerDrawPile.Add(i);
        Shuffle(pokerDrawPile);
    }

    void DrawPokerHand()
    {
        for (int i = 0; i < pokerHand.Length; i++) pokerHand[i] = DrawPokerIndex();
    }

    int DrawPokerIndex()
    {
        if (pokerDrawPile.Count == 0)
        {
            pokerDrawPile.AddRange(pokerDiscardPile);
            pokerDiscardPile.Clear();
            Shuffle(pokerDrawPile);
        }

        if (pokerDrawPile.Count == 0) return 0;
        var index = pokerDrawPile[pokerDrawPile.Count - 1];
        pokerDrawPile.RemoveAt(pokerDrawPile.Count - 1);
        return index;
    }

    void Shuffle(List<int> cards)
    {
        for (int i = 0; i < cards.Count; i++)
        {
            var j = Random.Range(i, cards.Count);
            var temp = cards[i];
            cards[i] = cards[j];
            cards[j] = temp;
        }
    }

    void HandleDrawing()
    {
        if (UnityEngine.EventSystems.EventSystem.current != null && UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject())
        {
            if (Input.GetMouseButtonUp(0)) EndDrawing();
            return;
        }

        if (Input.GetMouseButtonDown(0)) BeginDrawing();
        if (drawing && Input.GetMouseButton(0))
        {
            var world = MouseToWorld();
            if (drawnPath.Count == 0 || Vector3.Distance(drawnPath[drawnPath.Count - 1], world) > 0.22f)
            {
                var inkCost = drawnPath.Count == 0 ? 0f : Vector3.Distance(drawnPath[drawnPath.Count - 1], world) * 4f;
                if (ink >= inkCost)
                {
                    ink -= inkCost;
                    drawnPath.Add(world);
                    UpdateActiveInkLinePositions();
                }
            }
        }

        if (Input.GetMouseButtonUp(0)) EndDrawing();
    }

    void BeginDrawing()
    {
        drawing = true;
        drawnPath.Clear();
        var operation = operations[selectedOperationIndex];
        activeInkLine = CreateLine(operation.Name + " Route", operation.Accent, 0.16f);
    }

    void EndDrawing()
    {
        if (!drawing) return;
        drawing = false;
        if (drawnPath.Count < 2)
        {
            if (activeInkLine != null) Destroy(activeInkLine.gameObject);
            return;
        }

        PlaySelectedOperation();
    }

    void PlaySelectedOperation()
    {
        var operation = operations[selectedOperationIndex];
        if (command < operation.Cost)
        {
            hud?.ShowHint("Not enough command.");
            AudioManager.Instance?.PlaySound("Error", 0.6f);
            if (activeInkLine != null) Destroy(activeInkLine.gameObject);
            return;
        }

        var trace = AnalyzeTrace(drawnPath);
        lastTraceShape = trace;
        lastSynesthesiaSuit = null;
        var hasPoker = selectedPokerIndex >= 0 && selectedPokerIndex < pokerHand.Length;
        var multiplier = globalEffectBonus * operationMastery[selectedOperationIndex];
        var flatBonus = 0f;
        var resonance = false;

        if (activePatternTimer > 0f)
        {
            multiplier *= activePatternMultiplier;
            flatBonus += activePatternFlatBonus;
        }

        if (hasPoker)
        {
            var poker = pokerDeck[pokerHand[selectedPokerIndex]];
            flatBonus += poker.Rank;
            resonance = SuitMatchesOperation(poker.Suit, operation.Kind);
            if (resonance) multiplier *= 1.5f;
            if (poker.Charged) multiplier *= 2f;
        }
        else
        {
            var suit = TraceToSuit(trace);
            if (suit.HasValue)
            {
                lastSynesthesiaSuit = suit.Value;
                resonance = SuitMatchesOperation(suit.Value, operation.Kind);
                if (resonance) multiplier *= 1.5f;
                ChargeFirstSuitInHand(suit.Value);
            }
        }

        multiplier *= TacticalDirectiveMultiplier(PathCenter());
        command -= operation.Cost;
        var power = (operation.BasePower + flatBonus) * multiplier;
        var closed = trace == TraceShape.ClosedLoop;

        if (operation.Kind == OperationKind.TacticalDirective && !closed)
        {
            hud?.ShowHint("Tactical Directive needs a closed loop.");
            if (activeInkLine != null) Destroy(activeInkLine.gameObject, 0.6f);
            return;
        }

        if (operation.Kind == OperationKind.Deployment) { SpawnFriendly(drawnPath[0], drawnPath[drawnPath.Count - 1], power); AudioManager.Instance?.PlaySound("Shoot", 0.5f); }
        else if (operation.Kind == OperationKind.OrbitalStrike) { StrikeAlongPath(power, 0.75f + power * 0.01f); AudioManager.Instance?.PlaySound("Explosion", 0.8f); }
        else if (operation.Kind == OperationKind.Fortification) { BuildFortification(power); AudioManager.Instance?.PlaySound("Shoot", 0.4f); }
        else if (operation.Kind == OperationKind.FieldDevice) { BuildFieldDevice(power, closed); AudioManager.Instance?.PlaySound("Shoot", 0.5f); }
        else if (operation.Kind == OperationKind.TacticalDirective) { BuildTacticalDirective(power); AudioManager.Instance?.PlaySound("Shoot", 0.6f); }

        operationMastery[selectedOperationIndex] += 0.02f;
        ConsumePokerIfNeeded(hasPoker);
        hud?.ShowHint((resonance ? "Resonance " : "") + operation.Name + " committed. " + TraceHudText());
    }

    void ConsumePokerIfNeeded(bool hasPoker)
    {
        if (!hasPoker) return;
        var card = pokerDeck[pokerHand[selectedPokerIndex]];
        card.Charged = false;
        pokerDeck[pokerHand[selectedPokerIndex]] = card;
        pokerDiscardPile.Add(pokerHand[selectedPokerIndex]);
        pokerHand[selectedPokerIndex] = DrawPokerIndex();
        selectedPokerIndex = -1;
    }

    void ChargeFirstSuitInHand(PokerSuit suit)
    {
        for (int i = 0; i < pokerHand.Length; i++)
        {
            var card = pokerDeck[pokerHand[i]];
            if (card.Suit != suit) continue;
            card.Charged = true;
            pokerDeck[pokerHand[i]] = card;
            return;
        }
    }

    void SpawnFriendly(Vector3 start, Vector3 target, float power)
    {
        var hp = 10f + power * 0.4f;
        var unit = CreateUnit("Squad", start, true, hp, 1.55f + wave * 0.02f);
        unit.Target = target;
        unit.Route = activeInkLine;
        activeInkLine = null;
        units.Add(unit);
    }

    void StrikeAlongPath(float power, float radius)
    {
        if (activeInkLine != null)
        {
            activeInkLine.startColor = new Color(1f, 0.22f, 0.12f);
            activeInkLine.endColor = new Color(1f, 0.78f, 0.22f);
            Destroy(activeInkLine.gameObject, 0.9f);
            activeInkLine = null;
        }

        var hits = 0;
        for (int i = units.Count - 1; i >= 0; i--)
        {
            var unit = units[i];
            if (unit.Friendly || unit.Body == null) continue;
            if (DistanceToPath(unit.Body.transform.position, drawnPath) < radius)
            {
                hits++;
                DamageUnit(unit, power);
                CreateFlash(unit.Body.transform.position, new Color(1f, 0.45f, 0.12f), 0.5f);
            }
        }

        if (hits == 0) hud?.ShowHint("Orbital strike missed.");
    }

    void BuildFortification(float power)
    {
        var lineVisual = activeInkLine != null ? activeInkLine.gameObject : null;
        for (int i = 0; i < drawnPath.Count; i += 2)
        {
            var barrier = CreateWorldSprite(
                "Ink Fortification",
                DesertRoot + "Tiles/Tiles/tile_0179.png",
                drawnPath[i] + Vector3.up * 0.28f,
                new Vector2(1.1f, 1.1f),
                new Color(0.7f, 1f, 0.72f, 1f),
                30);
            barrier.name = "Ink Fortification";
            barrier.transform.SetParent(effectRoot);
            timedEffects.Add(new TimedEffect { Body = barrier, LineVisual = i == 0 ? lineVisual : null, Kind = OperationKind.Fortification, Timer = Mathf.Max(12f, power), Power = power, Radius = 0.95f });
        }

        if (activeInkLine != null) activeInkLine = null;
    }

    void BuildFieldDevice(float power, bool closed)
    {
        var device = closed
            ? CreateFilledArea("Ink Field Device Area", drawnPath, new Color(1f, 0.82f, 0.12f, 0.28f))
            : CreateWorldSprite(
                "Ink Field Device",
                DesertRoot + "Weapons/Tiles/Yellow/SPR_Tiles_Yellow_1.png",
                PathCenter() + Vector3.up * 0.18f,
                new Vector2(0.95f, 0.95f),
                new Color(1f, 0.9f, 0.35f, 1f),
                35);
        device.name = "Ink Field Device";
        if (!closed)
        {
            device.transform.SetParent(effectRoot);
        }

        timedEffects.Add(new TimedEffect { Body = device, LineVisual = activeInkLine != null ? activeInkLine.gameObject : null, Kind = OperationKind.FieldDevice, Timer = 30f, Power = power, Radius = closed ? 0f : 0.85f, ClosedArea = closed, Path = new List<Vector3>(drawnPath) });
        if (activeInkLine != null) activeInkLine = null;
    }

    void BuildTacticalDirective(float power)
    {
        var directive = CreateFilledArea("Ink Tactical Directive Area", drawnPath, new Color(0.72f, 0.36f, 1f, 0.3f));
        directive.name = "Ink Tactical Directive";
        timedEffects.Add(new TimedEffect { Body = directive, LineVisual = activeInkLine != null ? activeInkLine.gameObject : null, Kind = OperationKind.TacticalDirective, Timer = 10f, Power = 2f, Radius = 0f, ClosedArea = true, Path = new List<Vector3>(drawnPath) });
        if (activeInkLine != null) activeInkLine = null;
    }

    void TickEconomy()
    {
        var regenFactor = activePattern == HandPattern.FullHouse && activePatternTimer > 0f ? 2f : 1f;
        ink = Mathf.Min(maxInk, ink + Time.deltaTime * inkRegen * regenFactor);
        commandRegenBank += Time.deltaTime * commandRegen * regenFactor;
        while (commandRegenBank >= 1f)
        {
            command = Mathf.Min(maxCommand, command + 1);
            commandRegenBank -= 1f;
        }

        if (activePatternTimer > 0f)
        {
            activePatternTimer -= Time.deltaTime;
            if (activePatternTimer <= 0f)
            {
                activePattern = HandPattern.None;
                activePatternDuration = 0f;
                activePatternMultiplier = 1f;
                activePatternFlatBonus = 0f;
                enemyGlobalSpeedMultiplier = 1f;
                for (int i = 0; i < activePatternCards.Length; i++) activePatternCards[i] = -1;
            }
        }
    }

    void TickWaves()
    {
        spawnTimer -= Time.deltaTime;
        waveTimer -= Time.deltaTime;
        if (spawnTimer <= 0f)
        {
            var lane = Random.Range(-2, 3) * 1.7f;
            var hp = 6f + wave * 1.6f + round * 1.2f;
            var unit = CreateUnit("Raider", new Vector3(7.2f, 0.35f, lane), false, hp, 0.75f + wave * 0.05f);
            unit.Target = new Vector3(-7.4f, 0.35f, lane * 0.35f);
            units.Add(unit);
            spawnTimer = Mathf.Max(0.65f, 2.35f - wave * 0.08f);
        }

        if (waveTimer <= 0f)
        {
            wave++;
            waveInRound++;
            waveTimer = 24f;
            if (waveInRound > 10)
            {
                round++;
                waveInRound = 1;
                RefillDrawPile();
                DrawPokerHand();
            }
        }
    }

    void TickEffects()
    {
        for (int i = timedEffects.Count - 1; i >= 0; i--)
        {
            var effect = timedEffects[i];
            effect.Timer -= Time.deltaTime;
            if (effect.Kind == OperationKind.FieldDevice)
            {
                for (int u = units.Count - 1; u >= 0; u--)
                {
                    var unit = units[u];
                    if (unit.Friendly || unit.Body == null) continue;
                    var inside = effect.ClosedArea ? IsPointInsidePath(unit.Body.transform.position, effect.Path) : DistanceToPath(unit.Body.transform.position, effect.Path) < effect.Radius;
                    if (inside) DamageUnit(unit, effect.Power * Time.deltaTime);
                }
            }

            if (effect.Timer <= 0f)
            {
                if (effect.Body != null) Destroy(effect.Body);
                if (effect.LineVisual != null) Destroy(effect.LineVisual);
                timedEffects.RemoveAt(i);
            }
        }
    }

    float TacticalDirectiveMultiplier(Vector3 position)
    {
        var multiplier = 1f;
        foreach (var effect in timedEffects)
        {
            if (effect.Kind != OperationKind.TacticalDirective || effect.Body == null) continue;
            if (effect.Path != null && IsPointInsidePath(position, effect.Path)) multiplier = Mathf.Max(multiplier, effect.Power);
        }

        return multiplier;
    }

    void TickUnits()
    {
        for (int i = units.Count - 1; i >= 0; i--)
        {
            var unit = units[i];
            if (unit.Body == null)
            {
                units.RemoveAt(i);
                continue;
            }

            unit.AttackCooldown = Mathf.Max(0f, unit.AttackCooldown - Time.deltaTime);
            var toTarget = unit.Target - unit.Body.transform.position;
            if (toTarget.magnitude > 0.08f)
            {
                var speedMultiplier = unit.Friendly ? 1f : BarrierSlowMultiplier(unit.Body.transform.position) * enemyGlobalSpeedMultiplier;
                unit.Body.transform.position += toTarget.normalized * unit.Speed * speedMultiplier * Time.deltaTime;
                FaceSpriteAlongX(unit.Body.transform, toTarget.x);
            }

            for (int j = units.Count - 1; j >= 0; j--)
            {
                if (j == i || units[j].Friendly == unit.Friendly || units[j].Body == null) continue;
                if (unit.AttackCooldown <= 0f && Vector3.Distance(unit.Body.transform.position, units[j].Body.transform.position) < 0.58f)
                {
                    unit.AttackCooldown = 0.35f;
                    DamageUnit(unit, 1f);
                    DamageUnit(units[j], 1f);
                    CreateFlash((unit.Body.transform.position + units[j].Body.transform.position) * 0.5f, Color.white, 0.18f);
                    break;
                }
            }

            units[i] = unit;
            if (!unit.Friendly && unit.Body.transform.position.x < -6.95f)
                {
                    baseHp -= 1;
                    AudioManager.Instance?.PlaySound("Hurt", 0.7f);
                    DestroyUnit(unit);
                    units.RemoveAt(i);
                    if (baseHp <= 0)
                    {
                        AudioManager.Instance?.PlaySound("Lose", 0.8f);
                        ResetRun();
                        hud?.ShowHint("Base lost. Run restarted.");
                    }
                }
        }
    }

    float BarrierSlowMultiplier(Vector3 position)
    {
        var multiplier = 1f;
        foreach (var effect in timedEffects)
        {
            if (effect.Kind != OperationKind.Fortification || effect.Body == null) continue;
            if (Vector3.Distance(position, effect.Body.transform.position) < effect.Radius) multiplier = Mathf.Min(multiplier, 0.28f);
        }

        return multiplier;
    }

    void DamageUnit(Unit unit, float amount)
    {
        if (unit.Body == null) return;
        unit.Hp -= amount;
        AudioManager.Instance?.PlaySound("Hurt", 0.4f, Random.Range(0.9f, 1.1f));
        var renderer = unit.Body.GetComponent<SpriteRenderer>();
        if (renderer != null)
        {
            renderer.color = unit.Friendly ? new Color(0.72f, 0.95f, 1f, 1f) : new Color(1f, 0.58f, 0.42f, 1f);
        }

        if (unit.Hp <= 0f)
        {
            AudioManager.Instance?.PlaySound("Explosion", 0.6f);
            if (!unit.Friendly)
            {
                kills++;
                if (kills >= nextTalentKillTarget)
                {
                    rewardOpen = true;
                    nextTalentKillTarget += 10 + wave;
                    hud?.ShowHint("Doctrine choice ready: use buttons 1/2/3 in HUD.");
                }
            }

            DestroyUnit(unit);
        }
    }

    void DestroyUnit(Unit unit)
    {
        if (unit.Body == null) return;
        CreateFlash(unit.Body.transform.position, unit.Friendly ? Color.cyan : Color.red, 0.32f);
        Destroy(unit.Body);
        if (unit.Route != null) Destroy(unit.Route.gameObject, 0.8f);
    }

    Unit CreateUnit(string name, Vector3 position, bool friendly, float hp, float speed)
    {
        var body = CreateWorldSprite(
            friendly ? name : "Enemy " + name,
            friendly ? DesertRoot + "Players/Tiles/tile_0004.png" : DesertRoot + "Enemies/Tiles/Yellow/SPR_Player_Yellow_1.png",
            position,
            friendly ? new Vector2(0.95f, 0.95f) : new Vector2(1f, 1f),
            friendly ? Color.white : new Color(1f, 0.88f, 0.72f, 1f),
            friendly ? 50 : 48);
        body.name = friendly ? name : "Enemy " + name;
        body.transform.SetParent(unitRoot);
        return new Unit { Body = body, Friendly = friendly, Hp = hp, MaxHp = hp, Speed = speed, Target = friendly ? new Vector3(7f, 0.35f, 0f) : new Vector3(-7f, 0.35f, 0f) };
    }

    TraceShape AnalyzeTrace(List<Vector3> path)
    {
        var length = PathLength(path);
        if (length <= 0.01f) return TraceShape.Unknown;
        var closeDistance = Vector3.Distance(path[0], path[path.Count - 1]);
        var area = Mathf.Abs(SignedAreaXZ(path));
        if (closeDistance < length * 0.15f && area > 1.2f) return TraceShape.ClosedLoop;

        var sharpTurns = 0;
        var totalTurn = 0f;
        for (int i = 1; i < path.Count - 1; i++)
        {
            var a = (path[i] - path[i - 1]).normalized;
            var b = (path[i + 1] - path[i]).normalized;
            var angle = Vector3.Angle(a, b);
            totalTurn += angle;
            if (angle > 100f) sharpTurns++;
        }

        if (sharpTurns >= 3) return TraceShape.Zigzag;
        var directness = Vector3.Distance(path[0], path[path.Count - 1]) / length;
        if (directness > 0.9f && length > 4.8f) return TraceShape.Straight;
        if (totalTurn > 24f) return TraceShape.Arc;
        return TraceShape.Unknown;
    }

    PokerSuit? TraceToSuit(TraceShape shape)
    {
        if (shape == TraceShape.ClosedLoop) return PokerSuit.Diamonds;
        if (shape == TraceShape.Zigzag) return PokerSuit.Clubs;
        if (shape == TraceShape.Straight) return PokerSuit.Spades;
        if (shape == TraceShape.Arc) return PokerSuit.Hearts;
        return null;
    }

    PatternResult EvaluateHandPattern()
    {
        var ranks = new List<int>();
        var suit = pokerDeck[pokerHand[0]].Suit;
        var flush = true;
        var counts = new Dictionary<int, int>();
        var sum = 0;
        for (int i = 0; i < pokerHand.Length; i++)
        {
            var card = pokerDeck[pokerHand[i]];
            ranks.Add(card.Rank);
            sum += card.Rank;
            if (card.Suit != suit) flush = false;
            counts[card.Rank] = counts.ContainsKey(card.Rank) ? counts[card.Rank] + 1 : 1;
        }

        ranks.Sort();
        var straight = true;
        for (int i = 1; i < ranks.Count; i++) straight &= ranks[i] == ranks[0] + i;

        var pairs = 0;
        var three = false;
        foreach (var item in counts)
        {
            if (item.Value == 2) pairs++;
            if (item.Value == 3) three = true;
        }

        var pattern = HandPattern.None;
        if (straight && flush) pattern = HandPattern.StraightFlush;
        else if (three && pairs == 1) pattern = HandPattern.FullHouse;
        else if (flush) pattern = HandPattern.Flush;
        else if (straight) pattern = HandPattern.Straight;
        else if (three) pattern = HandPattern.ThreeKind;
        else if (pairs >= 2) pattern = HandPattern.TwoPair;
        else if (pairs == 1) pattern = HandPattern.Pair;

        var multiplier = pattern == HandPattern.Pair ? 1.2f : pattern == HandPattern.TwoPair || pattern == HandPattern.ThreeKind ? 1.5f : pattern == HandPattern.None ? 1f : 3f;
        var average = sum / 5f;
        var duration = average <= 5f ? 8f : average <= 10f ? 10f : 15f;
        return new PatternResult { Pattern = pattern, Sum = sum, Multiplier = multiplier, Duration = duration };
    }

    struct PatternResult
    {
        public HandPattern Pattern;
        public int Sum;
        public float Multiplier;
        public float Duration;
    }

    bool SuitMatchesOperation(PokerSuit suit, OperationKind kind)
    {
        return (suit == PokerSuit.Spades && kind == OperationKind.Deployment)
            || (suit == PokerSuit.Clubs && kind == OperationKind.OrbitalStrike)
            || (suit == PokerSuit.Hearts && kind == OperationKind.Fortification)
            || (suit == PokerSuit.Diamonds && kind == OperationKind.FieldDevice);
    }

    string SuitTargetText(PokerSuit suit)
    {
        if (suit == PokerSuit.Spades) return "Resonates with Troop Deployment";
        if (suit == PokerSuit.Clubs) return "Resonates with Orbital Strike";
        if (suit == PokerSuit.Hearts) return "Resonates with Fortification";
        return "Resonates with Field Device";
    }

    string SuitName(PokerSuit suit)
    {
        if (suit == PokerSuit.Spades) return "Spade";
        if (suit == PokerSuit.Clubs) return "Club";
        if (suit == PokerSuit.Hearts) return "Heart";
        return "Diamond";
    }

    string SuitSymbol(PokerSuit suit)
    {
        if (suit == PokerSuit.Spades) return "Spades";
        if (suit == PokerSuit.Clubs) return "Clubs";
        if (suit == PokerSuit.Hearts) return "Hearts";
        return "Diamonds";
    }

    string RankName(int rank)
    {
        if (rank == 1) return "A";
        if (rank == 11) return "J";
        if (rank == 12) return "Q";
        if (rank == 13) return "K";
        return rank.ToString();
    }

    string PatternName(HandPattern pattern)
    {
        if (pattern == HandPattern.Pair) return "Pair";
        if (pattern == HandPattern.TwoPair) return "Two Pair";
        if (pattern == HandPattern.ThreeKind) return "Three of a Kind";
        if (pattern == HandPattern.Straight) return "Straight";
        if (pattern == HandPattern.Flush) return "Flush";
        if (pattern == HandPattern.FullHouse) return "Full House";
        if (pattern == HandPattern.StraightFlush) return "Straight Flush";
        return "None";
    }

    string CardArtPath(PokerSuit suit, int rank)
    {
        var suitName = suit == PokerSuit.Spades ? "spades" : suit == PokerSuit.Clubs ? "clubs" : suit == PokerSuit.Hearts ? "hearts" : "diamonds";
        var rankName = rank == 1 ? "A" : rank == 11 ? "J" : rank == 12 ? "Q" : rank == 13 ? "K" : rank.ToString("00");
        return "Assets/2D/kenney_playing-cards-pack/PNG/Cards (medium)/card_" + suitName + "_" + rankName + ".png";
    }

    Vector3 MouseToWorld()
    {
        var ray = mainCamera.ScreenPointToRay(Input.mousePosition);
        var plane = new Plane(Vector3.up, Vector3.zero);
        if (plane.Raycast(ray, out var enter))
        {
            var point = ray.GetPoint(enter);
            point.x = Mathf.Clamp(point.x, -8f, 8f);
            point.z = Mathf.Clamp(point.z, -5.2f, 5.2f);
            point.y = GameplayPlaneY;
            return point;
        }

        return Vector3.zero;
    }

    float PathLength(List<Vector3> path)
    {
        var length = 0f;
        for (int i = 1; i < path.Count; i++) length += Vector3.Distance(path[i - 1], path[i]);
        return length;
    }

    float SignedAreaXZ(List<Vector3> path)
    {
        var area = 0f;
        for (int i = 0; i < path.Count; i++)
        {
            var j = (i + 1) % path.Count;
            area += path[i].x * path[j].z - path[j].x * path[i].z;
        }

        return area * 0.5f;
    }

    Vector3 PathCenter()
    {
        var center = Vector3.zero;
        foreach (var point in drawnPath) center += point;
        return drawnPath.Count == 0 ? Vector3.zero : center / drawnPath.Count;
    }

    float DistanceToPath(Vector3 point, List<Vector3> path)
    {
        var best = float.MaxValue;
        for (int i = 1; i < path.Count; i++) best = Mathf.Min(best, DistanceToSegment(point, path[i - 1], path[i]));
        return best;
    }

    float DistanceToSegment(Vector3 point, Vector3 a, Vector3 b)
    {
        var ab = b - a;
        var t = Mathf.Clamp01(Vector3.Dot(point - a, ab) / Mathf.Max(0.001f, Vector3.Dot(ab, ab)));
        return Vector3.Distance(point, a + ab * t);
    }

    bool IsPointInsidePath(Vector3 point, List<Vector3> path)
    {
        if (path == null || path.Count < 3) return false;

        var inside = false;
        for (int i = 0, j = path.Count - 1; i < path.Count; j = i++)
        {
            var pi = path[i];
            var pj = path[j];
            var crosses = (pi.z > point.z) != (pj.z > point.z);
            if (!crosses) continue;

            var xAtZ = (pj.x - pi.x) * (point.z - pi.z) / Mathf.Max(0.0001f, pj.z - pi.z) + pi.x;
            if (point.x < xAtZ) inside = !inside;
        }

        return inside;
    }

    GameObject CreateFilledArea(string name, List<Vector3> path, Color color)
    {
        var obj = new GameObject(name);
        obj.transform.SetParent(effectRoot);

        var meshFilter = obj.AddComponent<MeshFilter>();
        var meshRenderer = obj.AddComponent<MeshRenderer>();
        meshFilter.mesh = BuildAreaMesh(path);
        meshRenderer.material = CreateAreaMaterial(color);
        return obj;
    }

    Mesh BuildAreaMesh(List<Vector3> path)
    {
        var mesh = new Mesh();
        if (path == null || path.Count < 3)
        {
            return mesh;
        }

        var cleaned = new List<Vector3>();
        for (int i = 0; i < path.Count; i++)
        {
            if (cleaned.Count == 0 || Vector3.Distance(cleaned[cleaned.Count - 1], path[i]) > 0.12f)
            {
                cleaned.Add(path[i]);
            }
        }

        if (cleaned.Count > 2 && Vector3.Distance(cleaned[0], cleaned[cleaned.Count - 1]) < 0.24f)
        {
            cleaned.RemoveAt(cleaned.Count - 1);
        }

        var vertices = new Vector3[cleaned.Count + 1];
        vertices[0] = PathCenter() + Vector3.up * AreaFillVisualYOffset;
        for (int i = 0; i < cleaned.Count; i++)
        {
            vertices[i + 1] = new Vector3(cleaned[i].x, GameplayPlaneY + AreaFillVisualYOffset, cleaned[i].z);
        }

        var triangles = new int[cleaned.Count * 3];
        for (int i = 0; i < cleaned.Count; i++)
        {
            var offset = i * 3;
            triangles[offset] = 0;
            triangles[offset + 1] = i + 1;
            triangles[offset + 2] = i == cleaned.Count - 1 ? 1 : i + 2;
        }

        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.RecalculateBounds();
        mesh.RecalculateNormals();
        return mesh;
    }

    Material CreateAreaMaterial(Color color)
    {
        var material = new Material(Shader.Find("Sprites/Default"));
        material.color = color;
        material.renderQueue = 3000;
        return material;
    }

    LineRenderer CreateLine(string name, Color color, float width)
    {
        var obj = new GameObject(name);
        obj.transform.SetParent(routeRoot);
        var line = obj.AddComponent<LineRenderer>();
        line.material = new Material(Shader.Find("Sprites/Default"));
        line.material.renderQueue = 5000;
        line.startColor = color;
        line.endColor = color;
        line.startWidth = width;
        line.endWidth = width;
        line.useWorldSpace = true;
        line.alignment = LineAlignment.View;
        line.numCornerVertices = 6;
        line.numCapVertices = 6;
        line.sortingOrder = 80;
        line.positionCount = 0;
        return line;
    }

    void UpdateActiveInkLinePositions()
    {
        if (activeInkLine == null) return;
        var visualPath = new Vector3[drawnPath.Count];
        for (int i = 0; i < drawnPath.Count; i++) visualPath[i] = drawnPath[i] + Vector3.up * InkLineVisualYOffset;
        activeInkLine.positionCount = visualPath.Length;
        activeInkLine.SetPositions(visualPath);
    }

    void CreateFlash(Vector3 position, Color color, float scale)
    {
        var flash = CreateWorldSprite(
            "Hit Flash",
            DesertRoot + "Weapons/Tiles/Reticles/SPR_Tiles_Reticles_4.png",
            position + Vector3.up * 0.2f,
            Vector2.one * Mathf.Max(0.55f, scale * 2.2f),
            color,
            90);
        flash.transform.SetParent(effectRoot, true);
        Destroy(flash, 0.22f);
    }

    void CreateFallbackGeometry()
    {
        EnsureDesertDressing();
    }

    void ClearLegacyDressing()
    {
        var legacy = GameObject.Find(LegacyDressingRootName);
        if (legacy != null)
        {
            Destroy(legacy);
        }
    }

    void ClearDesertDressing()
    {
        var existing = GameObject.Find(DesertDressingRootName);
        if (existing != null)
        {
            if (Application.isPlaying)
            {
                existing.name = "Old " + DesertDressingRootName;
                Destroy(existing);
            }
            else
            {
                DestroyImmediate(existing);
            }
        }
    }

    void EnsureDesertDressing()
    {
        if (GameObject.Find(DesertDressingRootName) != null) return;

        var root = new GameObject(DesertDressingRootName).transform;
        root.SetParent(worldRoot, false);

        for (int x = -12; x <= 12; x++)
        {
            for (int z = -7; z <= 7; z++)
            {
                var id = SandTileId(x, z);
                CreateWorldSprite("Sand Tile", TilePath(id), new Vector3(x, 0f, z), Vector2.one * 1.02f, Color.white, -30).transform.SetParent(root, true);
            }
        }

        BuildCompound(root, "Alliance Compound", -10, -7, -4, 4, new[] { 1, 2, 19, 20 }, new Color(0.9f, 0.84f, 1f, 1f));
        BuildCompound(root, "Raider Compound", 7, 10, -4, 4, new[] { 10, 11, 12, 28 }, new Color(0.94f, 0.95f, 1f, 1f));
        BuildBorder(root);
        BuildRoad(root);

        CreateBase("Alliance Bunker", new Vector3(-8.6f, 0.08f, 0f), new Color(0.82f, 0.95f, 1f, 1f)).transform.SetParent(root, true);
        CreateBase("Raider Outpost", new Vector3(8.6f, 0.08f, 0f), new Color(1f, 0.74f, 0.62f, 1f)).transform.SetParent(root, true);

        for (int z = -3; z <= 3; z += 3)
        {
            CreateWorldSprite("Blue Cover", TilePath(167), new Vector3(-5.6f, 0.05f, z), Vector2.one, Color.white, -10).transform.SetParent(root, true);
            CreateWorldSprite("Red Cover", TilePath(172), new Vector3(5.6f, 0.05f, z), Vector2.one, Color.white, -10).transform.SetParent(root, true);
        }

        var props = new[]
        {
            new Vector3(-11f, 0.06f, -6f), new Vector3(-6.4f, 0.06f, 5.4f),
            new Vector3(6.4f, 0.06f, -5.4f), new Vector3(11f, 0.06f, 6f)
        };

        for (int i = 0; i < props.Length; i++)
        {
            var path = TilePath(i % 3 == 0 ? 99 : i % 3 == 1 ? 105 : 42);
            CreateWorldSprite("Desert Prop", path, props[i], Vector2.one * 1.05f, Color.white, -8).transform.SetParent(root, true);
        }
    }

    GameObject CreateBase(string name, Vector3 position, Color color)
    {
        return CreateWorldSprite(name, TilePath(151), position, new Vector2(1.8f, 2.6f), color, -5);
    }

    void BuildRoad(Transform root)
    {
        for (int z = -7; z <= 7; z++)
        {
            CreateWorldSprite("Center Road", TilePath(11), new Vector3(-1f, 0.025f, z), Vector2.one * 1.05f, Color.white, -18).transform.SetParent(root, true);
            CreateWorldSprite("Center Road", TilePath(12), new Vector3(0f, 0.025f, z), Vector2.one * 1.05f, Color.white, -18).transform.SetParent(root, true);
            CreateWorldSprite("Center Road", TilePath(13), new Vector3(1f, 0.025f, z), Vector2.one * 1.05f, Color.white, -18).transform.SetParent(root, true);
        }

        for (int x = -6; x <= 6; x++)
        {
            if (Mathf.Abs(x) <= 1) continue;
            CreateWorldSprite("Cross Lane", TilePath(20), new Vector3(x, 0.02f, 0f), Vector2.one * 1.04f, Color.white, -19).transform.SetParent(root, true);
        }
    }

    void BuildCompound(Transform root, string name, int minX, int maxX, int minZ, int maxZ, int[] tileIds, Color tint)
    {
        for (var x = minX; x <= maxX; x++)
        {
            for (var z = minZ; z <= maxZ; z++)
            {
                var edge = x == minX || x == maxX || z == minZ || z == maxZ;
                var id = edge ? tileIds[0] : tileIds[Mathf.Abs((x + z) % tileIds.Length)];
                CreateWorldSprite(name, TilePath(id), new Vector3(x, 0.015f, z), Vector2.one * 1.03f, tint, edge ? -21 : -22).transform.SetParent(root, true);
            }
        }
    }

    void BuildBorder(Transform root)
    {
        for (int x = -12; x <= 12; x++)
        {
            CreateWorldSprite("North Border", TilePath(20), new Vector3(x, 0.01f, 7f), Vector2.one * 1.03f, new Color(0.94f, 0.82f, 0.68f, 1f), -23).transform.SetParent(root, true);
            CreateWorldSprite("South Border", TilePath(20), new Vector3(x, 0.01f, -7f), Vector2.one * 1.03f, new Color(0.94f, 0.82f, 0.68f, 1f), -23).transform.SetParent(root, true);
        }
    }

    int SandTileId(int x, int z)
    {
        if ((x * 11 + z * 7) % 17 == 0) return 21;
        if ((x + z) % 11 == 0) return 22;
        return 19;
    }

    string TilePath(int oneBasedTileId)
    {
        return DesertRoot + "Tiles/Tiles/tile_" + Mathf.Max(0, oneBasedTileId - 1).ToString("0000") + ".png";
    }

    GameObject CreateWorldSprite(string name, string path, Vector3 position, Vector2 size, Color tint, int sortingOrder)
    {
        var obj = new GameObject(name);
        obj.transform.position = position;
        obj.transform.rotation = Quaternion.Euler(90f, 0f, 0f);

        var renderer = obj.AddComponent<SpriteRenderer>();
        renderer.sprite = LoadSprite(path, tint);
        renderer.color = tint;
        renderer.sortingOrder = sortingOrder;

        if (renderer.sprite != null)
        {
            var spriteSize = renderer.sprite.bounds.size;
            obj.transform.localScale = new Vector3(
                spriteSize.x > 0f ? size.x / spriteSize.x : 1f,
                spriteSize.y > 0f ? size.y / spriteSize.y : 1f,
                1f);
        }

        return obj;
    }

    void FaceSpriteAlongX(Transform spriteTransform, float xDirection)
    {
        var scale = spriteTransform.localScale;
        if (Mathf.Abs(xDirection) > 0.01f)
        {
            scale.x = Mathf.Abs(scale.x) * (xDirection < 0f ? -1f : 1f);
            spriteTransform.localScale = scale;
        }
    }

    Sprite LoadSprite(string path, Color fallbackColor)
    {
        var resourceKey = ResourceKeyFor(path);
        if (!string.IsNullOrEmpty(resourceKey))
        {
            var resourceTexture = Resources.Load<Texture2D>(resourceKey);
            if (resourceTexture != null)
            {
                return Sprite.Create(resourceTexture, new Rect(0f, 0f, resourceTexture.width, resourceTexture.height), new Vector2(0.5f, 0.5f), SpritePixelsPerUnit);
            }
        }

#if UNITY_EDITOR
        var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        if (texture != null)
        {
            return Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), new Vector2(0.5f, 0.5f), SpritePixelsPerUnit);
        }
#endif
        var fallback = new Texture2D(1, 1, TextureFormat.RGBA32, false);
        fallback.SetPixel(0, 0, fallbackColor);
        fallback.Apply();
        return Sprite.Create(fallback, new Rect(0f, 0f, 1f, 1f), new Vector2(0.5f, 0.5f), 1f);
    }

    string ResourceKeyFor(string path)
    {
        var marker = "Tiles/Tiles/tile_";
        var markerIndex = path.IndexOf(marker);
        if (markerIndex >= 0 && path.EndsWith(".png"))
        {
            var tileName = path.Substring(markerIndex + "Tiles/Tiles/".Length, 9);
            return "DesertShooterRuntime/" + tileName;
        }

        if (path.EndsWith("Players/Tiles/tile_0004.png")) return "DesertShooterRuntime/players_tile_0004";
        if (path.EndsWith("Enemies/Tiles/Yellow/SPR_Player_Yellow_1.png")) return "DesertShooterRuntime/enemy_yellow_1";
        if (path.EndsWith("Weapons/Tiles/Yellow/SPR_Tiles_Yellow_1.png")) return "DesertShooterRuntime/weapon_yellow_1";
        if (path.EndsWith("Weapons/Tiles/Reticles/SPR_Tiles_Reticles_4.png")) return "DesertShooterRuntime/reticle_4";
        return null;
    }

    Transform CreateChild(Transform parent, string name)
    {
        var child = new GameObject(name).transform;
        child.SetParent(parent);
        return child;
    }
}
