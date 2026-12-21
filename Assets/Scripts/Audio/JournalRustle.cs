using UnityEngine;

/// <summary>The pages of the journal, heard when he opens it and when he closes it.</summary>
public class JournalRustle : MonoBehaviour
{
    [SerializeField] private JournalView journal;
    [SerializeField] private SoundSet pages = new SoundSet();
    [SerializeField] private Voices voices;

    private bool wasOpen;

    private void Update()
    {
        if (journal.IsOpen != wasOpen)
        {
            wasOpen = journal.IsOpen;
            pages.Play(voices.Next());
        }
    }
}
