using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using System.Collections; // Make sure this is present for Coroutines

public class EnemySpawnerManager : MonoBehaviour
{
    public static EnemySpawnerManager Instance { get; private set; }
    
    [Header("Settings")]
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private int maxActiveEnemies = 3; // Maximum enemies allowed on the table at once.
    [SerializeField] private float spawnDelayBetweenEnemies = 1f; // Delay between spawning enemies within a wave.
    [SerializeField] private float waveRestTime = 8f; // Time delay between waves.
    [SerializeField] private int maxLevel = 6; // The highest level to run (where max enemies = 6)
    
    [Header("Runtime Data")]
    private int currentActiveEnemies = 0;
    private int currentWaveLevel = 0;
    private int enemiesRemainingInWave = 0; // The total number of enemies to kill this wave.
    
    private List<EnemySpawnPoint> availablePoints;
    
    // --- NEW: Audio References for Announcements ---
    [Header("Audio Announce")]
    [SerializeField] private AudioClip waveStartAnnounceClip; // Clip for "Wave 1!"
    
    private void Awake() 
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }
    
    void Start()
    {
        availablePoints = FindObjectsOfType<EnemySpawnPoint>().ToList();
        
        if (availablePoints.Count == 0)
        {
            Debug.LogError("No EnemySpawnPoint components found in the scene!");
            return;
        }

        // START THE WAVE SEQUENCE
        StartCoroutine(WaveSequenceRoutine());
    }

    // REMOVED: private System.Collections.IEnumerator SpawnCycleRoutine()

    /// <summary>
    /// Controls the flow of the entire game's wave sequence.
    /// </summary>
    private IEnumerator WaveSequenceRoutine()
    {
        // Give a moment for the scene to load and audio manager to be ready
        yield return new WaitForSeconds(2f); 

        // Start from Level 1
        currentWaveLevel = 1;
        
        // Continue looping until the max level is reached
        while (currentWaveLevel <= maxLevel)
        {
            int totalEnemiesToSpawn = currentWaveLevel; // Wave 1 = 1 enemy, Wave 2 = 2 enemies, etc.
            enemiesRemainingInWave = totalEnemiesToSpawn;
            
            Debug.Log($"--- Starting Wave {currentWaveLevel} (Total Enemies: {totalEnemiesToSpawn}) ---");
            
            // 1. WAVE START ANNOUNCEMENT
            Debug.LogWarning("StartingAnnouncement");
            Debug.LogWarning(SoundManager.Instance);
            
            // 2. SPAWN ENEMIES FOR THE CURRENT WAVE
            yield return StartCoroutine(SpawnWaveRoutine(totalEnemiesToSpawn));
            
            // 3. WAIT FOR WAVE TO BE CLEARED (enemiesRemainingInWave must reach 0)
            yield return StartCoroutine(WaitForWaveClearanceRoutine());
            
            // 4. WAVE END/REST
            Debug.Log($"Wave {currentWaveLevel} cleared! Resting for {waveRestTime} seconds.");
            if (SoundManager.Instance != null && waveStartAnnounceClip != null)
            {
                Debug.LogWarning("Done Announcement");
                // We'll use a new function on SoundManager to play the unique clip
                SoundManager.Instance.PlayWaveAnnouncement(waveStartAnnounceClip);
            }
            yield return new WaitForSeconds(waveRestTime);
            
            currentWaveLevel++; // Advance to the next level
        }

        Debug.Log("MAX LEVEL REACHED. GAME COMPLETE!");

        AppSceneManager.Instance.LoadScene(AppSceneManager.GameScene.Menu);
        // Optional: Trigger Game Win State
    }
    
    /// <summary>
    /// Spawns the required number of enemies for the current wave, respecting the max active constraint.
    /// </summary>
    private IEnumerator SpawnWaveRoutine(int totalEnemies)
    {
        int enemiesSpawned = 0;
        
        // Loop until all enemies for this wave are spawned
        while (enemiesSpawned < totalEnemies)
        {
            // Check if we can spawn more enemies based on the MAX ACTIVE limit
            if (currentActiveEnemies < maxActiveEnemies)
            {
                if (AttemptSpawn()) // AttemptSpawn now returns success status
                {
                    enemiesSpawned++;
                    // Wait between spawning individual enemies within the wave
                    yield return new WaitForSeconds(spawnDelayBetweenEnemies);
                }
                else
                {
                    // If we failed to find an empty spawn point, wait a short time and try again
                    yield return new WaitForSeconds(1f);
                }
            }
            else
            {
                // We are at the max active limit, wait for an enemy to die
                yield return null; 
            }
        }
    }
    
    /// <summary>
    /// Waits in the background until the wave completion counter reaches zero.
    /// </summary>
    private IEnumerator WaitForWaveClearanceRoutine()
    {
        // Loop as long as there are still enemies that need to be killed this wave
        while (enemiesRemainingInWave > 0)
        {
            yield return null;
        }
    }


    /// <summary>
    /// Attempts to spawn a single enemy at an unoccupied point.
    /// </summary>
    /// <returns>True if an enemy was successfully spawned, False otherwise.</returns>
    private bool AttemptSpawn()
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
            
            // Mark the point as occupied and update the active count
            spawnPoint.isOccupied = true;
            currentActiveEnemies++;
            
            // Pass the spawn point reference to the enemy
            newEnemy.GetComponent<EnemyHealthScript>().SetSpawnPoint(spawnPoint);
            return true;
        }
        return false;
    }

    /// <summary>
    /// Called by the EnemyHealthScript when an enemy dies.
    /// </summary>
    public void MonsterDied(EnemySpawnPoint pointFreed)
    {
        // This is the core logic that tracks the constraints and wave progress
        currentActiveEnemies--;
        enemiesRemainingInWave--; // Decrement the wave progress counter
        
        pointFreed.isOccupied = false; // Mark the point as free
        
        Debug.Log($"Monster died. Wave enemies left: {enemiesRemainingInWave}. Active count: {currentActiveEnemies}.");
    }
}