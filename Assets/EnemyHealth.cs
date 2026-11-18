using UnityEngine;
using TMPro; // NEW: Needed for TextMeshPro

public class EnemyHealth : MonoBehaviour
{
    public int maxHealth = 300; // Increased for the Boss
    private int currentHealth;
    
    // NEW: The UI element
    public TextMeshProUGUI healthText; 

    private Renderer enemyRenderer;
    private Color originalColor;

    void Start()
    {
        currentHealth = maxHealth;
        enemyRenderer = GetComponent<Renderer>();
        if (enemyRenderer != null)
        {
            originalColor = enemyRenderer.material.color;
        }
        UpdateUI(); // NEW: Update UI on start
    }

    public void TakeDamage(int damageAmount)
    {
        currentHealth -= damageAmount;
        UpdateUI(); // NEW: Update UI on damage

        Debug.Log(gameObject.name + " took damage! Remaining Health: " + currentHealth);

        if (enemyRenderer != null)
        {
            enemyRenderer.material.color = Color.red;
            Invoke("ResetColor", 0.1f); 
        }

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    // NEW: Function to update the text
    void UpdateUI()
    {
        if (healthText != null)
        {
            // Mathf.Max prevents the health from showing a negative number
            int displayHealth = Mathf.Max(currentHealth, 0);
            healthText.text = gameObject.name + ": " + displayHealth + " / " + maxHealth;
        }
    }

    void ResetColor()
    {
        if (enemyRenderer != null)
        {
            enemyRenderer.material.color = originalColor;
        }
    }

    void Die()
    {
        Debug.Log(gameObject.name + " has been defeated!");
        
        // NEW: Hide the health text when the boss dies
        if (healthText != null)
        {
            healthText.text = ""; 
        }

        Destroy(gameObject); 
    }
}