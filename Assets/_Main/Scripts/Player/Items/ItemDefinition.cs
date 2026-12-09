using UnityEngine;

[CreateAssetMenu(fileName = "ItemDefinition", menuName = "Items/Item Definition")]
public class ItemDefinition : ScriptableObject
{
    public string id;
    public Texture2D icon;
    public int gatherAmount;
    [Min(1)] public int maxStackSize = 99;
}
