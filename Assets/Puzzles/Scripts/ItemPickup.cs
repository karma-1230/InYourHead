using UnityEngine;

public class ItemPickup : MonoBehaviour
{
    public string itemID; // Make sure this matches your lock string exactly!

    public bool Interact(PlayerInventory playerInv)
    {
        if (playerInv.AddItem(itemID))
        {
            Destroy(gameObject); // Item vanishes
            return true;
        }
        return false;
    }
}