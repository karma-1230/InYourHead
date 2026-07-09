using System.Collections.Generic;
using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    public List<string> items = new List<string>();
    public int maxSlots = 3; // Hard limit for your presentation!

    public bool AddItem(string itemID)
    {
        if (items.Count >= maxSlots)
        {
            Debug.Log("Inventory Full! Cannot carry more than 3 items.");
            return false; // Tells the pickup script to fail
        }

        items.Add(itemID);
        Debug.Log("Picked up: " + itemID + " | Total items: " + items.Count + "/" + maxSlots);
        return true;
    }

    public bool HasItem(string itemID)
    {
        return items.Contains(itemID);
    }

    public void RemoveItem(string itemID)
    {
        if (items.Contains(itemID))
        {
            items.Remove(itemID);
        }
    }
}