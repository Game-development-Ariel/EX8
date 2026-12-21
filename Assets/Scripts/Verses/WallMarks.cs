using UnityEngine;

/// <summary>
/// The marks of those who were here before, on the walls of their dead end. They step back while a verse is in the air,
/// so its letters are read, and without power they are almost dark.
/// </summary>
public class WallMarks : MonoBehaviour
{
    [SerializeField] private VerseSight verses;
    [SerializeField] private GameEvent powerOut;
    [SerializeField] private GameEvent powerBack;

    [Tooltip("The pictures on the walls")]
    [SerializeField] private MeshRenderer[] pictures = new MeshRenderer[0];

    [Tooltip("How much of the marks is seen while a verse is in the air, from 0 to 1")]
    [Range(0f, 1f)]
    [SerializeField] private float seenBehindVerse = 0.22f;

    [Tooltip("The part of their light that is left without power, from 0 to 1")]
    [Range(0f, 1f)]
    [SerializeField] private float lightWithoutPower = 0.33f;

    private static readonly int ColorProperty = Shader.PropertyToID("_BaseColor");

    private MaterialPropertyBlock look;
    private bool isDark;
    private bool wasBehindVerse;

    private void Awake()
    {
        look = new MaterialPropertyBlock();
    }

    private void OnEnable()
    {
        powerOut.Subscribe(GoDark);
        powerBack.Subscribe(Shine);
    }

    private void OnDisable()
    {
        powerOut.Unsubscribe(GoDark);
        powerBack.Unsubscribe(Shine);
    }

    private void Update()
    {
        if (verses.IsShowing != wasBehindVerse)
        {
            wasBehindVerse = verses.IsShowing;
            Show();
        }
    }

    private void GoDark()
    {
        isDark = true;
        Show();
    }

    private void Shine()
    {
        isDark = false;
        Show();
    }

    private void Show()
    {
        foreach (MeshRenderer picture in pictures)
        {
            Color color = picture.sharedMaterial.color.linear * (isDark ? lightWithoutPower : 1f);
            color = color.gamma;
            color.a = wasBehindVerse ? seenBehindVerse : 1f;
            look.SetColor(ColorProperty, color);
            picture.SetPropertyBlock(look);
        }
    }
}
