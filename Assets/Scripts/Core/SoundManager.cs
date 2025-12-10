using UnityEngine;
using System.Collections;

public class SoundManager : MonoBehaviour
{
    // Singleton Access
    public static SoundManager Instance { get; private set; }

    [Header("Global Audio Sources")]
    // Source for background music (usually looping)
    [SerializeField] private AudioSource musicSource; 
    // Source for non-positional UI/global SFX (like kill confirmed)
    [SerializeField] private AudioSource sfxSource; 

    [Header("Global Audio Clips")]
    public AudioClip killConfirmedClip;
    // public AudioClip uiClickClip; 

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// Plays a non-positional sound effect.
    /// </summary>
    public void PlaySFX(AudioClip clip, float volume = 1f)
    {
        if (clip != null && sfxSource != null)
        {
            sfxSource.PlayOneShot(clip, volume);
        }
    }

    public void PlayWaveAnnouncement(AudioClip clip)
    {
        // Ensures the announcement is played with high priority/volume
        PlaySFX(clip, 1.0f); 
    }

    // You can add more specialized functions here:
    // public void PlayMusic(AudioClip clip) { ... }
}