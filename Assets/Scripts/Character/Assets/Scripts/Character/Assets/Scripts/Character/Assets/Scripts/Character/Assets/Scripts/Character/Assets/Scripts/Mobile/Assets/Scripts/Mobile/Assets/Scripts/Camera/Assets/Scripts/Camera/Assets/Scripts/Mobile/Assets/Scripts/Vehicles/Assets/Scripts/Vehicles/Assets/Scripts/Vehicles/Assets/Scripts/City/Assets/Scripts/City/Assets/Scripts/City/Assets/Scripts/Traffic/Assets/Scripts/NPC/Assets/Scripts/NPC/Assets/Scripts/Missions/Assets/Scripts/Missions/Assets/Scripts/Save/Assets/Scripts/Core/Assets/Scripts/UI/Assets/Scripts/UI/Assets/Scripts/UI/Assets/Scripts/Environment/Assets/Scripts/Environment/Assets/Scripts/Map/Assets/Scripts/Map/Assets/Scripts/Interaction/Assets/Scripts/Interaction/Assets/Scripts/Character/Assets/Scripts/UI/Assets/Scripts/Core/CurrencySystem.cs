
using UnityEngine;

public class CurrencySystem : MonoBehaviour
{
    public int money = 1000;

    public void AddMoney(int amount)
    {
        if (amount <= 0) return;

        money += amount;
        Debug.Log("Money: $" + money);
    }

    public bool SpendMoney(int amount)
    {
        if (amount <= 0 || money < amount)
            return false;

        money -= amount;
        Debug.Log("Money: $" + money);

        return true;
    }
}
