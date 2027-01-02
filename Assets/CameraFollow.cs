using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform playerTarget;
    public Vector3 offset = new Vector3(0f, 10f, -10f);

    // NEW: Variables for Screen Shake
    private float shakeDuration = 0f;
    private float shakeMagnitude = 0f;
    private Vector3 originalPosition;

    void LateUpdate()
    {
        if (playerTarget == null) return;

        // 1. Get the base position (Player position + Offset)
        Vector3 targetPosition = playerTarget.position + offset;

        // 2. If we are supposed to be shaking, calculate a random offset
        if (shakeDuration > 0)
        {
            // Random.insideUnitSphere gives us a random point inside a 1-unit sphere
            Vector3 shakeOffset = Random.insideUnitSphere * shakeMagnitude;
            
            // Add the shake to the target position
            targetPosition += shakeOffset;
            
            // Reduce the timer
            shakeDuration -= Time.deltaTime;
        }

        // 3. Apply the final position
        transform.position = targetPosition;
    }

    // NEW: Public function that other scripts can call to start a shake
    public void TriggerShake(float duration, float magnitude)
    {
        shakeDuration = duration;
        shakeMagnitude = magnitude;
    }
    public void StopShake()
    {
        shakeDuration = 0f;
        shakeMagnitude = 0f;
    }
}