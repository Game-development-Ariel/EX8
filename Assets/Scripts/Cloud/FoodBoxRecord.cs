using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

/// <summary>What waits in the box in his cell at the beginning of one stage. A part of PlayerSave.</summary>
[Serializable]
[Preserve]
public class FoodBoxRecord
{
    [Preserve] public string stage = "";
    [Preserve] public List<KeptMeal> meals = new List<KeptMeal>();
}
