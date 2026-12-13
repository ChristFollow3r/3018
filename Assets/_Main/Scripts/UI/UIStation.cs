using TMPro;
using UnityEngine;

public class UIStation : MonoBehaviour
{
    [SerializeField] private RepairRecipe repairRecipe;
    private CanvasGroup canvasGroup;
    private TextMeshProUGUI text;
    private RepairStation repairStation;
    void Start()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        repairStation = GetComponentInParent<RepairStation>();
        EnableCanvasGroup(false);
    }

    // Update is called once per frame
    void Update()
    {

        if (!repairStation.isRepaired)
        {
            EnableCanvasGroup(!repairStation.isFarFromPlayer);    
        }
    }
    private void EnableCanvasGroup(bool enable)
    {
        canvasGroup.alpha = enable == true ? 1 : 0;
    }
}
