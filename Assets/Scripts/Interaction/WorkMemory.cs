/// <summary>What happens to work that takes time when the hero stops in the middle of it.</summary>
public enum WorkMemory
{
    /// <summary>What was done stays done: stones that were moved, earth that was dug.</summary>
    Kept,

    /// <summary>It is lost when he walks away.</summary>
    LostWhenHeLeaves,

    /// <summary>It is lost the moment he lets go of the key: a prayer, the blanket.</summary>
    LostWhenReleased,
}
