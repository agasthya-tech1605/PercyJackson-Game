using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    // This will hold a reference to our Players Transform component
    public Transform playerTarget;

    // How far behind the player the camera is
    public Vector3 offset = new Vector3(0f, 10f, -10f);

    // LateUpdate runs after the player has moved in the Update loop
    void LateUpdate()
    {
        // If we haven't assigned a target yet, do nothing (prevents errors)
        if (playerTarget == null)
        {
            return;
        }

        // Move the camera to the player's position + our offset
        transform.position = playerTarget.position + offset;
    }
}