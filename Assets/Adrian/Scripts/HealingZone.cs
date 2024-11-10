using UnityEngine;
using UnityEngine.SceneManagement;

public class HealingZone : MonoBehaviour
{
    private PlayerHealth1 playerHealth;

    // We want to access the UIManager, so we'll reference it
    private UIManager uiManager;

    private void Start()
    {
        // Get the reference to the UIManager (assuming it's in the scene)
        uiManager = FindFirstObjectByType<UIManager>();
    }

    private void OnTriggerEnter(Collider other)
    {
        // Check if the object entering the zone is the "Player" or "Victim"
        if (other.CompareTag("Victim"))  // Ensure this tag is properly assigned to your victim objects
        {
            Debug.Log("Victim entered the healing zone!");

            // Optionally disable any status effects, such as coughing, if needed
            CharacterCoughing characterCoughing = other.GetComponent<CharacterCoughing>();
            if (characterCoughing != null)
            {
                characterCoughing.StopCoughing();  // Stop the victim from coughing when inside the zone
                Debug.Log("Victim stopped coughing.");
            }

            // Load the GameWonScene after the victim enters the zone
            LoadGameWonScene();
        }
        else
        {
            Debug.Log("Non-victim object entered the healing zone.");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Victim"))  // If the victim leaves the zone
        {
            Debug.Log("Victim exited the healing zone.");
            // Notify UIManager that the victim is in the healing zone
           /* if (uiManager != null)
            {
                uiManager.VictimEnteredHealingZone();  // Call the method to trigger the win condition
            }
           */
        }
    }

    // Method to load the GameWonScene
    private void LoadGameWonScene()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None; // Unclocks the cursor if it's locked
        Debug.Log("Loading GameWonScene...");
        SceneManager.LoadScene("MissionCompletedScene");  // Ensure this scene name is correct in your build settings

    }
}

