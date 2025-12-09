using UnityEngine;

public class CookieHealth : MonoBehaviour
{
    // Reference to the central manager
    private CookieManager manager; 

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
        if (manager != null)
        {
            manager.CookieEaten();
        }
        Destroy(gameObject);
    }
}