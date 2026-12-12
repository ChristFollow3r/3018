using UnityEngine;

public class UIController : MonoBehaviour
{
    [SerializeField] private PlayerController controller;
    [SerializeField] private CanvasGroup inventoryPanel;
    private bool isInventoryOpen;

    #region Unity Methods
    void Awake()
    {
        isInventoryOpen = false;
        ApplyInventoryState();
    }
    void Update()
    {
        HandleKeyboardBinds();
    }
    #endregion

    private void ApplyInventoryState() // What changes the visual state of the grid
    {
        inventoryPanel.alpha = isInventoryOpen ? 1f : 0f;
        inventoryPanel.interactable = isInventoryOpen;
        inventoryPanel.blocksRaycasts = isInventoryOpen;
    }
    public void ToggleInventoryGrid() // So I can call it both from UI or keyboard events
    {
        isInventoryOpen = !isInventoryOpen;
        ApplyInventoryState();
    }

    private void HandleKeyboardBinds() // TODO: All UI that can be triggered with keyboard shortcuts will be called from here
    {
        if (controller.input.Player.OpenInventory.WasPressedThisFrame()) // TODO: Make quit also with esc
        {
            ToggleInventoryGrid();
        }
    }

}
