using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The black of closed eyes. After the opening film the eyes open slowly, close once more like a heavy blink, and open.
/// When they are open it raises EyesOpen, and the frozen days begin.
/// The same black closes when the hero is caught, for as long as the blows are heard, and then raises HeroRecovered.
/// It closes for good when the stage ends.
/// </summary>
public class EyesOpening : MonoBehaviour
{
    [SerializeField] private Image black;

    [Header("Events")]
    [SerializeField] private GameEvent openingFinished;
    [SerializeField] private GameEvent eyesOpen;
    [SerializeField] private GameEvent playerCaught;

    [Tooltip("Raised when the eyes are open again after being caught. From then the player controls the hero again")]
    [SerializeField] private GameEvent heroRecovered;

    [SerializeField] private GameEvent levelWon;

    [Tooltip("Raised in a level when the day is lost. The eyes stay closed until it starts again. Empty in the tutorial")]
    [SerializeField] private GameEvent dayLost;

    [Header("Waking up")]
    [Tooltip("How open the eyes are after the first try, from 0 (shut) to 1 (open)")]
    [Range(0f, 1f)]
    [SerializeField] private float firstOpening = 0.6f;

    [Tooltip("Seconds of each slow move of the eyelids: the first opening, the full opening, and the closing at the end of the stage")]
    [SerializeField] private float secondsToOpen = 2.5f;

    [Tooltip("Seconds the eyes take to shut again between the two openings, like a heavy blink")]
    [SerializeField] private float secondsOfBlink = 0.7f;

    [Header("Caught, and the end of the stage")]
    [Tooltip("Seconds the eyes take to shut when he is caught")]
    [SerializeField] private float secondsToClose = 0.12f;

    [Tooltip("Seconds from the first blow until he can move again. The eyes are shut all this time")]
    [SerializeField] private float secondsOfBlows = 3.4f;

    [Tooltip("Seconds the eyes take to open after the blows. He already controls himself")]
    [SerializeField] private float secondsToOpenAfterBlows = 1.4f;

    [Tooltip("Seconds after the stage ends before the eyes start to close for good")]
    [SerializeField] private float secondsBeforeEndFade = 2f;

    // True from a catch until the blows are over.
    private bool isBeaten;

    private void OnEnable()
    {
        openingFinished.Subscribe(WakeUp);
        playerCaught.Subscribe(Blink);
        levelWon.Subscribe(CloseForTheNight);
        if (dayLost != null)
        {
            dayLost.Subscribe(StayShut);
        }
    }

    private void OnDisable()
    {
        openingFinished.Unsubscribe(WakeUp);
        playerCaught.Unsubscribe(Blink);
        levelWon.Unsubscribe(CloseForTheNight);
        if (dayLost != null)
        {
            dayLost.Unsubscribe(StayShut);
        }
    }

    private void WakeUp()
    {
        Restart(WakeUpSlowly());
    }

    private void Blink()
    {
        Restart(BlinkWhenCaught());
    }

    private void CloseForTheNight()
    {
        Restart(CloseSlowly());
    }

    // The level starts again in a moment. When it was lost with a catch the eyes are already closing, and the blows go on.
    private void StayShut()
    {
        if (!isBeaten)
        {
            StopAllCoroutines();
            Color color = black.color;
            color.a = 1f;
            black.color = color;
        }
    }

    private void Restart(IEnumerator fade)
    {
        StopAllCoroutines();
        StartCoroutine(fade);
    }

    private IEnumerator WakeUpSlowly()
    {
        // The black's alpha is the opposite of how open the eyes are.
        yield return FadeTo(1f - firstOpening, secondsToOpen);
        yield return FadeTo(1f, secondsOfBlink);
        yield return FadeTo(0f, secondsToOpen);
        eyesOpen.Raise();
    }

    private IEnumerator BlinkWhenCaught()
    {
        isBeaten = true;
        yield return FadeTo(1f, secondsToClose);
        yield return new WaitForSeconds(secondsOfBlows - secondsToClose);
        isBeaten = false;
        heroRecovered.Raise();
        yield return FadeTo(0f, secondsToOpenAfterBlows, true);
    }

    private IEnumerator CloseSlowly()
    {
        yield return new WaitForSeconds(secondsBeforeEndFade);
        yield return FadeTo(1f, secondsToOpen);
    }

    // startsSlowly is for eyes that are heavy at first, and then open at once.
    private IEnumerator FadeTo(float alpha, float seconds, bool startsSlowly = false)
    {
        Color color = black.color;
        float start = color.a;
        for (float passed = 0f; passed < seconds; passed += Time.deltaTime)
        {
            float part = passed / seconds;
            color.a = Mathf.Lerp(start, alpha, startsSlowly ? part * part : part);
            black.color = color;
            yield return null;
        }
        color.a = alpha;
        black.color = color;
    }
}
