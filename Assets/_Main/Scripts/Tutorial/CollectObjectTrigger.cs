using UnityEngine;

public class CollectObjectTrigger : MonoBehaviour
{
    [SerializeField] private PlayerInventory inventory;
    [SerializeField] private ObjectiveManager objectives;
    [SerializeField] private Objective objective;
    [SerializeField] private ItemDefinition item;
    [SerializeField] private int amount = 1;

    void OnEnable()
    {
        inventory.onItemAdded += CheckItem;
    }

    void OnDisable()
    {
        inventory.onItemAdded -= CheckItem;
    }

    private void CheckItem(ItemDefinition added)
    {
        if (inventory.CountOf(item) >= amount)
        {
            objectives.CompleteObjective(objective);
        }
    }
}
