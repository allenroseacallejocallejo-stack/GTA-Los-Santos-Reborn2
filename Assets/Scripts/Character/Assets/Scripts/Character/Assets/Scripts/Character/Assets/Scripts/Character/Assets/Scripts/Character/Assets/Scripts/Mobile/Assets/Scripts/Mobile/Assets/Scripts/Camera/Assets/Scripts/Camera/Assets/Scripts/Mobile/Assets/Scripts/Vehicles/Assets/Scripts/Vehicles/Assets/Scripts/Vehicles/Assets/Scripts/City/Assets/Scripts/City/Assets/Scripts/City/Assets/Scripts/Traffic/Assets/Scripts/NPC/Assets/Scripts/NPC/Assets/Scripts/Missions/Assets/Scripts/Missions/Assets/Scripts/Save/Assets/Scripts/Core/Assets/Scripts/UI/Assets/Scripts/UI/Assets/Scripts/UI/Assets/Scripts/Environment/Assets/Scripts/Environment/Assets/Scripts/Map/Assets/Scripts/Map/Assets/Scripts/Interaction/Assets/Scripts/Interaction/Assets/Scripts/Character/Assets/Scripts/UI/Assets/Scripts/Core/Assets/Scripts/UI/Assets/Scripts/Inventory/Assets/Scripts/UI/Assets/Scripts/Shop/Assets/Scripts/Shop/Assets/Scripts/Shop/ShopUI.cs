
using UnityEngine;
using TMPro;

public class ShopUI : MonoBehaviour
{
    public ShopItem[] shopItems;
    public TMP_Text shopText;

    private void Start()
    {
        RefreshShop();
    }

    public void RefreshShop()
    {
        if (shopText == null) return;

        shopText.text = "LOS SANTOS SHOP\n";

        foreach (ShopItem item in shopItems)
        {
            shopText.text +=
                item.itemName + " - $" +
                item.price.ToString("N0") + "\n";
        }
    }
}
