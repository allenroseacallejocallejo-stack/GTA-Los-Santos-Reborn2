
using UnityEngine;

public class ShopSystem : MonoBehaviour
{
    public CurrencySystem currency;
    public InventorySystem inventory;

    public bool BuyItem(string itemName, int price)
    {
        if (currency == null || inventory == null)
            return false;

        if (string.IsNullOrWhiteSpace(itemName) || price <= 0)
            return false;

        if (!currency.SpendMoney(price))
        {
            Debug.Log("Not enough money!");
            return false;
        }

        inventory.AddItem(itemName);

        Debug.Log("Purchased: " + itemName);
        return true;
    }
}
