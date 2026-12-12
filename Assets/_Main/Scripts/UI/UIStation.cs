using TMPro;
using UnityEngine;

public class UIStation : MonoBehaviour
{
    [SerializeField] private RepairRecipe repair;
    private TextMeshProUGUI text;
    void Start()
    {
        text = GetComponent<TextMeshProUGUI>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    // TODO: Keep a track of the items the player has and show it with this script
}
