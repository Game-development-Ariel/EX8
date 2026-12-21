using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// What happens when the day is lost: his eyes are closed, and the level starts again from its beginning. Every try starts from the
/// same state, as the design asks. There are two ways to lose a day, and the new try begins with the words that say which one it was.
/// </summary>
public class DayEnd : MonoBehaviour
{
    [SerializeField] private GameEvent dayLost;

    [Tooltip("Knows if the day was lost because of too many catches")]
    [SerializeField] private LevelRound round;

    [Tooltip("The words when the hope ran out for the second time")]
    [SerializeField] private string wordsWhenHopeIsGone = "The hope is gone, and my eyes closed. The day is lost. Trying again.";

    [Tooltip("The words after too many catches. {0} is how many")]
    [SerializeField] private string wordsAfterCatches = "They caught me {0} times. The day is lost, and it starts again from the beginning.";

    [Tooltip("Seconds until the level starts again after a catch: as long as the blows are heard")]
    [SerializeField] private float secondsOfBlows = 3.4f;

    private void OnEnable()
    {
        dayLost.Subscribe(End);
    }

    private void OnDisable()
    {
        dayLost.Unsubscribe(End);
    }

    private void End()
    {
        DayNote.Leave(round.WasCaughtTooOften ? string.Format(wordsAfterCatches, round.Catches) : wordsWhenHopeIsGone);
        StartCoroutine(Restart(round.WasCaughtTooOften ? secondsOfBlows : 0f));
    }

    private static IEnumerator Restart(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        // The new scene begins with closed eyes.
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
