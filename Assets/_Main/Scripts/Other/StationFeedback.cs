using UnityEngine;

public class StationFeedback : MonoBehaviour
{
    [Header("Audio")]
    [SerializeField] private AudioSource source;
    [SerializeField] private AudioClip progressSound;
    [SerializeField] private AudioClip finishSound;
    [SerializeField] private AudioClip canceledSound;

    [Header("VFX")]
    [SerializeField] private ParticleSystem progressParticles;
    [SerializeField] private ParticleSystem finishParticles;

    // Update is called once per frame
    void Update()
    {
        
    }
    #region Sound
    public void PlayProgressSound()
    {
        source.PlayOneShot(progressSound);
    }

    public void PlayFinishSound()
    {
        source.PlayOneShot(finishSound);
    }

    public void PlayCancelSound()
    {
        source.PlayOneShot(canceledSound);
    }
    #endregion

    #region Particles
    public void ProgressParticles()
    {
        progressParticles.Play();
    }

    public void FinishParticles()
    {
        finishParticles.Play();
    }
    #endregion
}
