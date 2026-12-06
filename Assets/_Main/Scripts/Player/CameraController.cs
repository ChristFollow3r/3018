using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    [SerializeField] private float minCap = -20f;
    [SerializeField] private float maxCap = 60f;
    [SerializeField] private float mouseSense = .1f;
    [SerializeField] private GameObject player;
    [SerializeField] private float distance = 5f;
    [SerializeField] private Transform pivot;
    float yaw;
    float pitch;

    void Update() 
    {
        RotateCamera();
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

    // TODO: Add camera sphereCast to snap back into a safe position when something gets between the player and the camera
}


