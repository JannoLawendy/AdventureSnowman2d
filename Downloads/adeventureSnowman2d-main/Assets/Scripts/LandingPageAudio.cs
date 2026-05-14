using UnityEngine;

// Attach to any GameObject in LandingScene. Drag music_1 into the Music Clip field.
public class LandingPageAudio : MonoBehaviour
{
    [SerializeField] private AudioClip musicClip;

    private AudioSource audioSource;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        audioSource.loop = true;
        audioSource.playOnAwake = false;
    }

    void Start()
    {
        if (musicClip != null)
        {
            audioSource.clip = musicClip;
            audioSource.Play();
        }
    }

    void OnDestroy()
    {
        audioSource.Stop();
    }
}
