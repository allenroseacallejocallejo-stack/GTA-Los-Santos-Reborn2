
using UnityEngine;
using TMPro;

public class LevelUI : MonoBehaviour
{
    public PlayerLevelSystem playerLevel;
    public TMP_Text levelText;

    private void Update()
    {
        if (playerLevel == null || levelText == null)
            return;

        levelText.text =
            "LEVEL: " + playerLevel.level +
            "\nXP: " + playerLevel.experience +
            " / " + playerLevel.experienceToNextLevel;
    }
}
