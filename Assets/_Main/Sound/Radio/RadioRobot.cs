using System.Collections;
using UnityEngine;

public class RadioRobot : MonoBehaviour
{
    private Animator animator;
    private bool canDance = false;
    void Awake()
    {
        animator = GetComponent<Animator>();
    }
    public void Dance()
    {
        canDance = !canDance;
        StartCoroutine(Wait());
        animator.SetBool("canDance", canDance);
    }

    private IEnumerator Wait()
    {
        yield return new WaitForSeconds(3);
    }
}
