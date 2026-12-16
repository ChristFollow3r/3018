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
        inventory.onItemAdded += OnItemAdded;
        objectives.OnObjectiveChanged += Check;
        Check();
    }

    void OnDisable()
    {
        inventory.onItemAdded -= OnItemAdded;
        objectives.OnObjectiveChanged -= Check;
    }

    private void OnItemAdded(ItemDefinition fuck) => Check();

    private void Check()
    {
        if (inventory.CountOf(item) >= amount)
        {
            objectives.CompleteObjective(objective);
        }
    }
}
