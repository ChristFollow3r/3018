using System.Collections;
using UnityEngine;

public class EerieSounds : MonoBehaviour
{
    [SerializeField] AudioClip[] sounds;
    [SerializeField] private float minWait = 40f;
    [SerializeField] private float maxWait = 200f;
    private AudioSource source;
    void Awake()
    { 
        source = GetComponent<AudioSource>();
    }
    void Start()
    {
        if (source != null && sounds.Length > 0)
        {
            StartCoroutine(PlayEerieSound());
        }
    }

    private IEnumerator PlayEerieSound()
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(minWait, maxWait));
            source.pitch = Random.Range(0.9f, 1.1f);
            source.PlayOneShot(sounds[Random.Range(0, sounds.Length)]);
        }
    }
}
