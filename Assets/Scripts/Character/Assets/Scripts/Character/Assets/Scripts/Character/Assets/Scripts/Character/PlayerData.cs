
using UnityEngine;

public class PlayerData : MonoBehaviour
{
    public int money = 500;
    public int level = 1;
    public int experience = 0;
    public int maxHealth = 100;
    public int currentHealth = 100;

    public void AddMoney(int amount)
    {
        money += Mathf.Max(0, amount);
    }

    public void AddExperience(int amount)
    {
        experience += Mathf.Max(0, amount);

        if (experience >= 100)
        {
            experience -= 100;
            level++;
            Debug.Log("Level up! Level: " + level);
        }
    }

    public void RestoreHealth()
    {
        currentHealth = maxHealth;
    }
}
