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

    #region Sound
    public void StartProgressSound()
    {
        source.clip = progressSound;
        source.loop = true;
        source.Play();
    }

    public void StopProgressSound()
    {
        source.loop = false;
        source.Stop();
    }

    public void PlayFinishSound()
    {
        StopProgressSound();
        source.PlayOneShot(finishSound);
    }

    public void PlayCancelSound()
    {
        StopProgressSound();
        source.PlayOneShot(canceledSound);
    }
    #endregion

    #region Particles
    public void ProgressParticles()
    {
        progressParticles.Play();
    }

    public void StopProgressParticles()
    {
        progressParticles.Stop(true, ParticleSystemStopBehavior.StopEmitting);
    }

    public void FinishParticles()
    {
        finishParticles.Play();
    }
    #endregion
}
