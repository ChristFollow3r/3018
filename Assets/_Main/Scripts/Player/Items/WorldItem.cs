using UnityEngine;
using System.Collections;

public class WorldItem : MonoBehaviour
{
    public ItemDefinition itemDefinition;
    void Start()
    {
        
    }

    // Update is called once per frame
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
        Destroy(gameObject);
    }
}
