using UnityEngine;

public class EnemySpawnPoint : MonoBehaviour
{
    // A flag to quickly check if this point is currently in use.
    public bool isOccupied { get; set; } = false;
    
    // Optional: Draw a sphere in the editor to visualize the spawn radius
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, 0.5f);
    }
}