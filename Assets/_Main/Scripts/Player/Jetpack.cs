using UnityEngine;

public class Jetpack : MonoBehaviour
{
    // private PlayerController controller;
    private Rigidbody rb;

    bool up, down;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        // controller = GetComponent<PlayerController>();
    }

    void FixedUpdate()
    {

    }

    void PropulseUp()
    {
        // if (controller) {}
    }
}
