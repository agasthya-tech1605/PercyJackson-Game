using UnityEngine;
using TMPro;

public class EnemyHealth : MonoBehaviour
{
    public int maxHealth = 300;
    private int currentHealth;

    [Header("UI References")]
    public TextMeshProUGUI healthText;

    private Renderer enemyRenderer;
    private Color originalColor;

    void Start()
    {
        currentHealth = maxHealth;
        enemyRenderer = GetComponentInChildren<Renderer>();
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
        if (healthText != null) healthText.text = "";

        if (GameStateUI.Instance != null)
        {
            GameStateUI.Instance.ShowVictory();
        }

        Destroy(gameObject);
    }
}