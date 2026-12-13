using UnityEngine;
using UnityEngine.Events;
public class RepairStation : MonoBehaviour
{
    [SerializeField] private RepairRecipe recipe;
    [SerializeField] private PlayerInventory inventory;
    [SerializeField] private PlayerController player;
    [SerializeField] private float interactDistance = 4f;
    public UnityEvent onRepaired;
    public bool isFarFromPlayer;
    private bool isRepaired;

    void Update()
    {
        isFarFromPlayer = (player.transform.position - transform.position).sqrMagnitude > interactDistance * interactDistance;
        if (isRepaired) return;
        if (!player.input.Player.Interact.WasPressedThisFrame()) return;
        if (isFarFromPlayer) return;

        TryRepair();
    }

    private void TryRepair()
    {
        foreach (var ingredient in recipe.ingredients)
        {
            if (inventory.CountOf(ingredient.item) < ingredient.amount) return;
        }
            
        foreach (var ingredient in recipe.ingredients)
        {
            inventory.TryConsumeItem(ingredient.item, ingredient.amount);
        } 

        isRepaired = true;
        onRepaired.Invoke();
    }

}