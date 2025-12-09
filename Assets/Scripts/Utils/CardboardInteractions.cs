using UnityEngine;

public class CardboardInteractions : MonoBehaviour
{

    [SerializeField] Transform mainCamera;

    private float targetZRotation = 0f;

    [SerializeField] float rotationSpeed = 90f;
    private const float MAX_ROTATION = 30f;
    private const float MIN_ROTATION = -30f;
    private const float RESET_ROTATION = 0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (mainCamera == null)
        {
            GameObject cameraObject = GameObject.FindWithTag("MainCamera");
            if (cameraObject != null)
            {
                mainCamera = cameraObject.transform;
            }
            else
            {
                // Fallback: Use Camera.main if the tag isn't set up correctly
                if (Camera.main != null)
                {
                    mainCamera = Camera.main.transform;
                }
                else
                {
                    Debug.LogError("CardboardInteractions: Main Camera not found! Make sure a camera is tagged 'MainCamera' or assigned in the Inspector.");
                    enabled = false; // Disable the script if no camera is found
                    return;
                }
            }
        }
    }

    // Update is called once per frame
    void Update()
    {

        // Check for 'Q' key press (Positive Rotation)
        if (Input.GetKey(KeyCode.Q))
        {
            // Set the target rotation to +30 degrees
            targetZRotation = MAX_ROTATION;
        }
        // Check for 'E' key press (Negative Rotation)
        else if (Input.GetKey(KeyCode.E))
        {
            // Set the target rotation to -30 degrees
            targetZRotation = MIN_ROTATION;
        }
        // Check if neither 'Q' nor 'E' are pressed (Return to center)
        else
        {
            // Set the target rotation back to 0 degrees
            targetZRotation = RESET_ROTATION;
        }

        // --- Smooth Rotation Transition ---

        // Use a gradual approach for rotation:
        
        // 1. Get the current Z rotation from the Euler angles (ignoring X and Y)
        float currentZRotation = mainCamera.localEulerAngles.z;

        // Note: localEulerAngles.z returns a value from 0 to 360. 
        // We convert 330 (which is -30) to -30 for correct Mathf.MoveTowards functionality.
        if (currentZRotation > 180f)
        {
            currentZRotation -= 360f;
        }

        // 2. Smoothly move the current Z rotation towards the target Z rotation.
        // The speed is calculated by rotationSpeed * Time.deltaTime.
        // Time.deltaTime is the time in seconds since the last frame. 
        // This makes the transition smooth and frame-rate independent, 
        // achieving the "gradual" effect (not a fixed 1ms, but a smooth rate).
        float newZRotation = Mathf.MoveTowards(
            currentZRotation, 
            targetZRotation, 
            rotationSpeed * Time.deltaTime
        );

        // 3. Apply the new rotation to the camera's transform using Quaternion.Euler
        mainCamera.localRotation = Quaternion.Euler(
            mainCamera.localEulerAngles.x, 
            mainCamera.localEulerAngles.y, 
            newZRotation
        );
    }
}
