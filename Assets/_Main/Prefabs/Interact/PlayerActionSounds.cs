using Unity.VisualScripting;
using UnityEngine;

public class PlayerActionSounds : MonoBehaviour
{
    [SerializeField] private AudioSource source;
    [SerializeField] private AudioClip pickUpSound;

    public void PlayPickUpSound()
    {
        source.PlayOneShot(pickUpSound);
    }
}
