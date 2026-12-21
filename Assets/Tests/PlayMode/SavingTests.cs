using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

/// <summary>
/// Tests of the saving in the real scenes: what a stage writes down, and what the menu shows.
/// They play as a guest, so nothing is sent to the cloud.
/// </summary>
public class SavingTests
{
    private const int FramesToLoad = 2;
    private const float WakeUpLimitSeconds = 30f;

    private readonly FastClock clock = new FastClock();

    [SetUp]
    public void PlayAsGuest()
    {
        RestartNote.Clear();
        PlayerSession.Current.PlayAsGuest();
    }

    [UnityTearDown]
    public IEnumerator LeaveTheScene()
    {
        clock.Stop();
        _ = PlayerSession.Current.Leave();
        Scene scene = SceneManager.GetActiveScene();
        SceneManager.SetActiveScene(SceneManager.CreateScene("After Saving " + Time.frameCount));
        yield return SceneManager.UnloadSceneAsync(scene);
    }

    [UnityTest]
    public IEnumerator AWonLevelIsWrittenDown()
    {
        string scene = GameFiles.Level(GameFiles.Easy).sceneName;
        yield return WakeUpIn(scene);
        // Two guards who see him together raise the catch twice, and it is one catch.
        GameFiles.Event(GameFiles.PlayerCaught).Raise();
        GameFiles.Event(GameFiles.PlayerCaught).Raise();
        yield return null;
        GameFiles.Event(GameFiles.LevelWon).Raise();
        // After the end nothing is counted any more.
        GameFiles.Event(GameFiles.PlayerCaught).Raise();

        StageRecord record = PlayerSession.Current.Save.Stage(scene);
        Assert.AreEqual(1, record.tries);
        Assert.AreEqual(1, record.catches);
        Assert.AreEqual(1, record.wins);
        Assert.AreEqual(0, record.daysLost);
        Assert.Greater(record.secondsPlayed, 0f);
        Assert.AreEqual(2, PlayerSession.Current.Save.stagesDone, "The tutorial and the easy level are behind him.");
    }

    [UnityTest]
    public IEnumerator ALostDayIsWrittenDownAndTheProgressStays()
    {
        string scene = GameFiles.Level(GameFiles.Medium).sceneName;
        yield return WakeUpIn(scene);
        GameFiles.Event(GameFiles.DayLost).Raise();

        StageRecord record = PlayerSession.Current.Save.Stage(scene);
        Assert.AreEqual(1, record.daysLost);
        Assert.AreEqual(0, record.wins);
        Assert.AreEqual(0, PlayerSession.Current.Save.stagesDone);
    }

    [UnityTest]
    public IEnumerator TheMenuAsksWhoIsPlayingOnlyOnce()
    {
        _ = PlayerSession.Current.Leave();
        yield return Load(GameFiles.TutorialScene);
        Assert.IsNotNull(Object.FindAnyObjectByType<LoginPage>(), "The login page should be open.");
        Assert.IsNull(GameObject.Find("Begin Button"));

        GameObject.Find("Play without saving Button").GetComponent<Button>().onClick.Invoke();
        Assert.IsNull(Object.FindAnyObjectByType<LoginPage>());
        Assert.IsNotNull(GameObject.Find("Begin Button"));

        yield return Load(GameFiles.TutorialScene);
        Assert.IsNull(Object.FindAnyObjectByType<LoginPage>(), "He already chose.");
    }

    [UnityTest]
    public IEnumerator ABadNameIsRefusedBeforeTheCloudIsAsked()
    {
        _ = PlayerSession.Current.Leave();
        yield return Load(GameFiles.TutorialScene);
        Object.FindAnyObjectByType<InputField>().text = "a";
        GameObject.Find("New player Button").GetComponent<Button>().onClick.Invoke();

        Assert.AreEqual(PlayerNameRules.Problem("a"), GameObject.Find("Message").GetComponent<Text>().text);
        Assert.IsNotNull(Object.FindAnyObjectByType<LoginPage>());
    }

    [UnityTest]
    public IEnumerator ContinueOpensTheNextLevel()
    {
        yield return Load(GameFiles.TutorialScene);
        Assert.IsNull(GameObject.Find("Continue Button"), "A new player has nothing to continue.");

        PlayerSession.Current.Save.FinishStage(1);
        yield return Load(GameFiles.TutorialScene);
        GameObject.Find("Continue Button").GetComponent<Button>().onClick.Invoke();
        yield return null;
        yield return null;
        Assert.AreEqual(GameFiles.Level(GameFiles.Medium).sceneName, SceneManager.GetActiveScene().name);
    }

    [UnityTest]
    public IEnumerator AfterTheLastLevelThereIsNothingToContinue()
    {
        PlayerSession.Current.Save.FinishStage(3);
        yield return Load(GameFiles.TutorialScene);
        Assert.IsNull(GameObject.Find("Continue Button"));
    }

    private IEnumerator WakeUpIn(string scene)
    {
        clock.Start();
        yield return Load(scene);
        FirstPersonMovement movement = Object.FindAnyObjectByType<FirstPersonMovement>(FindObjectsInactive.Include);
        float limit = Time.time + WakeUpLimitSeconds;
        yield return new WaitUntil(() => movement.enabled || Time.time > limit);
        Assert.IsTrue(movement.enabled, "The hero should wake up.");
    }

    private static IEnumerator Load(string scene)
    {
        SceneManager.LoadScene(scene);
        for (int i = 0; i < FramesToLoad; i++)
        {
            yield return null;
        }
    }
}
