using System.Collections;
using UnityEngine;

public class PickUpBehavior : MonoBehaviour
{
    [SerializeField] private PickUp pickUp;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public int GetAmount()
    {
        StartCoroutine(DestroyPickUp());
        return pickUp.amount;
    }

    private IEnumerator DestroyPickUp()
    {
        yield return new WaitForSeconds(1f);
        Destroy(gameObject);
    }
}
