using UnityEngine;
using System.Collections;

public class WorldItem : MonoBehaviour
{
    public ItemDefinition itemDefinition;
    void Start()
    {
        
    }

    void Update()
    {
        
    }

    public void PickUpItem()
    {
        StartCoroutine(DestroyWorldItem());
    }

    private IEnumerator DestroyWorldItem()
    {
        yield return new WaitForSeconds(0.1f);
        Debug.Log("Item should be destroyed right after this log");
        Destroy(gameObject);
    }
}
