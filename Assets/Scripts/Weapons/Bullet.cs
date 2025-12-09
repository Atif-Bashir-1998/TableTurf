using UnityEngine;

public class Bullet : MonoBehaviour
{
    // You can set the damage here, or pass it from the GunScript if needed
    public int damageAmount = 1; 

    private bool hasHit = false;

    private int enemyLayerID;

    void Start()
    {
        // Get the numeric ID for the "Enemy" layer once
        enemyLayerID = LayerMask.NameToLayer("Enemy");
        if (enemyLayerID == -1)
        {
            Debug.LogError("Bullet Script: Layer 'Enemy' not found! Check your Unity Project Layers.");
        }
    }

    // This function is called when the bullet collides with another object
    void OnCollisionEnter(Collision collision)
    {
        // 🚨 CRITICAL: Check the flag immediately to prevent double execution
        if (hasHit)
        {
            return;
        }
        
        hasHit = true; // Set the flag so this block won't run again
        
        // OPTIONAL: Disable the collider to physically stop further collision checks
        // GetComponent<Collider>().enabled = false; 

        Debug.Log($"Bullet hit: {collision.gameObject.name}");

        GameObject hitObject = collision.gameObject;
        
        if (hitObject.layer == enemyLayerID)
        {
            // 1. Check if the hit object has the EnemyHealthScript component.
            // Note: We use the *exact* script name from your file: EnemyHealthScript.
            EnemyHealthScript enemyHealth = hitObject.GetComponent<EnemyHealthScript>();

            if (enemyHealth != null)
            {
                // 2. The collision is valid and has the health component. Apply damage.
                enemyHealth.TakeDamage(damageAmount);
                Debug.Log($"Bullet damaged Enemy: {hitObject.name} for {damageAmount}");
            }
        }

        // 3. IMMEDIATELY DESTROY THE BULLET upon impact
        // Note: Destroy doesn't happen instantly, which is why the 'hasHit' flag is vital.
        // Destroy(gameObject);
    }
}
