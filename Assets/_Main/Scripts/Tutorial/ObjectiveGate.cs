using UnityEngine;

public class ObjectiveGate : MonoBehaviour
{
    [SerializeField] private ObjectiveManager objectives;
    [SerializeField] private Objective[] activeDuringObjective;
    [SerializeField] private GameObject[] targets;

    void OnEnable()
    {
        objectives.OnObjectiveChanged += Refresh;
    }

    void OnDisable()
    {
        objectives.OnObjectiveChanged -= Refresh;
    }

    void Refresh()
    {
        bool active = false;

        foreach (var o in activeDuringObjective)
        {
            if (objectives.IsCurrentObjective(o))
            {
                active = true;
                break;
            }
        }
        foreach (var t in targets) t.SetActive(active);
    }
}
