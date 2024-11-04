/*using System.Collections;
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
    private Slider ProgressBar;
    [SerializeField]
    private float OpenDelay = 3f;

    [Header("Layer Config")]
    [SerializeField]
    private string closedLayer = "Objects";
    [SerializeField]
    private string openLayer = "Default";

    private Vector3 StartRotation;
    private Vector3 StartPosition;
    private Vector3 Forward;
    private Coroutine AnimationCoroutine;

    private void Awake()
    {
        StartRotation = transform.rotation.eulerAngles;
        Forward = transform.right;
        StartPosition = transform.position;

        if (ProgressBar != null)
        {
            ProgressBar.gameObject.SetActive(false);
            ProgressBar.value = 0;
        }

        gameObject.layer = IsOpen ? LayerMask.NameToLayer(openLayer) : LayerMask.NameToLayer(closedLayer);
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
                ProgressBar.gameObject.SetActive(true);
                StartCoroutine(OpenWithProgressBar(UserPosition));
            }
            else
            {
                StartOpening(UserPosition);
            }
            gameObject.layer = LayerMask.NameToLayer(openLayer);
        }
    }

    private IEnumerator OpenWithProgressBar(Vector3 UserPosition)
    {
        float elapsedTime = 0f;

        while (elapsedTime < OpenDelay)
        {
            elapsedTime += Time.deltaTime;
            ProgressBar.value = elapsedTime / OpenDelay;
            yield return null;
        }

        ProgressBar.gameObject.SetActive(false);
        StartOpening(UserPosition);
    }

    private void StartOpening(Vector3 UserPosition)
    {
        if (IsRotatingDoor)
        {
            float dot = Vector3.Dot(Forward, (UserPosition - transform.position).normalized);
            AnimationCoroutine = StartCoroutine(RotateOpen(dot));
        }
        else
        {
            AnimationCoroutine = StartCoroutine(SlideOpen());
        }
    }

    private IEnumerator RotateOpen(float ForwardAmount)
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

    private IEnumerator SlideOpen()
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
                AnimationCoroutine = StartCoroutine(RotateClose());
            }
            else
            {
                AnimationCoroutine = StartCoroutine(SlideClose());
            }

            gameObject.layer = LayerMask.NameToLayer(closedLayer);
        }
    }

    private IEnumerator RotateClose()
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

    private IEnumerator SlideClose()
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
*/