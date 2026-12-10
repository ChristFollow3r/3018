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
        var playerInput = playerController.input.Player.Move.ReadValue<Vector2>();
        
        animator.SetFloat("x", playerInput.x);
        animator.SetFloat("z", playerInput.y);
        
        animator.SetFloat("velocity", rb.linearVelocity.magnitude);
    }

    void Jump() // This gonna be tricky. Mind the stupid jetpack
    {
        
    }
}
