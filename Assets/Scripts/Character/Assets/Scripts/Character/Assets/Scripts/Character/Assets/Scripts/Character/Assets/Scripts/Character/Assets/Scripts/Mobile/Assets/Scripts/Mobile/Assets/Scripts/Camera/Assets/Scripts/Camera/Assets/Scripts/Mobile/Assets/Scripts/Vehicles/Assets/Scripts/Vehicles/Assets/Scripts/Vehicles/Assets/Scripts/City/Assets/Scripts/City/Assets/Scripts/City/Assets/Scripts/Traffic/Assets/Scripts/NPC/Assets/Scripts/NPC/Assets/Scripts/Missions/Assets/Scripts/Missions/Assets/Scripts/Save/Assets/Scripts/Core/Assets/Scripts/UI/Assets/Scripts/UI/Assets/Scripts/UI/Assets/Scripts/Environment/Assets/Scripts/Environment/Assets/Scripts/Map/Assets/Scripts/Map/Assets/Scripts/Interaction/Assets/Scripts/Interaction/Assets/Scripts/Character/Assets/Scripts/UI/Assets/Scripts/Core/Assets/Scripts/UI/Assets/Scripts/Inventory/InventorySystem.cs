
using System.Collections.Generic;
using UnityEngine;

public class InventorySystem : MonoBehaviour
{
    public List<string> items = new List<string>();

    public void AddItem(string itemName)
    {
        if (string.IsNullOrWhiteSpace(itemName))
            return;

        items.Add(itemName);
        Debug.Log("Added item: " + itemName);
    }

    public void RemoveItem(string itemName)
    {
        if (items.Remove(itemName))
        {
            Debug.Log("Removed item: " + itemName);
        }
    }

    public bool HasItem(string itemName)
    {
        return items.Contains(itemName);
    }
}
