using System;
using UnityEngine;
public class PlayerPickUp : MonoBehaviour
{
    [SerializeField] private LayerMask mask;
    [SerializeField] private PlayerInventory playerInventory;
    private PlayerController controller;
    private CapsuleCollider playerCollider;

    void Start()
    {
        controller = GetComponent<PlayerController>();
        playerCollider = GetComponentInChildren<CapsuleCollider>();
        if (playerInventory == null)
        {
            playerInventory = GetComponent<PlayerInventory>();
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (controller.input.Player.Interact.WasPressedThisFrame())
        {
            Debug.Log("Pressed interact");
            PickUpItem();
        }
    }

    void PickUpItem()
    {
        RaycastHit[] items = Physics.BoxCastAll(playerCollider.bounds.center, Vector3.one * 2f, transform.forward, transform.rotation, 3f, mask); // TODO: Change this into a sphereCollider
        // It's shit

        foreach (var item in items)
        {
            var worldItem = item.collider.GetComponent<WorldItem>();
            if (worldItem != null && playerInventory.TryAddItem(worldItem.itemDefinition))
            {
                worldItem.PickUpItem();
                Debug.Log("Picked up item");
            }
        }
    }
}
