using UnityEngine;

public class PlayerHealth1 : MonoBehaviour
{
    public float maxHealth = 100f;
    public float currentHealth;

    public bool isInFire = false; // Shared flag for fire status
    public bool isInSafeZone = false; // Shared flag for safe zone

    private void Start()
    {
        currentHealth = maxHealth; // Initialize current health to max health
    }

    public void TakeDamage(float amount)
    {
        currentHealth -= amount;
        if (currentHealth < 0)
        {
            currentHealth = 0; // Ensure health does not go below 0
            // Optionally handle player death
        }
    }

    public void Heal(float amount)
    {
        currentHealth += amount;
        if (currentHealth > maxHealth)
        {
            currentHealth = maxHealth; // Ensure health does not exceed max health
        }
    }
}
