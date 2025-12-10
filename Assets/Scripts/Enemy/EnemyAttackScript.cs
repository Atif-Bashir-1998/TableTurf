using UnityEngine;
using System.Collections;

public class EnemyAttackScript : MonoBehaviour
{
    // --- External References ---
    [Header("References")]
    // [SerializeField] private PlayerMovementScript playerMovement;
    // [SerializeField] private PlayerHealthScript playerHealth;
    private PlayerMovementScript playerMovement;
    private PlayerHealthScript playerHealth;

    [SerializeField] private Animator animator;

    // --- Configuration ---
    [Header("Attack Settings")]
    public float attackCooldownTime = 2.0f;
    public float attackRange = 0.6f;

    // --- Internal State ---
    private bool isAttacking = false;
    private bool isCoolingDown = false;
    
    // Animation Parameter Names
    private const string ATTACK_PARAM_NAME = "isAttacking";
    private const string MOVEMENT_PARAM_NAME = "isWalking";
    private const string DEAD_PARAM_NAME = "isDead";


    void Start()
    {
        if (animator == null) animator = GetComponent<Animator>();
        if (playerMovement == null) playerMovement = FindFirstObjectByType<PlayerMovementScript>();

        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        
        if (playerObject != null)
        {
            // Find the components on the dynamically found Player GameObject
            playerMovement = playerObject.GetComponent<PlayerMovementScript>();
            playerHealth = playerObject.GetComponent<PlayerHealthScript>();

            if (playerHealth == null)
            {
                Debug.LogError("EnemyAttackScript: Could not find PlayerHealthScript on Player object.");
            }
            // Note: PlayerMovementScript reference might be optional depending on your logic
        }
        else
        {
            // The enemy cannot attack the player if the player doesn't exist.
            Debug.LogError("EnemyAttackScript: Player object (with tag 'Player') not found!");
        }
    }

    public void TryAttack(Transform target)
    {
        // Block if enemy is currently attacking the player or waiting for cooldown.
        if (IsBusy()) return;

        // Ensure the enemy is facing the target before attacking.
        Vector3 direction = target.position - transform.position;
        direction.y = 0;
        transform.rotation = Quaternion.LookRotation(direction);
        
        if (!IsBusy())
        {
            StartAttackAnimation();
        }
    }

    public void TriggerPlayerHit()
    {
        if (playerMovement != null)
        {
            // playerMovement.StartHitAnimation();
            playerHealth.StartHitAnimation();

            Debug.Log("Enemy hit registered on Player.");
        }
    }

    public void EndAttackAnimationEvent()
    {
        // 1. Signal the end of the visual attack animation.
        if (animator != null)
        {
            animator.SetBool(ATTACK_PARAM_NAME, false);
            animator.SetBool(ATTACK_PARAM_NAME, false);
        }

        isAttacking = false;

        StartCoroutine(AttackCooldownRoutine());
    }
    
    private void StartAttackAnimation()
    {
        // Set attack state
        isAttacking = true; 
        isCoolingDown = true; // Mark as busy immediately to block TryAttack
        
        // Start animation
        if (animator != null)
        {
            animator.SetBool(MOVEMENT_PARAM_NAME, false); 
            animator.SetBool(ATTACK_PARAM_NAME, true);
        }
    }

    private IEnumerator AttackCooldownRoutine()
    {
        // Wait for the specified duration (2.0 seconds from the Inspector)
        yield return new WaitForSeconds(attackCooldownTime);

        // This is the only place where the enemy stops being cooled down.
        isCoolingDown = false; 
    }

    // Accessors for Movement Script to check state
    public bool IsBusy()
    {
        return isAttacking || isCoolingDown;
    }
}