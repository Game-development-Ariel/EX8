using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The line about the guard who comes to look into the cell: how long until he goes, that he is on his way, or that he comes because
/// they saw the hero outside. It also warns, in the cell, that the shaft is not covered. Empty when nothing of that is known.
/// </summary>
public class CellCheckLine : MonoBehaviour
{
    [SerializeField] private GuardTeam team;
    [SerializeField] private HomeCell cell;
    [SerializeField] private HiddenWay way;

    [Tooltip("The checks that come again and again. Empty on a day without them")]
    [SerializeField] private CellRounds rounds;

    [Tooltip("The box around the words. It is hidden while there is nothing to say")]
    [SerializeField] private GameObject box;
    [SerializeField] private Text label;

    [Header("Colors")]
    [SerializeField] private Color calmColor = Color.white;
    [SerializeField] private Color warningColor = Color.red;

    [Tooltip("With fewer seconds than this until the check the line is a warning")]
    [SerializeField] private float secondsOfWarning = 20f;

    [Header("The words")]
    [SerializeField] private string seenOutside = "They saw me outside: a guard is coming to the cell!";
    [SerializeField] private string onHisWay = "A guard is on his way to the cell! I have to be there first";
    [SerializeField] private string keys = "Keys jingle: a guard is about to go to the cell";
    [SerializeField] private string secondsLeft = "A guard goes to check the cell in ";
    [SerializeField] private string shaftIsSeen = "The shaft is not covered!";
    [SerializeField] private string between = "  ·  ";

    private string shown = "";

    private void Start()
    {
        label.text = shown;
        box.SetActive(false);
    }

    private void Update()
    {
        bool isUrgent = team.IsCheckingTheCell || (rounds != null && rounds.HaveStarted && rounds.SecondsToNextCheck < secondsOfWarning);
        string words = AboutTheCheck();
        bool guardsAreExpected = team.IsCheckingTheCell || (rounds != null && rounds.HaveStarted);
        if (guardsAreExpected && cell.HeroIsInside && way.LeavesSign)
        {
            words += (words == "" ? "" : between) + shaftIsSeen;
            isUrgent = true;
        }
        label.color = isUrgent ? warningColor : calmColor;
        // The text is set only when it changed, so it is not drawn again every frame.
        if (words != shown)
        {
            shown = words;
            label.text = words;
            box.SetActive(words != "");
        }
    }

    private string AboutTheCheck()
    {
        if (team.IsLookingForHim)
        {
            return seenOutside;
        }
        if (rounds == null || !rounds.HaveStarted)
        {
            return "";
        }
        if (team.IsCheckingTheCell)
        {
            return onHisWay;
        }
        if (rounds.TimeIsKnown)
        {
            return secondsLeft + Mathf.Max(0, Mathf.CeilToInt(rounds.SecondsToNextCheck));
        }
        return rounds.KeysAreHeard ? keys : "";
    }
}
