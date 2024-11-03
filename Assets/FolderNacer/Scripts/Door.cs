using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Door : MonoBehaviour
{
    public bool IsOpen = false;
    [SerializeField]
    private bool IsRotatingDoor = true;
    [SerializeField]
    private float Speed = 1f;

    [Header("Rotation Configs")]
    [SerializeField]
    private float RotationAmount = 90f;
    [SerializeField]
    private float ForwardDirection = 0;

    [Header("Sliding Configs")]
    [SerializeField]
    private Vector3 SlideDirection = Vector3.back;
    [SerializeField]
    private float SlideAmount = 1.9f;

    [Header("Progress Bar Config")]
    [SerializeField]
    private Slider ProgressBar; // Voeg een referentie naar de slider toe via de Inspector
    [SerializeField]
    private float OpenDelay = 3f; // Tijd die de progress bar toont (3 seconden)

    private Vector3 StartRotation;
    private Vector3 StartPosition;
    private Vector3 Forward;
    private Coroutine AnimationCoroutine;

    private void Awake()
    {
        StartRotation = transform.rotation.eulerAngles;
        Forward = transform.right;
        StartPosition = transform.position;

        // Zorg ervoor dat de progress bar eerst onzichtbaar is
        if (ProgressBar != null)
        {
            ProgressBar.gameObject.SetActive(false);
            ProgressBar.value = 0;
        }
    }

    public void Open(Vector3 UserPosition)
    {
        if (!IsOpen)
        {
            if (AnimationCoroutine != null)
            {
                StopCoroutine(AnimationCoroutine);
            }

            if (ProgressBar != null)
            {
                ProgressBar.gameObject.SetActive(true); // Toon de progress bar
                StartCoroutine(OpenWithProgressBar(UserPosition));
            }
            else
            {
                StartOpening(UserPosition);
            }
        }
    }

    private IEnumerator OpenWithProgressBar(Vector3 UserPosition)
    {
        float elapsedTime = 0f;

        while (elapsedTime < OpenDelay)
        {
            elapsedTime += Time.deltaTime;
            ProgressBar.value = elapsedTime / OpenDelay; // Update de waarde van de slider
            yield return null;
        }

        ProgressBar.gameObject.SetActive(false); // Verberg de progress bar als deze vol is
        StartOpening(UserPosition);
    }

    private void StartOpening(Vector3 UserPosition)
    {
        if (IsRotatingDoor)
        {
            float dot = Vector3.Dot(Forward, (UserPosition - transform.position).normalized);
            AnimationCoroutine = StartCoroutine(DoRotationOpen(dot));
        }
        else
        {
            AnimationCoroutine = StartCoroutine(DoSlidingOpen());
        }
    }

    private IEnumerator DoRotationOpen(float ForwardAmount)
    {
        Quaternion startRotation = transform.rotation;
        Quaternion endRotation = ForwardAmount >= ForwardDirection
            ? Quaternion.Euler(new Vector3(0, StartRotation.y - RotationAmount, 0))
            : Quaternion.Euler(new Vector3(0, StartRotation.y + RotationAmount, 0));

        IsOpen = true;

        float time = 0;
        while (time < 1)
        {
            transform.rotation = Quaternion.Slerp(startRotation, endRotation, time);
            yield return null;
            time += Time.deltaTime * Speed;
        }
    }

    private IEnumerator DoSlidingOpen()
    {
        Vector3 endPosition = StartPosition + SlideAmount * SlideDirection;
        Vector3 startPosition = transform.position;

        float time = 0;
        IsOpen = true;
        while (time < 1)
        {
            transform.position = Vector3.Lerp(startPosition, endPosition, time);
            yield return null;
            time += Time.deltaTime * Speed;
        }
    }

    public void Close()
    {
        if (IsOpen)
        {
            if (AnimationCoroutine != null)
            {
                StopCoroutine(AnimationCoroutine);
            }

            if (IsRotatingDoor)
            {
                AnimationCoroutine = StartCoroutine(DoRotationClose());
            }
            else
            {
                AnimationCoroutine = StartCoroutine(DoSlidingClose());
            }
        }
    }

    private IEnumerator DoRotationClose()
    {
        Quaternion startRotation = transform.rotation;
        Quaternion endRotation = Quaternion.Euler(StartRotation);

        IsOpen = false;

        float time = 0;
        while (time < 1)
        {
            transform.rotation = Quaternion.Slerp(startRotation, endRotation, time);
            yield return null;
            time += Time.deltaTime * Speed;
        }
    }

    private IEnumerator DoSlidingClose()
    {
        Vector3 endPosition = StartPosition;
        Vector3 startPosition = transform.position;
        float time = 0;

        IsOpen = false;

        while (time < 1)
        {
            transform.position = Vector3.Lerp(startPosition, endPosition, time);
            yield return null;
            time += Time.deltaTime * Speed;
        }
    }
}
