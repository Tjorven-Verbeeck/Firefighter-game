using System.Collections;
using UnityEngine;

public class Window : MonoBehaviour
{
    public bool IsOpen = false; // Bepaalt of het raam open of gesloten is
    [SerializeField]
    private float Speed = 1f; // Snelheid van het openen/sluiten
    [SerializeField]
    private float RotationAmount = 90f; // De rotatiehoek als het raam omhoog gaat

    private Quaternion StartRotation;
    private Quaternion EndRotation;
    private Coroutine AnimationCoroutine;

    [SerializeField] private GameObject safeZone;

    private void Awake()
    {
        StartRotation = transform.rotation; // Start rotatie instellen
        EndRotation = Quaternion.Euler(StartRotation.eulerAngles + new Vector3(RotationAmount, 0, 0)); // Berekent de eindrotatie, dit opent het raam naar boven
    }

    public void ToggleWindow()
    {
    
        
            if (IsOpen)
            {
                Close();
            }
            else
            {
                Open();
            }
        
        
    }

    public void Open()
    {
        safeZone.SetActive(true);
        if (IsOpen)
        {
            return;
        }

        if (AnimationCoroutine != null)
        {
            StopCoroutine(AnimationCoroutine);
        }

        AnimationCoroutine = StartCoroutine(DoOpen());
        IsOpen = true;
    }

    private IEnumerator DoOpen()
    {
        float time = 0;
        while (time < 1)
        {
            transform.rotation = Quaternion.Slerp(StartRotation, EndRotation, time);
            yield return null;
            time += Time.deltaTime * Speed;
        }
    }

    public void Close()
    {
        safeZone.SetActive(false);
        if (!IsOpen) return;

        if (AnimationCoroutine != null)
        {
            StopCoroutine(AnimationCoroutine);
        }

        AnimationCoroutine = StartCoroutine(DoClose());
        IsOpen = false;
    }

    private IEnumerator DoClose()
    {
        float time = 0;
        while (time < 1)
        {
            transform.rotation = Quaternion.Slerp(EndRotation, StartRotation, time);
            yield return null;
            time += Time.deltaTime * Speed;
        }
    }
    /*Door door;
    private void Update()
    {
        // Controleer of de 'E' toets is ingedrukt
        
            if (Input.GetKeyDown(KeyCode.E))
            {
                ToggleWindow(); // Roep ToggleWindow aan
            }
        
        
        
    }*/
}
