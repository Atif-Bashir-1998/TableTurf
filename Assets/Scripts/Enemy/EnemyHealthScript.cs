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

    // private Coroutine healthDropCoroutine;

    [SerializeField] private Animator animator;
    private const string ATTACK_PARAM_NAME = "isAttacking";
    private const string MOVEMENT_PARAM_NAME = "isWalking";
    private const string DEAD_PARAM_NAME = "isDead";
    private const string HIT_PARAM_NAME = "isHit";
    // Start is called once before the first execution of Update after the MonoBehaviour is created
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
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public new void RightTwist()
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

    // public new void RightTwist()
    // {
    //     Debug.Log("Right Twist");

    //     TakeDamage(1);
    // }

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
        }
    }

    private void Die()
    {
        if (isDead) return; // Prevent multiple death calls
        
        isDead = true;

        // Stop all coroutines immediately
        // if (healthDropCoroutine != null)
        // {
        //     StopCoroutine(healthDropCoroutine);
        // }
        
        // Force immediate state change
        // MaintainDeathState();
        
        // Optional: Disable collider or other components
        // GetComponent<Collider>().enabled = false;
        
        Debug.Log("Enemy has died!");

        if (animator != null)
        {

            Debug.Log("Death Animation");
            // if(!hasPlayedDeathSound)
            // {
            //     SoundFXManager.instance.PlayRandomSoundFXClip(deathSoundClips, transform);
            //     hasPlayedDeathSound = true;
            // }
            animator.SetBool(MOVEMENT_PARAM_NAME, false);
            animator.SetBool(DEAD_PARAM_NAME, true);
            animator.SetBool(ATTACK_PARAM_NAME, false);
            animator.SetBool(HIT_PARAM_NAME, false);

            DisableAfterDeath();
        }
        
        // Optional: Start coroutine to disable script after death animation
        // StartCoroutine(DisableAfterDeath());
    }

    private IEnumerator DisableAfterDeath()
    {
        // Wait for death animation to start playing
        yield return new WaitForSeconds(0.5f);
        
        // Completely disable this script to prevent any further updates
        this.enabled = false;
    }
}
