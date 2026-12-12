using UnityEngine;
using System;
using System.Collections;

public class RepairController : MonoBehaviour
{
    [SerializeField] private PlayerInventory inventory;
    [SerializeField] private PlayerController controller;
    [SerializeField] private RepairRecipe jetpackRepair;
    [SerializeField] private float interactDistance = 2f;
    public event Action onJetpackRepaired;
    private bool repairComplete;

    void Start()
    {
        StartCoroutine(CheckPlayerDistance());
    }
    void Update()
    {
        
    }

    private void RepairJetpack()
    {
        if (repairComplete)
        {
            return;
        }

        var ingredients = jetpackRepair.ingredients;

        for (int i = 0; i < ingredients.Count; i++)
        {
            RepairIngredient ingredient = ingredients[i];

            if (!ingredient.hasFilledAmount && inventory.TryConsumeItem(ingredient.item, ingredient.amount))
            {
                ingredient.hasFilledAmount = true;
            }
                
        }

        int achieved = 0;

        for (int i = 0; i < ingredients.Count; i++)
        {
            if (ingredients[i].hasFilledAmount) achieved++;
        }

        if (ingredients.Count > 0 && achieved == ingredients.Count)
        {
            repairComplete = true;
            onJetpackRepaired?.Invoke();
        }
    }

    private void FillJetpackTank()
    {
        
    }

    private IEnumerator CheckPlayerDistance()
    {
        while (true)
        {
            if (Vector3.Distance(controller.gameObject.transform.position, transform.position) <= interactDistance )
            {
                if (controller.input.Player.Interact.IsPressed())
                {
                    RepairJetpack();
                }
            }
            yield return new WaitForSeconds(0.2f);
        }
    }


}
