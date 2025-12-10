using System.Collections;
using UnityEngine;

// public class EnemyHealthScript : MonoBehaviour
public class EnemyHealthScript : Interactive
{
    [SerializeField] private PlayerMovementScript playerMovement;
    [SerializeField] private PlayerShootingScript playerShooting;
    [SerializeField] int maxHealth = 3;
    [SerializeField] int currentHealth;
    [SerializeField] float healthDropInterval = 1.0f;

    private bool isDead = false;

    [SerializeField] private HealthbarScript healthbar;

    private Coroutine healthDropCoroutine;

    [SerializeField] private Animator animator;
    private const string ATTACK_PARAM_NAME = "isAttacking";
    private const string MOVEMENT_PARAM_NAME = "isWalking";
    private const string DEAD_PARAM_NAME = "isDead";
    private const string HIT_PARAM_NAME = "isHit";
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    [Header("Audio")]
    [Tooltip("The AudioSource component on the Soldier.")]
    [SerializeField] private AudioSource enemyAudioSource; 
    
    public AudioClip[] enemyStartClips;
    public AudioClip[] enemyHitClips;
    public AudioClip[] enemyDeathClips;

    private EnemySpawnPoint assignedSpawnPoint;

    public void SetSpawnPoint(EnemySpawnPoint point)
    {
        assignedSpawnPoint = point;
    }

    void Start()
    {
        currentHealth = maxHealth;
        // healthDropCoroutine = StartCoroutine(HealthDropRoutine());

        animator = GetComponent<Animator>();

        if (playerMovement == null)
        {
            playerMovement = FindFirstObjectByType<PlayerMovementScript>();
        }

        if (playerShooting == null)
        {
            playerShooting = FindFirstObjectByType<PlayerShootingScript>();
        }

        if (enemyAudioSource != null)
        {
            AudioHelper.PlayRandomClip(enemyAudioSource, enemyStartClips);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public new void Interact()
    {
        Debug.Log("Right Twist");

        RaycastHit hit = CameraInteract.GetLatestHit();

        // Debug.Log("gameObject" + hit)
        
        if (hit.collider != null && hit.collider.gameObject == this.gameObject)
        {
            Vector3 gazePosition = hit.point;
            Debug.Log($"User is looking at ground position: X={gazePosition.x:F2}, Y={gazePosition.y:F2}, Z={gazePosition.z:F2}");

            // Move soldier to this position
            if (playerMovement)
            {
                playerShooting.StartShooting(gazePosition);
            }
        }
    }

    private IEnumerator HealthDropRoutine()
    {
        while (!isDead)
        {
            yield return new WaitForSeconds(healthDropInterval);
            
            if (!isDead)
            {
                TakeDamage(1);
            }
        }
    }

    public void TakeDamage(int damageAmount)
    {
        if (isDead) return;
        
        currentHealth -= damageAmount;
        currentHealth = Mathf.Max(0, currentHealth);
        
        // Debug.Log($"Soldier took {damageAmount} damage. Health: {currentHealth}/{maxHealth}");
        
        healthbar.UpdateHealthBar(maxHealth, currentHealth);

        if (currentHealth <= 0)
        {
            Die();
        } else
        {
            if (enemyAudioSource != null)
            {
                AudioHelper.PlayRandomClip(enemyAudioSource, enemyHitClips);
            }
        }
    }

    private void Die()
    {
        if (isDead) return; // Prevent multiple death calls
        
        isDead = true;

        // EnemyMovementScript movement = GetComponent<EnemyMovementScript>();
        // Debug.Log("Movement");
        // Debug.Log(movement);
        // if (movement != null)
        // {
        //     movement.enabled = false;
        //     Debug.Log("EnemyMovementScript disabled on death.");
        // }

        if (enemyDeathClips.Length > 0)
        {
            AudioClip deathClip = enemyDeathClips[Random.Range(0, enemyDeathClips.Length)];
            // Plays the sound at the location, independent of the dying object
            AudioSource.PlayClipAtPoint(deathClip, transform.position, 1f);
        }

        // Stop all coroutines immediately
        // if (healthDropCoroutine != null)
        // {
        //     StopCoroutine(healthDropCoroutine);
        // }
        
        // Force immediate state change
        // MaintainDeathState();
        
        // Optional: Disable collider or other components
        // GetComponent<Collider>().enabled = false;
        
        if (animator != null)
        {

            Debug.Log("Death Animation");
            animator.SetBool(MOVEMENT_PARAM_NAME, false);
            animator.SetBool(DEAD_PARAM_NAME, true);
            animator.SetBool(ATTACK_PARAM_NAME, false);
            animator.SetBool(HIT_PARAM_NAME, false);
        }
        
        if (assignedSpawnPoint != null && EnemySpawnerManager.Instance != null)
        {
            EnemySpawnerManager.Instance.MonsterDied(assignedSpawnPoint);
        }

        // Stop any existing coroutines (e.g., movement/attack loops)
        StopAllCoroutines(); 

        // Optional: Disable the collider immediately so the player/bullets don't interact with the corpse
        Collider col = GetComponent<Collider>();
        if (col != null) col.enabled = false;
        
        // Optional: Disable Rigidbody if present to ensure the body doesn't slide
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null) rb.isKinematic = true;

        Debug.Log("Enemy has died!");

        // Optional: Start coroutine to disable script after death animation
        // StartCoroutine(DisableAfterDeath());
        StartCoroutine(CleanupAfterDeath(3.5f));
    }

    private IEnumerator CleanupAfterDeath(float waitTime)
    {
        // Wait for the specified time (long enough for the animation and sound)
        yield return new WaitForSeconds(waitTime);
        
        // Log the final cleanup action
        Debug.Log($"Destroying dead enemy: {gameObject.name}");

        // The CRITICAL line: Delete the GameObject from the scene
        Destroy(gameObject);
    }
}
