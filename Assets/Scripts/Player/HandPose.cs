using UnityEngine;

/// <summary>Where a hand is and how it is turned, as seen from the hero's head. Meters.</summary>
public readonly struct HandPose
{
    public readonly Vector3 Place;
    public readonly Quaternion Turn;

    public HandPose(Vector3 place, Quaternion turn)
    {
        Place = place;
        Turn = turn;
    }
}
