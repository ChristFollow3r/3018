using UnityEngine;

[CreateAssetMenu(fileName = "PickUp", menuName = "Scriptable Objects/PickUp")]
public class PickUp : ScriptableObject
{
    public Texture2D icon;
    public GameObject model;
    public string id;
    public int amount;
    
}
