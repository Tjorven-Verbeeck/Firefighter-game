using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    public float speed = 5.0f;

    void Update()
    {
        // Get input for horizontal and vertical axis
        float horizontal = Input.GetAxis("Horizontal"); // A/D or Left/Right arrow keys
        float vertical = Input.GetAxis("Vertical"); // W/S or Up/Down arrow keys

        // Create a direction vector based on input
        Vector3 direction = new Vector3(horizontal, 0, vertical).normalized;

        // Move the camera
        transform.Translate(direction * speed * Time.deltaTime, Space.Self);
    }
}
