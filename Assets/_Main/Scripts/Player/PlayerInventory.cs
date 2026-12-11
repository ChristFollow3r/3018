using UnityEngine;
using System;

public class PlayerInventory : MonoBehaviour
{
    private const int InventorySize = 15;
    public int size => InventorySize;
    public InventorySlot[] inventory;
    public event Action<ItemDefinition> onInventoryChanged;

    #region Unity methods
    void Awake()
    {
        inventory = new InventorySlot[InventorySize];
        for (int i = 0; i < inventory.Length; i++)
        {
            inventory[i] = new InventorySlot();
        }
    }

    #endregion

    #region Inventory operations

    public bool TryAddItem(ItemDefinition itemDefinition)
    {
        if (itemDefinition == null)
        {
            Debug.LogWarning("Cannot add an item with an invalid definition.");
            return false;
        }

        foreach (var slot in inventory)
        {
            if (slot.itemDefinition == itemDefinition && slot.currentAmount + itemDefinition.gatherAmount <= itemDefinition.maxStackSize)
            {
                slot.currentAmount += itemDefinition.gatherAmount;
                Debug.Log("Added " + itemDefinition.id + " to an occupied inventory slot. Added: " + itemDefinition.gatherAmount);
                onInventoryChanged?.Invoke(itemDefinition);
                return true;
            }
        }
        
        foreach (var slot in inventory)
        {
            if (slot.itemDefinition == null)
            {
                slot.itemDefinition = itemDefinition;
                slot.currentAmount = itemDefinition.gatherAmount;
                Debug.Log("Added " + itemDefinition.id + " to a new inventory slot. Added: " + itemDefinition.gatherAmount);
                onInventoryChanged?.Invoke(itemDefinition);
                return true;
            }
        }

        Debug.LogWarning("Inventory is full.");
        return false;
    }

    void ConsumeItem()
    {
        
    }

    #endregion
}
