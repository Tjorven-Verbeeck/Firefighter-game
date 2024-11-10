using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelMenu : MonoBehaviour
{
    public Button[] buttons;

    private void Awake()
    {
        /*int unlockedLevel = PlayerPrefs.GetInt("UnlockedLevel", 1);
        Debug.Log("Ingeladen voortgang bij hoofdmenu: UnlockedLevel = " + unlockedLevel);

        for (int i = 0; i < buttons.Length; i++)
        {
            buttons[i].interactable = (i < unlockedLevel);  // Ontgrendel levels tot de opgeslagen voortgang
        }*/
        int unlockedLevel = PlayerPrefs.GetInt("UnlockedLevel", 1);
        for (int i = 0; i < buttons.Length; i++)
        {
            buttons[i].interactable = false;
        }
        for (int i = 0; i < unlockedLevel; i++)
        {
            buttons[i].interactable = true;
        }
    }


    // Functie om een specifiek level te openen
    public void OpenLevel(int levelId)
    {
        string levelName = "";

        // Bepaal de naam van het level aan de hand van de levelId
        switch (levelId)
        {
            case 1:
                levelName = "TutorialLevel";  // De naam van het tutorial level
                break;
            case 2:
                levelName = "NacerScene";     // De naam van het level 1
                break;
            // Voeg meer cases toe als je andere levels hebt
            default:
                Debug.LogError("Ongeldige levelId");
                return;
        }

        // Laad het level op basis van de levelName
        SceneManager.LoadScene(levelName);
    }

    public void ResetGame()
    {
        // Verwijder alle opgeslagen voortgang en zet de ontgrendelde levels terug naar 1
        PlayerPrefs.DeleteKey("UnlockedLevel");   // Verwijder de 'UnlockedLevel' sleutel
        PlayerPrefs.DeleteKey("ReachedIndex");    // Verwijder eventueel andere sleutels die voortgang opslaan

        // Optioneel: stel een standaard waarde in als je wilt dat de speler altijd met het eerste level begint
        PlayerPrefs.SetInt("UnlockedLevel", 1);
        PlayerPrefs.Save(); // Sla de wijzigingen op

        // Log dit voor duidelijkheid in de console
        Debug.Log("Spelvoortgang is gereset. Alleen het eerste level is nu ontgrendeld.");
    }


    public void GoBack()
    {
        SceneManager.LoadScene("Main Menu");

    }
}
