using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    public float jumpForce = 5f;

    [Header("Combat Settings")]
    public float attackRange = 2f;       
    public int attackDamage = 10;        
    public Transform attackPoint;        
    public LayerMask enemyLayers;        

    private Rigidbody rb;
    private bool isGrounded;

    void Start()
    {
        // Get the Rigidbody component attached to the player
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // 1. Get movement input
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");

        // 2. Calculate movement direction
        Vector3 moveDirection = new Vector3(moveX, 0f, moveZ);

        // 3. Apply movement using the Rigidbody's velocity
        rb.linearVelocity = new Vector3(moveDirection.x * moveSpeed, rb.linearVelocity.y, moveDirection.z * moveSpeed);

        // 4. Check for Jump Input
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isGrounded = false; 
        }

        // 5. Check for Attack Input (Left Mouse Button)
        if (Input.GetMouseButtonDown(0))
        {
            Attack();
        }
    }

    // The Attack Function
    void Attack()
    {
        // Detect enemies in range using Physics.OverlapSphere
        Collider[] hitEnemies = Physics.OverlapSphere(attackPoint.position, attackRange, enemyLayers);

        // Loop through every enemy we hit
        foreach (Collider enemy in hitEnemies)
        {
            // Look for the EnemyHealth script on the object we hit
            EnemyHealth healthScript = enemy.GetComponent<EnemyHealth>();
            
            // If the enemy has the script, tell it to take damage!
            if (healthScript != null)
            {
                healthScript.TakeDamage(attackDamage);
            }
        }
    }

    // Check if the player is touching the ground
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.name == "Plane") 
        {
            isGrounded = true;
        }
    }

    // Respawn logic if the player falls off the map
    void FixedUpdate()
    {
        if (transform.position.y < -10f)
        {
            transform.position = new Vector3(0f, 2f, 0f);
            GetComponent<Rigidbody>().linearVelocity = Vector3.zero; 
        }
    }

    // Draw a visual circle in the Unity Editor so we can see the attack range
    private void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }
}