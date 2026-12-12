using System;
using UnityEngine;

public class Jetpack : MonoBehaviour
{
    private PlayerController controller;
    private Rigidbody rb;
    private bool isRepaired = false;
    [SerializeField] RepairController jetpackRepairController;

    #region Jetpack Variables
    [Header("Jetpack Settings")]
    [SerializeField] private float impulseForce = 3f;
    [SerializeField] private float maxFuelAmount = 30f;
    private float currentFuelAmount = 0f;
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
        onFuelRecharge += FillJetpackTank; // I don't like this
        jetpackRepairController.onJetpackRepaired += RepairJetpack;
    }

    void Onsable()
    {
        onFuelRecharge -= FillJetpackTank;
        jetpackRepairController.onJetpackRepaired -= RepairJetpack;
    }
    void Start()
    {
        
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

    private void RepairJetpack()
    {
        isRepaired = true;
        Debug.Log("The jetcpack has been repaired");
    }

    private void FillJetpackTank(float amount)
    {
        currentFuelAmount += amount;
    }
}
