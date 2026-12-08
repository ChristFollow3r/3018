using System.Collections;
using UnityEngine;

public class PickUpBehavior : MonoBehaviour
{
    [SerializeField] private PickUp pickUp;
    public int GetAmount()
    {
        StartCoroutine(DestroyPickUp());
        return pickUp.amount;
    }

    private IEnumerator DestroyPickUp()
    {
        yield return new WaitForSeconds(0.1f);
        Destroy(gameObject);
    }
}
