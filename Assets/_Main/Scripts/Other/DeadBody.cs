using System.Collections;
using UnityEngine;

public class DeadBody : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GetComponent<Animator>().enabled = false;
        StartCoroutine(Wait());
        foreach (var bone in GetComponentsInChildren<Rigidbody>())
        {
            bone.isKinematic = true;
        }
    }

    private IEnumerator Wait()
    {
        yield return new WaitForSeconds(1f);
    }

    
}
