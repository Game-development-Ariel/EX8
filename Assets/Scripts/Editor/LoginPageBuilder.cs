using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Builds the page of the main menu that asks who is playing: a heading, a line that explains, the field for the name,
/// three buttons (new player, played before, play without saving) and a line for messages.
/// Positions are in pixels of the reference screen (1920 by 1080), measured from the middle of the screen.
/// </summary>
public static class LoginPageBuilder
{
    private static readonly Color HeadingColor = new Color(0.9f, 0.87f, 0.8f);
    private static readonly Color QuietColor = new Color(0.86f, 0.84f, 0.78f, 0.6f);
    private static readonly Color MessageColor = new Color(1f, 0.78f, 0.45f);
    private static readonly Color FieldColor = new Color(1f, 1f, 1f, 0.09f);

    private static readonly Vector2 HeadingPosition = new Vector2(0f, 290f);
    private static readonly Vector2 HeadingSize = new Vector2(1200f, 90f);
    private const int HeadingFontSize = 60;

    private static readonly Vector2 ExplanationPosition = new Vector2(0f, 190f);
    private static readonly Vector2 ExplanationSize = new Vector2(1300f, 110f);
    private const int ExplanationFontSize = 24;

    private static readonly Vector2 FieldPosition = new Vector2(0f, 90f);
    private static readonly Vector2 FieldSize = new Vector2(560f, 72f);
    // The words in the field start this far from its edges.
    private const float FieldMargin = 20f;
    private const int FieldFontSize = 32;

    private static readonly Vector2 SignUpPosition = new Vector2(0f, -20f);
    private static readonly Vector2 SignInPosition = new Vector2(0f, -90f);
    private static readonly Vector2 GuestPosition = new Vector2(0f, -160f);

    private static readonly Vector2 MessagePosition = new Vector2(0f, -270f);
    private static readonly Vector2 MessageSize = new Vector2(1400f, 50f);
    private const int MessageFontSize = 26;

    private const string Explanation =
        "Your progress is saved under this name, and you can go on from any computer.\n" +
        "A nickname in English is enough. There is no password,\n" +
        "so anyone who knows the name can use it.";

    public static LoginPage Build(Transform menu, Font titleFont, Font smallFont)
    {
        RectTransform page = SetupTools.Child(menu, "Login Page").AddComponent<RectTransform>();
        MenuBuilder.AddText(page, "Heading", titleFont, HeadingFontSize, HeadingColor, HeadingPosition, HeadingSize).text = "Who is playing?";
        MenuBuilder.AddText(page, "Explanation", smallFont, ExplanationFontSize, QuietColor, ExplanationPosition, ExplanationSize).text = Explanation;

        InputField field = AddField(page, smallFont);
        Button signUp = MenuBuilder.AddButton(page, "New player", smallFont, SignUpPosition);
        Button signIn = MenuBuilder.AddButton(page, "I played before", smallFont, SignInPosition);
        Button guest = MenuBuilder.AddButton(page, "Play without saving", smallFont, GuestPosition);
        Text message = MenuBuilder.AddText(page, "Message", smallFont, MessageFontSize, MessageColor, MessagePosition, MessageSize);

        LoginPage login = page.gameObject.AddComponent<LoginPage>();
        SetupTools.SetField(login, "nameField", field);
        SetupTools.SetField(login, "signUpButton", signUp);
        SetupTools.SetField(login, "signInButton", signIn);
        SetupTools.SetField(login, "guestButton", guest);
        SetupTools.SetField(login, "message", message);
        // The menu decides which page is open.
        page.gameObject.SetActive(false);
        return login;
    }

    /// <summary>The field for the name: a faint box, the letters that are typed, and a quiet word that is there until then.</summary>
    private static InputField AddField(Transform page, Font font)
    {
        Image box = MenuBuilder.AddImage(page, "Name Field", null, FieldColor, FieldPosition, FieldSize);
        box.raycastTarget = true;
        var wordsSize = new Vector2(FieldSize.x - FieldMargin - FieldMargin, FieldSize.y);
        Text words = MenuBuilder.AddText(box.transform, "Words", font, FieldFontSize, HeadingColor, Vector2.zero, wordsSize);
        words.supportRichText = false;
        Text placeholder = MenuBuilder.AddText(box.transform, "Placeholder", font, FieldFontSize, QuietColor, Vector2.zero, wordsSize);
        placeholder.text = "your name";

        InputField field = box.gameObject.AddComponent<InputField>();
        field.targetGraphic = box;
        field.textComponent = words;
        field.placeholder = placeholder;
        field.characterLimit = PlayerNameRules.LongestName;
        return field;
    }
}
