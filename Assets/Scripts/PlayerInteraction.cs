//////////using UnityEngine;

//////////public class PlayerInteraction : MonoBehaviour
//////////{
//////////    [Header("Interaction Settings")]
//////////    public Transform playerCamera; // Drag 'Main Camera' here
//////////    public float interactionDistance = 3.0f;
//////////    public KeyCode interactKey = KeyCode.E;

//////////    [Header("Premium Asset Integration")]
//////////    public GameObject handFlashlightModel;        // Drag 'HandFlashlight' child here
//////////    public ElectricTorchOnOff torchScriptComponent; // Drag 'HandFlashlight' here too

//////////    // Tracks current looked-at object across frames to prevent repetitive UI calls
//////////    private Interactable currentInteractableTarget;

//////////    void Start()
//////////    {
//////////        // Safe reset: ensure flashlight is completely sleeping on spawn
//////////        if (handFlashlightModel != null) handFlashlightModel.SetActive(false);
//////////        if (torchScriptComponent != null) torchScriptComponent.enabled = false;
//////////    }

//////////    void Update()
//////////    {
//////////        // 1. DYNAMIC LOOK CHECK: Scan what the player's crosshair is aiming at every single frame
//////////        CheckForInteractableUI();

//////////        // 2. INPUT CHECK: Handle the physical interaction button press
//////////        if (Input.GetKeyDown(interactKey))
//////////        {
//////////            TryInteract();
//////////        }
//////////    }

//////////    void CheckForInteractableUI()
//////////    {
//////////        if (playerCamera == null) return;

//////////        RaycastHit hit;
//////////        // Shoots an interaction laser forward out of the camera center
//////////        if (Physics.Raycast(playerCamera.position, playerCamera.forward, out hit, interactionDistance))
//////////        {
//////////            Interactable interactable = hit.collider.GetComponent<Interactable>();

//////////            if (interactable != null)
//////////            {
//////////                // If we spun our head to look at a completely new object, safely turn off the old prompt first
//////////                if (currentInteractableTarget != null && currentInteractableTarget != interactable)
//////////                {
//////////                    currentInteractableTarget.HidePrompt();
//////////                }

//////////                // Update our tracker reference and turn on its unique floating world text layout
//////////                currentInteractableTarget = interactable;
//////////                currentInteractableTarget.ShowPrompt();
//////////            }
//////////            else
//////////            {
//////////                // We hit a collider, but it doesn't have an Interactable component script
//////////                ClearCurrentTarget();
//////////            }
//////////        }
//////////        else
//////////        {
//////////            // The laser raycast hit completely empty open space
//////////            ClearCurrentTarget();
//////////        }
//////////    }

//////////    void TryInteract()
//////////    {
//////////        if (playerCamera == null) return;

//////////        RaycastHit hit;
//////////        if (Physics.Raycast(playerCamera.position, playerCamera.forward, out hit, interactionDistance))
//////////        {
//////////            Interactable interactable = hit.collider.GetComponent<Interactable>();
//////////            if (interactable != null)
//////////            {
//////////                interactable.Interact(gameObject); // Sends this player object reference to the item
//////////            }
//////////        }
//////////    }

//////////    void ClearCurrentTarget()
//////////    {
//////////        if (currentInteractableTarget != null)
//////////        {
//////////            currentInteractableTarget.HidePrompt();
//////////            currentInteractableTarget = null;
//////////        }
//////////    }

//////////    // Called automatically by the floor pickup item when interacted with
//////////    public void EquipFlashlight()
//////////    {
//////////        if (handFlashlightModel != null) handFlashlightModel.SetActive(true);
//////////        if (torchScriptComponent != null) torchScriptComponent.enabled = true; // Wakes up your asset code!

//////////        Debug.Log("Flashlight picked up! You can now use your asset's custom key bind (Default: F).");
//////////    }
//////////}
////////using UnityEngine;

////////public class PlayerInteraction : MonoBehaviour
////////{
////////    private PlayerInventory inventory;

////////    [Header("Interaction Settings")]
////////    public Transform playerCamera; // Drag 'Main Camera' here. Fallback defaults to Camera.main
////////    public float interactionDistance = 3.0f;
////////    public KeyCode interactKey = KeyCode.E;

////////    [Range(-1f, 1f)]
////////    [Tooltip("0.0 means a full 180-degree field of view ahead of you. 0.7-0.9 requires looking closer at the object.")]
////////    public float viewAngleThreshold = 0.0f;

////////    [Header("Premium Asset Integration")]
////////    public GameObject handFlashlightModel;        // Drag 'HandFlashlight' child here
////////    public ElectricTorchOnOff torchScriptComponent; // Drag 'HandFlashlight' here too

////////    // Tracks current looked-at object across frames to prevent repetitive UI calls
////////    private Interactable currentInteractableTarget;

////////    void Start()
////////    {
////////        inventory = GetComponent<PlayerInventory>();

////////        // Fallback in case playerCamera wasn't assigned in the inspector
////////        if (playerCamera == null && Camera.main != null)
////////        {
////////            playerCamera = Camera.main.transform;
////////        }

////////        // Safe reset: ensure flashlight is completely sleeping on spawn
////////        if (handFlashlightModel != null) handFlashlightModel.SetActive(false);
////////        if (torchScriptComponent != null) torchScriptComponent.enabled = false;
////////    }

////////    void Update()
////////    {
////////        // 1. DYNAMIC LOOK CHECK: Scan what the player's crosshair is aiming at every single frame (for standard items)
////////        CheckForInteractableUI();

////////        // 2. INPUT CHECK: Handle the physical interaction button press
////////        if (Input.GetKeyDown(interactKey))
////////        {
////////            ExecuteInteraction();
////////        }
////////    }

////////    /// <summary>
////////    /// Shoots a raycast to handle standard dynamic crosshair UI popups.
////////    /// </summary>
////////    void CheckForInteractableUI()
////////    {
////////        if (playerCamera == null) return;

////////        RaycastHit hit;
////////        // Shoots an interaction laser forward out of the camera center
////////        if (Physics.Raycast(playerCamera.position, playerCamera.forward, out hit, interactionDistance))
////////        {
////////            Interactable interactable = hit.collider.GetComponent<Interactable>();

////////            if (interactable != null)
////////            {
////////                // If we spun our head to look at a completely new object, safely turn off the old prompt first
////////                if (currentInteractableTarget != null && currentInteractableTarget != interactable)
////////                {
////////                    currentInteractableTarget.HidePrompt();
////////                }

////////                // Update our tracker reference and turn on its unique floating world text layout
////////                currentInteractableTarget = interactable;
////////                currentInteractableTarget.ShowPrompt();
////////            }
////////            else
////////            {
////////                // We hit a collider, but it doesn't have an Interactable component script
////////                ClearCurrentTarget();
////////            }
////////        }
////////        else
////////        {
////////            // The laser raycast hit completely empty open space
////////            ClearCurrentTarget();
////////        }
////////    }

////////    /// <summary>
////////    /// Evaluates proximity/angle mechanics first for puzzles, falling back to standard raycast interaction.
////////    /// </summary>
////////    void ExecuteInteraction()
////////    {
////////        if (playerCamera == null) return;

////////        // --- 1. PROXIMITY & DOT PRODUCT CHECK (For Puzzles) ---
////////        // Modernized Unity 2023+ method to find active components in the scene without obsolete sorting parameters
////////        PuzzleTrigger[] allPuzzles = Object.FindObjectsByType<PuzzleTrigger>(FindObjectsInactive.Exclude);
////////        PuzzleTrigger bestPuzzleTarget = null;
////////        float closestDistance = interactionDistance;

////////        foreach (PuzzleTrigger puzzle in allPuzzles)
////////        {
////////            // Calculate vector from the player's camera to the puzzle object
////////            Vector3 directionToPuzzle = puzzle.transform.position - playerCamera.position;
////////            float distance = directionToPuzzle.magnitude;

////////            // Check if it's within your "nearness" bubble range
////////            if (distance <= closestDistance)
////////            {
////////                directionToPuzzle.Normalize();

////////                // Mathematical DOT PRODUCT check: Compares your camera direction with the puzzle direction
////////                float dotProduct = Vector3.Dot(playerCamera.forward, directionToPuzzle);

////////                // As long as the dot product is greater than the threshold, it is in view!
////////                if (dotProduct >= viewAngleThreshold)
////////                {
////////                    closestDistance = distance;
////////                    bestPuzzleTarget = puzzle;
////////                }
////////            }
////////        }

////////        // If we found a valid puzzle in front of us and within range, activate it!
////////        if (bestPuzzleTarget != null)
////////        {
////////            bestPuzzleTarget.Interact(inventory);
////////            return; // Exit out early since we processed our main interaction priority
////////        }

////////        // --- 2. FALLBACK RAYCAST CHECK (For standard items / flashlight pickup / legacy scripts) ---
////////        RaycastHit hit;
////////        if (Physics.Raycast(playerCamera.position, playerCamera.forward, out hit, interactionDistance))
////////        {
////////            // Check for standard Interactables (like the Flashlight floor item)
////////            Interactable interactable = hit.collider.GetComponent<Interactable>();
////////            if (interactable != null)
////////            {
////////                interactable.Interact(gameObject);
////////                return;
////////            }

////////            // Check for specific ItemPickups that require inventory passing
////////            ItemPickup pickup = hit.collider.GetComponent<ItemPickup>();
////////            if (pickup != null)
////////            {
////////                pickup.Interact(inventory);
////////                return;
////////            }
////////        }
////////    }

////////    void ClearCurrentTarget()
////////    {
////////        if (currentInteractableTarget != null)
////////        {
////////            currentInteractableTarget.HidePrompt();
////////            currentInteractableTarget = null;
////////        }
////////    }

////////    /// <summary>
////////    /// Called automatically by specific pickup items when interacted with.
////////    /// </summary>
////////    public void EquipFlashlight()
////////    {
////////        if (handFlashlightModel != null) handFlashlightModel.SetActive(true);
////////        if (torchScriptComponent != null) torchScriptComponent.enabled = true;

////////        Debug.Log("Flashlight picked up! You can now use your asset's custom key bind (Default: F).");
////////    }
////////}
//////using UnityEngine;

//////public class PlayerInteraction : MonoBehaviour
//////{
//////    private PlayerInventory inventory;

//////    [Header("Raycast Settings (Items, Doors, & Flashlights)")]
//////    public Transform playerCamera; // Drag 'Main Camera' here. Fallback defaults to Camera.main
//////    [Tooltip("How far away the player can look at and pick up items or open doors.")]
//////    public float itemPickupDistance = 5.0f; // Increased default from 3.0f to 5.0f!
//////    public KeyCode interactKey = KeyCode.E;

//////    [Header("Proximity Settings (Card Scanners & Puzzles)")]
//////    [Tooltip("How close the player needs to be to activate proximity puzzle elements.")]
//////    public float puzzleInteractionDistance = 3.0f;

//////    [Range(-1f, 1f)]
//////    [Tooltip("0.0 means a full 180-degree field of view ahead of you. 0.7-0.9 requires looking closer at the object.")]
//////    public float viewAngleThreshold = 0.0f;

//////    [Header("Premium Asset Integration")]
//////    public GameObject handFlashlightModel;        // Drag 'HandFlashlight' child here
//////    public ElectricTorchOnOff torchScriptComponent; // Drag 'HandFlashlight' here too

//////    // Tracks current looked-at object across frames to prevent repetitive UI calls
//////    private Interactable currentInteractableTarget;

//////    void Start()
//////    {
//////        inventory = GetComponent<PlayerInventory>();

//////        // Fallback in case playerCamera wasn't assigned in the inspector
//////        if (playerCamera == null && Camera.main != null)
//////        {
//////            playerCamera = Camera.main.transform;
//////        }

//////        // Safe reset: ensure flashlight is completely sleeping on spawn
//////        if (handFlashlightModel != null) handFlashlightModel.SetActive(false);
//////        if (torchScriptComponent != null) torchScriptComponent.enabled = false;
//////    }

//////    void Update()
//////    {
//////        // 1. DYNAMIC LOOK CHECK: Scan what the player's crosshair is aiming at every single frame
//////        CheckForInteractableUI();

//////        // 2. INPUT CHECK: Handle the physical interaction button press
//////        if (Input.GetKeyDown(interactKey))
//////        {
//////            ExecuteInteraction();
//////        }
//////    }

//////    /// <summary>
//////    /// Shoots a raycast to handle standard dynamic crosshair UI popups using the item pickup range.
//////    /// </summary>
//////    void CheckForInteractableUI()
//////    {
//////        if (playerCamera == null) return;

//////        RaycastHit hit;
//////        // Uses itemPickupDistance so your TextMeshPro prompts appear from further away too!
//////        if (Physics.Raycast(playerCamera.position, playerCamera.forward, out hit, itemPickupDistance))
//////        {
//////            Interactable interactable = hit.collider.GetComponent<Interactable>();

//////            if (interactable != null)
//////            {
//////                // If we spun our head to look at a completely new object, safely turn off the old prompt first
//////                if (currentInteractableTarget != null && currentInteractableTarget != interactable)
//////                {
//////                    currentInteractableTarget.HidePrompt();
//////                }

//////                // Update our tracker reference and turn on its unique floating world text layout
//////                currentInteractableTarget = interactable;
//////                currentInteractableTarget.ShowPrompt();
//////            }
//////            else
//////            {
//////                ClearCurrentTarget();
//////            }
//////        }
//////        else
//////        {
//////            ClearCurrentTarget();
//////        }
//////    }

//////    /// <summary>
//////    /// Evaluates proximity/angle mechanics first for puzzles, falling back to standard raycast interaction.
//////    /// </summary>
//////    void ExecuteInteraction()
//////    {
//////        if (playerCamera == null) return;

//////        // --- 1. PROXIMITY & DOT PRODUCT CHECK (For Puzzles) ---
//////        PuzzleTrigger[] allPuzzles = Object.FindObjectsByType<PuzzleTrigger>(FindObjectsInactive.Exclude);
//////        PuzzleTrigger bestPuzzleTarget = null;
//////        float closestDistance = puzzleInteractionDistance;

//////        foreach (PuzzleTrigger puzzle in allPuzzles)
//////        {
//////            Vector3 directionToPuzzle = puzzle.transform.position - playerCamera.position;
//////            float distance = directionToPuzzle.magnitude;

//////            if (distance <= closestDistance)
//////            {
//////                directionToPuzzle.Normalize();
//////                float dotProduct = Vector3.Dot(playerCamera.forward, directionToPuzzle);

//////                if (dotProduct >= viewAngleThreshold)
//////                {
//////                    closestDistance = distance;
//////                    bestPuzzleTarget = puzzle;
//////                }
//////            }
//////        }

//////        // If we found a valid puzzle in front of us and within range, activate it!
//////        if (bestPuzzleTarget != null)
//////        {
//////            bestPuzzleTarget.Interact(inventory);
//////            return;
//////        }

//////        // --- 2. FALLBACK RAYCAST CHECK (For your combined items / doors / flashlights) ---
//////        RaycastHit hit;
//////        if (Physics.Raycast(playerCamera.position, playerCamera.forward, out hit, itemPickupDistance))
//////        {
//////            Interactable interactable = hit.collider.GetComponent<Interactable>();
//////            if (interactable != null)
//////            {
//////                interactable.Interact(gameObject);
//////                return;
//////            }
//////        }
//////    }

//////    void ClearCurrentTarget()
//////    {
//////        if (currentInteractableTarget != null)
//////        {
//////            currentInteractableTarget.HidePrompt();
//////            currentInteractableTarget = null;
//////        }
//////    }

//////    public void EquipFlashlight()
//////    {
//////        if (handFlashlightModel != null) handFlashlightModel.SetActive(true);
//////        if (torchScriptComponent != null) torchScriptComponent.enabled = true;

//////        Debug.Log("Flashlight picked up! You can now use your asset's custom key bind (Default: F).");
//////    }
//////}
////using UnityEngine;
////using TMPro;

////public class PlayerInteraction : MonoBehaviour
////{
////    private PlayerInventory inventory;

////    [Header("Raycast Settings (Thick Capsule)")]
////    public Transform playerCamera;
////    public float interactionDistance = 5.0f;
////    [Tooltip("The thickness of the interaction beam. Higher numbers make it much easier to look at small items.")]
////    public float interactionRadius = 0.3f; // Forgiving volumetric width!
////    public KeyCode interactKey = KeyCode.E;

////    [Header("HUD Alert Screen Settings")]
////    public TextMeshProUGUI centerNotificationText;
////    public float messageDisplayDuration = 3.0f;
////    private float messageTimer = 0f;

////    private Interactable currentInteractableTarget;
////    private PuzzleTrigger currentPuzzleTarget;

////    void Start()
////    {
////        inventory = GetComponent<PlayerInventory>();

////        if (playerCamera == null && Camera.main != null)
////        {
////            playerCamera = Camera.main.transform;
////        }

////        if (centerNotificationText != null) centerNotificationText.gameObject.SetActive(false);
////        if (handFlashlightModel != null) handFlashlightModel.SetActive(false);
////        if (torchScriptComponent != null) torchScriptComponent.enabled = false;
////    }

////    [Header("Premium Asset Integration")]
////    public GameObject handFlashlightModel;
////    public ElectricTorchOnOff torchScriptComponent;

////    void Update()
////    {
////        CheckForInteractableUI();

////        if (centerNotificationText != null && centerNotificationText.gameObject.activeSelf)
////        {
////            messageTimer -= Time.deltaTime;
////            if (messageTimer <= 0f) centerNotificationText.gameObject.SetActive(false);
////        }

////        if (Input.GetKeyDown(interactKey))
////        {
////            ExecuteInteraction();
////        }
////    }

////    void CheckForInteractableUI()
////    {
////        if (playerCamera == null) return;

////        RaycastHit hit;
////        // Replaced flat Physics.Raycast with a volumetric Physics.SphereCast tube
////        if (Physics.SphereCast(playerCamera.position, interactionRadius, playerCamera.forward, out hit, interactionDistance))
////        {
////            Interactable interactable = hit.collider.GetComponent<Interactable>();
////            if (interactable != null)
////            {
////                if (currentInteractableTarget != null && currentInteractableTarget != interactable) currentInteractableTarget.HidePrompt();
////                ClearPuzzleLookTarget();

////                currentInteractableTarget = interactable;
////                currentInteractableTarget.ShowPrompt();
////                return;
////            }

////            PuzzleTrigger puzzle = hit.collider.GetComponent<PuzzleTrigger>();
////            if (puzzle != null)
////            {
////                if (currentPuzzleTarget != null && currentPuzzleTarget != puzzle) currentPuzzleTarget.HidePrompt();
////                ClearInteractableLookTarget();

////                currentPuzzleTarget = puzzle;
////                currentPuzzleTarget.ShowPrompt();
////                return;
////            }
////        }

////        ClearInteractableLookTarget();
////        ClearPuzzleLookTarget();
////    }

////    void ExecuteInteraction()
////    {
////        if (playerCamera == null) return;

////        RaycastHit hit;
////        // Match selection using the same forgiving thick thickness logic
////        if (Physics.SphereCast(playerCamera.position, interactionRadius, playerCamera.forward, out hit, interactionDistance))
////        {
////            Interactable interactable = hit.collider.GetComponent<Interactable>();
////            if (interactable != null)
////            {
////                interactable.Interact(gameObject);
////                return;
////            }

////            PuzzleTrigger puzzle = hit.collider.GetComponent<PuzzleTrigger>();
////            if (puzzle != null)
////            {
////                puzzle.Interact(inventory, this);
////                return;
////            }
////        }
////    }

////    public void ShowScreenMessage(string msg)
////    {
////        if (centerNotificationText == null) return;
////        centerNotificationText.text = msg;
////        centerNotificationText.gameObject.SetActive(true);
////        messageTimer = messageDisplayDuration;
////    }

////    void ClearInteractableLookTarget()
////    {
////        if (currentInteractableTarget != null)
////        {
////            currentInteractableTarget.HidePrompt();
////            currentInteractableTarget = null;
////        }
////    }

////    void ClearPuzzleLookTarget()
////    {
////        if (currentPuzzleTarget != null)
////        {
////            currentPuzzleTarget.HidePrompt();
////            currentPuzzleTarget = null;
////        }
////    }

////    public void EquipFlashlight()
////    {
////        if (handFlashlightModel != null) handFlashlightModel.SetActive(true);
////        if (torchScriptComponent != null) torchScriptComponent.enabled = true;
////    }
////}
//using UnityEngine;
//using TMPro;

//public class PlayerInteraction : MonoBehaviour
//{
//    private PlayerInventory inventory;

//    [Header("Raycast Settings (Thick Capsule)")]
//    public Transform playerCamera;
//    public float interactionDistance = 5.0f;
//    [Tooltip("The thickness of the interaction beam. Higher numbers make it much easier to look at small items.")]
//    public float interactionRadius = 0.3f;
//    public KeyCode interactKey = KeyCode.E;

//    [Header("HUD Alert Screen Settings")]
//    public TextMeshProUGUI centerNotificationText;
//    public float messageDisplayDuration = 3.0f;
//    private float messageTimer = 0f;

//    private Interactable currentInteractableTarget;
//    private PuzzleTrigger currentPuzzleTarget;

//    void Start()
//    {
//        inventory = GetComponent<PlayerInventory>();

//        if (playerCamera == null && Camera.main != null)
//        {
//            playerCamera = Camera.main.transform;
//        }

//        if (centerNotificationText != null) centerNotificationText.gameObject.SetActive(false);
//        if (handFlashlightModel != null) handFlashlightModel.SetActive(false);
//        if (torchScriptComponent != null) torchScriptComponent.enabled = false;
//    }

//    [Header("Premium Asset Integration")]
//    public GameObject handFlashlightModel;
//    public ElectricTorchOnOff torchScriptComponent;

//    void Update()
//    {
//        CheckForInteractableUI();

//        if (centerNotificationText != null && centerNotificationText.gameObject.activeSelf)
//        {
//            messageTimer -= Time.deltaTime;
//            if (messageTimer <= 0f) centerNotificationText.gameObject.SetActive(false);
//        }

//        if (Input.GetKeyDown(interactKey))
//        {
//            ExecuteInteraction();
//        }
//    }

//    void CheckForInteractableUI()
//    {
//        if (playerCamera == null) return;

//        RaycastHit hit;
//        if (Physics.SphereCast(playerCamera.position, interactionRadius, playerCamera.forward, out hit, interactionDistance))
//        {
//            // --- 1. ROBUST DETECT FOR INTERACTABLES (Cards, Pickups, Flashlight) ---
//            Interactable interactable = hit.collider.GetComponent<Interactable>();
//            if (interactable == null) interactable = hit.collider.GetComponentInParent<Interactable>();
//            if (interactable == null) interactable = hit.collider.GetComponentInChildren<Interactable>();

//            if (interactable != null)
//            {
//                if (currentInteractableTarget != null && currentInteractableTarget != interactable) currentInteractableTarget.HidePrompt();
//                ClearPuzzleLookTarget();

//                currentInteractableTarget = interactable;
//                currentInteractableTarget.ShowPrompt();
//                return;
//            }

//            // --- 2. ROBUST DETECT FOR PUZZLE TRIGGERS (Keypads, Locks) ---
//            PuzzleTrigger puzzle = hit.collider.GetComponent<PuzzleTrigger>();
//            if (puzzle == null) puzzle = hit.collider.GetComponentInParent<PuzzleTrigger>();
//            if (puzzle == null) puzzle = hit.collider.GetComponentInChildren<PuzzleTrigger>();

//            if (puzzle != null)
//            {
//                if (currentPuzzleTarget != null && currentPuzzleTarget != puzzle) currentPuzzleTarget.HidePrompt();
//                ClearInteractableLookTarget();

//                currentPuzzleTarget = puzzle;
//                currentPuzzleTarget.ShowPrompt();
//                return;
//            }
//        }

//        ClearInteractableLookTarget();
//        ClearPuzzleLookTarget();
//    }

//    void ExecuteInteraction()
//    {
//        if (playerCamera == null) return;

//        RaycastHit hit;
//        if (Physics.SphereCast(playerCamera.position, interactionRadius, playerCamera.forward, out hit, interactionDistance))
//        {
//            // Print out what we are actually hitting to the console for clear troubleshooting layout visualization
//            Debug.Log($"[Interaction Clicked] Hit object: {hit.collider.gameObject.name}");

//            // Extract items/cards
//            Interactable interactable = hit.collider.GetComponent<Interactable>();
//            if (interactable == null) interactable = hit.collider.GetComponentInParent<Interactable>();
//            if (interactable == null) interactable = hit.collider.GetComponentInChildren<Interactable>();

//            if (interactable != null)
//            {
//                interactable.Interact(gameObject);
//                return;
//            }

//            // Extract puzzles
//            PuzzleTrigger puzzle = hit.collider.GetComponent<PuzzleTrigger>();
//            if (puzzle == null) puzzle = hit.collider.GetComponentInParent<PuzzleTrigger>();
//            if (puzzle == null) puzzle = hit.collider.GetComponentInChildren<PuzzleTrigger>();

//            if (puzzle != null)
//            {
//                puzzle.Interact(inventory, this);
//                return;
//            }
//        }
//    }

//    public void ShowScreenMessage(string msg)
//    {
//        if (centerNotificationText == null) return;
//        centerNotificationText.text = msg;
//        centerNotificationText.gameObject.SetActive(true);
//        messageTimer = messageDisplayDuration;
//    }

//    void ClearInteractableLookTarget()
//    {
//        if (currentInteractableTarget != null)
//        {
//            currentInteractableTarget.HidePrompt();
//            currentInteractableTarget = null;
//        }
//    }

//    void ClearPuzzleLookTarget()
//    {
//        if (currentPuzzleTarget != null)
//        {
//            currentPuzzleTarget.HidePrompt();
//            currentPuzzleTarget = null;
//        }
//    }

//    public void EquipFlashlight()
//    {
//        if (handFlashlightModel != null) handFlashlightModel.SetActive(true);
//        if (torchScriptComponent != null) torchScriptComponent.enabled = true;
//    }
//}
using UnityEngine;
using TMPro;

public class PlayerInteraction : MonoBehaviour
{
    private PlayerInventory inventory;

    [Header("Raycast Settings (Thick Volumetric Tube)")]
    public Transform playerCamera;
    public float interactionDistance = 5.0f;
    [Tooltip("The thickness of the interaction beam. Higher numbers make it much easier to look at small items.")]
    public float interactionRadius = 0.3f;
    public KeyCode interactKey = KeyCode.E;

    [Header("HUD Alert Screen Settings")]
    [Tooltip("Drag the central UI canvas text component here that flashes error alerts across your screen.")]
    public TextMeshProUGUI centerNotificationText;
    public float messageDisplayDuration = 3.0f;
    private float messageTimer = 0f;

    private Interactable currentInteractableTarget;
    private PuzzleTrigger currentPuzzleTarget;

    [Header("Premium Asset Integration")]
    public GameObject handFlashlightModel;
    public ElectricTorchOnOff torchScriptComponent;

    void Start()
    {
        inventory = GetComponent<PlayerInventory>();

        if (playerCamera == null && Camera.main != null)
        {
            playerCamera = Camera.main.transform;
        }

        if (centerNotificationText != null) centerNotificationText.gameObject.SetActive(false);
        if (handFlashlightModel != null) handFlashlightModel.SetActive(false);
        if (torchScriptComponent != null) torchScriptComponent.enabled = false;
    }

    void Update()
    {
        // 1. Scan what the player's crosshair is aiming at every single frame
        CheckForInteractableUI();

        // 2. Clear out notification string over time
        if (centerNotificationText != null && centerNotificationText.gameObject.activeSelf)
        {
            messageTimer -= Time.deltaTime;
            if (messageTimer <= 0f) centerNotificationText.gameObject.SetActive(false);
        }

        // 3. Listen for action trigger button click
        if (Input.GetKeyDown(interactKey))
        {
            ExecuteInteraction();
        }
    }

    void CheckForInteractableUI()
    {
        if (playerCamera == null) return;

        RaycastHit hit;
        if (Physics.SphereCast(playerCamera.position, interactionRadius, playerCamera.forward, out hit, interactionDistance))
        {
            // --- EVALUATE STANDARD INTERACTABLES (Flashlights, Card pickups, Items) ---
            Interactable interactable = hit.collider.GetComponent<Interactable>();
            if (interactable == null) interactable = hit.collider.GetComponentInParent<Interactable>();
            if (interactable == null) interactable = hit.collider.GetComponentInChildren<Interactable>();

            if (interactable != null)
            {
                if (currentInteractableTarget != null && currentInteractableTarget != interactable) currentInteractableTarget.HidePrompt();
                ClearPuzzleLookTarget();

                currentInteractableTarget = interactable;
                currentInteractableTarget.ShowPrompt();
                return;
            }

            // --- EVALUATE PUZZLE TARGETS (Keypads, Card Reader Slots) ---
            PuzzleTrigger puzzle = hit.collider.GetComponent<PuzzleTrigger>();
            if (puzzle == null) puzzle = hit.collider.GetComponentInParent<PuzzleTrigger>();
            if (puzzle == null) puzzle = hit.collider.GetComponentInChildren<PuzzleTrigger>();

            if (puzzle != null)
            {
                if (currentPuzzleTarget != null && currentPuzzleTarget != puzzle) currentPuzzleTarget.HidePrompt();
                ClearInteractableLookTarget();

                currentPuzzleTarget = puzzle;
                currentPuzzleTarget.ShowPrompt();
                return;
            }
        }

        // Hit layout geometry or empty air: clean both active trackers safely
        ClearInteractableLookTarget();
        ClearPuzzleLookTarget();
    }

    void ExecuteInteraction()
    {
        if (playerCamera == null) return;

        RaycastHit hit;
        if (Physics.SphereCast(playerCamera.position, interactionRadius, playerCamera.forward, out hit, interactionDistance))
        {
            Debug.Log($"[Interaction Clicked] Directly touched collider: {hit.collider.gameObject.name}");

            // Try resolving standard object interaction
            Interactable interactable = hit.collider.GetComponent<Interactable>();
            if (interactable == null) interactable = hit.collider.GetComponentInParent<Interactable>();
            if (interactable == null) interactable = hit.collider.GetComponentInChildren<Interactable>();

            if (interactable != null)
            {
                interactable.Interact(gameObject);
                return;
            }

            // Try resolving puzzle interaction
            PuzzleTrigger puzzle = hit.collider.GetComponent<PuzzleTrigger>();
            if (puzzle == null) puzzle = hit.collider.GetComponentInParent<PuzzleTrigger>();
            if (puzzle == null) puzzle = hit.collider.GetComponentInChildren<PuzzleTrigger>();

            if (puzzle != null)
            {
                puzzle.Interact(inventory, this);
                return;
            }
        }
    }

    public void ShowScreenMessage(string msg)
    {
        if (centerNotificationText == null) return;
        centerNotificationText.text = msg;
        centerNotificationText.gameObject.SetActive(true);
        messageTimer = messageDisplayDuration;
    }

    void ClearInteractableLookTarget()
    {
        if (currentInteractableTarget != null)
        {
            currentInteractableTarget.HidePrompt();
            currentInteractableTarget = null;
        }
    }

    void ClearPuzzleLookTarget()
    {
        if (currentPuzzleTarget != null)
        {
            currentPuzzleTarget.HidePrompt();
            currentPuzzleTarget = null;
        }
    }

    public void EquipFlashlight()
    {
        if (handFlashlightModel != null) handFlashlightModel.SetActive(true);
        if (torchScriptComponent != null) torchScriptComponent.enabled = true;
    }
}