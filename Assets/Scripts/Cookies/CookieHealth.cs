using UnityEngine;

public class CookieHealth : MonoBehaviour
{
    // Reference to the central manager
    private CookieManager manager;

    [Header("Audio")]
    [Tooltip("The sound clip to play when the cookie is eaten.")]
    [SerializeField] private AudioClip eatSoundClip; 
    [Tooltip("Volume of the sound when played at the cookie's location.")]
    [SerializeField] private float eatSoundVolume = 0.8f;

    // Public method to set the manager reference after instantiation
    public void SetManager(CookieManager cookieManager)
    {
        manager = cookieManager;
    }

    void Start()
    {
        if (manager == null)
        {
            Debug.LogError("CookieManager reference is missing on " + gameObject.name + ". Was it spawned correctly?");
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        Debug.Log("Collision Entered" + collision.gameObject);
        // Check if the collided object is on the "Enemy" layer.
        // We use the LayerMask utility to check the layer name.
        if (collision.gameObject.layer == LayerMask.NameToLayer("Enemy"))
        {
            HandleEnemyCollision();
        }
    }

    private void HandleEnemyCollision()
    {
        if (eatSoundClip != null)
        {
            // PlayClipAtPoint creates a temporary GameObject with an AudioSource 
            // at the given position and plays the clip, solving the destruction issue.
            AudioSource.PlayClipAtPoint(eatSoundClip, transform.position, eatSoundVolume);
        }
        
        if (manager != null)
        {
            manager.CookieEaten();
        }
        Destroy(gameObject);
    }
}