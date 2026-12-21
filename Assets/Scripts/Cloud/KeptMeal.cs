using System;
using UnityEngine.Scripting;

/// <summary>One bread or one water that was left in the box when a day ended. A part of PlayerSave.</summary>
[Serializable]
[Preserve]
public class KeptMeal
{
    [Preserve] public bool isWater;
    [Preserve] public int mouthfulsLeft;
}
