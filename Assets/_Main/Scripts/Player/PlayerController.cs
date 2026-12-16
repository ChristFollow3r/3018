using UnityEngine;
using UnityEngine.Events;

public class PlayerController : MonoBehaviour
{
    #region Variables
    [Header("Controller Settings")]
    [SerializeField] private float speed = 3f;
    [SerializeField] private float jumpForce = 4f;
    [Header("Others")]
    [SerializeField] private Camera playerCamera;
    [SerializeField] private LayerMask mask;
    [HideInInspector] public InputSystem_Actions input;
    [HideInInspector] public bool isGrounded;
    [Header("Water")]
    [SerializeField] private float waterSpeedMultiplier = 0.5f;
    [Header("Hardcoded shit")]
    [SerializeField] private AudioSource source;
    [SerializeField] private AudioClip jumpGrunt;
    private bool inWater = false;
    public bool IsWater(Collider terrain) => terrain.gameObject.layer == LayerMask.NameToLayer("Water");
    private Rigidbody rb;
    private CapsuleCollider collider;
    private bool hasJumped;

    // Imagine needing a tutorial for walking around. I mean I can understand if you never played videogames
    // But if you are grading them? It means pure incompetence
    public UnityEvent onWalkedEnough;
    private float walkTimer = 0f;
    private bool done = false;

    #endregion

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        collider = GetComponentInChildren<CapsuleCollider>();
    }

    void Start()
    {
        input = new InputSystem_Actions();
        input.Enable();
    }

    void Update()
    {
        Vector3 origin = collider.bounds.center;
        float radius = collider.radius * 0.9f;
        float distance = collider.bounds.extents.y - collider.radius + 0.1f;
        isGrounded = Physics.SphereCast(origin, radius, Vector3.down, out RaycastHit hit , distance, mask);

        if (input.Player.Jump.WasPerformedThisFrame() && isGrounded)
        {
            hasJumped = true;
        }
    }

    void FixedUpdate()
    {
        Locomotion();
        Jump();
    }

    void OnTriggerEnter(Collider other)
    {
        if (IsWater(other)) inWater = true;  
    }

    void OnTriggerExit(Collider other)
    {
        if (IsWater(other)) inWater = false;  
    }

    void Locomotion()
    {
        Vector2 movement = input.Player.Move.ReadValue<Vector2>();
        Vector3 cameraForward = playerCamera.transform.forward;
        Vector3 cameraRight = playerCamera.transform.right;

        cameraForward.y = 0;
        cameraRight.y = 0;
        cameraForward.Normalize();
        cameraRight.Normalize();

        Vector3 direction = cameraRight * movement.x + cameraForward * movement.y;
        if (direction.sqrMagnitude > 1f) direction.Normalize();

        float currentSpeed = inWater ? speed * waterSpeedMultiplier : speed;
        Vector3 targetVelocity = direction * currentSpeed;
        Vector3 currentVelocity = rb.linearVelocity;
        Vector3 horizontalVelocity = new Vector3(currentVelocity.x, 0f, currentVelocity.z);
        float acceleration = 25f;
        float deceleration = 30f;

        float rate = direction.sqrMagnitude > 0.001f ? acceleration : deceleration;
        horizontalVelocity = Vector3.MoveTowards(horizontalVelocity, targetVelocity, rate * Time.fixedDeltaTime);

        rb.linearVelocity = new Vector3(horizontalVelocity.x, currentVelocity.y, horizontalVelocity.z);
        if (rb.linearVelocity.magnitude > 0.1 && !done)
        {
            walkTimer += Time.fixedDeltaTime;
            if (walkTimer > 12f)
            {
                onWalkedEnough.Invoke();
                walkTimer = 0f;
                done = true;
            }
        }

        if (direction.sqrMagnitude > 0.001f)
        {
            Quaternion target = Quaternion.LookRotation(direction);
            rb.MoveRotation(Quaternion.Slerp(rb.rotation, target, 15f * Time.fixedDeltaTime));
        }

    }


    void Jump()
    {
        if (!hasJumped) return;
        source.PlayOneShot(jumpGrunt);
        rb.AddForce(new Vector3(0, jumpForce, 0), ForceMode.Impulse);
        hasJumped = false;
    }
}
