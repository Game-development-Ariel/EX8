using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

/// <summary>
/// Builds the game for the browser. The method is public so it can also run from the command line
/// (Unity -batchmode -executeMethod ProjectBuilder.BuildWebGL).
/// </summary>
public static class ProjectBuilder
{
    // Outside the project folder (next to it), so the build never gets into git.
    private const string WebGLFolder = "../ex8-new-webgl-build";
    private const string TestWebGLFolder = "../ex8-new-webgl-build-test";

    // The most pixels the game draws in the place of one, in every direction.
    private const float MostPixels = 1.5f;

    // With this word the test menu (Assets/Testing) is compiled into the build. Without it the menu does not exist.
    private const string TestMenuDefine = "TUNNEL_TEST_MENU";

    /// <summary>
    /// Builds every scene from code: the levels first, and then the tutorial, whose main menu has a button for every level.
    /// Also runs from the command line (Unity -batchmode -executeMethod ProjectBuilder.BuildAllScenes).
    /// </summary>
    [MenuItem("Tools/Tunnel/Build All Scenes")]
    public static void BuildAllScenes()
    {
        EndingBuilder.Build();
        LevelSceneBuilder.BuildAll();
        SceneBuilder.Build();
    }

    /// <summary>Builds the game into ../ex8-new-webgl-build, ready to zip and upload to itch.io.</summary>
    [MenuItem("Tools/Tunnel/Build WebGL")]
    public static void BuildWebGL()
    {
        BuildWebGL(WebGLFolder);
    }

    /// <summary>Builds the game with the test menu (the T key) into ../ex8-new-webgl-build-test. For us only: never upload it.</summary>
    [MenuItem("Tools/Tunnel/Build Test WebGL")]
    public static void BuildTestWebGL()
    {
        BuildWebGL(TestWebGLFolder, TestMenuDefine);
    }

    private static void BuildWebGL(string folder, params string[] extraDefines)
    {
        // Gzip with the fallback loader works on itch.io, which doesn't send the compression headers.
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
        PlayerSettings.WebGL.decompressionFallback = true;

        Directory.CreateDirectory(folder);
        var options = new BuildPlayerOptions
        {
            // The tutorial with the main menu first, and then every level.
            scenes = GameAssets.ScenesInTheBuild(),
            locationPathName = folder,
            target = BuildTarget.WebGL,
            extraScriptingDefines = extraDefines,
        };
        BuildResult result = BuildPipeline.BuildPlayer(options).summary.result;
        Debug.Log("WebGL build: " + result);
        if (result == BuildResult.Succeeded)
        {
            MakeThePageFillTheWindow(folder);
            LimitThePixels(folder);
        }
    }

    /// <summary>
    /// A sharp screen (like a Mac's) has four pixels in the place of one, and drawing them all makes the game slow.
    /// The map simulation draws up to one and a half in every direction, and so does the game, on every computer and phone.
    /// Unity's page has a line for it only for phones, so the limit goes where the page starts loading the game, for everyone.
    /// </summary>
    private static void LimitThePixels(string folder)
    {
        string page = folder + "/index.html";
        const string startsLoading = "document.querySelector(\"#unity-loading-bar\").style.display = \"block\";";
        string limit = $"config.devicePixelRatio = Math.min(window.devicePixelRatio, {MostPixels.ToString(System.Globalization.CultureInfo.InvariantCulture)});";
        string html = File.ReadAllText(page);
        if (!html.Contains(startsLoading))
        {
            Debug.LogWarning("WebGL page: the place of the pixel limit was not found, so the game draws every pixel of the screen.");
            return;
        }
        File.WriteAllText(page, html.Replace(startsLoading, limit + "\n      " + startsLoading));
        Debug.Log("WebGL page: the pixels are limited.");
    }

    /// <summary>
    /// Unity's web page draws the game at a fixed size on a computer, so a smaller window (like the itch.io frame) shows only part of it.
    /// On a phone the page fills the window instead. After the build, the computer gets the phone's behavior:
    /// the game fills the window at any size, and the HUD scales with it.
    /// </summary>
    private static void MakeThePageFillTheWindow(string folder)
    {
        string page = folder + "/index.html";
        string fixedSize =
            $"canvas.style.width = \"{PlayerSettings.defaultWebScreenWidth}px\";\n" +
            $"        canvas.style.height = \"{PlayerSettings.defaultWebScreenHeight}px\";";
        const string fillTheWindow =
            "document.querySelector(\"#unity-container\").className = \"unity-mobile\";\n" +
            "        canvas.className = \"unity-mobile\";";
        string html = File.ReadAllText(page);
        if (!html.Contains(fixedSize))
        {
            Debug.LogWarning("WebGL page: the fixed size was not found, so the game keeps Unity's size on a computer.");
            return;
        }
        File.WriteAllText(page, html.Replace(fixedSize, fillTheWindow));
        Debug.Log("WebGL page: the game fills the window.");
    }
}
