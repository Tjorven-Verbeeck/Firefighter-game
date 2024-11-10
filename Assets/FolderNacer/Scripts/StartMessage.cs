using System.Collections;
using UnityEngine;
using TMPro;

public class StartMessage : MonoBehaviour
{
    public GameObject messagePanel;       // Het UI-panel waar de boodschap in komt
    public TextMeshProUGUI messageText;   // De tekstcomponent in het panel

    void Start()
    {
        // Zet het panel actief bij het starten van de level
        if (messagePanel != null)
        {
            messagePanel.SetActive(true);
        }

        // Zet de tekst in het panel
        if (messageText != null)
        {
            messageText.text = "Red alle slachtoffers uit het brandende huis!";
        }

        // Verberg het panel na een bepaalde tijd (bijvoorbeeld 3 seconden)
        StartCoroutine(HideMessageAfterDelay(5f));
    }

    private IEnumerator HideMessageAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);  // Wacht de aangegeven tijd
        if (messagePanel != null)
        {
            messagePanel.SetActive(false);  // Zet het panel uit
        }
    }
}
