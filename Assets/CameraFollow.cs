using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target; // The Player
    public float smoothSpeed = 0.125f;
    public Vector3 offset = new Vector3(0, 0, -10);

    [Header("Deadzone Settings")]
    [Tooltip("How far left/right you can move before camera follows")]
    public float deadZoneX = 2.0f; 
    [Tooltip("How far up/down you can move before camera follows")]
    public float deadZoneY = 1.5f;

    void LateUpdate()
    {
        if (target == null) return;

        // 1. Calculate the distance between Player and Camera
        Vector3 currentCamPos = transform.position;
        float deltaX = target.position.x - currentCamPos.x;
        float deltaY = target.position.y - currentCamPos.y;

        // 2. Prepare the new destination
        Vector3 destination = currentCamPos;

        // 3. Check X Axis (Left/Right)
        // If player moved further than the allowed deadzone...
        if (Mathf.Abs(deltaX) > deadZoneX)
        {
            // Move the destination so the player is kept exactly at the edge of the zone
            destination.x = target.position.x - (Mathf.Sign(deltaX) * deadZoneX);
        }

        // 4. Check Y Axis (Up/Down)
        if (Mathf.Abs(deltaY) > deadZoneY)
        {
            destination.y = target.position.y - (Mathf.Sign(deltaY) * deadZoneY);
        }

        // Maintain the Z offset so the camera doesn't clip into the world
        destination.z = -10f;

        // 5. Smoothly move to the new destination
        transform.position = Vector3.Lerp(currentCamPos, destination, smoothSpeed);
    }

    // This draws a red box in the Scene view so you can see the deadzone!
    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        // Draw the deadzone box centered on the camera
        Gizmos.DrawWireCube(transform.position, new Vector3(deadZoneX * 2, deadZoneY * 2, 0));
    }
}