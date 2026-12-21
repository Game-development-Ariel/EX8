using UnityEngine;

/// <summary>A thing that is in another one of a few places every day, so he has to look for it.</summary>
public class OneOfPlaces : MonoBehaviour
{
    [Tooltip("What is seen of it")]
    [SerializeField] private Transform shape;

    [Tooltip("Where he stands to take it, one for every place")]
    [SerializeField] private Vector3[] standPlaces = new Vector3[0];

    [Tooltip("Where the shape is, in the same order")]
    [SerializeField] private Vector3[] shapePlaces = new Vector3[0];

    private void Awake()
    {
        int today = Random.Range(0, standPlaces.Length);
        transform.position = standPlaces[today];
        shape.position = shapePlaces[today];
    }
}
