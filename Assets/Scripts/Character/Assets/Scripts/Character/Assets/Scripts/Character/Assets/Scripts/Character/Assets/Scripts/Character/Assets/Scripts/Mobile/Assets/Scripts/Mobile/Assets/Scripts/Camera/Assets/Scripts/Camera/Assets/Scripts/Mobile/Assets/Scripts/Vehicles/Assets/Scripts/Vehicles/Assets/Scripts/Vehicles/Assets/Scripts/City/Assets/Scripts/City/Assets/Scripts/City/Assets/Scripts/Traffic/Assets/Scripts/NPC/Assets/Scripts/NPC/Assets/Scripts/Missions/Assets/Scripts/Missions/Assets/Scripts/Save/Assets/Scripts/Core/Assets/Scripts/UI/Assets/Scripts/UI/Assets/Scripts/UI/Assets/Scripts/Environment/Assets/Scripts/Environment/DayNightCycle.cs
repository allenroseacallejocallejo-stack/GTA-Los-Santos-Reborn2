
using UnityEngine;

public class DayNightCycle : MonoBehaviour
{
    [Header("Time Settings")]
    [Range(0f, 24f)]
    public float timeOfDay = 8f;

    public float dayLengthInMinutes = 10f;
    public bool cycleEnabled = true;

    [Header("Lighting")]
    public Light sun;
    public Light moon;

    [Header("Sky Colors")]
    public Color dayColor = new Color(0.5f, 0.7f, 1f);
    public Color nightColor = new Color(0.02f, 0.02f, 0.12f);

    void Update()
    {
        if (cycleEnabled && dayLengthInMinutes > 0f)
        {
            timeOfDay +=
                (24f / (dayLengthInMinutes * 60f)) *
                Time.deltaTime;

            if (timeOfDay >= 24f)
                timeOfDay -= 24f;
        }

        UpdateLighting();
    }

    void UpdateLighting()
    {
        float sunAngle = (timeOfDay / 24f) * 360f - 90f;

        if (sun != null)
        {
            sun.transform.rotation =
                Quaternion.Euler(sunAngle, 170f, 0f);

            float daylight = Mathf.Clamp01(
                Mathf.Sin(timeOfDay / 24f * Mathf.PI * 2f)
            );

            sun.intensity = Mathf.Lerp(0.05f, 1.2f, daylight);
        }

        if (moon != null)
        {
            moon.intensity =
                timeOfDay < 6f || timeOfDay > 18f ? 0.3f : 0f;
        }

        RenderSettings.ambientLight = Color.Lerp(
            nightColor,
            dayColor,
            Mathf.Clamp01(
                Mathf.Sin(timeOfDay / 24f * Mathf.PI * 2f)
            )
        );
    }
}
