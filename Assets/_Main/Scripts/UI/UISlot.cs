using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UISlot : MonoBehaviour
{
    private Image icon;
    private TextMeshProUGUI amount;
    void UpdateSlot(InventorySlot slot)
    {
        icon.sprite = slot.itemDefinition.icon;
        amount.text = slot.currentAmount.ToString();
    }
}
