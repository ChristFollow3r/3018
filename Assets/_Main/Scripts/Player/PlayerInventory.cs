using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    private const int InventorySize = 15;
    public InventorySlot[] inventory;

    void Awake()
    {
        inventory = new InventorySlot[InventorySize];
        for (int i = 0; i < inventory.Length; i++)
        {
            inventory[i] = new InventorySlot();
        }
    }

    public bool TryAddItem(ItemDefinition itemDefinition)
    {
        if (itemDefinition == null || itemDefinition.gatherAmount <= 0 || itemDefinition.maxStackSize <= 0)
        {
            Debug.LogWarning("Cannot add an item with an invalid definition or amount.");
            return false;
        }

        foreach (var slot in inventory)
        {
            if (slot.itemDefinition == itemDefinition &&
                slot.currentAmount + itemDefinition.gatherAmount <= itemDefinition.maxStackSize)
            {
                slot.currentAmount += itemDefinition.gatherAmount;
                Debug.Log("Added " + itemDefinition.id + " to an occupied inventory slot. Added: " + itemDefinition.gatherAmount);
                return true;
            }
        }
        
        foreach (var slot in inventory)
        {
            if (slot.itemDefinition == null && itemDefinition.gatherAmount <= itemDefinition.maxStackSize)
            {
                slot.itemDefinition = itemDefinition;
                slot.currentAmount = itemDefinition.gatherAmount;
                Debug.Log("Added " + itemDefinition.id + " to a new inventory slot. Added: " + itemDefinition.gatherAmount);
                return true;
            }
        }

        Debug.LogWarning("Inventory is full or the item amount exceeds the maximum stack amount.");
        return false;
    }

    void ConsumeItem()
    {
        
    }
}
