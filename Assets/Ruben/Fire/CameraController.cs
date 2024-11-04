using UnityEngine;

[RequireComponent(typeof(Camera))]
public class CameraSpectator : MonoBehaviour
{
    public float moveSpeed = 5f;          // Speed of movement
    public float mouseSensitivity = 2f;   // Speed of rotation
    public bool invertMouse = false;      // Option to invert mouse Y axis

    private void Update()
    {
        // WASD for horizontal movement
        float horizontal = Input.GetAxis("Horizontal");  // A and D
        float vertical = Input.GetAxis("Vertical");      // W and S
        Vector3 moveDirection = new Vector3(horizontal, 0, vertical).normalized;

        // Apply movement in the camera's forward and right directions
        transform.Translate(moveDirection * moveSpeed * Time.deltaTime);

        // Space for upward movement, Left Control for downward movement
        if (Input.GetKey(KeyCode.Space))
            transform.Translate(Vector3.up * moveSpeed * Time.deltaTime);
        if (Input.GetKey(KeyCode.LeftControl))
            transform.Translate(Vector3.down * moveSpeed * Time.deltaTime);

        // Mouse movement for looking around
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * (invertMouse ? 1 : -1);

        // Apply rotation based on mouse movement
        transform.Rotate(mouseY, mouseX, 0);

        // Lock roll rotation to zero
        transform.localEulerAngles = new Vector3(transform.localEulerAngles.x, transform.localEulerAngles.y, 0);
    }
}
