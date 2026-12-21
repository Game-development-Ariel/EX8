using UnityEngine;

/// <summary>
/// The hero can't walk or look around during the opening film, while his eyes are shut after being caught, and after the stage ends.
/// It turns his movement scripts on when he wakes up or recovers, and off when he is caught or the stage is won.
/// </summary>
public class PlayerFreeze : MonoBehaviour
{
    [SerializeField] private FirstPersonMovement movement;
    [SerializeField] private MouseLook look;

    [Tooltip("Catches the mouse for the game on a click. It stops with the look, so a click in a menu stays a click")]
    [SerializeField] private MouseCatcher mouse;

    [Tooltip("The hero's hands (the action key, and in a level with a blanket its key too). They stop with the legs")]
    [SerializeField] private Interactor[] hands = new Interactor[0];

    [Tooltip("Raised when the eyes are open after the opening. From then the player controls the hero")]
    [SerializeField] private GameEvent heroAwake;

    [SerializeField] private GameEvent playerCaught;

    [Tooltip("Raised when the eyes are open again after being caught")]
    [SerializeField] private GameEvent heroRecovered;

    [SerializeField] private GameEvent levelWon;

    [Tooltip("Raised in a level when the hope ran out and the day is lost. The hero stops for good then too. Empty in the tutorial")]
    [SerializeField] private GameEvent dayLost;

    // After the stage is won or the day is lost the hero stays frozen, even if a catch and a recovery come later.
    private bool isWon;

    private void Awake()
    {
        SetFrozen(true);
    }

    private void OnEnable()
    {
        heroAwake.Subscribe(Release);
        playerCaught.Subscribe(Freeze);
        heroRecovered.Subscribe(Release);
        levelWon.Subscribe(FreezeForGood);
        if (dayLost != null)
        {
            dayLost.Subscribe(FreezeForGood);
        }
    }

    private void OnDisable()
    {
        heroAwake.Unsubscribe(Release);
        playerCaught.Unsubscribe(Freeze);
        heroRecovered.Unsubscribe(Release);
        levelWon.Unsubscribe(FreezeForGood);
        if (dayLost != null)
        {
            dayLost.Unsubscribe(FreezeForGood);
        }
    }

    private void Release()
    {
        if (!isWon)
        {
            SetFrozen(false);
        }
    }

    private void Freeze()
    {
        SetFrozen(true);
    }

    private void FreezeForGood()
    {
        isWon = true;
        SetFrozen(true);
    }

    private void SetFrozen(bool frozen)
    {
        movement.enabled = !frozen;
        look.enabled = !frozen;
        mouse.enabled = !frozen;
        foreach (Interactor hand in hands)
        {
            hand.enabled = !frozen;
        }
    }
}
