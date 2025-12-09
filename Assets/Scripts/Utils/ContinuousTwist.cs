using UnityEngine;

// This component handles the continuous interaction logic for the Twist mode.
public class ContinuousTwist : MonoBehaviour
{
    // These constants match the thresholds used for triggering and resetting in CameraInteract
    private const float INTERACT_THRESHOLD_SCALED = 45f; 
    private const float RESET_RANGE_SCALED = 30f; 

    void Update()
    {
        // Access static fields from the CameraInteract class
        // Interactive selectedObject = CameraInteract.selected;
        // // InteractMode currentMode = CameraInteract.lastMode;
        // float twistMultiplier = CameraInteract.twistMultiplier;

        // // Only run if an object is selected and the mode is Twist
        // if (selectedObject != null && currentMode == InteractMode.Twist)
        // {
        //     // 1. Get the current normalized Z rotation
        //     float currentZRotation = transform.rotation.eulerAngles.z;
        //     float currentNormalizedZ = currentZRotation > 180f ? currentZRotation - 360f : currentZRotation;

        //     // 2. Calculate the scaled angular difference using the static startAngle
        //     // This angdiff value is what the visual feedback in CameraInteract is also using.
        //     float angdiff = (currentNormalizedZ - CameraInteract.startAngle) * twistMultiplier;

        //     // --- Continuous Fire Logic ---

        //     // Check if the twist exceeds the threshold AND the system is ready for a new interaction (rollReset is true)
        //     if ((angdiff <= -INTERACT_THRESHOLD_SCALED || angdiff >= INTERACT_THRESHOLD_SCALED) && CameraInteract.rollReset)
        //     {
        //         // 1. FIRE INTERACT: Send the message
        //         selectedObject.SendMessage("Interact");

        //         // 2. RESET TRACKING: Set rollReset to false to prevent immediate re-fire
        //         CameraInteract.rollReset = false;

        //         // 3. RESET START ANGLE: Reset the starting point for the *next* twist cycle.
        //         // This ensures we start measuring the next 45 degrees from the current angle.
        //         CameraInteract.startAngle = currentNormalizedZ; 
        //     }

        //     // Check for reset zone (user twists back into the safe range)
        //     if (angdiff > -RESET_RANGE_SCALED && angdiff < RESET_RANGE_SCALED)
        //     {
        //         // Allow the next interaction to happen
        //         CameraInteract.rollReset = true;
        //     }
        // }
        // else
        // {
        //     // Optional: When the object is unselected, reset the rollReset flag just in case
        //     CameraInteract.rollReset = true;
        //     // The CameraInteract script handles resetting selected and startAngle upon new selection.
        // }
    }
}