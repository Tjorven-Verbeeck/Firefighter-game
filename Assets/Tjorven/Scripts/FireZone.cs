using System.Runtime.CompilerServices;
using UnityEngine;

public class FireZone : MonoBehaviour
{
    public bool isInFire = false;

    private PlayerHealth1 playerHealth;
    private void OnTriggerEnter(Collider other)
    {

        if (other.CompareTag("Player")) // Ensure the collider belongs to the player
        {
            playerHealth = other.GetComponent<PlayerHealth1>();
            playerHealth.isInFire = true; // Update the shared fire status
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerHealth = other.GetComponent<PlayerHealth1>();
            playerHealth.isInFire = false; // Reset the shared fire status
        }
    }
}
