using UnityEngine;

/// <summary>
/// The map simulation runs in a browser, which mixes a see-through color with what is behind it by the numbers of the screen.
/// Unity mixes the light itself, and then the same see-through black looks much weaker. Here a dark color gets the
/// transparency that makes it look in the game as it looks in the browser.
/// </summary>
public static class BrowserColor
{
    // From the numbers of the screen to light.
    private const float Gamma = 2.2f;

    public static Color Dark(float red, float green, float blue, float alpha)
    {
        return new Color(red, green, blue, Cover(alpha));
    }

    /// <summary>How much a dark color has to cover here, to cover as much as in the browser.</summary>
    public static float Cover(float alpha)
    {
        return 1f - Mathf.Pow(1f - alpha, Gamma);
    }
}
