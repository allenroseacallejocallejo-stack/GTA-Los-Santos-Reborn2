
using UnityEngine;
using TMPro;

public class MoneyUI : MonoBehaviour
{
    public CurrencySystem currencySystem;
    public TMP_Text moneyText;

    private void Update()
    {
        if (currencySystem == null || moneyText == null)
            return;

        moneyText.text = "$" + currencySystem.money.ToString("N0");
    }
}
