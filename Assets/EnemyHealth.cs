using UnityEngine;
using System.Collections; // Required for the timer (Coroutine)

public class EnemyHealth : MonoBehaviour
{
    public int maxHealth = 30;
    private int currentHealth;

    private Renderer enemyRenderer;
    private Color originalColor;

    void Start()
    {
        currentHealth = maxHealth;
        
        // Grab the Renderer so we can change the color when hit
        enemyRenderer = GetComponent<Renderer>();
        if (enemyRenderer != null)
        {
            originalColor = enemyRenderer.material.color;
        }
    }

    // This is a public function so the Player can call it
    public void TakeDamage(int damageAmount)
    {
        currentHealth -= damageAmount;
        Debug.Log(gameObject.name + " took damage! Health remaining: " + currentHealth);

        // Flash red when hit
        if (enemyRenderer != null)
        {
            StartCoroutine(FlashRed());
        }

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    // A small timer to flash red for a split second
    IEnumerator FlashRed()
    {
        enemyRenderer.material.color = Color.red;
        yield return new WaitForSeconds(0.1f); // Wait 0.1 seconds
        enemyRenderer.material.color = originalColor;
    }

    void Die()
    {
        Debug.Log(gameObject.name + " was defeated!");
        Destroy(gameObject); // Removes the object from the scene
    }
}