using UnityEngine;

/// <summary>A verse the hero finds in the tunnel. From then on he can pray with it, and new words reach him like the first time.</summary>
[RequireComponent(typeof(Interactable))]
public class VerseOnTheWall : MonoBehaviour
{
    [SerializeField] private Prayer prayer;

    [Tooltip("The verse, in normal Hebrew order. The thought line turns it for the screen")]
    [TextArea]
    [SerializeField] private string verse = "";

    private Interactable thing;

    private void Awake()
    {
        thing = GetComponent<Interactable>();
    }

    private void OnEnable()
    {
        thing.Used += Teach;
    }

    private void OnDisable()
    {
        thing.Used -= Teach;
    }

    private void Teach()
    {
        prayer.Learn(verse);
    }
}
