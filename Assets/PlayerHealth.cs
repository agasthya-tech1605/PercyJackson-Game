using UnityEngine;
using TMPro; // NEW: This allows us to use TextMeshPro

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 100;
    private int currentHealth;

    public TextMeshProUGUI healthText; // NEW: The UI element on the Canvas

    void Start()
    {
        currentHealth = maxHealth;
        UpdateUI(); // NEW: Set the text when the game starts
    }

    public void TakeDamage(int damageAmount)
    {
        currentHealth -= damageAmount;
        UpdateUI(); // NEW: Update the text when we take damage

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    // NEW: A helper function to update the text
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
        transform.position = new Vector3(0f, 2f, 0f);
        GetComponent<Rigidbody>().linearVelocity = Vector3.zero;
        
        currentHealth = maxHealth; 
        UpdateUI(); // NEW: Reset the text when we respawn
    }
}