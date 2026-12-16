using UnityEngine;

public class LocationObjectiveTrigger : MonoBehaviour
{
    [SerializeField] private ObjectiveManager objectives;
    [SerializeField] private Objective objective;

    void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            objectives.CompleteObjective(objective);
        }        
    }
}
