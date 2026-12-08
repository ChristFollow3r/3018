using UnityEngine;

public class PlayerPickUp : MonoBehaviour
{
    [SerializeField] private LayerMask mask;
    private PlayerController controller;
    private CapsuleCollider collider;
    void Start()
    {
        controller = GetComponent<PlayerController>();
        collider = GetComponentInChildren<CapsuleCollider>();
    }

    // Update is called once per frame
    void Update()
    {
        if (controller.input.Player.Interact.WasPerformedThisFrame())
        {
            Debug.Log("Pressed interact");
            PickUpItem();
        }
    }

    void PickUpItem()
    {
        RaycastHit[] items = Physics.BoxCastAll(collider.bounds.center, Vector3.one * 2f, transform.forward, transform.rotation, 3f, mask);

        foreach (var item in items)
        {
            if (item.collider.GetComponent<PickUpBehavior>())
            {
                int amount = item.collider.GetComponent<PickUpBehavior>().GetAmount();
                Debug.Log("Picked up item");
                // TODO: Call on inventory events
            }
        }
    }
}
