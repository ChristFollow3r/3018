using UnityEngine;

public class PlayerAnimations : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private PlayerController playerController;
    [SerializeField] private Rigidbody rb;

    // Update is called once per frame
    void Update()
    {
        Locomotion();
    }

    void Locomotion()
    {
        Vector3 velocity = rb.linearVelocity;   
        animator.SetFloat("velocity", rb.linearVelocity.magnitude);
    }

    void Jump() // This gonna be tricky. Mind the stupid jetpack
    {
        
    }
}
