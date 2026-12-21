using UnityEngine;

/// <summary>
/// The stones in the hole of the cell's wall. They go one by one while he moves them, from the top row down,
/// and when a guard puts them back they are all there again.
/// </summary>
public class LooseStones : MonoBehaviour
{
    [SerializeField] private HiddenWay way;

    [Tooltip("The stones, from the bottom row to the top one")]
    [SerializeField] private GameObject[] stones = new GameObject[0];

    private void Update()
    {
        for (int i = 0; i < stones.Length; i++)
        {
            stones[i].SetActive(i < stones.Length * (1f - way.MovedPart));
        }
    }
}
