using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class MonsterAudio : MonoBehaviour
{
    public AudioClip stepSound;
    public AudioClip hitSound;
    public AudioClip deathSound;

    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.loop = false;
    }

    public void PlayStep()
    {
        if (stepSound != null)
            audioSource.PlayOneShot(stepSound, 1.0f);
    }
    public void PlayHit()
    {
        if (hitSound != null)
            audioSource.PlayOneShot(hitSound, 1.0f);
    }

    public void PlayDeath()
    {
        if (deathSound != null)
            audioSource.PlayOneShot(deathSound, 1.0f);
    }
}