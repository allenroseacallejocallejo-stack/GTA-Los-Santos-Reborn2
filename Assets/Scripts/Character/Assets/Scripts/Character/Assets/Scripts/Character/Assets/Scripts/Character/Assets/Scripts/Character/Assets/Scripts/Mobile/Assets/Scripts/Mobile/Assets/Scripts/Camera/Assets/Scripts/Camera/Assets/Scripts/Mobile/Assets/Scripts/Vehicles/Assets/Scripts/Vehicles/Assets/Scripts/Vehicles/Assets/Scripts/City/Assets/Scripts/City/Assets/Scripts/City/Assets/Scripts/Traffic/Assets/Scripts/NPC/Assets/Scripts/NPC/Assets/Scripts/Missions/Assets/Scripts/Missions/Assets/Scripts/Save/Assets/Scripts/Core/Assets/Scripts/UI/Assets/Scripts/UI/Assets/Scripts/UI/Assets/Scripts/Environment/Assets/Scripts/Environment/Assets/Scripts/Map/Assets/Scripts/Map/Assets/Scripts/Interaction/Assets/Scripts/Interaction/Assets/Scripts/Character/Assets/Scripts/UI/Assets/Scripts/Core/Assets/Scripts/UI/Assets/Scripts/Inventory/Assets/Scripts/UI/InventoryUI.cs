
using UnityEngine;
using TMPro;

public class InventoryUI : MonoBehaviour
{
    public InventorySystem inventory;
    public TMP_Text inventoryText;

    private void Update()
    {
        if (inventory == null || inventoryText == null)
            return;

        inventoryText.text = "INVENTORY\n";

        foreach (string item in inventory.items)
        {
            inventoryText.text += "- " + item + "\n";
        }
    }
}
