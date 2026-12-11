
using UnityEngine;

public class PlayerLevelSystem : MonoBehaviour
{
    public int level = 1;
    public int experience = 0;
    public int experienceToNextLevel = 100;

    public void AddExperience(int amount)
    {
        if (amount <= 0) return;

        experience += amount;

        while (experience >= experienceToNextLevel)
        {
            experience -= experienceToNextLevel;
            level++;

            experienceToNextLevel =
                Mathf.RoundToInt(experienceToNextLevel * 1.5f);

            Debug.Log("Level up! New level: " + level);
        }
    }
}
