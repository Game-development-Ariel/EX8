using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The box in the corner that stays on the screen from the moment he was seen outside until he pays for it: somebody is coming to the cell.
/// While he is in the cell and the shaft is open it says that too, because these seconds are for hiding it.
/// </summary>
public class WantedBanner : MonoBehaviour
{
    [SerializeField] private GuardTeam team;
    [SerializeField] private HomeCell cell;
    [SerializeField] private HiddenWay way;
    [SerializeField] private GameObject box;
    [SerializeField] private Text words;

    [SerializeField] private string wordsWhenWanted = "They saw me outside: a guard is coming to the cell!";
    [SerializeField] private string wordsWhenShaftIsOpen = " \u00b7 The shaft is exposed!";
    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private Color warningColor = Color.red;

    private void Update()
    {
        box.SetActive(team.IsLookingForHim);
        if (!team.IsLookingForHim)
        {
            return;
        }
        bool isExposed = cell.HeroIsInside && way.IsOpen;
        string wanted = isExposed ? wordsWhenWanted + wordsWhenShaftIsOpen : wordsWhenWanted;
        if (words.text != wanted)
        {
            words.text = wanted;
        }
        words.color = isExposed || team.IsCheckingTheCell ? warningColor : normalColor;
    }
}
