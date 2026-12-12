using UnityEngine;
using System;

public class RepairController : MonoBehaviour
{
    [SerializeField] private PlayerInventory inventory;
    [SerializeField] private PlayerController controller;
    [SerializeField] private RepairRecipe jetpackRepair;
    public event Action onJetpackRepaired;
    void Start()
    {
        
    }
    void Update()
    {
        
    }

    private void RepairJetpack()
    {
        for (int i = 0; i < jetpackRepair.ingredients.Capacity; i++)
        {
            if (inventory.TryConsumeItem(jetpackRepair.ingredients[i].item, jetpackRepair.ingredients[i].amount))
            {
                jetpackRepair.ingredients[i].hasFilledAmount = true;
            }
        }

        int achieved = 0;

        for (int i = 0; i < jetpackRepair.ingredients.Capacity; i++)
        {
            if (jetpackRepair.ingredients[i].hasFilledAmount == true)
            {
                achieved++;
            }
        }

        if (achieved == jetpackRepair.ingredients.Capacity)
        {
            onJetpackRepaired?.Invoke();
        }
    }

    void OnTriggerEnter()
    {
        if (controller.input.Player.Interact.WasPressedThisFrame())
        {
            RepairJetpack();
        }
    }

}
