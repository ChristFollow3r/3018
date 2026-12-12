using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class ObjectiveManager : MonoBehaviour
{
    [SerializeField] private List<Objective> objectives;
    private TextMeshProUGUI objectiveText;
    private int current = 0;

    void Awake()
    {
        objectiveText = GetComponent<TextMeshProUGUI>();
    }

    void Start()
    {
        objectiveText.text = CurrentObjective();
    }

    private string CurrentObjective()
    {
        return objectives[current].objective;
    }

    public void CompleteObjective(Objective completed)
    {
        if (objectives[current] != completed) return;
        if (current >= objectives.Count - 1) return;
        
        current++;
        objectiveText.text = CurrentObjective();
    }
}
