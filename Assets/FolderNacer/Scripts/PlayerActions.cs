using System.Collections;
using TMPro;
using UnityEngine;

public class PlayerActions : MonoBehaviour
{
    [SerializeField] private TextMeshPro UseText;
    [SerializeField] private Transform Camera;
    [SerializeField] private float MaxUseDistance = 5f;
    [SerializeField] private LayerMask UseLayers;

    private bool isInteracting = false;

    private void Start()
    {
        // Check of alle benodigde componenten zijn ingesteld
        if (UseText == null) Debug.LogError("UseText is not assigned.");
        if (Camera == null) Debug.LogError("Camera is not assigned.");
    }

    private void Update()
    {
        // Controleer of de speler op de "E"-toets drukt
        if (Input.GetKeyDown(KeyCode.E) && !isInteracting)
        {
            if (Physics.Raycast(Camera.position, Camera.forward, out RaycastHit hit, MaxUseDistance, UseLayers))
            {
                if (hit.collider.TryGetComponent<Door>(out Door door))
                {
                    StartCoroutine(ToggleDoor(door));
                }
                else if (hit.collider.TryGetComponent<Window>(out Window window))
                {
                    StartCoroutine(ToggleWindow(window));
                }
            }
        }

        UpdateUseText();
    }

    private void UpdateUseText()
    {
        if (Physics.Raycast(Camera.position, Camera.forward, out RaycastHit hit, MaxUseDistance, UseLayers))
        {
            if (hit.collider.TryGetComponent<Door>(out Door door))
            {
                UseText.SetText(door.IsOpen ? "Close \"E\"" : "Open \"E\"");
                ShowTextOnHitPoint(hit);
            }
            else if (hit.collider.TryGetComponent<Window>(out Window window))
            {
                UseText.SetText("Toggle Window \"E\"");
                ShowTextOnHitPoint(hit);
            }
        }
        else
        {
            UseText.gameObject.SetActive(false);
        }
    }

    private void ShowTextOnHitPoint(RaycastHit hit)
    {
        UseText.gameObject.SetActive(true);
        UseText.transform.position = hit.point - (hit.point - Camera.position).normalized * 0.3f;
        UseText.transform.rotation = Quaternion.LookRotation((hit.point - Camera.position).normalized);
    }

    private IEnumerator ToggleDoor(Door door)
    {
        // Blokkeer interactie tijdens het openen/sluiten
        isInteracting = true;

        // Wissel de deurstatus
        if (door.IsOpen)
        {
            door.Close();
        }
        else
        {
            door.Open(transform.position);
        }

        // Wacht kort voordat interactie opnieuw mogelijk is
        yield return new WaitForSeconds(0.1f); // Pas aan als je meer tijd nodig hebt

        // Reset interactie flag
        isInteracting = false;
    }

    private IEnumerator ToggleWindow(Window window)
    {
        isInteracting = true;

        if (window.IsOpen)
        {
            window.Close();
        }
        else
        {
            window.Open();
        }

        yield return new WaitForSeconds(0.1f);

        isInteracting = false;
    }
}
