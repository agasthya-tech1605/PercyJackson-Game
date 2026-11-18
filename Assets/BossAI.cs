using UnityEngine;

public class BossAI : MonoBehaviour
{
    [Header("Boss Settings")]
    public Transform playerTarget;
    public float moveSpeed = 2.5f;
    public float detectionRange = 12f; 
    public float attackRange = 3f; 
    
    [Header("Slam Attack")]
    public int slamDamage = 25;
    public float slamRadius = 5f; // How big the shockwave is
    public GameObject shockwavePrefab; // We can add a visual later

    private Rigidbody rb;
    private bool isAttacking = false;
    private float nextAttackTime = 0f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (playerTarget == null || isAttacking) return;

        float distanceToPlayer = Vector3.Distance(transform.position, playerTarget.position);

        if (distanceToPlayer <= attackRange && Time.time >= nextAttackTime)
        {
            StartCoroutine(SlamAttack());
        }
        else if (distanceToPlayer <= detectionRange)
        {
            ChasePlayer();
        }
        else
        {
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

    System.Collections.IEnumerator SlamAttack()
    {
        isAttacking = true;
        rb.linearVelocity = Vector3.zero; // Stop moving
        Debug.Log("Boss is winding up!");

        // 1. Wait for 1 second (the telegraph)
        yield return new WaitForSeconds(1f);

        // 2. Slam down! (We could add a jump here later)
        Debug.Log("BOSS SLAM!");

        // 3. Detect if player is in range of the slam
        Collider[] hitObjects = Physics.OverlapSphere(transform.position, slamRadius);
        foreach (Collider hit in hitObjects)
        {
            if (hit.CompareTag("Player")) // Make sure your Player has the "Player" tag!
            {
                PlayerHealth playerHealth = hit.GetComponent<PlayerHealth>();
                if (playerHealth != null)
                {
                    playerHealth.TakeDamage(slamDamage);
                }
            }
        }

        // 4. Wait 2 seconds before moving/attacking again
        yield return new WaitForSeconds(2f);
        nextAttackTime = Time.time;
        isAttacking = false;
    }

    // Draw the slam radius in the editor
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.magenta;
        Gizmos.DrawWireSphere(transform.position, slamRadius);
    }
}