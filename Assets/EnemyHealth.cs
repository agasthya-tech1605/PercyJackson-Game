using UnityEngine;
using TMPro;

public class EnemyHealth : MonoBehaviour
{
    public int maxHealth = 300; 
    private int currentHealth;
    
    [Header("UI References")]
    public TextMeshProUGUI healthText; 
    public TextMeshProUGUI gameStateText;

    private Renderer enemyRenderer;
    private Color originalColor;

    void Start()
    {
        currentHealth = maxHealth;
        enemyRenderer = GetComponentInChildren<Renderer>(); // Gets the renderer on the child Imp model
        
        if (enemyRenderer != null)
        {
            originalColor = enemyRenderer.material.color;
        }
        UpdateUI(); 
    }

    public void TakeDamage(int damageAmount)
    {
        currentHealth -= damageAmount;
        UpdateUI(); 

        Debug.Log(gameObject.name + " took damage! Remaining Health: " + currentHealth);

        // Flash Red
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
        
        // Hide the boss health bar
        if (healthText != null)
        {
            healthText.text = ""; 
        }

        // Show the Victory text
        if (gameStateText != null)
        {
            gameStateText.text = "VICTORY!";
            gameStateText.gameObject.SetActive(true);
        }

        // Remove the boss from the scene
        Destroy(gameObject); 
    }
}