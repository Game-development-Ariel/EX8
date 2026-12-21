using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

/// <summary>
/// Tests of the music in the real scene of day 23: the layers start together, the journal puts them behind a wall,
/// and a catch leaves only the blows. The rules of the volumes themselves are in MusicMixTests.
/// </summary>
public class LevelSoundTests
{
    private const int FramesToLoad = 2;
    private const float WakeUpLimitSeconds = 30f;
    private const int TestLimitMilliseconds = 120000;
    // The music follows the computer's clock, so these are real seconds. They are enough for the slowest layer.
    private const float SecondsToSettle = 4f;
    private const float SecondsToCut = 0.5f;
    private const float AlmostSilent = 0.01f;

    private readonly FastClock clock = new FastClock();
    private AudioSource tunnel;
    private AudioSource muffledTunnel;

    [UnitySetUp]
    public IEnumerator WakeUp()
    {
        RestartNote.Clear();
        PlayerSession.Current.PlayAsGuest();
        clock.Start();
        SceneManager.LoadScene(GameFiles.Level(GameFiles.Easy).sceneName);
        for (int i = 0; i < FramesToLoad; i++)
        {
            yield return null;
        }
        FirstPersonMovement hero = Object.FindAnyObjectByType<FirstPersonMovement>(FindObjectsInactive.Include);
        float limit = Time.time + WakeUpLimitSeconds;
        yield return new WaitUntil(() => hero.enabled || Time.time > limit);
        tunnel = GameObject.Find("tunnel").GetComponent<AudioSource>();
        muffledTunnel = GameObject.Find("tunnel Muffled").GetComponent<AudioSource>();
        yield return new WaitForSecondsRealtime(SecondsToSettle);
    }

    [UnityTearDown]
    public IEnumerator LeaveTheScene()
    {
        GameTime.Go(this);
        _ = PlayerSession.Current.Leave();
        Scene scene = SceneManager.GetActiveScene();
        SceneManager.SetActiveScene(SceneManager.CreateScene("After Sound " + Time.frameCount));
        yield return SceneManager.UnloadSceneAsync(scene);
        clock.Stop();
    }

    [UnityTest]
    [Timeout(TestLimitMilliseconds)]
    public IEnumerator TheTunnelIsHeardFromTheStart()
    {
        Assert.Greater(tunnel.volume, AlmostSilent);
        Assert.Less(muffledTunnel.volume, AlmostSilent);
        yield return null;
    }

    [UnityTest]
    [Timeout(TestLimitMilliseconds)]
    public IEnumerator TheHumOfTheLampsIsGoneAndEveryGuardHasHisSteps()
    {
        Assert.IsEmpty(Object.FindObjectsByType<LoopOnEvent>(FindObjectsInactive.Include, FindObjectsSortMode.None));
        Assert.IsEmpty(Object.FindObjectsByType<WalkingSteps>(FindObjectsInactive.Include, FindObjectsSortMode.None));
        foreach (GuardBrain guard in Object.FindObjectsByType<GuardBrain>(FindObjectsSortMode.None))
        {
            Assert.IsNotNull(guard.GetComponent<GuardStepSounds>(), guard.name);
        }
        yield return null;
    }

    [UnityTest]
    [Timeout(TestLimitMilliseconds)]
    public IEnumerator ACatchLeavesOnlyTheBlows()
    {
        Object.FindAnyObjectByType<GuardTeam>().Catch(Object.FindAnyObjectByType<GuardBrain>());
        yield return new WaitForSecondsRealtime(SecondsToCut);

        Assert.IsTrue(Object.FindAnyObjectByType<HeroEars>().Now.IsBeaten);
        Assert.Less(tunnel.volume, AlmostSilent);
    }

    [UnityTest]
    [Timeout(TestLimitMilliseconds)]
    public IEnumerator WhileHeReadsTheMusicGoesBehindAWall()
    {
        // The time stands, so no guard comes close meanwhile and changes the music.
        GameTime.Stop(this);
        using (var input = new FakeInput())
        {
            input.Hold(UnityEngine.InputSystem.Key.J);
            yield return new WaitForSecondsRealtime(SecondsToSettle);
        }

        Assert.IsTrue(Object.FindAnyObjectByType<HeroEars>().Now.IsReading);
        Assert.Less(tunnel.volume, AlmostSilent);
        Assert.Greater(muffledTunnel.volume, AlmostSilent);
    }
}
