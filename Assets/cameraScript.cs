using UnityEngine;

public class cameraScript : MonoBehaviour
{
    public Transform player; // Reference to the player
    public float rotationSpeed = 5f; // Speed of manual camera rotation
    public float autoCenterSpeed = 2f; // Speed at which the camera auto-centers behind the player
    public float height = 2f; // Camera height above the player
    public float distance = 5f; // Distance behind the player
    public float maxPitch = 30f, minPitch = -30f; // Vertical rotation limits

    private float currentRotation = 0f; // Horizontal rotation
    private float currentPitch = 0f; // Vertical rotation
    Rigidbody rb;

    void Start()
    {
        // Lock and hide the cursor
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        rb = player.GetComponentInParent<Rigidbody>();
    }

    void Update()
    {
        // Get mouse input
        float horizontalInput = Input.GetAxis("Mouse X") * rotationSpeed;
        float verticalInput = -Input.GetAxis("Mouse Y") * rotationSpeed;

        // Manual rotation based on mouse input
        currentRotation += horizontalInput;
        currentPitch += verticalInput;

        // Clamp the vertical rotation (pitch)
        currentPitch = Mathf.Clamp(currentPitch, minPitch, maxPitch);

        // Auto-center the camera when there is no horizontal input
        if (Mathf.Abs(horizontalInput) < 0.1f && rb.linearVelocity.magnitude > 0.1)
        {
            float targetRotation = player.eulerAngles.y; // Align camera with player's rotation
            currentRotation = Mathf.LerpAngle(currentRotation, targetRotation, autoCenterSpeed * Time.deltaTime);
        }

        // Calculate the desired camera rotation and position
        Quaternion rotation = Quaternion.Euler(currentPitch, currentRotation, 0);
        Vector3 offset = new Vector3(0, height, -distance);
        transform.position = player.position + rotation * offset;

        // Make the camera look at the player
        transform.LookAt(player.position + Vector3.up * height);
    }
}
