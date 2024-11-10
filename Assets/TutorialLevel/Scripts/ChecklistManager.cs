using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class ChecklistManager : MonoBehaviour
{
    // Verwijzingen naar de UI-elementen
    public Toggle toggleMoveW;
    public Toggle toggleMoveA;
    public Toggle toggleMoveS;
    public Toggle toggleMoveD;
    public Toggle toggleOpen;

    public TextMeshProUGUI completionText;

    // Booleans om te tracken of acties voltooid zijn
    private bool movedW = false;
    private bool movedA = false;
    private bool movedS = false;
    private bool movedD = false;
    private bool opened = false;

    // Publieke referenties naar de deur
    public Door door;

    public GameObject secondChecklistPanel;

    void Start()
    {
        // Zet het voltooide bericht onzichtbaar aan het begin
        if (completionText != null)
        {
            completionText.gameObject.SetActive(false);
        }

        // Zorg ervoor dat de tweede checklist verborgen is bij start
        if (secondChecklistPanel != null)
        {
            secondChecklistPanel.SetActive(false);
        }
    }

    void Update()
    {
        // Controleer bewegingen en acties
        if (Input.GetKeyDown(KeyCode.W) && !movedW)
        {
            movedW = true;
            toggleMoveW.isOn = true;
        }
        if (Input.GetKeyDown(KeyCode.A) && !movedA)
        {
            movedA = true;
            toggleMoveA.isOn = true;
        }
        if (Input.GetKeyDown(KeyCode.S) && !movedS)
        {
            movedS = true;
            toggleMoveS.isOn = true;
        }
        if (Input.GetKeyDown(KeyCode.D) && !movedD)
        {
            movedD = true;
            toggleMoveD.isOn = true;
        }

        // Controleer de status van de deur en update de checklist
        if (door != null && door.IsOpen && !opened)
        {
            opened = true;
            toggleOpen.isOn = true;
            Debug.Log("De deur is geopend. Vinkje toegevoegd voor deur.");
        }

        // Controleer of alle acties zijn voltooid
        if (movedW && movedA && movedS && movedD && opened)
        {
            ShowCompletionMessage();
        }
    }

    // Functie om het voltooiingsbericht te tonen
    void ShowCompletionMessage()
    {
        if (completionText != null)
        {
            completionText.gameObject.SetActive(true);
            completionText.text = "Completed!";
            StartCoroutine(HideChecklistAfterDelay());
        }
    }

    // Coroutine om de checklist te verbergen na 5 seconden
    private IEnumerator HideChecklistAfterDelay()
    {
        yield return new WaitForSeconds(2f); // Wacht 5 seconden

        // Verberg de voltooiingsmelding volledig
        if (completionText != null)
        {
            completionText.gameObject.SetActive(false);  // Maak het tekstobject inactief
        }

        // Verberg de hele eerste checklist door de checklist UI volledig uit te schakelen
        var checklistParent = toggleMoveW.transform.parent.gameObject;
        checklistParent.SetActive(false); // Zet het gehele checklist-panel inactief

        // Zet de tweede checklist actief
        if (secondChecklistPanel != null)
        {
            secondChecklistPanel.SetActive(true);
        }
    }
}
