using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    [Header("AI Settings")]
    public Transform playerTarget;
    public float moveSpeed = 3f;
    public float detectionRange = 8f; // How far away the enemy can "see" the player

    private Rigidbody rb;

    void Start()
    {
        // Get the Rigidbody we just added
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (playerTarget == null) return;

        // Calculate the distance between the enemy and the player
        float distanceToPlayer = Vector3.Distance(transform.position, playerTarget.position);

        // If the player is within the detection range, start chasing!
        if (distanceToPlayer <= detectionRange)
        {
            ChasePlayer();
        }
        else
        {
            // Stop moving if the player is too far away
            rb.linearVelocity = new Vector3(0f, rb.linearVelocity.y, 0f);
        }
    }

    void ChasePlayer()
    {
        // 1. Look at the player (only rotate on the Y axis so the enemy doesn't tilt up or down)
        Vector3 lookPosition = new Vector3(playerTarget.position.x, transform.position.y, playerTarget.position.z);
        transform.LookAt(lookPosition);

        // 2. Move forward towards the player
        // transform.forward is the direction the enemy is facing
        Vector3 moveDirection = transform.forward;
        
        rb.linearVelocity = new Vector3(moveDirection.x * moveSpeed, rb.linearVelocity.y, moveDirection.z * moveSpeed);
    }
}