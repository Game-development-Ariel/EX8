using UnityEngine;

/// <summary>A cable with current in it. It can be taken only while the power is out.</summary>
[RequireComponent(typeof(Interactable))]
public class LiveCable : MonoBehaviour
{
    [SerializeField] private MainPower power;

    private Interactable thing;

    private void Awake()
    {
        thing = GetComponent<Interactable>();
    }

    private void Update()
    {
        if (thing.IsLocked && power.IsOut)
        {
            thing.Unlock();
        }
        else if (!thing.IsLocked && !power.IsOut)
        {
            thing.Lock();
        }
    }
}
