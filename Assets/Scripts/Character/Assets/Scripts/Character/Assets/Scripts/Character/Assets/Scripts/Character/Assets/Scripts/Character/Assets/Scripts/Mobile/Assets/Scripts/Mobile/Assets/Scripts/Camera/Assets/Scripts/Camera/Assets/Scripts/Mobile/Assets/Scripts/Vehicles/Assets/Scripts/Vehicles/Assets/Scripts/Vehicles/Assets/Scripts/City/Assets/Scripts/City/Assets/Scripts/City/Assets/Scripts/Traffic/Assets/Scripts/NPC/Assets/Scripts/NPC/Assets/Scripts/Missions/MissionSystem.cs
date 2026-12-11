
using UnityEngine;
using UnityEngine.Events;

[System.Serializable]
public class Mission
{
    public string missionName;
    public string description;
    public int reward = 100;
    public bool completed;
}

public class MissionSystem : MonoBehaviour
{
    public Mission[] missions;

    public int currentMissionIndex = -1;

    public UnityEvent<string> onMissionStarted;
    public UnityEvent<string> onMissionCompleted;

    public void StartMission(int index)
    {
        if (missions == null ||
            index < 0 ||
            index >= missions.Length)
            return;

        if (missions[index].completed)
            return;

        currentMissionIndex = index;

        onMissionStarted?.Invoke(
            missions[index].missionName
        );

        Debug.Log("Mission started: " +
                  missions[index].missionName);
    }

    public void CompleteCurrentMission()
    {
        if (currentMissionIndex < 0 ||
            currentMissionIndex >= missions.Length)
            return;

        Mission mission = missions[currentMissionIndex];

        if (mission.completed)
            return;

        mission.completed = true;

        PlayerData playerData =
            FindFirstObjectByType<PlayerData>();

        if (playerData != null)
            playerData.AddMoney(mission.reward);

        onMissionCompleted?.Invoke(mission.missionName);

        Debug.Log("Mission completed! Reward: $" +
                  mission.reward);

        currentMissionIndex = -1;
    }
}
