
using UnityEngine;

public class WeatherSystem : MonoBehaviour
{
    public enum WeatherType
    {
        Sunny,
        Cloudy,
        Rainy
    }

    [Header("Weather")]
    public WeatherType currentWeather = WeatherType.Sunny;

    [Header("Lighting")]
    public Light sun;

    [Header("Rain")]
    public ParticleSystem rainEffect;

    public void SetSunny()
    {
        SetWeather(WeatherType.Sunny);
    }

    public void SetCloudy()
    {
        SetWeather(WeatherType.Cloudy);
    }

    public void SetRainy()
    {
        SetWeather(WeatherType.Rainy);
    }

    public void SetWeather(WeatherType weather)
    {
        currentWeather = weather;

        if (rainEffect != null)
        {
            if (weather == WeatherType.Rainy)
                rainEffect.Play();
            else
                rainEffect.Stop();
        }

        if (sun != null)
        {
            switch (weather)
            {
                case WeatherType.Sunny:
                    sun.intensity = 1.2f;
                    break;

                case WeatherType.Cloudy:
                    sun.intensity = 0.5f;
                    break;

                case WeatherType.Rainy:
                    sun.intensity = 0.3f;
                    break;
            }
        }

        Debug.Log("Weather changed to: " + weather);
    }
}
