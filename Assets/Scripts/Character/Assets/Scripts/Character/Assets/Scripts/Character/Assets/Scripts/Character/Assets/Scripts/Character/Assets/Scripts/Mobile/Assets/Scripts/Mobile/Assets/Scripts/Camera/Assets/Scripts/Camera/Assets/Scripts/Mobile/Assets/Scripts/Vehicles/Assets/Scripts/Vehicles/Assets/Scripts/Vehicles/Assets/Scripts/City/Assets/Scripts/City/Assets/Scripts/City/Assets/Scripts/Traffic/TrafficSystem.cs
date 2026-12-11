
using UnityEngine;

public class TrafficSystem : MonoBehaviour
{
    [Header("Traffic Settings")]
    public GameObject[] carPrefabs;
    public Transform[] waypoints;
    public int carCount = 8;
    public float carSpeed = 8f;
    public float turnSpeed = 3f;

    private void Start()
    {
        SpawnTraffic();
    }

    void SpawnTraffic()
    {
        if (carPrefabs == null || carPrefabs.Length == 0 ||
            waypoints == null || waypoints.Length == 0)
        {
            Debug.LogWarning("Assign car prefabs and waypoints!");
            return;
        }

        for (int i = 0; i < carCount; i++)
        {
            GameObject prefab =
                carPrefabs[Random.Range(0, carPrefabs.Length)];

            Transform point = waypoints[i % waypoints.Length];

            GameObject car = Instantiate(
                prefab,
                point.position,
                point.rotation
            );

            TrafficCarAI ai = car.AddComponent<TrafficCarAI>();
            ai.waypoints = waypoints;
            ai.speed = carSpeed;
            ai.turnSpeed = turnSpeed;
        }
    }
}

public class TrafficCarAI : MonoBehaviour
{
    public Transform[] waypoints;
    public float speed = 8f;
    public float turnSpeed = 3f;

    private int currentWaypoint;

    void Update()
    {
        if (waypoints == null || waypoints.Length == 0)
            return;

        Transform target = waypoints[currentWaypoint];

        Vector3 direction = target.position - transform.position;
        direction.y = 0f;

        if (direction.magnitude < 2f)
        {
            currentWaypoint =
                (currentWaypoint + 1) % waypoints.Length;
            return;
        }

        Quaternion targetRotation =
            Quaternion.LookRotation(direction);

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            turnSpeed * Time.deltaTime
        );

        transform.position +=
            transform.forward * speed * Time.deltaTime;
    }
}
