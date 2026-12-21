using UnityEngine;

/// <summary>
/// The mattress, where he builds the lamp. It can be done only when all the parts are at home, and then it comes before anything else
/// he can do there. From the moment the lamp is built nobody can take its parts.
/// </summary>
[RequireComponent(typeof(Interactable))]
public class LampBench : MonoBehaviour
{
    [SerializeField] private Pickup[] parts = new Pickup[0];
    [SerializeField] private Stash stash;

    [Tooltip("What else he can do on the mattress: praying. It waits until the lamp is built")]
    [SerializeField] private Interactable[] waits = new Interactable[0];

    [SerializeField] private GameEvent lampBuilt;

    private Interactable thing;
    private bool isBuilt;

    private void Awake()
    {
        thing = GetComponent<Interactable>();
    }

    private void OnEnable()
    {
        thing.Used += Build;
    }

    private void OnDisable()
    {
        thing.Used -= Build;
    }

    private void Update()
    {
        bool canBuild = !isBuilt && System.Array.TrueForAll(parts, stash.Has);
        if (canBuild == thing.enabled)
        {
            return;
        }
        thing.enabled = canBuild;
        foreach (Interactable other in waits)
        {
            other.enabled = !canBuild;
        }
    }

    private void Build()
    {
        isBuilt = true;
        stash.UseUp(parts);
        foreach (Interactable other in waits)
        {
            other.enabled = true;
        }
        lampBuilt.Raise();
    }
}
