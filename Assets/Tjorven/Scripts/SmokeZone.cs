using UnityEngine;

public class SmokeZone : MonoBehaviour
{
    

    public float damageRate = 2.5f; // Health decrease per second
    public float healRate = 5f; // Health increase per second
    private PlayerHealth1 playerHealth;
    private FireZone fireZone;
    private bool isInSmoke = false;
    private bool isCoroutineRunning = false; // To track if the coroutine is running

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) // Ensure the collider belongs to the player
        {
            // Enable fog effect
            RenderSettings.fog = true;
            GameObject.Find("Player2/FPS/SmokeParticles").SetActive(true);
            playerHealth = other.GetComponent<PlayerHealth1>();
            isInSmoke = true;

            if (!isCoroutineRunning)
            {
                StartCoroutine(ManageHealth());
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Disable fog effect
            RenderSettings.fog = false;
            GameObject.Find("Player2/FPS/SmokeParticles").SetActive(false);
            isInSmoke = false;

            StopCoroutine(ManageHealth()); // Stop the coroutine when exiting smoke
            isCoroutineRunning = false;
        }
    }

    public System.Collections.IEnumerator ManageHealth()
    {
        isCoroutineRunning = true;
        while (isCoroutineRunning)
        {
            if (isInSmoke && playerHealth.isInFire)
            {
                playerHealth.TakeDamage((damageRate * 2) * Time.deltaTime); // Double damage player when in fire
            }
            else if (isInSmoke)
            {
                playerHealth.TakeDamage(damageRate * Time.deltaTime); // Single damage player when not in fire
            }
            Debug.Log(playerHealth.currentHealth);
            yield return null; // Wait for the next frame
        }
        while (!isCoroutineRunning)
        {
            if (isInSmoke && playerHealth.isInSafeZone)
            {
                playerHealth.Heal(healRate * Time.deltaTime); // heal player when in safe zone
            }
            else
            {
                playerHealth.Heal(healRate * Time.deltaTime); // Heal player
            }
            Debug.Log(playerHealth.currentHealth);
            yield return null; // Wait for the next frame
        }
    }
}
