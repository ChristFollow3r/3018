using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class ObjectiveManager : MonoBehaviour
{
    [SerializeField] private List<Objective> objectives;
    [SerializeField] private TextMeshProUGUI objectiveText;
    [SerializeField] private TextMeshProUGUI tipText;
    [SerializeField] private AudioSource source;
    [SerializeField] private AudioClip objectiveSound;
    private int current = 0;
    public event Action OnObjectiveChanged;
    public bool IsCurrentObjective(Objective objective) => objectives[current] == objective;

    void Start()
    {
        objectiveText.text = CurrentObjective();
        tipText.text = CurrentTip();
        OnObjectiveChanged?.Invoke();
    }

    private string CurrentObjective()
    {
        return objectives[current].objective;
    }

    private string CurrentTip()
    {
        return objectives[current].tip;
    }

    public void CompleteObjective(Objective completed)
    {
        if (objectives[current] != completed) return;
        if (current >= objectives.Count - 1) return;
        
        current++;
        objectiveText.text = CurrentObjective();
        tipText.text = CurrentTip();
        source.PlayOneShot(objectiveSound);
        OnObjectiveChanged?.Invoke();
    }
}
