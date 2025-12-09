using System.Collections;
using UnityEngine;

public class PlayerShootingScript : MonoBehaviour
{
    [SerializeField] private PlayerMovementScript playerMovement;
    private Vector3 targetPosition;
    private Vector3 shootDirection;
    private Animator animator;
    private const string FIRING_PARAM_NAME = "isFiring";
    private const string MOVEMENT_PARAM_NAME = "isRunning";

    [SerializeField] private Gun gun;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gun = GetComponentInChildren<Gun>();

        if (gun == null)
        {
            Debug.LogError("GunScript not found on soldier!");
        }

        if (playerMovement == null)
        {
            playerMovement = FindFirstObjectByType<PlayerMovementScript>();
        }

        animator = GetComponent<Animator>();
        targetPosition = transform.position;
        shootDirection = transform.forward;

        if (animator != null)
        {
            animator.SetBool(FIRING_PARAM_NAME, false);
        }
    }

    // Update is called once per frame
    void Update()
    {
        playerMovement.RotateTowardsDirection(shootDirection);
    }

    public void StartShooting(Vector3 targetPoint)
    {
        playerMovement.RotateTowardsTarget(targetPoint);

        Vector3 shootTarget = targetPoint;
        shootTarget.y = transform.position.y;
        shootDirection = (shootTarget - transform.position).normalized;
        
        targetPosition = targetPoint;
        
        // Play shooting animation
        if (animator != null)
        {
            animator.SetBool(MOVEMENT_PARAM_NAME, false);
            animator.SetBool(FIRING_PARAM_NAME, true);
        }
        
        // Actually shoot the gun
        StartCoroutine(DelayedShoot(shootDirection));
    }

    private IEnumerator DelayedShoot(Vector3 direction)
    {
        // Wait for the aiming/animation to start
        yield return new WaitForSeconds(0.3f); // Adjust this delay as needed
        
        // Actually shoot the gun after delay
        // if (gun != null && !isDead)
        // {
        //     gun.Shoot(-direction);
        // }
        if (gun != null)
        {
            gun.Shoot(-direction);
            StopShooting();
        }
    }

    public void StopShooting()
    {
        // if (animator != null && !isDead)
        if (animator != null)
        {
            animator.SetBool(FIRING_PARAM_NAME, false);
        }
    }


}
