using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    public float jumpForce = 5f;
    public float rotationSpeed = 12f;

    [Header("Dash Settings")]
    public float dashSpeed = 15f;
    public float dashDuration = 0.2f; 
    public float dashCooldown = 0.5f; 
    private float dashTimeLeft;
    private float nextDashTime;

    [Header("Combat Settings")]
    public float attackRange = 2f;       
    public int attackDamage = 10;        
    public Transform attackPoint;        
    public LayerMask enemyLayers;        

    private Rigidbody rb;
    private Animator animator;
    private bool isGrounded;
    private CameraFollow cameraScript;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        animator = GetComponentInChildren<Animator>();
        if (animator != null)
        {
            animator.applyRootMotion = false;
        }

        if (Camera.main != null)
        {
            cameraScript = Camera.main.GetComponent<CameraFollow>();
        }
    }

    void Update()
    {
        // 1. Get movement input
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");
        Vector3 moveDirection = new Vector3(moveX, 0f, moveZ);
        bool isMoving = moveDirection.sqrMagnitude > 0.01f;

        if (moveDirection.sqrMagnitude > 1f)
        {
            moveDirection.Normalize();
        }

        if (animator != null)
        {
            animator.SetBool("isRunning", isMoving);
        }

        if (isMoving)
        {
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }

        // 2. Check for Dash Input (Left Shift)
        if (Input.GetKeyDown(KeyCode.LeftShift) && Time.time >= nextDashTime)
        {
            dashTimeLeft = dashDuration;
            nextDashTime = Time.time + dashCooldown;
        }

        // 3. Apply Movement (Check if we are currently dashing)
        if (dashTimeLeft > 0)
        {
            rb.linearVelocity = new Vector3(moveDirection.x * dashSpeed, rb.linearVelocity.y, moveDirection.z * dashSpeed);
            dashTimeLeft -= Time.deltaTime;
        }
        else
        {
            rb.linearVelocity = new Vector3(moveDirection.x * moveSpeed, rb.linearVelocity.y, moveDirection.z * moveSpeed);
        }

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

    void Attack()
    {
        if (animator != null)
        {
            animator.SetTrigger("attack");
        }

        Collider[] hitEnemies = Physics.OverlapSphere(attackPoint.position, attackRange, enemyLayers);

        foreach (Collider enemy in hitEnemies)
        {
            // 1. Deal Damage
            EnemyHealth healthScript = enemy.GetComponent<EnemyHealth>();
            if (healthScript != null)
            {
                healthScript.TakeDamage(attackDamage);
            }

            // 2. Apply Knockback
            Rigidbody enemyRb = enemy.GetComponent<Rigidbody>();
            if (enemyRb != null)
            {
                Vector3 knockbackDirection = (enemy.transform.position - transform.position).normalized;
                enemyRb.AddForce(knockbackDirection * 10f, ForceMode.Impulse);
            }

            // 3. Small Camera Shake on Hit
            if (cameraScript != null)
            {
                cameraScript.TriggerShake(0.1f, 0.2f);
            }
        }
    }

    private void OnCollisionStay(Collision collision)
    {
        foreach (ContactPoint contact in collision.contacts)
        {
            if (contact.normal.y > 0.5f)
            {
                isGrounded = true;
                return;
            }
        }
    }

    void FixedUpdate()
    {
        if (transform.position.y < -10f)
        {
            transform.position = new Vector3(0f, 2f, 0f);
            rb.linearVelocity = Vector3.zero; 
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }
}