using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>The simple shapes that everything in the rooms is made of.</summary>
public enum SceneryShape
{
    Box,
    Cylinder,
    Ball,
    Stone,
    // A flat picture, seen from its front.
    Sheet,
}

/// <summary>What a part is made of. The color of the part is over it.</summary>
public enum SceneryMaterial
{
    Concrete,
    Earth,
    Metal,
    Wood,
    Sack,
    Cloth,
    Plain,
    Water,
    PalestinianFlag,
    HamasFlag,
    WallMap,
    TallyMarks,
    // Shines by itself: the glass of a bulb, the screen of the television.
    Glow,
}

/// <summary>One part of a thing. Places and sizes are in meters, in the world, and turns are in degrees.</summary>
[Serializable]
public class SceneryPart
{
    public SceneryShape shape;
    public SceneryMaterial material;
    public Color color = Color.white;
    public Vector3 place;
    public Vector3 turn;
    public Vector3 size = Vector3.one;
}

/// <summary>A light that hangs or stands in a room. Its color is what gives the room its mood.</summary>
[Serializable]
public class SceneryLamp
{
    public Color color = Color.white;
    public Vector3 place;
    [Min(0f)] public float strength = 1f;

    [Tooltip("How far it reaches, in meters")]
    [Min(0f)] public float range = 5f;

    [Tooltip("True for a lamp on a bad wire: its light trembles")]
    public bool flickers;

    [Tooltip("The length of the light that is seen falling through the air, in meters. 0 for none")]
    [Min(0f)] public float beamLength;

    [Tooltip("How wide that light opens, in degrees")]
    [Range(0f, 179f)] public float beamAngle;
}

/// <summary>One thing in a room, like a shelf or a bulb: its parts, and the lamps that belong to it.</summary>
[Serializable]
public class SceneryThing
{
    public string name = "Thing";
    public List<SceneryPart> parts = new List<SceneryPart>();
    public List<SceneryLamp> lamps = new List<SceneryLamp>();
}

/// <summary>
/// Everything that stands and shines in the rooms of one level, each thing in its exact place.
/// The three plans were written out of the map simulation (ex8/map-simulation), where the rooms were designed,
/// so a room in the game looks like the room that was approved there. SceneryBuilder builds them.
/// </summary>
[CreateAssetMenu(menuName = "Tunnel/Scenery Plan")]
public class SceneryPlan : ScriptableObject
{
    public List<SceneryThing> things = new List<SceneryThing>();
}
