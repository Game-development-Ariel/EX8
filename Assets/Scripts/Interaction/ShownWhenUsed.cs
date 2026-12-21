using UnityEngine;

/// <summary>Shows an object when the thing on the same object is used, and hides the one it replaces: the white sandbag gets its word when the hero writes on it.</summary>
[RequireComponent(typeof(Interactable))]
public class ShownWhenUsed : MonoBehaviour
{
    [SerializeField] private GameObject shown;

    [Tooltip("What was seen before it. Can be empty")]
    [SerializeField] private GameObject hidden;

    private Interactable interactable;

    private void Awake()
    {
        interactable = GetComponent<Interactable>();
    }

    private void OnEnable()
    {
        interactable.Used += Show;
    }

    private void OnDisable()
    {
        interactable.Used -= Show;
    }

    private void Show()
    {
        shown.SetActive(true);
        if (hidden != null)
        {
            hidden.SetActive(false);
        }
    }
}
