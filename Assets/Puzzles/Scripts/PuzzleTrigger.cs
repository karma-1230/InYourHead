//////using System.Collections;
//////using UnityEngine;
//////using TMPro; // Required for TextMeshPro

//////public class PuzzleTrigger : MonoBehaviour
//////{
//////    public enum PuzzleAction { Vanish, OpenDoor, OpenKeypadMenu, DoNothing }
//////    public enum SecondaryVisibility { Show, Hide }
//////    public enum DoorDirection { Outward_Clockwise, Inward_CounterClockwise }

//////    [Header("UI Prompt Settings")]
//////    [Tooltip("Drag your TextMeshPro component here (can be a world-space UI child of this object)")]
//////    public TextMeshProUGUI promptText;

//////    [Header("Puzzle Item Requirements")]
//////    public string requiredItem1;
//////    public string customLockedMessage1 = "The first slot is empty... It needs a Blue Keycard.";

//////    public string requiredItem2;
//////    public string customLockedMessage2 = "The second slot is empty... It needs a Yellow Keycard.";

//////    public string requiredItem3;
//////    public string customLockedMessage3 = "The final generator core is missing.";

//////    [Header("Primary Action On Solve")]
//////    public PuzzleAction actionOnSolve;
//////    public GameObject targetObject;

//////    [Header("Door Rotation Settings")]
//////    public DoorDirection rotationDirection = DoorDirection.Outward_Clockwise;
//////    public float doorOpenTime = 1.5f;

//////    [Header("Keypad UI System Link (Optional)")]
//////    public KeypadController keypadUIController;

//////    [Header("Optional Secondary Object (Show/Hide)")]
//////    public GameObject secondaryObject;
//////    public SecondaryVisibility secondaryAction;

//////    private bool puzzleSolved = false;

//////    void Start()
//////    {
//////        // Hide the prompt automatically when the game starts
//////        HidePrompt();
//////    }

//////    public void Interact(PlayerInventory playerInv)
//////    {
//////        if (puzzleSolved) return;

//////        if (actionOnSolve == PuzzleAction.OpenKeypadMenu)
//////        {
//////            if (keypadUIController != null)
//////            {
//////                keypadUIController.OpenKeypad();
//////            }
//////            return;
//////        }

//////        bool missingAnItem = false;

//////        if (!string.IsNullOrEmpty(requiredItem1) && !playerInv.HasItem(requiredItem1))
//////        {
//////            Debug.Log(customLockedMessage1);
//////            missingAnItem = true;
//////        }

//////        if (!string.IsNullOrEmpty(requiredItem2) && !playerInv.HasItem(requiredItem2))
//////        {
//////            Debug.Log(customLockedMessage2);
//////            missingAnItem = true;
//////        }

//////        if (!string.IsNullOrEmpty(requiredItem3) && !playerInv.HasItem(requiredItem3))
//////        {
//////            Debug.Log(customLockedMessage3);
//////            missingAnItem = true;
//////        }

//////        if (missingAnItem) return;

//////        SolvePuzzle(playerInv);
//////    }

//////    void SolvePuzzle(PlayerInventory playerInv)
//////    {
//////        puzzleSolved = true;
//////        HidePrompt(); // Permanently turn off the prompt once solved

//////        if (!string.IsNullOrEmpty(requiredItem1)) playerInv.RemoveItem(requiredItem1);
//////        if (!string.IsNullOrEmpty(requiredItem2)) playerInv.RemoveItem(requiredItem2);
//////        if (!string.IsNullOrEmpty(requiredItem3)) playerInv.RemoveItem(requiredItem3);

//////        switch (actionOnSolve)
//////        {
//////            case PuzzleAction.Vanish:
//////                if (targetObject != null) targetObject.SetActive(false);
//////                break;

//////            case PuzzleAction.OpenDoor:
//////                if (targetObject != null)
//////                {
//////                    StartCoroutine(AnimateDoorOpen(targetObject));
//////                    Collider doorCollider = targetObject.GetComponent<Collider>();
//////                    if (doorCollider != null) doorCollider.enabled = false;
//////                }
//////                break;

//////            case PuzzleAction.DoNothing:
//////                Debug.Log("Primary object remains unchanged.");
//////                break;
//////        }

//////        if (secondaryObject != null)
//////        {
//////            if (secondaryAction == SecondaryVisibility.Show)
//////                secondaryObject.SetActive(true);
//////            else if (secondaryAction == SecondaryVisibility.Hide)
//////                secondaryObject.SetActive(false);
//////        }

//////        Debug.Log("Puzzle solved successfully!");
//////    }

//////    // --- NEW PROMPT MANAGEMENT METHODS ---
//////    public void ShowPrompt()
//////    {
//////        if (puzzleSolved) return;
//////        if (promptText != null) promptText.gameObject.SetActive(true);
//////    }

//////    public void HidePrompt()
//////    {
//////        if (promptText != null) promptText.gameObject.SetActive(false);
//////    }

//////    private IEnumerator AnimateDoorOpen(GameObject door)
//////    {
//////        float swingAngle = (rotationDirection == DoorDirection.Outward_Clockwise) ? 90f : -90f;
//////        Quaternion startingRotation = door.transform.rotation;
//////        Quaternion targetRotation = startingRotation * Quaternion.Euler(0, swingAngle, 0);
//////        float elapsedTime = 0f;

//////        while (elapsedTime < doorOpenTime)
//////        {
//////            elapsedTime += Time.deltaTime;
//////            float progress = elapsedTime / doorOpenTime;
//////            door.transform.rotation = Quaternion.Slerp(startingRotation, targetRotation, progress);
//////            yield return null;
//////        }

//////        door.transform.rotation = targetRotation;
//////    }
//////}
////using System.Collections;
////using UnityEngine;
////using TMPro;

////public class PuzzleTrigger : MonoBehaviour
////{
////    public enum PuzzleAction { Vanish, OpenDoor, OpenKeypadMenu, DoNothing }
////    public enum SecondaryVisibility { Show, Hide }
////    public enum DoorDirection { Outward_Clockwise, Inward_CounterClockwise }

////    [Header("UI Prompt Settings")]
////    [Tooltip("Drag your Canvas-based TextMeshProUGUI child text object here")]
////    public TextMeshProUGUI promptText;

////    [Header("Puzzle Item Requirements")]
////    public string requiredItem1;
////    public string customLockedMessage1 = "Needs a Blue Keycard.";

////    public string requiredItem2;
////    public string customLockedMessage2 = "Needs a Yellow Keycard.";

////    public string requiredItem3;
////    public string customLockedMessage3 = "The final generator core is missing.";

////    [Header("Primary Action On Solve")]
////    public PuzzleAction actionOnSolve;
////    public GameObject targetObject;

////    [Header("Door Rotation Settings")]
////    public DoorDirection rotationDirection = DoorDirection.Outward_Clockwise;
////    public float doorOpenTime = 1.5f;

////    [Header("Keypad UI System Link (Optional)")]
////    public KeypadController keypadUIController;

////    [Header("Optional Secondary Object (Show/Hide)")]
////    public GameObject secondaryObject;
////    public SecondaryVisibility secondaryAction;

////    private bool puzzleSolved = false;

////    void Start()
////    {
////        HidePrompt();
////    }

////    public void Interact(PlayerInventory playerInv, PlayerInteraction playerUIFeedback)
////    {
////        if (puzzleSolved) return;

////        if (actionOnSolve == PuzzleAction.OpenKeypadMenu)
////        {
////            if (keypadUIController != null)
////            {
////                keypadUIController.OpenKeypad();
////            }
////            return;
////        }

////        // --- DYNAMIC ITEM PASS/FAIL VALIDATION LOOP ---
////        if (!string.IsNullOrEmpty(requiredItem1) && !playerInv.HasItem(requiredItem1))
////        {
////            playerUIFeedback.ShowScreenMessage(customLockedMessage1);
////            return;
////        }

////        if (!string.IsNullOrEmpty(requiredItem2) && !playerInv.HasItem(requiredItem2))
////        {
////            playerUIFeedback.ShowScreenMessage(customLockedMessage2);
////            return;
////        }

////        if (!string.IsNullOrEmpty(requiredItem3) && !playerInv.HasItem(requiredItem3))
////        {
////            playerUIFeedback.ShowScreenMessage(customLockedMessage3);
////            return;
////        }

////        SolvePuzzle(playerInv);
////    }

////    void SolvePuzzle(PlayerInventory playerInv)
////    {
////        puzzleSolved = true;
////        HidePrompt();

////        if (!string.IsNullOrEmpty(requiredItem1)) playerInv.RemoveItem(requiredItem1);
////        if (!string.IsNullOrEmpty(requiredItem2)) playerInv.RemoveItem(requiredItem2);
////        if (!string.IsNullOrEmpty(requiredItem3)) playerInv.RemoveItem(requiredItem3);

////        switch (actionOnSolve)
////        {
////            case PuzzleAction.Vanish:
////                if (targetObject != null) targetObject.SetActive(false);
////                break;

////            case PuzzleAction.OpenDoor:
////                if (targetObject != null)
////                {
////                    StartCoroutine(AnimateDoorOpen(targetObject));
////                    Collider doorCollider = targetObject.GetComponent<Collider>();
////                    if (doorCollider != null) doorCollider.enabled = false;
////                }
////                break;

////            case PuzzleAction.DoNothing:
////                Debug.Log("Primary object remains unchanged.");
////                break;
////        }

////        if (secondaryObject != null)
////        {
////            if (secondaryAction == SecondaryVisibility.Show)
////                secondaryObject.SetActive(true);
////            else if (secondaryAction == SecondaryVisibility.Hide)
////                secondaryObject.SetActive(false);
////        }

////        Debug.Log("Puzzle solved successfully!");
////    }

////    public void ShowPrompt()
////    {
////        if (puzzleSolved) return;
////        if (promptText != null) promptText.gameObject.SetActive(true);
////    }

////    public void HidePrompt()
////    {
////        if (promptText != null) promptText.gameObject.SetActive(false);
////    }

////    private IEnumerator AnimateDoorOpen(GameObject door)
////    {
////        float swingAngle = (rotationDirection == DoorDirection.Outward_Clockwise) ? 90f : -90f;
////        Quaternion startingRotation = door.transform.rotation;
////        Quaternion targetRotation = startingRotation * Quaternion.Euler(0, swingAngle, 0);
////        float elapsedTime = 0f;

////        while (elapsedTime < doorOpenTime)
////        {
////            elapsedTime += Time.deltaTime;
////            float progress = elapsedTime / doorOpenTime;
////            door.transform.rotation = Quaternion.Slerp(startingRotation, targetRotation, progress);
////            yield return null;
////        }

////        door.transform.rotation = targetRotation;
////    }
////}
//using System.Collections;
//using UnityEngine;
//using TMPro;

//public class PuzzleTrigger : MonoBehaviour
//{
//    public enum PuzzleAction { Vanish, OpenDoor, OpenKeypadMenu, DoNothing }
//    public enum SecondaryVisibility { Show, Hide }
//    public enum DoorDirection { Outward_Clockwise, Inward_CounterClockwise }

//    [Header("UI Prompt Settings")]
//    [Tooltip("Drag your Canvas-based TextMeshProUGUI child text object here (e.g. '[E] Interact')")]
//    public TextMeshProUGUI promptText;

//    [Header("Puzzle Item Requirements")]
//    [Tooltip("Exact case-sensitive name of the item required in inventory.")]
//    public string requiredItem1;
//    public string customLockedMessage1 = "Needs a Blue Keycard.";

//    public string requiredItem2;
//    public string customLockedMessage2 = "Needs a Yellow Keycard.";

//    public string requiredItem3;
//    public string customLockedMessage3 = "The final generator core is missing.";

//    [Header("Primary Action On Solve")]
//    public PuzzleAction actionOnSolve;
//    public GameObject targetObject;

//    [Header("Door Rotation Settings")]
//    public DoorDirection rotationDirection = DoorDirection.Outward_Clockwise;
//    public float doorOpenTime = 1.5f;

//    [Header("Keypad UI System Link (Optional)")]
//    public KeypadController keypadUIController;

//    [Header("Optional Secondary Object (Show/Hide)")]
//    public GameObject secondaryObject;
//    public SecondaryVisibility secondaryAction;

//    private bool puzzleSolved = false;

//    void Start()
//    {
//        HidePrompt();
//    }

//    public void Interact(PlayerInventory playerInv, PlayerInteraction playerUIFeedback)
//    {
//        if (puzzleSolved) return;

//        // If it's a keypad screen interface puzzle, bypass item requirements and open the canvas menu
//        if (actionOnSolve == PuzzleAction.OpenKeypadMenu)
//        {
//            if (keypadUIController != null)
//            {
//                keypadUIController.OpenKeypad();
//            }
//            return;
//        }

//        // --- DYNAMIC ITEM PASS/FAIL VALIDATION LOOP ---
//        if (!string.IsNullOrEmpty(requiredItem1))
//        {
//            if (playerInv == null || !playerInv.HasItem(requiredItem1))
//            {
//                playerUIFeedback.ShowScreenMessage(customLockedMessage1);
//                return;
//            }
//        }

//        if (!string.IsNullOrEmpty(requiredItem2))
//        {
//            if (playerInv == null || !playerInv.HasItem(requiredItem2))
//            {
//                playerUIFeedback.ShowScreenMessage(customLockedMessage2);
//                return;
//            }
//        }

//        if (!string.IsNullOrEmpty(requiredItem3))
//        {
//            if (playerInv == null || !playerInv.HasItem(requiredItem3))
//            {
//                playerUIFeedback.ShowScreenMessage(customLockedMessage3);
//                return;
//            }
//        }

//        // All checks passed! Solve the puzzle
//        SolvePuzzle(playerInv, playerUIFeedback);
//    }

//    void SolvePuzzle(PlayerInventory playerInv, PlayerInteraction playerUIFeedback)
//    {
//        puzzleSolved = true;
//        HidePrompt();

//        // Consume items out of inventory on success
//        if (!string.IsNullOrEmpty(requiredItem1) && playerInv != null) playerInv.RemoveItem(requiredItem1);
//        if (!string.IsNullOrEmpty(requiredItem2) && playerInv != null) playerInv.RemoveItem(requiredItem2);
//        if (!string.IsNullOrEmpty(requiredItem3) && playerInv != null) playerInv.RemoveItem(requiredItem3);

//        if (playerUIFeedback != null) playerUIFeedback.ShowScreenMessage("Access Granted.");

//        switch (actionOnSolve)
//        {
//            case PuzzleAction.Vanish:
//                if (targetObject != null) targetObject.SetActive(false);
//                break;

//            case PuzzleAction.OpenDoor:
//                if (targetObject != null)
//                {
//                    // Clean up potential physics blockers completely
//                    Rigidbody rb = targetObject.GetComponent<Rigidbody>();
//                    if (rb != null) Destroy(rb);

//                    ConfigurableJoint joint = targetObject.GetComponent<ConfigurableJoint>();
//                    if (joint != null) Destroy(joint);

//                    StartCoroutine(AnimateDoorOpen(targetObject));
//                }
//                break;

//            case PuzzleAction.DoNothing:
//                Debug.Log("Primary object remains unchanged.");
//                break;
//        }

//        if (secondaryObject != null)
//        {
//            if (secondaryAction == SecondaryVisibility.Show)
//                secondaryObject.SetActive(true);
//            else if (secondaryAction == SecondaryVisibility.Hide)
//                secondaryObject.SetActive(false);
//        }

//        Debug.Log("Puzzle solved successfully!");
//    }

//    public void ShowPrompt()
//    {
//        if (puzzleSolved) return;
//        if (promptText != null) promptText.gameObject.SetActive(true);
//    }

//    public void HidePrompt()
//    {
//        if (promptText != null) promptText.gameObject.SetActive(false);
//    }

//    private IEnumerator AnimateDoorOpen(GameObject door)
//    {
//        float swingAngle = (rotationDirection == DoorDirection.Outward_Clockwise) ? 90f : -90f;
//        Quaternion startingRotation = door.transform.rotation;
//        Quaternion targetRotation = startingRotation * Quaternion.Euler(0, swingAngle, 0);
//        float elapsedTime = 0f;

//        // Turn off collider briefly during the mechanical animation swing sweep so it doesn't clip your player capsule
//        Collider doorCollider = door.GetComponent<Collider>();
//        if (doorCollider != null) doorCollider.enabled = false;

//        while (elapsedTime < doorOpenTime)
//        {
//            elapsedTime += Time.deltaTime;
//            float progress = elapsedTime / doorOpenTime;
//            door.transform.rotation = Quaternion.Slerp(startingRotation, targetRotation, progress);
//            yield return null;
//        }

//        door.transform.rotation = targetRotation;
//        if (doorCollider != null) doorCollider.enabled = true; // turn back on once sitting wide open
//    }
//}
using System.Collections;
using UnityEngine;
using TMPro;

public class PuzzleTrigger : MonoBehaviour
{
    public enum PuzzleAction { Vanish, OpenDoor, OpenKeypadMenu, DoNothing }
    public enum SecondaryVisibility { Show, Hide }
    public enum DoorDirection { Outward_Clockwise, Inward_CounterClockwise }

    [Header("UI Prompt Settings")]
    [Tooltip("Drag your local Canvas-based TextMeshProUGUI child text object here (e.g. '[E] Interact')")]
    public TextMeshProUGUI promptText;

    [Header("Puzzle Item Requirements")]
    [Tooltip("Exact case-sensitive name of the item required in inventory.")]
    public string requiredItem1;
    public string customLockedMessage1 = "Needs a Blue Keycard.";

    public string requiredItem2;
    public string customLockedMessage2 = "Needs a Yellow Keycard.";

    public string requiredItem3;
    public string customLockedMessage3 = "The final generator core is missing.";

    [Header("Primary Action On Solve")]
    public PuzzleAction actionOnSolve;
    public GameObject targetObject;

    [Header("Door Rotation Settings")]
    public DoorDirection rotationDirection = DoorDirection.Outward_Clockwise;
    public float doorOpenTime = 1.5f;

    [Header("Keypad UI System Link (Optional)")]
    public KeypadController keypadUIController;

    [Header("Optional Secondary Object (Show/Hide)")]
    public GameObject secondaryObject;
    public SecondaryVisibility secondaryAction;

    private bool puzzleSolved = false;

    void Start()
    {
        HidePrompt();
    }

    public void Interact(PlayerInventory playerInv, PlayerInteraction playerUIFeedback)
    {
        if (puzzleSolved) return;

        // If it's a menu/screen overlay, open it up directly
        if (actionOnSolve == PuzzleAction.OpenKeypadMenu)
        {
            if (keypadUIController != null)
            {
                keypadUIController.OpenKeypad();
            }
            return;
        }

        // --- INVENTORY ITEM CHECKS ---
        // Sends error strings directly to the Player's central notification HUD text
        if (!string.IsNullOrEmpty(requiredItem1))
        {
            if (playerInv == null || !playerInv.HasItem(requiredItem1))
            {
                if (playerUIFeedback != null) playerUIFeedback.ShowScreenMessage(customLockedMessage1);
                return;
            }
        }

        if (!string.IsNullOrEmpty(requiredItem2))
        {
            if (playerInv == null || !playerInv.HasItem(requiredItem2))
            {
                if (playerUIFeedback != null) playerUIFeedback.ShowScreenMessage(customLockedMessage2);
                return;
            }
        }

        if (!string.IsNullOrEmpty(requiredItem3))
        {
            if (playerInv == null || !playerInv.HasItem(requiredItem3))
            {
                if (playerUIFeedback != null) playerUIFeedback.ShowScreenMessage(customLockedMessage3);
                return;
            }
        }

        // All inventory checks passed!
        SolvePuzzle(playerInv, playerUIFeedback);
    }

    void SolvePuzzle(PlayerInventory playerInv, PlayerInteraction playerUIFeedback)
    {
        puzzleSolved = true;
        HidePrompt();

        // Consume items out of inventory on success
        if (!string.IsNullOrEmpty(requiredItem1) && playerInv != null) playerInv.RemoveItem(requiredItem1);
        if (!string.IsNullOrEmpty(requiredItem2) && playerInv != null) playerInv.RemoveItem(requiredItem2);
        if (!string.IsNullOrEmpty(requiredItem3) && playerInv != null) playerInv.RemoveItem(requiredItem3);

        if (playerUIFeedback != null) playerUIFeedback.ShowScreenMessage("Access Granted.");

        switch (actionOnSolve)
        {
            case PuzzleAction.Vanish:
                if (targetObject != null) targetObject.SetActive(false);
                break;

            case PuzzleAction.OpenDoor:
                if (targetObject != null)
                {
                    // Strip physics components so they don't break the movement rotation matrix
                    Rigidbody rb = targetObject.GetComponent<Rigidbody>();
                    if (rb != null) Destroy(rb);

                    ConfigurableJoint joint = targetObject.GetComponent<ConfigurableJoint>();
                    if (joint != null) Destroy(joint);

                    StartCoroutine(AnimateDoorOpen(targetObject));
                }
                break;

            case PuzzleAction.DoNothing:
                Debug.Log("Primary object remains unchanged.");
                break;
        }

        if (secondaryObject != null)
        {
            if (secondaryAction == SecondaryVisibility.Show)
                secondaryObject.SetActive(true);
            else if (secondaryAction == SecondaryVisibility.Hide)
                secondaryObject.SetActive(false);
        }
    }

    public void ShowPrompt()
    {
        if (puzzleSolved) return;
        if (promptText != null) promptText.gameObject.SetActive(true);
    }

    public void HidePrompt()
    {
        if (promptText != null) promptText.gameObject.SetActive(false);
    }

    private IEnumerator AnimateDoorOpen(GameObject door)
    {
        float swingAngle = (rotationDirection == DoorDirection.Outward_Clockwise) ? 90f : -90f;
        Quaternion startingRotation = door.transform.rotation;
        Quaternion targetRotation = startingRotation * Quaternion.Euler(0, swingAngle, 0);
        float elapsedTime = 0f;

        Collider doorCollider = door.GetComponent<Collider>();
        if (doorCollider != null) doorCollider.enabled = false;

        while (elapsedTime < doorOpenTime)
        {
            elapsedTime += Time.deltaTime;
            float progress = elapsedTime / doorOpenTime;
            door.transform.rotation = Quaternion.Slerp(startingRotation, targetRotation, progress);
            yield return null;
        }

        door.transform.rotation = targetRotation;
        if (doorCollider != null) doorCollider.enabled = true;
    }
}