using System.Collections;
using UnityEngine;

public class PlayerMovementScript : MonoBehaviour
{
    // --- Configuration Fields ---

    [Header("Movement Settings")]
    [Tooltip("The speed at which the player moves.")]
    public float speed = 5f;

    [Tooltip("The distance at which the player stops moving towards the target.")]
    public float stopDistance = 0.1f;

    [Tooltip("The speed at which the player rotates to face the target.")]
    public float rotationSpeed = 10f; // Added for smooth rotation

    private Vector3 targetPosition;
    private bool isMoving = false;

    private Animator animator;
    private const string MOVEMENT_PARAM_NAME = "isRunning";
    private const string FIRING_PARAM_NAME = "isFiring";
    private const string DEAD_PARAM_NAME = "isDead";
    private const string HIT_PARAM_NAME = "isHit";

    [Header("Audio")]
    [Tooltip("The AudioSource component on the Soldier.")]
    [SerializeField] private AudioSource playerAudioSource; 
    
    public AudioClip[] soldierMovementClips;

    [SerializeField] float hitAnimationDuration = 0.5f;

    void Start()
    {
        // Initialize targetPosition to the player's starting position so it doesn't move immediately.
        targetPosition = transform.position;

        animator = GetComponent<Animator>();

        if (animator != null)
        {
            animator.SetBool(MOVEMENT_PARAM_NAME, false); 
            animator.SetBool(FIRING_PARAM_NAME, false);
            animator.SetBool(DEAD_PARAM_NAME, false);
            animator.SetBool(HIT_PARAM_NAME, false);
        }
    }

    void Update()
    {
        // Only run movement logic if the player is flagged to be moving.
        if (isMoving)
        {
            HandleMovement();
        }
    }

    public void MoveToTarget(Vector3 destination)
    {
        if (playerAudioSource != null)
        {
            AudioHelper.PlayRandomClip(playerAudioSource, soldierMovementClips);
        }

        targetPosition = destination;
        isMoving = true;
    }

    public void RotateTowardsTarget(Vector3 destination)
    {
        targetPosition = destination;

        Vector3 direction = targetPosition - transform.position;
        direction.y = 0;
        direction.Normalize();

        // 2. Rotation: Smoothly turn the player to face the direction of movement.
        if (direction != Vector3.zero)
        {
            RotateTowardsDirection(direction);
        }
    }

    private void HandleMovement()
    {
        // Calculate the flat distance to the target position
        float distanceToTarget = Vector3.Distance(transform.position, targetPosition);

        // Check if the player is close enough to stop
        if (distanceToTarget > stopDistance)
        {
            // animator.SetBool(MOVEMENT_PARAM_NAME, true);
            StartMovementAnimation();
            // 1. Calculate direction and rotation
            
            // Get the direction vector to the target, ignoring the Y-axis to prevent tilting.
            Vector3 direction = targetPosition - transform.position;
            direction.y = 0;
            direction.Normalize();

            // 2. Rotation: Smoothly turn the player to face the direction of movement.
            if (direction != Vector3.zero)
            {
                RotateTowardsDirection(direction);
            }

            // 3. Movement: Move the player towards the target position.
            transform.position = Vector3.MoveTowards(
                transform.position,     
                targetPosition,         
                Time.deltaTime * speed  // Time.deltaTime ensures frame-rate independent movement
            );
        }
        else
        {
            if (isMoving)
            {
                Debug.Log("Stopping movement animation");
                StopMovementAnimation();
            }

            // Player has reached the destination, stop the movement loop.
            isMoving = false;
            // animator.SetBool(MOVEMENT_PARAM_NAME, false);
        }
    }

    public void RotateTowardsDirection(Vector3 direction)
    {
        // Calculate the target rotation based on the direction vector.
        Quaternion targetRotation = Quaternion.LookRotation(direction);

        // Smoothly interpolate from the current rotation to the target rotation.
        transform.rotation = Quaternion.Slerp(
            transform.rotation, 
            targetRotation, 
            Time.deltaTime * rotationSpeed
        );
    }

    // animation functions
    private void StartMovementAnimation()
    {
        Debug.Log("Start Movement");
        if (animator != null)
        {
            animator.SetBool(MOVEMENT_PARAM_NAME, true); 
            animator.SetBool(FIRING_PARAM_NAME, false);
            animator.SetBool(DEAD_PARAM_NAME, false);
            animator.SetBool(HIT_PARAM_NAME, false);
        }

        Debug.Log("Start Movement Ended");
    }

    private void StopMovementAnimation()
    {
        if (animator != null)
        {
            animator.SetBool(MOVEMENT_PARAM_NAME, false); 
            // animator.SetBool(FIRING_PARAM_NAME, false);
            // animator.SetBool(DEAD_PARAM_NAME, false);
            // animator.SetBool(HIT_PARAM_NAME, false);
        }
    }

    private void StartAttackAnimation()
    {
        if (animator != null)
        {
            animator.SetBool(MOVEMENT_PARAM_NAME, false); 
            animator.SetBool(FIRING_PARAM_NAME, true);
            animator.SetBool(DEAD_PARAM_NAME, false);
            animator.SetBool(HIT_PARAM_NAME, false);
        }
    }

    // public void StartHitAnimation()
    // {
    //     if (animator != null)
    //     {
    //         // Stop any existing hit coroutine to prevent visual conflicts
    //         // StopCoroutine("HitDurationCoroutine");
            
    //         // Start the animation immediately
    //         animator.SetBool(HIT_PARAM_NAME, true);
            
    //         // Start the coroutine to turn it off after a delay
    //         StartCoroutine(HitDurationCoroutine());
    //     }
    // }

    // private IEnumerator HitDurationCoroutine()
    // {
    //     // Wait for the specified duration (e.g., 0.5 seconds)
    //     yield return new WaitForSeconds(hitAnimationDuration);
        
    //     // After the wait, call the End function
    //     EndHitAnimation();
    // }

    // public void EndHitAnimation()
    // {
    //     if (animator != null)
    //     {
    //         animator.SetBool(HIT_PARAM_NAME, false);
    //         animator.SetBool(FIRING_PARAM_NAME, false);
    //         animator.SetBool(MOVEMENT_PARAM_NAME, false);
    //     }
    // }

    // private void StartDeathAnimation()
    // {
    //     if (animator != null)
    //     {
    //         animator.SetBool(DEAD_PARAM_NAME, true);
    //         animator.SetBool(HIT_PARAM_NAME, true);
    //     }
    // }
}