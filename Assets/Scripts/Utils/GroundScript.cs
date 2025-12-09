using UnityEngine;

public class GroundScript : Interactive
{
    [SerializeField] private PlayerMovementScript playerMovement;
    [SerializeField] private PlayerShootingScript playerShooting;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private int enemyLayerID;

    void Start()
    {
        if (playerMovement == null)
        {
            playerMovement = FindFirstObjectByType<PlayerMovementScript>();
        }

        enemyLayerID = LayerMask.NameToLayer("Enemy");
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public new void Interact()
    {
        RaycastHit hit = CameraInteract.GetLatestHit();
        
        if (hit.collider != null && hit.collider.gameObject == this.gameObject)
        {
            Vector3 gazePosition = hit.point;
            Debug.Log($"User is looking at ground position: X={gazePosition.x:F2}, Y={gazePosition.y:F2}, Z={gazePosition.z:F2}");

            // Move soldier to this position
            if (playerMovement)
            {
                MoveSoldierToPosition(gazePosition);
            }
        }
    }

    public new void LeftTwist()
    {
        Debug.Log("Left Twist");

        RaycastHit hit = CameraInteract.GetLatestHit();
        
        if (hit.collider != null && hit.collider.gameObject == this.gameObject)
        {
            Vector3 gazePosition = hit.point;
            Debug.Log($"User is looking at ground position: X={gazePosition.x:F2}, Y={gazePosition.y:F2}, Z={gazePosition.z:F2}");

            // Move soldier to this position
            if (playerMovement)
            {
                MoveSoldierToPosition(gazePosition);
            }
        }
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
                StartShooting(gazePosition);
            }
        }
    }

    private void MoveSoldierToPosition(Vector3 position)
    {
        // You'll need to add a public method to your MoveToMouseClick script
        playerMovement.MoveToTarget(position);
    }

    private void StartShooting(Vector3 position)
    {
        // You'll need to add a public method to your MoveToMouseClick script
        playerShooting.StartShooting(position);
    }
}
