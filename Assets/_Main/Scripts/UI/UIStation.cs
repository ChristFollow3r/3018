using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class UIStation : MonoBehaviour
{
    [SerializeField] private PlayerInventory inventory;
    [SerializeField] private TextMeshProUGUI objectiveUI;
    [SerializeField] private Objective objective;
    [SerializeField] private UISlot slot;
    [SerializeField] private Image progressBar;
    private UISlot[] slots;
    private CanvasGroup canvasGroup;
    private RepairStation repairStation;

    #region Unity events 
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
        canvasGroup = GetComponent<CanvasGroup>();
        repairStation = GetComponentInParent<RepairStation>();
        objectiveUI.text = objective.objective;

        AddNewObjective(repairStation.recipe);
        EnableCanvasGroup(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (!repairStation.isRepaired)
        {
            EnableCanvasGroup(!repairStation.isFarFromPlayer);
            progressBar.fillAmount = repairStation.repairTimer;   
        }     
    }

    #endregion
    private void EnableCanvasGroup(bool enable)
    {
        canvasGroup.alpha = enable == true ? 1 : 0;
    }

    public void UpdateSlots()
    {
        for (int i = 0; i < repairStation.recipe.ingredients.Count; i++)
        {
            var rIngredient = repairStation.recipe.ingredients[i];
            slots[i].SetRequirement(rIngredient.item.icon, inventory.CountOf(rIngredient.item), rIngredient.amount);
        }
    }

    private void AddNewObjective(RepairRecipe recipe)
    {
        if (slots != null)
        {
            foreach (var slot in slots) Destroy(slot.gameObject);
        }

        slots = new UISlot[recipe.ingredients.Count];

        for (int i = 0; i < recipe.ingredients.Count; i++)
        {
            slots[i] = Instantiate(slot, transform);
            var rIngredient = recipe.ingredients[i];
            slots[i].SetRequirement(rIngredient.item.icon, inventory.CountOf(rIngredient.item), rIngredient.amount);
        }
    }

    private void CompletionBar()
    {
        
    }

    public void DestroyStationUI()
    {
        Destroy(this.GameObject());
    }
}
