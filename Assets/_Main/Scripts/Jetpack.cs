using UnityEngine;

public class Jetpack : MonoBehaviour
{
    private PlayerController controller;
    private Rigidbody rb;
    private bool isRepaired = false;

    #region Jetpack Variables
    [Header("Jetpack Settings")]
    [SerializeField] private float impulseForce = 3f;
    [SerializeField] private float maxFuelAmount = 30f;
    [SerializeField] private AudioSource thrustSound;
    private float thrustMultiplier = 0f;
    private float currentFuelAmount = 0f;
    private bool canFly;
    private bool wasFlying;
    #endregion

    #region Unity Events
    void Awake()
    {
        controller = GetComponent<PlayerController>();
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        canFly = currentFuelAmount > 0 && controller.input.Player.Jump.IsInProgress();
    }


    void FixedUpdate()
{
    bool isFlying = canFly && isRepaired;

    if (isFlying)
    {
        if (!wasFlying)
        {
            thrustSound.Play(); // fuck

            if (rb.linearVelocity.y < 0f)
            {
                Vector3 velocity = rb.linearVelocity;
                velocity.y = 0f;
                rb.linearVelocity = velocity;
            }
        }

        Propulse();
    }
    
    else
    {
        thrustMultiplier = 0f;

        if (wasFlying)
        {
            thrustSound.Stop(); // And double fuck
        }
    }

    wasFlying = isFlying;
}
    #endregion

    private void Propulse() // TODO: Reset linearVelocity.y in the rigidbody whenever space is pressed
    {
        currentFuelAmount -= Time.deltaTime;

        thrustMultiplier = Mathf.MoveTowards(thrustMultiplier, 1f, Time.fixedDeltaTime / 0.16f); // Pray that it works

        if (rb.linearVelocity.y > 10f) return;
        rb.AddForce(Vector3.up * impulseForce * thrustMultiplier, ForceMode.Acceleration);

    }

    public void Repair()
    {
        isRepaired = true;
        Debug.Log("The jetpack has been repaired");
    }

    public void AddFuel(float amount)
    {
        currentFuelAmount += amount;
    }
}