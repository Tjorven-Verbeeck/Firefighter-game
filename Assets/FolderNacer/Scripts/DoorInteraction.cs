using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class DoorInteraction : MonoBehaviour
{
    [SerializeField]
    private Slider progressBar; // Referentie naar de slider die de progress bar is
    [SerializeField]
    private float openDelay = 3f; // Tijd in seconden voordat de deur opent

    private bool isOpening = false; // Controleert of de deur momenteel opent

    private void Start()
    {
        // Zorg ervoor dat de progress bar niet zichtbaar is bij het begin
        if (progressBar != null)
        {
            progressBar.gameObject.SetActive(false);
            progressBar.value = 0;
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            TryOpenDoor();
        }
    }

    private void TryOpenDoor()
    {
        // Start alleen als de deur niet al opent
        if (!isOpening)
        {
            StartCoroutine(OpenDoor());
        }
    }

    private IEnumerator OpenDoor()
    {
        isOpening = true;
        progressBar.gameObject.SetActive(true); // Maak de progress bar zichtbaar

        float elapsedTime = 0f;

        // Vul de progress bar gedurende de open tijd
        while (elapsedTime < openDelay)
        {
            elapsedTime += Time.deltaTime;
            progressBar.value = Mathf.Clamp01(elapsedTime / openDelay); // Update de slider waarde
            yield return null; // Wacht tot de volgende frame
        }
        

        // Reset de progress bar
        progressBar.value = 0;
        progressBar.gameObject.SetActive(false); // Verberg de progress bar
        isOpening = false; // De deur kan nu opnieuw worden geopend
    }
}
