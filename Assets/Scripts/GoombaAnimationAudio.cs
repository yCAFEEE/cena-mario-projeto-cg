using UnityEngine;

public class GoombaAnimationAudio : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip kickClip;

    private void Awake()
    {
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }
    }

    public void PlayKickSound()
    {
        if (audioSource != null && kickClip != null)
        {
            audioSource.PlayOneShot(kickClip);
        }
    }
}
