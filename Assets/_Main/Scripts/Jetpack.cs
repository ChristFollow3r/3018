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
    private float currentFuelAmount = 0f;
    private bool canFly;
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
        if (canFly && isRepaired)
        {
            Propulse();
        }
    }
    #endregion

    private void Propulse() // TODO: Reset linearVelocity.y in the rigidbody whenever space is pressed
    {
        currentFuelAmount -= Time.deltaTime;
        rb.AddForce(Vector3.up * impulseForce, ForceMode.Force);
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