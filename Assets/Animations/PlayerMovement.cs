using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float walkSpeed = 3.0f;
    public float sprintSpeed = 5.5f;
    public float crouchSpeed = 1.5f;
    public float gravity = -9.81f;

    [Header("Animation Settings")]
    public float animationDamping = 0.05f;
    public float inputDeadzone = 0.05f;

    [Header("Input Keys")]
    public KeyCode crouchKey = KeyCode.LeftControl;
    public KeyCode sprintKey = KeyCode.LeftShift;
    public KeyCode pistolKey = KeyCode.Alpha1;

    private CharacterController controller;
    private Animator anim;
    private Vector3 velocity;

    private bool isPistolDrawn = false;
    private bool isCrouchingToggle = false;

    void Start()
    {
        controller = GetComponent<CharacterController>();

        // Dynamically find the animator component on the child model
        anim = GetComponentInChildren<Animator>();

        if (anim == null)
        {
            Debug.LogWarning("Animator missing from child model! Skip this warning if your character has no animations configured yet.");
        }

        velocity = Vector3.zero;

        if (anim != null) anim.applyRootMotion = false;
    }

    void Update()
    {
        // ---------------- ENVIRONMENT & GRAVITY ----------------
        bool isGrounded = controller.isGrounded;

        if (isGrounded && velocity.y < 0)
        {
            // Glues the player to slopes and steps, preventing hovering glitches
            velocity.y = -2.0f;
        }
        else
        {
            // Smoothly accelerate downwards when in mid-air
            velocity.y += gravity * Time.deltaTime;
        }

        // ---------------- INPUT GATHERING ----------------
        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");

        if (Input.GetKeyDown(crouchKey))
        {
            isCrouchingToggle = !isCrouchingToggle;
        }

        // Only allow sprinting if moving forward and not crouching
        bool isSprinting = Input.GetKey(sprintKey) && !isCrouchingToggle && (z > 0);

        if (Input.GetKeyDown(pistolKey))
        {
            isPistolDrawn = !isPistolDrawn;
        }

        // ---------------- SPEED LOGIC ----------------
        float currentSpeed = walkSpeed;
        if (isCrouchingToggle)
        {
            currentSpeed = crouchSpeed;
        }
        else if (isSprinting)
        {
            currentSpeed = sprintSpeed;
        }

        // Calculate direction vectors relative to the direction the player camera faces
        Vector3 moveDirection = (transform.right * x) + (transform.forward * z);

        // Prevent diagonal movement speed inflation (running faster diagonally)
        if (moveDirection.magnitude > 1f)
            moveDirection.Normalize();

        // ---------------- COMBINE & APPLY PHYSICS ----------------
        // 1. Calculate horizontal velocity
        Vector3 finalMovement = moveDirection * currentSpeed;

        // 2. Inject vertical gravity calculations into the final movement vector
        finalMovement.y = velocity.y;

        // 3. Move the character controller using a single consolidated vector
        controller.Move(finalMovement * Time.deltaTime);

        // ---------------- ANIMATION BLENDING ----------------
        bool isMovingKeysPressed = (Mathf.Abs(x) > inputDeadzone || Mathf.Abs(z) > inputDeadzone);

        float animationSpeedTarget = 0f;
        if (isMovingKeysPressed)
        {
            if (isSprinting) animationSpeedTarget = 2.0f;
            else animationSpeedTarget = 1.0f;
        }

        if (anim != null)
        {
            anim.SetFloat("Speed", animationSpeedTarget, animationDamping, Time.deltaTime);
            anim.SetBool("Crouch", isCrouchingToggle);
            anim.SetBool("Pistol", isPistolDrawn);

            // Pass axis vectors cleanly for 2D blend trees
            anim.SetFloat("Horizontal", x, animationDamping, Time.deltaTime);
            anim.SetFloat("Vertical", z, animationDamping, Time.deltaTime);
        }
        // Forces the character mesh container to stay anchored at the base of the capsule
        if (anim != null)
        {
            anim.transform.localPosition = Vector3.zero;
        }

    }

}