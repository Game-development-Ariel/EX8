using UnityEngine;

/// <summary>One low blow at the moment somebody starts to run after the hero.</summary>
public class ChaseSting : MonoBehaviour
{
    [SerializeField] private HeroEars ears;
    [SerializeField] private SoundSet sting = new SoundSet();
    [SerializeField] private Voices voices;

    private bool wasChased;

    private void Update()
    {
        bool isChased = ears.Now.IsChased;
        if (isChased && !wasChased)
        {
            sting.Play(voices.Next());
        }
        wasChased = isChased;
    }
}
