
using UnityEngine;

public class PedestrianAI : MonoBehaviour
{
    [Header("Movement")]
    public Transform[] walkingPoints;
    public float walkSpeed = 2f;
    public float turnSpeed = 4f;
    public float arrivalDistance = 0.5f;

    private int currentPoint;
    private bool waiting;

    void Update()
    {
        if (walkingPoints == null ||
            walkingPoints.Length == 0 || waiting)
            return;

        Transform target = walkingPoints[currentPoint];

        Vector3 direction = target.position - transform.position;
        direction.y = 0f;

        if (direction.magnitude <= arrivalDistance)
        {
            currentPoint =
                (currentPoint + 1) % walkingPoints.Length;
            return;
        }

        Quaternion rotation =
            Quaternion.LookRotation(direction);

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            rotation,
            turnSpeed * Time.deltaTime
        );

        transform.position +=
            transform.forward * walkSpeed * Time.deltaTime;
    }
}
