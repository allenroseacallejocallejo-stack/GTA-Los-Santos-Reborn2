
using UnityEngine;

public class VehicleEntry : MonoBehaviour
{
    public GameObject player;
    public Transform driverSeat;
    public GameObject vehicleUI;

    private bool playerInside = false;

    public void EnterVehicle()
    {
        if (playerInside || player == null || driverSeat == null)
            return;

        playerInside = true;

        player.SetActive(false);
        player.transform.SetParent(driverSeat);
        player.transform.localPosition = Vector3.zero;

        if (vehicleUI != null)
            vehicleUI.SetActive(true);
    }

    public void ExitVehicle()
    {
        if (!playerInside || player == null)
            return;

        player.transform.SetParent(null);
        player.transform.position =
            transform.position + transform.right * 2f;

        player.SetActive(true);
        playerInside = false;

        if (vehicleUI != null)
            vehicleUI.SetActive(false);
    }
}
