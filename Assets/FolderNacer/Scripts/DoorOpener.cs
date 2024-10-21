using UnityEngine;

public class DoorOpener : MonoBehaviour
{
    private Animator doorAnimator;

    void Start()
    {
        // Haal de Animator component op van hetzelfde GameObject
        doorAnimator = GetComponent<Animator>();
    }

    private void OnTriggerEnter(Collider other)
    {
        // Controleer of het object dat de trigger binnenkomt de speler is
        if (other.CompareTag("Player"))
        {
            if (doorAnimator != null)
            {
                // Activeer de animatie voor het openen van de deur
                doorAnimator.SetTrigger("Door_Open");
                Debug.Log("Deur openen.");
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        // Controleer of het object dat de trigger verlaat de speler is
        if (other.CompareTag("Player"))
        {
            if (doorAnimator != null)
            {
                // Activeer de animatie voor het sluiten van de deur
                doorAnimator.SetTrigger("Door_Close");
                Debug.Log("Deur sluiten.");
            }
        }
    }
}
