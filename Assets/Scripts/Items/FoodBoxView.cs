using UnityEngine;

/// <summary>
/// The look of the box in the cell: its lid opens when he is next to it, and what he kept in it is seen inside,
/// as much as is left of it. What he eats right now is in his hand and not in the box.
/// </summary>
public class FoodBoxView : MonoBehaviour
{
    // How far the lid opens, in degrees (1.9 radians), and how fast: the part of the way that is left which it goes every second.
    private const float OpenTurn = 108.862f;
    private const float LidSpeed = 5f;

    [SerializeField] private FoodBox box;
    [SerializeField] private Stash stash;
    [SerializeField] private MealInHand meals;

    [Tooltip("The lid. It turns around its own X, at the side of the wall")]
    [SerializeField] private Transform lid;

    [SerializeField] private Transform breadInside;
    [SerializeField] private Transform waterInside;

    private float open;

    private void Update()
    {
        open = Mathf.Lerp(open, box.HeroIsThere ? 1f : 0f, LidSpeed * Time.deltaTime);
        lid.localRotation = Quaternion.Euler(OpenTurn * open, 0f, 0f);

        Meal bread = Kept(ItemKind.Food);
        breadInside.gameObject.SetActive(bread != null && bread != meals.Current);
        if (bread != null)
        {
            breadInside.localScale = Vector3.one * bread.SizeLeft;
        }
        Meal water = Kept(ItemKind.Water);
        waterInside.gameObject.SetActive(water != null && water != meals.Current);
    }

    /// <summary>The first food of this kind in the box that is not finished, or null.</summary>
    private Meal Kept(ItemKind kind)
    {
        foreach (Pickup thing in stash.Things)
        {
            if (thing.Kind == kind && !thing.IsEaten)
            {
                return thing.GetComponent<Meal>();
            }
        }
        return null;
    }
}
