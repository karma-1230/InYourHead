using UnityEngine;

public class MouseLook : MonoBehaviour
{
    [Header("Sensitivity Settings")]
    public float mouseSensitivity = 100f;

    [Header("References")]
    public Transform playerBody; // Drag 'Player_Root' here in Inspector

    private float xRotation = 0f;

    void Start()
    {
        // Lock and hide cursor in game window
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        // Vertical tilt (Camera only)
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f); // Prevents flipping upside down
        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        // Horizontal turn (Rotates entire root container)
        playerBody.Rotate(Vector3.up * mouseX);
    }
}