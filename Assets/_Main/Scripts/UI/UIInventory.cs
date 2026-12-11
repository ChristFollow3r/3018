using UnityEngine;
using UnityEngine.UI;

public class UIInventory : MonoBehaviour
{
    [SerializeField] private PlayerInventory pDataInventory;
    [SerializeField] private GameObject slot;
    private GridLayoutGroup slotGrid;
    private bool slotsCreated;

    #region Unity methods

    void Awake()
    {
        slotGrid = GetComponent<GridLayoutGroup>();
    }
    void OnEnable()
    {
        if (pDataInventory != null)
        {
            pDataInventory.onInventoryChanged += UpdateSlots;
            if (slotsCreated)
            {
                UpdateSlots();
            }
        }
    }

    void OnDisable()
    {
        if (pDataInventory != null)
        {
            pDataInventory.onInventoryChanged -= UpdateSlots;
        }
    }

    void Start()
    {
        if (pDataInventory == null || slot == null || slotGrid == null)
        {
            Debug.LogError("Missing inventory, slot prefab, or GridLayoutGroup");
            return;
        }

        for (int i = 0; i < pDataInventory.size; i++)
        {
            Instantiate(slot, transform, false);
        }

        slotsCreated = true;
        UpdateSlots();
    }

    void Update()
    {
        
    }

    #endregion

    void UpdateSlots()
    {
        if (!slotsCreated || pDataInventory == null || slotGrid == null) return;

        if (slotGrid.transform.childCount != pDataInventory.inventory.Length)
        {
            Debug.LogError("The number of UI slots does not match the inventory size.");
            return;
        }

        for (int i = 0; i < pDataInventory.inventory.Length; i++)
        {
            Transform child = slotGrid.transform.GetChild(i);
            var uiSlot = child.GetComponent<UISlot>();
            if (uiSlot == null)
            {
                Debug.LogError("A UI inventory child is missing its UISlot component.");
                return;
            }

            uiSlot.UpdateSlot(pDataInventory.inventory[i]);
        }
    }

}
