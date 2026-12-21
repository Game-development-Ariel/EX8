/// <summary>What is seen in the hero's right hand. The builder makes one shape for each of them, in this order.</summary>
public enum HeldThing
{
    /// <summary>Nothing: an open hand.</summary>
    Empty,

    /// <summary>Nothing, and the hand is on the floor, because he crawls.</summary>
    Flat,

    Lever,
    Bread,
    Water,
    Cable,
    Bulb,

    /// <summary>The spade takes both hands.</summary>
    Spade,
}
