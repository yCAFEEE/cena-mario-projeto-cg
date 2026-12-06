using UnityEngine;

public class FireworkAnimationSound : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip fireworkClip;

    private void Awake()
    {
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }
    }

    public void PlayFireworkSound()
    {
        if (audioSource != null && fireworkClip != null)
        {
            audioSource.PlayOneShot(fireworkClip);
        }
    }
}
