using UnityEngine;

/// <summary>The battery of his lamp in the box of his body. It is shown from the moment he has a lamp whose battery can run out.</summary>
public class BatteryStatus : MonoBehaviour
{
    [SerializeField] private Lamp lamp;
    [SerializeField] private StatusBar bar;
    [SerializeField] private Color barColor = Color.white;

    [SerializeField] private string title = "Battery";
    [SerializeField] private string wordsWhenLit = "on";
    [SerializeField] private string wordsWhenOff = "off";
    [SerializeField] private string wordsWhenEmpty = "empty";

    private void Update()
    {
        bool isShown = lamp.IsBuilt && lamp.HasBattery;
        bar.gameObject.SetActive(isShown);
        if (isShown)
        {
            string words = lamp.IsEmpty ? wordsWhenEmpty : lamp.IsLit ? wordsWhenLit : wordsWhenOff;
            bar.Show(StatusWords.Line(title, words), lamp.BatteryPart, barColor);
        }
    }
}
