using System;
using UnityEngine;

public class PlayerPickUp : MonoBehaviour
{
    [SerializeField] private LayerMask mask;
    //public event Action<PickUp> onItemPickedUp;
    private PlayerController controller;
    private CapsuleCollider playerCollider;
    void Start()
    {
        controller = GetComponent<PlayerController>();
        playerCollider = GetComponentInChildren<CapsuleCollider>();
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
        RaycastHit[] items = Physics.BoxCastAll(playerCollider.bounds.center, Vector3.one * 2f, transform.forward, transform.rotation, 3f, mask);

        foreach (var item in items)
        {
            // var current = item.collider.GetComponent<PickUpBehavior>();

            // if (current != null)
            // {
            //     onItemPickedUp?.Invoke(current.GetPickUp());
            //     Debug.Log("Picked up item");
            // }
        }
    }
}
