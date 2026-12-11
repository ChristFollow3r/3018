using UnityEngine;

public class UIInventory : MonoBehaviour
{
    [SerializeField] private PlayerInventory inventory;
    [SerializeField] private GameObject slot;

    void OnEnable()
    {
        inventory.onInventoryChanged += UpdateSlots;
    }

    void OnDisable()
    {
        inventory.onInventoryChanged -= UpdateSlots;
    }
    void Start()
    {
        if (inventory == null || slot == null)
        {
            Debug.LogError("Missing inventory or slot");
            return;
        }

        for (int i = 0; i < inventory.size; i++)
        {
            Instantiate(slot, transform, false);
        }
    }

    void Update()
    {
        
    }

    void UpdateSlots(ItemDefinition itemDefinition)
    {
        
    }

}
