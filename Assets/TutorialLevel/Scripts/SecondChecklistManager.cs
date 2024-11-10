using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class SecondChecklistManager : MonoBehaviour
{
    public Toggle togglePickup;    // Toggle voor het oppakken van het object
    public Toggle toggleExtinguish; // Toggle voor het blussen van het vuur
    public Toggle toggleWindow;    // Toggle voor het raam openen
    public Toggle toggleSafeZone;  // Toggle voor het veilig afleveren van de persoon in de safezone
    public TextMeshProUGUI completionText;

    // Verwijzingen naar de objecten in de game
    public Window window; // Verwijzing naar het raam object
    public PlayerPickUpDropTutorial1 playerPickUpDrop; // Verwijzing naar de speler en het oppakken van het object

    // Lijst om te controleren of het vuur is geblust
    public List<FireSpreadTutorial> fireObjects;

    // Lijst van slachtoffers die gered moeten worden
    public List<GameObject> victims;  // Voeg een lijst van slachtoffers toe

    private bool pickedUp = false;
    private bool extinguished = false;
    private bool windowOpened = false;
    private bool personInSafeZone = false; // Bijhouden of de persoon in de safezone is

    void Start()
    {
        if (completionText != null)
        {
            completionText.gameObject.SetActive(false); // Begin zonder voltooiingstekst
        }
    }

    void Update()
    {
        // Controleer of het raam is geopend
        if (window != null && window.IsOpen && !windowOpened)
        {
            windowOpened = true;
            toggleWindow.isOn = true;
            Debug.Log("Raam is geopend. Vinkje toegevoegd voor raam.");
        }

        // Controleer of al het vuur geblust is
        if (!extinguished && AreAllFiresExtinguished())
        {
            extinguished = true;
            toggleExtinguish.isOn = true;
            Debug.Log("Alle vuren zijn geblust. Vinkje toegevoegd voor vuur.");
        }

        // Controleer of het object is opgepakt
        if (playerPickUpDrop != null && playerPickUpDrop.isObjectPickedUp && !pickedUp)
        {
            pickedUp = true;
            togglePickup.isOn = true;
            Debug.Log("Object is opgepakt. Vinkje toegevoegd voor object.");
        }

        // Controleer of de persoon in de safezone is
        if (playerPickUpDrop != null && playerPickUpDrop.IsInSafeZone() && !personInSafeZone)
        {
            personInSafeZone = true;
            toggleSafeZone.isOn = true;
            Debug.Log("Persoon is in de safezone. Vinkje toegevoegd voor safezone.");

            // Zet de slachtoffers die in de safezone worden geplaatst uit
            RescueVictimsInSafeZone();
        }

        // Controleer of alle taken zijn voltooid
        if (windowOpened && pickedUp && extinguished && personInSafeZone)
        {
            ShowCompletionMessage();
            StartCoroutine(WaitMainMenu());//wachten voor terug te gaan naar de main menu
        }
    }

    // Functie om te controleren of al het vuur geblust is
    private bool AreAllFiresExtinguished()
    {
        foreach (var fire in fireObjects)
        {
            if (fire != null && !fire.isExtinguished)  // Controleer of het vuur nog niet gedoofd is
            {
                return false;  // Als een vuur nog niet gedoofd is, return false
            }
        }
        return true;  // Als alle vuren gedoofd zijn, return true
    }

    // Functie om slachtoffers in de safezone te redden
    private void RescueVictimsInSafeZone()
    {
        foreach (var victim in victims)
        {
            if (victim.activeSelf) // Controleer of het slachtoffer nog actief is
            {
                victim.SetActive(false); // Zet het slachtoffer uit (gedoofd)
                Debug.Log("Slachtoffer gered: " + victim.name);
            }
        }
    }

    // Toon de voltooiingstekst
    void ShowCompletionMessage()
    {
        if (completionText != null)
        {
            completionText.gameObject.SetActive(true);
            completionText.text = "Level Voltooid!"; // Zorg ervoor dat de tekst correct is
        }
    }

    // Coroutine om de wachtperiode van 5 seconden toe te voegen voordat we naar het Main Menu gaan
    private IEnumerator WaitMainMenu()
    {
        yield return new WaitForSeconds(5f);  // Wacht 5 seconden
        UnlockNewLevel();// Zet nieuwe levels vrij
        //UnlockNextLevel();
        GoToMainMenu();    // Ga naar het Main Menu
    }

    // Sla de voortgang op en ontgrendel het nieuwe level
    void UnlockNewLevel()
    {
        int reachedIndex = SceneManager.GetActiveScene().buildIndex;
        int unlockedLevel = PlayerPrefs.GetInt("UnlockedLevel", 1);

        // Als je de tutorial hebt afgerond, ontgrendel dan het volgende level (bijv. NacerScene)
        if (reachedIndex >= PlayerPrefs.GetInt("ReachedIndex"))
        {
            PlayerPrefs.SetInt("ReachedIndex", reachedIndex + 1);  // Update het "bereikte" level
            PlayerPrefs.SetInt("UnlockedLevel", unlockedLevel + 1);  // Verhoog het ontgrendelde level
            PlayerPrefs.Save();  // Sla de gegevens op

            Debug.Log("Nieuw level ontgrendeld! Huidige unlock status: " + unlockedLevel);
        }
    }

    /*
    public void UnlockNextLevel()
    {
        int currentLevel = PlayerPrefs.GetInt("UnlockedLevel", 1);

        if (currentLevel < 2)  // Controleer of je het volgende level moet ontgrendelen
        {
            PlayerPrefs.SetInt("UnlockedLevel", 2);  // Ontgrendel het volgende level
            PlayerPrefs.Save();  // Sla de wijziging op
        }

        Debug.Log("Nieuw level ontgrendeld! UnlockedLevel: " + PlayerPrefs.GetInt("UnlockedLevel"));
    }*/




    // Methode om naar het Main Menu te gaan
    public void GoToMainMenu()
    {
        // Zorg ervoor dat de cursor wordt ontgrendeld en zichtbaar is
        Cursor.lockState = CursorLockMode.None; // Ontgrendel de cursor
        Cursor.visible = true; // Maak de cursor zichtbaar

        // Laad het Main Menu (zorg ervoor dat de naam van de scene correct is)
        SceneManager.LoadScene("Main Menu");
    }


    // Methode om het vuur als gedoofd te markeren (kan worden aangeroepen door een ander script)
    public void SetFireExtinguished()
    {
        extinguished = true;
    }
}
