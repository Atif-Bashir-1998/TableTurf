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
    public AudioClip menuMusicClip;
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

    public void PlayMusic(AudioClip clip)
    {
        if (musicSource == null)
        {
            Debug.LogError("SoundManager: musicSource AudioSource is not assigned!");
            return;
        }

        if (clip != null && musicSource.clip != clip)
        {
            musicSource.clip = clip;
            musicSource.loop = true; // Ensure it is set to loop
            musicSource.Play();
        }
        else if (clip != null && musicSource.clip == clip && !musicSource.isPlaying)
        {
             // If the clip is already set but was paused/stopped, just play it
            musicSource.Play();
        }
    }

    public void StopMusic()
    {
        if (musicSource != null && musicSource.isPlaying)
        {
            musicSource.Stop();
        }
    }
}