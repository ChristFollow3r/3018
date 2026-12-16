using UnityEngine;

public class StepSound : MonoBehaviour
{
    [SerializeField] private PlayerController player;
    [SerializeField] private Terrain terrain;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip[] grassStep;
    [SerializeField] private AudioClip[] dirtStep;
    [SerializeField] private AudioClip[] sandStep;
    [SerializeField] private AudioClip[] waterStep;

    private void PlayStepSound()
    {
        var data = terrain.terrainData;
        var local = transform.position - terrain.transform.position;

        int x = (int)(local.x / data.size.x * data.alphamapWidth);
        int z = (int)(local.z / data.size.z * data.alphamapHeight);

        float[,,] map = data.GetAlphamaps(x, z, 1, 1);

        int texture = 0;
        for (int i = 0; i < map.GetLength(2); i++)
        {
            if (map[0, 0, i] > map[0, 0, texture])
            {
                texture = i;
            }
        }

        switch (texture)
        {
            case 0:
                audioSource.PlayOneShot(grassStep[Random.Range(0, grassStep.Length)], 1);
                break;

            case 1:
                audioSource.PlayOneShot(sandStep[Random.Range(0, sandStep.Length)], 1);
                break;
            
            case 2:
                audioSource.PlayOneShot(dirtStep[Random.Range(0, dirtStep.Length)], 1);
                break;
            case 3:
                audioSource.PlayOneShot(waterStep[Random.Range(0, waterStep.Length)], 1);
                break;

        }
       
    }

    public void Footstep(AnimationEvent e) // Dam it works. TODO: Check if the player is grounded to play the sound. Done
    {
        if (!player.isGrounded) return;
        if (e.animatorClipInfo.weight < 0.2f) return;   
        PlayStepSound();
    }

}
