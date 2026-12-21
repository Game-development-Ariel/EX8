using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Builds what is written on the screen of a day whose guards think, by the map simulation (index.html): the hint in the middle with its bar,
/// the box of his body, the hero's words at the bottom, the news of the journal, the banner of a guard on his way, the arrows over the goals,
/// and the dark screen at the end of the day. Colors are the simulation's. Its window has 1440 by 810 pixels, so sizes are a third larger here.
/// </summary>
public static class StoryHudBuilder
{
    private const string ScreenFontPath = "LegacyRuntime.ttf";
    // From a pixel of the simulation's window to a pixel of the reference screen.
    private const float ToReference = 4f / 3f;

    // ---- colors
    private static readonly Color TextColor = new Color(0.945f, 0.906f, 0.847f);
    private static readonly Color WarningColor = new Color(1f, 0.541f, 0.439f);
    private static readonly Color GoodColor = new Color(0.714f, 0.878f, 0.478f);
    private static readonly Color BoxColor = BrowserColor.Dark(0.047f, 0.039f, 0.035f, 0.8f);
    private static readonly Color NoteBoxColor = BrowserColor.Dark(0.047f, 0.039f, 0.035f, 0.867f);
    private static readonly Color EndColor = BrowserColor.Dark(0.047f, 0.039f, 0.035f, 0.949f);
    private static readonly Color BarBackColor = new Color(0.227f, 0.18f, 0.145f);
    private static readonly Color HopeColor = new Color(0.965f, 0.886f, 0.478f);
    private static readonly Color FoodColor = new Color(0.788f, 0.541f, 0.29f);
    private static readonly Color HungryColor = new Color(0.847f, 0.314f, 0.227f);
    private static readonly Color BatteryColor = new Color(0.561f, 0.78f, 0.91f);
    private static readonly Color ButtonColor = new Color(0.878f, 0.541f, 0.196f);
    private static readonly Color ButtonTextColor = new Color(0.102f, 0.059f, 0.02f);
    private static readonly Color KeysColor = new Color(0.804f, 0.741f, 0.651f);
    // The soft shadow of the hint, so it is read on a bright wall.
    private static readonly Color HintShadowColor = BrowserColor.Dark(0f, 0f, 0f, 0.75f);
    private static readonly Vector2 HintShadowDistance = new Vector2(1.5f, -1.5f);

    // ---- the corners and the middle of the screen
    private static readonly Vector2 BottomLeft = Vector2.zero;
    private static readonly Vector2 BottomRight = Vector2.right;
    private static readonly Vector2 TopLeft = Vector2.up;
    private static readonly Vector2 TopRight = Vector2.one;
    private static readonly Vector2 BottomMiddle = new Vector2(0.5f, 0f);
    private static readonly Vector2 Middle = new Vector2(0.5f, 0.5f);

    // The space from line to line, as a part of the font's own.
    private const float LineSpacing = 1.22f;

    // ---- sizes of letters, in pixels of the reference screen
    private const int NormalSize = 21;
    private const int BodySize = 19;
    private const int BannerSize = 24;
    private const int EndTitleSize = 43;
    private const int EndTextSize = 27;

    // ---- the hint: its height on the screen, and the height of the bar, as a part of the screen from the bottom
    private static readonly Vector2 HintAnchor = new Vector2(0.5f, 0.42f);
    private static readonly Vector2 HintBarAnchor = new Vector2(0.5f, 0.35f);
    private static readonly Vector2 TopMiddlePivot = new Vector2(0.5f, 1f);
    private static readonly Vector2 HintSize = new Vector2(1900f, 32f);
    private static readonly Vector2 HintBarSize = new Vector2(320f, 13f);

    // ---- the box of his body
    private static readonly Vector2 BodyPlace = new Vector2(19f, 24f);
    private const float BodyWidth = 307f;
    private const int BodySide = 19;
    private const int BodyTop = 13;
    private const float StatusBarHeight = 11f;
    private const float AboveBar = 5f;
    private const float BetweenRows = 11f;

    // ---- the boxes in the corners and at the bottom: their place, and the space around the words
    private static readonly Vector2 BannerPlace = new Vector2(19f, -19f);
    private static readonly Vector2 BannerSpace = new Vector2(43f, 27f);
    private static readonly Vector2 NewsPlace = new Vector2(-19f, -19f);
    private static readonly Vector2 NewsSpace = new Vector2(40f, 21f);
    private const float NewsFade = 0.4f;
    private static readonly Vector2 NotePlace = new Vector2(0f, 24f);
    private static readonly Vector2 NoteSpace = new Vector2(48f, 24f);
    private const float NoteFade = 0.3f;

    // ---- the line of keys. The simulation has it under its window, and here it is under the boxes.
    private const string Keys = "E  use     Q  blanket     R  eat     J  journal     ESC  pause";
    private const string KeysWithLamp = "E  use     F  lamp     Q  blanket     R  eat     J  journal     ESC  pause";
    private static readonly Vector2 KeysPlace = new Vector2(-19f, 1f);
    private static readonly Vector2 KeysSize = new Vector2(700f, 23f);

    private const int MostArrows = 4;

    // ---- the end of the day
    private const float EndTextWidth = 920f;
    private const float EndSpace = 27f;
    private static readonly Vector2 ButtonSpace = new Vector2(70f, 27f);

    /// <summary>The font of the screen: plain letters, like in the simulation.</summary>
    public static Font ScreenFont => Resources.GetBuiltinResource<Font>(ScreenFontPath);

    /// <summary>Builds everything but the end of the day. Returns the line of the hero's words.</summary>
    public static ThoughtLine Build(GameObject hud, GameObject game, LevelSettings level, LevelGame built)
    {
        BuildHint(hud, game, built);
        BuildBanner(hud, game, built);
        BuildBody(hud, built);
        BuildKeys(hud, level);
        if (!level.isLastLevel)
        {
            BuildArrows(hud, built);
        }
        ThoughtLine thoughts = NewLine(hud, "Thought", BottomMiddle, NotePlace, NoteSpace, NoteBoxColor, FontStyle.Normal, NoteFade);
        SetupTools.SetField(thoughts, "hebrewFont", Resources.Load<Font>(HudBuilder.HebrewFontPath));
        return thoughts;
    }

    /// <summary>The news of the journal. The journal has to be there already.</summary>
    public static void BuildNews(GameObject hud, LevelGame built)
    {
        ThoughtLine line = NewLine(hud, "Journal News", TopRight, NewsPlace, NewsSpace, BoxColor, FontStyle.Bold, NewsFade);
        // Under the journal and the end of the day.
        line.transform.SetSiblingIndex(hud.transform.Find("Thought").GetSiblingIndex());
        JournalNews news = hud.AddComponent<JournalNews>();
        SetupTools.SetField(news, "tasks", built.Tasks);
        SetupTools.SetField(news, "carrier", built.Carrier);
        SetupTools.SetField(news, "journal", hud.GetComponent<JournalView>());
        SetupTools.SetField(news, "line", line);
    }

    /// <summary>The dark screen after the day, with the key that goes on.</summary>
    public static void BuildEnd(GameObject hud, GameObject game, LevelSettings level, LevelGame built)
    {
        Image screen = HudBuilder.AddImage(hud.transform, "End of the Day", EndColor);
        HudBuilder.Stretch(screen.rectTransform);
        AddColumn(screen.gameObject, 0, 0, EndSpace, false).childAlignment = TextAnchor.MiddleCenter;
        Text title = NewText(screen.transform, "Title", EndTitleSize, TextAnchor.MiddleCenter, FontStyle.Bold);
        title.text = level.Title;
        Text words = NewText(screen.transform, "Words", EndTextSize, TextAnchor.MiddleCenter, FontStyle.Normal);
        words.gameObject.AddComponent<LayoutElement>().preferredWidth = EndTextWidth;

        Image button = NewBox(screen.transform, "Go On", Middle, Vector2.zero, ButtonColor);
        AddColumn(button.gameObject, (int)(ButtonSpace.x * Proportions.Half), (int)(ButtonSpace.y * Proportions.Half), 0f, false);
        Text label = NewText(button.transform, "Key", BannerSize, TextAnchor.MiddleCenter, FontStyle.Bold);
        label.color = ButtonTextColor;
        label.text = level.goOnWords;

        EndOfDay end = hud.AddComponent<EndOfDay>();
        SetupTools.SetField(end, "levelWon", GameAssets.LevelWon);
        SetupTools.SetField(end, "screen", screen.gameObject);
        SetupTools.SetField(end, "words", words);
        SetupTools.SetText(end, "endThought", level.endThought);
        SetupTools.SetField(end, "keptFood", built.KeptFood);

        // The screen is read for as long as he wants, so the key works at once.
        NextSceneKey next = game.AddComponent<NextSceneKey>();
        SetupTools.SetField(next, "levelWon", GameAssets.LevelWon);
        SetupTools.SetField(next, "hint", button.gameObject);
        SetupTools.SetText(next, "nextScene", level.nextScene);
        SetupTools.SetNumber(next, "secondsBeforeKeyWorks", 0f);
    }

    private static void BuildHint(GameObject hud, GameObject game, LevelGame built)
    {
        Text line = NewText(hud.transform, "Hint", NormalSize, TextAnchor.UpperCenter, FontStyle.Bold);
        HudBuilder.Place(line.rectTransform, HintAnchor, Vector2.zero, HintSize);
        line.rectTransform.pivot = TopMiddlePivot;
        Shadow shadow = line.gameObject.AddComponent<Shadow>();
        shadow.effectColor = HintShadowColor;
        shadow.effectDistance = HintShadowDistance;
        Image back = NewBar(hud.transform, "Hint Bar", BoxColor, HopeColor, out Image fill);
        HudBuilder.Place(back.rectTransform, HintBarAnchor, Vector2.zero, HintBarSize);
        back.rectTransform.pivot = TopMiddlePivot;

        HintLine hint = hud.AddComponent<HintLine>();
        SetupTools.SetField(hint, "hands", built.Hands);
        SetupTools.SetField(hint, "blanketHands", built.BlanketHands);
        SetupTools.SetField(hint, "hero", built.Hero);
        SetupTools.SetField(hint, "wallWatch", game.GetComponent<WallWatch>());
        SetupTools.SetField(hint, "way", built.Way);
        SetupTools.SetField(hint, "hidingPlaces", game.GetComponent<HidingPlaces>());
        SetupTools.SetField(hint, "crawling", built.Hero.GetComponent<Crawling>());
        if (built.Hearing != null)
        {
            SetupTools.SetField(hint, "tunnel", built.Tunnel);
            SetupTools.SetField(hint, "hearing", built.Hearing);
            SetupTools.SetField(hint, "digSite", built.Hearing.GetComponent<DigSite>());
            SetupTools.SetField(hint, "lamp", built.Lamp);
        }
        SetupTools.SetField(hint, "line", line);
        SetupTools.SetField(hint, "bar", back.gameObject);
        SetupTools.SetField(hint, "barFill", fill);
        SetupTools.SetColor(hint, "normalColor", TextColor);
        SetupTools.SetColor(hint, "warningColor", WarningColor);
    }

    private static void BuildBanner(GameObject hud, GameObject game, LevelGame built)
    {
        Image box = NewBox(hud.transform, "Guard Coming", TopLeft, BannerPlace, BoxColor);
        Text words = WordsIn(box, BannerSize, FontStyle.Bold, BannerSpace);
        CellCheckLine banner = hud.AddComponent<CellCheckLine>();
        SetupTools.SetField(banner, "team", game.GetComponent<GuardTeam>());
        SetupTools.SetField(banner, "cell", built.Cell);
        SetupTools.SetField(banner, "way", built.Way);
        SetupTools.SetField(banner, "box", box.gameObject);
        SetupTools.SetField(banner, "label", words);
        SetupTools.SetField(banner, "rounds", built.Rounds);
        SetupTools.SetColor(banner, "calmColor", TextColor);
        SetupTools.SetColor(banner, "warningColor", WarningColor);
    }

    // ---------------------------------------------------------------- his body

    private static void BuildBody(GameObject hud, LevelGame built)
    {
        Image box = NewBox(hud.transform, "Body", BottomLeft, BodyPlace, BoxColor);
        box.rectTransform.sizeDelta = new Vector2(BodyWidth, 0f);
        AddColumn(box.gameObject, BodySide, BodyTop, BetweenRows, true);
        box.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        HopeStatus hope = box.gameObject.AddComponent<HopeStatus>();
        SetupTools.SetField(hope, "hope", built.Hope);
        SetupTools.SetField(hope, "verses", Object.FindAnyObjectByType<VerseWall>());
        SetupTools.SetField(hope, "bar", NewStatus(box.transform, "Hope"));
        SetupTools.SetColor(hope, "barColor", HopeColor);
        SetupTools.SetColor(hope, "colorWhenUp", GoodColor);
        SetupTools.SetColor(hope, "colorWhenDown", WarningColor);

        if (built.Hunger != null)
        {
            FoodStatus food = box.gameObject.AddComponent<FoodStatus>();
            SetupTools.SetField(food, "hunger", built.Hunger);
            SetupTools.SetField(food, "eating", built.Eating);
            SetupTools.SetField(food, "stash", built.Stash);
            SetupTools.SetField(food, "bar", NewStatus(box.transform, "Food"));
            SetupTools.SetField(food, "eatingLine", BodyText(box.transform, "Eating Key"));
            SetupTools.SetColor(food, "normalColor", FoodColor);
            SetupTools.SetColor(food, "hungryColor", HungryColor);
        }

        BatteryStatus battery = box.gameObject.AddComponent<BatteryStatus>();
        SetupTools.SetField(battery, "lamp", built.Lamp);
        SetupTools.SetField(battery, "bar", NewStatus(box.transform, "Battery"));
        SetupTools.SetColor(battery, "barColor", BatteryColor);
    }

    private static StatusBar NewStatus(Transform body, string name)
    {
        GameObject row = SetupTools.Child(body, name);
        row.AddComponent<RectTransform>();
        AddColumn(row, 0, 0, AboveBar, true);
        Text line = BodyText(row.transform, "Words");
        Image back = NewBar(row.transform, "Bar", BarBackColor, Color.white, out Image fill);
        back.gameObject.AddComponent<LayoutElement>().preferredHeight = StatusBarHeight;
        StatusBar status = row.AddComponent<StatusBar>();
        SetupTools.SetField(status, "line", line);
        SetupTools.SetField(status, "fill", fill);
        return status;
    }

    private static Text BodyText(Transform parent, string name)
    {
        return NewText(parent, name, BodySize, TextAnchor.MiddleLeft, FontStyle.Normal);
    }

    // ---------------------------------------------------------------- the keys and the arrows

    private static void BuildKeys(GameObject hud, LevelSettings level)
    {
        Text keys = NewText(hud.transform, "Keys", BodySize, TextAnchor.LowerRight, FontStyle.Normal);
        HudBuilder.Place(keys.rectTransform, BottomRight, KeysPlace, KeysSize);
        keys.text = level.laterDay != null ? KeysWithLamp : Keys;
        keys.color = KeysColor;
    }

    private static void BuildArrows(GameObject hud, LevelGame built)
    {
        RectTransform goals = SetupTools.Child(hud.transform, "Goals").AddComponent<RectTransform>();
        HudBuilder.Stretch(goals);
        var arrows = new Object[MostArrows];
        for (int i = 0; i < arrows.Length; i++)
        {
            Image arrow = HudBuilder.AddImage(goals, "Arrow " + (i + 1), Color.white);
            arrow.sprite = HudShapes.Arrow;
            arrow.rectTransform.sizeDelta = HudShapes.ArrowPictureSize * ToReference;
            // The tip of the arrow is the point that is put over the goal.
            arrow.rectTransform.pivot = new Vector2(Proportions.Half, HudShapes.ArrowTip / HudShapes.ArrowPictureSize.y);
            arrows[i] = arrow.rectTransform;
        }
        GoalArrows script = hud.AddComponent<GoalArrows>();
        SetupTools.SetField(script, "tasks", built.Tasks);
        SetupTools.SetField(script, "hands", built.Hands);
        SetupTools.SetField(script, "view", built.Hero.GetComponentInChildren<Camera>());
        SetupTools.SetArray(script, "arrows", arrows);
    }

    // ---------------------------------------------------------------- the parts

    /// <summary>A box of words that fades in and out.</summary>
    private static ThoughtLine NewLine(GameObject hud, string name, Vector2 corner, Vector2 place, Vector2 space, Color color, FontStyle style, float fade)
    {
        Image box = NewBox(hud.transform, name, corner, place, color);
        Text words = WordsIn(box, NormalSize, style, space);
        ThoughtLine line = box.gameObject.AddComponent<ThoughtLine>();
        SetupTools.SetField(line, "text", words);
        SetupTools.SetField(line, "box", box.gameObject.AddComponent<CanvasGroup>());
        SetupTools.SetNumber(line, "fadeSeconds", fade);
        return line;
    }

    private static Image NewBox(Transform parent, string name, Vector2 corner, Vector2 place, Color color)
    {
        Image box = HudBuilder.AddImage(parent, name, color);
        box.sprite = HudShapes.Box;
        box.type = Image.Type.Sliced;
        HudBuilder.Place(box.rectTransform, corner, place, Vector2.zero);
        return box;
    }

    /// <summary>The words of a box, and the script that keeps the box as large as they are.</summary>
    private static Text WordsIn(Image box, int size, FontStyle style, Vector2 space)
    {
        Text words = NewText(box.transform, "Words", size, TextAnchor.MiddleCenter, style);
        HudBuilder.Stretch(words.rectTransform);
        words.rectTransform.sizeDelta = -space;
        WordsBox fit = box.gameObject.AddComponent<WordsBox>();
        SetupTools.SetField(fit, "words", words);
        SetupTools.SetField(fit, "box", box.rectTransform);
        SetupTools.SetVector2(fit, "space", space);
        return words;
    }

    private static Image NewBar(Transform parent, string name, Color backColor, Color color, out Image fill)
    {
        Image back = HudBuilder.AddImage(parent, name, backColor);
        back.sprite = HudShapes.Bar;
        fill = HudBuilder.AddImage(back.transform, "Fill", color);
        fill.sprite = HudShapes.Bar;
        fill.type = Image.Type.Filled;
        fill.fillMethod = Image.FillMethod.Horizontal;
        HudBuilder.Stretch(fill.rectTransform);
        return back;
    }

    private static Text NewText(Transform parent, string name, int size, TextAnchor alignment, FontStyle style)
    {
        Text text = HudBuilder.AddText(parent, name, Middle, Vector2.zero, Vector2.zero, ScreenFont, size, alignment);
        text.color = TextColor;
        text.fontStyle = style;
        text.lineSpacing = LineSpacing;
        return text;
    }

    /// <summary>The children stand one under the other, each as high as it needs. With wide each of them is as wide as the column.</summary>
    private static VerticalLayoutGroup AddColumn(GameObject box, int side, int top, float space, bool wide)
    {
        VerticalLayoutGroup column = box.AddComponent<VerticalLayoutGroup>();
        column.padding = new RectOffset(side, side, top, top);
        column.spacing = space;
        column.childControlWidth = true;
        column.childControlHeight = true;
        column.childForceExpandWidth = wide;
        column.childForceExpandHeight = false;
        return column;
    }
}
