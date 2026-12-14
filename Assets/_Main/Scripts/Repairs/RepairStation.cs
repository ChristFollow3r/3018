using System.Collections;
using UnityEngine;
using UnityEngine.Events;
public class RepairStation : MonoBehaviour
{
    public RepairRecipe recipe;
    [SerializeField] private PlayerInventory inventory;
    [SerializeField] private PlayerController player;
    [SerializeField] private float interactDistance = 4f;
    public UnityEvent onRepairStarted;
    public UnityEvent onRepaired;
    public UnityEvent onRepairedCanceled;
    [HideInInspector] public bool isFarFromPlayer;
    [HideInInspector] public bool isRepaired;
    [Header("Repair settings")]
    [SerializeField] private float repairTime;
    private float repairTimer = 0f;

    public float progress => repairTimer > 0f ? repairTimer / repairTime : 0f;
    private bool isRepairing;

    void Update()
    {
        isFarFromPlayer = (player.transform.position - transform.position).sqrMagnitude > interactDistance * interactDistance;

        if (isRepaired) return;
        if (!HasIngredients() && player.input.Player.Interact.WasPressedThisFrame()
            && !isFarFromPlayer)
        {
            onRepairedCanceled.Invoke();
        }
        if (!player.input.Player.Interact.WasPressedThisFrame()) return;
        if (isFarFromPlayer) return;
        if (isRepairing) return;
        if (!HasIngredients()) return; 

        StartCoroutine(Repair());
    }

    private void TryRepair()
    {
        
        if (!HasIngredients())
        {
            repairTimer = 0f;
            isRepairing = false;
            onRepairedCanceled.Invoke();
            return;
        }

        foreach (var ingredient in recipe.ingredients)
        {
            inventory.TryConsumeItem(ingredient.item, ingredient.amount);
        } 

        isRepaired = true;
        onRepaired.Invoke();
    }

    private bool HasIngredients()
    {
        foreach (var ingredient in recipe.ingredients)
        {
            if (inventory.CountOf(ingredient.item) < ingredient.amount)
            {
                return false;
            }
        }

        return true;
    }

    private IEnumerator Repair()
    {
        isRepairing = true;
        onRepairStarted.Invoke();

        while (repairTimer < repairTime)
        {
            if (!isFarFromPlayer)
            {
                repairTimer += Time.deltaTime;
                yield return null;
            }

            else
            {
                repairTimer = 0f;
                isRepairing = false;
                onRepairedCanceled.Invoke();
                yield break;
            }
        }

        TryRepair();
    }

}