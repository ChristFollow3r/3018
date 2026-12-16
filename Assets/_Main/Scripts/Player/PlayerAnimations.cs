using Unity.VisualScripting;
using UnityEngine;

public class PlayerAnimations : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private PlayerController playerController;
    [SerializeField] private Rigidbody rb;
    [SerializeField] private AudioSource source;
    [SerializeField] private AudioClip jumpGrunt;

    // Update is called once per frame
    void Update()
    {
        Jump();
        Locomotion();
    }

    void Locomotion()
    {
        Vector3 velocity = rb.linearVelocity;   
        animator.SetFloat("velocity", new Vector3(velocity.x, 0f, velocity.z).magnitude);
    }

    void Jump() 
    {
        animator.SetBool("isGrounded", playerController.isGrounded);
        animator.SetBool("isFlying", false); // TODO: Change this and use the jetpack script
        animator.SetFloat("yVelocity", rb.linearVelocity.y);
        source.PlayOneShot(jumpGrunt);
    }
}
