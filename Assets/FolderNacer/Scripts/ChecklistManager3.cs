using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ChecklistManager3 : MonoBehaviour
{
    public Toggle toggleAllVictimsRescued; // Toggle voor het aangeven van alle geredde slachtoffers
    public TextMeshProUGUI completionText; // Tekst voor voltooiingsbericht
    //public TextMeshProUGUI victimsText;    // Tekst die het aantal geredde slachtoffers weergeeft
    public List<GameObject> victims;       // Lijst met slachtoffers in de scene

    private int victimsRescued = 0; // Teller voor het aantal geredde slachtoffers

    void Start()
    {
        // Zet de tekst van de Toggle aan het begin
        if (toggleAllVictimsRescued != null)
        {
            // Zet de default tekst voor de toggle
            toggleAllVictimsRescued.GetComponentInChildren<Text>().text = $"Aantal geredde slachtoffers: {victimsRescued}/{victims.Count}";
        }

        UpdateVictimsText(); // Werk de tekst bij met het juiste aantal slachtoffers
        if (completionText != null)
        {
            completionText.gameObject.SetActive(false); // Begin zonder voltooiingstekst
        }
    }

    private void UpdateVictimsText()
    {
        // Werk de tekst in de toggle bij met het aantal geredde slachtoffers
        if (toggleAllVictimsRescued != null)
        {
            toggleAllVictimsRescued.GetComponentInChildren<Text>().text = $"Aantal geredde slachtoffers: {victimsRescued}/{victims.Count}";
        }
    }

    public void RescueVictim(GameObject victim)
    {
        // Controleer of het slachtoffer in de lijst staat en nog niet gered is
        if (victims.Contains(victim) && victim.activeSelf)
        {
            victim.SetActive(false); // Zet het slachtoffer "uit" om te tonen dat het gered is
            victimsRescued++;        // Verhoog de teller
            UpdateVictimsText();     // Werk de UI bij

            // Controleer of alle slachtoffers gered zijn
            if (victimsRescued == victims.Count)
            {
                OnAllVictimsRescued();
            }
        }
    }

    private void OnAllVictimsRescued()
    {
        // Zet de toggle aan om aan te geven dat alle slachtoffers zijn gered
        if (toggleAllVictimsRescued != null)
        {
            toggleAllVictimsRescued.isOn = true;
        }

        // Laat voltooiingstekst zien
        if (completionText != null)
        {
            completionText.gameObject.SetActive(true);
            completionText.text = "Alle slachtoffers zijn gered! \n Level Voltooid!";
        }

        Debug.Log("Alle slachtoffers zijn gered!");

        // Wacht 5 seconden en ga dan naar het Main Menu
        StartCoroutine(WaitMainMenu());
    }

    private IEnumerator WaitMainMenu()
    {
        yield return new WaitForSeconds(5f);  // Wacht 5 seconden
        GoToMainMenu();    // Ga naar het Main Menu
    }

    // Methode om naar het Main Menu te gaan
    public void GoToMainMenu()
    {
        // Zorg ervoor dat de cursor wordt ontgrendeld en zichtbaar is
        Cursor.lockState = CursorLockMode.None; // Ontgrendel de cursor
        Cursor.visible = true; // Maak de cursor zichtbaar

        // Laad het Main Menu (zorg ervoor dat de naam van de scene correct is)
        SceneManager.LoadScene("Main Menu");
    }

}
