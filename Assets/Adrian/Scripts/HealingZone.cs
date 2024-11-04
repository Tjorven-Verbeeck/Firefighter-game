using UnityEngine;

public class HealingZone : MonoBehaviour
{
    private PlayerHealth1 playerHealth;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) // Ensure the collider belongs to the player
        {
            playerHealth = other.GetComponent<PlayerHealth1>();
            playerHealth.isInSafeZone = true; // Update the shared safe zone status
        }

        // Check if the object entering the zone has a CharacterCoughing component
        CharacterCoughing characterCoughing = other.GetComponent<CharacterCoughing>();

        if (characterCoughing != null)
        {
            // Disable coughing when the character enters the healing zone
            characterCoughing.StopCoughing();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerHealth = other.GetComponent<PlayerHealth1>();
            playerHealth.isInSafeZone = false; // Reset the shared safe zone status
        }
    }
}
