using UnityEngine;

/// <summary>A verse the hero finds in the tunnel. He sees it at once, and from then on a prayer reaches him like the first time.</summary>
[RequireComponent(typeof(Interactable))]
public class VerseOnTheWall : MonoBehaviour
{
    [SerializeField] private Prayer prayer;

    [SerializeField] private VerseSight verses;
    [SerializeField] private Verse verse = new Verse();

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
        prayer.FindNewWords();
        verses.Show(verse, true);
    }
}
