using System.Collections;
using UnityEngine;

public class DeadBody : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(Wait());
        GetComponent<Animator>().enabled = false;
        foreach (var bone in GetComponentsInChildren<Rigidbody>())
        {
            bone.isKinematic = true;
        }
    }

    private IEnumerator Wait()
    {
        yield return new WaitForSeconds(20f);
    }

    
}
