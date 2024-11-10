using UnityEngine;
using UnityEngine.UI; // Import to access Button component
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    private static UIManager instance; // Singleton reference

    // Declare references for the GameOver and GameWon canvases
    private GameObject GameOverScreen;
    private GameObject GameWonScreen;

    private GameObject UICanvas; //over
    private GameObject UICanvas2; //won

    private Button Button; // Reference to the restart butto



    private void Awake()
    {
        /*
        if (instance != null && instance != this)
        {
            Destroy(gameObject); // Destroy the duplicate UIManager
            return;
        }
        */

        instance = this; // Set the singleton instance
        DontDestroyOnLoad(gameObject); // Keep this object between scenes

        // Listen for scene load events to initialize the correct canvas
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDestroy()
    {
        // Unsubscribe from the sceneLoaded event when this object is destroyed
        SceneManager.sceneLoaded -= OnSceneLoaded;
       
        Debug.Log("UIManager is being destroyed.");
        

    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {


        // Find canvases by their tags after the scene loads
        UICanvas = GameObject.FindWithTag("GameOverCanvas");
        UICanvas2 = GameObject.FindWithTag("GameWonCanvas");
        GameOverScreen = GameObject.FindWithTag("GameOverScreen");
        GameWonScreen = GameObject.FindWithTag("GameWonScreen");

        // Debugging to check if canvases are found
        Debug.Log("OnSceneLoaded: Scene " + scene.name + " loaded.");
        Debug.Log("GameOverCanvas found: " + (GameOverScreen != null));
        Debug.Log("GameWonCanvas found: " + (GameWonScreen != null));

        if (GameOverScreen != null)
        {
            Button = GameOverScreen.GetComponentInChildren<Button>(); // Find the restart button in GameOverScreen
            if (Button != null)
            {
                Debug.Log("Restart Button found in GameOverScreen.");
                Debug.Log("Is button interactable: " + Button.interactable);
            }
            else
            {
                Debug.LogError("Restart Button NOT found in GameOverScreen!");
            }
        }
        // Activate/deactivate canvases depending on the scene
        if (scene.name == "GameOverScene" && GameOverScreen != null)
        {
            UICanvas.SetActive(true);
            GameOverScreen.SetActive(true); // Activate GameOverCanvas in GameOverScene
        }
        else if (scene.name == "GameWonScene" && GameWonScreen != null)
        {
            UICanvas2.SetActive(true);
            GameWonScreen.SetActive(true); // Activate GameWonCanvas in GameWonScene
        }

        // Make sure UIManager stays in the persistent state across scenes
        if (scene.name == "MainScene")
        {
            // Do not destroy UIManager if it was already set to persist
            if (instance == null)
            {
                // If no instance exists, mark this object as persistent
                DontDestroyOnLoad(gameObject);
            }
        }
    }

    public static UIManager Instance
    {
        get
        {
            if (instance == null)
            {
                Debug.LogError("UIManager instance is not set!");
            }
            return instance;
        }
    }
    // This flag will be used to track if the victim is in the healing zone
    private bool victimInHealingZone = false;

    // Method to be called when the victim enters the healing zone
    public void VictimEnteredHealingZone()
    {
        victimInHealingZone = true;  // Set the flag to true when the victim enters

        // Optionally, you can show a message or animation here

        // After the flag is set, you can trigger the scene change
        if (victimInHealingZone)
        {
            Debug.Log("Victim entered healing zone. Triggering GameWonScene.");
            SceneManager.LoadScene("MissionCompletedScene");  // Change this to your win scene
        }
    }

    public void ShowGameOver()
    {
        if (GameOverScreen != null)
        {
            Debug.Log("Activating GameOverCanvas");
            UICanvas.SetActive(true);
            GameOverScreen.SetActive(true);  // Activate GameOver Canvas
            Debug.Log("GameOverCanvas active status: " + GameOverScreen.activeSelf);
        }
        else
        {
            Debug.LogWarning("GameOverCanvas is null in ShowGameOver.");
        }

        if (GameWonScreen != null)
        {
            UICanvas2.SetActive(false);
            GameWonScreen.SetActive(false);  // Deactivate GameWon Canvas
        }
    }

    public void ShowGameWon()
    {
        if (GameWonScreen != null)
        {
            UICanvas2.SetActive(true);
            GameWonScreen.SetActive(true);  // Activate GameWon Canvas
        }

        if (GameOverScreen != null)
        {
            UICanvas.SetActive(false);
            GameOverScreen.SetActive(false);  // Deactivate GameOver Canvas
        }
    }

    public void Restart()
    {
        Debug.Log("Restart button clicked.");
        SceneManager.LoadScene("MainScene"); // Load the MainScene to restart the game
        if (UICanvas != null)
        {
            UICanvas.SetActive(false);
        }
        if (UICanvas2 != null)
        {
            UICanvas2.SetActive(false);
        }
        Debug.Log("doensst work");

    }
}

