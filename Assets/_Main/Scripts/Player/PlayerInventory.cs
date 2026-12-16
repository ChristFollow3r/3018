using UnityEngine;
using System;
using UnityEngine.Events;

public class PlayerInventory : MonoBehaviour
{
    private const int InventorySize = 15;
    public int size => InventorySize;
    public InventorySlot[] inventory;
    public event Action onInventoryChanged;
    public event Action<ItemDefinition> onItemAdded; 
    public UnityEvent onItemPickedUp;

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
                onInventoryChanged?.Invoke();
                onItemPickedUp.Invoke();
                onItemAdded?.Invoke(itemDefinition);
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
                onInventoryChanged?.Invoke();
                onItemPickedUp.Invoke();
                return true;
            }
        }

        Debug.LogWarning("Inventory is full.");
        return false;
    }

    public int CountOf(ItemDefinition item)
    {
        int total = 0;
        foreach (var slot in inventory)
        {
            if (slot.itemDefinition == item) total += slot.currentAmount;
        }
        return total;
    }

    public bool TryConsumeItem(ItemDefinition itemDefinition, int amount)
    {
        if (itemDefinition == null || amount <= 0)
        {
            return false;
        }

        int availableAmount = 0;
        foreach (var item in inventory)
        {
            if (item.itemDefinition == itemDefinition)
            {
                availableAmount += item.currentAmount;
            }
        }

        if (availableAmount < amount)
        {
            return false;
        }

        int remainingAmount = amount;
        foreach (var item in inventory)
        {
            if (item.itemDefinition != itemDefinition)
            {
                continue;
            }

            int amountToConsume = Mathf.Min(item.currentAmount, remainingAmount);
            item.currentAmount -= amountToConsume;
            remainingAmount -= amountToConsume;

            if (item.currentAmount == 0)
            {
                item.itemDefinition = null;
            }

            if (remainingAmount == 0)
            {
                break;
            }
        }

        onInventoryChanged?.Invoke();
        return true;
    }

    #endregion
}
