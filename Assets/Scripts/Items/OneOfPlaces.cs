using UnityEngine;

/// <summary>A thing that is in another one of a few places every day, so he has to look for it.</summary>
public class OneOfPlaces : MonoBehaviour
{
    [SerializeField] private Vector3[] places = new Vector3[0];

    private void Awake()
    {
        transform.position = places[Random.Range(0, places.Length)];
    }
}
