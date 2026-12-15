using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    [SerializeField] private float minCap = -20f;
    [SerializeField] private float maxCap = 60f;
    [SerializeField] private float mouseSense = .1f;
    [SerializeField] private float distance = 5f;
    [SerializeField] private Transform pivot;
    [Header("Camera snap")]
    [SerializeField] private LayerMask walls;
    [SerializeField] private float sphereCastRadius = 0.5f;
    float yaw;
    float pitch;

    void Update() 
    {
        RotateCamera();
    }

    void LateUpdate()
    {
        CameraSnap();
    }

    void RotateCamera()
    {
        Vector2 mouseInput = Mouse.current.delta.ReadValue();

        yaw += mouseInput.x * mouseSense;
        pitch -= mouseInput.y * mouseSense;
        pitch = Mathf.Clamp(pitch, minCap, maxCap);

        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
        transform.position = pivot.position - rotation * Vector3.forward * distance;

        transform.rotation = rotation;
    }

    void CameraSnap()
    {
        Vector3 targetPosition = pivot.transform.position;
        Vector3 cameraOffset = transform.position - targetPosition;
        float distance = cameraOffset.magnitude;

        if (distance > 0.001f)
        {
            Vector3 direction = cameraOffset.normalized;

            if (Physics.SphereCast(targetPosition, sphereCastRadius, direction, out RaycastHit hit, distance, walls))
            {
                transform.position = targetPosition + direction * hit.distance;
            }
        }
    }
}


