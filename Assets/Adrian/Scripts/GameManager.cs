using UnityEngine.SceneManagement;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public PlayerHealth1 playerHealth;  // Reference to PlayerHealth1 script
    public PlayerMovement playerMovement; // Reference to PlayerMovement script

    void Start()
    {
        // Ensure the playerHealthScript and playerMovementScript are properly referenced
        // if (playerHealth == null)
        playerHealth = FindFirstObjectByType<PlayerHealth1>();

       // if (playerMovement == null)
            playerMovement = FindFirstObjectByType<PlayerMovement>();
    }

     void Update()
    {
        // Check for the GameOver condition (health <= 0)
        if (playerHealth.currentHealth <= 0)
        {
            Debug.Log("Player Health = 0, triggering GameOver.");
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None; // Unclocks the cursor if it's locked

            // Instead of directly loading the scene, call the ShowGameOver method
            if (UIManager.Instance != null)
            {
                UIManager.Instance.ShowGameOver();
            }

            // Optionally, load the GameOverScene (if needed)
            SceneManager.LoadScene("GameOverScene"); // This can be optional if you're handling UI within the current scene
        }

        // Check for the GameWon condition (moveSpeed == 2.5f)
        
        /*if (playerMovement.moveSpeed == 2.5f)
        {
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None; // Unclocks the cursor if it's locked

            // Instead of directly loading the scene, call the ShowGameOver method
            if (UIManager.Instance != null)
            {
                UIManager.Instance.ShowGameWon();
            }
            SceneManager.LoadScene("MissionCompletedScene"); // Load the GameWonScene
        }
        */
    }
}

