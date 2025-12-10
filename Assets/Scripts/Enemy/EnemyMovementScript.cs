using UnityEngine;

public class EnemyMovementScript : MonoBehaviour
{
    // --- Configuration Fields ---

    [Header("Targeting and Movement")]
    [Tooltip("The Transform component of the player object the enemy should follow.")]
    // public Transform playerTarget;
    private Transform playerTarget;

    // The CookieManager will ideally populate this.
    public Transform[] cookieTargets = new Transform[0]; 

    // NEW: The currently chosen target (Player or Cookie)
    private Transform activeTarget;
    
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
    
    // NEW: LayerMask for checking cookie targets
    [SerializeField] private LayerMask cookieLayer; 
    
    // Time variable to control target refresh rate
    private float targetCheckTimer = 0f;
    [SerializeField] private float targetCheckInterval = 0.5f;

    void Start()
    {
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject != null)
        {
            playerTarget = playerObject.transform;
        }
        else
        {
            Debug.LogError("EnemyMovementScript: Player object (with tag Player) not found)");
        }
        // Initialize references
        // if (playerTarget == null)
        // {
        //     GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        //     if (playerObject != null)
        //         playerTarget = playerObject.transform;
        //     else
        //     {
        //         Debug.LogError("EnemyMovementScript: Player object not found!");
        //         enabled = false;
        //         return;
        //     }
        // }
        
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

        CookieManager cookieManager = FindFirstObjectByType<CookieManager>();
        if (cookieManager != null)
        {
            // Get the initial list of cookie targets
            cookieTargets = cookieManager.GetAllActiveCookieTransforms();
        }
    }

    void Update()
    {
        // if (playerTarget != null)
        // {
        //     HandleTracking();
        // }

        targetCheckTimer += Time.deltaTime;
        if (targetCheckTimer >= targetCheckInterval)
        {
            UpdateActiveTarget();
            targetCheckTimer = 0f;
        }

        // 2. --- Movement and Attack Execution ---
        if (activeTarget != null)
        {
            HandleTracking(activeTarget);
        }
        else if (playerTarget != null)
        {
            // If activeTarget is null (e.g., all cookies gone), fallback to player.
            HandleTracking(playerTarget);
        }
        else
        {
            StopMovementAnimation();
        }
    }
    
    // TriggerPlayerHit has been moved to EnemyAttackScript.

    // --- Movement Logic ---

    // private void HandleTracking()
    // {
    //     Vector3 playerPosition = playerTarget.position;
    //     float distanceToPlayer = Vector3.Distance(transform.position, playerPosition);
        
    //     // 1. Rotation towards the player (always active when tracking)
    //     Vector3 direction = playerPosition - transform.position;
    //     direction.y = 0;
    //     direction.Normalize();
    //     if (direction != Vector3.zero)
    //     {
    //         RotateTowardsDirection(direction);
    //     }

    //     // 2. Decision: Attack or Move?
    //     if (distanceToPlayer <= stopDistance)
    //     {
    //         // Within attack range. Delegate the decision to the Attack Script.
    //         // The Attack Script checks if it's busy (attacking or cooling down) and fires if ready.
    //         if (enemyAttack != null)
    //         {
    //             enemyAttack.TryAttack(playerTarget);
    //         }
    //         // Stop movement animation while in attack range, even if cooling down.
    //         StopMovementAnimation(); 
    //     }
    //     else // Outside attack range, MUST move
    //     {
    //         // Check if the Attack script is currently busy (cooldown/attacking). 
    //         // If the enemy is busy, it should stay put and finish the action.
    //         if (enemyAttack != null && enemyAttack.IsBusy())
    //         {
    //             StopMovementAnimation(); // Remain idle while busy
    //             return; 
    //         }
            
    //         // Move towards player
    //         StartMovementAnimation();
    //         transform.position = Vector3.MoveTowards(
    //             transform.position,     
    //             playerPosition,         
    //             Time.deltaTime * speed  
    //         );
    //     }
    // }

    private void HandleTracking(Transform target)
    {
        Vector3 targetPosition = target.position;
        float distanceToTarget = Vector3.Distance(transform.position, targetPosition);
        
        // 1. Rotation towards the target (always active when tracking)
        Vector3 direction = targetPosition - transform.position;
        direction.y = 0;
        direction.Normalize();
        if (direction != Vector3.zero)
        {
            RotateTowardsDirection(direction);
        }

        // 2. Decision: Attack or Move?
        if (distanceToTarget <= stopDistance)
        {
            // Within attack range. Delegate the decision to the Attack Script.
            if (enemyAttack != null)
            {
                // Attack always targets the currently active target (could be Player or Cookie)
                enemyAttack.TryAttack(target); 
            }
            StopMovementAnimation(); 
        }
        else // Outside attack range, MUST move
        {
            if (enemyAttack != null && enemyAttack.IsBusy())
            {
                StopMovementAnimation(); // Remain idle while busy
                return; 
            }
            
            // Move towards target
            StartMovementAnimation();
            transform.position = Vector3.MoveTowards(
                transform.position,     
                targetPosition,         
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
    
    private void UpdateActiveTarget()
    {
        Transform bestTarget = playerTarget; // Start with the player as the default/fallback target
        float closestDistanceSqr = float.MaxValue;

        // Step 1: Find the closest cookie
        // The cookieTargets array MUST be populated by the CookieManager at the start!
        foreach (Transform cookie in cookieTargets)
        {
            // Check if the cookie object still exists.
            if (cookie != null)
            {
                float sqrDistance = (cookie.position - transform.position).sqrMagnitude;
                
                if (sqrDistance < closestDistanceSqr)
                {
                    closestDistanceSqr = sqrDistance;
                    bestTarget = cookie;
                }
            }
        }

        // Step 2: Compare closest cookie distance with Player distance
        if (playerTarget != null)
        {
            float playerDistanceSqr = (playerTarget.position - transform.position).sqrMagnitude;
            
            // If a cookie was found AND the closest cookie is closer than the player,
            // OR if the player is the only target, set the best target.
            // Note: If no cookies exist, bestTarget remains playerTarget.
            
            // The enemy prefers the *closest* available target, which could be the player 
            // even if cookies exist, but typically cookies are closer (on the table).
            // Since we initialized bestTarget to playerTarget, we only need to check if 
            // the distance found for cookies is better than the current closestDistanceSqr (which might be player's distance).
            
            if (playerDistanceSqr < closestDistanceSqr)
            {
                // If the player is closer than the closest cookie (or if no cookies were found)
                closestDistanceSqr = playerDistanceSqr;
                bestTarget = playerTarget;
            }
        }
        
        // Final assignment of the new active target
        activeTarget = bestTarget;
        
        // Debug.Log($"Active Target is now: {activeTarget?.name ?? "None"}");
    }
}