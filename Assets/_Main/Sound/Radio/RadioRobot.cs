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
        StartCoroutine(WaitAndDance());
    }

    private IEnumerator WaitAndDance()
    {
        yield return new WaitForSecondsRealtime(3f);
        canDance = !canDance;
        animator.SetBool("canDance", canDance);
    }
}
