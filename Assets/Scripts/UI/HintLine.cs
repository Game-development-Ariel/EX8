using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The line in the middle of a level's screen. It says the most urgent thing first: they hear him, the noise carries, steps are coming.
/// When it is quiet it says what the keys do here, that this is a hiding place, or that he crawls. Under it a bar fills while he works.
/// </summary>
public class HintLine : MonoBehaviour
{
    [Header("What he can do")]
    [Tooltip("The hands of the action key")]
    [SerializeField] private Interactor hands;

    [Tooltip("The hands of the blanket's key. Empty in a level without a blanket")]
    [SerializeField] private Interactor blanketHands;

    [Header("What is around him")]
    [SerializeField] private Transform hero;
    [SerializeField] private WallWatch wallWatch;
    [SerializeField] private HiddenWay way;
    [SerializeField] private HidingPlaces hidingPlaces;
    [SerializeField] private Crawling crawling;

    [Header("In the tunnel he digs. Empty on a day without one")]
    [SerializeField] private DigTunnel tunnel;
    [SerializeField] private GuardHearing hearing;
    [SerializeField] private DigSite digSite;
    [SerializeField] private Lamp lamp;

    [Header("On the screen")]
    [SerializeField] private Text line;
    [SerializeField] private GameObject bar;

    [Tooltip("An Image of type Filled. Its fill amount is the part of the work that is done")]
    [SerializeField] private Image barFill;

    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private Color warningColor = Color.red;

    [Tooltip("From this much suspicion of a guard, from 0 to 1, the line says that he is heard")]
    [Range(0f, 1f)]
    [SerializeField] private float heardFrom = 0.15f;

    [Header("The words")]
    [SerializeField] private string wordsWhenHeard = "They hear me! Let go of E";
    [SerializeField] private string wordsWhenHeardInTunnel = "A guard is at the hole! Let go of E and put the light out (F)";
    [SerializeField] private string wordsWhenNoiseCarries = "The noise already carries far. Stop for a moment";
    [SerializeField] private string wordsWhenStepsCome = "Steps are coming";
    [SerializeField] private string wordsWhenStepsComeToLight = "Steps are coming. F puts the light out";
    [SerializeField] private string wordsInHidingPlace = "A hiding place: from the side they don't see me. A light straight in does";
    [SerializeField] private string wordsWhenCrawling = "Crawling";
    [SerializeField] private string wordsAboutBlanket = "  \u00b7  Q to hide with the blanket";

    [SerializeField] private string wordsAboutDark = "  \u00b7  in the dark it takes three times longer. F for light";

    [Tooltip("Written before the name of the key when it has to be held")]
    [SerializeField] private string hold = "hold ";
    [SerializeField] private string actionKey = "E";
    [SerializeField] private string blanketKey = "Q";
    [SerializeField] private string afterKey = ": ";

    private bool IsInTunnel => tunnel != null && tunnel.HeroIsInside;

    private bool IsHeard => wallWatch.Suspicion > heardFrom || (hearing != null && hearing.Suspicion > heardFrom);

    private bool HearsSteps => (IsInTunnel || hands.Current == way.StonesToMove) && wallWatch.SomebodyWalksNear;

    private void LateUpdate()
    {
        Interactable thing = Usable(hands);
        string key = actionKey;
        if (thing == null && blanketHands != null)
        {
            thing = Usable(blanketHands);
            key = blanketKey;
        }
        bool isWarning = IsHeard || HearsSteps;
        Write(Words(thing, key), isWarning ? warningColor : normalColor);
        bool works = thing != null && !thing.IsLocked && thing.HoldSeconds > 0f && thing.Progress > 0f;
        bar.SetActive(works);
        barFill.fillAmount = works ? thing.Progress : 0f;
    }

    private static Interactable Usable(Interactor worker)
    {
        return worker.enabled ? worker.Current : null;
    }

    private void Write(string words, Color color)
    {
        // The text is set only when it changed, so it is not drawn again every frame.
        if (line.text != words)
        {
            line.text = words;
        }
        line.color = color;
    }

    private string Words(Interactable thing, string key)
    {
        if (IsHeard)
        {
            return IsInTunnel ? wordsWhenHeardInTunnel : wordsWhenHeard;
        }
        if (wallWatch.NoiseCarries && !IsInTunnel)
        {
            return wordsWhenNoiseCarries;
        }
        if (HearsSteps)
        {
            return IsInTunnel && lamp.IsLit ? wordsWhenStepsComeToLight : wordsWhenStepsCome;
        }
        if (thing != null)
        {
            return WhatTheKeyDoes(thing, key);
        }
        if (hidingPlaces != null && hidingPlaces.Hides(hero.position))
        {
            return wordsInHidingPlace;
        }
        return crawling.IsInShaft ? wordsWhenCrawling : "";
    }

    private string WhatTheKeyDoes(Interactable thing, string key)
    {
        if (thing.IsLocked)
        {
            // No key: pressing does nothing now. The words say why.
            return thing.Prompt;
        }
        // The titles of the tasks begin with a capital letter, and here they are in the middle of a line.
        string prompt = char.ToLower(thing.Prompt[0]) + thing.Prompt.Substring(1);
        string words = (thing.HoldSeconds > 0f ? hold : "") + key + afterKey + prompt;
        if (digSite != null && digSite.CurrentBlock != null && thing == digSite.CurrentBlock.Dig && !lamp.IsLit)
        {
            return words + wordsAboutDark;
        }
        return thing == way.StonesToMove && way.ShowsLooseStones ? words + wordsAboutBlanket : words;
    }
}
