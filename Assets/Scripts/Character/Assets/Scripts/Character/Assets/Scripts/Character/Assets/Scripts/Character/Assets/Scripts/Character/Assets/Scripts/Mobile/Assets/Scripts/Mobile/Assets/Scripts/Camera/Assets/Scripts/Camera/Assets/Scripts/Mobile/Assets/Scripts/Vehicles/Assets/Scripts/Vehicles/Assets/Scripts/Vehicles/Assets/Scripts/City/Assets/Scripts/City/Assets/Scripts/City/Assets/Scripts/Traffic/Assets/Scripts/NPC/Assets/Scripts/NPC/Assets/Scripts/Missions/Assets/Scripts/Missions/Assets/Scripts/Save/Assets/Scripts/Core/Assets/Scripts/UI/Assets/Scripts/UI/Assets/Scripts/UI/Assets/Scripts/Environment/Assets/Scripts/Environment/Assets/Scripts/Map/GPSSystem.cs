
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GPSSystem : MonoBehaviour
{
    [Header("Map Settings")]
    public Transform player;
    public Transform destination;
    public RectTransform playerMarker;
    public RectTransform destinationMarker;

    [Header("Map Display")]
    public TMP_Text distanceText;

    public float mapScale = 2f;

    void Update()
    {
        if (player == null || destination == null)
            return;

        UpdateMarkers();
        UpdateDistance();
    }

    void UpdateMarkers()
    {
        Vector3 playerPosition = player.position;
        Vector3 destinationPosition = destination.position;

        if (playerMarker != null)
            playerMarker.anchoredPosition =
                new Vector2(playerPosition.x, playerPosition.z)
                * mapScale;

        if (destinationMarker != null)
            destinationMarker.anchoredPosition =
                new Vector2(destinationPosition.x, destinationPosition.z)
                * mapScale;
    }

    void UpdateDistance()
    {
        float distance = Vector3.Distance(
            player.position,
            destination.position
        );

        if (distanceText != null)
            distanceText.text =
                "Distance: " + distance.ToString("F0") + " m";
    }

    public void SetDestination(Transform newDestination)
    {
        destination = newDestination;
    }

    public void ClearDestination()
    {
        destination = null;
    }
}
