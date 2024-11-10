using UnityEngine;

public class SafeZoneTrigger : MonoBehaviour
{
    private ChecklistManager3 checklistManager;


    private void Start()
    {
        // Zoek de ChecklistManager in de scene
        checklistManager = FindObjectOfType<ChecklistManager3>();
    }

    private void OnTriggerEnter(Collider other)
    {
        // Controleer of het object in de safezone een slachtoffer is
        if (checklistManager != null && checklistManager.victims.Contains(other.gameObject))
        {
            // Roep de RescueVictim-methode aan om het slachtoffer als gered te markeren
            checklistManager.RescueVictim(other.gameObject);
            Debug.Log($"{other.gameObject.name} is gered!");
        }
    }
}
