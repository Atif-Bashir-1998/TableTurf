using UnityEngine;

public class MenuMusicController : MonoBehaviour
{
    // This script should be attached to any GameObject in the Menu scene.

    void Start()
    {
        // Ensure the SoundManager is ready and the clip is assigned
        if (SoundManager.Instance != null && SoundManager.Instance.menuMusicClip != null)
        {
            SoundManager.Instance.PlayMusic(SoundManager.Instance.menuMusicClip);
        }
        else if (SoundManager.Instance == null)
        {
            Debug.LogError("MenuMusicController: SoundManager.Instance is null. Check Script Execution Order.");
        }
    }
}