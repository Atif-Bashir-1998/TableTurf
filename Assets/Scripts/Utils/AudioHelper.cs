using UnityEngine;

public static class AudioHelper
{
    /// <summary>
    /// Plays a random AudioClip from an array on the given AudioSource.
    /// </summary>
    public static void PlayRandomClip(AudioSource source, AudioClip[] clips, float volume = 1f)
    {
        if (source == null || clips == null || clips.Length == 0)
        {
            // Fail silently if no source or clips are provided
            return;
        }

        // 1. Select a random index
        int randomIndex = Random.Range(0, clips.Length);
        
        // 2. Play the clip using PlayOneShot (to avoid interrupting other sounds on the source)
        source.PlayOneShot(clips[randomIndex], volume);
    }
}