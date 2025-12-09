using UnityEngine;

/// <summary>
/// Static utility class to handle smooth, floor-locked rotation for any Transform.
/// This prevents code duplication in Player, Enemy, and Turret scripts.
/// </summary>
public static class RotationHelper
{
    /// <summary>
    /// Smoothly rotates a given transform towards a specified world position.
    /// This function performs one step of the Slerp rotation.
    /// </summary>
    /// <param name="objectTransform">The Transform of the object to rotate.</param>
    /// <param name="targetPosition">The world coordinates to face.</param>
    /// <param name="rotationSpeed">The speed multiplier for the rotation.</param>
    /// 
    public static void RotateTowardsTargetPosition(Transform objectTransform, Vector3 targetPosition, float rotationSpeed=3)
    {
        // 1. Calculate the direction vector to the target, ignoring the Y-axis.
        Vector3 direction = targetPosition - objectTransform.position;
        direction.y = 0; // Crucial for keeping the object level (not tilting up or down)
        direction.Normalize();

        if (direction != Vector3.zero)
        {
            // 2. Calculate the target rotation.
            Quaternion targetRotation = Quaternion.LookRotation(direction);

            // 3. Smoothly interpolate from the current rotation to the target rotation.
            objectTransform.rotation = Quaternion.Slerp(
                objectTransform.rotation, 
                targetRotation, 
                Time.deltaTime * rotationSpeed
            );
        }
    }
}