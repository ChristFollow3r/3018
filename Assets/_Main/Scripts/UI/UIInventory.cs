using UnityEngine;

public class UIInventory : MonoBehaviour
{
    [SerializeField] private PlayerInventory inventory;
    [SerializeField] private GameObject slot;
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

}
