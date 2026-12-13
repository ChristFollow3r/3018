using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UISlot : MonoBehaviour
{
    [SerializeField] private Image icon;
    [SerializeField] private TextMeshProUGUI amount;

    public void UpdateSlot(InventorySlot slot)
    {
        if (icon == null || amount == null)
        {
            Debug.LogError("UISlot is missing its icon or amount reference.");
            return;
        }

        if (slot == null || slot.itemDefinition == null)
        {
            icon.sprite = null;
            icon.enabled = false;
            amount.text = "";
            amount.enabled = false;
            return;
        }

        icon.sprite = slot.itemDefinition.icon;
        amount.text = slot.currentAmount.ToString();
        icon.enabled = true;
        amount.enabled = true;
    }

    public void SetRequirement(Sprite sprite, int current, int needed)
    {
        icon.sprite = sprite;
        icon.enabled = true;
        amount.text = current + "/" + needed;
        amount.enabled = true;
    }
}
