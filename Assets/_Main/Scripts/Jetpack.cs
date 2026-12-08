using System;
using UnityEngine;

public class Jetpack : MonoBehaviour
{
    private PlayerController controller;
    private Rigidbody rb;

    #region Jetpack Variables
    [Header("Jetpack Settings")]
    [SerializeField] private float impulseForce = 3f;
    [SerializeField] private float maxFuelAmount = 30f;
    private float currentFuelAmount;
    private bool canFly;
    #endregion

    public event Action<float> onFuelRecharge;

    #region Unity Events
    void Awake()
    {
        controller = GetComponent<PlayerController>();
        rb = GetComponent<Rigidbody>();
    }
    void OnEnable()
    {
        onFuelRecharge += FillJetpackTank;
    }

    void Onsable()
    {
        onFuelRecharge -= FillJetpackTank;
    }
    void Start()
    {
        currentFuelAmount = maxFuelAmount;
    }
    void Update()
    {
        canFly = currentFuelAmount > 0 && controller.input.Player.Jump.IsInProgress();
    }

    void FixedUpdate()
    {
        if (canFly)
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

    private void FillJetpackTank(float amount) // TODO: Add fuel enum type and switch on that for adding fuel
    {
        currentFuelAmount += amount;
    }
}
