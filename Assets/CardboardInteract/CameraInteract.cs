using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum InteractMode
{
    None = 0, // No interaction allowed
    Dwell,    // Interaction triggered by looking at the object for a set duration (gaze timer)
    Twist,     // Interaction triggered by rotating/twisting the camera's Z-axis (roll)
    DirectionalTwist
}

/// <summary>
/// Handles raycasting from the camera and managing interactions with objects
/// that have the 'Interactive' component, supporting Dwell and Twist modes.
/// </summary>
public class CameraInteract : MonoBehaviour
{
    // --- Configuration Fields (Set in Unity Inspector) ---
    [SerializeField] InteractMode defaultInteractionMode = InteractMode.Twist; // Default mode if an object doesn't specify one.
    [SerializeField] float defaultDwellTimer = 1.5f;                         // Default time required to trigger a Dwell interaction.
    [SerializeField] float defaultTwistMultiplier = 6f;                      // Sensitivity multiplier for the Twist interaction. Higher = more sensitive.
    [SerializeField] float maxInteractDistance = 30f;                        // Maximum distance for the raycast to detect an interactive object.
    [SerializeField] float playerHeight = 1.7f;                              // Player height for potential use in world space calculations.
    [SerializeField] LayerMask interactLayer = ~0;                           // Which layers the raycast should hit for interaction. (~0 means 'Everything').
    [SerializeField] GameObject dwellCircle;                                 // Visual element for the Dwell timer (e.g., a progress circle).
    [SerializeField] GameObject twistCrosshair;                              // Visual element for the Twist interaction (e.g., rotation indicator).
    [SerializeField] GameObject reticle;                                     // General reticle/crosshair visual.
    [SerializeField] Material otherCrosshair;                                // Material used for certain visual feedback (e.g., color changing).
    [SerializeField] Transform player;                                       // Reference to the root player transform, often the camera's parent.

    // --- Static Fields (Global State) ---
    static CameraInteract instance;                                          // Singleton instance for easy global access to helper methods.
    public static Interactive selected = null;                              // The currently targeted Interactive object (public for external access).
    static RaycastHit hit;                                                  // Stores the results of the last successful raycast.

    // --- Interaction State Variables ---
    // These track the current settings/state for the selected object.
    InteractMode lastMode = InteractMode.Twist;                              // The interaction mode currently in effect.
    public static float dwellTimer = 1.5f;                                  // The active Dwell timer value.
    public static float twistMultiplier = 6f;                               // The active Twist multiplier value.
    
    float timer = 0;                                                        // General timer, used for tracking Dwell time (Time.time at selection).
    float startAngle = 0;                                                   // The camera's Z-rotation (roll) angle when the current object was selected/interaction started.
    int twistVisual = 0;                                                    // State variable likely controlling which twist visual feedback is active.
    bool rollReset = true;                                                  // Flag indicating if the twist rotation has returned to the "safe" zone and is ready to fire again.

    // --- Public Static Helper Methods ---
    /// <returns>The RaycastHit information from the last successful raycast.</returns>
    public static RaycastHit GetLatestHit() { return hit; }
    
    /// <returns>The root transform of the player (parent of the camera).</returns>
    public static Transform GetPlayerTransform()
    {
        return instance.player ? instance.player : Camera.main.transform.parent;
    }
    
    /// <returns>The configured player height.</returns>
    public static float GetPlayerHeight() {  return instance.playerHeight; }

    // --- Unity Methods ---
    private void Start()
    {
        // Assign the singleton instance.
        instance = this;
    }

    void Update()
    {
        // --- 1. Raycasting and Object Selection ---

        // Cast a ray forward from the camera position. Check if it hits an object on the interactLayer
        // within maxInteractDistance AND if the hit object has an 'Interactive' component.
        if (Physics.Raycast(transform.position, transform.forward, out hit, maxInteractDistance, interactLayer) && hit.transform.GetComponent<Interactive>())
        {
            // If no object is currently selected OR the hit object is a DIFFERENT object:
            if (!selected || hit.transform.gameObject != selected.gameObject)
            {
                // Select the new object and load its custom settings.
                selected = hit.transform.GetComponent<Interactive>();
                lastMode = selected.interactModeOverride;
                dwellTimer = selected.dwellTimerOverride;
                twistMultiplier = selected.twistMultiplierOverride;
                
                // Use default settings if the object's overrides are invalid/None.
                if(lastMode == InteractMode.None)
                    lastMode = defaultInteractionMode;
                if(dwellTimer <= 0)
                    dwellTimer = defaultDwellTimer;
                if(twistMultiplier <= 0)
                    twistMultiplier = defaultTwistMultiplier;
                
                // Reset interaction timers/angles for the new object.
                timer = Time.time;
                // Capture the current camera Z-rotation (roll) as the starting point.
                // Normalizes angle from [0, 360] to [-180, 180] for easier arithmetic.
                startAngle = transform.rotation.eulerAngles.z > 180 ? transform.rotation.eulerAngles.z - 360 : transform.rotation.eulerAngles.z;
            }
        }
        // If the raycast hits nothing, but we currently have an object selected:
        else if (selected)
        {
            // Deselect the object.
            selected = null;
        }

        // --- 2. Visual Feedback Management ---
        
        // Show the plain reticle if an object is selected and the mode is Dwell.
        reticle.SetActive(selected && lastMode == InteractMode.Dwell);

        // --- 3. Dwell Mode Logic ---
        
        // Show the Dwell circle only if an object is selected, the mode is Dwell, AND the timer hasn't expired.
        dwellCircle.SetActive(selected && lastMode == InteractMode.Dwell && Time.time - timer < dwellTimer);
        if(selected && lastMode == InteractMode.Dwell)
        {
            // If the time elapsed (Time.time - timer) exceeds the required dwellTimer:
            if(Time.time-timer > dwellTimer && timer > 0)
            {
                // Trigger the 'Interact' method on the selected object.
                selected.SendMessage("Interact");
                
                // ************************************************
                // ********** NEW CODE FOR IMMEDIATE RESET **********
                // ************************************************
                
                // 1. Force the system to register the object as deselected internally.
                // This makes the subsequent 'else if (selected)' block run.
                Interactive justInteracted = selected; // Temporarily hold the reference
                selected = null; 

                // 2. Immediately re-select the object using the hit information, 
                // which triggers the logic to reset the timer (timer = Time.time).
                if (justInteracted != null)
                {
                    // Set the selected pointer back to the object we just interacted with
                    selected = justInteracted;
                    
                    // Reset interaction timers/angles for the now re-selected object.
                    timer = Time.time;
                    
                    // Capture the current camera Z-rotation (roll) as the starting point.
                    startAngle = transform.rotation.eulerAngles.z > 180 ? transform.rotation.eulerAngles.z - 360 : transform.rotation.eulerAngles.z;
                }

                // ************************************************
                // ****************** END NEW CODE ******************
                // ************************************************
                
                // Old code: timer = 0; // Removing this is key, as we are now resetting the timer to Time.time
            }
            // Update the Dwell Circle's visual (e.g., fill amount) based on the progress.
            // Uses the "_Cutoff" shader property, clamping the progress between 0.0 and 1.0.
            dwellCircle.GetComponent<Renderer>().sharedMaterial.SetFloat("_Cutoff", Mathf.Clamp(1.3f - (Time.time - timer) / dwellTimer * 1.3f, 0.0f, 1.0f));
        }

        // Texture offsets/scales for Dwell Circle, likely for visual flair or directional feedback (usually static).
        dwellCircle.GetComponent<Renderer>().sharedMaterial.SetTextureOffset("_MainTex", Vector2.up * 0.27f);
        dwellCircle.GetComponent<Renderer>().sharedMaterial.SetTextureScale("_MainTex", Vector2.one);

        // --- 4. Twist Mode Logic ---

        // Show the Twist Crosshair if an object is selected and the mode is Twist (and twistVisual is 0).
        twistCrosshair.SetActive(selected && (lastMode == InteractMode.Twist || lastMode == InteractMode.DirectionalTwist) && twistVisual == 0);
        if(lastMode == InteractMode.Twist || lastMode == InteractMode.DirectionalTwist)
        {
            // Calculate a rotation that aligns the crosshair correctly in world space (likely obsolete/complex setup).
            Quaternion straightRot = Quaternion.LookRotation(transform.forward, Vector3.left);
            Vector3 crosshairEuler = new Vector3(0, -90, 90);
            
            // Get the current camera Z-rotation and normalize it.
            crosshairEuler.x = transform.rotation.eulerAngles.z;
            crosshairEuler.x = crosshairEuler.x > 180 ? crosshairEuler.x-360 : crosshairEuler.x;
            
            // Calculate the total difference in roll angle since selection, scaled by the multiplier.
            float angdiff = (crosshairEuler.x-startAngle)*twistMultiplier;
            
            // Clamp the visual feedback to stay within -45 to 45 degrees, even if the user twists further.
            crosshairEuler.x = Mathf.Clamp(angdiff, -45f, 45f);

            // Change the crosshair color based on whether the rotation is 'reset' (ready to fire).
            otherCrosshair.color = rollReset ? Color.green : Color.red;

            // Visual feedback for negative (left) twist, potentially reusing the dwellCircle texture/material.
            if(angdiff < 0 && selected)
            {
                dwellCircle.GetComponent<Renderer>().sharedMaterial.SetTextureOffset("_MainTex", Vector2.up * 0.72f);
                dwellCircle.GetComponent<Renderer>().sharedMaterial.SetTextureScale("_MainTex", new Vector2(1, -1));
            }

            // Visual indicator activation: If twist exceeds a small amount (5 degrees scaled).
            if (Mathf.Abs(angdiff) > 5f && selected)
            {
                // Show the dwellCircle (repurposed as a twist visual) if the visual state is 1 AND rollReset is true.
                dwellCircle.SetActive(twistVisual == 1 && rollReset);
                // Update the visual fill based on how close the twist is to the -45/+45 threshold.
                dwellCircle.GetComponent<Renderer>().sharedMaterial.SetFloat("_Cutoff", 1f - (Mathf.Abs(angdiff)-5) / 40f);
            }

            // Apply the clamped rotation to the twist crosshair visual element.
            twistCrosshair.transform.GetChild(0).localRotation = Quaternion.Euler(crosshairEuler);
            
            // --- Interaction Firing (Single-Twist) ---
            
            // Check if the scaled angular difference has hit or exceeded the +/- 45 degree threshold,
            // AND if the system is ready to fire (rollReset is true), AND an object is selected.
            if ((angdiff <= -45f || angdiff >= 45f) && rollReset && selected)
            {
                // Determine the message to send based on the current interaction mode
                string messageToSend;

                if (lastMode == InteractMode.DirectionalTwist)
                {
                    // Directional Twist Mode: Send LeftTwist or RightTwist
                    if (angdiff <= -45f)
                    {
                        messageToSend = "LeftTwist";
                    }
                    else // angdiff >= 45f
                    {
                        messageToSend = "RightTwist";
                    }
                }
                else // Standard Twist Mode (Twist)
                {
                    // Standard Twist Mode: Send generic Interact
                    messageToSend = "Interact";
                }

                // Send the determined message
                selected.SendMessage(messageToSend);

                // Reset interaction state to prevent immediate re-firing
                timer = 0;
                rollReset = false; // User must return to center first.
            }
            
            // --- Interaction Reset ---
            
            // Check if the scaled angular difference has returned to the "safe" zone (between -30 and 30 degrees).
            if (angdiff > -30f && angdiff < 30f)
                // If it's safe, set rollReset to true, making the system ready for the next twist.
                rollReset = true;
        }
    }
}