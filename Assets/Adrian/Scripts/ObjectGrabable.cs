using UnityEngine;

public class ObjectGrabable : MonoBehaviour
{
    // go into prefab mode and add to all (difficult with fbx file) or add manually
    private Rigidbody objectRigidbody;
    private Transform objectGrabPointTransform;
    private Collider objectCollider; // Add this for the collider
    // Reference to the PlayerMovement script
    private PlayerMovement playerMovement;
    // Define the fixed rotation you want (50 degrees on X-axis)
    private readonly Quaternion fixedGrabRotation = Quaternion.Euler(50f, 0f, 0f);
    private void Awake()
    {
        objectRigidbody = GetComponent<Rigidbody>();
        objectCollider = GetComponent<Collider>(); // Get the collider

        // Find the player GameObject and get the PlayerMovement component
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            playerMovement = player.GetComponent<PlayerMovement>(); // Reference the PlayerMovement script
        }
    }
    public void Grab(Transform objectGrabPointTransform)
    {
        this.objectGrabPointTransform = objectGrabPointTransform;

        // Disable physics and collisions
        objectRigidbody.isKinematic = true;
        objectCollider.enabled = false; // Disable the collider to prevent pushing
        objectRigidbody.useGravity = false;
        objectRigidbody.mass = 0f;

        // Halve the player's movement speed
        if (playerMovement != null)
        {
            playerMovement.moveSpeed = 2.5f; // Halve the speed
        }
    }
    
    public void Drop()
    {
        this.objectGrabPointTransform = null;
        objectRigidbody.useGravity = true;
        objectCollider.enabled = true;
        objectRigidbody.mass = 5f;
        objectRigidbody.isKinematic = false;

        // Reset the object's rotation to (0, currentY, currentZ)
        Vector3 currentRotation = objectRigidbody.rotation.eulerAngles;
        objectRigidbody.MoveRotation(Quaternion.Euler(0f, currentRotation.y, currentRotation.z));
        // Reset angular velocity to prevent spinning
        objectRigidbody.angularVelocity = Vector3.zero;
        // Optionally, set some drag to slow down any residual motion
        objectRigidbody.linearDamping = 1f; // Adjust the drag value to slow down the spinning
        objectRigidbody.angularDamping = 1f; // Set angular drag to stabilize rotation
        //update speed
        playerMovement.moveSpeed = 4f;
        // Get the player's forward direction
        Transform playerTransform = GameObject.FindGameObjectWithTag("Player").transform;

        // Calculate the drop position in front of the player
        Vector3 dropOffset = playerTransform.forward * 1.5f; // Adjust this distance as needed

        // Set the dropped position directly in front of the player
        objectRigidbody.position = playerTransform.position + dropOffset; // Position the character directly in front of the player

    }
    private void FixedUpdate()
    {
        if (objectGrabPointTransform != null)
        {
            float lerpSpeed = 10f;
            Vector3 newPosition = Vector3.Lerp(transform.position, objectGrabPointTransform.position, Time.deltaTime * lerpSpeed);
            objectRigidbody.MovePosition(newPosition);
            // Apply a fixed rotation to simulate it lying on the shoulder
            Quaternion targetRotation = objectGrabPointTransform.rotation * fixedGrabRotation;
            objectRigidbody.MoveRotation(targetRotation);
        }
    }
}
