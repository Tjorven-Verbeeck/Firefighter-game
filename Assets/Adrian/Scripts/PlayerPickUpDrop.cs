using UnityEngine;

public class PlayerPickUpDropTutorial : MonoBehaviour
{

    [SerializeField] private Transform playerCameraTransform;
    [SerializeField] private Transform objectGrabPointTransform;
    [SerializeField] private LayerMask pickUplayerMask;

    private ObjectGrabable objectGrabable;
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            if (objectGrabable == null)
            {
                //not carryinng object, try to grab

                float pickUpDistance = 0.5f;
                if (Physics.Raycast(playerCameraTransform.position, playerCameraTransform.forward, out RaycastHit raycastHit, pickUpDistance, pickUplayerMask))
                {
                    Debug.Log(raycastHit.transform);
                    if (raycastHit.transform.TryGetComponent(out objectGrabable))
                    {
                        objectGrabable.Grab(objectGrabPointTransform);
                    }
                }
            }
            else
            {
                //currently carrying
                objectGrabable.Drop();
                objectGrabable = null;  
            }
        }
    }
}
