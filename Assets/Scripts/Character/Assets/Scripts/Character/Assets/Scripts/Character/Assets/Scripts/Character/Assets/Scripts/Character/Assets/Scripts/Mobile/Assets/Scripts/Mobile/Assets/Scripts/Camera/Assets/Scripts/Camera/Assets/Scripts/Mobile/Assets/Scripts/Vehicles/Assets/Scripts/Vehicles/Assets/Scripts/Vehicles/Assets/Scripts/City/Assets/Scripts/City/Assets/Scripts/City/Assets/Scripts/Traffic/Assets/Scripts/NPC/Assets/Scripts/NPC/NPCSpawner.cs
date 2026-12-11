
using UnityEngine;

public class NPCSpawner : MonoBehaviour
{
    [Header("NPC Settings")]
    public GameObject[] pedestrianPrefabs;
    public int npcCount = 10;

    [Header("Spawn Area")]
    public Transform[] spawnPoints;

    void Start()
    {
        SpawnPedestrians();
    }

    public void SpawnPedestrians()
    {
        if (pedestrianPrefabs == null ||
            pedestrianPrefabs.Length == 0 ||
            spawnPoints == null ||
            spawnPoints.Length == 0)
        {
            Debug.LogWarning(
                "Assign pedestrian prefabs and spawn points!"
            );
            return;
        }

        for (int i = 0; i < npcCount; i++)
        {
            GameObject prefab = pedestrianPrefabs[
                Random.Range(0, pedestrianPrefabs.Length)
            ];

            Transform point = spawnPoints[
                Random.Range(0, spawnPoints.Length)
            ];

            Instantiate(
                prefab,
                point.position,
                point.rotation
            );
        }
    }
}
