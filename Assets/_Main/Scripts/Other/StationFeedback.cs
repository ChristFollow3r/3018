using UnityEngine;

public class StationFeedback : MonoBehaviour
{
    [Header("Audio")]
    [SerializeField] private AudioSource source;
    [SerializeField] private AudioClip progressSound;
    [SerializeField] private AudioClip finishSound;
    [SerializeField] private AudioClip canceledSound;

    [Header("VFX")]
    [SerializeField] private ParticleSystem beaconParticles;
    [SerializeField] private ParticleSystem finishParticles;

    public void StartFeedback()
    {
        source.clip = progressSound;
        source.loop = true;
        source.Play();
    }

    public void FinishFeedback()
    {
        source.loop = false;
        source.Stop();
        source.PlayOneShot(finishSound);

        beaconParticles.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        finishParticles.Play();
    }

    public void CancelFeedback()
    {
        source.loop = false;
        source.Stop();
        source.PlayOneShot(canceledSound);
    }
}
