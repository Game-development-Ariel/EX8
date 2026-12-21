using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Builds the marks over the heads of the guards who think, one for every guard, in his color. Sizes are in points of the screen.</summary>
public static class GuardMarkBuilder
{
    // Unity's own box with round corners.
    private const string BoxPicture = "UI/Skin/UISprite.psd";
    private const string FontPath = "LegacyRuntime.ttf";
    private static readonly Vector2 Middle = new Vector2(0.5f, 0.5f);
    private static readonly Vector2 BoxSize = new Vector2(48f, 46f);
    private const int FontSize = 36;
    private static readonly Color SignColor = new Color32(0x14, 0x0c, 0x06, 0xff);

    /// <summary>Adds the marks under everything else on the screen, so the dark of the eyes covers them too.</summary>
    public static void Build(GameObject hud, GuardVision[] guards, Camera view)
    {
        foreach (GuardVision guard in guards)
        {
            GuardBrain brain = guard.GetComponent<GuardBrain>();
            Image box = SetupTools.Child(hud.transform, guard.name + " Mark").AddComponent<Image>();
            box.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>(BoxPicture);
            box.type = Image.Type.Sliced;
            box.color = brain.Plan.characters[brain.Number].markColor;
            box.raycastTarget = false;
            box.rectTransform.sizeDelta = BoxSize;
            box.transform.SetAsFirstSibling();
            box.gameObject.layer = hud.layer;

            Text sign = SetupTools.Child(box.transform, "Sign").AddComponent<Text>();
            sign.font = Resources.GetBuiltinResource<Font>(FontPath);
            sign.fontStyle = FontStyle.Bold;
            sign.fontSize = FontSize;
            sign.alignment = TextAnchor.MiddleCenter;
            sign.color = SignColor;
            sign.raycastTarget = false;
            sign.rectTransform.anchorMin = Middle;
            sign.rectTransform.anchorMax = Middle;
            sign.rectTransform.sizeDelta = BoxSize;
            sign.gameObject.layer = hud.layer;

            GuardMark mark = hud.AddComponent<GuardMark>();
            SetupTools.SetField(mark, "guard", brain);
            SetupTools.SetField(mark, "view", view);
            SetupTools.SetField(mark, "box", box.rectTransform);
            SetupTools.SetField(mark, "sign", sign);
        }
    }
}
