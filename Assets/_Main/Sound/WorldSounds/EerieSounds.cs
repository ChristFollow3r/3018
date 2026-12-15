using System.Collections;
using UnityEngine;

public class EerieSounds : MonoBehaviour
{
    [SerializeField] AudioClip[] sounds;
    private AudioSource source;
    void Start()
    {
        source = GetComponent<AudioSource>();
        if (source != null || sounds.Length > 0)
        {
            StartCoroutine(PlayEerieSound());
        }
    }
    void Update()
    {
        
    }

    private IEnumerator PlayEerieSound()
    {
        while (true)
        {
            float waitForNextSound = Random.Range(30f, 120f);
            int randomSound = Random.Range(0, sounds.Length);
            source.PlayOneShot(sounds[randomSound]);
            yield return new WaitForSeconds(waitForNextSound);
        }
    }
}
