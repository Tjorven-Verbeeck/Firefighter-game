using UnityEngine;

public class PlayerPickUpDropTutorial1 : MonoBehaviour
{
    [SerializeField] private Transform playerCameraTransform;
    [SerializeField] private Transform objectGrabPointTransform;
    [SerializeField] private LayerMask pickUplayerMask;
    [SerializeField] private Transform safeZoneTransform;  // Verwijzing naar de safezone
    [SerializeField] private Transform safeZoneTransform1;  // Verwijzing naar de safezone


    private ObjectGrabable objectGrabable;
    public bool isObjectPickedUp = false; // Boolean om bij te houden of het object opgepakt is
    private bool isInSafeZone = false;    // Bijhouden of de persoon in de safezone is

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            if (objectGrabable == null)
            {
                // Niet het object dragen, probeer op te pakken
                float pickUpDistance = 0.5f;
                if (Physics.Raycast(playerCameraTransform.position, playerCameraTransform.forward, out RaycastHit raycastHit, pickUpDistance, pickUplayerMask))
                {
                    if (raycastHit.transform.TryGetComponent(out objectGrabable))
                    {
                        objectGrabable.Grab(objectGrabPointTransform);
                        isObjectPickedUp = true;  // Markeer dat het object is opgepakt
                    }
                }
            }
            else
            {
                // Object wordt momenteel vastgehouden, laat het vallen
                objectGrabable.Drop();
                objectGrabable = null;
                isObjectPickedUp = false;  // Markeer dat het object niet meer vastgehouden wordt
            }
        }

        // Controleer of de opgepakte persoon in de safezone is
        if (isObjectPickedUp && !isInSafeZone && safeZoneTransform != null && safeZoneTransform1 != null)
        {
            if (Vector3.Distance(transform.position, safeZoneTransform.position) < 2f)  // Als de speler dicht bij de safezone is
            {
                isInSafeZone = true;
                Debug.Log("Persoon is in de eerste safezone.");
            }
            else if (Vector3.Distance(transform.position, safeZoneTransform1.position) < 2f)
            {
                isInSafeZone = true;
                Debug.Log("Persoon is in de tweede safezone.");
            }
        }
    }

    public bool IsInSafeZone()
    {
        return isInSafeZone;
    }


}
