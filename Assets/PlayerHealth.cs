using UnityEngine;
using TMPro; 

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 100;
    private int currentHealth;

    [Header("UI References")]
    public TextMeshProUGUI healthText; 
    public TextMeshProUGUI gameStateText;

    void Start()
    {
        currentHealth = maxHealth;
        UpdateUI(); 
        
        // Make sure the Game Over text is hidden at the start
        if (gameStateText != null)
        {
            gameStateText.gameObject.SetActive(false);
        }
    }

    public void TakeDamage(int damageAmount)
    {
        currentHealth -= damageAmount;
        UpdateUI(); 

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void UpdateUI()
    {
        if (healthText != null)
        {
            healthText.text = "Health: " + currentHealth;
        }
    }

    void Die()
    {
        Debug.Log("Player Died!");
        
        // Show the "YOU DIED" text
        if (gameStateText != null)
        {
            gameStateText.text = "YOU DIED";
            gameStateText.gameObject.SetActive(true);
        }

        // Wait 2 seconds, then respawn
        Invoke("Respawn", 2f);
    }

    void Respawn()
    {
        // Reset position and physics
        transform.position = new Vector3(0f, 2f, 0f);
        GetComponent<Rigidbody>().linearVelocity = Vector3.zero;
        
        // Reset health
        currentHealth = maxHealth; 
        UpdateUI(); 
        
        // Hide the Game Over text
        if (gameStateText != null)
        {
            gameStateText.gameObject.SetActive(false);
        }
    }
}