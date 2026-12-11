
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MissionUI : MonoBehaviour
{
    public MissionSystem missionSystem;

    public TMP_Text missionNameText;
    public TMP_Text descriptionText;
    public TMP_Text rewardText;

    public Button startButton;
    public Button completeButton;

    public int selectedMissionIndex;

    void Start()
    {
        if (startButton != null)
            startButton.onClick.AddListener(StartSelectedMission);

        if (completeButton != null)
            completeButton.onClick.AddListener(CompleteMission);

        RefreshUI();
    }

    public void StartSelectedMission()
    {
        if (missionSystem == null)
            return;

        missionSystem.StartMission(selectedMissionIndex);
        RefreshUI();
    }

    public void CompleteMission()
    {
        if (missionSystem == null)
            return;

        missionSystem.CompleteCurrentMission();
        RefreshUI();
    }

    public void RefreshUI()
    {
        if (missionSystem == null ||
            missionSystem.missions == null ||
            selectedMissionIndex < 0 ||
            selectedMissionIndex >= missionSystem.missions.Length)
            return;

        Mission mission =
            missionSystem.missions[selectedMissionIndex];

        if (missionNameText != null)
            missionNameText.text = mission.missionName;

        if (descriptionText != null)
            descriptionText.text = mission.description;

        if (rewardText != null)
            rewardText.text = "$" + mission.reward;
    }
}
