//using UnityEngine;
//using TMPro; // Required for handling the World Space text UI components

//public class Interactable : MonoBehaviour
//{
//    public enum InteractionType { FlashlightPickup, AnimatedObject }

//    [Header("Type Config")]
//    public InteractionType type;

//    [Header("World Space UI")]
//    [Tooltip("Drag the floating TextMeshPro child text object here")]
//    public TextMeshProUGUI floatingPromptText;

//    private Animator objectAnim;
//    private bool isOpenState = false;

//    void Start()
//    {
//        // Ensure the floating text prompt starts completely hidden on game launch
//        if (floatingPromptText != null)
//        {
//            floatingPromptText.gameObject.SetActive(false);
//        }

//        if (type == InteractionType.AnimatedObject)
//        {
//            // Try to find the Animator component on this object root
//            objectAnim = GetComponent<Animator>();

//            // If it's not on the root, check the child meshes
//            if (objectAnim == null)
//            {
//                objectAnim = GetComponentInChildren<Animator>();
//            }

//            if (objectAnim == null)
//            {
//                Debug.LogWarning($"[Interactable] '{gameObject.name}' is set to AnimatedObject, but no Animator component was found!");
//            }
//        }
//    }

//    // Called automatically by the Player's raycast when looking through the crosshair
//    public void ShowPrompt()
//    {
//        if (floatingPromptText != null)
//        {
//            floatingPromptText.gameObject.SetActive(true);
//        }
//    }

//    // Called automatically by the Player's raycast when they look away
//    public void HidePrompt()
//    {
//        if (floatingPromptText != null)
//        {
//            floatingPromptText.gameObject.SetActive(false);
//        }
//    }

//    public void Interact(GameObject player)
//    {
//        // 1. HANDLES FLASHLIGHT PICKUP
//        if (type == InteractionType.FlashlightPickup)
//        {
//            // FIX: Force the floating text to hide right before the object vanishes forever
//            HidePrompt();

//            PlayerInteraction playerInteract = player.GetComponent<PlayerInteraction>();
//            if (playerInteract != null)
//            {
//                playerInteract.EquipFlashlight();
//            }
//            Destroy(gameObject);
//        }
//        // 2. HANDLES ALL ANIMATED OBJECTS
//        else if (type == InteractionType.AnimatedObject)
//        {
//            if (objectAnim != null)
//            {
//                isOpenState = !isOpenState;
//                objectAnim.SetBool("IsOpen", isOpenState);

//                if (floatingPromptText != null)
//                {
//                    floatingPromptText.text = isOpenState ? "[E] Close" : "[E] Open";
//                }

//                Debug.Log($"[Interaction] '{gameObject.name}' animation toggled. IsOpen: {isOpenState}");
//            }
//        }
//    }
//}
using UnityEngine;
using TMPro; // Required for handling the World Space text UI components

public class Interactable : MonoBehaviour
{
    // Added InventoryPickup to the unified layout list
    public enum InteractionType { FlashlightPickup, AnimatedObject, InventoryPickup }

    [Header("Type Config")]
    public InteractionType type;

    [Header("Inventory Settings (Only for InventoryPickup)")]
    [Tooltip("Make sure this matches your puzzle's lock string requirements exactly!")]
    public string itemID;

    [Header("World Space UI")]
    [Tooltip("Drag the floating TextMeshPro child text object here")]
    public TextMeshProUGUI floatingPromptText;

    private Animator objectAnim;
    private bool isOpenState = false;

    void Start()
    {
        //Ensure the floating text prompt starts completely hidden on game launch
        if (floatingPromptText != null)
        {
            floatingPromptText.gameObject.SetActive(false);
        }

        if (type == InteractionType.AnimatedObject)
        {
            // Try to find the Animator component on this object root or child meshes
            objectAnim = GetComponent<Animator>();
            if (objectAnim == null)
            {
                objectAnim = GetComponentInChildren<Animator>();
            }

            if (objectAnim == null)
            {
                Debug.LogWarning($"[Interactable] '{gameObject.name}' is set to AnimatedObject, but no Animator component was found!");
            }
        }
    }

    // Called automatically by the Player's raycast when looking through the crosshair
    public void ShowPrompt()
    {
        if (floatingPromptText != null)
        {
            floatingPromptText.gameObject.SetActive(true);
        }
    }

    // Called automatically by the Player's raycast when they look away
    public void HidePrompt()
    {
        if (floatingPromptText != null)
        {
            floatingPromptText.gameObject.SetActive(false);
        }
    }

    // This signature matches your original PlayerInteraction fallback call pathway
    public void Interact(GameObject player)
    {
        // 1. HANDLES FLASHLIGHT PICKUP
        if (type == InteractionType.FlashlightPickup)
        {
            HidePrompt();

            PlayerInteraction playerInteract = player.GetComponent<PlayerInteraction>();
            if (playerInteract != null)
            {
                playerInteract.EquipFlashlight();
            }
            Destroy(gameObject);
        }
        // 2. HANDLES ALL ANIMATED OBJECTS
        else if (type == InteractionType.AnimatedObject)
        {
            if (objectAnim != null)
            {
                isOpenState = !isOpenState;
                objectAnim.SetBool("IsOpen", isOpenState);

                if (floatingPromptText != null)
                {
                    floatingPromptText.text = isOpenState ? "[E] Close" : "[E] Open";
                }

                Debug.Log($"[Interaction] '{gameObject.name}' animation toggled. IsOpen: {isOpenState}");
            }
        }
        // 3. HANDLES INVENTORY PICKUPS VIA GAMEOBJECT PASS-THROUGH
        else if (type == InteractionType.InventoryPickup)
        {
            PlayerInventory playerInv = player.GetComponent<PlayerInventory>();
            if (playerInv != null)
            {
                if (playerInv.AddItem(itemID))
                {
                    HidePrompt();
                    Destroy(gameObject); // Item vanishes into inventory
                    Debug.Log($"[Inventory] Picked up item: {itemID}");
                }
            }
        }
    }
}