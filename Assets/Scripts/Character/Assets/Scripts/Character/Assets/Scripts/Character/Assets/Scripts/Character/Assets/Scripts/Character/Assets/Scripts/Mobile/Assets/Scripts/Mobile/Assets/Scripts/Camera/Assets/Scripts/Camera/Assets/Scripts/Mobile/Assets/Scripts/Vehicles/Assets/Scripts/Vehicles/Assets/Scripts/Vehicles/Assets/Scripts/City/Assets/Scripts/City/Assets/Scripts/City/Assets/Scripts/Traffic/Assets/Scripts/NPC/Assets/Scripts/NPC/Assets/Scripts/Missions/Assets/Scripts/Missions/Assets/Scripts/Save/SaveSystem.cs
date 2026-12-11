
using UnityEngine;

[System.Serializable]
public class SaveData
{
    public int money;
    public int level;
    public int experience;
    public int health;
}

public class SaveSystem : MonoBehaviour
{
    public PlayerData playerData;

    private const string SaveKey = "LosSantos_Save";

    public void SaveGame()
    {
        if (playerData == null)
            return;

        SaveData data = new SaveData();

        data.money = playerData.money;
        data.level = playerData.level;
        data.experience = playerData.experience;
        data.health = playerData.currentHealth;

        string json = JsonUtility.ToJson(data);

        PlayerPrefs.SetString(SaveKey, json);
        PlayerPrefs.Save();

        Debug.Log("Game saved!");
    }

    public void LoadGame()
    {
        if (playerData == null ||
            !PlayerPrefs.HasKey(SaveKey))
            return;

        string json = PlayerPrefs.GetString(SaveKey);
        SaveData data = JsonUtility.FromJson<SaveData>(json);

        playerData.money = data.money;
        playerData.level = data.level;
        playerData.experience = data.experience;
        playerData.currentHealth = data.health;

        Debug.Log("Game loaded!");
    }

    public void DeleteSave()
    {
        PlayerPrefs.DeleteKey(SaveKey);
        Debug.Log("Save deleted!");
    }
}
