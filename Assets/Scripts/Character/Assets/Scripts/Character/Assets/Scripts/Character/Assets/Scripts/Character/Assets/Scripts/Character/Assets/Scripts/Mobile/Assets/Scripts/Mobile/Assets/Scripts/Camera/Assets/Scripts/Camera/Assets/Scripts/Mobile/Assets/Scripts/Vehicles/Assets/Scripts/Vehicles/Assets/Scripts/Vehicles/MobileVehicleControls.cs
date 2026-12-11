
using UnityEngine;

public class MobileVehicleControls : MonoBehaviour
{
    public VehicleController vehicle;

    public void Accelerate()
    {
        if (vehicle != null)
            vehicle.SetThrottle(1f);
    }

    public void Brake()
    {
        if (vehicle != null)
            vehicle.SetThrottle(-1f);
    }

    public void ReleasePedal()
    {
        if (vehicle != null)
            vehicle.SetThrottle(0f);
    }

    public void SteerLeft()
    {
        if (vehicle != null)
            vehicle.SetSteering(-1f);
    }

    public void SteerRight()
    {
        if (vehicle != null)
            vehicle.SetSteering(1f);
    }

    public void ReleaseSteering()
    {
        if (vehicle != null)
            vehicle.SetSteering(0f);
    }
}
