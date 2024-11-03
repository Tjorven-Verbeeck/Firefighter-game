using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerActions : MonoBehaviour
{
    [SerializeField] private TextMeshPro UseText;
    [SerializeField] private Transform Camera;
    [SerializeField] private float MaxUseDistance = 5f;
    [SerializeField] private LayerMask UseLayers;
    [SerializeField] private Slider progressBar;
    [SerializeField] private float openDelay = 3f;

    private bool isOpening = false;

    private void Start()
    {
        // Check of alle benodigde componenten zijn ingesteld
        if (UseText == null) Debug.LogError("UseText is not assigned.");
        if (Camera == null) Debug.LogError("Camera is not assigned.");
        if (progressBar == null)
        {
            Debug.LogError("ProgressBar is not assigned.");
        }
        else
        {
            progressBar.gameObject.SetActive(false);
            progressBar.value = 0;
        }
    }

    private void Update()
    {
        // Controleer of de speler op de "E"-toets drukt
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (Physics.Raycast(Camera.position, Camera.forward, out RaycastHit hit, MaxUseDistance, UseLayers))
            {
                if (hit.collider.TryGetComponent<Door>(out Door door))
                {
                    if (door.IsOpen)
                    {
                        door.Close();
                    }
                    else
                    {
                        StartCoroutine(TryOpenDoor(door));
                    }
                }
                else if (hit.collider.TryGetComponent<Window>(out Window window))
                {
                    if (window.IsOpen)
                    {
                        window.Close();
                    }
                    else
                    {
                        StartCoroutine(TryOpenWindow(window));

                        //window.ToggleWindow(); // Roep ToggleWindow aan zonder parameters

                    }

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

    private IEnumerator TryOpenDoor(Door door)
    {
        if (isOpening || progressBar == null) yield break;

        isOpening = true;
        progressBar.gameObject.SetActive(true);
        float elapsedTime = 0f;

        while (elapsedTime < openDelay)
        {
            elapsedTime += Time.deltaTime;
            progressBar.value = Mathf.Clamp01(elapsedTime / openDelay);
            yield return null;
        }

        if (door != null)
        {
            door.Open(transform.position);
        }

        progressBar.value = 0;
        progressBar.gameObject.SetActive(false);
        isOpening = false;
    }

    private IEnumerator TryOpenWindow(Window window)
    {
        if (isOpening) yield break;

        isOpening = true; // Zet de opening status naar true
        window.Open(); // Open het raam

        yield return null; // Wacht één frame

        isOpening = false; // Zet de opening status weer naar false
    }

}