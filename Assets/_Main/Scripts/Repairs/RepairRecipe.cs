using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class RepairIngredient
{
    public ItemDefinition item;
    [Min(1)] public int amount = 1;
    public bool hasFilledAmount = false;
}

[CreateAssetMenu(fileName = "RepairRecipe", menuName = "Scriptable Objects/RepairRecipe")]
public class RepairRecipe : ScriptableObject
{
    public List<RepairIngredient> ingredients = new List<RepairIngredient>();
}
