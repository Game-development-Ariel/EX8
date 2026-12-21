using UnityEngine;

/// <summary>
/// A security camera in a level where guards think. A camera can't catch anybody: when it is sure that it sees the hero, it calls the guards.
/// </summary>
[RequireComponent(typeof(GuardVision))]
public class CameraAlarm : MonoBehaviour
{
    [SerializeField] private GuardTeam team;

    private GuardVision eyes;
    private bool isCalling;

    private void Awake()
    {
        eyes = GetComponent<GuardVision>();
    }

    private void Update()
    {
        bool isSure = eyes.Exposure >= 1f;
        // One call for every time it is sure, and not one in every frame.
        if (isSure && !isCalling)
        {
            team.CameraSawHero();
        }
        isCalling = isSure;
    }
}
