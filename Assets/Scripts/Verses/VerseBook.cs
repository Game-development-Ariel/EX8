using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// The verses of the game: fifty about captivity and hope, one of which comes at random with every prayer,
/// and the one he says by himself when the hope is gone. The words were compared letter by letter with the text of the Bible.
/// </summary>
[CreateAssetMenu(menuName = "Tunnel/Verse Book")]
public class VerseBook : ScriptableObject
{
    [Tooltip("One of these comes with a prayer, and none comes back before all the others were said")]
    public List<Verse> verses = new List<Verse>();

    [Tooltip("Shema Yisrael: he says it by himself the first time the hope runs out")]
    public Verse lastPrayer = new Verse();
}
