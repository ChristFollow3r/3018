using UnityEngine;
using UnityEngine.Playables;

public class InitialCinematic : MonoBehaviour
{
    [SerializeField] PlayableDirector director;
    [SerializeField] PlayerController controller;

    void Start()
    {
        controller.enabled = false;
        director.stopped += OnCinematicEnd;
        director.Play();
    }

    void OnCinematicEnd(PlayableDirector director)
    {
        controller.enabled = true;
    }

}
