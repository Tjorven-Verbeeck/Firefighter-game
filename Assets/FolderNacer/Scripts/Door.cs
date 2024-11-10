using System.Collections;
using UnityEngine;

public class Door : MonoBehaviour
{
    public bool IsOpen = false;
    [SerializeField] private bool IsRotatingDoor = true;
    [SerializeField] private float Speed = 1f;

    [Header("Rotation Configs")]
    [SerializeField] private float RotationAmount = 90f;
    [SerializeField] private float ForwardDirection = 0;

    private Vector3 StartRotation;
    private Vector3 Forward;
    private Coroutine AnimationCoroutine;

    private void Awake()
    {
        StartRotation = transform.rotation.eulerAngles;
        Forward = transform.right;
    }

    public void Open(Vector3 UserPosition)
    {
        if (!IsOpen)
        {
            if (AnimationCoroutine != null)
            {
                StopCoroutine(AnimationCoroutine);
            }
            StartOpening(UserPosition);
        }
    }

    private void StartOpening(Vector3 UserPosition)
    {
        if (IsRotatingDoor)
        {
            float dot = Vector3.Dot(Forward, (UserPosition - transform.position).normalized);
            AnimationCoroutine = StartCoroutine(DoRotationOpen(dot));
        }
    }

    private IEnumerator DoRotationOpen(float ForwardAmount)
    {
        Quaternion startRotation = transform.rotation;
        Quaternion endRotation = ForwardAmount >= ForwardDirection
            ? Quaternion.Euler(new Vector3(0, StartRotation.y - RotationAmount, 0))
            : Quaternion.Euler(new Vector3(0, StartRotation.y + RotationAmount, 0));

        float time = 0;
        while (time < 1)
        {
            transform.rotation = Quaternion.Slerp(startRotation, endRotation, time);
            time += Time.deltaTime * Speed;
            yield return null;
        }

        // Zorg ervoor dat de status wordt bijgewerkt na voltooiing
        transform.rotation = endRotation;
        IsOpen = true;
        AnimationCoroutine = null;
    }

    public void Close()
    {
        if (IsOpen)
        {
            if (AnimationCoroutine != null)
            {
                StopCoroutine(AnimationCoroutine);
            }
            StartClosing();
        }
    }

    private void StartClosing()
    {
        if (IsRotatingDoor)
        {
            AnimationCoroutine = StartCoroutine(DoRotationClose());
        }
    }

    private IEnumerator DoRotationClose()
    {
        Quaternion startRotation = transform.rotation;
        Quaternion endRotation = Quaternion.Euler(StartRotation);

        float time = 0;
        while (time < 1)
        {
            transform.rotation = Quaternion.Slerp(startRotation, endRotation, time);
            time += Time.deltaTime * Speed;
            yield return null;
        }

        // Update de status na sluiten
        transform.rotation = endRotation;
        IsOpen = false;
        AnimationCoroutine = null;
    }
}
