using TMPro;
using UnityEngine;

public class UIStation : MonoBehaviour
{
    [SerializeField] private RepairRecipe repairRecipe;
    [SerializeField] private PlayerInventory inventory;
    [SerializeField] private TextMeshProUGUI objectiveUI;
    [SerializeField] private Objective objective;
    [SerializeField] private UISlot slot;
    private UISlot[] slots;
    private CanvasGroup canvasGroup;
    private RepairStation repairStation;
    void Start()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        repairStation = GetComponentInParent<RepairStation>();
        objectiveUI.text = objective.objective;
        slots = new UISlot[repairRecipe.ingredients.Count];

        for (int i = 0; i < repairRecipe.ingredients.Count; i++)
        {
            slots[i] = Instantiate(slot, transform);
            var rIngredient = repairRecipe.ingredients[i];
            slots[i].SetRequirement(rIngredient.item.icon, inventory.CountOf(rIngredient.item), rIngredient.amount);
        }

        EnableCanvasGroup(false);
    }

    // Update is called once per frame
    void Update()
    {

        if (!repairStation.isRepaired)
        {
            EnableCanvasGroup(!repairStation.isFarFromPlayer); 
            if (!!repairStation.isFarFromPlayer)
            {
                UpdateSlots();
            }   
        }
        
    }
    private void EnableCanvasGroup(bool enable)
    {
        canvasGroup.alpha = enable == true ? 1 : 0;
    }

    private void UpdateSlots()
    {
        for (int i = 0; i < repairRecipe.ingredients.Count; i++)
        {
            var rIngredient = repairRecipe.ingredients[i];
            slots[i].SetRequirement(rIngredient.item.icon, inventory.CountOf(rIngredient.item), rIngredient.amount);
        }
    }
}
