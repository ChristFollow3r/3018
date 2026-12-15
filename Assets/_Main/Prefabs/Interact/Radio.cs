using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class Radio : MonoBehaviour
{
    [SerializeField] private PlayerController pController;
    [SerializeField] private AudioClip[] music;
    [SerializeField] private AudioClip radioSounds;
    [SerializeField] private AudioClip clickSound;
    [SerializeField] private float interactDistandce = 4f;
    public UnityEvent onRadioClicked;
    private AudioSource source;
    private bool isOn = false;

    #region Unity events
    void Awake()
    {
        source = GetComponent<AudioSource>();
    }
    void Update()
    {
        bool isCloseEnough = Vector3.Distance(transform.position, pController.transform.position) <= interactDistandce;
        if (isCloseEnough && pController.input.Player.Interact.WasPressedThisFrame())
        {
            onRadioClicked.Invoke(); // yes duck
        }
    }
    #endregion

    #region Radio methods
    public void Toggle()
    {
        isOn = !isOn;
        if (isOn) StartRadio();
        else StopRadio();
    }

    public void PlayRadioSound()
    {
        source.PlayOneShot(radioSounds);
    }    
    void PlayMusic()
    {
        // faaah
        int rTrack = Random.Range(0, music.Length); // double faah
        if (music.Length == 1) rTrack = 0;
        source.clip = music[rTrack];
        source.Play();
    }

    void StopMusic()
    {
        source.Stop();
    }

    private IEnumerator StartRadioLogic()
    {
        source.PlayOneShot(clickSound);
        yield return new WaitForSeconds(1f);
        PlayMusic();
    }

    private IEnumerator StopRadioLogic()
    {
        source.PlayOneShot(clickSound);
        yield return new WaitForSeconds(1f);
        StopMusic();
    }

    void StartRadio()
    {
        StopAllCoroutines();
        StartCoroutine(StartRadioLogic());
    }

    void StopRadio()
    {
        StopAllCoroutines();
        StartCoroutine(StopRadioLogic());
    }
    #endregion

}
