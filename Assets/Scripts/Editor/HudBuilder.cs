using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Builds the HUD: the hope bar, the tutorial's keys box, the black of the closed eyes, the opening film's screen
/// and the hero's thoughts. The HUD only listens to the game's events. The game doesn't know it exists.
/// </summary>
public static class HudBuilder
{
    // The HUD is laid out for this screen size and scales with the real screen.
    private static readonly Vector2 ReferenceScreen = new Vector2(1920f, 1080f);

    private static readonly Color TextColor = new Color(0.86f, 0.84f, 0.78f);
    private static readonly Color QuietTextColor = new Color(0.86f, 0.84f, 0.78f, 0.6f);
    private static readonly Color HopeColor = new Color(0.95f, 0.78f, 0.45f);
    private static readonly Color PanelColor = new Color(0f, 0f, 0f, 0.6f);

    // Anchors: (0,0) is the bottom left of the screen and (1,1) the top right.
    private static readonly Vector2 TopLeft = new Vector2(0f, 1f);
    private static readonly Vector2 Center = new Vector2(0.5f, 0.5f);
    private static readonly Vector2 BottomCenter = new Vector2(0.5f, 0f);
    private static readonly Vector2 BottomLeft = new Vector2(0f, 0f);
    private static readonly Vector2 MiddleLeft = new Vector2(0f, 0.5f);
    private static readonly Vector2 TopCenter = new Vector2(0.5f, 1f);
    private static readonly Vector2 TopRight = new Vector2(1f, 1f);

    // The lamp's battery is a cold white, so it doesn't look like hope.
    private static readonly Color BatteryColor = new Color(0.8f, 0.85f, 0.9f);

    // How long a level's caption stays, and the thought after being caught, in seconds.
    private const float CaptionSeconds = 4f;
    private const float CaughtThoughtSeconds = 4f;
    private const float StoryThoughtSeconds = 8f;
    // The short thoughts of the tutorial (the water was taken, the hero was caught) stay a little longer.
    private const float TutorialThoughtSeconds = 5f;

    // The fonts and the pictures of the HUD, in the Resources folder.
    private const string ThoughtFontPath = "Fonts/CourierPrime";
    private const string TitleFontPath = "Fonts/CrimsonText";
    // The font of the verses. The other fonts have no Hebrew letters.
    private const string HebrewFontPath = "Fonts/DavidLibre";
    // The line of keys at the bottom of a level's screen.
    private const string KeysWithoutLamp = "E  use      J  journal      ESC  pause";
    private const string KeysWithLamp = "E  use      F  lamp      J  journal      ESC  pause";
    private const string KeysWithBlanket = "E  use      Q  blanket      R  eat      J  journal      ESC  pause";
    private const string BarBackPath = "UI/BarBack";
    private const string BarFillPath = "UI/BarFill";
    private const string ChevronPath = "UI/Chevron";

    // The canvas follows the screen's width and its height equally: half way between the two.
    private const float MatchWidthAndHeight = 0.5f;

    // The hope bar in the top left corner, and under it the line that says why the hope just changed.
    private static readonly Vector2 HopeBarPosition = new Vector2(40f, -40f);
    private static readonly Vector2 HopeBarSize = new Vector2(360f, 22f);
    private static readonly Vector2 HopeReasonPosition = new Vector2(40f, -74f);
    private static readonly Vector2 HopeReasonSize = new Vector2(700f, 34f);
    private const int HopeReasonFontSize = 22;

    // The lamp's battery: a small bar under the hope's reason, with the state of the lamp to its right.
    private static readonly Vector2 BatteryBarPosition = new Vector2(40f, -118f);
    // Under the battery: a level can have both.
    private static readonly Vector2 HungerBarPosition = new Vector2(40f, -150f);
    // Under the hunger bar: what the eating key does now.
    private static readonly Vector2 EatingHintPosition = new Vector2(40f, -176f);
    private static readonly Vector2 EatingHintSize = new Vector2(460f, 32f);
    private const int EatingHintFontSize = 24;
    // Under the eating key: the guard who comes to the cell. The warning is the light red of the map simulation.
    private static readonly Vector2 CellCheckPosition = new Vector2(40f, -214f);
    private static readonly Vector2 CellCheckSize = new Vector2(900f, 34f);
    private const int CellCheckFontSize = 26;
    private static readonly Color CheckWarningColor = new Color(1f, 0.54f, 0.44f);
    private static readonly Vector2 BatteryBarSize = new Vector2(220f, 14f);
    private static readonly Vector2 BatteryLabelPosition = new Vector2(232f, 6f);
    private static readonly Vector2 BatteryLabelSize = new Vector2(460f, 26f);
    private const int BatteryLabelFontSize = 20;

    // A short line in the top right corner that reminds him of the journal, where the tasks are.
    private static readonly Vector2 JournalNewsPosition = new Vector2(-40f, -36f);
    private static readonly Vector2 JournalNewsSize = new Vector2(800f, 40f);
    private const int JournalNewsFontSize = 26;
    private const float JournalNewsSeconds = 5f;
    private const float FirstJournalNewsSeconds = 10f;

    // The line of keys in the bottom left corner of a level.
    private static readonly Vector2 KeysLinePosition = new Vector2(40f, 36f);
    private static readonly Vector2 KeysLineSize = new Vector2(900f, 30f);
    private const int KeysLineFontSize = 20;

    // The words of the action key above the thoughts, and under them the bar that fills while the key is held.
    private static readonly Vector2 PromptPosition = new Vector2(0f, 330f);
    private static readonly Vector2 BlanketPromptPosition = new Vector2(0f, 410f);
    private const string BlanketKey = "Q   ";
    private static readonly Vector2 PromptSize = new Vector2(900f, 70f);
    private static readonly Vector2 PromptWordsPosition = new Vector2(0f, 26f);
    private static readonly Vector2 PromptWordsSize = new Vector2(900f, 40f);
    private const int PromptFontSize = 28;
    private static readonly Vector2 PromptBarSize = new Vector2(300f, 12f);

    // The thought line at the bottom of the screen. A level's thoughts are longer, so its line has more room.
    private static readonly Vector2 ThoughtLinePosition = new Vector2(0f, 150f);
    private static readonly Vector2 TutorialThoughtLineSize = new Vector2(1400f, 130f);
    private static readonly Vector2 LevelThoughtLineSize = new Vector2(1500f, 170f);
    private const int ThoughtFontSize = 32;
    // A soft dark copy of the letters, a little to the right and down, keeps them readable over a bright wall.
    private static readonly Color ThoughtShadowColor = new Color(0f, 0f, 0f, 0.85f);
    private static readonly Vector2 ThoughtShadowDistance = new Vector2(2f, -2f);

    // The level's caption ("Day 23"), big, at the top of the screen.
    private static readonly Vector2 CaptionPosition = new Vector2(0f, -120f);
    private static readonly Vector2 CaptionSize = new Vector2(1400f, 110f);
    private const int CaptionFontSize = 72;

    // The line at the bottom that offers to go on after the stage is won.
    private static readonly Vector2 NextHintPosition = new Vector2(0f, 70f);
    private static readonly Vector2 NextHintSize = new Vector2(800f, 40f);
    private const int NextHintFontSize = 24;

    // The danger edges are a dark red that starts see-through. DangerVignette raises its alpha.
    private static readonly Color DangerEdgesColor = new Color(0.12f, 0f, 0f, 0f);
    // In a level the edges are red.
    private static readonly Color SeenEdgesColor = new Color(0.753f, 0.11f, 0.063f, 0f);
    // Two copies of the dark-edges picture, one over the other, make the edges of the narrow view fully black.
    private const int TunnelEdgeCopies = 2;

    // A marker on the screen: a small arrow.
    private static readonly Vector2 MarkerSize = new Vector2(120f, 90f);
    private static readonly Vector2 MarkerArrowPosition = new Vector2(0f, 14f);
    private static readonly Vector2 MarkerArrowSize = new Vector2(46f, 46f);

    // The black screen between the frozen days: the day's title, and a smaller line under it.
    private static readonly Vector2 DayTitlePosition = new Vector2(0f, 60f);
    private static readonly Vector2 DayTitleSize = new Vector2(900f, 130f);
    private const int DayTitleFontSize = 86;
    private static readonly Vector2 StageNamePosition = new Vector2(0f, -30f);
    private static readonly Vector2 StageNameSize = new Vector2(900f, 50f);
    private const int StageNameFontSize = 26;
    // The text's color with no alpha: both lines start invisible.
    private static readonly Color HiddenTextColor = new Color(0.86f, 0.84f, 0.78f, 0f);

    // The tutorial's keys box in the bottom left corner: a small arrow that moves, and the keys to its right.
    private static readonly Vector2 KeysBoxPosition = new Vector2(40f, 40f);
    private static readonly Vector2 KeysBoxSize = new Vector2(760f, 64f);
    private static readonly Vector2 MovingArrowPosition = new Vector2(18f, 0f);
    private static readonly Vector2 MovingArrowSize = new Vector2(28f, 28f);
    private static readonly Vector2 KeysBoxTextPosition = new Vector2(70f, 0f);
    private static readonly Vector2 KeysBoxTextSize = new Vector2(680f, 50f);
    private const int KeysBoxFontSize = 26;

    public static void Build(GameObject game, GameObject hero, TutorialDirector director, OpeningFilm film, DangerMeter danger, FrozenDays days)
    {
        Hope hope = hero.GetComponent<Hope>();
        GameObject hud = NewCanvas();
        Font thoughtFont = ThoughtFont;
        Font titleFont = TitleFont;

        // The order here is the drawing order: what is created later is drawn on top.
        // The eyes' black and the opening cover the game's HUD, and the thoughts are above everything.
        BuildDangerEdges(hud, danger, GameAssets.VignetteSprite, DangerEdgesColor);
        BuildTunnelVision(hud, hope);
        BuildHopeBar(hud.transform, hope);
        Text reasonText = AddText(hud.transform, "Hope Reason", TopLeft, HopeReasonPosition, HopeReasonSize, thoughtFont, HopeReasonFontSize, TextAnchor.MiddleLeft);
        reasonText.color = HopeColor;
        ThoughtLine reason = reasonText.gameObject.AddComponent<ThoughtLine>();
        SetupTools.SetField(reason, "text", reasonText);
        BuildTargetMarker(hud, "Target Marker", director, hero.transform);
        GameObject keysBox = BuildKeysBox(hud.transform, thoughtFont, out Text keysText, out RectTransform movingArrow);
        BuildPrompt(hud, hero.GetComponent<Interactor>(), thoughtFont);
        BuildEyes(hud, null);
        OpeningBuilder.Build(hud, film, titleFont, thoughtFont);
        FrozenDaysView daysView = BuildDayScreen(hud, days, titleFont, thoughtFont);
        // After the tutorial the game goes on to the first level.
        BuildNextSceneHint(hud, game, thoughtFont, "Enter   continue to day 23", GameAssets.Levels[0].sceneName, false);

        Text thoughtText = AddText(hud.transform, "Thought", BottomCenter, ThoughtLinePosition, TutorialThoughtLineSize, thoughtFont, ThoughtFontSize, TextAnchor.MiddleCenter);
        // A soft dark copy behind the letters keeps them readable over a bright wall.
        Shadow shadow = thoughtText.gameObject.AddComponent<Shadow>();
        shadow.effectColor = ThoughtShadowColor;
        shadow.effectDistance = ThoughtShadowDistance;
        ThoughtLine thoughts = hud.AddComponent<ThoughtLine>();
        SetupTools.SetField(thoughts, "text", thoughtText);
        AddThought(hud, thoughts, GameAssets.BottlePicked, "Water. Back to the mattress.", TutorialThoughtSeconds);
        AddThought(hud, thoughts, GameAssets.PlayerCaught, "Back in the cell. Whatever I carried is gone.", TutorialThoughtSeconds);
        AddThought(hud, thoughts, GameAssets.LevelWon, "Water. Day 5 is over, and I am still here.\nEighteen days later...", StoryThoughtSeconds);

        SetupTools.SetField(daysView, "thoughts", thoughts);
        SetupTools.SetField(daysView, "reason", reason);
        SetupTools.SetField(daysView, "keysBox", keysBox);
        SetupTools.SetField(daysView, "keysText", keysText);

        TutorialHint hint = hud.AddComponent<TutorialHint>();
        SetupTools.SetField(hint, "director", director);
        SetupTools.SetField(hint, "thoughts", thoughts);
        SetupTools.SetField(hint, "keysBox", keysBox);
        SetupTools.SetField(hint, "keysText", keysText);
        SetupTools.SetField(hint, "movingArrow", movingArrow);

        // The menu is built last, so it is drawn over everything else until the player begins.
        GameObject mainMenu = MenuBuilder.Build(hud, titleFont, thoughtFont);
        PauseMenuBuilder.Build(hud, game.GetComponent<GameSettings>(), mainMenu, titleFont, thoughtFont);

        PutOnTheUILayer(hud);
    }

    /// <summary>
    /// The HUD of a level: the danger edges, the narrow view of low hope, the hope bar with the reason of every change,
    /// the lamp's battery, the journal, the marker of the next task, the words of the action key,
    /// the eyes, the level's caption, the hero's thoughts, and the pause window.
    /// A level has no main menu of its own: the pause window leads back to the tutorial's.
    /// </summary>
    public static void BuildForLevel(GameObject game, DangerMeter danger, LevelSettings level, LevelGame built)
    {
        GameObject hud = NewCanvas();
        Font font = ThoughtFont;
        BuildHopeDarkness(hud, built.Hope);
        SetupTools.SetNumber(BuildDangerEdges(hud, danger, ScreenEdgePainter.SeenEdges, SeenEdgesColor), "strongest", 1f);
        BuildHopeBar(hud.transform, built.Hope);
        BuildHopeReason(hud, built.Hope, font);
        BuildBatteryBar(hud, built.Lamp, font);
        if (built.Hunger != null)
        {
            BuildHungerBar(hud, built.Hunger, built.Eating, font);
        }
        BuildCellCheckLine(hud, game, built, font);
        BuildJournalNews(hud, font);
        BuildMarkers(hud, level, built, font);
        BuildPrompt(hud, built.Hands, font);
        if (built.BlanketHands != null)
        {
            BuildBlanketPrompt(hud, built.BlanketHands, font);
        }
        BuildEyes(hud, GameAssets.DayLost);

        // Created after the eyes, so the caption is drawn over the black while the eyes are still opening.
        Text captionText = AddText(hud.transform, "Caption", TopCenter, CaptionPosition, CaptionSize, TitleFont, CaptionFontSize, TextAnchor.MiddleCenter);
        ThoughtLine captionLine = captionText.gameObject.AddComponent<ThoughtLine>();
        SetupTools.SetField(captionLine, "text", captionText);
        AddThought(hud, captionLine, GameAssets.EyesOpen, level.caption, CaptionSeconds);

        ThoughtLine thoughts = BuildThoughtLine(hud, font);
        foreach (Object thinker in built.Thinkers)
        {
            SetupTools.SetField(thinker, "thoughts", thoughts);
        }
        AddThought(hud, thoughts, GameAssets.HeroAwake, level.openingThought, StoryThoughtSeconds);
        AddThought(hud, thoughts, GameAssets.PlayerCaught, "Back on the mattress. What I carried is gone.", CaughtThoughtSeconds);
        AddThought(hud, thoughts, GameAssets.Explosion, "A blast, far away. The power is out for a few seconds, and the camera is blind.", CaughtThoughtSeconds);
        AddThought(hud, thoughts, GameAssets.CellCheckComing, "Keys are jingling. A guard is about to check the cell.", StoryThoughtSeconds);
        AddThought(hud, thoughts, GameAssets.LevelWon, level.endThought, StoryThoughtSeconds);

        // The last level goes on to the ending by itself. The others wait for Enter.
        string hint = level.isLastLevel ? "" : "Enter   continue";
        BuildNextSceneHint(hud, game, font, hint, level.nextScene, level.isLastLevel);

        MenuBuilder.AddEventSystem();
        // Without a raycaster the canvas doesn't know which button of the pause window the mouse is over.
        hud.AddComponent<GraphicRaycaster>();
        JournalBuilder.Build(hud, level, built, font);
        PauseMenuBuilder.Build(hud, game.GetComponent<GameSettings>(), null, TitleFont, font);
        PauseMenu pause = hud.GetComponent<PauseMenu>();
        SetupTools.SetField(hud.GetComponent<JournalView>(), "pause", pause);
        SetupTools.SetField(built.Verses, "pause", pause);
        SetupTools.SetField(built.Verses, "screen", hud.AddComponent<CanvasGroup>());
        PutOnTheUILayer(hud);
    }

    /// <summary>The line of the hero's thoughts at the bottom of the screen, with a soft dark copy behind the letters.</summary>
    private static ThoughtLine BuildThoughtLine(GameObject hud, Font font)
    {
        Text thoughtText = AddText(hud.transform, "Thought", BottomCenter, ThoughtLinePosition, LevelThoughtLineSize, font, ThoughtFontSize, TextAnchor.MiddleCenter);
        Shadow shadow = thoughtText.gameObject.AddComponent<Shadow>();
        shadow.effectColor = ThoughtShadowColor;
        shadow.effectDistance = ThoughtShadowDistance;
        ThoughtLine thoughts = thoughtText.gameObject.AddComponent<ThoughtLine>();
        SetupTools.SetField(thoughts, "text", thoughtText);
        SetupTools.SetField(thoughts, "hebrewFont", Resources.Load<Font>(HebrewFontPath));
        return thoughts;
    }

    /// <summary>What he knows about the guard who comes to look into the cell, under the bars.</summary>
    private static void BuildCellCheckLine(GameObject hud, GameObject game, LevelGame built, Font font)
    {
        Text label = AddText(hud.transform, "Cell Check", TopLeft, CellCheckPosition, CellCheckSize, font, CellCheckFontSize, TextAnchor.MiddleLeft);
        CellCheckLine line = hud.AddComponent<CellCheckLine>();
        SetupTools.SetField(line, "team", game.GetComponent<GuardTeam>());
        SetupTools.SetField(line, "cell", built.Cell);
        SetupTools.SetField(line, "way", built.Way);
        SetupTools.SetField(line, "rounds", built.Rounds);
        SetupTools.SetField(line, "label", label);
        var colors = new SerializedObject(line);
        colors.FindProperty("calmColor").colorValue = HopeColor;
        colors.FindProperty("warningColor").colorValue = CheckWarningColor;
        colors.ApplyModifiedPropertiesWithoutUndo();
    }

    /// <summary>The line next to the hope bar that says why the hope just changed.</summary>
    private static void BuildHopeReason(GameObject hud, Hope hope, Font font)
    {
        Text reasonText = AddText(hud.transform, "Hope Reason", TopLeft, HopeReasonPosition, HopeReasonSize, font, HopeReasonFontSize, TextAnchor.MiddleLeft);
        reasonText.color = HopeColor;
        ThoughtLine line = reasonText.gameObject.AddComponent<ThoughtLine>();
        SetupTools.SetField(line, "text", reasonText);
        HopeReason reason = hud.AddComponent<HopeReason>();
        SetupTools.SetField(reason, "hope", hope);
        SetupTools.SetField(reason, "line", line);
    }

    /// <summary>The lamp's battery: a small bar under the hope bar with the state of the lamp, shown from the moment he has one.</summary>
    private static void BuildBatteryBar(GameObject hud, Lamp lamp, Font font)
    {
        AddSmallBar(hud, "Battery Bar", BatteryBarPosition, BatteryColor, font, out Image back, out Image fill, out Text label);
        BatteryBar bar = hud.AddComponent<BatteryBar>();
        SetupTools.SetField(bar, "lamp", lamp);
        SetupTools.SetField(bar, "label", label);
        SetupTools.SetField(bar, "bar", back.gameObject);
        SetupTools.SetField(bar, "fill", fill);
    }

    /// <summary>The food he has in him, under the lamp's battery.</summary>
    private static void BuildHungerBar(GameObject hud, Hunger hunger, Eating eating, Font font)
    {
        AddSmallBar(hud, "Hunger Bar", HungerBarPosition, Color.white, font, out Image _, out Image fill, out Text label);
        HungerBar bar = hud.AddComponent<HungerBar>();
        SetupTools.SetField(bar, "hunger", hunger);
        SetupTools.SetField(bar, "fill", fill);
        SetupTools.SetField(bar, "label", label);

        Text hintLabel = AddText(hud.transform, "Eating Hint", TopLeft, EatingHintPosition, EatingHintSize, font, EatingHintFontSize, TextAnchor.MiddleLeft);
        hintLabel.color = HopeColor;
        EatingHint hint = hud.AddComponent<EatingHint>();
        SetupTools.SetField(hint, "eating", eating);
        SetupTools.SetField(hint, "label", hintLabel);
    }

    /// <summary>A small bar at the top left, with words next to it.</summary>
    private static void AddSmallBar(GameObject hud, string name, Vector2 place, Color color, Font font, out Image back, out Image fill, out Text label)
    {
        back = AddImage(hud.transform, name, Color.white);
        back.sprite = Resources.Load<Sprite>(BarBackPath);
        Place(back.rectTransform, TopLeft, place, BatteryBarSize);
        fill = AddImage(back.transform, "Fill", color);
        fill.sprite = Resources.Load<Sprite>(BarFillPath);
        fill.type = Image.Type.Filled;
        fill.fillMethod = Image.FillMethod.Horizontal;
        Stretch(fill.rectTransform);
        label = AddText(back.transform, "Label", TopLeft, BatteryLabelPosition, BatteryLabelSize, font, BatteryLabelFontSize, TextAnchor.MiddleLeft);
        label.color = QuietTextColor;
    }

    /// <summary>The line that says when there is something to read in the journal.</summary>
    private static void BuildJournalNews(GameObject hud, Font font)
    {
        Text text = AddText(hud.transform, "Journal News", TopRight, JournalNewsPosition, JournalNewsSize, font, JournalNewsFontSize, TextAnchor.MiddleRight);
        ThoughtLine news = text.gameObject.AddComponent<ThoughtLine>();
        SetupTools.SetField(news, "text", text);
        AddThought(hud, news, GameAssets.HeroAwake, "J   the journal: what to do today", FirstJournalNewsSeconds);
        AddThought(hud, news, GameAssets.TaskDone, "J   a line was crossed out in the journal", JournalNewsSeconds);
    }

    /// <summary>
    /// The marker of the next task (only in a level that shows it), and the line of keys.
    /// </summary>
    private static void BuildMarkers(GameObject hud, LevelSettings level, LevelGame built, Font font)
    {
        if (level.showsTaskMarker)
        {
            TargetIndicator taskIndicator = BuildTargetMarker(hud, "Task Marker", null, built.Hero);
            TaskMarker marker = hud.AddComponent<TaskMarker>();
            SetupTools.SetField(marker, "tasks", built.Tasks);
            SetupTools.SetField(marker, "round", built.Round);
            SetupTools.SetField(marker, "indicator", taskIndicator);
            SetupTools.SetField(marker, "mattress", built.Mattress);
            SetupTools.SetField(marker, "carrier", built.Carrier);
            SetupTools.SetFlag(marker, "pointsHomeWhileCarrying", built.Way == null);
        }

        Text keys = AddText(hud.transform, "Keys", BottomLeft, KeysLinePosition, KeysLineSize, font, KeysLineFontSize, TextAnchor.MiddleLeft);
        // The lamp key is shown in a level that has a lamp, or gets one.
        bool hasLamp = level.laterDay != null;
        keys.text = hasLamp ? KeysWithLamp : built.BlanketHands != null ? KeysWithBlanket : KeysWithoutLamp;
        keys.color = QuietTextColor;
    }

    /// <summary>The words of the action key above the thoughts ("E  take the bread"), with a bar that fills while the key is held.</summary>
    private static InteractionPrompt BuildPrompt(GameObject hud, Interactor hands, Font font)
    {
        RectTransform box = SetupTools.Child(hud.transform, "Action Prompt").AddComponent<RectTransform>();
        Place(box, BottomCenter, PromptPosition, PromptSize);
        Text words = AddText(box, "Words", BottomCenter, PromptWordsPosition, PromptWordsSize, font, PromptFontSize, TextAnchor.MiddleCenter);
        words.color = HopeColor;
        Image back = AddImage(box, "Bar", Color.white);
        back.sprite = Resources.Load<Sprite>(BarBackPath);
        Place(back.rectTransform, BottomCenter, Vector2.zero, PromptBarSize);
        Image fill = AddImage(back.transform, "Fill", HopeColor);
        fill.sprite = Resources.Load<Sprite>(BarFillPath);
        fill.type = Image.Type.Filled;
        fill.fillMethod = Image.FillMethod.Horizontal;
        Stretch(fill.rectTransform);

        InteractionPrompt prompt = hud.AddComponent<InteractionPrompt>();
        SetupTools.SetField(prompt, "interactor", hands);
        SetupTools.SetField(prompt, "box", box.gameObject);
        SetupTools.SetField(prompt, "words", words);
        SetupTools.SetField(prompt, "bar", back.gameObject);
        SetupTools.SetField(prompt, "barFill", fill);
        return prompt;
    }

    /// <summary>The same for the blanket, a line above the words of the action key: near the wall both keys can do something.</summary>
    private static void BuildBlanketPrompt(GameObject hud, Interactor hands, Font font)
    {
        InteractionPrompt prompt = BuildPrompt(hud, hands, font);
        SetupTools.SetText(prompt, "keyForOnePress", BlanketKey);
        SetupTools.SetText(prompt, "keyForHolding", "hold " + BlanketKey);
        // The box of this prompt is the last thing that was added to the screen.
        var box = (RectTransform)hud.transform.GetChild(hud.transform.childCount - 1);
        Place(box, BottomCenter, BlanketPromptPosition, PromptSize);
    }

    private static Font ThoughtFont => Resources.Load<Font>(ThoughtFontPath);
    private static Font TitleFont => Resources.Load<Font>(TitleFontPath);

    /// <summary>A canvas that covers the screen and scales with it, laid out for the reference screen.</summary>
    private static GameObject NewCanvas()
    {
        var hud = new GameObject("HUD");
        Canvas canvas = hud.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = hud.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = ReferenceScreen;
        scaler.matchWidthOrHeight = MatchWidthAndHeight;
        return hud;
    }

    /// <summary>Everything on the HUD goes on the UI layer, as Unity does for a canvas made from the menu.</summary>
    private static void PutOnTheUILayer(GameObject hud)
    {
        foreach (Transform part in hud.GetComponentsInChildren<Transform>(true))
        {
            part.gameObject.layer = LayerMask.NameToLayer(GameAssets.UiLayer);
        }
    }

    /// <summary>The edges of the screen that are colored when a flashlight is on the hero.</summary>
    private static DangerVignette BuildDangerEdges(GameObject hud, DangerMeter danger, Sprite picture, Color color)
    {
        Image edges = AddImage(hud.transform, "Danger Edges", color);
        edges.sprite = picture;
        Stretch(edges.rectTransform);
        DangerVignette vignette = hud.AddComponent<DangerVignette>();
        SetupTools.SetField(vignette, "danger", danger);
        SetupTools.SetField(vignette, "edges", edges);
        return vignette;
    }

    /// <summary>
    /// A small marker on the screen for one place, with the distance under it. In the tutorial the director says where it
    /// points. In a level the director is null, and other scripts point it (the next task, a guard he hears).
    /// </summary>
    private static TargetIndicator BuildTargetMarker(GameObject hud, string name, TutorialDirector director, Transform hero)
    {
        RectTransform marker = SetupTools.Child(hud.transform, name).AddComponent<RectTransform>();
        Place(marker, Center, Vector2.zero, MarkerSize);
        marker.pivot = Center;

        Image arrow = AddImage(marker, "Arrow", HopeColor);
        arrow.sprite = Resources.Load<Sprite>(ChevronPath);
        Place(arrow.rectTransform, Center, MarkerArrowPosition, MarkerArrowSize);
        arrow.rectTransform.pivot = Center;

        // Every marker has its own object, so a level can have several.
        TargetIndicator indicator = hud.AddComponent<TargetIndicator>();
        SetupTools.SetField(indicator, "director", director);
        SetupTools.SetField(indicator, "hero", hero);
        SetupTools.SetField(indicator, "marker", marker);
        SetupTools.SetField(indicator, "arrow", arrow.rectTransform);
        return indicator;
    }

    /// <summary>The black screen between the frozen days, with the day's title ("Day 2") and a smaller line under it.</summary>
    private static FrozenDaysView BuildDayScreen(GameObject hud, FrozenDays days, Font titleFont, Font smallFont)
    {
        Image black = AddImage(hud.transform, "Day Black", Color.clear);
        Stretch(black.rectTransform);
        Text day = AddText(hud.transform, "Day Title", Center, DayTitlePosition, DayTitleSize, titleFont, DayTitleFontSize, TextAnchor.MiddleCenter);
        day.rectTransform.pivot = Center;
        Text place = AddText(hud.transform, "Stage Name", Center, StageNamePosition, StageNameSize, smallFont, StageNameFontSize, TextAnchor.MiddleCenter);
        place.rectTransform.pivot = Center;
        // Both start invisible. FrozenDaysView fades them with the black.
        day.color = HiddenTextColor;
        place.color = HiddenTextColor;

        FrozenDaysView view = hud.AddComponent<FrozenDaysView>();
        SetupTools.SetField(view, "days", days);
        SetupTools.SetField(view, "black", black);
        SetupTools.SetField(view, "title", day);
        SetupTools.SetField(view, "subtitle", place);
        return view;
    }

    /// <summary>In a level: the dark that closes in from the sides as the hope falls.</summary>
    private static void BuildHopeDarkness(GameObject hud, Hope hope)
    {
        Image dark = AddImage(hud.transform, "Hope Dark", Color.clear);
        dark.sprite = ScreenEdgePainter.HopeDark;
        Stretch(dark.rectTransform);
        HopeDarkness darkness = hud.AddComponent<HopeDarkness>();
        SetupTools.SetField(darkness, "hope", hope);
        SetupTools.SetField(darkness, "dark", dark);
    }

    /// <summary>The narrow view of a hero with little hope: dark edges that close in, and a darkness over everything.</summary>
    private static void BuildTunnelVision(GameObject hud, Hope hope)
    {
        RectTransform circle = SetupTools.Child(hud.transform, "Tunnel Vision").AddComponent<RectTransform>();
        Stretch(circle);
        for (int i = 0; i < TunnelEdgeCopies; i++)
        {
            Image edges = AddImage(circle, "Edges " + i, Color.black);
            edges.sprite = GameAssets.VignetteSprite;
            Stretch(edges.rectTransform);
        }
        Image darkness = AddImage(hud.transform, "Low Hope Darkness", Color.clear);
        Stretch(darkness.rectTransform);

        TunnelVision vision = hud.AddComponent<TunnelVision>();
        SetupTools.SetField(vision, "hope", hope);
        SetupTools.SetField(vision, "circle", circle);
        SetupTools.SetField(vision, "darkness", darkness);
    }

    /// <summary>
    /// What comes after the stage is won: a line that offers to go on, a few seconds after the end, and the key that does it.
    /// A stage that goes on by itself (the last level) shows no line.
    /// </summary>
    private static void BuildNextSceneHint(GameObject hud, GameObject game, Font font, string hintText, string nextScene, bool goesOnByItself)
    {
        Text hint = AddText(hud.transform, "Next Hint", BottomCenter, NextHintPosition, NextHintSize, font, NextHintFontSize, TextAnchor.MiddleCenter);
        hint.text = hintText;
        hint.color = QuietTextColor;
        NextSceneKey next = game.AddComponent<NextSceneKey>();
        SetupTools.SetField(next, "levelWon", GameAssets.LevelWon);
        SetupTools.SetField(next, "hint", hint.gameObject);
        SetupTools.SetText(next, "nextScene", nextScene);
        SetupTools.SetFlag(next, "goesOnByItself", goesOnByItself);
    }

    private static void BuildHopeBar(Transform hud, Hope hope)
    {
        Image back = AddImage(hud, "Hope Bar", Color.white);
        back.sprite = Resources.Load<Sprite>(BarBackPath);
        Place(back.rectTransform, TopLeft, HopeBarPosition, HopeBarSize);

        Image fill = AddImage(back.transform, "Fill", HopeColor);
        fill.sprite = Resources.Load<Sprite>(BarFillPath);
        fill.type = Image.Type.Filled;
        fill.fillMethod = Image.FillMethod.Horizontal;
        Stretch(fill.rectTransform);

        HopeBar bar = back.gameObject.AddComponent<HopeBar>();
        SetupTools.SetField(bar, "hope", hope);
        SetupTools.SetField(bar, "fill", fill);
    }

    /// <summary>The box at the bottom left with the keys of the current tutorial step, and a small arrow that moves.</summary>
    private static GameObject BuildKeysBox(Transform hud, Font font, out Text keysText, out RectTransform movingArrow)
    {
        Image box = AddImage(hud, "Keys Box", PanelColor);
        Place(box.rectTransform, BottomLeft, KeysBoxPosition, KeysBoxSize);

        Image arrow = AddImage(box.transform, "Moving Arrow", HopeColor);
        arrow.sprite = Resources.Load<Sprite>(ChevronPath);
        Place(arrow.rectTransform, MiddleLeft, MovingArrowPosition, MovingArrowSize);
        movingArrow = arrow.rectTransform;

        keysText = AddText(box.transform, "Keys", MiddleLeft, KeysBoxTextPosition, KeysBoxTextSize, font, KeysBoxFontSize, TextAnchor.MiddleLeft);
        return box.gameObject;
    }

    private static void BuildEyes(GameObject hud, GameEvent dayLost)
    {
        // The eyes start shut: the black is fully there until the opening film ends.
        Image black = AddImage(hud.transform, "Eyes", Color.black);
        Stretch(black.rectTransform);
        EyesOpening eyes = hud.AddComponent<EyesOpening>();
        SetupTools.SetField(eyes, "black", black);
        SetupTools.SetField(eyes, "openingFinished", GameAssets.OpeningFinished);
        SetupTools.SetField(eyes, "eyesOpen", GameAssets.EyesOpen);
        SetupTools.SetField(eyes, "playerCaught", GameAssets.PlayerCaught);
        SetupTools.SetField(eyes, "heroRecovered", GameAssets.HeroRecovered);
        SetupTools.SetField(eyes, "levelWon", GameAssets.LevelWon);
        // Only a level can lose its day. The tutorial passes null.
        SetupTools.SetField(eyes, "dayLost", dayLost);
    }

    private static void AddThought(GameObject hud, ThoughtLine line, GameEvent gameEvent, string thought, float seconds)
    {
        ThoughtOnEvent onEvent = hud.AddComponent<ThoughtOnEvent>();
        SetupTools.SetField(onEvent, "gameEvent", gameEvent);
        SetupTools.SetField(onEvent, "line", line);
        var fields = new SerializedObject(onEvent);
        fields.FindProperty("thought").stringValue = thought;
        fields.FindProperty("seconds").floatValue = seconds;
        fields.ApplyModifiedPropertiesWithoutUndo();
    }

    private static Image AddImage(Transform parent, string name, Color color)
    {
        Image image = SetupTools.Child(parent, name).AddComponent<Image>();
        image.color = color;
        image.raycastTarget = false; // Nothing on the HUD is clicked.
        return image;
    }

    private static Text AddText(Transform parent, string name, Vector2 anchor, Vector2 position, Vector2 size, Font font, int fontSize, TextAnchor alignment)
    {
        Text text = SetupTools.Child(parent, name).AddComponent<Text>();
        text.font = font;
        text.fontSize = fontSize;
        text.alignment = alignment;
        text.color = TextColor;
        text.raycastTarget = false;
        Place(text.rectTransform, anchor, position, size);
        return text;
    }

    /// <summary>Puts a UI rectangle at a distance from an anchor point of its parent. The pivot is the same point of the rectangle.</summary>
    private static void Place(RectTransform rect, Vector2 anchor, Vector2 position, Vector2 size)
    {
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = anchor;
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
    }

    /// <summary>Makes a UI rectangle cover its whole parent.</summary>
    private static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }
}
