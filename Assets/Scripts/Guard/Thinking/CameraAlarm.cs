using UnityEngine;

/// <summary>
/// A security camera in a level where guards think. A camera can't catch anybody: when it is sure that it sees the hero, it calls the guards,
/// and rests for a while.
/// </summary>
[RequireComponent(typeof(CameraEyes))]
public class CameraAlarm : MonoBehaviour
{
    [SerializeField] private GuardTeam team;

    private CameraEyes eyes;

    private void Awake()
    {
        eyes = GetComponent<CameraEyes>();
    }

    private void Update()
    {
        if (eyes.Exposure >= 1f)
        {
            eyes.Rest();
            team.CameraSawHero();
        }
    }
}
