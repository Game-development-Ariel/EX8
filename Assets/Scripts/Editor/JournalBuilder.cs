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
    private const string ItalicFontPath = "Fonts/CrimsonTextItalic";

    // The picture of the book for each day, by the number of the level.
    private static readonly string[] Books = { "JournalDay23", "JournalDay140", "JournalDay738" };

    private static readonly Color SheetColor = new Color(0f, 0f, 0f, 0.72f);
    private static readonly Color InkColor = new Color(0.1f, 0.06f, 0.02f);
    private static readonly Color HintInkColor = new Color(0.22f, 0.13f, 0.05f);
    private static readonly Color PaperColor = new Color(0.86f, 0.77f, 0.58f);
    private static readonly Color DoneColor = new Color(0.43f, 0.14f, 0.09f);
    private static readonly Color CloseHintColor = new Color(0.91f, 0.82f, 0.67f);

    private static readonly Vector2 BookSize = new Vector2(1476f, 919f);
    private static readonly Vector2 TitlePosition = new Vector2(-352f, 345f);
    private static readonly Vector2 TitleSize = new Vector2(560f, 80f);
    private const int TitleFontSize = 50;
    private static readonly Vector2 CloseHintPosition = new Vector2(0f, -492f);
    private static readonly Vector2 CloseHintSize = new Vector2(600f, 36f);
    private const int CloseHintFontSize = 22;

    // The lines of tasks: the middle of each page, the first line, and the space from line to line.
    private static readonly float[] PageMiddles = { -352f, 352f };
    private const int LinesOnPage = 5;
    private const float FirstLine = 235f;
    private const float LineStep = 128f;
    private static readonly Vector2 EntrySize = new Vector2(560f, 120f);

    // Inside a line, from its top left corner.
    private static readonly Vector2 TopLeft = new Vector2(0f, 1f);
    private static readonly Vector2 BoxPosition = new Vector2(0f, -9f);
    private static readonly Vector2 BoxSize = new Vector2(24f, 24f);
    private static readonly Vector2 PaperInBoxSize = new Vector2(18f, 18f);
    private static readonly Vector2 MarkSize = new Vector2(13f, 13f);
    private const float BoxTurn = 4f;
    private static readonly Vector2 WordsPosition = new Vector2(40f, 0f);
    private static readonly Vector2 WordsSize = new Vector2(570f, 46f);
    private const int WordsFontSize = 37;
    private static readonly Vector2 HintPosition = new Vector2(40f, -46f);
    private static readonly Vector2 HintSize = new Vector2(570f, 72f);
    private const int HintFontSize = 31;
    // A long line gets smaller letters, down to this size, and always stays on its page.
    private const int SmallestFontSize = 20;
    private static readonly Vector2 StrikePosition = new Vector2(38f, -23f);
    private static readonly Vector2 StrikeSize = new Vector2(100f, 3f);

    public static void Build(GameObject hud, LevelSettings level, LevelGame built, Font screenFont)
    {
        Image sheet = MenuBuilder.AddImage(hud.transform, "Journal", null, SheetColor, Vector2.zero, Vector2.zero);
        sheet.rectTransform.anchorMin = Vector2.zero;
        sheet.rectTransform.anchorMax = Vector2.one;
        Transform book = sheet.transform;
        int day = System.Array.FindIndex(GameAssets.Levels, other => other.sceneName == level.sceneName);
        MenuBuilder.AddImage(book, "Book", GameAssets.Picture(PicturesFolder + Books[day] + ".png"), Color.white, Vector2.zero, BookSize);

        Font ink = Resources.Load<Font>(InkFontPath);
        Font italic = Resources.Load<Font>(ItalicFontPath);
        Text title = MenuBuilder.AddText(book, "Title", ink, TitleFontSize, InkColor, TitlePosition, TitleSize);
        title.alignment = TextAnchor.MiddleLeft;
        title.text = level.caption;
        MenuBuilder.AddText(book, "Close Hint", screenFont, CloseHintFontSize, CloseHintColor, CloseHintPosition, CloseHintSize).text = "J   close the journal";

        var entries = new Object[PageMiddles.Length * LinesOnPage];
        for (int i = 0; i < entries.Length; i++)
        {
            var place = new Vector2(PageMiddles[i / LinesOnPage], FirstLine - i % LinesOnPage * LineStep);
            entries[i] = Entry(book, "Line " + (i + 1), place, ink, italic);
        }
        // One line is kept for "back to the mattress".
        if (built.Tasks.Tasks.Length >= entries.Length)
        {
            Debug.LogError($"{level.name}: the journal has {entries.Length} lines, and the day has {built.Tasks.Tasks.Length} tasks.");
        }

        // The script is on the HUD and not on the book, because a script on a hidden object can't listen for the key.
        JournalView journal = hud.AddComponent<JournalView>();
        SetupTools.SetField(journal, "tasks", built.Tasks);
        SetupTools.SetField(journal, "round", built.Round);
        SetupTools.SetField(journal, "hero", built.Hero.GetComponent<FirstPersonMovement>());
        SetupTools.SetField(journal, "verses", built.Verses);
        SetupTools.SetField(journal, "book", sheet.gameObject);
        SetupTools.SetArray(journal, "entries", entries);
    }

    private static JournalEntry Entry(Transform book, string name, Vector2 place, Font ink, Font italic)
    {
        RectTransform line = SetupTools.Child(book, name).AddComponent<RectTransform>();
        line.sizeDelta = EntrySize;
        line.anchoredPosition = place;

        Image box = MenuBuilder.AddImage(line, "Box", null, InkColor, Vector2.zero, BoxSize);
        PutAtTheTop(box.rectTransform, BoxPosition);
        box.rectTransform.localRotation = Quaternion.Euler(0f, 0f, BoxTurn);
        MenuBuilder.AddImage(box.transform, "Paper", null, PaperColor, Vector2.zero, PaperInBoxSize);
        Image mark = MenuBuilder.AddImage(box.transform, "Done", null, DoneColor, Vector2.zero, MarkSize);

        Text words = MenuBuilder.AddText(line, "Task", ink, WordsFontSize, InkColor, Vector2.zero, WordsSize);
        words.alignment = TextAnchor.MiddleLeft;
        words.fontStyle = FontStyle.Bold;
        FitThePage(words);
        PutAtTheTop(words.rectTransform, WordsPosition);
        Text hint = MenuBuilder.AddText(line, "How", italic, HintFontSize, HintInkColor, Vector2.zero, HintSize);
        hint.alignment = TextAnchor.UpperLeft;
        hint.fontStyle = FontStyle.Bold;
        FitThePage(hint);
        PutAtTheTop(hint.rectTransform, HintPosition);
        Image strike = MenuBuilder.AddImage(line, "Strike", null, DoneColor, Vector2.zero, StrikeSize);
        PutAtTheTop(strike.rectTransform, StrikePosition);

        JournalEntry entry = line.gameObject.AddComponent<JournalEntry>();
        SetupTools.SetField(entry, "title", words);
        SetupTools.SetField(entry, "hint", hint);
        SetupTools.SetField(entry, "doneMark", mark.gameObject);
        SetupTools.SetField(entry, "strike", strike.rectTransform);
        return entry;
    }

    private static void FitThePage(Text line)
    {
        line.resizeTextForBestFit = true;
        line.resizeTextMinSize = SmallestFontSize;
        line.resizeTextMaxSize = line.fontSize;
    }

    private static void PutAtTheTop(RectTransform part, Vector2 position)
    {
        part.anchorMin = TopLeft;
        part.anchorMax = TopLeft;
        part.pivot = TopLeft;
        part.anchoredPosition = position;
    }
}
