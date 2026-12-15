using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class NPC_Brain : MonoBehaviour
{
    private Animator animator;
    public UnityEvent onInteraction;
    void Awake()
    {
        animator = GetComponent<Animator>();
        StartCoroutine(Talk());
    }

    void Update()
    {
        
    }

    private IEnumerator Talk()
    {
        yield return new WaitForSeconds(5);
        animator.SetTrigger("isTalking");
        
    }
}
