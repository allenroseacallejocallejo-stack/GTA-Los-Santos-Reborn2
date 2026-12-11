
using UnityEngine;
using UnityEngine.UI;

public class HealthBarUI : MonoBehaviour
{
    public HealthSystem playerHealth;
    public Slider healthSlider;

    private void Start()
    {
        if (playerHealth == null || healthSlider == null)
        {
            Debug.LogWarning("Health bar references are missing!");
            return;
        }

        healthSlider.maxValue = playerHealth.maxHealth;
        healthSlider.value = playerHealth.currentHealth;
    }

    private void Update()
    {
        if (playerHealth == null || healthSlider == null)
            return;

        healthSlider.value = playerHealth.currentHealth;
    }
}
