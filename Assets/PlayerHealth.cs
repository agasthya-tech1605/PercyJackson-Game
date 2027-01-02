using UnityEngine;
using TMPro;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 100;
    private int currentHealth;

    [Header("UI References")]
    public TextMeshProUGUI healthText;

    private bool isDead = false;

    void Start()
    {
        currentHealth = maxHealth;
        isDead = false;
        UpdateUI();
    }

    public void TakeDamage(int damageAmount)
    {
        if (isDead) return;

        currentHealth -= damageAmount;
        UpdateUI();

        if (Camera.main != null)
        {
            CameraFollow cam = Camera.main.GetComponent<CameraFollow>();
            if (cam != null) cam.TriggerShake(0.2f, 0.8f);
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
            healthText.text = "Health: " + currentHealth;
        }
    }

    void Die()
    {
        if (isDead) return;
        isDead = true;
        Debug.Log("Player Died!");

        if (GameStateUI.Instance != null)
        {
            GameStateUI.Instance.ShowDefeat();
        }
    }
}