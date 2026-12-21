using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

/// <summary>
/// Builds the main menu on the HUD: a black screen with a weak, trembling glow like a far bulb, the game's name,
/// the buttons (Continue, Begin, one button for every level, How to play, and who is playing), a page with the keys,
/// and the page that asks who is playing (LoginPageBuilder).
/// The buttons are plain words that light up when chosen. Begin plays the opening and the tutorial in this scene,
/// and a level's button opens that level's scene, so every level can be chosen and tested from the first screen.
/// Positions are in pixels of the reference screen (1920 by 1080), measured from the middle of the screen.
/// </summary>
public static class MenuBuilder
{
    // Everything on the menu is measured from the middle of its parent: (0.5, 0.5) is half way across and half way up.
    private static readonly Vector2 Middle = new Vector2(0.5f, 0.5f);

    private static readonly Color TitleColor = new Color(0.9f, 0.87f, 0.8f);
    private static readonly Color QuietColor = new Color(0.86f, 0.84f, 0.78f, 0.5f);
    private static readonly Color GlowColor = new Color(1f, 0.72f, 0.42f, 0.2f);

    // A button's words in its three states: waiting, chosen (mouse over it or reached with the arrow keys), and being pressed.
    private static readonly Color ButtonWaiting = new Color(0.62f, 0.6f, 0.56f);
    private static readonly Color ButtonChosen = new Color(1f, 0.85f, 0.55f);
    private static readonly Color ButtonPressed = new Color(1f, 0.95f, 0.8f);
    private static readonly Vector2 ButtonSize = new Vector2(520f, 64f);
    private const int ButtonFontSize = 34;
    private const float ButtonFadeSeconds = 0.12f;

    private const string Title = "Light in the Tunnel";
    private const string Subtitle = "T H E   F I R S T   D A Y S";
    private const string Warning = "This game deals with captivity and violence.";
    private const string Keys =
        "MOUSE      look around\n" +
        "W A S D    walk\n" +
        "E          use what is in front of you. Hold it for work, like digging or praying\n" +
        "Q          hide the opening in the wall with the blanket, or push it aside\n" +
        "R          eat or drink what you carry. In your cell: what is in the box\n" +
        "J          your journal: what to do, and why\n" +
        "F          your lamp, on and off (from day 140)\n" +
        "ENTER      skip the opening, and go on after a day\n" +
        "ESC        pause\n\n" +
        "Do the tasks in your journal, and keep food in the box in your cell.\n" +
        "Stay out of the light of the guards and the cameras.\n" +
        "Come back before they look into the cell, and hide the opening. You can pray on the mattress.\n" +
        "In your tunnel you need the lamp to dig. When steps come close: stop, light out, wait.\n" +
        "Hope keeps you moving. Do not let it run out.";

    // The buttons of the first page, from the top down, this far apart. They stand in the middle of the screen's width.
    private const float FirstButtonY = -40f;
    private const float ButtonSpacing = 70f;
    private const float ButtonX = 0f;
    // Continue stands above the others, and only a player who finished a stage sees it.
    private const float ContinueButtonY = FirstButtonY + ButtonSpacing;

    // The weak glow behind the game's name: a square this wide, above the middle of the screen.
    private static readonly Vector2 GlowPosition = new Vector2(0f, 230f);
    private const float GlowWidth = 1500f;

    // The first page: the game's name, the line under it, and the warning at the bottom of the screen.
    private static readonly Vector2 TitlePosition = new Vector2(0f, 190f);
    private static readonly Vector2 TitleSize = new Vector2(1600f, 160f);
    private const int TitleFontSize = 104;
    private static readonly Vector2 SubtitlePosition = new Vector2(0f, 95f);
    private static readonly Vector2 SubtitleSize = new Vector2(1200f, 40f);
    private const int SubtitleFontSize = 24;
    private static readonly Vector2 WarningPosition = new Vector2(0f, -470f);
    private static readonly Vector2 WarningSize = new Vector2(1400f, 36f);
    private const int WarningFontSize = 20;

    // The second page: its heading, the list of keys, and the Back button under the list.
    private static readonly Vector2 HeadingPosition = new Vector2(0f, 390f);
    private static readonly Vector2 HeadingSize = new Vector2(1200f, 90f);
    private const int HeadingFontSize = 60;
    private static readonly Vector2 KeysPosition = new Vector2(0f, 10f);
    private static readonly Vector2 KeysSize = new Vector2(1540f, 640f);
    private const int KeysFontSize = 26;
    private const float KeysLineSpacing = 1.25f;
    private static readonly Vector2 BackButtonPosition = new Vector2(0f, -370f);

    public static GameObject Build(GameObject hud, Font titleFont, Font smallFont)
    {
        AddEventSystem();
        // Without a raycaster the canvas doesn't know which button the mouse is over.
        hud.AddComponent<GraphicRaycaster>();

        Image background = AddImage(hud.transform, "Main Menu", null, Color.black, Vector2.zero, Vector2.zero);
        background.rectTransform.anchorMin = Vector2.zero;
        background.rectTransform.anchorMax = Vector2.one;
        // The background takes the clicks, so nothing behind the menu can be pressed.
        background.raycastTarget = true;
        CanvasGroup group = background.gameObject.AddComponent<CanvasGroup>();

        Image glow = AddImage(background.transform, "Glow", GameAssets.GlowSprite, GlowColor, GlowPosition, Vector2.one * GlowWidth);
        glow.gameObject.AddComponent<ImageFlicker>();

        Transform first = SetupTools.Child(background.transform, "First Page").AddComponent<RectTransform>();
        AddText(first, "Title", titleFont, TitleFontSize, TitleColor, TitlePosition, TitleSize).text = Title;
        AddText(first, "Subtitle", smallFont, SubtitleFontSize, QuietColor, SubtitlePosition, SubtitleSize).text = Subtitle;
        Button continueButton = AddButton(first, "Continue", smallFont, new Vector2(ButtonX, ContinueButtonY));
        float y = FirstButtonY;
        Button begin = AddButton(first, "Begin", smallFont, new Vector2(ButtonX, y));
        foreach (LevelSettings level in GameAssets.Levels)
        {
            y -= ButtonSpacing;
            Button button = AddButton(first, level.menuLabel, smallFont, new Vector2(ButtonX, y));
            var fields = new UnityEditor.SerializedObject(button.gameObject.AddComponent<LoadSceneButton>());
            fields.FindProperty("sceneName").stringValue = level.sceneName;
            fields.ApplyModifiedPropertiesWithoutUndo();
        }
        y -= ButtonSpacing;
        Button howTo = AddButton(first, "How to play", smallFont, new Vector2(ButtonX, y));
        y -= ButtonSpacing;
        Button changePlayer = AddButton(first, "Change player", smallFont, new Vector2(ButtonX, y));
        AddText(first, "Warning", smallFont, WarningFontSize, QuietColor, WarningPosition, WarningSize).text = Warning;

        Transform second = SetupTools.Child(background.transform, "How to Play Page").AddComponent<RectTransform>();
        AddText(second, "Heading", titleFont, HeadingFontSize, TitleColor, HeadingPosition, HeadingSize).text = "How to play";
        Text keys = AddText(second, "Keys", smallFont, KeysFontSize, TitleColor, KeysPosition, KeysSize);
        keys.alignment = TextAnchor.MiddleLeft;
        keys.lineSpacing = KeysLineSpacing;
        keys.text = Keys;
        Button back = AddButton(second, "Back", smallFont, BackButtonPosition);

        MainMenu menu = background.gameObject.AddComponent<MainMenu>();
        SetupTools.SetField(menu, "gameStarted", GameAssets.GameStarted);
        SetupTools.SetField(menu, "menu", group);
        SetupTools.SetField(menu, "firstPage", first.gameObject);
        SetupTools.SetField(menu, "beginButton", begin);
        SetupTools.SetField(menu, "howToPlayButton", howTo);
        SetupTools.SetField(menu, "howToPlayPage", second.gameObject);
        SetupTools.SetField(menu, "backButton", back);
        SetupTools.SetField(menu, "continueButton", continueButton);
        SetupTools.SetField(menu, "continueWords", continueButton.GetComponent<Text>());
        SetupTools.SetField(menu, "changePlayerButton", changePlayer);
        SetupTools.SetField(menu, "changePlayerWords", changePlayer.GetComponent<Text>());
        SetupTools.SetArray(menu, "levels", GameAssets.Levels);
        SetupTools.SetField(menu, "loginPage", LoginPageBuilder.Build(background.transform, titleFont, smallFont));
        return background.gameObject;
    }

    /// <summary>The object that sends mouse and keyboard input to the buttons. A scene needs exactly one.</summary>
    public static void AddEventSystem()
    {
        var eventSystem = new GameObject("EventSystem");
        eventSystem.AddComponent<EventSystem>();
        eventSystem.AddComponent<InputSystemUIInputModule>();
    }

    /// <summary>A button that is only words. The words change color when the button is chosen and when it is pressed.</summary>
    public static Button AddButton(Transform parent, string label, Font font, Vector2 position)
    {
        Text text = AddText(parent, label + " Button", font, ButtonFontSize, Color.white, position, ButtonSize);
        text.text = label;
        text.raycastTarget = true; // The words themselves are what the mouse clicks.
        // A long line (a player's name, or the level to continue from) goes on past the button's edges and is not cut.
        text.horizontalOverflow = HorizontalWrapMode.Overflow;

        Button button = text.gameObject.AddComponent<Button>();
        button.targetGraphic = text;
        ColorBlock colors = button.colors;
        colors.normalColor = ButtonWaiting;
        colors.highlightedColor = ButtonChosen;
        colors.selectedColor = ButtonChosen;
        colors.pressedColor = ButtonPressed;
        colors.fadeDuration = ButtonFadeSeconds;
        button.colors = colors;
        return button;
    }

    public static Image AddImage(Transform parent, string name, Sprite sprite, Color color, Vector2 position, Vector2 size)
    {
        Image image = SetupTools.Child(parent, name).AddComponent<Image>();
        image.sprite = sprite;
        image.color = color;
        image.raycastTarget = false;
        Place(image.rectTransform, position, size);
        return image;
    }

    public static Text AddText(Transform parent, string name, Font font, int fontSize, Color color, Vector2 position, Vector2 size)
    {
        Text text = SetupTools.Child(parent, name).AddComponent<Text>();
        text.font = font;
        text.fontSize = fontSize;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = color;
        text.raycastTarget = false;
        Place(text.rectTransform, position, size);
        return text;
    }

    public static void Place(RectTransform rect, Vector2 position, Vector2 size)
    {
        rect.anchorMin = Middle;
        rect.anchorMax = Middle;
        rect.pivot = Middle;
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
    }
}
