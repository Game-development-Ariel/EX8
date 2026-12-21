using System;
using UnityEngine;

/// <summary>
/// The light of one lamp of a room, with no Unity Light: it is computed ahead for every corner of the tunnel (RoomLightBaker), and once
/// a frame for whoever walks in it (RoomLights). So a level can have dozens of lamps, and the browser draws as if there were none.
/// </summary>
[Serializable]
public class RoomLight
{
    // How much light a side gets that is turned away from the lamp, out of 1, and how much a body gets that has no side.
    private const float TurnedAway = 0.26f;
    // How fast the light gets weaker with the square of the distance, in meters.
    private const float Weakens = 0.35f;

    public Vector3 place;

    [Tooltip("The color of the light, multiplied by its strength")]
    public Vector3 light;

    [Tooltip("How far it reaches, in meters")]
    public float range = 1f;

    [Tooltip("True for a lamp on a bad wire: its light dips for a moment every few seconds")]
    public bool isWeak;

    public RoomLight(Vector3 place, Color color, float strength, float range, bool isWeak = false)
    {
        Color full = color.linear * strength;
        this.place = place;
        light = new Vector3(full.r, full.g, full.b);
        this.range = range;
        this.isWeak = isWeak;
    }

    /// <summary>The light that gets to a point from the lamp when nothing is in the way, the same from every side.</summary>
    public Vector3 At(Vector3 point)
    {
        float far = (place - point).sqrMagnitude;
        float left = Mathf.Max(0f, 1f - far / (range * range));
        return light * (left * left / (1f + far * Weakens));
    }

    /// <summary>The light that gets to a side which faces this way.</summary>
    public Vector3 At(Vector3 point, Vector3 facing)
    {
        float turned = Mathf.Max(0f, Vector3.Dot((place - point).normalized, facing));
        return At(point) * Mathf.Lerp(TurnedAway, 1f, turned);
    }
}
