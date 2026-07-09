using UnityEngine;

public class HeadBob : MonoBehaviour
{
    [Header("Transform Setup")]
    [Tooltip("The character controller or player movement root.")]
    public CharacterController playerController;

    [Header("Bobbing Settings")]
    public float walkingBobSpeed = 14f;
    public float bobXAmount = 0.05f; // Horizontal shift
    public float bobYAmount = 0.05f; // Vertical shift

    // Internal trackers
    private float timer = 0f;
    private Vector3 originalLocalPosition;

    void Start()
    {
        // Remember where the camera starts relative to the player's head height
        originalLocalPosition = transform.localPosition;

        // Automatically find the CharacterController if not assigned manually
        if (playerController == null && transform.parent != null)
        {
            playerController = transform.parent.GetComponent<CharacterController>();
        }
    }

    void Update()
    {
        if (playerController == null) return;

        // Check horizontal movement speed (ignoring vertical falling/jumping velocity)
        Vector3 horizontalVelocity = new Vector3(playerController.velocity.x, 0, playerController.velocity.z);
        float speed = horizontalVelocity.magnitude;

        // If the player is moving on the ground, advance the wave timer
        if (speed > 0.1f && playerController.isGrounded)
        {
            // Advance the timer relative to the movement speed
            timer += Time.deltaTime * walkingBobSpeed;

            // Calculate new local positions using Sin and Cos waves
            float newX = originalLocalPosition.x + Mathf.Cos(timer / 2) * bobXAmount;
            float newY = originalLocalPosition.y + Mathf.Sin(timer) * bobYAmount;

            transform.localPosition = new Vector3(newX, newY, originalLocalPosition.z);
        }
        else
        {
            // Smoothly return the camera back to the resting head center when stopped
            timer = 0f;
            transform.localPosition = Vector3.Lerp(transform.localPosition, originalLocalPosition, Time.deltaTime * 8f);
        }
    }
}