using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Builds the journal on the HUD: an old padded leather book with two worn pages and a line for every task of the day.
/// Every day adds its own blood to the pages. The pictures of the book are in Assets/Textures/Journal.
/// Positions are in pixels of the reference screen (1920 by 1080), measured from the middle of the screen.
/// </summary>
public static class JournalBuilder
{
    private const string PicturesFolder = "Assets/Textures/Journal/";
    private const string InkFontPath = "Fonts/CrimsonText";

    // The picture of the book for each day, by the number of the level.
    private static readonly string[] Books = { "JournalDay23", "JournalDay140", "JournalDay738" };

    // The colors, sizes and places are the ones of the map simulation (index.html). Its window has 1440 pixels, and the reference screen 1920.
    private static readonly Color SheetColor = BrowserColor.Dark(0f, 0f, 0f, 0.72f);
    private static readonly Color InkColor = new Color(0.2f, 0.129f, 0.059f);
    private static readonly Color WhyColor = new Color(0.353f, 0.239f, 0.125f);
    private static readonly Color BoxColor = new Color(0.29f, 0.184f, 0.086f);
    private static readonly Color DoneInkColor = new Color(0.482f, 0.373f, 0.247f);
    private static readonly Color MarkColor = new Color(0.427f, 0.165f, 0.094f);
    private static readonly Color StrikeColor = BrowserColor.Dark(0.427f, 0.165f, 0.094f, 0.75f);
    // How much of the ink is seen in a task that is for later.
    private const float LaterInk = 0.62f;
    private static readonly Color CloseHintColor = new Color(0.91f, 0.824f, 0.675f);

    private static readonly Vector2 BookSize = new Vector2(1413f, 880f);
    private static readonly Vector2 TitlePosition = new Vector2(-605f, 365f);
    private static readonly Vector2 TitleSize = new Vector2(1210f, 40f);
    private const int TitleFontSize = 36;
    private static readonly Vector2 CloseHintPosition = new Vector2(0f, -421f);
    private static readonly Vector2 CloseHintSize = new Vector2(600f, 27f);
    private const int CloseHintFontSize = 20;

    // The two pages: their left sides, the first line, the end of the page, and the space from task to task.
    private static readonly float[] Pages = { -605f, 56f };
    private const float FirstLine = 285f;
    private const float EndOfPage = -373f;
    private const float SpaceBetween = 20f;
    private const float PageWidth = 549f;
    // Every line of words has this height, as the ruled lines of the page.
    private const float LineHeight = 40f;
    // One line is kept for "back to the mattress".
    private const int LinesForTheWayBack = 1;

    // Inside a task, from its top left corner.
    private static readonly Vector2 TopLeft = new Vector2(0f, 1f);
    private static readonly Vector2 BoxPosition = new Vector2(3f, -12f);
    private static readonly Vector2 BoxSize = new Vector2(17f, 17f);
    private const float BoxTurn = 4f;
    private static readonly Vector2 MarkPosition = new Vector2(2f, -6f);
    private static readonly Vector2 MarkSize = new Vector2(28f, 28f);
    private const float WordsPlace = 40f;
    private const int WordsFontSize = 28;
    private const int WhyFontSize = 24;
    private const float StrikeThickness = 2.7f;
    // A task is never longer than this many lines of its page.
    private const int MostLinesOfWords = 3;

    public static void Build(GameObject hud, LevelSettings level, LevelGame built)
    {
        Image sheet = MenuBuilder.AddImage(hud.transform, "Journal", null, SheetColor, Vector2.zero, Vector2.zero);
        HudBuilder.Stretch(sheet.rectTransform);
        Transform book = sheet.transform;
        int day = System.Array.FindIndex(GameAssets.Levels, other => other.sceneName == level.sceneName);
        MenuBuilder.AddImage(book, "Book", GameAssets.Picture(PicturesFolder + Books[day] + ".png"), Color.white, Vector2.zero, BookSize);

        Font ink = Resources.Load<Font>(InkFontPath);
        Text title = Words(book, "Title", ink, TitleFontSize, InkColor, TitleSize.x);
        title.rectTransform.pivot = TopLeft;
        title.rectTransform.anchoredPosition = TitlePosition;
        title.fontStyle = FontStyle.Bold;
        title.text = level.Title;
        MenuBuilder.AddText(book, "Close Hint", StoryHudBuilder.ScreenFont, CloseHintFontSize, CloseHintColor, CloseHintPosition, CloseHintSize).text = "J closes the journal";

        var entries = new Object[built.Tasks.Tasks.Length + LinesForTheWayBack];
        for (int i = 0; i < entries.Length; i++)
        {
            entries[i] = Entry(book, "Line " + (i + 1), ink);
        }
        JournalPages pages = sheet.gameObject.AddComponent<JournalPages>();
        SetupTools.SetNumbers(pages, "pages", Pages);
        SetupTools.SetNumber(pages, "top", FirstLine);
        SetupTools.SetNumber(pages, "bottom", EndOfPage);
        SetupTools.SetNumber(pages, "space", SpaceBetween);

        // The script is on the HUD and not on the book, because a script on a hidden object can't listen for the key.
        JournalView journal = hud.AddComponent<JournalView>();
        SetupTools.SetField(journal, "tasks", built.Tasks);
        SetupTools.SetField(journal, "round", built.Round);
        SetupTools.SetField(journal, "hero", built.Hero.GetComponent<FirstPersonMovement>());
        SetupTools.SetField(journal, "verses", built.Verses);
        SetupTools.SetField(journal, "book", sheet.gameObject);
        SetupTools.SetField(journal, "pages", pages);
        SetupTools.SetArray(journal, "entries", entries);
    }

    private static JournalEntry Entry(Transform book, string name, Font ink)
    {
        RectTransform line = SetupTools.Child(book, name).AddComponent<RectTransform>();
        line.sizeDelta = new Vector2(PageWidth, LineHeight);
        line.pivot = TopLeft;

        Image box = MenuBuilder.AddImage(line, "Box", HudShapes.TaskBox, BoxColor, Vector2.zero, BoxSize);
        PutAtTheTop(box.rectTransform, BoxPosition);
        box.rectTransform.localRotation = Quaternion.Euler(0f, 0f, BoxTurn);
        Image mark = MenuBuilder.AddImage(line, "Done", HudShapes.DoneMark, MarkColor, Vector2.zero, MarkSize);
        PutAtTheTop(mark.rectTransform, MarkPosition);

        Text title = Words(line, "Task", ink, WordsFontSize, InkColor, PageWidth - WordsPlace);
        PutAtTheTop(title.rectTransform, new Vector2(WordsPlace, 0f));
        Text why = Words(line, "Why", ink, WhyFontSize, WhyColor, PageWidth - WordsPlace);
        PutAtTheTop(why.rectTransform, new Vector2(WordsPlace, 0f));
        var strikes = new Object[MostLinesOfWords];
        for (int i = 0; i < strikes.Length; i++)
        {
            Image strike = MenuBuilder.AddImage(line, "Strike " + (i + 1), null, StrikeColor, Vector2.zero, new Vector2(0f, StrikeThickness));
            PutAtTheTop(strike.rectTransform, Vector2.zero);
            strikes[i] = strike.rectTransform;
        }

        JournalEntry entry = line.gameObject.AddComponent<JournalEntry>();
        SetupTools.SetField(entry, "title", title);
        SetupTools.SetField(entry, "why", why);
        SetupTools.SetField(entry, "ink", line.gameObject.AddComponent<CanvasGroup>());
        SetupTools.SetField(entry, "box", box);
        SetupTools.SetField(entry, "boxOfTask", HudShapes.TaskBox);
        SetupTools.SetField(entry, "boxOfOptionalTask", HudShapes.TaskCircle);
        SetupTools.SetField(entry, "doneMark", mark.gameObject);
        SetupTools.SetArray(entry, "strikes", strikes);
        SetupTools.SetColor(entry, "normalColor", InkColor);
        SetupTools.SetColor(entry, "doneColor", DoneInkColor);
        SetupTools.SetNumber(entry, "laterInk", BrowserColor.Cover(LaterInk));
        return entry;
    }

    /// <summary>Words on the ruled lines of the page: whatever the size of the letters, every line has the same height.</summary>
    private static Text Words(Transform parent, string name, Font font, int size, Color color, float width)
    {
        Text words = MenuBuilder.AddText(parent, name, font, size, color, Vector2.zero, new Vector2(width, LineHeight));
        words.alignment = TextAnchor.UpperLeft;
        words.verticalOverflow = VerticalWrapMode.Overflow;
        words.lineSpacing = LineHeight / ((float)font.lineHeight * size / font.fontSize);
        return words;
    }

    private static void PutAtTheTop(RectTransform part, Vector2 position)
    {
        part.anchorMin = TopLeft;
        part.anchorMax = TopLeft;
        part.pivot = TopLeft;
        part.anchoredPosition = position;
    }
}
