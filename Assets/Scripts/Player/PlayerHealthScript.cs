using System.Collections;
using UnityEngine;

public class PlayerHealthScript : MonoBehaviour
{
    [SerializeField] int maxHealth = 10;
    [SerializeField] int currentHealth;
    [SerializeField] float healthDropInterval = 1.0f;

    private bool isInEnemyAttackZone = false;
    private bool isDead = false;

    [Header("Collision Settings")]
    // [SerializeField] private LayerMask enemyLayer;

    [SerializeField] private HealthbarScript healthbar;

    private Coroutine healthDropCoroutine;

    private Animator animator;
    private const string MOVEMENT_PARAM_NAME = "isRunning";
    private const string FIRING_PARAM_NAME = "isFiring";
    private const string DEAD_PARAM_NAME = "isDead";
    private const string HIT_PARAM_NAME = "isHit";

    [SerializeField] float hitAnimationDuration = 0.5f;

    [Header("Audio")]
    [Tooltip("The AudioSource component on the Soldier.")]
    [SerializeField] private AudioSource playerAudioSource; 
    
    public AudioClip[] soldierStartClips;
    public AudioClip[] soldierHitClips;
    public AudioClip[] soldierDeathClips;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentHealth = maxHealth;
        // healthDropCoroutine = StartCoroutine(HealthDropRoutine());

        animator = GetComponent<Animator>();

        if (playerAudioSource != null)
        {
            AudioHelper.PlayRandomClip(playerAudioSource, soldierStartClips);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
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

        if (playerAudioSource != null)
        {
            AudioHelper.PlayRandomClip(playerAudioSource, soldierHitClips);
        }
        
        currentHealth -= damageAmount;
        currentHealth = Mathf.Max(0, currentHealth);
        
        // Debug.Log($"Soldier took {damageAmount} damage. Health: {currentHealth}/{maxHealth}");
        
        healthbar.UpdateHealthBar(maxHealth, currentHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        if (isDead) return; // Prevent multiple death calls

        if (soldierDeathClips.Length > 0)
        {
            AudioClip deathClip = soldierDeathClips[Random.Range(0, soldierDeathClips.Length)];
            // Plays the sound at the location, independent of the dying object
            AudioSource.PlayClipAtPoint(deathClip, transform.position, 1f);
        }
        
        isDead = true;

        // Stop all coroutines immediately
        if (healthDropCoroutine != null)
        {
            StopCoroutine(healthDropCoroutine);
        }
        
        // Force immediate state change
        // MaintainDeathState();
        
        // Optional: Disable collider or other components
        // GetComponent<Collider>().enabled = false;
        
        Debug.Log("Soldier has died!");

        if (animator != null)
        {
            // if(!hasPlayedDeathSound)
            // {
            //     SoundFXManager.instance.PlayRandomSoundFXClip(deathSoundClips, transform);
            //     hasPlayedDeathSound = true;
            // }
            animator.SetBool(MOVEMENT_PARAM_NAME, false);
            animator.SetBool(FIRING_PARAM_NAME, false);
            animator.SetBool(DEAD_PARAM_NAME, true);
            animator.SetBool(HIT_PARAM_NAME, false);
        }
        
        // Optional: Start coroutine to disable script after death animation
        StartCoroutine(DisableAfterDeath());
    }

    private IEnumerator DisableAfterDeath()
    {
        // Wait for death animation to start playing
        yield return new WaitForSeconds(0.5f);
        
        // Completely disable this script to prevent any further updates
        this.enabled = false;
    }

    public void StartHitAnimation()
    {
        if (!isInEnemyAttackZone)
        {
            Debug.Log("Enemy tried to hit, but Player was out of range (MISSED).");
            return; 
        }

        TakeDamage(1);
        if (animator != null)
        {
            // Stop any existing hit coroutine to prevent visual conflicts
            // StopCoroutine("HitDurationCoroutine");
            
            // Start the animation immediately
            animator.SetBool(HIT_PARAM_NAME, true);
            
            // Start the coroutine to turn it off after a delay
            StartCoroutine(HitDurationCoroutine());
        }
    }

    private IEnumerator HitDurationCoroutine()
    {
        // Wait for the specified duration (e.g., 0.5 seconds)
        yield return new WaitForSeconds(hitAnimationDuration);
        
        // After the wait, call the End function
        EndHitAnimation();
    }

    public void EndHitAnimation()
    {
        if (animator != null)
        {
            animator.SetBool(HIT_PARAM_NAME, false);
            animator.SetBool(FIRING_PARAM_NAME, false);
            animator.SetBool(MOVEMENT_PARAM_NAME, false);
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        Debug.Log("OnCollisionEnter");
        // Check if the entering object is on the "Enemy" layer
        if (collision.gameObject.layer == LayerMask.NameToLayer("Enemy"))
        {
            isInEnemyAttackZone = true;
            Debug.Log("Player entered Enemy attack zone.");
        }
    }

    void OnCollisionExit(Collision collision)
    {
        // Check if the exiting object is on the "Enemy" layer
        if (collision.gameObject.layer == LayerMask.NameToLayer("Enemy"))
        {
            isInEnemyAttackZone = false;
            Debug.Log("Player left Enemy attack zone.");
        }
    }
}
