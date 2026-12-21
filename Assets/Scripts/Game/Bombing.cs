using System.Collections;
using UnityEngine;

/// <summary>
/// The bombings of the later levels: every minute and a half or so a far explosion shakes the tunnel, and the power falls
/// for a few seconds. When the script is turned off (the day ended) the bombings stop. While the power is out the security cameras
/// are blind and the bulbs are dark: a chance to cross, not a must.
/// </summary>
public class Bombing : MonoBehaviour
{
    [SerializeField] private GameEvent heroAwake;
    [SerializeField] private MainPower power;

    [Tooltip("Raised with every explosion. The sound, the shaking and the hero's thought listen to it")]
    [SerializeField] private GameEvent explosion;

    [Tooltip("Seconds from one bombing to the next. About 90 in the design")]
    [SerializeField] private float secondsBetween = 90f;

    [Tooltip("Seconds the power stays out. 5 in the design")]
    [SerializeField] private float secondsOfDarkness = 5f;

    private void OnEnable()
    {
        heroAwake.Subscribe(Begin);
    }

    private void OnDisable()
    {
        heroAwake.Unsubscribe(Begin);
        // Turning the script off does not stop a routine that is already running, so it is stopped here.
        // Without this the bombings would go on after the day ended, and turn the cameras on again.
        StopAllCoroutines();
    }

    private void Begin()
    {
        StartCoroutine(BombAgainAndAgain());
    }

    private IEnumerator BombAgainAndAgain()
    {
        while (true)
        {
            yield return new WaitForSeconds(secondsBetween);
            explosion.Raise();
            power.SetBlasted(true);
            yield return new WaitForSeconds(secondsOfDarkness);
            power.SetBlasted(false);
        }
    }
}
