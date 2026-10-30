using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 5f;

    private Rigidbody rb;
    private bool isGrounded;

    void Start()
    {
        // Grab the Rigidbody component attached to this GameObject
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
        // We keep the current Y velocity (gravity/jumping) and only change X and Z
        rb.linearVelocity = new Vector3(moveDirection.x * moveSpeed, rb.linearVelocity.y, moveDirection.z * moveSpeed);

        // 4. Check for Jump Input
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isGrounded = false; // We are now in the air
        }
    }

    // This checks if the player is touching the ground
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.name == "Plane") // Make sure your floor is named "Plane"
        {
            isGrounded = true;
        }
    }
}