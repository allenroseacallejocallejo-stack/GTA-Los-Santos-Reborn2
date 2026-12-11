
using UnityEngine;
using UnityEngine.UI;

public class GameSettings : MonoBehaviour
{
    [Header("Settings")]
    public Slider volumeSlider;
    public Slider qualitySlider;

    void Start()
    {
        if (volumeSlider != null)
        {
            volumeSlider.value = AudioListener.volume;
            volumeSlider.onValueChanged.AddListener(SetVolume);
        }

        if (qualitySlider != null)
        {
            qualitySlider.value = QualitySettings.GetQualityLevel();
            qualitySlider.onValueChanged.AddListener(SetQuality);
        }
    }

    public void SetVolume(float value)
    {
        AudioListener.volume = value;
        PlayerPrefs.SetFloat("GameVolume", value);
    }

    public void SetQuality(float value)
    {
        int level = Mathf.RoundToInt(value);

        level = Mathf.Clamp(
            level, 0, QualitySettings.names.Length - 1
        );

        QualitySettings.SetQualityLevel(level);
        PlayerPrefs.SetInt("GameQuality", level);
    }

    public void SetTargetFPS(int fps)
    {
        Application.targetFrameRate = fps;
    }

    public void SaveSettings()
    {
        PlayerPrefs.Save();
        Debug.Log("Settings saved!");
    }
}
