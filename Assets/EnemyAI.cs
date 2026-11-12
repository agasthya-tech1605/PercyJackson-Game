using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    [Header("AI Settings")]
    public Transform playerTarget;
    public float moveSpeed = 3f;
    public float detectionRange = 8f; 

    [Header("Combat Settings")]
    public float attackRange = 2f;    // How close it needs to be to hit you
    public int attackDamage = 10;     // How much damage it deals
    public float attackCooldown = 1.5f; // Time between attacks (in seconds)
    private float nextAttackTime = 0f;

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (playerTarget == null) return;

        float distanceToPlayer = Vector3.Distance(transform.position, playerTarget.position);

        // If we are close enough to attack
        if (distanceToPlayer <= attackRange)
        {
            // Stop moving so we don't push the player around
            rb.linearVelocity = new Vector3(0f, rb.linearVelocity.y, 0f);
            
            // Attack if the cooldown timer has finished
            if (Time.time >= nextAttackTime)
            {
                AttackPlayer();
                nextAttackTime = Time.time + attackCooldown;
            }
        }
        // Otherwise, if we see the player, chase them
        else if (distanceToPlayer <= detectionRange)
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
        Vector3 lookPosition = new Vector3(playerTarget.position.x, transform.position.y, playerTarget.position.z);
        transform.LookAt(lookPosition);
        
        Vector3 moveDirection = transform.forward;
        rb.linearVelocity = new Vector3(moveDirection.x * moveSpeed, rb.linearVelocity.y, moveDirection.z * moveSpeed);
    }

    void AttackPlayer()
    {
        Debug.Log("Monster attacks!");
        
        // Find the PlayerHealth script on the player and tell it to take damage
        PlayerHealth playerHealth = playerTarget.GetComponent<PlayerHealth>();
        if (playerHealth != null)
        {
            playerHealth.TakeDamage(attackDamage);
        }
    }
}