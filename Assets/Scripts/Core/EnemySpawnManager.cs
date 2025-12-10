using UnityEngine;
using System.Collections.Generic;
using System.Linq; // Needed for List manipulation

public class EnemySpawnerManager : MonoBehaviour
{
    public static EnemySpawnerManager Instance { get; private set; }
    
    [Header("Settings")]
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private int maxActiveEnemies = 3;
    [SerializeField] private float spawnCooldown = 5f; // Time between spawn attempts

    [Header("Runtime Data")]
    private int currentActiveEnemies = 0;
    private List<EnemySpawnPoint> availablePoints;
    
    private void Awake() 
    {
        // Simple Singleton pattern
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }
    
    void Start()
    {
        // Find all spawn points in the scene
        availablePoints = FindObjectsOfType<EnemySpawnPoint>().ToList();
        
        if (availablePoints.Count == 0)
        {
            Debug.LogError("No EnemySpawnPoint components found in the scene!");
            return;
        }

        // Start the continuous spawn cycle
        StartCoroutine(SpawnCycleRoutine());
    }

    private System.Collections.IEnumerator SpawnCycleRoutine()
    {
        while (true)
        {
            // 1. Wait for the cooldown period
            yield return new WaitForSeconds(spawnCooldown);

            // 2. Check the active enemy constraint
            if (currentActiveEnemies < maxActiveEnemies)
            {
                AttemptSpawn();
            }
        }
    }

    private void AttemptSpawn()
    {
        // Find all unoccupied points
        List<EnemySpawnPoint> unoccupiedPoints = availablePoints
            .Where(p => !p.isOccupied)
            .ToList();
        
        if (unoccupiedPoints.Count > 0)
        {
            // Pick a random unoccupied point
            int randomIndex = Random.Range(0, unoccupiedPoints.Count);
            EnemySpawnPoint spawnPoint = unoccupiedPoints[randomIndex];

            // Instantiate the enemy
            GameObject newEnemy = Instantiate(enemyPrefab, spawnPoint.transform.position, spawnPoint.transform.rotation);
            
            // Mark the point as occupied and update the count
            spawnPoint.isOccupied = true;
            currentActiveEnemies++;
            
            // Optional: Pass the spawn point reference to the enemy so it can mark it free upon death
            newEnemy.GetComponent<EnemyHealthScript>().SetSpawnPoint(spawnPoint);
        }
    }

    /// <summary>
    /// Called by the EnemyHealthScript when an enemy dies.
    /// </summary>
    public void MonsterDied(EnemySpawnPoint pointFreed)
    {
        currentActiveEnemies--;
        pointFreed.isOccupied = false; // Mark the point as free
        
        Debug.Log($"Monster died. Active count: {currentActiveEnemies}. Checking for immediate respawn.");
        
        // You could check the count immediately and potentially call AttemptSpawn()
        // instead of waiting for the next cooldown tick.
    }
}