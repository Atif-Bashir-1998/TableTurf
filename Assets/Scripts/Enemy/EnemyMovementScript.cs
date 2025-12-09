using UnityEngine;

public class EnemyMovementScript : MonoBehaviour
{
    // --- Configuration Fields ---

    [Header("Targeting and Movement")]
    [Tooltip("The Transform component of the player object the enemy should follow.")]
    public Transform playerTarget;
    
    // NEW: Reference to the Attack script
    [SerializeField] private EnemyAttackScript enemyAttack; 

    [Tooltip("The speed at which the enemy moves.")]
    public float speed = 0.7f;

    [Tooltip("The distance at which the enemy stops chasing the player.")]
    public float stopDistance = 0.6f;

    [Tooltip("The speed at which the enemy rotates to face the target.")]
    public float rotationSpeed = 3f;

    // --- References and Animation Parameters ---
    private Animator animator;
    private const string MOVEMENT_PARAM_NAME = "isWalking";
    private const string ATTACK_PARAM_NAME = "isAttacking"; // Kept for movement animation setup
    private const string DEAD_PARAM_NAME = "isDead";
    private const string HIT_PARAM_NAME = "isHit";
    
    // All Attack Management fields (isAttacking, isCoolingDown, cooldownTime) have been moved to EnemyAttackScript.

    void Start()
    {
        // Initialize references
        if (playerTarget == null)
        {
            GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
            if (playerObject != null)
                playerTarget = playerObject.transform;
            else
            {
                Debug.LogError("EnemyMovementScript: Player object not found!");
                enabled = false;
                return;
            }
        }
        
        // Find the attack script on the same GameObject
        if (enemyAttack == null)
        {
            enemyAttack = GetComponent<EnemyAttackScript>();
            if (enemyAttack == null)
            {
                Debug.LogError("EnemyMovementScript requires an EnemyAttackScript component on the same GameObject!");
                enabled = false;
            }
        }

        animator = GetComponent<Animator>();
        if (animator != null)
        {
            animator.SetBool(MOVEMENT_PARAM_NAME, true); 
            animator.SetBool(ATTACK_PARAM_NAME, false);
            animator.SetBool(DEAD_PARAM_NAME, false);
            animator.SetBool(HIT_PARAM_NAME, false);
        }
    }

    void Update()
    {
        if (playerTarget != null)
        {
            HandleTracking();
        }
    }
    
    // TriggerPlayerHit has been moved to EnemyAttackScript.

    // --- Movement Logic ---

    private void HandleTracking()
    {
        Vector3 playerPosition = playerTarget.position;
        float distanceToPlayer = Vector3.Distance(transform.position, playerPosition);
        
        // 1. Rotation towards the player (always active when tracking)
        Vector3 direction = playerPosition - transform.position;
        direction.y = 0;
        direction.Normalize();
        if (direction != Vector3.zero)
        {
            RotateTowardsDirection(direction);
        }

        // 2. Decision: Attack or Move?
        if (distanceToPlayer <= stopDistance)
        {
            // Within attack range. Delegate the decision to the Attack Script.
            // The Attack Script checks if it's busy (attacking or cooling down) and fires if ready.
            if (enemyAttack != null)
            {
                enemyAttack.TryAttack(playerTarget);
            }
            // Stop movement animation while in attack range, even if cooling down.
            StopMovementAnimation(); 
        }
        else // Outside attack range, MUST move
        {
            // Check if the Attack script is currently busy (cooldown/attacking). 
            // If the enemy is busy, it should stay put and finish the action.
            if (enemyAttack != null && enemyAttack.IsBusy())
            {
                StopMovementAnimation(); // Remain idle while busy
                return; 
            }
            
            // Move towards player
            StartMovementAnimation();
            transform.position = Vector3.MoveTowards(
                transform.position,     
                playerPosition,         
                Time.deltaTime * speed  
            );
        }
    }

    private void RotateTowardsDirection(Vector3 direction)
    {
        Quaternion targetRotation = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(
            transform.rotation, 
            targetRotation, 
            Time.deltaTime * rotationSpeed
        );
    }

    private void StartMovementAnimation()
    {
        if (animator != null)
        {
            animator.SetBool(MOVEMENT_PARAM_NAME, true); 
            animator.SetBool(ATTACK_PARAM_NAME, false);
        }
    }
    
    private void StopMovementAnimation()
    {
        if (animator != null)
        {
            animator.SetBool(MOVEMENT_PARAM_NAME, false); 
            // Do NOT set ATTACK_PARAM_NAME to false here; the Attack Script controls that.
        }
    }
    
    // All other animation helper methods (StartAttackAnimation, StartHitAnimation, StartDeathAnimation)
    // have been removed or moved to EnemyAttackScript.
}